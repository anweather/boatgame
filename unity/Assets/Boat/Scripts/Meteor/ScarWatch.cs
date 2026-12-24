// The watch over the fresh scars near an eye as plain rules (#1661, played by ScarsInPlay): stepped on the world's clock, it says what is heard now (the crack, the rattle, a pebble, a block striking), which stones are in the air and where, and which block strikes the heap in this step. A jump of the clock (a load, a passage slept through) lets nothing fall late.
using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class ScarWatch
{
    public const float Reach = 420f, PebblesSeen = 160f, MostGap = 30f, PebblesLie = 4f, CrackLoud = 0.8f, PebbleLoud = 0.45f, PebbleFar = 140f, RockLitres = 1.2f, Presses = 900f, Splashes = 0.3f;
    public const int MostPatches = 14, MostStones = 48;

    public readonly struct Watched
    {
        public readonly Vector3 middle;
        public readonly FreshScar scar;
        public readonly Func<float, float, float, float> top;

        public Watched(Vector3 middle, FreshScar scar, Func<float, float, float, float> top) => (this.middle, this.scar, this.top) = (middle, scar, top);

        public Vector3 Place => middle + scar.middle;
    }

    public readonly struct Heard
    {
        public readonly string name;
        public readonly Vector3 at;
        public readonly float loud, pitch, near, far;

        public Heard(string name, Vector3 at, float loud, float pitch, float near, float far) => (this.name, this.at, this.loud, this.pitch, this.near, this.far) = (name, at, loud, pitch, near, far);
    }

    public readonly struct Stone
    {
        public readonly Watched on;
        public readonly ScarFall fall;
        public readonly float since;
        public readonly Vector3 at;
        public readonly bool lands;

        public Stone(Watched on, ScarFall fall, float since, Vector3 at, bool lands) => (this.on, this.fall, this.since, this.at, this.lands) = (on, fall, since, at, lands);

        public Vector3 InWorld => on.middle + at;
    }

    readonly List<Watched> near = new();
    readonly List<(Watched on, ScarFall fall, float[] levels)> falling = new();
    readonly Dictionary<FreshScar, (double at, float[] levels)> lying = new();
    readonly List<ScarFall> due = new();
    public readonly List<Heard> heard = new();
    public readonly List<Stone> stones = new();
    double seenTo = double.NaN;

    public int Near => near.Count;

    public void Clear() => near.Clear();

    public bool Take(Vector3 middle, FreshScar scar, Func<float, float, float, float> top, Vector3 eye)
    {
        if ((middle + scar.foot - eye).sqrMagnitude >= Reach * Reach) return false;
        near.Add(new Watched(middle, scar, top));
        return true;
    }

    public void Step(double now, Vector3 eye, Func<Vector3, float> stirred, Vector3 struckBy, double struckAt)
    {
        double before = seenTo;
        seenTo = now;
        heard.Clear();
        stones.Clear();
        if (near.Count == 0 && falling.Count == 0) return;
        if (double.IsNaN(before) || now < before || now - before >= MostGap)
        {
            falling.Clear();
            before = now;
        }
        else
            foreach (var on in near) Falls(on, before, now, eye, stirred(on.Place), struckBy, struckAt);
        foreach (var on in near)
        {
            var last = ScarFalls.LastBlock(on.scar, now);
            if (now - last.at > last.Lasts) Lay(on, last, LevelsOf(on, last), last.Lasts, false);
        }
        for (int k = falling.Count - 1; k >= 0; k--)
        {
            var (on, fall, levels) = falling[k];
            float since = (float)(now - fall.at), was = (float)(before - fall.at);
            Lay(on, fall, levels, since, fall.block && was < fall.drops && since >= fall.drops);
            if (since >= fall.Lasts + (fall.block ? 0f : PebblesLie)) falling.RemoveAt(k);
        }
    }

    float[] LevelsOf(in Watched on, in ScarFall block)
    {
        if (lying.TryGetValue(on.scar, out var had) && had.at == block.at) return had.levels;
        var levels = block.Under(on.top);
        lying[on.scar] = (block.at, levels);
        return levels;
    }

    void Lay(in Watched on, in ScarFall fall, float[] levels, float since, bool lands)
    {
        var at = fall.Place(since, levels);
        var stone = new Stone(on, fall, since, at, lands);
        stones.Add(stone);
        if (lands) heard.Add(new Heard(ScarHeard.Block, stone.InWorld, 1f, 1.15f - 0.25f * fall.size, 10f, Reach));
    }

    void Falls(in Watched on, double before, double now, Vector3 eye, float stirred, Vector3 struckBy, double struckAt)
    {
        var block = ScarFalls.NextBlock(on.scar, before);
        if (Passed(block.at - ScarFalls.WarnsBefore, before, now)) heard.Add(new Heard(ScarHeard.Crack, on.Place, CrackLoud, 1f, 12f, Reach));
        if (Passed(block.at - ScarFalls.SecondCrack, before, now)) heard.Add(new Heard(ScarHeard.Crack, on.Place, 1f, 0.85f, 12f, Reach));
        if (block.at <= now) falling.Add((on, block, LevelsOf(on, block)));
        due.Clear();
        ScarFalls.Pebbles(on.scar, before, now, stirred, due);
        ScarFalls.Rattle(on.scar, before, now, due);
        ScarFalls.Shaken(on.scar, struckAt, struckBy - on.middle, before, now, due);
        foreach (var fall in due)
        {
            heard.Add(new Heard(ScarHeard.Pebble, on.Place, PebbleLoud, 1.3f - 3f * fall.size, 5f, PebbleFar));
            if ((on.Place - eye).sqrMagnitude < PebblesSeen * PebblesSeen && falling.Count < MostStones) falling.Add((on, fall, fall.Under(on.top)));
        }
    }

    static bool Passed(double at, double before, double now) => at > before && at <= now;

    public static bool OnDeck(Vector3 onBoat, float beam, float length, float size) => Mathf.Abs(onBoat.x) <= 0.5f * beam + size && Mathf.Abs(onBoat.z) <= 0.5f * length + size;

    public static int Patches(float size) => Mathf.CeilToInt(MostPatches * size);
}
