using Godot;
using System;
using Package;
using System.Net.WebSockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Text.Json;

public static class ClientSocket
{

	private static readonly ClientWebSocket socketToServer = new();
	private static bool isConnected = false;
	private static CancellationTokenSource? receiverCancellationToken;

	public static void Init(string ip, int port)
	{
		GD.Print("Attempting to connect to server...");
		var serverUri = new Uri($"ws://{ip}:{port}/ws");
		try
		{
			ConnectToServer(serverUri);
			if (socketToServer.State == WebSocketState.Open)
			{
				isConnected = true;
				GD.Print("WebSocket connection is now open.");

				receiverCancellationToken = new CancellationTokenSource();

				_ = Task.Run(() => ReceiveMessages(receiverCancellationToken.Token));
			}
		}
		catch (Exception ex)
		{
			GD.PrintErr($"Failed to connect to the server: {ex.Message}");
		}
	}

	private static void ConnectToServer(Uri serverUri)
	{
		try
		{
			socketToServer.ConnectAsync(serverUri, CancellationToken.None).Wait();
			if (socketToServer.State == WebSocketState.Open)
			{
				GD.Print("WebSocket connection is now open.");
			}
		}
		catch (Exception ex)
		{
			GD.PrintErr($"Error during connection: {ex.Message}");
			throw;
		}
	}

	public static async Task Disconnect()
	{
		if (socketToServer.State == WebSocketState.Open)
		{
			receiverCancellationToken?.Cancel();
			receiverCancellationToken = null;

			await socketToServer.CloseAsync(WebSocketCloseStatus.NormalClosure, 
											"COMPLETELY NORMAL AND INTENDED CLOSURE- NOTHING TO SEE HERE",
			 								CancellationToken.None);
			isConnected = false;
		}
	}


	public async static Task SendMessage<T>(Package<T> package)
	{
		if (socketToServer.State != WebSocketState.Open)
		{
			return;
		}

		string message = JsonSerializer.Serialize(package);
		var encodedMessage = Encoding.UTF8.GetBytes(message);
		var buffer = new ArraySegment<byte>(encodedMessage);

		try
		{
			await socketToServer.SendAsync(buffer, WebSocketMessageType.Text, true, CancellationToken.None);
			GD.Print($"Message sent: {message}");
		}
		catch (Exception ex)
		{
			GD.PrintErr($"Error sending message: {ex.Message}");
		}
	}

	public async static Task ReceiveMessages(CancellationToken token)
	{
		while (!token.IsCancellationRequested)
		{
			if (socketToServer.State != WebSocketState.Open)
			{
				GD.PrintErr("Socket is closed. Stopping ReceiveMessages.");
				break;
			}

			var receiveBuffer = new ArraySegment<byte>(new byte[1024]);
			try
			{
				var result = await socketToServer.ReceiveAsync(receiveBuffer, token);
				if (result.MessageType == WebSocketMessageType.Close)
				{
					break;
				}
				GD.Print("Message received from server." + receiveBuffer);
				var jsonString = Encoding.UTF8.GetString(receiveBuffer.Array, 0, result.Count);
				var package = PackageDeserializer.Deserialize(jsonString);
				GD.Print("Publishing event for package: " + package.Name);
				GD.Print("Package body: " + package.GetBody());
				EventBus.Publish(package);
			}
			catch (OperationCanceledException)
			{
				break;
			}
			catch (Exception ex)
			{
				GD.PrintErr($"Error receiving message: {ex.Message}");
				await Task.Delay(100, token);
			}
		}
	}

}
