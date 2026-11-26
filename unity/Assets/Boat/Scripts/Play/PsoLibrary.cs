// Direct3D 12's pipeline library on disk (T95, plain C#, in the core): Unity keeps every pipeline state the game has drawn with in dx12_pso_cache_lib.bin in the game's temporary folder, loads it at the start and saves it again as the game quits, so it only grows: a pipeline of an older build is never let go. On the PC it had grown to 35 MB over a week of builds (a whole bench round of one build makes 2.7 MB), and with it loaded the save at quit crashed in D3D12Core (CLibrary::Serialize) nearly every quit under a debugger and about one bench round in three without. A library born under another build, or grown past Largest, is stale: it is deleted once the game that loaded it has gone, so the next start makes a fresh one. The marker beside it names the build the library was born under.
public static class PsoLibrary
{
    public const string FileName = "dx12_pso_cache_lib.bin", MarkerName = "dx12_pso_cache_lib.build";
    public const long Largest = 16L * 1024 * 1024;

    public static bool Stale(bool exists, long size, string marker, string build) =>
        exists && (size > Largest || string.IsNullOrEmpty(build) || (marker ?? "").Trim() != build);

    public static bool BornHere(bool exists) => !exists;

    public static string Remover(int pid, string file) =>
        "-NoProfile -NonInteractive -WindowStyle Hidden -Command \"Wait-Process -Id " + pid + " -ErrorAction SilentlyContinue; Remove-Item -LiteralPath '" + file.Replace("'", "''") + "' -ErrorAction SilentlyContinue\"";
}
