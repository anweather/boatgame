using System;
using System.Collections.Generic;
using UnityEngine;

// Paving laid over a place (#1769): every stone of it worked out once from the seed, the stone's own square and what the paving is at its middle (PavingAt), so that the picture, the plants and a foot all speak of the same stones. Age wears a stone's rim round, sinks and tips it and opens the joints; want of upkeep takes stones away, first at the sides and in patches, lets earth creep in from the edge and grass into the joints, the middle of the way staying clearest. A lower upkeep takes further stones and never brings one back; age takes none. Cells is what the shader reads, four bytes a square: how high the stone stands (nought: none), its lean both ways (none: which of the eight about it stand over it, a bit each, and how deep the hollow is), and how green its joints are over how old it is, half a byte each. The paving's rows may be turned to go with a way (turn, in degrees); every place asked of it or handed out is in the mesh's own metres. DropAt is how far under the way's own level the ground lies at a place. Numbers is what a material is given, the earth and the green of the place among them, as light. Way is a corner's place in the stones' own metres and which way their rows run. Mean is what the mesh's corners carry for the far look: the share of bare earth, of green, and the age.
public sealed class PavingLaid
{
    public const float Creeps = 0.75f;

    public struct Stone
    {
        public bool held;
        public float sunk, open, green, age;
        public Vector2 tip;
        public int beside;
    }

    public readonly PavingSubstance paving;
    public readonly int seed, wide, deep;
    public readonly Vector2Int from;
    public readonly byte[] cells;
    readonly Stone[] stones;
    readonly PavingAt[] at;
    readonly Vector2[] middles;
    readonly Vector2 row;

    public PavingLaid(PavingSubstance paving, int seed, Vector2 low, Vector2 high, Func<Vector2, PavingAt> lies, float turn = 0f, Action<int, int, Action<int>> share = null)
    {
        this.paving = paving;
        this.seed = seed;
        var how = paving.laying;
        row = new Vector2(Mathf.Cos(turn * Mathf.Deg2Rad), Mathf.Sin(turn * Mathf.Deg2Rad));
        int left = int.MaxValue, right = int.MinValue, near = int.MaxValue, far = int.MinValue;
        foreach (var corner in new[] { low, high, new Vector2(low.x, high.y), new Vector2(high.x, low.y) })
        {
            var square = PavingPattern.SquareOf(how, Turned(corner));
            left = Mathf.Min(left, square.x);
            right = Mathf.Max(right, square.x);
            near = Mathf.Min(near, square.y);
            far = Mathf.Max(far, square.y);
        }
        from = new Vector2Int(left - 3, near - 3);
        wide = right + 4 - from.x;
        deep = far + 4 - from.y;
        stones = new Stone[wide * deep];
        at = new PavingAt[stones.Length];
        middles = new Vector2[stones.Length];
        cells = new byte[stones.Length * 4];
        share ??= InTurn;
        share(0, deep, j =>
        {
            for (int k = j * wide; k < (j + 1) * wide; k++) Lay(k, lies);
        });
        share(0, deep, j =>
        {
            for (int k = j * wide; k < (j + 1) * wide; k++) Keep(k);
        });
    }

    static void InTurn(int from, int to, Action<int> body)
    {
        for (int k = from; k < to; k++) body(k);
    }

    void Lay(int k, Func<Vector2, PavingAt> lies)
    {
        var own = OwnOf(k);
        var middle = PavingPattern.MiddleOf(paving.laying, own);
        middles[k] = Back(middle);
        at[k] = lies(middles[k]);
        stones[k] = Of(own, middle, at[k]);
    }

    Vector2Int OwnOf(int k) => new(from.x + k % wide, from.y + k / wide);

    Vector2 Turned(Vector2 p) => new(p.x * row.x + p.y * row.y, p.y * row.x - p.x * row.y);
    Vector2 Back(Vector2 p) => new(p.x * row.x - p.y * row.y, p.y * row.x + p.x * row.y);

    public Vector4 Way(Vector2 p)
    {
        var there = Turned(p);
        return new Vector4(there.x, there.y, row.x, row.y);
    }

    public PavingPattern.Stone Drawn(Vector2 p) => PavingPattern.At(paving.laying, Turned(p));

    public IEnumerable<(string name, Vector4 value)> Numbers(Color earth, Color green)
    {
        var how = paving.laying;
        yield return ("_PavingStone", paving.Light);
        yield return ("_PavingEarth", earth);
        yield return ("_PavingGreen", green);
        yield return ("_PavingShape", new Vector4(how.wide, how.jitter, how.corner, how.dome));
        yield return ("_PavingJoint", new Vector4(how.deep, how.jointNew, how.jointOld, 0f));
        yield return ("_PavingRim", new Vector4(how.rimNew, how.rimOld, how.openNew, how.openOld));
        yield return ("_PavingDeep", new Vector4(how.hollow, how.sinks, how.afar, 0f));
        yield return ("_PavingMap", new Vector4(from.x, from.y, wide, deep));
    }

    static float Eased(float low, float high, float v)
    {
        float t = Mathf.Clamp01((v - low) / (high - low));
        return t * t * (3f - 2f * t);
    }

