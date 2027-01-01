using System;
using System.IO;

public static class UserData
{
    public static readonly string Folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "AutumnTheRakoon");

    public static string PathTo(string file) => Path.Combine(Folder, file);
}