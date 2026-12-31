using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

public class Level
{
    const string root = "assets/levels";

    [JsonIgnore] public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    public string FirstRoom { get; set; } = "";

    public static Level Load(string id)
    {
        string json = File.ReadAllText(Path.Combine(root, id, "level.json"));
        var level = JsonSerializer.Deserialize(json, AppJsonContext.Default.Level)
            ?? throw new InvalidDataException($"{id}/level.json failed to parse");
        level.Id = id;
        return level;
    }

    public string RoomPath(string room) =>
        room.Contains('/') ? Path.Combine(root, room) : Path.Combine(root, Id, room);

    public static IEnumerable<Level> LoadAll() => Directory.GetDirectories(root)
        .Where(dir => File.Exists(Path.Combine(dir, "level.json")))
        .Select(dir => Load(Path.GetFileName(dir)))
        .OrderBy(level => level.Id);
}