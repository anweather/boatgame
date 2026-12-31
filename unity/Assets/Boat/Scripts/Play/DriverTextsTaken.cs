using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using UnityEngine;

// The shaders' texts as Unity hands them to the Mac's driver, heard at the driver's door. Two uses, both a tool's: -take-texts <file> writes them all, by the chapter WarmAhead is making ready, for DriverTextsFed to give ahead (tools/make/driver-texts.mjs, after each build, for a text is as the build made it); -take-texts unlisted says at the end of a run how many Unity asked for that the build's pack does not hold (tools/measure/play/first-visits.mjs).
public sealed class DriverTextsTaken
{
    public const string Flag = "-take-texts", Unlisted = "unlisted";

    public static readonly DriverTextsTaken Now = new();

    readonly object gate = new();
    readonly Dictionary<string, DriverText> taken = new();
    readonly Dictionary<IntPtr, DriverText> byLibrary = new();
    readonly HashSet<string> met = new(), unlisted = new();
    readonly List<string> unlistedNames = new();
    readonly DriverTexts all = new();
    HashSet<string> listed;
    MetalCalls.Made library, function, standsLibrary, standsFunction;
    bool settled;
    int strange, chapter;
    double unlistedMs;

    DriverTextsTaken() { }

    public static string File => CommandLine.After(Flag);

    public static bool Takes => File is { } file && file != Unlisted;

    public void Begin(string folder)
    {
        if (!MetalCalls.Here || File == null) return;
        string pack = Path.Combine(folder, DriverTexts.FileName);
        if (!Takes)
        {
            listed = new HashSet<string>();
            if (System.IO.File.Exists(pack))
                foreach (var t in DriverTexts.Load(pack).texts) listed.Add(KeyOf(t.text));
            Application.quitting += SayUnlisted;
        }
        var device = MetalCalls.Device();
        library = MetalCalls.InPlaceOf(MetalCalls.KindOf(device), "newLibraryWithSource:options:error:", standsLibrary = Library);
        MetalCalls.OwnThread.Value = true;
        var probe = MetalCalls.Compiled(device, System.Text.Encoding.UTF8.GetBytes("kernel void nothing() {}"), MetalCalls.Settings(new DriverTexts()));
        if (probe != IntPtr.Zero && Takes) function = MetalCalls.InPlaceOf(MetalCalls.KindOf(probe), "newFunctionWithName:constantValues:error:", standsFunction = Function);
        MetalCalls.OwnThread.Value = false;
        Debug.Log(library == null || Takes && function == null ? "TEXTS not heard: the driver has no such door" : "TEXTS heard at the driver's door");
    }

    public void Turn(string name)
    {
        lock (gate)
        {
            chapter = all.chapters.IndexOf(name);
            if (chapter >= 0) return;
            chapter = all.chapters.Count;
            all.chapters.Add(name);
        }
    }

    static string KeyOf(byte[] text)
    {
        using var sum = SHA1.Create();
        return Convert.ToBase64String(sum.ComputeHash(text));
    }

    IntPtr Library(IntPtr self, IntPtr selector, IntPtr source, IntPtr settings, IntPtr error)
    {
        if (MetalCalls.OwnThread.Value) return library(self, selector, source, settings, error);
        long from = GameClock.Ticks;
        var made = library(self, selector, source, settings, error);
        double took = (GameClock.Ticks - from) * 1000.0 / GameClock.TicksASecond;
        if (made == IntPtr.Zero) return made;
        var text = MetalCalls.BytesOf(source);
        string key = KeyOf(text);
        lock (gate)
        {
            if (!Takes) Counts(key, text, took);
            else if (Settles(settings)) Keeps(made, key, text);
        }
        return made;
    }

    void Counts(string key, byte[] text, double took)
    {
        met.Add(key);
        if (listed.Contains(key) || !unlisted.Add(key)) return;
        unlistedMs += took;
        unlistedNames.Add($"{took.ToString("0", System.Globalization.CultureInfo.InvariantCulture)} ms, {NameOf(System.Text.Encoding.UTF8.GetString(text))}");
    }

    static string NameOf(string text)
    {
        var names = new List<string>();
        foreach (System.Text.RegularExpressions.Match m in System.Text.RegularExpressions.Regex.Matches(text, @"\b_[A-Z]\w+"))
            if (names.Count < 14 && !names.Contains(m.Value)) names.Add(m.Value);
        return $"{(text.Contains("\nvertex ") ? "vertex" : "fragment")}, {text.Length} letters: {string.Join(" ", names)}";
    }

    bool Settles(IntPtr settings)
    {
        var (invariant, macros) = MetalCalls.ToldSettings(settings);
        if (!settled)
        {
            settled = true;
            all.invariant = invariant;
            all.macros.AddRange(macros);
        }
        bool same = all.invariant == invariant && all.macros.Count == macros.Count;
        for (int i = 0; same && i < macros.Count; i++) same = macros[i].Key == all.macros[i].Key && macros[i].Value == all.macros[i].Value;
        if (!same) strange++;
        return same;
    }

    void Keeps(IntPtr made, string key, byte[] text)
    {
        if (!taken.TryGetValue(key, out var t))
        {
            taken[key] = t = new DriverText { chapter = chapter, text = text };
            all.texts.Add(t);
        }
        byLibrary[made] = t;
    }

    IntPtr Function(IntPtr self, IntPtr selector, IntPtr name, IntPtr numbers, IntPtr error)
    {
        var f = DriverFunction.Told(MetalCalls.Told(name), MetalCalls.Told(numbers));
        lock (gate)
        {
            if (f == null) strange++;
            else if (byLibrary.TryGetValue(self, out var t)) t.Asked(f);
        }
        return function(self, selector, name, numbers, error);
    }

    public void Write()
    {
        lock (gate)
        {
            all.InOrder();
            all.Save(File);
            int functions = 0;
            foreach (var t in all.texts) functions += t.functions.Count;
            Debug.Log($"TEXTS kept: {all.texts.Count} texts and {functions} functions in {all.chapters.Count} chapters, {new FileInfo(File).Length / 1024} KB, {strange} left out");
        }
    }

    void SayUnlisted()
    {
        lock (gate)
        {
            Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "TEXTS UNLISTED {0} of {1} met, {2:0} ms", unlisted.Count, met.Count, unlistedMs));
            foreach (string name in unlistedNames) Debug.Log("TEXT UNLISTED " + name);
        }
    }
}
