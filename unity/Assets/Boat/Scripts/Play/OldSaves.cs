using System.IO;
using UnityEngine;

// The game's own place for its saves (B45): it had the Unity template's company (DefaultCompany) and, on the Mac, its bundle identifier, which Punchy shares; now it is anweather's (com.anweather.boat). Once, before the first scene, a save, the pace and the playtest notes found in the old folder (DefaultCompany/Boat beside the new one) are copied into the new folder when it has no save of its own; the old folder is left as it was.
public static class OldSaves
{
    public const string OldCompany = "DefaultCompany";

    public static string OldFolder(string now, string product)
    {
        var company = Path.GetDirectoryName(now);
        var under = company != null ? Path.GetDirectoryName(company) : null;
        return under != null ? Path.Combine(under, OldCompany, product) : null;
    }

    public static bool CarryOver(string from, string to)
    {
        if (string.IsNullOrEmpty(from) || string.IsNullOrEmpty(to) || from == to) return false;
        if (!File.Exists(Path.Combine(from, "save.json")) || File.Exists(Path.Combine(to, "save.json"))) return false;
        Copy(from, to);
        return true;
    }

    static void Copy(string from, string to)
    {
        Directory.CreateDirectory(to);
        foreach (var file in Directory.GetFiles(from))
        {
            var into = Path.Combine(to, Path.GetFileName(file));
            if (!File.Exists(into)) File.Copy(file, into);
        }
        foreach (var dir in Directory.GetDirectories(from)) Copy(dir, Path.Combine(to, Path.GetFileName(dir)));
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void AtStart()
    {
        if (Application.isEditor) return;
        var now = Application.persistentDataPath;
        var old = OldFolder(now, Application.productName);
        try
        {
            if (CarryOver(old, now)) Debug.Log("SAVES carried over from " + old + " to " + now);
        }
        catch (System.Exception e)
        {
            Debug.LogWarning("SAVES could not be carried over from " + old + ": " + e.Message);
        }
    }
}
