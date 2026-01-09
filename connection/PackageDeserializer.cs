using Godot;
using System;
using Package;
using System.Text.Json;


public static class PackageDeserializer
{
    public static Package<object> Deserialize(string jsonString)
    {
        using var jsonDoc = JsonDocument.Parse(jsonString);
        string packageName = jsonDoc.RootElement.GetProperty("name").GetString();

        if (packageName == null || !PackageTypeMap.packageTypeMap.TryGetValue(packageName, out Type packageType))
        {
            throw new InvalidOperationException($"Unknown package type: {packageName}");
        }

        return (Package<object>)JsonSerializer.Deserialize(jsonString, packageType);
    }
}
