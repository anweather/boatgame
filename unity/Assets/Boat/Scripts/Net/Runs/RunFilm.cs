using System.IO;
using UnityEngine;

// The pictures a two-player run takes, in the folder this copy was given (-net-film); with none given, none is taken.
public static class RunFilm
{
    public static string Folder
    {
        get
        {
            var args = CommandLine.Given;
            int i = System.Array.IndexOf(args, "-net-film");
            return i >= 0 && i + 1 < args.Length ? args[i + 1] : null;
        }
    }

    public static string NoFolder => Folder != null ? "" : " (no film folder)";

    public static string PathOf(string name) => Folder is { } folder ? Path.Combine(folder, name) : null;

    public static void MakeFolder()
    {
        if (Folder is { } folder) Directory.CreateDirectory(folder);
    }

    public static void Take(string name)
    {
        if (PathOf(name) is { } path) ScreenCapture.CaptureScreenshot(path);
    }
}
