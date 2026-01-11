using Godot;
using PInfo;
using BobAndApe.scenes;
using Package;
/// <summary>
/// Singleton get with "GetNode<GameController>("/root/GameController");"
/// </summary>
public partial class GameController : Node
{
    private const string _serverIP = "127.0.0.1";
    private const int _serverPort = 7070;

    public static GameController Instance { get; private set; }

    public Player Player { get; set; }

    public Node CurrentScene { get; private set; }
    // Called when the node enters the scene tree for the first time.
    public override void _Ready()
	{
		Instance = this;
		ClientSocket.Init(_serverIP, _serverPort);
		CurrentScene = GetTree().CurrentScene;
		EventBus.Subscribe<LoginAcceptCommand>(OnLoginAccept);
		GetTree().SceneChanged += OnSceneChanged;

    }

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _ExitTree()
	{
		GetTree().SceneChanged -= OnSceneChanged;
	}

	// Change this method to a LoginHandler
	public void OnLoginSuccess(string userName, string uuid)
	{
		Player player = new Player(userName, uuid);
		this.Player = player;
		GD.Print("Omg it works.");
	}

	public void LoadScene(SceneDict.GameScenes toLoad)
	{
		var sceneTSCN = SceneDict.GameSceneTSCN(toLoad);
        GetTree().CallDeferred("change_scene_to_file", sceneTSCN);
    }

	private void OnLoginAccept(LoginAcceptCommand loginAccept)
	{
		GD.Print($"Login accepted for user ID: {loginAccept.Body.UserID}");
		OnLoginSuccess(Player.Name, loginAccept.Body.UserID);
		LoadScene(SceneDict.GameScenes.ExampleLobby);
	}

	private void OnSceneChanged()
	{
		GD.Print("Scene changed to: " + GetTree().CurrentScene?.Name ?? "null");
	}
}
