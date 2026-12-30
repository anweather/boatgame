using System;
using System.Collections.Generic;
using UnityEngine;

// What is heard on the castle island between one moment and the next (#1823), as plain sums of the world's clock, the hour, the wind and where the ears are, so everybody hears the same: canes that knock in the bamboo as the wind leans on them, the spout that tips and knocks (CastleSpout), the temple's bell at dusk, frogs in the flooded fields from evening on, crows on the high trees before dark. Each from its place; the sound module dulls it by hill and wall. Its recipes: Sound/CastleRecipes.
public sealed class CastleHeard
{
    public const string Bamboo = "Castle: bamboo", Pours = "Castle: spout pours", Knocks = "Castle: spout knocks", Bell = "Castle: bell", Frogs = "Castle: frogs", Crow = "Castle: crow";
    public const int Takes = 3, Singing = 5, Crows = 5, Strokes = 7;
    public const float BambooNear = 4f, BambooFar = 85f, SpoutNear = 5f, SpoutFar = 120f, BellNear = 45f, BellFar = 1100f, FrogNear = 5f, FrogFar = 95f, CrowNear = 20f, CrowFar = 420f, SoundSpeed = 343f;
    public const float BellFrom = 17.6f, BellEvery = 0.22f, CrowsFrom = 16.2f, CrowsTill = 18.2f, FrogsFrom = 17.2f, FrogsTill = 4.5f, Shy = 4.5f;
    public const double BambooSlot = 0.7, FrogSlot = 3.4, CrowSlot = 6.5;
    const float Grove = 14f, Pool = 11f;

    public struct Heard
    {
        public string name;
        public Vector3 at;
        public float loud, pitch, near, far, late;
    }

    public readonly List<(Vector3 at, int canes)> groves = new();
    public readonly List<Vector3> pools = new(), perches = new();
    public readonly Vector3 bell, spout;

    public static IEnumerable<string> Names
    {
        get
        {
            foreach (string one in new[] { Bamboo, Frogs, Crow })
                for (int k = 1; k <= Takes; k++) yield return $"{one} {k}";
            foreach (string one in new[] { Pours, Knocks, Bell }) yield return one;
        }
    }

    public CastleHeard(CastleIsle isle)
    {
        (bell, spout) = (isle.bell, isle.spout.at + Vector3.up * CastleSpout.High);
        var canes = new Dictionary<(int, int), (Vector3 sum, int many)>();
        foreach (var s in isle.woods.all)
        {
            if (s.when == CastleIsleWoods.Before) continue;
            if (s.tree == CastleIsleTree.Bamboo)
            {
                var cell = (Mathf.FloorToInt(s.at.x / Grove), Mathf.FloorToInt(s.at.z / Grove));
                var had = canes.TryGetValue(cell, out var known) ? known : default;
                canes[cell] = (had.sum + s.at, had.many + 1);
            }
            else if (s.tree is CastleIsleTree.BlackPine or CastleIsleTree.Camphor && s.at.y > 14f && perches.TrueForAll(p => (p - s.at).magnitude > 75f)) perches.Add(s.at + Vector3.up * (CastlePlants.High(s.tree) * s.size * 0.9f));
        }
        foreach (var (_, (sum, many)) in canes) if (many > 2) groves.Add((sum / many + Vector3.up * 2.5f, many));
        foreach (var (at, _) in isle.land.fields.planted) if (pools.TrueForAll(p => (p - at).magnitude > Pool)) pools.Add(at);
    }

    static float U(long n, int which, int salt) => Seeded.Unit((int)(n % 1000003L), which, 18230 + salt);

    static bool Between(float hour, float from, float till) => from < till ? hour >= from && hour < till : hour >= from || hour < till;

    static IEnumerable<long> Slots(double from, double to, double each, double shift)
    {
        for (long n = (long)Math.Floor((from - shift) / each) + 1; n * each + shift <= to; n++) yield return n;
    }

    public void Now(double from, double to, float hourFrom, float hourTo, Vector3 ear, float wind, List<Heard> heard)
    {
        Canes(from, to, ear, wind, heard);
        Spout(from, to, ear, heard);
        Rung(hourFrom, hourTo, ear, heard);
        if (Between(hourTo, FrogsFrom, FrogsTill)) Frogged(from, to, ear, hourTo, heard);
        if (Between(hourTo, CrowsFrom, CrowsTill)) Crowed(from, to, ear, heard);
    }

    public static float Stirs(float wind, int grove, double world) => Mathf.Clamp01((wind * (1f + 0.55f * Mathf.Sin((float)(world % 5000.0) * 0.31f + grove * 1.7f)) - 1.8f) / 11f);

