using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

public class SaveData
{
    public HashSet<string> Completed { get; set; } = new();
}

public static class Progress
{
    //save data goes in user folder
    static readonly string Folder = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "AutumnTheRakoon");
    static readonly string SavePath = Path.Combine(Folder, "save.json");

    static SaveData data = Load();

    static SaveData Load()
    {
        try
        {
            if (File.Exists(SavePath))
                return JsonSerializer.Deserialize(File.ReadAllText(SavePath), AppJsonContext.Default.SaveData) ?? new();
        }
        catch(Exception ex) { EngineDebug.Log($"Couldn't read save: {ex.Message}"); }
        return new();
    }

    public static bool IsComplete(string levelId) => data.Completed.Contains(levelId);

    public static bool HasSave => File.Exists(SavePath);

    public static void Reset()
    {
        data = new();
        File.Delete(SavePath);
        Directory.CreateDirectory(Folder);
        File.WriteAllText(SavePath, JsonSerializer.Serialize(data, AppJsonContext.Default.SaveData));
    }

    public static void Complete(string levelId)
    {
        if (!data.Completed.Add(levelId)) return;
        Directory.CreateDirectory(Folder);
        File.WriteAllText(SavePath, JsonSerializer.Serialize(data, AppJsonContext.Default.SaveData));
    }
}