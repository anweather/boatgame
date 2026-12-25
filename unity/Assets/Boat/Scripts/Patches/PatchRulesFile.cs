using System.IO;

// The patches' numbers read from a file and read again when it changes (X19): Poll looks at the file's time and length and, when either moved, reads it over the built-in numbers (PatchRules.FromJson); a file that will not read leaves the last good rules and says why (Fault), and is tried again at the next Poll. No engine: the game polls it (StreamingAssets/patches.json, about once a second) and gives each thing's Patches the new Rules; a test polls a file of its own.
public sealed class PatchRulesFile
{
    public const string Name = "patches.json";

    public readonly string path;
    public PatchRules Rules { get; private set; } = PatchRules.Default;
    public string Fault { get; private set; }
    public int Reads { get; private set; }

    System.DateTime seenTime;
    long seenLength = -1;

    public PatchRulesFile(string path)
    {
        this.path = path;
        Poll();
    }

    public bool Poll()
    {
        if (!File.Exists(path)) return false;
        var info = new FileInfo(path);
        if (info.LastWriteTimeUtc == seenTime && info.Length == seenLength) return false;
        seenTime = info.LastWriteTimeUtc;
        seenLength = info.Length;
        try
        {
            var r = PatchRules.FromJson(File.ReadAllText(path));
            Reads++;
            Fault = null;
            if (r.Equals(Rules)) return false;
            Rules = r;
            return true;
        }
        catch (System.Exception e) when (e is System.FormatException || e is IOException)
        {
            Fault = e.Message;
            seenLength = -1;
            return false;
        }
    }
}