    public static float GoneShare(in PavingAt here, float patch) => Eased(0.42f, 1f, 1f - here.upkeep) * Mathf.Lerp(0.66f, 0.14f, here.Trodden) * (0.2f + 1.6f * patch);

    public static float GreenShare(in PavingAt here, float patch) => Mathf.Clamp01(Eased(0.12f, 0.85f, 1f - here.upkeep) * Mathf.Lerp(1.15f, 0.16f, here.Trodden) * (0.4f + 1.1f * patch) + Eased(0.5f, 1f, here.age) * here.damp * (0.35f + 0.35f * (1f - here.upkeep)));

    static float Buried(in PavingAt here, float patch)
    {
        float bare = 1f - here.upkeep, reach = bare * bare * Creeps * (0.35f + 1.3f * patch);
        return reach < 0.02f ? 0f : 1f - Eased(0f, 1f, here.edge / reach);
    }

    Stone Of(Vector2Int own, Vector2 middle, in PavingAt here)
    {
        float Unit(int k) => Seeded.Unit(seed, own.x, own.y, k);
        float patch = PavingPattern.Drift(seed, middle / 1.15f), bare = 1f - here.upkeep, age = here.age;
        float buried = Buried(here, patch), loose = Unit(2) < Eased(0.2f, 0.6f, bare) * 0.12f ? 1f : 0f;
        var s = new Stone { green = GreenShare(here, patch), age = age };
        bool laid = here.edge > Mathf.Lerp(0f, 0.12f, Unit(9)) + 0.05f * Mathf.Sin(middle.x * 2.3f + middle.y * 1.9f);
        s.held = laid && Unit(1) >= GoneShare(here, patch);
        float settles = age * age * Mathf.Lerp(0.42f, 0.95f, bare) * (0.15f + 0.85f * Unit(3) * Unit(3));
        s.sunk = Mathf.Clamp01(Mathf.Max(settles, buried * (0.75f + 0.35f * Unit(3))));
        s.tip = new Vector2(Unit(4) - 0.5f, Unit(5) - 0.5f) * Mathf.Min(2f, 0.14f + 1.1f * age * age + 0.9f * loose);
        s.open = laid ? (0.3f + 0.7f * Unit(6)) * (1f - 0.8f * buried) : 0f;
        return s;
    }

    static readonly Vector2Int[] About = { new(-1, -1), new(0, -1), new(1, -1), new(-1, 0), new(1, 0), new(-1, 1), new(0, 1), new(1, 1) };

    void Keep(int k)
    {
        ref var s = ref stones[k];
        var own = OwnOf(k);
        for (int b = 0; b < 8; b++)
            if (Find(own + About[b], out int other) && stones[other].held && stones[other].sunk < 0.6f) s.beside |= 1 << b;
        byte Of(float share) => (byte)Mathf.RoundToInt(Mathf.Clamp01(share) * 255f);
        cells[k * 4] = s.held ? (byte)(255 - Mathf.RoundToInt(s.sunk * 254f)) : (byte)0;
        cells[k * 4 + 1] = s.held ? Of(s.tip.x * 0.5f + 0.5f) : (byte)s.beside;
        cells[k * 4 + 2] = s.held ? Of(s.tip.y * 0.5f + 0.5f) : Of(s.open);
        cells[k * 4 + 3] = (byte)(Mathf.RoundToInt(s.green * 15f) * 16 + Mathf.RoundToInt(s.age * 15f));
    }

    bool Find(Vector2Int own, out int k)
    {
        int i = own.x - from.x, j = own.y - from.y;
        k = j * wide + i;
        return i >= 0 && j >= 0 && i < wide && j < deep;
    }

    public int Count => stones.Length;
    public Stone this[int k] => stones[k];
    public PavingAt Lies(int k) => at[k];
    public Vector2 Middle(int k) => middles[k];

    public bool StoneAt(Vector2 p, out Stone stone, out float inside)
    {
        var here = Drawn(p);
        inside = here.inside;
        stone = default;
        if (!Find(here.own, out int k)) return false;
        stone = stones[k];
        return true;
    }

    public float DropAt(Vector2 p)
    {
        if (!StoneAt(p, out var s, out float inside)) return 0f;
        var how = paving.laying;
        if (s.held) return s.sunk * how.sinks + (inside < how.Joint(s.age) ? how.Open(s.age) : 0f);
        return s.open * how.hollow;
    }

    public static (float earth, float green, float age) Mean(in PavingAt here)
    {
        float buried = Buried(here, 0.5f);
        return (Mathf.Clamp01(Mathf.Max(GoneShare(here, 0.5f), buried)), GreenShare(here, 0.5f), here.age);
    }

    public IEnumerable<PavingGrowth> Growths() => PavingGrowth.On(this, 0, Count);
    public IEnumerable<PavingGrowth> GrowthsOf(int row) => PavingGrowth.On(this, row * wide, (row + 1) * wide);

    internal bool Neighbour(int k, int b, out int other) => Find(OwnOf(k) + About[b], out other);
    internal float Unit(int k, int n) => Seeded.Unit(seed, OwnOf(k).x, OwnOf(k).y, n);
}
