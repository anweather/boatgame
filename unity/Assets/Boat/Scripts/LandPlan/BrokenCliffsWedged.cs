// The second look for hollows in an island's broken cliffs (brief 619): the skin one stands on, a metre a cell, is walked with the player's own measures in columns of a quarter of a metre (WalkedColumns) wherever the metre cubes leave a doubt, and what holds there still, under a lip or behind a thin wall of rock, gets fallen stones to climb out over (WedgedStones). It takes seconds, so it waits until the island stands and is seen from afar in its 4 m rock (LookAgain, asked by CliffsLater); what is found is kept with the rock, and is laid at that same moment when the rock is read from its file, so what was set down before it lies the same.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public sealed partial class BrokenCliffs
{
    const float LookRound = 5f, WalksBy = 0.25f, UnderTheLip = 0.55f, StonesFall = 0.9f, LieLevel = 1f, UnderFloor = 0.7f, Beside = 0.75f, WholeRound = 2.2f, GullyFrom = 150f, StairMost = 6f, UnderAStreet = 0.35f;
    const int LooksAgain = 10, LooksInMasses = 30, WholeFrom = 3, Widest = 3, WidestForSmall = 1;
    const string Rock = "rock";
    volatile WedgedStones wedged;
    WedgedStones found;
    Func<StandsOnRock, (List<Look> looks, Func<Vector3, bool> surely)> doubted;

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

        public void OnWholeMetres()
        {
            (lo.x, lo.y) = (Mathf.Floor(lo.x), Mathf.Floor(lo.y));
            (hi.x, hi.y) = (Mathf.Ceil(hi.x), Mathf.Ceil(hi.y));
        }
    }

    internal bool StonesLaid(float x, float z, out float under)
    {
        under = NoHeap;
        if (layers?.masses == null || pockets == null && wedged == null) return false;
        if (pockets != null) under = pockets.At(x, z);
        return wedged != null || under > NoHeap;
    }

    internal bool Wedged(float x, float y, float z) => wedged != null && wedged.Holds(x, y, z);

    StandsOnRock standing;

    public void LookAgain(Func<StandsOnRock> stands = null)
    {
        if (found != null)
        {
            wedged = found;
            found = null;
            Changed(wedged.Tiles());
            LetNearGo();
        }
        if (doubted == null) return;
        standing = stands?.Invoke();
        var (looks, surely) = doubted(standing);
        if (layers?.masses != null) AmongItsStones(() => WedgeInMasses(Joined(looks), surely));
        else WedgeHollows(Joined(looks), surely, new());
        WalkedColumns.LetGo();
        doubted = null;
        standing = null;
        ForgetLowest();
        LetNearGo();
    }

    KnownTiles<CliffStone> lain;

    void AmongItsStones(Action look)
    {
        (lain, stones) = (stones, new KnownTiles<CliffStone>(stones));
        try { look(); }
        finally { (stones, lain) = (lain, null); }
    }

    const int EveryWay = 4, WholePasses = 3 * EveryWay;

    static Vector2 Beginning(int pass) => new Vector2(pass & 1, (pass & 1) ^ (pass >> 1 & 1)) * (0.5f * WalksBy);

    void WedgeInMasses(List<Look> looks, Func<Vector3, bool> surely)
    {
        var kept = new Dictionary<(int x, int z), List<WalkedColumns.Solid>>();
        LayWaysOutOfCraters(surely, kept);
        var since = new HashSet<(int x, int z)>[EveryWay];
        for (int pass = 0; pass < WholePasses; pass++)
        {
            var had = since[pass % EveryWay];
            var again = (had == null ? looks : looks.FindAll(l => ChunksUnder(l.lo, l.hi, 1f).Any(had.Contains))).ConvertAll(l => new Look(l.lo + Vector2.one * LookRound, l.hi - Vector2.one * LookRound, 0, 0));
            since[pass % EveryWay] = new HashSet<(int x, int z)>();
            var changed = WedgeHollows(again, surely, kept, Beginning(pass % EveryWay));
            for (int way = 0; way < EveryWay; way++) since[way]?.UnionWith(changed);
            if (pass >= EveryWay - 1 && since.All(s => s.Count == 0)) return;
        }
    }

    HashSet<(int x, int z)> WedgeHollows(List<Look> looks, Func<Vector3, bool> surely, Dictionary<(int x, int z), List<WalkedColumns.Solid>> kept, Vector2 begins = default)
    {
        var all = new HashSet<(int x, int z)>();
        for (int round = 0; round < (layers?.masses != null ? LooksInMasses : LooksAgain) && looks.Count > 0; round++)
        {
            if (layers?.masses != null) foreach (var l in looks) l.OnWholeMetres();
            var skins = layers?.masses != null ? WholeSkinsOver(looks, kept) : SkinsOver(looks);
            LowWork.For(0, looks.Count, k => looks[k].held = Walked(looks[k], skins, surely, begins, WalksBy).Places());
            if (standing != null) foreach (var l in looks) l.held.RemoveAll(h => !h.by.Contains(Rock));
            if (begins != default) LetFalseAlarmsGo(looks, surely, kept);
            var touched = new HashSet<(int x, int z)>();
            var more = new WedgedStones(wedged);
            var held = looks.SelectMany(l => l.held.Select(h => (l, h))).ToList();
            looks = Joined((layers?.masses != null ? EachOnce(held) : held).Select(f => Mended(f.l, f.h, more, touched)).Where(l => l != null).ToList());
            if (touched.Count == 0) continue;
            wedged = more;
            Changed(touched);
            foreach (var (x, z) in touched)
                for (int c = 0; c < 9; c++)
                {
                    kept.Remove((x + c % 3 - 1, z + c / 3 - 1));
                    all.Add((x + c % 3 - 1, z + c / 3 - 1));
                }
        }
        return all;
    }

    const float CloserRound = 6f, CloserLeast = 0.25f, HoldsTwice = 0.3f;

    void LetFalseAlarmsGo(List<Look> looks, Func<Vector3, bool> surely, Dictionary<(int x, int z), List<WalkedColumns.Solid>> kept)
    {
        foreach (var l in looks) l.held.RemoveAll(h => h.area > GullyFrom || l.grown >= WidestForSmall && CutOff(l, h));
        var asked = looks.SelectMany(l => l.held.Where(h => !CutOff(l, h)).Select(h => (l, h, close: Close(h)))).ToList();
        var skins = WholeSkinsOver(asked.ConvertAll(a => a.close), kept);
        const float Cell = 0.5f * WalksBy;
        LowWork.For(0, asked.Count, k => asked[k].close.held = Walked(asked[k].close, skins, surely, default, Cell).Places(Mathf.RoundToInt(CloserLeast / (Cell * Cell))));
        foreach (var (l, h, close) in asked)
            if (!close.held.Exists(o => Meet(o, h, HoldsTwice))) l.held.Remove(h);
    }

    static Look Close(WalkedColumns.Held h)
    {
        var round = Vector2.one * (CloserRound - LookRound);
        return new Look(new Vector2(h.lo.x, h.lo.z) - round, new Vector2(h.hi.x, h.hi.z) + round, 0, 0);
    }

    static bool CutOff(Look l, WalkedColumns.Held h) => h.lo.x < l.lo.x + 1f || h.lo.z < l.lo.y + 1f || h.hi.x > l.hi.x - 1f || h.hi.z > l.hi.y - 1f;

    static bool Meet(WalkedColumns.Held a, WalkedColumns.Held b, float by = 0f) => a.lo.x <= b.hi.x + by && b.lo.x <= a.hi.x + by && a.lo.z <= b.hi.z + by && b.lo.z <= a.hi.z + by && a.lo.y <= b.hi.y + by && b.lo.y <= a.hi.y + by;

    static List<(Look l, WalkedColumns.Held h)> EachOnce(List<(Look l, WalkedColumns.Held h)> found)
    {
        var once = new List<(Look l, WalkedColumns.Held h)>();
        foreach (var f in found.OrderBy(f => CutOff(f.l, f.h) ? 1 : 0).ThenByDescending(f => f.h.area).ThenBy(f => f.h.at.x).ThenBy(f => f.h.at.z).ThenByDescending(f => f.l.tries))
            if (!once.Exists(o => Meet(o.h, f.h))) once.Add(f);
        return once;
    }

    Look Mended(Look l, WalkedColumns.Held h, WedgedStones more, HashSet<(int x, int z)> touched)
    {
        Vector2 lo = new(h.lo.x, h.lo.z), hi = new(h.hi.x, h.hi.z);
        bool cutOff = CutOff(l, h);
        if (cutOff && l.grown < Widest) return new Look(lo, hi, l.tries, l.grown + 1);
        if (cutOff && standing != null) return null;
        bool laid = Wedge(h, l.tries >= WholeFrom, more, touched);
        return !laid && layers?.masses != null && l.tries > WholeFrom ? null : new Look(lo, hi, l.tries + 1, 0);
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

    static IEnumerable<(int x, int z)> ChunksUnder(Look l, float round) => ChunksUnder(l.lo, l.hi, round);

    static IEnumerable<(int x, int z)> ChunksUnder(Vector2 lo, Vector2 hi, float round)
    {
        for (int z = ChunkOf(lo.y - round); z <= ChunkOf(hi.y + round); z++)
            for (int x = ChunkOf(lo.x - round); x <= ChunkOf(hi.x + round); x++) yield return (x, z);
    }

    Dictionary<(int x, int z), List<WalkedColumns.Solid>> WholeSkinsOver(List<Look> looks, Dictionary<(int x, int z), List<WalkedColumns.Solid>> kept)
    {
        var wanted = new HashSet<(int x, int z)>(looks.SelectMany(l => ChunksUnder(l, 1f)).Where(at => !kept.ContainsKey(at)));
        if (wanted.Count == 0) return kept;
        foreach (var at in wanted) kept[at] = new List<WalkedColumns.Solid>();
        var asked = BrokenSkin.Chunks(this, 1f).Where(c => wanted.Contains((c.x, c.z))).ToList();
        var made = new WalkedColumns.Solid[asked.Count];
        LowWork.For(0, made.Length, k =>
        {
            var solid = CliffSolid.Made(this, new CliffKey(CliffKey.Near, asked[k].x, asked[k].y, asked[k].z));
            made[k] = new WalkedColumns.Solid(Rock, solid.tris.Length);
            made[k].Mesh(solid.at, solid.tris);
            foreach (var stone in solid.stones) Stand(stone, made[k]);
        });
        for (int k = 0; k < made.Length; k++) kept[(asked[k].x, asked[k].z)].Add(made[k]);
        return kept;
    }

    static void Stand(CliffStone stone, WalkedColumns.Solid on)
    {
        var (at, tris) = CliffSolid.Shape(stone.shape);
        on.Mesh(Array.ConvertAll(at, stone.Place), tris);
    }

    static void Asks(Look l, (int x, int z) at, bool[] cells)
    {
        const int s = BrokenSkin.S;
        int x0 = at.x * BrokenSkin.Cells, z0 = at.z * BrokenSkin.Cells;
        int west = Mathf.Max(0, Mathf.FloorToInt(l.lo.x) - x0), east = Mathf.Min(s, Mathf.CeilToInt(l.hi.x) + 2 - x0);
        for (int j = Mathf.Max(0, Mathf.FloorToInt(l.lo.y) - z0); j < Mathf.Min(s, Mathf.CeilToInt(l.hi.y) + 2 - z0); j++)
            for (int i = west; i < east; i++) cells[j * s + i] = true;
    }

    Dictionary<(int x, int z), List<WalkedColumns.Solid>> SkinsOver(List<Look> looks)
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
        var made = new WalkedColumns.Solid[asked.Count];
        LowWork.For(0, made.Length, k =>
        {
            var key = new CliffKey(CliffKey.Near, asked[k].x, asked[k].y, asked[k].z);
            var (at, tris, _) = CliffPiece.Skin(this, key, out _, only[(key.x, key.z)]);
            made[k] = new WalkedColumns.Solid(Rock, tris.Length);
            made[k].Mesh(at, tris);
        });
        var all = new Dictionary<(int, int), List<WalkedColumns.Solid>>();
        for (int k = 0; k < made.Length; k++)
        {
            if (!all.TryGetValue((asked[k].x, asked[k].z), out var column)) all[(asked[k].x, asked[k].z)] = column = new List<WalkedColumns.Solid>();
            column.Add(made[k]);
        }
        return all;
    }

    WalkedColumns Walked(Look l, Dictionary<(int x, int z), List<WalkedColumns.Solid>> skins, Func<Vector3, bool> surely, Vector2 begins, float cell, float jumps = WalkedColumns.Jumps)
    {
        var a = new WalkedColumns.Asked { cell = cell, jumps = jumps, leaves = surely, roofsStop = standing != null, comesAnywhere = standing != null, slitsToo = standing != null, lo = l.lo - begins, hi = l.hi, ground = standing?.ground ?? ((x, z) => InHole(x, z) ? float.NaN : Drawn(x, z)) };
        standing?.Into(a.solids, a.lo, a.hi);
        foreach (var at in ChunksUnder(l, 0f))
            if (skins.TryGetValue(at, out var column)) a.solids.AddRange(column);
        return new WalkedColumns(a);
    }

    static IEnumerable<(int z, int x)> PostsBeside(Vector3 p)
    {
        for (int j = Mathf.CeilToInt(p.z - Beside); j <= Mathf.FloorToInt(p.z + Beside); j++)
            for (int i = Mathf.CeilToInt(p.x - Beside); i <= Mathf.FloorToInt(p.x + Beside); i++)
                if ((i - p.x) * (i - p.x) + (j - p.z) * (j - p.z) <= Beside * Beside) yield return (j, i);
    }

    bool Wedge(WalkedColumns.Held h, bool whole, WedgedStones more, HashSet<(int x, int z)> touched)
    {
        var over = h.lip is { } lip ? (at: lip.from, high: lip.to.y) : h.enters is { } enters ? (at: enters.to, high: enters.from.y) : (at: h.at, high: h.at.y + WholeRound);
        bool gully = h.area > GullyFrom, terraced = gully && layers?.masses != null, laid = false;
        float To(int j, int i)
        {
            float dx = i - over.at.x, dz = j - over.at.z;
            return over.high - UnderTheLip - StonesFall * Mathf.Max(0f, Mathf.Sqrt(dx * dx + dz * dz) - LieLevel);
        }
        var lowest = new SortedDictionary<(int z, int x), float>();
        foreach (var p in h.cells)
            foreach (var at in PostsBeside(p))
                if (!(terraced && To(at.z, at.x) > p.y + StairMost) && (!lowest.TryGetValue(at, out float had) || p.y < had)) lowest[at] = p.y;
        foreach (var ((j, i), low) in lowest)
        {
            float to = To(j, i);
            if (whole && !gully) to = Mathf.Max(to, low + WholeRound);
            if (shelved.TryGetValue((i, j), out float shelf)) to = Mathf.Min(to, shelf);
            if (standing != null && standing.Over(i, j, out float street) && street > low) to = Mathf.Min(to, street - UnderAStreet);
            if (to <= low + 0.1f || gully && to > low + StairMost || !more.Wedge(i, j, low - UnderFloor, to)) continue;
            touched.Add((i >> 5, j >> 5));
            laid = true;
        }
        return laid;
    }

    void Changed(HashSet<(int x, int z)> tiles)
    {
        var wider = new HashSet<(int x, int z)>(tiles.Select(t => (t.x >> 1, t.z >> 1)));
        lock (holds)
        {
            var feet = holds[CliffKey.Feet] = holds[CliffKey.Feet].But(wider, null);
            holds[CliffKey.Near] = holds[CliffKey.Near]?.But(tiles, feet);
            holds[CliffKey.Coarsest] = holds[CliffKey.Finest] = null;
        }
        cubes = new RockCubes(this);
        if (lain != null) stones.Forget(at => !lain.Has(at.x, at.y, at.z, out _) && NearTo(tiles, at.x, at.y == 0 ? CliffStones.Square : HeapBlocks.Square, at.z));
    }

    static bool NearTo(HashSet<(int x, int z)> tiles, int i, float square, int j)
    {
        int x = Mathf.FloorToInt((i + 0.5f) * square) >> 5, z = Mathf.FloorToInt((j + 0.5f) * square) >> 5;
        for (int c = 0; c < 9; c++)
            if (tiles.Contains((x + c % 3 - 1, z + c / 3 - 1))) return true;
        return false;
    }

    static readonly (int x, int z)[] NoTiles = new (int x, int z)[0];

    public Action Aside()
    {
        var had = new CliffHold[holds.Length];
        var laid = stones;
        var mine = new KnownTiles<CliffStone>();
        foreach (var (at, stone) in laid.All) mine.Put(at.x, at.y, at.z, stone);
        stones = mine;
        lock (holds)
        {
            holds.CopyTo(had, 0);
            var feet = holds[CliffKey.Feet] = had[CliffKey.Feet]?.But(NoTiles, null);
            holds[CliffKey.Near] = feet == null ? null : had[CliffKey.Near]?.But(NoTiles, feet);
            holds[CliffKey.Coarsest] = holds[CliffKey.Finest] = null;
        }
        return () =>
        {
            lock (holds) had.CopyTo(holds, 0);
            stones = laid;
            ForgetLowest();
            ForgetColumns();
        };
    }

    void LetNearGo()
    {
        lock (holds) holds[CliffKey.Near] = holds[CliffKey.Finest] = null;
        cubes = new RockCubes(this);
    }
}
