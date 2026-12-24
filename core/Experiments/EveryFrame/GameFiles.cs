// A folder of the game's own files, looked for upward from where one stands and from where the bench was built.
using System;
using System.IO;

public static class GameFiles
{
    public static string At(params string[] parts)
    {
        string inside = Path.Combine("unity", "Assets", Path.Combine(parts));
        foreach (string from in new[] { Directory.GetCurrentDirectory(), AppContext.BaseDirectory })
            for (var d = new DirectoryInfo(from); d != null; d = d.Parent)
                if (Directory.Exists(Path.Combine(d.FullName, inside))) return Path.Combine(d.FullName, inside);
        throw new DirectoryNotFoundException(inside);
    }
}
