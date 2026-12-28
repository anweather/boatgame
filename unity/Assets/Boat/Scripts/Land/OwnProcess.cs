using System;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

// The game as a program among others: when it began, the processor time it has used, whether another run still goes, and the game started again. On the Mac by MacProcess, since its player is compiled ahead (IL2CPP, #1791) and has no Process of .NET's; elsewhere, and in the Editor, by that Process.
public static class OwnProcess
{
    static bool OnTheMac => Application.platform == RuntimePlatform.OSXPlayer;

    public static int Id => Process.GetCurrentProcess().Id;

    public static double ProcessorSeconds => OnTheMac ? MacProcess.ProcessorSeconds : Process.GetCurrentProcess().TotalProcessorTime.TotalSeconds;

    public static bool Runs(int process, out DateTime began, out string name)
    {
        if (OnTheMac) return MacProcess.Runs(process, out began, out name);
        (began, name) = default((DateTime, string));
        try
        {
            using var one = Process.GetProcessById(process);
            if (one.HasExited) return false;
            (began, name) = (one.StartTime, one.ProcessName);
            return true;
        }
        catch (Exception)
        {
            return false;
        }
    }

    public static void Start(string program, List<string> words)
    {
        if (OnTheMac) MacProcess.Start(program, words);
        else Process.Start(program, string.Join(" ", words.ConvertAll(a => a.Contains(" ") ? "\"" + a + "\"" : a)));
    }
}
