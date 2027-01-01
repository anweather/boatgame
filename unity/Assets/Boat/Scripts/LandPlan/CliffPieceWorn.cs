// A chunk of worn land's rock made light enough to stand among many (#1770): far skins with wide faces, the seams between chunks (SkinSeams) and the line where turf ends thinned with them, no face turned far from the way it looked, and the curtains hung with a low edge of few points that stays inside the stone. What a foot stands on and the dark inside are taken before the last thinning, as fine as they were. Near rock, within CliffChunks.WornWithin of the eye, stays as it was.
using System;
using System.Collections.Generic;
using UnityEngine;

public sealed partial class CliffPiece
{
    static readonly float[] WornSlack = { 1.6f, 0.55f, 0.2f, 0.045f }, WornSeams = { 2.6f, 0.4f, 0.12f, 0.05f }, WornStood = { 0.6f, 0.22f, 0.09f, 0.04f };
    const float OfTurf = 0.6f, OnTheTurf = 0.3f;
    const float FacesTurn = 0.7f;

    const float WornStonesAfar = 2.6f;

    static LightSkin Today(BrokenCliffs of, CliffKey key, BrokenSkin skin, Vector3[] at, int[] tris, bool[] edge)
    {
        for (int f = 0; f < skin.faces.Count; f++)
        {
            if (!Turfed(of, skin.faces[f], FaceWay(at, tris, f).normalized)) continue;
            for (int c = 0; c < 3; c++) edge[tris[3 * f + c]] = true;
        }
        var light = new LightSkin(at, tris, v => edge[v]);
        light.Down(Slack[key.level] * (of.layers?.page.masses?.slack ?? 1f));
        return light;
    }

    static LightSkin Worn(BrokenCliffs of, CliffKey key, BrokenSkin skin, Vector3[] at, int[] tris, bool[] edge, bool stands, out (Vector3[] at, int[] tris)? stood)
    {
        var light = Unworn(of, skin, at, tris, edge);
        stood = null;
        if (stands && key.level != CliffKey.Finest) stood = Stood(of, key, skin, at, tris, light);
        light.turns = FacesTurn;
        Lightened(of, key, skin, at, tris, light, WornSlack[key.level], WornSeams[key.level]);
        return light;
    }

    static LightSkin Unworn(BrokenCliffs of, BrokenSkin skin, Vector3[] at, int[] tris, bool[] edge)
    {
        return new LightSkin(at, tris, v => edge[v], eased: Eased, kinds: TurfOf(of, skin.faces, at, tris));
        float Eased(Vector3 p) => Mathf.Abs(p.y - of.Drawn(p.x, p.z)) < OnTheTurf ? OfTurf : 1f;
    }

    static (Vector3[] at, int[] tris) Stood(BrokenCliffs of, CliffKey key, BrokenSkin skin, Vector3[] at, int[] tris, LightSkin light)
    {
        Lightened(of, key, skin, at, tris, light, WornStood[key.level], WornStood[key.level]);
        return light.Now();
    }

    static void Lightened(BrokenCliffs of, CliffKey key, BrokenSkin skin, Vector3[] at, int[] tris, LightSkin light, float slack, float ofSeams)
    {
        var seams = new SkinSeams(of, at, tris, skin.seams, ofSeams, key.Cell);
        seams.Leave(light);
        light.Down(slack);
        seams.Leave(light);
        seams.Straighten(light);
        light.Down(slack);
    }

    public static (Vector3[] at, int[] tris) Underfoot(BrokenCliffs of, CliffKey key)
    {
        if (of.shut && key.level != CliffKey.Finest)
        {
            var (skin, all, faces, edge) = Begun(of, key, null);
            return Stood(of, key, skin, all, faces, Unworn(of, skin, all, faces, edge));
        }
        var (at, tris, _) = Skin(of, key, out _, out var stood, true);
        return stood ?? (at, tris);
    }

    static bool[] TurfOf(BrokenCliffs of, List<StoneFace> faces, Vector3[] at, int[] tris)
    {
        var turf = new bool[faces.Count];
        for (int f = 0; f < turf.Length; f++) turf[f] = Turfed(of, faces[f], FaceWay(at, tris, f).normalized);
        return turf;
    }

    static void HungInLines(BrokenCliffs of, BrokenCliffs.Seen seen, Making[] parts, bool[] turfs, int[] tris, int[] place, Dictionary<(int, int), int> edges, Vector3[] outward, float cell, bool hidden)
    {
        var next = new Dictionary<(int part, int corner), int>();
        var led = new HashSet<(int, int)>();
        var hung = new List<(int part, int a, int b, int va, int vb)>();
        foreach (var ((a, b), c) in edges)
        {
            int part = turfs[c / 3] ? 1 : 0, from = place[c], to = place[c - c % 3 + (c + 1) % 3];
            if (!next.TryAdd((part, from), hung.Count)) next[(part, from)] = -1;
            led.Add((part, to));
            hung.Add((part, from, to, a, b));
        }
        var done = new bool[hung.Count];
        for (int k = 0; k < hung.Count; k++)
            if (!led.Contains((hung[k].part, hung[k].a))) Follow(k);
        for (int k = 0; k < hung.Count; k++)
            if (!done[k]) Follow(k);
        void Follow(int k)
        {
            var line = new List<int> { hung[k].a };
            var on = new List<int> { hung[k].va };
            for (int e = k; e >= 0 && !done[e]; e = next.GetValueOrDefault((hung[e].part, hung[e].b), -1))
            {
                done[e] = true;
                line.Add(hung[e].b);
                on.Add(hung[e].vb);
            }
            parts[hung[k].part].HangThin(of, seen, line, i => outward[on[i]].normalized, cell, hidden);
        }
    }

    sealed partial class Making
    {
        public void HangThin(BrokenCliffs of, BrokenCliffs.Seen seen, List<int> line, Func<int, Vector3> past, float cell, bool hidden)
        {
            const int Every = 5;
            int Low(int k) => Under(of, seen, line[k], past(k), cell, hidden);
            bool Inside(Vector3 a, Vector3 b) => of.At(a * 0.75f + b * 0.25f, seen, out _) != RockSide.Air && of.At((a + b) * 0.5f, seen, out _) != RockSide.Air && of.At(a * 0.25f + b * 0.75f, seen, out _) != RockSide.Air;
            void Lay(int from, int to)
            {
                int first = Low(from), last = Low(to);
                for (int k = from + 1; k <= to; k++) Outward(line[k], line[k - 1], first, WayOf(line[k - 1]) + WayOf(line[k]) + past(k - 1) + past(k));
                Outward(line[to], first, last, WayOf(line[from]) + WayOf(line[to]) + past(from) + past(to));
            }
            for (int from = 0; from < line.Count - 1;)
            {
                int to = Mathf.Min(line.Count - 1, from + Every);
                for (; to > from + 1; to--)
                {
                    Vector3 first = corners[Low(from)].at;
                    bool whole = Inside(first, corners[Low(to)].at);
                    for (int k = from + 1; k <= to && whole; k++) whole = Inside(first, corners[line[k]].at);
                    if (whole) break;
                }
                Lay(from, to);
                from = to;
            }
        }
    }
}
