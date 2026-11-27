using System.IO;
using UnityEngine;

// Keeps Direct3D 12's pipeline library on disk from growing stale (T95, T99, PsoLibrary): at the start it notes whether the library this run loaded was born under another build or grew too large, writing the marker when the start found none; a stale one is set aside and the game starts itself again once and ends this run at once, before anything is drawn, so the library it loaded is never saved at its quit; where that fails, as the game quits it has a hidden PowerShell delete the stale library once this process has gone (after Unity's own save of it, the last thing the game does). A Windows build on Direct3D 12 only; never in the Editor.
public static class PsoLibraryKept
{
    static bool stale;
    static string file;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Look()
    {
        if (Application.isEditor || Application.platform != RuntimePlatform.WindowsPlayer || SystemInfo.graphicsDeviceType != UnityEngine.Rendering.GraphicsDeviceType.Direct3D12) return;
        try
        {
            string folder = Application.temporaryCachePath;
            file = Path.Combine(folder, PsoLibrary.FileName);
            string marker = Path.Combine(folder, PsoLibrary.MarkerName);
            bool exists = File.Exists(file);
            long size = exists ? new FileInfo(file).Length : 0;
            string build = Application.buildGUID;
            string aside = Path.Combine(folder, PsoLibrary.AsideName);
            if (File.Exists(aside)) File.Delete(aside);
            if (PsoLibrary.BornHere(exists))
            {
                Directory.CreateDirectory(folder);
                File.WriteAllText(marker, build);
            }
            stale = PsoLibrary.Stale(exists, size, File.Exists(marker) ? File.ReadAllText(marker) : null, build);
            var args = System.Environment.GetCommandLineArgs();
            if (PsoLibrary.StartAgain(stale, args) && StartedAgain(file, aside, args, size)) return;
            Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "PSO LIBRARY {0}: {1:0.0} MB, build {2}", exists ? stale ? "stale, deleted after this run" : "kept" : "none, born here", size / 1048576.0, build));
            if (stale) Application.quitting += Remove;
        }
        catch (System.Exception e)
        {
            Debug.Log("PSO LIBRARY not looked at: " + e.Message);
        }
    }

    static bool StartedAgain(string file, string aside, string[] args, long size)
    {
        try
        {
            File.Move(file, aside);
        }
        catch (System.Exception e)
        {
            Debug.Log("PSO LIBRARY stale, not set aside: " + e.Message);
            return false;
        }
        try
        {
            var me = System.Diagnostics.Process.GetCurrentProcess();
            var start = new System.Diagnostics.ProcessStartInfo(me.MainModule.FileName, PsoLibrary.ArgumentsAgain(args))
            {
                UseShellExecute = false,
                WorkingDirectory = System.IO.Directory.GetCurrentDirectory(),
            };
            Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "PSO LIBRARY stale ({0:0.0} MB), set aside: the game starts again without it", size / 1048576.0));
            System.Diagnostics.Process.Start(start);
            me.Kill();
            return true;
        }
        catch (System.Exception e)
        {
            Debug.Log("PSO LIBRARY stale, set aside, not started again: " + e.Message);
            return false;
        }
    }

    static void Remove()
    {
        if (!stale) return;
        stale = false;
        try
        {
            var start = new System.Diagnostics.ProcessStartInfo("powershell.exe", PsoLibrary.Remover(System.Diagnostics.Process.GetCurrentProcess().Id, file))
            {
                CreateNoWindow = true,
                UseShellExecute = false,
            };
            System.Diagnostics.Process.Start(start);
        }
        catch (System.Exception e)
        {
            Debug.Log("PSO LIBRARY not deleted: " + e.Message);
        }
    }
}