    void Canes(double from, double to, Vector3 ear, float wind, List<Heard> heard)
    {
        for (int g = 0; g < groves.Count; g++)
        {
            var (at, many) = groves[g];
            if ((at - ear).magnitude > BambooFar) continue;
            foreach (long n in Slots(from, to, BambooSlot, 0.37 * g))
            {
                float stirs = Stirs(wind, g, n * BambooSlot);
                if (U(n, g, 1) > stirs * 0.12f * Mathf.Clamp01(many / 9f)) continue;
                var there = at + new Vector3(U(n, g, 2) - 0.5f, 0.5f * U(n, g, 3), U(n, g, 4) - 0.5f) * Grove;
                heard.Add(new Heard { name = $"{Bamboo} {1 + (int)(U(n, g, 5) * 2.999f)}", at = there, loud = (0.16f + 0.4f * stirs) * (0.55f + 0.45f * U(n, g, 6)), pitch = 0.8f + 0.45f * U(n, g, 7), near = BambooNear, far = BambooFar, late = (float)BambooSlot * 0.9f * U(n, g, 8) });
            }
        }
    }

    void Spout(double from, double to, Vector3 ear, List<Heard> heard)
    {
        if ((spout - ear).magnitude > SpoutFar) return;
        foreach (long n in Slots(from, to, CastleSpout.Every, CastleSpout.PoursAt + 0.3)) heard.Add(new Heard { name = Pours, at = spout, loud = 0.3f, pitch = 0.95f + 0.1f * U(n, 0, 11), near = 2.5f, far = 40f });
        foreach (long n in Slots(from, to, CastleSpout.Every, CastleSpout.KnocksAt)) heard.Add(new Heard { name = Knocks, at = spout, loud = 0.6f, pitch = 0.98f + 0.04f * U(n, 0, 12), near = SpoutNear, far = SpoutFar });
    }

    void Rung(float from, float to, Vector3 ear, List<Heard> heard)
    {
        if (to < from || to - from > 0.5f) return;
        for (int k = 0; k < Strokes; k++)
        {
            float at = BellFrom + BellEvery * k;
            if (from >= at || to < at) continue;
            heard.Add(new Heard { name = Bell, at = bell, loud = 0.8f * (0.93f + 0.07f * U(k, 0, 21)), pitch = 1f, near = BellNear, far = BellFar, late = (bell - ear).magnitude / SoundSpeed });
        }
    }

    readonly List<(float far, int pool)> near = new();

    void Frogged(double from, double to, Vector3 ear, float hour, List<Heard> heard)
    {
        near.Clear();
        for (int p = 0; p < pools.Count; p++)
        {
            float far = (pools[p] - ear).magnitude;
            if (far > Shy && far < FrogFar) near.Add((far, p));
        }
        near.Sort((a, b) => a.far.CompareTo(b.far));
        float awake = Mathf.Clamp01((Mathf.Repeat(hour - FrogsFrom, 24f) + 0.15f) / 1.2f);
        for (int k = 0; k < Mathf.Min(near.Count, Singing); k++)
        {
            int p = near[k].pool;
            foreach (long n in Slots(from, to, FrogSlot, FrogSlot * U(p, 1, 31)))
            {
                bool bout = U(n / 7, p, 32) < 0.72f * awake;
                if (!bout || U(n, p, 33) > 0.86f) continue;
                heard.Add(new Heard { name = $"{Frogs} {1 + p % Takes}", at = pools[p] + new Vector3(U(p, 2, 34) - 0.5f, 0f, U(p, 3, 35) - 0.5f) * 6f, loud = 0.24f + 0.12f * U(n, p, 36), pitch = 0.88f + 0.24f * U(p, 4, 37), near = FrogNear, far = FrogFar, late = 0.4f * U(n, p, 38) });
            }
        }
    }

    void Crowed(double from, double to, Vector3 ear, List<Heard> heard)
    {
        if (perches.Count == 0) return;
        foreach (long n in Slots(from, to, CrowSlot, 0.0))
        {
            if (U(n, 0, 41) > 0.7f) continue;
            var at = perches[(int)(U(n, 0, 42) * (Mathf.Min(perches.Count, Crows) - 0.001f))];
            if ((at - ear).magnitude > CrowFar) continue;
            heard.Add(new Heard { name = $"{Crow} {1 + (int)(U(n, 0, 43) * 2.999f)}", at = at, loud = 0.5f + 0.2f * U(n, 0, 44), pitch = 0.92f + 0.14f * U(n, 0, 45), near = CrowNear, far = CrowFar, late = (float)CrowSlot * 0.5f * U(n, 0, 46) + (at - ear).magnitude / SoundSpeed });
        }
    }
}
