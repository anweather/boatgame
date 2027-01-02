using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using Unity.Profiling;
using Unity.Profiling.LowLevel;
using Unity.Profiling.LowLevel.Unsafe;
using UnityEngine;
using UnityEngine.Rendering;

// What each shader costs the graphics card from where one stands, asked by a scripted player (CardTold): shaders <name> <seconds> leaves out the passes that draw the picture of one shader after another, on every material there is, and says how much less the card then takes, by turns with and without it, the dearest first. What a thing hid is drawn in its place, so the sums need not meet. With parts of shaders' names after it only those are asked. turns <name> <word> <seconds> does the same with a word all shaders know on and off.
public static class CardByShader
{
    const int Most = 2000;
    const int Rounds = 6;
    const float Settles = 0.2f;
    const double Said = 0.05;
    const string Untagged = "SRPDefaultUnlit", Shade = "ShadowCaster";
    static readonly ShaderTagId LightMode = new("LightMode");

    sealed class Drawn
    {
        public readonly List<Material> worn = new();
        public readonly List<(Material of, string mode)> off = new();

        public void Leave()
        {
            foreach (var m in worn)
                for (int i = 0; i < m.passCount; i++)
                {
                    string mode = m.shader.FindPassTagValue(i, LightMode).name;
                    if (string.IsNullOrEmpty(mode)) mode = Untagged;
                    if (mode == Shade || !m.GetShaderPassEnabled(mode)) continue;
                    m.SetShaderPassEnabled(mode, false);
                    off.Add((m, mode));
                }
        }

        public void Give()
        {
            foreach (var (m, mode) in off)
                if (m != null) m.SetShaderPassEnabled(mode, true);
            off.Clear();
        }
    }

    static readonly string[] Passes = { "DrawOpaqueObjects", "DrawTransparentObjects" };

    static IEnumerator Card(float seconds, System.Action<(double ms, double triangles)> took, bool whole = false)
    {
        yield return GameClock.WaitReal(Settles);
        var known = new List<ProfilerRecorderHandle>();
        ProfilerRecorderHandle.GetAvailable(known);
        var painted = new List<ProfilerRecorder>();
        foreach (var h in known)
        {
            var d = ProfilerRecorderHandle.GetDescription(h);
            if ((d.Flags & MarkerFlags.SampleGPU) != 0 && (whole ? d.Name == "ExecuteRenderGraph" : System.Array.IndexOf(Passes, d.Name) >= 0)) painted.Add(new ProfilerRecorder(h, Most, ProfilerRecorderOptions.GpuRecorder | ProfilerRecorderOptions.SumAllSamplesInFrame | ProfilerRecorderOptions.StartImmediately));
        }
        var corners = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Triangles Count", Most);
        yield return GameClock.WaitReal(seconds);
        double ms = 0.0;
        foreach (var r in painted)
        {
            ms += Middle(r) / 1e6;
            r.Dispose();
        }
        double triangles = Middle(corners);
        corners.Dispose();
        took((ms, triangles));
    }

    static double Middle(ProfilerRecorder r)
    {
        var all = new List<long>();
        for (int i = 0; i < r.Count; i++)
            if (r.GetSample(i).Value > 0) all.Add(r.GetSample(i).Value);
        all.Sort();
        return all.Count > 0 ? all[all.Count / 2] : 0.0;
    }

    public static IEnumerator Weigh(string name, float seconds, string[] only, System.Action<string> say)
    {
        var by = new SortedDictionary<string, Drawn>(System.StringComparer.Ordinal);
        foreach (var m in Resources.FindObjectsOfTypeAll<Material>())
        {
            if (m.shader == null || m.shader.name.StartsWith("Hidden/", System.StringComparison.Ordinal)) continue;
            if (only.Length > 0 && !System.Array.Exists(only, o => m.shader.name.Replace(" ", "").Contains(o))) continue;
            if (!by.TryGetValue(m.shader.name, out var d)) by[m.shader.name] = d = new Drawn();
            d.worn.Add(m);
        }
        var rows = new List<(string shader, double ms, double off, double triangles, int worn)>();
        (double ms, double triangles) with = default, without = default, whole = default;
        yield return Card(seconds, t => whole = t);
        foreach (var (shader, drawn) in by)
        {
            double sum = 0.0, squares = 0.0, triangles = 0.0;
            for (int round = 0; round < Rounds; round++)
            {
                drawn.Leave();
                yield return Card(seconds, t => without = t);
                drawn.Give();
                yield return Card(seconds, t => with = t);
                double less = with.ms - without.ms;
                sum += less;
                squares += less * less;
                triangles += with.triangles - without.triangles;
            }
            double mean = sum / Rounds;
            rows.Add((shader, mean, System.Math.Sqrt(System.Math.Max(squares / Rounds - mean * mean, 0.0) / (Rounds - 1)), triangles / Rounds, drawn.worn.Count));
        }
        rows.Sort((a, b) => b.ms.CompareTo(a.ms));
        say(string.Format(CultureInfo.InvariantCulture, "SHADERS {0} at {1}x{2}: what is painted {3:0.00} ms and {4:0} thousand triangles, {5} shaders left out one by one", name, Screen.width, Screen.height, whole.ms, whole.triangles / 1000.0, by.Count));
        foreach (var (shader, ms, off, triangles, worn) in rows)
            if (System.Math.Abs(ms) >= Said || triangles > 50000.0) say(string.Format(CultureInfo.InvariantCulture, "SHADERS {0} | {1:0.00} | give or take {2:0.00} | {3} | {4:0} thousand triangles | {5} materials", name, ms, off, shader, triangles / 1000.0, worn));
    }

    static void Put(string word, bool on)
    {
        string[] number = word.Split('=');
        if (number.Length == 2 && number[0] is ("picture" or "unsharpened")) CardTold.Sized(on ? int.Parse(number[1], CultureInfo.InvariantCulture) : 100, number[0] == "picture");
        else if (on) Shader.EnableKeyword(word);
        else Shader.DisableKeyword(word);
    }

    public static IEnumerator Turned(string name, string word, float seconds, System.Action<string> say)
    {
        double sum = 0.0, squares = 0.0;
        (double ms, double triangles) with = default, without = default;
        const int turns = 2 * Rounds;
        for (int round = 0; round < turns; round++)
        {
            Put(word, true);
            yield return Card(seconds, t => with = t, word.StartsWith("picture=") || word.StartsWith("unsharpened="));
            Put(word, false);
            yield return Card(seconds, t => without = t, word.StartsWith("picture=") || word.StartsWith("unsharpened="));
            double more = with.ms - without.ms;
            sum += more;
            squares += more * more;
        }
        double mean = sum / turns;
        say(string.Format(CultureInfo.InvariantCulture, "TURNS {0} at {1}x{2} | {3} costs {4:0.00} ms more, give or take {5:0.00}, of {6:0.00}", name, Screen.width, Screen.height, word, mean, System.Math.Sqrt(System.Math.Max(squares / turns - mean * mean, 0.0) / (turns - 1)), without.ms));
    }
}
