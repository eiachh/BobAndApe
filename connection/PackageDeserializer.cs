using Godot;
using System;
using Package;
using System.Text.Json;


public static class PackageDeserializer
{
    public static IPackage Deserialize(string jsonString)
    {
        using var jsonDoc = JsonDocument.Parse(jsonString);
        string packageName = jsonDoc.RootElement.GetProperty("name").GetString();

        if (packageName == null || !PackageTypeMap.packageTypeMap.TryGetValue(packageName, out Type packageType))
        {
            throw new InvalidOperationException($"Unknown package type: {packageName}");
        }
        GD.Print("Deserializing package of type: " + packageName + " with content: " + jsonString);
        return (IPackage)JsonSerializer.Deserialize(jsonString, packageType);
    }
}
