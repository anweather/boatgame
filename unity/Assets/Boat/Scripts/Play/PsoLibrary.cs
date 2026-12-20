// Direct3D 12's pipeline library on disk (T95, plain C#, in the core): Unity keeps every pipeline state the game has drawn with in dx12_pso_cache_lib.bin in the game's temporary folder, loads it at the start and saves it again as the game quits, so it only grows: a pipeline of an older build is never let go. On the PC it had grown to 35 MB over a week of builds (a whole bench round of one build makes 2.7 MB), and with it loaded the save at quit crashed in D3D12Core (CLibrary::Serialize) nearly every quit under a debugger and about one bench round in three without. A library born under another build, or grown past Largest, is stale: since T99 the game that finds one sets it aside under AsideName and starts itself again once (AgainArg), so no run that loaded it ever saves it at quit; where that cannot be done it is deleted once the game that loaded it has gone (T95), so the next start makes a fresh one. The marker beside it names the build the library was born under.
public static class PsoLibrary
{
    public const string FileName = "dx12_pso_cache_lib.bin", MarkerName = "dx12_pso_cache_lib.build", AsideName = "dx12_pso_cache_lib.stale", AgainArg = "-pso-started-again";
    public const long Largest = 16L * 1024 * 1024;
    public const string TraceArg = "-pso-trace", NoWarmArg = "-no-pso-warm", WarmKept = "PsoWarm";

    public static string TraceTo(string[] args)
    {
        int at = System.Array.IndexOf(args ?? new string[0], TraceArg);
        return at >= 0 && at + 1 < args.Length && !args[at + 1].StartsWith("-") ? args[at + 1] : null;
    }

    public static bool Warms(string[] args) => TraceTo(args) == null && System.Array.IndexOf(args ?? new string[0], NoWarmArg) < 0;

    public static bool Stale(bool exists, long size, string marker, string build) =>
        exists && (size > Largest || string.IsNullOrEmpty(build) || (marker ?? "").Trim() != build);

    public static bool BornHere(bool exists) => !exists;

    public static bool StartAgain(bool stale, string[] args) => stale && System.Array.IndexOf(args ?? new string[0], AgainArg) < 0;

    public static string ArgumentsAgain(string[] args)
    {
        var said = new System.Text.StringBuilder();
        for (int i = 1; i < (args?.Length ?? 0); i++) said.Append(Quoted(args[i])).Append(' ');
        return said.Append(AgainArg).ToString();
    }

    static string Quoted(string arg)
    {
        if (arg.Length > 0 && arg.IndexOfAny(new[] { ' ', '\t', '"' }) < 0) return arg;
        var q = new System.Text.StringBuilder("\"");
        int slashes = 0;
        foreach (char c in arg)
        {
            if (c == '\\') { slashes++; continue; }
            q.Append('\\', c == '"' ? slashes * 2 + 1 : slashes);
            slashes = 0;
            q.Append(c);
        }
        return q.Append('\\', slashes * 2).Append('"').ToString();
    }

    public static string Remover(int pid, string file) =>
        "-NoProfile -NonInteractive -WindowStyle Hidden -Command \"Wait-Process -Id " + pid + " -ErrorAction SilentlyContinue; Remove-Item -LiteralPath '" + file.Replace("'", "''") + "' -ErrorAction SilentlyContinue\"";
}
