// The second look for hollows in an island's broken cliffs (brief 619): the skin one stands on, a metre a cell, is walked with the player's own measures in columns of a quarter of a metre (WalkedColumns) wherever the metre cubes leave a doubt, and what holds there still, under a lip or behind a thin wall of rock, gets fallen stones to climb out over (WedgedStones). What is found is kept with the rock.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public sealed partial class BrokenCliffs
{
    const float LookRound = 5f, WalksBy = 0.25f, UnderTheLip = 0.55f, StonesFall = 0.9f, LieLevel = 1f, UnderFloor = 0.7f, Beside = 0.75f, WholeRound = 2.2f;
    const int LooksAgain = 8, WholeFrom = 3, Widest = 3;
    WedgedStones wedged;

    sealed class Look
    {
        public Vector2 lo, hi;
        public int tries, grown;
        public List<WalkedColumns.Held> held;

        public Look(Vector2 lo, Vector2 hi, int tries, int grown)
        {
            var round = Vector2.one * (LookRound * (1 << grown));
            (this.lo, this.hi, this.tries, this.grown) = (lo - round, hi + round, tries, grown);
        }
    }

    void WedgeHollows(List<(Vector2 lo, Vector2 hi)> doubts, Func<Vector3, bool> surely)
    {
        var looks = Joined(doubts.ConvertAll(d => new Look(d.lo, d.hi, 0, 0)));
        for (int round = 0; round < LooksAgain && looks.Count > 0; round++)
        {
            var skins = SkinsOver(looks);
            LowWork.For(0, looks.Count, k => looks[k].held = Walked(looks[k], skins, looks[k].grown < Widest ? surely : null).Places());
            var touched = new HashSet<(int x, int z)>();
            looks = Joined(looks.SelectMany(l => l.held.Select(h => Mended(l, h, touched))).ToList());
            if (touched.Count > 0) Changed(touched);
        }
    }

    Look Mended(Look l, WalkedColumns.Held h, HashSet<(int x, int z)> touched)
    {
        Vector2 lo = new(h.lo.x, h.lo.z), hi = new(h.hi.x, h.hi.z);
        bool cutOff = l.grown < Widest && (lo.x < l.lo.x + 1f || lo.y < l.lo.y + 1f || hi.x > l.hi.x - 1f || hi.y > l.hi.y - 1f);
        if (cutOff) return new Look(lo, hi, l.tries, l.grown + 1);
        Wedge(h, l.tries >= WholeFrom, touched);
        return new Look(lo, hi, l.tries + 1, 0);
    }

    const float JoinedWastes = 1.2f, JoinedMost = 1600f;

    static float Wide(Vector2 lo, Vector2 hi) => (hi.x - lo.x) * (hi.y - lo.y);

    static bool WorthJoining(Look a, Look b)
    {
        float both = Wide(Vector2.Min(a.lo, b.lo), Vector2.Max(a.hi, b.hi)), larger = Mathf.Max(Wide(a.lo, a.hi), Wide(b.lo, b.hi));
        return both < JoinedWastes * larger && both < Mathf.Max(JoinedMost, larger + 1f);
    }

    static List<Look> Joined(List<Look> looks)
    {
        var all = new List<Look>();
        foreach (var next in looks)
        {
            var one = next;
            while (all.Find(o => WorthJoining(o, one)) is { } met)
            {
                all.Remove(met);
                (one.lo, one.hi, one.tries, one.grown) = (Vector2.Min(one.lo, met.lo), Vector2.Max(one.hi, met.hi), Mathf.Max(one.tries, met.tries), Mathf.Max(one.grown, met.grown));
            }
            all.Add(one);
        }
        return all;
    }

    static int ChunkOf(float v) => Mathf.FloorToInt(v / BrokenSkin.Size(1f));

    static IEnumerable<(int x, int z)> ChunksUnder(Look l, float round)
    {
        for (int z = ChunkOf(l.lo.y - round); z <= ChunkOf(l.hi.y + round); z++)
            for (int x = ChunkOf(l.lo.x - round); x <= ChunkOf(l.hi.x + round); x++) yield return (x, z);
    }

    static void Asks(Look l, (int x, int z) at, bool[] cells)
    {
        const int s = BrokenSkin.S;
        int x0 = at.x * BrokenSkin.Cells, z0 = at.z * BrokenSkin.Cells;
        int west = Mathf.Max(0, Mathf.FloorToInt(l.lo.x) - x0), east = Mathf.Min(s, Mathf.CeilToInt(l.hi.x) + 2 - x0);
        for (int j = Mathf.Max(0, Mathf.FloorToInt(l.lo.y) - z0); j < Mathf.Min(s, Mathf.CeilToInt(l.hi.y) + 2 - z0); j++)
            for (int i = west; i < east; i++) cells[j * s + i] = true;
    }

    Dictionary<(int x, int z), List<(Vector3[] at, int[] tris)>> SkinsOver(List<Look> looks)
    {
        var only = new Dictionary<(int x, int z), bool[]>();
        foreach (var l in looks)
            foreach (var at in ChunksUnder(l, 1f))
            {
                if (!only.TryGetValue(at, out var here)) only[at] = here = new bool[BrokenSkin.S * BrokenSkin.S];
                Asks(l, at, here);
            }
        var asked = new List<(int x, int y, int z)>();
        foreach (var c in BrokenSkin.Chunks(this, 1f))
            if (only.ContainsKey((c.x, c.z))) asked.Add(c);
        var made = new (Vector3[] at, int[] tris)[asked.Count];
        LowWork.For(0, made.Length, k =>
        {
            var key = new CliffKey(CliffKey.Near, asked[k].x, asked[k].y, asked[k].z);
            var (at, tris, _) = CliffPiece.Skin(this, key, out _, only[(key.x, key.z)]);
            made[k] = (at, tris);
        });
        var all = new Dictionary<(int, int), List<(Vector3[] at, int[] tris)>>();
        for (int k = 0; k < made.Length; k++)
        {
            if (!all.TryGetValue((asked[k].x, asked[k].z), out var column)) all[(asked[k].x, asked[k].z)] = column = new List<(Vector3[] at, int[] tris)>();
            column.Add(made[k]);
        }
        return all;
    }

    WalkedColumns Walked(Look l, Dictionary<(int x, int z), List<(Vector3[] at, int[] tris)>> skins, Func<Vector3, bool> surely)
    {
        var a = new WalkedColumns.Asked { cell = WalksBy, leaves = surely, lo = l.lo, hi = l.hi, ground = (x, z) => InHole(x, z) ? float.NaN : Drawn(x, z) };
        foreach (var at in ChunksUnder(l, 0f))
            foreach (var skin in skins.TryGetValue(at, out var column) ? column : new())
            {
                var solid = new WalkedColumns.Solid("rock");
                solid.Mesh(skin.at, skin.tris);
                a.solids.Add(solid);
            }
        return new WalkedColumns(a);
    }

    static IEnumerable<(int z, int x)> PostsBeside(Vector3 p)
    {
        for (int j = Mathf.CeilToInt(p.z - Beside); j <= Mathf.FloorToInt(p.z + Beside); j++)
            for (int i = Mathf.CeilToInt(p.x - Beside); i <= Mathf.FloorToInt(p.x + Beside); i++)
                if ((i - p.x) * (i - p.x) + (j - p.z) * (j - p.z) <= Beside * Beside) yield return (j, i);
    }

    void Wedge(WalkedColumns.Held h, bool whole, HashSet<(int x, int z)> touched)
    {
        var lowest = new SortedDictionary<(int z, int x), float>();
        foreach (var p in h.cells)
            foreach (var at in PostsBeside(p))
                if (!lowest.TryGetValue(at, out float had) || p.y < had) lowest[at] = p.y;
        var over = h.lip is { } lip ? (at: lip.from, high: lip.to.y) : h.enters is { } enters ? (at: enters.to, high: enters.from.y) : (at: h.at, high: h.at.y + WholeRound);
        foreach (var ((j, i), low) in lowest)
        {
            float dx = i - over.at.x, dz = j - over.at.z, to = over.high - UnderTheLip - StonesFall * Mathf.Max(0f, Mathf.Sqrt(dx * dx + dz * dz) - LieLevel);
            if (whole) to = Mathf.Max(to, low + WholeRound);
            if (to <= low + 0.1f) continue;
            wedged ??= new WedgedStones(new int[0], new float[0]);
            wedged.Wedge(i, j, low - UnderFloor, to);
            touched.Add((i >> 5, j >> 5));
        }
    }

    void Changed(HashSet<(int x, int z)> tiles)
    {
        lock (holds)
        {
            holds[CliffKey.Near] = holds[CliffKey.Near]?.But(tiles);
            holds[CliffKey.Finest] = null;
        }
        columns = new RockCubes(this);
    }
}
