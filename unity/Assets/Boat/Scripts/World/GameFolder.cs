using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEngine;

// The folder this run keeps its save, its pace and its notes in, and where its settings are kept (T73): the one a tool gave (SaveFolder), else in a build the player's own folder and PlayerPrefs, and in the Editor a folder of the project's own (Builds/editor-saves), never the player's. A measurer's own folder when its start option names none (ForTool, T121): under the save folder a tool gave, else under the Editor's own, else in a build beside the build (ToolRuns), never the player's. The files a run keeps for the next are told from another build's by the code's own ids, but in a player compiled ahead (IL2CPP, the Mac's, #1791), whose code has none, by the build's (CompiledAheadAs), which Unity makes anew for each.
public static class GameFolder
{
    static string path;
    static bool given;
    static Dictionary<string, string> kept;

    public static string EditorOwn => System.IO.Path.GetFullPath(System.IO.Path.Combine(Application.dataPath, "..", "Builds", "editor-saves"));

    public const string ToolRuns = "tool-runs";

    public static string ForTool(string name)
    {
        var under = Given ? Path : Application.isEditor ? EditorOwn : System.IO.Path.GetFullPath(System.IO.Path.Combine(Application.dataPath, "..", ToolRuns));
        return System.IO.Path.Combine(under, name);
    }

    public static string Path
    {
        get
        {
            Choose();
            return path;
        }
    }

    public static bool Given
    {
        get
        {
            Choose();
            return given;
        }
    }

    public static string CompiledAheadAs => System.Runtime.CompilerServices.RuntimeFeature.IsDynamicCodeCompiled ? null : Application.buildGUID;

    public static bool PlayersOwn => !Given && !Application.isEditor;

    static void Choose()
    {
        if (path != null) return;
        var asked = SaveFolder.Given(CommandLine.Given, System.Environment.GetEnvironmentVariable(SaveFolder.Variable));
        given = asked != null;
        path = given ? System.IO.Path.GetFullPath(asked) : Application.isEditor ? EditorOwn : Application.persistentDataPath;
        try { Directory.CreateDirectory(path); }
        catch (System.Exception e) { Debug.LogWarning("SAVES the folder " + path + " could not be made: " + e.Message); }
        if (given) Debug.Log("SAVES in " + path + " (given)");
    }

    static string SettingsFile => System.IO.Path.Combine(Path, SaveFolder.SettingsName);

    static Dictionary<string, string> Kept()
    {
        if (kept != null) return kept;
        string text = "";
        try { if (File.Exists(SettingsFile)) text = File.ReadAllText(SettingsFile); }
        catch (System.Exception e) { Debug.LogWarning("SETTINGS " + SettingsFile + " will not read: " + e.Message); }
        kept = SaveFolder.SettingsFrom(text);
        return kept;
    }

    public static int GetInt(string key, int otherwise)
    {
        if (!Given) return PlayerPrefs.GetInt(key, otherwise);
        return Kept().TryGetValue(key, out var v) && int.TryParse(v, NumberStyles.Integer, CultureInfo.InvariantCulture, out int i) ? i : otherwise;
    }

    public static float GetFloat(string key, float otherwise)
    {
        if (!Given) return PlayerPrefs.GetFloat(key, otherwise);
        return Kept().TryGetValue(key, out var v) && float.TryParse(v, NumberStyles.Float, CultureInfo.InvariantCulture, out float f) ? f : otherwise;
    }

    public static string GetString(string key, string otherwise)
    {
        if (!Given) return PlayerPrefs.GetString(key, otherwise);
        return Kept().TryGetValue(key, out var v) ? v : otherwise;
    }

    public static void SetInt(string key, int value)
    {
        if (!Given) PlayerPrefs.SetInt(key, value);
        else Kept()[key] = value.ToString(CultureInfo.InvariantCulture);
    }

    public static void SetFloat(string key, float value)
    {
        if (!Given) PlayerPrefs.SetFloat(key, value);
        else Kept()[key] = value.ToString("R", CultureInfo.InvariantCulture);
    }

    public static void SetString(string key, string value)
    {
        if (!Given) PlayerPrefs.SetString(key, value);
        else Kept()[key] = value;
    }

    public static void SaveSettings()
    {
        if (!Given)
        {
            PlayerPrefs.Save();
            return;
        }
        try { File.WriteAllText(SettingsFile, SaveFolder.SettingsText(Kept())); }
        catch (System.Exception e) { Debug.LogWarning("SETTINGS " + SettingsFile + " could not be written: " + e.Message); }
    }
}
