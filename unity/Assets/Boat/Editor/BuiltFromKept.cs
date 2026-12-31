using System;
using System.Diagnostics;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

// What a build is made from, laid beside it while it is made and taken away after, so the tree stays clean (NetSession says it as a friend joins): a short sum of git's own names for the scripts and the kept files, and of whatever is changed or new in them and not committed. The same commit gives the same on a PC and on a Mac.
public sealed class BuiltFromKept : IDisposable
{
    static readonly string[] shapes = { "unity/Assets/Boat/Scripts", "unity/Assets/Resources", "unity/Assets/StreamingAssets" };

    static string Folder => Application.streamingAssetsPath;

    static string At => Path.Combine(Folder, NetVersion.KeptIn);

    public BuiltFromKept()
    {
        LetGo();
        string sum = Sum(Path.GetFullPath(Path.Combine(Application.dataPath, "../..")));
        if (sum == null) return;
        Directory.CreateDirectory(Folder);
        File.WriteAllText(At, sum);
        UnityEngine.Debug.Log("BUILD made from " + sum);
    }

    static string Sum(string root)
    {
        var said = new StringBuilder();
        foreach (string shape in shapes)
        {
            string kept = Git(root, "rev-parse HEAD:" + shape), changed = Git(root, "diff HEAD -- " + shape), added = Git(root, "ls-files --others --exclude-standard -- " + shape);
            if (kept == null || changed == null || added == null) return null;
            said.Append(kept.Trim()).Append(changed);
            foreach (string file in added.Split('\n'))
                if (file.Trim() is { Length: > 0 } name) said.Append(name).Append(new FileInfo(Path.Combine(root, name)) is { Exists: true } f ? f.Length : 0L);
        }
        using var sha = SHA256.Create();
        return BitConverter.ToString(sha.ComputeHash(Encoding.UTF8.GetBytes(said.ToString())), 0, 4).Replace("-", "").ToLowerInvariant();
    }

    static string Git(string root, string asks)
    {
        try
        {
            using var git = Process.Start(new ProcessStartInfo("git", "-c core.quotepath=off " + asks) { WorkingDirectory = root, UseShellExecute = false, RedirectStandardOutput = true, StandardOutputEncoding = Encoding.UTF8, CreateNoWindow = true });
            string answer = git.StandardOutput.ReadToEnd();
            git.WaitForExit();
            if (git.ExitCode == 0) return answer;
            UnityEngine.Debug.LogWarning("BUILD cannot say what it is made from: git " + asks + " failed");
        }
        catch (Exception e) { UnityEngine.Debug.LogWarning("BUILD cannot say what it is made from: " + e.Message); }
        return null;
    }

    static void LetGo()
    {
        foreach (string file in new[] { At, At + ".meta" })
            if (File.Exists(file)) File.Delete(file);
    }

    public void Dispose() => LetGo();
}
