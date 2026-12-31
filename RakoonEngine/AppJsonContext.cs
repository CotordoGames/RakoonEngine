using System.Text.Json.Serialization;

[JsonSourceGenerationOptions(PropertyNameCaseInsensitive = true, IncludeFields = true, UseStringEnumConverter = true, WriteIndented = true)]
[JsonSerializable(typeof(RoomMeta))]
[JsonSerializable(typeof(MusicMeta))]
[JsonSerializable(typeof(ConfigMeta))]
[JsonSerializable(typeof(Level))]
[JsonSerializable(typeof(SaveData))]
[JsonSerializable(typeof(string[]))]
[JsonSerializable(typeof(float[]))]
[JsonSerializable(typeof(int[]))]
public partial class AppJsonContext : JsonSerializerContext { }