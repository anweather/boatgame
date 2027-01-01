// Broken rock laid on an island's steep ground (#1660): how far each place lies behind the old face (the exact distance to the drawn grid's steep triangles, kept on a lattice made a block at a time), which piece of wall it falls in (cells of about 40 m, each facing its own way, a gully or a step between them), what is spared, the fan of stone at the foot, and so whether a place is rock or air. Nothing here moves the height map: what is not steep, or is spared, is the grid's own ground. Places are whole numbers of 1/256 m; only + - x / and square roots are used.
using System;
using System.Collections.Generic;
using UnityEngine;

public enum RockSide { Air, Ground, Heap, Wall }

public readonly struct KeptRound
{
    public readonly float x, y, z, whole, fades;
    public readonly bool stays, propped;

    public KeptRound(Vector3 at, float whole, float fades, bool stays = false, bool propped = false)
    {
        this.propped = propped;
        this.stays = stays;
        x = Snapped(at.x);
        y = Snapped(at.y);
        z = Snapped(at.z);
        this.whole = Snapped(whole);
        this.fades = fades;
    }

    static float Snapped(float v) => Mathf.Floor(v * 64f + 0.5f) / 64f;

    public float Wide => whole + fades;
}

public struct KeptHere
{
    public const float SameHeight = 1.4f;
    public const float Plate = 1.3f;
    public const int Most = 4;

    public struct One
    {
        public float x, smooth, y, fades, depth;
        public bool tree, propped;
    }

    One a, b, c, d;
    int count;

    One this[int k]
    {
        get => k == 0 ? a : k == 1 ? b : k == 2 ? c : d;
        set
        {
            if (k == 0) a = value;
            else if (k == 1) b = value;
            else if (k == 2) c = value;
            else d = value;
        }
    }

    void Even(int at, float smooth, float evenly)
    {
        var had = this[at];
        float near = Mathf.Max(0f, evenly - Mathf.Abs(had.smooth - smooth)) / evenly;
        had.smooth = Mathf.Min(had.smooth, smooth) - 0.25f * evenly * near * near;
        this[at] = had;
    }

    public void Take(One one, float evenly = 0f)
    {
        int at = 0;
        while (at < count && this[at].x <= one.x)
            if (Mathf.Abs(this[at++].y - one.y) < SameHeight)
            {
                if (evenly > 0f && !one.tree && !this[at - 1].tree) Even(at - 1, one.smooth, evenly);
                return;
            }
        if (at >= Most) return;
        int until = at;
        while (until < count && Mathf.Abs(this[until].y - one.y) >= SameHeight) until++;
        float smooth = until < count && Mathf.Abs(this[until].y - one.y) < SameHeight ? this[until].smooth : 99f;
        if (until == count) count = Mathf.Min(Most, count + 1);
        for (int k = Mathf.Min(until, Most - 1); k > at; k--) this[k] = this[k - 1];
        this[at] = one;
        if (evenly > 0f && smooth < 99f && !one.tree) Even(at, smooth, evenly);
    }

    public bool Any => count > 0;

    public const float WayStaysDown = 4f, WayStaysBy = 0.35f;

    public bool UnderAWay(float ground, float y)
    {
        for (int k = 0; k < count; k++)
            if (!this[k].tree && this[k].smooth < WayStaysBy * (1f - Mathf.Max(0f, ground - y - Plate) / WayStaysDown) && ground - y < WayStaysDown && Mathf.Abs(this[k].y - ground) < WayStaysNear) return true;
        return false;
    }

    public const float WayStaysNear = 6f;

    public bool Within(float share)
    {
        for (int k = 0; k < count; k++)
            if (this[k].smooth < (this[k].tree ? 0.25f * share : share)) return true;
        return false;
    }

    public bool Propped(float ground, float y)
    {
        if (y > ground) return false;
        for (int k = 0; k < count; k++)
            if (!this[k].tree && this[k].smooth < 0.2f && Mathf.Abs(this[k].y - ground) < 1.6f) return true;
        return false;
    }

    public const float PropsDown = 4.5f, Tapers = 0.13f;

    public bool Firm(float ground, float y, float massMiddle)
    {
        for (int k = 0; k < count; k++)
            if ((this[k].propped ? ground - Mathf.Max(y, massMiddle) <= PropsDown : ground - y <= Plate) && this[k].smooth < 0.2f - Tapers * Mathf.Max(0f, ground - y - Plate) && (Mathf.Abs(this[k].y - ground) < 1.6f || !this[k].tree && this[k].smooth < OnTheWay)) return true;
        return false;
    }

    public float Holds(float y) => Holds(y, out _);

    public bool Firm(float ground, float y)
    {
        for (int k = 0; k < count; k++)
            if ((this[k].propped || ground - y <= Plate) && this[k].smooth < 0.2f && Mathf.Abs(this[k].y - ground) < 1.6f) return true;
        return false;
    }

    public const float TreeHoldsDown = 2.6f, WayHoldsDown = 16f, FaceHoldsDown = 7f, LetsGoOver = 2.5f, EvenlyLess = 0.17f, OwnGroundTo = 0.3f, OnTheWay = -0.2f;

    public float HoldsShallow(float y, float ground, bool faced, out float steadies) => Holds(y, out steadies, true, ground, faced);

    public float Holds(float y, out float steadies) => Holds(y, out steadies, false, 0f);

    float Holds(float y, out float steadies, bool shallow, float ground, bool faced = false)
    {
        float most = 0f;
        steadies = 0f;
        for (int k = 0; k < count; k++)
        {
            var one = this[k];
            if (shallow && !faced && !one.tree) one.y = Mathf.Lerp(ground, one.y, one.smooth / OwnGroundTo);
            float under = one.y - y, bed = (one.depth * 7f - Mathf.Floor(one.depth * 7f)) * 2.4f;
            float whole = under, lets = shallow ? Mathf.Clamp01((one.tree ? TreeHoldsDown : faced ? FaceHoldsDown : WayHoldsDown) / LetsGoOver + 1f - under / LetsGoOver) : 1f;
            if (lets <= 0f) continue;
            if (under > 1.2f && !shallow) under = Mathf.Max(1.2f, Mathf.Floor((under + bed) / 2.7f) * 2.7f);
            float above = Mathf.Clamp01((BrokenCliffs.HeldOver + 2f + under) / 2f);
            float wide = BrokenCliffs.HeldSpread * Mathf.Clamp(under, 0f, BrokenCliffs.HeldDown) / one.fades;
            most = Mathf.Max(most, Mathf.Clamp01(1f - (shallow ? one.smooth - EvenlyLess : one.x) + wide) * Mathf.Clamp01((one.depth + 3f - under) / 3f) * above * lets);
            if (!one.tree) steadies = Mathf.Max(steadies, Mathf.Clamp01(1f - one.smooth + 1.5f * BrokenCliffs.HeldSpread * Mathf.Clamp(whole, 0f, BrokenCliffs.HeldDown) / one.fades) * Mathf.Clamp01((BrokenCliffs.HeldDown + BrokenCliffs.HeldFades - whole) / BrokenCliffs.HeldFades) * Mathf.Clamp01((BrokenCliffs.HeldOver + 2f + whole) / 2f) * lets);
        }
        return most;
    }
}

public sealed partial class BrokenCliffs
{
    public const int Unit = WallPiece.Unit;
    public const float Steep = 1.43f, Joins = 1.1f, Gentle = 0.85f, Least = 6f, Under = -4f, CutsTo = 12f, Lattice = 4f, Far = 17f, Sunk = 0.06f, Gully = 4f, HeldDown = 16f, HeldFades = 4f, HeldSpread = 0.2f, HeldOver = 1f, CalmMost = 5.5f, OwnMost = 1.6f, CrestWide = 11f, CrestHeld = 1.5f, SpireWide = 5f, SpireHeld = 7f, Notch = 1.7f, NotchAt = 0.7f, NotchTall = 1.6f, Rounds = 0.95f, NoHeap = -1e6f, RisesIn = 0.32f, PitLeft = 0.5f, PitMost = 8f, PitHigh = 12f, KeptWide = 16f, FanWide = 14f, LooseLies = 0.52f, Stands = 0.78f;
    const int Block = 8, CellWide = 40, Fine = 128;
    const int Salt = 16620;

    public readonly int n, seed;
    public readonly float step, half;
    public readonly float[] heights;
    readonly float[] planed;
    public readonly bool[] hole;
    public readonly bool shut, stoned = HeapsSwitch.On;
    public readonly bool feet;
    public int holes { get; private set; }
    float[] heaping;
    RareGrid heaps;
    RareGrid crest, brow;
    RareGrid reach;
    readonly Dictionary<long, List<KeptRound>> kept = new();
    readonly Dictionary<long, List<int>> sparing = new();
    Sparing[] spared = new Sparing[64];
    int sparings;
    readonly float back, folds;
    public readonly FreshScars scars;
    readonly WallCut cut;
    public readonly StoneLayers layers;
    public readonly RockAslant aslant;
    RareGrid much;
    float tallest;
    readonly bool[] steep;
    readonly WallPiece[] pieces;
    internal readonly KnownTiles<CliffStone> stones = new();
    readonly Vector2 weather;
    readonly int leanX, leanZ;

    public struct Drum
    {
        public const int Apart = 2 * Unit + 30;
        public int i, j, k, x, y, z, high, from;

        internal static Drum Of(int seed, int i, int j)
        {
            float U(int what) => Seeded.Unit(seed, i, j, Salt + 80 + what);
            return new Drum
            {
                i = i, j = j, x = i * Apart + (j & 1) * Apart / 2 + (int)((U(1) - 0.5f) * 0.5f * Apart), z = j * (Apart * 7 / 8) + (int)((U(2) - 0.5f) * 0.5f * Apart), high = (int)((1.7f + 6f * U(3) * U(4)) * Unit), from = (int)(U(5) * 9f * Unit),
            };
        }

        public bool OneColumn(in Drum o) => i == o.i && j == o.j;
        public byte Tone => (byte)((i * 73 ^ j * 151 ^ k * 37) & 7);
    }

    internal struct Cell
    {
        public int x, z;
        public int ox, oz;
        public int pick, wide, lift, mirror, scale, large, shift, shear, slant;
    }

    public BrokenCliffs(float[] heights, int n, float step, float half, int seed, WallPiece[] pieces, List<KeptRound> keeps = null, Vector2 weatherFrom = default, LayerPage page = null, bool wet = false, RockWorked from = null, Func<Vector2, bool> leaves = null, bool shut = false, Func<Vector2, bool> closes = null, Vector4[] choked = null, RockAslant aslant = null, bool feet = false, bool fromAfar = false, bool[] covered = null, IRockHewn hewn = null)
    {
        (this.n, this.step, this.half, this.seed, this.shut, this.feet) = (n, step, half, seed, from?.shut ?? shut, feet && !stoned);
        (back, folds) = (0.3f + 0.5f * step, Mathf.Max(0f, step - 2f) * 0.6f);
        this.pieces = pieces;
        if ((from != null ? from.choked : choked) is { Length: > 0 } filled) chokes = new ChokedClefts(filled);
        cut = pieces.Length > 0 ? pieces[0].cut : WallCut.Blocks;
        weather = weatherFrom;
        leanX = Mathf.FloorToInt((Seeded.Unit(seed, Salt, 91) - 0.5f) * 230f);
        leanZ = Mathf.FloorToInt((Seeded.Unit(seed, Salt, 92) - 0.5f) * 230f);
        this.heights = new float[n * n];
        for (int k = 0; k < heights.Length; k++) this.heights[k] = Mathf.Floor(heights[k] * 64f + 0.5f) / 64f;
        int q = n - 1;
        steep = new bool[q * q];
        planed = page?.masses is { planed: > 0f } broad ? Planed(broad) : this.heights;
        FindSteep(from != null ? from.left : left = Left(leaves));
        RoomForBlocks();
        if (page != null) layers = new StoneLayers(page, seed, tallest, wet);
        this.aslant = layers == null ? aslant : null;
        if (keeps != null)
        {
            LetLoneTreesFall(keeps);
            foreach (var r in keeps)
                if (!Left(r)) Keep(On(r));
        }
        heaping = new float[n * n];
        fallen = new CliffFoot(this);
        under = new RareGrid(n * n, 0f);
        scars = new FreshScars(seed, layers is { Unlike: true } ? new List<FreshScars.Place>() : ScarPlaces(), OnTheFace);
        foreach (var s in scars.all) s.Smooth = page != null && page.smoothScars;
        hole = new bool[q * q];
        if (from?.feet != null) Take(from.feet);
        else FindFeet(page != null && page.GrowsItsOwn, covered);
        if (holes == 0) HeapsKept();
        if (holes == 0) return;
        if (this.shut || page is { heldEdges: true }) rim = new RareGrid(Rims(this.shut), 0f);
        if (fromAfar && EnoughFromAfar()) return;
        if (from != null)
        {
            Take(from, keeps);
            CutAgain(hewn);
            return;
        }
        FathomAll();
        if (closes != null) Close(closes);
        if (keeps != null) SeeToKept(keeps);
        if (closes != null) Close(closes);
        if (shut) OpenWhereCut();
        openedFirst = opened.Count;
        var bare = (float[])heaping.Clone();
        FillPits();
        TellFilled(bare);
        HeapsKept();
        if (hewn != null) Hew(hewn);
        Hold(CliffKey.CellOf(CliffKey.Feet)).Settle(BrokenSkin.Chunks(this, CliffKey.CellOf(CliffKey.Feet)));
        if (shut) OpenWhereFallen();
        cubes = new RockCubes(this);
        ChokePockets();
        LetNearGo();
    }

    bool EnoughFromAfar()
    {
        HeapsKept();
        cubes = new RockCubes(this);
        return true;
    }

    int openedFirst;

    public float HeapAt(int k) => heaps != null ? heaps[k] : heaping[k];

    void HeapsKept(RockWorked from = null)
    {
        for (int k = 0; from != null && k < from.filled.Length; k++) heaping[from.filled[k]] = from.fills[k];
        heaps = new RareGrid(heaping, NoHeap);
        heaping = null;
        if (stoned) rested = new KnownTiles<float[]>();
    }

    volatile RockCubes cubes;

    internal RockCubes Columns(Seen seen) => seen.broad ? new RockCubes(this) : cubes ?? new RockCubes(this);

    public void ForgetColumns() => cubes = cubes == null ? null : new RockCubes(this);

    void Take(RockWorked from, List<KeptRound> keeps)
    {
        Open(from.opened);
        opened.AddRange(from.opened);
        openedFirst = opened.Count;
        Open(from.fallen);
        opened.AddRange(from.fallen);
        TakeBlocks(from);
        if (keeps != null) Again(keeps, from.bare, from.hollow);
        (bareTrees, hollowWays, left, filled, fills) = (from.bare, from.hollow, from.left, from.filled, from.fills);
        unfilled = Array.ConvertAll(filled, k => heaping[k]);
        HeapsKept(from);
        if (from.pockets is { Length: > 0 }) pockets = new ChokedPockets(from.pockets, from.stone);
        if (from.wedged is { Length: > 0 }) found = new WedgedStones(from.wedged, from.wedges);
        Hold(CliffKey.CellOf(CliffKey.Feet)).Settled(from);
        cubes = new RockCubes(this);
    }

    void Close(Func<Vector2, bool> may)
    {
        int had = opened.Count;
        HoleEdges.Close(this, may, opened);
        holes += opened.Count - had;
        ForgetLowest();
        FathomAll();
    }

    bool[] bareTrees, hollowWays, left;
    int[] filled;
    float[] fills, unfilled;

    public RockWorked Worked()
    {
        var all = new RockWorked { shut = shut, bare = bareTrees, hollow = hollowWays, filled = filled, fills = fills, left = left, choked = chokes?.all, pockets = pockets?.at, stone = pockets?.high, feet = FeetTold(), opened = opened.GetRange(0, openedFirst).ToArray(), fallen = opened.GetRange(openedFirst, opened.Count - openedFirst).ToArray() };
        (found ?? wedged)?.Told(out all.wedged, out all.wedges);
        Hold(CliffKey.CellOf(CliffKey.Feet)).Tell(all);
        TellBlocks(all);
        return all;
    }

    public const int BlockSide = Block + 1;
    const int BlockLong = BlockSide * BlockSide * BlockSide * 2;

    public int Fathomed => Array.FindAll(blocks, b => b != null).Length;

    void TellBlocks(RockWorked into)
    {
        var at = new List<int>();
        for (int k = 0; k < blocks.Length; k++)
            if (blocks[k] is { Length: BlockLong }) at.Add(k);
        into.blockAt = at.ToArray();
        into.blocks = new short[at.Count * BlockLong];
        for (int k = 0; k < at.Count; k++) blocks[at[k]].CopyTo(into.blocks, k * BlockLong);
    }

    void TakeBlocks(RockWorked from)
    {
        for (int k = 0; k < from.blockAt.Length; k++)
        {
            var one = new short[BlockLong];
            Array.Copy(from.blocks, k * BlockLong, one, 0, BlockLong);
            blocks[from.blockAt[k]] = one;
        }
    }

    float[] lowest;

    internal float[] LowestBeside
    {
        get
        {
            lock (holds) return lowest ??= BrokenSkin.LowestBeside(this);
        }
    }

    internal void ForgetLowest()
    {
        lock (holds) lowest = null;
    }

    void TellFilled(float[] before)
    {
        var at = new List<int>();
        for (int k = 0; k < heaping.Length; k++)
            if (heaping[k] != before[k]) at.Add(k);
        filled = at.ToArray();
        fills = Array.ConvertAll(filled, k => heaping[k]);
        unfilled = Array.ConvertAll(filled, k => before[k]);
    }

    const float TreePlate = 9f, WayPlate = 80f, PlateOver = 0.5f;

    void SeeToKept(List<KeptRound> keeps)
    {
        var bare = Bare(keeps, true);
        Again(keeps, bare, null);
        var hollow = Bare(keeps, false);
        Again(keeps, bare, hollow);
        (bareTrees, hollowWays) = (bare, hollow);
    }

    bool[] Bare(List<KeptRound> keeps, bool trees)
    {
        const int Some = 256;
        float plate = trees ? TreePlate : WayPlate;
        var bare = new bool[keeps.Count];
        LowWork.For(0, (keeps.Count + Some - 1) / Some, part =>
        {
            var seen = new Seen();
            for (int k = part * Some; k < Mathf.Min(keeps.Count, (part + 1) * Some); k++)
            {
                var r = keeps[k];
                if (r.fades < 1f != trees || !InHole(r.x, r.z)) continue;
                float ground = Drawn(r.x, r.z), air = 0f;
                for (float down = 0.6f; down < plate + PlateOver && air < PlateOver; down += 0.25f) air = At(new Vector3(r.x, ground - down, r.z), seen, out _) == RockSide.Air ? air + 0.25f : 0f;
                bare[k] = air >= PlateOver;
            }
        });
        return bare;
    }

    void Again(List<KeptRound> keeps, bool[] gone, bool[] propped)
    {
        kept.Clear();
        sparing.Clear();
        sparings = 0;
        for (int k = 0; k < keeps.Count; k++)
            if (!gone[k] && !Left(keeps[k])) Keep(On(keeps[k], propped != null && propped[k]));
    }

    bool Left(in KeptRound r) => r.fades < 1f && !r.stays && Fell(r.x, r.z);

    KeptRound On(in KeptRound r, bool propped = false) => new(new Vector3(r.x, Drawn(r.x, r.z), r.z), r.whole, r.fades, r.stays, propped);

    void FillPits()
    {
        var tops = new float[n * n];
        var level = new float[n * n];
        var line = new SortedLevels();
        bool Inner(int k)
        {
            int i = k % n, j = k / n;
            return i > 0 && j > 0 && i < n - 1 && j < n - 1 && hole[j * (n - 1) + i] && hole[(j - 1) * (n - 1) + i - 1] && hole[j * (n - 1) + i - 1] && hole[(j - 1) * (n - 1) + i];
        }
        LowWork.For(0, n, j =>
        {
            var seen = new Seen();
            for (int k = j * n; k < (j + 1) * n; k++) tops[k] = Mathf.Max(0f, Inner(k) ? Top(k % n * step - half, j * step - half, seen, float.MaxValue, false) : heights[k]);
        });
        for (int k = 0; k < tops.Length; k++)
        {
            int i = k % n, j = k / n;
            bool inner = Inner(k);
            level[k] = inner ? float.MaxValue : tops[k];
            if (inner) continue;
            bool beside = false;
            for (int e = 0; e < 4 && !beside; e++)
            {
                int a = i + (e == 0 ? 1 : e == 1 ? -1 : 0), b = j + (e == 2 ? 1 : e == 3 ? -1 : 0);
                beside = a > 0 && b > 0 && a < n - 1 && b < n - 1 && hole[b * (n - 1) + a];
            }
            if (beside) line.Add(tops[k], k);
        }
        while (line.Take(out float from, out int k))
        {
            if (from > level[k]) continue;
            int i = k % n, j = k / n;
            for (int e = 0; e < 4; e++)
            {
                int a = i + (e == 0 ? 1 : e == 1 ? -1 : 0), b = j + (e == 2 ? 1 : e == 3 ? -1 : 0), o = b * n + a;
                if (a < 0 || b < 0 || a >= n || b >= n) continue;
                float to = Mathf.Max(from, tops[o]);
                if (to >= level[o]) continue;
                level[o] = to;
                line.Add(to, o);
            }
        }
        var filled = new List<int>();
        for (int j = 1; j < n - 1; j++)
            for (int i = 1; i < n - 1; i++)
            {
                int k = j * n + i;
                if (level[k] >= float.MaxValue || level[k] - tops[k] < 1f || level[k] - tops[k] > PitMost || level[k] - Mathf.Max(0f, heights[k] - Drop(k, 24f)) > PitHigh) continue;
                for (int c = 0; c < 9; c++)
                {
                    int o = k + (c / 3 - 1) * n + c % 3 - 1;
                    if (tops[o] < level[k] - PitLeft && o != k) continue;
                    if (heaping[o] <= NoHeap) filled.Add(o);
                    heaping[o] = Mathf.Max(heaping[o], level[k] - PitLeft);
                }
            }
        Spill(filled);
    }

    void Spill(List<int> from)
    {
        for (int pass = 0; pass < 3; pass++)
        {
            var next = new List<int>();
            var to = new Dictionary<int, float>();
            foreach (int k in from)
                for (int c = 0; c < 9; c++)
                {
                    int o = k + (c / 3 - 1) * n + c % 3 - 1;
                    if (o < 0 || o >= heaping.Length || heaping[o] > NoHeap) continue;
                    float lies = Mathf.Min(heights[o] - 0.6f, heaping[k] - 1.3f * step);
                    if (!to.TryGetValue(o, out float had)) next.Add(o);
                    else if (had >= lies) continue;
                    to[o] = lies;
                }
            foreach (int o in next) heaping[o] = to[o];
            from = next;
        }
    }

    readonly CliffHold[] holds = new CliffHold[CliffKey.Levels];

    public CliffHold Hold(float cell)
    {
        int level = cell >= 4f ? CliffKey.Coarsest : cell >= 2f ? CliffKey.Feet : cell >= 1f ? CliffKey.Near : CliffKey.Finest;
        lock (holds) return holds[level] ??= new CliffHold(this, cell, level == CliffKey.Feet ? null : Hold(CliffKey.CellOf(level == CliffKey.Finest ? CliffKey.Near : CliffKey.Feet)));
    }

    public bool Any => holes > 0;

    public bool Columned => layers != null ? layers.page.breaks == LayerBreak.Columns : cut == WallCut.Columns;

    bool Heaped(int k) => HeapAt(k) > heights[k] + 0.02f;

    public Vector3 Point(int i, int j) => new(i * step - half, heights[j * n + i], j * step - half);

    float[] Planed(RockMasses page)
    {
        var disc = Disc(page.planed);
        var all = Through(Through(heights, disc, page.planed, -1f), disc, page.planed, 1f);
        for (int pass = 0; pass < page.evened; pass++) all = Evened(all);
        for (int k = 0; k < all.Length; k++) all[k] = Mathf.Min(all[k], heights[k]);
        return all;
    }

    List<int> Disc(float wide)
    {
        int round = Mathf.CeilToInt(wide / step), across = 2 * round + 1;
        var disc = new List<int>();
        for (int k = 0; k < across * across; k++)
        {
            int a = k % across - round, b = k / across - round;
            if ((a * a + b * b) * step * step <= wide * wide + 0.01f) disc.Add(b * n + a);
        }
        return disc;
    }

    float[] Through(float[] of, List<int> disc, float wide, float sign)
    {
        int round = Mathf.CeilToInt(wide / step);
        var to = (float[])of.Clone();
        LowWork.For(round, n - round, j =>
        {
            for (int k = j * n + round; k < (j + 1) * n - round; k++) to[k] = Farthest(of, k, disc, sign);
        });
        return to;
    }

    static float Farthest(float[] of, int k, List<int> disc, float sign)
    {
        float far = of[k];
        foreach (int by in disc)
            if (sign * of[k + by] > sign * far) far = of[k + by];
        return far;
    }

    float[] Evened(float[] of)
    {
        var to = (float[])of.Clone();
        LowWork.For(1, n - 1, j =>
        {
            for (int k = j * n + 1; k < (j + 1) * n - 1; k++) to[k] = (4f * of[k] + 2f * (of[k - 1] + of[k + 1] + of[k - n] + of[k + n]) + of[k - n - 1] + of[k - n + 1] + of[k + n - 1] + of[k + n + 1]) * 0.0625f;
        });
        return to;
    }

    void Corners(int quad, bool far, out Vector3 a, out Vector3 b, out Vector3 c)
    {
        int q = n - 1, i = quad % q, j = quad / q;
        Vector3 On(int a, int b) => new(a * step - half, planed[b * n + a], b * step - half);
        b = On(i + 1, j);
        c = On(i, j + 1);
        a = far ? On(i + 1, j + 1) : On(i, j);
    }

    bool[] Left(Func<Vector2, bool> leaves)
    {
        if (leaves == null) return null;
        int q = n - 1;
        var all = new bool[q * q];
        for (int k = 0; k < all.Length; k++) all[k] = leaves(new Vector2((k % q + 0.5f) * step - half, (k / q + 0.5f) * step - half));
        return all;
    }

    const float WornJoins = 1.4f, WornLeast = 9f;

    void FindSteep(bool[] left)
    {
        int q = n - 1;
        float joins = shut ? WornJoins : Joins;
        for (int k = 0; k < q * q; k++)
        {
            float rise = Rise(k), high = Mathf.Max(Mathf.Max(heights[k / q * n + k % q], heights[k / q * n + k % q + 1]), Mathf.Max(heights[(k / q + 1) * n + k % q], heights[(k / q + 1) * n + k % q + 1]));
            steep[k] = rise > joins * joins && high > Under && (left == null || !left[k]);
        }
        var seen = new bool[q * q];
        var far = new float[q * q];
        var line = new List<int>();
        for (int from = 0; from < q * q; from++)
        {
            if (seen[from] || !steep[from]) continue;
            line.Clear();
            line.Add(from);
            seen[from] = true;
            float lo = float.MaxValue, hi = float.MinValue, steepest = 0f;
            for (int at = 0; at < line.Count; at++)
            {
                int k = line[at], i = k % q, j = k / q;
                Range(i, j, ref lo, ref hi);
                steepest = Mathf.Max(steepest, Rise(k));
                for (int b = Mathf.Max(0, j - 1); b <= Mathf.Min(q - 1, j + 1); b++)
                    for (int a = Mathf.Max(0, i - 1); a <= Mathf.Min(q - 1, i + 1); a++)
                    {
                        int o = b * q + a;
                        if (seen[o] || !steep[o]) continue;
                        seen[o] = true;
                        line.Add(o);
                    }
            }
            bool stays = hi - Mathf.Max(lo, Under) >= (shut ? WornLeast : Least) && steepest > Steep * Steep;
            int around = Mathf.CeilToInt(20f / step);
            foreach (int k in line)
            {
                if (!stays)
                {
                    steep[k] = false;
                    continue;
                }
                float l = float.MaxValue, h = float.MinValue;
                for (int b = Mathf.Max(0, k / q - around); b <= Mathf.Min(q - 1, k / q + around); b++)
                    for (int a = Mathf.Max(0, k % q - around); a <= Mathf.Min(q - 1, k % q + around); a++)
                        if (seen[b * q + a] && steep[b * q + a]) Range(a, b, ref l, ref h);
                tallest = Mathf.Max(tallest, h - Mathf.Max(l, 0f));
                far[k] = Mathf.Min(1f, Mathf.Max(0.4f, 0.3f + (h - Mathf.Max(l, Under)) / 45f));
            }
        }
        reach = new RareGrid(far, 0f);
    }

    float Rise(int quad)
    {
        int q = n - 1, k = quad / q * n + quad % q;
        float u = (heights[k + 1] - heights[k] + heights[k + n + 1] - heights[k + n]) * 0.5f, v = (heights[k + n] - heights[k] + heights[k + n + 1] - heights[k + 1]) * 0.5f;
        return (u * u + v * v) / (step * step);
    }

    public const float TreeFades = 2.6f, WayStands = 2.5f;

    const float LedgeWide = 3.1f, LedgeOff = LedgeWide * 1.05f;

    void Ledge(float x, float z, out float lx, out float lz)
    {
        float u = 0.8f * x + 0.6f * z, v = 0.8f * z - 0.6f * x, best = float.MaxValue, a = 0f, b = 0f;
        int i = Mathf.FloorToInt(u / LedgeWide), j = Mathf.FloorToInt(v / LedgeWide);
        float row = Seeded.Unit(seed, j, 3, Salt + 60) * LedgeWide;
        i = Mathf.FloorToInt((u - row) / LedgeWide);
        for (int k = i - 1; k <= i + 1; k++)
        {
            float at = row + (k + 0.2f + 0.6f * Seeded.Unit(seed, k, j, Salt + 61)) * LedgeWide, off = Mathf.Abs(at - u);
            if (off >= best) continue;
            best = off;
            a = at;
            b = (j + 0.5f) * LedgeWide;
        }
        (lx, lz) = (0.8f * a - 0.6f * b, 0.8f * b + 0.6f * a);
    }

    readonly HashSet<(float, float)> fell = new();

    public int TreesFell => fell.Count;

    public bool Fell(float x, float z) => fell.Contains((Mathf.Floor(x * 64f + 0.5f) / 64f, Mathf.Floor(z * 64f + 0.5f) / 64f));

    const float Lone = 6f, FallShare = 0.55f;

    void LetLoneTreesFall(List<KeptRound> keeps)
    {
        var near = new Dictionary<long, List<KeptRound>>();
        foreach (var r in keeps)
        {
            long key = Key(Mathf.FloorToInt(r.x / KeptWide), 0, Mathf.FloorToInt(r.z / KeptWide));
            if (!near.TryGetValue(key, out var some)) near[key] = some = new List<KeptRound>();
            some.Add(r);
        }
        int q = n - 1;
        foreach (var r in keeps)
        {
            if (r.fades >= 1f || r.stays || Seeded.Unit(Salt, Mathf.RoundToInt(r.x * 4f), Mathf.RoundToInt(r.z * 4f), 5) > FallShare) continue;
            int i = Mathf.FloorToInt((r.x + half) / step), j = Mathf.FloorToInt((r.z + half) / step);
            bool brink = false;
            for (int c = 0; c < 9 && !brink; c++)
            {
                int a = i + c % 3 - 1, b = j + c / 3 - 1;
                brink = a >= 0 && b >= 0 && a < q && b < q && steep[b * q + a];
            }
            if (!brink || CliffTrees.DropBeside(this, r.x, r.z, CliffTrees.Edge, out _) < CliffTrees.EdgeDrop) continue;
            int beside = 0;
            for (int b = Mathf.FloorToInt((r.z - Lone) / KeptWide); b <= Mathf.FloorToInt((r.z + Lone) / KeptWide); b++)
                for (int a = Mathf.FloorToInt((r.x - Lone) / KeptWide); a <= Mathf.FloorToInt((r.x + Lone) / KeptWide); a++)
                    if (near.TryGetValue(Key(a, 0, b), out var some))
                        foreach (var o in some)
                            if ((o.x - r.x) * (o.x - r.x) + (o.z - r.z) * (o.z - r.z) < (o.fades < 1f ? Lone * Lone : (o.whole + 4f) * (o.whole + 4f))) beside += o.fades < 1f ? 1 : 9;
            if (beside <= 2) fell.Add((r.x, r.z));
        }
    }

    static float Reached(in KeptRound r) => r.whole + (r.fades < 1f ? TreeFades : r.fades) + 1.5f * HeldSpread * HeldDown + LedgeWide;

    readonly struct Sparing
    {
        public readonly float x, y, z, whole, fades, reach, far, depth;
        public readonly bool tree, propped;

        public Sparing(in KeptRound r)
        {
            (x, y, z, whole, propped) = (r.x, r.y, r.z, r.whole, r.propped);
            tree = r.fades < 1f;
            fades = tree ? TreeFades : r.fades;
            float wide = Reached(r), own = tree ? Seeded.Unit(Salt, Mathf.RoundToInt(r.x * 4f), Mathf.RoundToInt(r.z * 4f)) : 0f;
            reach = wide * wide;
            far = (wide + LedgeOff) * (wide + LedgeOff);
            depth = tree ? 1.5f + 4f * own : WayStands;
        }
    }

    void Keep(KeptRound r)
    {
        long home = Key(Mathf.FloorToInt(r.x / KeptWide), 1, Mathf.FloorToInt(r.z / KeptWide));
        if (!kept.TryGetValue(home, out var beside)) kept[home] = beside = new List<KeptRound>();
        beside.Add(r);
        if (sparedNear != null) SparesFinely(true);
        int sparingIt = sparings++;
        if (sparingIt == spared.Length) Array.Resize(ref spared, 2 * sparingIt);
        spared[sparingIt] = new Sparing(r);
        for (int j = Mathf.FloorToInt((r.z - Reached(r)) / KeptWide); j <= Mathf.FloorToInt((r.z + Reached(r)) / KeptWide); j++)
            for (int i = Mathf.FloorToInt((r.x - Reached(r)) / KeptWide); i <= Mathf.FloorToInt((r.x + Reached(r)) / KeptWide); i++)
            {
                long key = Key(i, 0, j);
                if (!sparing.TryGetValue(key, out var some)) sparing[key] = some = new List<int>();
                some.Add(sparingIt);
            }
    }

    public float SparesTo(in KeptRound r) => Reached(r);

    public void SpareToo(List<KeptRound> rounds)
    {
        foreach (var r in rounds)
            if (!Left(r)) Keep(On(r));
        ForgetColumns();
    }

    const float SparedWide = 4f, SparedSlack = 0.01f;
    volatile KnownTiles<List<int>> sparedNear;

    volatile int sparedTurn;

    void SparesFinely(bool on)
    {
        sparedNear = on ? new KnownTiles<List<int>>() : null;
        sparedTurn++;
    }

    List<int> KeptBy(long key) => sparing.TryGetValue(key, out var some) ? some : null;

    List<int> SparedBy(float x, float z)
    {
        if (sparedNear is not { } near) return KeptBy(Key(Mathf.FloorToInt(x / KeptWide), 0, Mathf.FloorToInt(z / KeptWide)));
        int i = Mathf.FloorToInt(x / SparedWide), j = Mathf.FloorToInt(z / SparedWide);
        return near.Has(i, 0, j, out var known) ? known : near.Put(i, 0, j, SparedIn(i, j));
    }

    List<int> SparedIn(int i, int j)
    {
        float x0 = i * SparedWide, z0 = j * SparedWide;
        return KeptBy(Key(Mathf.FloorToInt(x0 / KeptWide), 0, Mathf.FloorToInt(z0 / KeptWide)))?.FindAll(one =>
        {
            ref readonly var r = ref spared[one];
            float dx = r.x - Mathf.Clamp(r.x, x0, x0 + SparedWide), dz = r.z - Mathf.Clamp(r.z, z0, z0 + SparedWide);
            return dx * dx + dz * dz < r.far + SparedSlack;
        });
    }

    public KeptHere Spare(float x, float z) => Spare(x, z, SparedBy(x, z));

    KeptHere Spare(float x, float z, Seen seen)
    {
        long key = Key(Mathf.FloorToInt(x / SparedWide), 0, Mathf.FloorToInt(z / SparedWide));
        if (key != seen.keptKey || seen.keptTurn != sparedTurn) (seen.keptKey, seen.keptTurn, seen.keptHere) = (key, sparedTurn, SparedBy(x, z));
        return Spare(x, z, (List<int>)seen.keptHere);
    }

    const float KeptEvenly = 0.5f;

    bool AnyWithin(float x, float z, List<int> some)
    {
        foreach (int one in some)
        {
            ref readonly var r = ref spared[one];
            float dx = x - r.x, dz = z - r.z;
            if (dx * dx + dz * dz < r.far) return true;
        }
        return false;
    }

    KeptHere Spare(float x, float z, List<int> some)
    {
        var here = new KeptHere();
        if (some == null || !AnyWithin(x, z, some)) return here;
        Ledge(x, z, out float lx, out float lz);
        foreach (int one in some)
        {
            ref readonly var r = ref spared[one];
            float dx = x - r.x, dz = z - r.z, d = dx * dx + dz * dz, ex = lx - r.x, ez = lz - r.z, e = ex * ex + ez * ez;
            if (d >= r.reach && e >= r.reach) continue;
            float off = Mathf.Sqrt(d) - r.whole;
            here.Take(new KeptHere.One
            {
                x = Mathf.Min(off / 0.4f, Mathf.Floor((Mathf.Sqrt(e) - r.whole) / r.fades * 3f) / 3f), smooth = off / r.fades, y = r.y, fades = r.fades, depth = r.depth, tree = r.tree, propped = r.propped,
            }, layers?.masses != null ? KeptEvenly : 0f);
        }
        return here;
    }

    void Range(int i, int j, ref float lo, ref float hi)
    {
        int k = j * n + i;
        lo = Mathf.Min(lo, Mathf.Min(Mathf.Min(heights[k], heights[k + 1]), Mathf.Min(heights[k + n], heights[k + n + 1])));
        hi = Mathf.Max(hi, Mathf.Max(Mathf.Max(heights[k], heights[k + 1]), Mathf.Max(heights[k + n], heights[k + n + 1])));
    }

    float[] Feet()
    {
        int q = n - 1;
        float[] near = new float[n * n], nearest = new float[n * n];
        var strong = layers == null ? null : new float[n * n];
        bool[] before = new bool[n * n], brink = new bool[n * n];
        for (int k = 0; k < near.Length; k++)
        {
            near[k] = nearest[k] = 99f;
            heaping[k] = NoHeap;
        }
        for (int quad = 0; quad < q * q; quad++)
        {
            if (!steep[quad]) continue;
            int i = quad % q, j = quad / q;
            float lo = float.MaxValue, hi = float.MinValue, cuts = Mathf.Min(1f, reach[quad] + 0.2f) * (CutsTo + 2f);
            Range(i, j, ref lo, ref hi);
            for (int c = 0; c < 4; c++)
            {
                int o = (j + c / 2) * n + i + c % 2;
                brink[o] |= lo < heights[o] - 2f;
            }
            int around = Mathf.CeilToInt(cuts / step);
            for (int b = Mathf.Max(0, j - around); b <= Mathf.Min(n - 1, j + 1 + around); b++)
                for (int a = Mathf.Max(0, i - around); a <= Mathf.Min(n - 1, i + 1 + around); a++)
                {
                    float dx = Mathf.Max(0f, Mathf.Max(i - a, a - i - 1)) * step, dz = Mathf.Max(0f, Mathf.Max(j - b, b - j - 1)) * step, d = Mathf.Sqrt(dx * dx + dz * dz);
                    int k = b * n + a;
                    if (d > 0f && (d < nearest[k] || d == nearest[k] && heights[k] * 2f >= lo + hi)) before[k] = heights[k] * 2f < lo + hi;
                    if (strong != null && d < nearest[k]) strong[k] = reach[quad];
                    if (d < nearest[k]) nearest[k] = d;
                    if (heights[k] > lo - 0.5f) near[k] = Mathf.Min(near[k], d / cuts);
                }
        }
        if (strong != null) much = new RareGrid(Smoothed(strong), 0f);
        Floors(before, nearest);
        var edges = nearest;
        for (int k = 0; k < near.Length; k++) edges[k] = brink[k] && before[k] ? 1f : 0f;
        brinks = new RareGrid(edges, 0f);
        for (int k = 0; k < near.Length; k++)
            if (Foot(k, out float rises) && Drop(k) < LevelDrop && (heights[k] < 6f || Drop(k, 22f) < 1.6f * LevelDrop)) Fan(k, Mathf.Min(rises, Above(k)));
        foreach (var s in scars.all) Spill(s);
        fallen.Lay();
        return near;
    }

    float[] Smoothed(float[] strong)
    {
        var next = new float[strong.Length];
        for (int pass = Mathf.CeilToInt(12f / step); pass > 0; pass--)
        {
            LowWork.For(1, n - 1, j =>
            {
                for (int i = 1; i < n - 1; i++) next[j * n + i] = MeanRound(strong, j * n + i);
            });
            System.Array.Copy(next, strong, next.Length);
        }
        return strong;
    }

    float MeanRound(float[] strong, int k)
    {
        float sum = 0f, count = 0f;
        for (int c = 0; c < 9; c++)
        {
            float one = strong[k + (c / 3 - 1) * n + c % 3 - 1];
            if (one <= 0f) continue;
            sum += one;
            count++;
        }
        return count > 0f ? sum / count : 0f;
    }

    void Spill(FreshScar s)
    {
        var side = new Vector3(-s.outward.z, 0f, s.outward.x);
        for (int k = -1; k <= 1; k++)
        {
            var at = s.foot + side * (0.36f * s.wide * k) + s.outward * (k == 0 ? 2f : 0.5f);
            fallen.Pour(at.x, at.z, Mathf.Max(Drawn(at.x, at.z), Under), s.HeapTall * (k == 0 ? 1f : 0.7f));
        }
    }

    const float ScarStep = 2f, SteepRun = 0.5f, KeptFromScar = 13f, WaysUnder = 26f;

    List<FreshScars.Place> ScarPlaces()
    {
        var sums = new SortedDictionary<(int j, int i), (float x, float z, float gx, float gz, int count)>();
        int q = n - 1;
        for (int k = 0; k < q * q; k++)
        {
            if (!steep[k]) continue;
            int a = k / q * n + k % q;
            float x = (k % q + 0.5f) * step - half, z = (k / q + 0.5f) * step - half;
            var key = (Mathf.FloorToInt(z / FreshScars.Stretch), Mathf.FloorToInt(x / FreshScars.Stretch));
            sums.TryGetValue(key, out var had);
            sums[key] = (had.x + x, had.z + z, had.gx - (heights[a + 1] - heights[a] + heights[a + n + 1] - heights[a + n]), had.gz - (heights[a + n] - heights[a] + heights[a + n + 1] - heights[a + 1]), had.count + 1);
        }
        var all = new List<FreshScars.Place>();
        foreach (var ((j, i), sum) in sums)
        {
            float l = Mathf.Sqrt(sum.gx * sum.gx + sum.gz * sum.gz);
            if (sum.count * step * step < 40f || l < 1e-3f) continue;
            var o = new Vector3(sum.gx / l, 0f, sum.gz / l);
            var foot = new Vector3(sum.x / sum.count, 0f, sum.z / sum.count);
            var top = foot;
            float High(Vector3 p) => Drawn(p.x, p.z);
            for (int k = 0; k < 30 && High(foot) > 0f && High(foot + o * ScarStep) < High(foot) - 1.3f; k++) foot += o * ScarStep;
            for (int k = 0; k < 40 && High(top - o * ScarStep) > High(top) + 1.3f; k++) top -= o * ScarStep;
            foot.y = Mathf.Max(0f, High(foot));
            float tall = High(top) - foot.y;
            if (tall < Least) continue;
            var face = OnTheFace(foot, o, foot.y + 0.4f * tall);
            float cracked = 1f - Calm(Mathf.FloorToInt(face.x * Unit), Mathf.FloorToInt(face.y * Unit), Mathf.FloorToInt(face.z * Unit)) / CalmMost;
            float undercut = Mathf.Clamp01(1.25f - 0.25f * Mathf.Max(0f, High(foot + o * 4f)));
            all.Add(new FreshScars.Place(j * 4096 + i, foot, o, tall, cracked, undercut, foot.y < 9f && High(foot + o * 14f) < foot.y + 1.5f && Vector3.Dot(foot - OnTheFace(foot, o, foot.y + 0.7f * tall), o) < SteepRun * 0.7f * tall && ClearOfWays(foot, face, o)));
        }
        return all;
    }

    Vector3 OnTheFace(FreshScars.Place p, float up) => OnTheFace(p.foot, p.outward, p.foot.y + up);

    Vector3 OnTheFace(Vector3 foot, Vector3 outward, float y)
    {
        var at = foot;
        for (int k = 0; k < 160 && Drawn(at.x, at.z) < y; k++) at -= outward * 0.5f;
        return new Vector3(at.x, y, at.z);
    }

    bool ClearOfWays(Vector3 foot, Vector3 face, Vector3 outward)
    {
        for (int k = 0; k < 3; k++)
        {
            var at = k == 0 ? face : k == 1 ? foot : foot + outward * (0.6f * WaysUnder);
            float room = k == 0 ? KeptFromScar : WaysUnder;
            for (int j = Mathf.FloorToInt((at.z - room - KeptWide) / KeptWide); j <= Mathf.FloorToInt((at.z + room + KeptWide) / KeptWide); j++)
                for (int i = Mathf.FloorToInt((at.x - room - KeptWide) / KeptWide); i <= Mathf.FloorToInt((at.x + room + KeptWide) / KeptWide); i++)
                {
                    if (!kept.TryGetValue(Key(i, 1, j), out var some)) continue;
                    foreach (var r in some)
                    {
                        float dx = r.x - at.x, dz = r.z - at.z, off = room + r.whole;
                        if (r.fades >= 1f && dx * dx + dz * dz < off * off) return false;
                    }
                }
        }
        return true;
    }

    float[] Crests(float[] near)
    {
        var tops = new float[n * n];
        int wide = Mathf.Max(2, Mathf.RoundToInt(CrestWide / step)), thin = Mathf.Max(1, Mathf.RoundToInt(SpireWide / step));
        float Falls(int k, int around)
        {
            float falls = 0f;
            for (int w = 0; w < 4; w++)
            {
                int slant = Mathf.Max(1, around * 7 / 10), d = w == 0 ? around : w == 1 ? around * n : w == 2 ? slant * (n + 1) : slant * (n - 1);
                falls = Mathf.Max(falls, Mathf.Min(planed[k] - planed[k - d], planed[k] - planed[k + d]));
            }
            return falls;
        }
        for (int j = wide; j < n - wide; j++)
            for (int i = wide; i < n - wide; i++)
            {
                int k = j * n + i;
                if (near[k] > 1.5f || heights[k] < 2f) continue;
                tops[k] = Mathf.Clamp01((Falls(k, wide) - 1.5f) / 5f) + Mathf.Clamp01((Falls(k, thin) - 1.5f) / 2.5f);
            }
        return tops;
    }

    const int ThinnedTimes = 3;

    float[] NoLoneSpires(float[] tops)
    {
        for (int pass = 0; pass < ThinnedTimes; pass++)
        {
            var before = (float[])tops.Clone();
            for (int j = 1; j < n - 1; j++)
                for (int i = 1; i < n - 1; i++) tops[j * n + i] = Mathf.Min(before[j * n + i], Mathf.Max(0f, 0.5f * SumBeside(before, j * n + i)));
        }
        return tops;
    }

    float SumBeside(float[] of, int k)
    {
        float sum = -of[k];
        for (int c = 0; c < 9; c++) sum += of[k + (c / 3 - 1) * n + c % 3 - 1];
        return sum;
    }

    public bool OnTheBrow(float x, float z) => brow != null && Read(brow, x, z) < BrowBare + BrowWanders * Noise(x / 11f, z / 11f, 15);

    const float BrowBare = 0.7f, BrowWanders = 0.25f;

    float Crest(float x, float z)
    {
        return Read(crest, x, z);
    }

    bool Foot(int k, out float rises)
    {
        int q = n - 1, i = k % n, j = k / n;
        rises = 0f;
        bool gentle = false;
        for (int b = j - 1; b <= j; b++)
            for (int a = i - 1; a <= i; a++)
            {
                if (a < 0 || b < 0 || a >= q || b >= q) return false;
                int o = b * q + a;
                float lo = float.MaxValue, hi = float.MinValue;
                Range(a, b, ref lo, ref hi);
                if (!steep[o]) gentle |= hi < heights[k] + 1.5f && Rise(o) < Gentle * Gentle;
                else if (lo < heights[k] - 2f) return false;
                else rises = Mathf.Max(rises, (reach[o] - 0.3f) * 45f);
            }
        return gentle && rises > 0f;
    }

    RareGrid under;

    const float LevelAcross = 10f, LevelDrop = 7f;

    float Drop(int k, float across = LevelAcross)
    {
        int i = k % n, j = k / n, far = Mathf.RoundToInt(across / step), near = Mathf.Max(1, far * 7 / 10);
        float lo = heights[k];
        for (int c = 0; c < 8; c++)
        {
            int by = c < 4 ? far : near, a = c < 4 ? (c == 0 ? 1 : c == 1 ? -1 : 0) : c % 2 * 2 - 1, b = c < 4 ? (c == 2 ? 1 : c == 3 ? -1 : 0) : c / 2 * 2 - 5;
            lo = Mathf.Min(lo, heights[Mathf.Clamp(j + b * by, 0, n - 1) * n + Mathf.Clamp(i + a * by, 0, n - 1)]);
        }
        return heights[k] - Mathf.Max(lo, Under);
    }

    float Above(int k)
    {
        int i = k % n, j = k / n, around = Mathf.CeilToInt(28f / step);
        float hi = heights[k];
        for (int b = Mathf.Max(0, j - around); b <= Mathf.Min(n - 1, j + around); b++)
            for (int a = Mathf.Max(0, i - around); a <= Mathf.Min(n - 1, i + around); a++) hi = Mathf.Max(hi, heights[b * n + a]);
        return hi - Mathf.Max(heights[k], Under);
    }

    void Floors(bool[] before, float[] nearest)
    {
        var spare = nearest;
        var under = new float[n * n];
        for (int k = 0; k < under.Length; k++) under[k] = before[k] && nearest[k] > 0f && Drop(k) < LevelDrop && (heights[k] < 6f || Drop(k, 18f) < 1.4f * LevelDrop) ? heights[k] - 0.02f : NoHeap;
        for (int pass = Mathf.CeilToInt(FanWide / step); pass > 0; pass--)
        {
            LowWork.For(0, n, j =>
            {
                for (int i = 0; i < n; i++)
                {
                    int k = j * n + i;
                    bool spreads = under[k] <= NoHeap && i > 0 && j > 0 && i < n - 1 && j < n - 1 && (hidden(k) || hidden(k - 1) || hidden(k - n) || hidden(k - n - 1));
                    spare[k] = spreads && LeastRound(under, k) is var least && least < heights[k] ? least : under[k];
                }
            });
            System.Array.Copy(spare, under, spare.Length);
        }
        if (Faced || stoned) Slump(under);
        if (stoned) GiveWay(under);
        this.under = new RareGrid(under, NoHeap);

        bool hidden(int k) => steep[Mathf.Min(k / n * (n - 1) + k % n, (n - 1) * (n - 1) - 1)];
    }

    float LeastRound(float[] under, int k)
    {
        float least = float.MaxValue;
        for (int c = 0; c < 9; c++)
        {
            float beside = under[k + (c / 3 - 1) * n + c % 3 - 1];
            if (beside > NoHeap) least = Mathf.Min(least, beside);
        }
        return least;
    }

    const int SlumpsFar = 8;
    const float SlumpSteep = 0.8f;

    void Slump(float[] floors)
    {
        for (int pass = 0; pass < SlumpsFar; pass++)
        {
            var before = (float[])floors.Clone();
            LowWork.For(1, n - 1, j =>
            {
                for (int k = j * n + 1; k < (j + 1) * n - 1; k++) floors[k] = Slumped(before, k);
            });
        }
    }

    float Slumped(float[] floors, int k)
    {
        float lies = floors[k];
        if (lies <= NoHeap || lies > heights[k] - 0.5f) return lies;
        for (int c = 0; c < 4; c++)
            if (floors[k + (c == 0 ? 1 : c == 1 ? -1 : c == 2 ? n : -n)] is var beside && beside > NoHeap) lies = Mathf.Min(lies, beside + SlumpSteep * step);
        return lies;
    }

    void Fan(int foot, float rises)
    {
        float x = foot % n * step - half, z = foot / n * step - half, from = Mathf.Max(heights[foot], Under);
        float fan = Noise(x / 27f, z / 27f, 1) + 0.6f * Noise(x / 10f, z / 10f, 2);
        float under = gullies.CellAt(this, Mathf.FloorToInt(x * Unit), Mathf.FloorToInt(z * Unit), out int edge, out int other).pick + other;
        float tongue = under % 3 == 0 ? 0f : Mathf.Clamp01(1f - edge / (7f * Unit));
        float tall = Mathf.Min(9.5f, 0.2f * rises) * Mathf.Clamp(0.42f + 0.6f * fan + 0.75f * tongue, 0f, 1.15f);
        if (tall > 0.5f) fallen.Pour(x, z, from, tall);
    }

    readonly Seen gullies = new();
    readonly CliffFoot fallen;
    readonly ChokedClefts chokes;

    internal float Clear(float x, float z, float h) => Clear(x, z, h, Stands);

    float Clear(float x, float z, float h, float steep)
    {
        int i = Mathf.FloorToInt(x / KeptWide), j = Mathf.FloorToInt(z / KeptWide);
        for (int b = j - 1; b <= j + 1; b++)
            for (int a = i - 1; a <= i + 1; a++)
            {
                if (!kept.TryGetValue(Key(a, 1, b), out var some)) continue;
                foreach (var r in some)
                {
                    if (r.y > h || r.y < h - 14f) continue;
                    float dx = x - r.x, dz = z - r.z, room = r.whole + 0.6f, most = (h - r.y) / steep + room, d = dx * dx + dz * dz;
                    if (d >= most * most) continue;
                    h = Mathf.Min(h, r.y + steep * Mathf.Max(0f, Mathf.Sqrt(d) - room));
                }
            }
        return h;
    }

    internal float Brink(float x, float z) => Read(brinks, x, z);

    RareGrid brinks;

    public static float Noise(float x, float y, int salt)
    {
        int i = Mathf.FloorToInt(x), j = Mathf.FloorToInt(y);
        float u = x - i, v = y - j;
        u = u * u * (3f - 2f * u);
        v = v * v * (3f - 2f * v);
        float N(int a, int b) => Seeded.Unit(salt, a, b, Salt) * 2f - 1f;
        float low = N(i, j) + (N(i + 1, j) - N(i, j)) * u, up = N(i, j + 1) + (N(i + 1, j + 1) - N(i, j + 1)) * u;
        return low + (up - low) * v;
    }

    float Read(RareGrid on, float x, float z)
    {
        float u = Mathf.Clamp((x + half) / step, 0f, n - 1.001f), v = Mathf.Clamp((z + half) / step, 0f, n - 1.001f);
        int i = (int)u, j = (int)v, k = j * n + i;
        return IslandPlan.Between(on[k], on[k + 1], on[k + n], on[k + n + 1], u - i, v - j);
    }

    float Laid(float x, float z)
    {
        float u = Mathf.Clamp((x + half) / step, 0f, n - 1.001f), v = Mathf.Clamp((z + half) / step, 0f, n - 1.001f);
        int i = (int)u, j = (int)v, k = j * n + i;
        u -= i;
        v -= j;
        float floor = LaidBetween(under[k], under[k + 1], under[k + n], under[k + n + 1], u, v);
        if (floor <= NoHeap) floor = FloorAtTheEdge(i, j, u, v);
        return Mathf.Max(LaidBetween(HeapAt(k), HeapAt(k + 1), HeapAt(k + n), HeapAt(k + n + 1), u, v), floor);
    }

    public static float LaidBetween(float a, float b, float c, float d, float u, float v) => Mathf.Min(u + v <= 1f ? a : d, Mathf.Min(b, c)) <= NoHeap ? NoHeap : IslandPlan.Between(a, b, c, d, u, v);

    float FloorAtTheEdge(int i, int j, float u, float v)
    {
        if (u > 0f && v > 0f || hole == null || !BesideWholeGround(i, j, u, v)) return NoHeap;
        int k = j * n + i;
        float a = under[k], b = u > 0f ? under[k + 1] : v > 0f ? under[k + n] : a;
        return Mathf.Min(a, b) <= NoHeap ? NoHeap : a + (b - a) * Mathf.Max(u, v);
    }

    bool BesideWholeGround(int i, int j, float u, float v)
    {
        int q = n - 1;
        for (int b = v > 0f ? j : Mathf.Max(0, j - 1); b <= j; b++)
            for (int a = u > 0f ? i : Mathf.Max(0, i - 1); a <= i; a++)
                if (!hole[b * q + a]) return true;
        return false;
    }

    public float Drawn(float x, float z) => Over(heights, x, z);

    float Over(float[] heights, float x, float z)
    {
        float u = Mathf.Clamp((x + half) / step, 0f, n - 1.001f), v = Mathf.Clamp((z + half) / step, 0f, n - 1.001f);
        int i = (int)u, j = (int)v, k = j * n + i;
        u -= i;
        v -= j;
        return u + v <= 1f ? heights[k] + (heights[k + 1] - heights[k]) * u + (heights[k + n] - heights[k]) * v : heights[k + n + 1] + (heights[k + n] - heights[k + n + 1]) * (1f - u) + (heights[k + 1] - heights[k + n + 1]) * (1f - v);
    }

    const float CaveHeaped = 9f;

    public float Heap(float x, float z, bool broad = false) => broad || notch == null ? Heap(x, z, out _) : Notched(x, z, Heap(x, z, out _));

    float WedgedOver(float x, float z) => wedged != null && layers?.masses != null && wedged.HighAt(x, z) is var high && high > NoHeap && high > Drawn(x, z) && InHole(x, z) ? high : NoHeap;

    public float Heap(float x, float z, out HeapStone on) => Mathf.Max(Poured(x, z, out on), WedgedOver(x, z));

    float Poured(float x, float z, out HeapStone on)
    {
        on = default;
        float h = Heaped(x, z), ground = Drawn(x, z);
        float over = h - ground;
        bool bare = over <= 0f;
        if (bare && (h <= NoHeap || over > -0.3f)) return h;
        if (feet) return Soft(x, z, h, ground, over);
        if (bare)
        {
            on = StoneOf(x, z, 0f);
            return Mathf.Min(ground - 0.02f, h + Mathf.Clamp01(-over * 1.3f) * on.up);
        }
        var spares = Spare(x, z);
        if (spares.Firm(ground, ground)) return ground - 0.02f;
        float clear = 1f - spares.Holds(ground);
        if (clear < 1f) h = ground + over * clear;
        on = StoneOf(x, z, Mathf.Clamp01(1f - over / 4.5f));
        return h + Mathf.Clamp01(over * 1.3f) * clear * on.up;
    }

    float Soft(float x, float z, float h, float ground, float over)
    {
        float swells = 0.3f * Noise(x / 8.3f, z / 8.3f, 51), much = Mathf.Clamp01(Mathf.Abs(over) * 1.3f);
        if (over <= 0f) return Mathf.Min(ground - 0.02f, h + much * swells);
        var spares = Spare(x, z);
        if (spares.Firm(ground, ground)) return ground - 0.02f;
        float clear = 1f - spares.Holds(ground);
        return (clear < 1f ? ground + over * clear : h) + much * clear * swells;
    }

    public bool ByAHeap(float x, float z) => Heaped(x, z) > Drawn(x, z) - 4f;

    public float HeapShare(float x, float z) => Mathf.Clamp01((Heaped(x, z) - Drawn(x, z)) / HeapWhole);

    const float HeapWhole = 4.5f;

    public bool Faced => layers?.page.masses is { Faced: true };

    const float GritUneven = 0.3f, GritUnevenInBlocks = 0.6f, RubbleLeast = 0.35f, RubbleMore = 0.85f;

    HeapStone StoneOf(float x, float z, float toe)
    {
        if (!Faced && (!stoned || Tumbled(x, z))) return HeapStone.At(x, z, toe);
        var on = HeapStone.Blunt(x, z);
        if (stoned) return new HeapStone { up = (Faced ? GritUneven : GritUnevenInBlocks) * on.up };
        on.up *= RubbleLeast + RubbleMore * Mathf.Clamp01(0.45f + 1.3f * Noise(x / 9f, z / 9f, 17));
        return on;
    }

    internal float PlanedTop(float x, float z) => Over(planed, x, z);

    float Poured(float x, float z)
    {
        float high = Mathf.Max(fallen.At(x, z), Laid(x, z));
        if (high > Under && high < CaveHeaped && layers?.masses is { } masses && masses.CaveOpen(x, z) is var open && open > 0f && !Spare(x, z).Any) high = Mathf.Lerp(high, Under, 3f * open);
        return high;
    }

    float Heaped(float x, float z)
    {
        float high = stoned ? Rested(x, z) : Poured(x, z);
        if (chokes != null) high = Mathf.Max(high, chokes.At(x, z));
        return pockets == null ? high : Mathf.Max(high, pockets.At(x, z));
    }

    public bool Grown(float x, float z) => !scars.Heaped(x, z) && Noise(x / 31f, z / 31f, 8) + 0.35f * Noise(x / 7f, z / 7f, 10) > 0.05f;

    public Vector3 HeapSlope(float x, float z, Vector3 way, out HeapStone a, out bool old)
    {
        old = Grown(x, z);
        if (feet)
        {
            const float wide = 0.7f;
            a = default;
            return new Vector3((Heap(x - wide, z) - Heap(x + wide, z)) / (2f * wide), 1f, (Heap(x, z - wide) - Heap(x, z + wide)) / (2f * wide)).normalized;
        }
        float toe = Mathf.Clamp01(1f - (Heaped(x, z) - Drawn(x, z)) / 4.5f);
        if (Faced || stoned && !Tumbled(x, z))
        {
            float High(float dx, float dz) => Heaped(x + dx, z + dz) + StoneOf(x + dx, z + dz, toe).up;
            a = StoneOf(x, z, toe);
            return new Vector3(High(-0.4f, 0f) - High(0.4f, 0f), 0.8f, High(0f, -0.4f) - High(0f, 0.4f)).normalized;
        }
        a = StoneOf(x + 0.5f * way.x, z + 0.5f * way.z, toe);
        var b = StoneOf(x - 0.5f * way.x, z - 0.5f * way.z, toe);
        if (way.y == 0f && a.stone != b.stone) return way;
        const float e = 0.5f;
        return new Vector3((Heaped(x - e, z) - Heaped(x + e, z)) / (2f * e) - a.tipX, 1f, (Heaped(x, z - e) - Heaped(x, z + e)) / (2f * e) - a.tipZ).normalized;
    }

    public bool InHole(float x, float z)
    {
        int i = Mathf.FloorToInt((x + half) / step), j = Mathf.FloorToInt((z + half) / step), q = n - 1;
        return i >= 0 && j >= 0 && i < q && j < q && hole[j * q + i];
    }

    public float FanOver(int i, int j) => fallen.Highest(i * step - half, j * step - half, step) + HeapStone.Highest;

    public bool HoleWithin(float x0, float z0, float x1, float z1)
    {
        int q = n - 1, i0 = Mathf.Max(0, Mathf.FloorToInt((x0 + half) / step)), i1 = Mathf.Min(q - 1, Mathf.FloorToInt((x1 + half) / step)), j1 = Mathf.Min(q - 1, Mathf.FloorToInt((z1 + half) / step));
        for (int j = Mathf.Max(0, Mathf.FloorToInt((z0 + half) / step)); j <= j1; j++)
            for (int i = i0; i <= i1; i++)
                if (hole[j * q + i]) return true;
        return false;
    }

    public bool Wall(float x, float z)
    {
        int q = n - 1, i = Mathf.Clamp(Mathf.FloorToInt((x + half) / step), 0, q - 1), j = Mathf.Clamp(Mathf.FloorToInt((z + half) / step), 0, q - 1), k = j * q + i;
        return steep[k];
    }

    const float WholePast = Far + 2f * Lattice;

    internal float WholeBelow(float x, float z, float wide)
    {
        int i0 = Mathf.Clamp(Mathf.FloorToInt((x - WholePast + half) / step), 0, n - 1), i1 = Mathf.Clamp(Mathf.CeilToInt((x + wide + WholePast + half) / step), 0, n - 1);
        int j0 = Mathf.Clamp(Mathf.FloorToInt((z - WholePast + half) / step), 0, n - 1), j1 = Mathf.Clamp(Mathf.CeilToInt((z + wide + WholePast + half) / step), 0, n - 1);
        float least = float.MaxValue;
        for (int j = j0; j <= j1; j++)
            for (int i = i0; i <= i1; i++) least = Mathf.Min(least, heights[j * n + i]);
        return least - WholePast;
    }

    static long Key(int x, int y, int z) => ((long)(x + (1 << 20)) << 42) | ((long)(y + (1 << 20)) << 21) | (long)(z + (1 << 20));

    static int Down(int v, int by) => v >= 0 ? v / by : -((by - 1 - v) / by);

    public const float BlockWide = Block * Lattice;
    const float Reaches = Lattice + Far;
    const int Gates = 64, CellsOver = 3;

    short[][] blocks;
    Cell[][] cells;
    int blockX, blockY, blockZ, blocksX, blocksY, blocksZ, cellX, cellsX;
    readonly object[] gates = Array.ConvertAll(new object[Gates], _ => new object());

    void RoomForBlocks()
    {
        float lo = float.MaxValue, hi = float.MinValue;
        int q = n - 1;
        for (int k = 0; k < q * q; k++)
            if (steep[k]) Range(k % q, k / q, ref lo, ref hi);
        if (lo > hi) lo = hi = 0f;
        blockX = blockZ = Mathf.FloorToInt((-half - Reaches) / BlockWide) - 1;
        blocksX = blocksZ = Mathf.FloorToInt((half + Reaches) / BlockWide) + 2 - blockX;
        blockY = Mathf.FloorToInt((lo - Reaches) / BlockWide) - 1;
        blocksY = Mathf.FloorToInt((hi + Reaches) / BlockWide) + 2 - blockY;
        blocks = new short[blocksX * blocksY * blocksZ][];
        cellX = Mathf.FloorToInt(-half / CellWide) - CellsOver;
        cellsX = Mathf.FloorToInt(half / CellWide) + CellsOver + 1 - cellX;
        cells = new Cell[cellsX * cellsX][];
    }

    T[] Kept<T>(T[][] all, int at, Func<T[]> make)
    {
        var one = System.Threading.Volatile.Read(ref all[at]);
        if (one != null) return one;
        lock (gates[at & (Gates - 1)])
        {
            if (all[at] == null) System.Threading.Volatile.Write(ref all[at], make());
            return all[at];
        }
    }

    short[] BlockAt(int bx, int by, int bz)
    {
        int x = bx - blockX, y = by - blockY, z = bz - blockZ;
        if (x < 0 || y < 0 || z < 0 || x >= blocksX || y >= blocksY || z >= blocksZ) return Nothing;
        int at = (z * blocksX + x) * blocksY + y;
        return System.Threading.Volatile.Read(ref blocks[at]) ?? NewBlock(at, bx, by, bz);
    }

    short[] NewBlock(int at, int bx, int by, int bz) => Kept(blocks, at, () => MakeBlock(bx, by, bz));

    void FathomAll()
    {
        var all = BrokenSkin.Chunks(this, BlockWide / BrokenSkin.Cells);
        LowWork.For(0, all.Count, k => BlockAt(all[k].x, all[k].y, all[k].z));
    }

    static readonly short[] Nothing = new short[0];

    const int Points = Block + 3, Brick = 3;

    sealed class Bench
    {
        public Face[] faces = new Face[512];
        public Room[] rooms = new Room[512], near = new Room[512];
        public readonly int[] v = new int[Points * Points * Points * 2];
        public int count;

        public void Add(in Face f)
        {
            if (count == faces.Length)
            {
                Array.Resize(ref faces, 2 * count);
                Array.Resize(ref rooms, 2 * count);
                near = new Room[2 * count];
            }
            rooms[count] = new Room(f, count);
            faces[count++] = f;
        }
    }

    readonly struct Room
    {
        readonly float x, y, z, wide, high, deep;
        public readonly int face;

        public Room(in Face f, int face)
        {
            (x, y, z) = ((f.lo.x + f.hi.x) * 0.5f, (f.lo.y + f.hi.y) * 0.5f, (f.lo.z + f.hi.z) * 0.5f);
            (wide, high, deep) = ((f.hi.x - f.lo.x) * 0.5f, (f.hi.y - f.lo.y) * 0.5f, (f.hi.z - f.lo.z) * 0.5f);
            this.face = face;
        }

        public bool Within(float px, float py, float pz, float ax, float ay, float az, float square)
        {
            float ex = px - x, ey = py - y, ez = pz - z;
            ex = (ex < 0f ? -ex : ex) - wide - ax;
            ey = (ey < 0f ? -ey : ey) - high - ay;
            ez = (ez < 0f ? -ez : ez) - deep - az;
            float sum = ex > 0f ? ex * ex : 0f;
            if (ey > 0f) sum += ey * ey;
            if (ez > 0f) sum += ez * ez;
            return sum <= square;
        }
    }

    [ThreadStatic] static Bench bench;

    short[] MakeBlock(int bx, int by, int bz)
    {
        const int S = Block + 1, L = Points;
        int q = n - 1;
        float wide = BlockWide, x0 = bx * wide, y0 = by * wide, z0 = bz * wide;
        int i0 = Mathf.Max(0, Mathf.FloorToInt((x0 - Lattice - Far + half) / step)), i1 = Mathf.Min(q - 1, Mathf.FloorToInt((x0 + wide + Lattice + Far + half) / step));
        int j0 = Mathf.Max(0, Mathf.FloorToInt((z0 - Lattice - Far + half) / step)), j1 = Mathf.Min(q - 1, Mathf.FloorToInt((z0 + wide + Lattice + Far + half) / step));
        var on = bench ??= new Bench();
        on.count = 0;
        for (int j = j0; j <= j1; j++)
            for (int i = i0; i <= i1; i++)
                for (int t = 0; t < 2; t++)
                {
                    int k = j * q + i;
                    if (!steep[k]) continue;
                    Corners(k, t == 1, out var a, out var b, out var c);
                    var f = new Face(a, b, c);
                    if (f.lo.y > y0 + wide + Lattice + Far || f.hi.y < y0 - Lattice - Far) continue;
                    on.Add(f);
                }
        if (on.count == 0) return Nothing;
        for (int z = 0; z < L; z += Brick)
            for (int x = 0; x < L; x += Brick)
                for (int y = 0; y < L; y += Brick) FathomBrick(on, x0, y0, z0, x, y, z);
        var v = on.v;
        var soft = new short[S * S * S * 2];
        for (int z = 0; z < S; z++)
            for (int y = 0; y < S; y++)
                for (int x = 0; x < S; x++)
                    for (int e = 0; e < 2; e++)
                    {
                        long sum = 0;
                        for (int c = 0; c < 27; c++)
                        {
                            int a = c % 3, b = c / 3 % 3, d = c / 9;
                            sum += (long)v[(((z + d) * L + y + b) * L + x + a) * 2 + e] * ((a == 1 ? 2 : 1) * (b == 1 ? 2 : 1) * (d == 1 ? 2 : 1));
                        }
                        soft[((z * S + y) * S + x) * 2 + e] = (short)(sum / 64);
                    }
        return soft;
    }

    void FathomBrick(Bench on, float x0, float y0, float z0, int fx, int fy, int fz)
    {
        const int L = Points;
        int tx = Math.Min(fx + Brick, L), ty = Math.Min(fy + Brick, L), tz = Math.Min(fz + Brick, L);
        double lx = x0 + (fx - 1) * Lattice, ly = y0 + (fy - 1) * Lattice, lz = z0 + (fz - 1) * Lattice, hx = x0 + (tx - 2) * Lattice, hy = y0 + (ty - 2) * Lattice, hz = z0 + (tz - 2) * Lattice;
        double mx = (lx + hx) * 0.5, my = (ly + hy) * 0.5, mz = (lz + hz) * 0.5, round = Math.Sqrt((hx - mx) * (hx - mx) + (hy - my) * (hy - my) + (hz - mz) * (hz - mz)), least = (Far + round) * (Far + round);
        var faces = on.faces;
        var rooms = on.rooms;
        float cx = (float)mx, cy = (float)my, cz = (float)mz, wx = (float)(hx - mx), wy = (float)(hy - my), wz = (float)(hz - mz), square = Square(least);
        for (int k = 0; k < on.count; k++)
        {
            if (!rooms[k].Within(cx, cy, cz, 0f, 0f, 0f, square)) continue;
            double d = faces[k].From(mx, my, mz, out _);
            if (d < least) square = Square(least = d);
        }
        double reaches = Math.Min(Far, Math.Sqrt(least) + round);
        square = Square(reaches * reaches);
        var near = on.near;
        int some = 0;
        for (int k = 0; k < on.count; k++)
            if (rooms[k].Within(cx, cy, cz, wx, wy, wz, square)) near[some++] = rooms[k];
        int nearest = -1;
        for (int z = fz; z < tz; z++)
            for (int x = fx; x < tx; x++)
                for (int y = fy; y < ty; y++)
                {
                    double px = x0 + (x - 1) * Lattice, py = y0 + (y - 1) * Lattice, pz = z0 + (z - 1) * Lattice, best = Far * Far, dot = 1.0;
                    int o = (z * L + y) * L + x;
                    square = Square(nearest < 0 ? Far * Far : Math.Min(Far * Far, faces[nearest].From(px, py, pz, out _)));
                    bool any = false;
                    for (int k = 0; k < some; k++)
                    {
                        if (!near[k].Within((float)px, (float)py, (float)pz, 0f, 0f, 0f, square)) continue;
                        double d = faces[near[k].face].From(px, py, pz, out double side);
                        if (d > best + 1e-6 || (d > best - 1e-6 && any && Math.Abs(side) <= Math.Abs(dot))) continue;
                        best = Math.Min(d, best);
                        dot = side;
                        any = true;
                        nearest = near[k].face;
                        square = Math.Min(square, Square(best));
                    }
                    double far = any ? Math.Sqrt(best) : Far, own = far < OwnTo ? Own((float)px, (float)py, (float)pz) * (1.0 - far / OwnTo) : 0.0;
                    on.v[2 * o] = (int)Math.Floor(((any && dot > 0.0 ? -far : far) + own) * Fine + 0.5);
                    on.v[2 * o + 1] = (int)Math.Floor(Calm((int)(px * Unit), (int)(py * Unit), (int)(pz * Unit)) * Fine + 0.5f);
                }
    }

    const double OwnTo = 14.0;

    static float Square(double square) => (float)(square + 0.1);

    readonly struct Face
    {
        public readonly Vector3 a, b, c, lo, hi;
        readonly double nx, ny, nz, abx, aby, abz, acx, acy, acz;

        public Face(Vector3 a, Vector3 b, Vector3 c)
        {
            this.a = a;
            this.b = b;
            this.c = c;
            lo = Vector3.Min(a, Vector3.Min(b, c));
            hi = Vector3.Max(a, Vector3.Max(b, c));
            double ux = abx = b.x - a.x, uy = aby = b.y - a.y, uz = abz = b.z - a.z, vx = acx = c.x - a.x, vy = acy = c.y - a.y, vz = acz = c.z - a.z;
            double x = uy * vz - uz * vy, y = uz * vx - ux * vz, z = ux * vy - uy * vx, l = Math.Sqrt(x * x + y * y + z * z) * (y < 0.0 ? -1.0 : 1.0);
            nx = x / l;
            ny = y / l;
            nz = z / l;
        }

        void Within(double px, double py, double pz, double d1, double d2, out double u, out double v)
        {
            (u, v) = (1.0, 0.0);
            double bpx = px - b.x, bpy = py - b.y, bpz = pz - b.z, d3 = abx * bpx + aby * bpy + abz * bpz, d4 = acx * bpx + acy * bpy + acz * bpz;
            if (d3 >= 0.0 && d4 <= d3) return;
            double vc = d1 * d4 - d3 * d2;
            u = d1 / (d1 - d3);
            if (vc <= 0.0 && d1 >= 0.0 && d3 <= 0.0) return;
            double cpx = px - c.x, cpy = py - c.y, cpz = pz - c.z, d5 = abx * cpx + aby * cpy + abz * cpz, d6 = acx * cpx + acy * cpy + acz * cpz;
            (u, v) = (0.0, 1.0);
            if (d6 >= 0.0 && d5 <= d6) return;
            double vb = d5 * d2 - d1 * d6, va = d3 * d6 - d5 * d4;
            v = d2 / (d2 - d6);
            if (vb <= 0.0 && d2 >= 0.0 && d6 <= 0.0) return;
            double w = (d4 - d3) / (d4 - d3 + (d5 - d6));
            (u, v) = (1.0 - w, w);
            if (va <= 0.0 && d4 - d3 >= 0.0 && d5 - d6 >= 0.0) return;
            w = 1.0 / (va + vb + vc);
            (u, v) = (vb * w, vc * w);
        }

        public double From(double px, double py, double pz, out double side)
        {
            double apx = px - a.x, apy = py - a.y, apz = pz - a.z;
            side = apx * nx + apy * ny + apz * nz;
            double d1 = abx * apx + aby * apy + abz * apz, d2 = acx * apx + acy * apy + acz * apz;
            double u = 0.0, v = 0.0;
            if (d1 > 0.0 || d2 > 0.0) Within(px, py, pz, d1, d2, out u, out v);
            double x = a.x + abx * u + acx * v - px, y = a.y + aby * u + acy * v - py, z = a.z + abz * u + acz * v - pz;
            return x * x + y * y + z * z;
        }
    }

    internal struct Column
    {
        public BrokenCliffs of;
        public float x, z, ground, bare, heap;
        public bool spared, heaped;
        public KeptHere spares;
    }

    public sealed class Seen
    {
        internal Column column;
        long key = long.MinValue;
        short[] block;
        long cellKey = long.MinValue;
        readonly Cell[] nine = new Cell[9];
        public readonly bool broad;
        public bool Unhewn { get; set; }
        internal long keptKey = long.MinValue;
        internal int keptTurn;
        internal object keptHere;
        (int, int) scarBin = (int.MinValue, 0);
        FreshScar[] scarsHere;

        internal FreshScar[] ScarsAt(BrokenCliffs of, int x, int z)
        {
            var bin = FreshScars.BinOf(x, z);
            if (bin != scarBin) (scarBin, scarsHere) = (bin, of.scars.In(bin));
            return scarsHere;
        }

        int lastX = int.MinValue, lastZ, lastEdge, lastOther, lastCell, crestX = int.MinValue, crestZ, rimX = int.MinValue, rimZ;
        float crest;

        internal float CrestAt(BrokenCliffs of, int x, int z)
        {
            if (x == crestX && z == crestZ) return crest;
            (crestX, crestZ) = (x, z);
            return crest = of.Crest(x / (float)Unit, z / (float)Unit);
        }

        float rimHere;
        Standing standing = new() { x = int.MinValue };

        internal ref Standing StandingAt(BrokenCliffs of, int x, int z, float fx, float fz)
        {
            if (x != standing.x || z != standing.z) standing = new Standing { x = x, z = z, jointed = Unjointed, slants = of.layers.Slants(fx, fz) };
            return ref standing;
        }

        float readX = float.NaN, readZ, readCrest, readMuch;

        internal void Reads(BrokenCliffs of, float x, float z, out float crest, out float much)
        {
            if (x != readX || z != readZ) (readX, readZ, readCrest, readMuch) = (x, z, of.Read(of.crest, x, z), of.Read(of.much, x, z));
            (crest, much) = (readCrest, readMuch);
        }

        internal float RimAt(BrokenCliffs of, int x, int z)
        {
            if (x == rimX && z == rimZ) return rimHere;
            (rimX, rimZ) = (x, z);
            return rimHere = of.Rim(x / (float)Unit, z / (float)Unit);
        }

        float cutX = float.NaN, cutZ, cutTops, cutMuch, cutOpen, cutHigh;

        internal void CutAt(BrokenCliffs of, float x, float z, out float tops, out float cuts, out float open, out float high)
        {
            if (x != cutX || z != cutZ) (cutX, cutZ, cutTops, cutMuch, cutOpen, cutHigh) = (x, z, of.Read(of.crest, x, z), of.Read(of.much, x, z), of.layers.masses.CaveOpen(x, z), of.planed == of.heights ? float.MaxValue : of.Over(of.planed, x, z));
            (tops, cuts, open, high) = (cutTops, cutMuch, cutOpen, cutHigh);
        }

        float sparedX = float.NaN, sparedZ;
        KeptHere sparedHere;

        internal ref readonly KeptHere SparesAt(BrokenCliffs of, float x, float z)
        {
            if (x != sparedX || z != sparedZ) (sparedX, sparedZ, sparedHere) = (x, z, of.Spare(x, z));
            return ref sparedHere;
        }

        Drum[] combs;

        CliffHold.Topped[] tops;

        internal CliffHold.Topped[] Tops => tops ??= new CliffHold.Topped[CliffHold.ToppedSide * CliffHold.ToppedSide];

        Seen broadly;

        Seen upon;

        MassesKept masses;

        internal MassesKept Masses => masses ??= new MassesKept(broad);

        internal Seen Upon => upon ??= new Seen(broad);

        internal Seen Broadly => broad ? this : broadly ??= new Seen(true);

        public Seen(bool broad = false)
        {
            this.broad = broad;
        }

        internal Drum DrumAt(BrokenCliffs of, int x, int y, int z)
        {
            combs ??= new Drum[256];
            int lx = (int)((long)y * of.leanX / 1024), lz = (int)((long)y * of.leanZ / 1024), u = x - lx, v = z - lz, row = Down(v, Drum.Apart * 7 / 8);
            long least = long.MaxValue;
            int best = 0;
            for (int j = row - 1; j <= row + 2; j++)
            {
                int at = Down(u - (j & 1) * Drum.Apart / 2, Drum.Apart);
                for (int i = at - 1; i <= at + 2; i++)
                {
                    int o = (j & 15) * 16 + (i & 15);
                    if (combs[o].high == 0 || combs[o].i != i || combs[o].j != j) combs[o] = Drum.Of(of.seed, i, j);
                    long a = combs[o].x - u, b = combs[o].z - v, d = a * a + b * b;
                    if (d >= least) continue;
                    least = d;
                    best = o;
                }
            }
            var drum = combs[best];
            drum.k = Down(y + drum.from, drum.high);
            drum.y = drum.k * drum.high - drum.from + drum.high / 2;
            drum.x += (int)((long)drum.y * of.leanX / 1024);
            drum.z += (int)((long)drum.y * of.leanZ / 1024);
            return drum;
        }

        int deepX = int.MinValue, deepZ, deepY;
        readonly long[] deeps = new long[Block + 1], calms = new long[Block + 1];
        bool bare;

        public int DeepAt(BrokenCliffs of, int x, int y, int z, out int calm)
        {
            const int Every = (int)Lattice * Unit, Wide = Block * Every;
            int by = Down(y, Wide);
            if (x != deepX || z != deepZ || by != deepY) Fathom(of, x, by, z);
            calm = 0;
            if (bare) return (int)Far * Unit;
            int v = y - by * Wide, j = v / Every;
            v -= j * Every;
            const long Whole = (long)Every * Every * (Every / (Unit / Fine));
            calm = (int)((calms[j] * (Every - v) + calms[j + 1] * v) / Whole);
            return (int)((deeps[j] * (Every - v) + deeps[j + 1] * v) / Whole);
        }

        internal float Steepness(float y, out float until)
        {
            const int Every = (int)Lattice * Unit;
            const float Whole = (float)((long)Every * Every) * Fine * Lattice;
            int at = Mathf.FloorToInt(y * Unit), j = (at - deepY * Block * Every) / Every;
            until = (deepY * Block + j + 1) * Lattice;
            return bare ? 0f : Math.Abs(deeps[j + 1] - deeps[j]) / Whole;
        }

        internal uint DeepUp(BrokenCliffs of, int x, int y, int z, int one, int first, int count, int least)
        {
            const int Every = (int)Lattice * Unit, Wide = Block * Every;
            const long Whole = (long)Every * Every * (Every / (Unit / Fine));
            uint deep = 0u;
            for (int k = first; k < count;)
            {
                int at = y + k * one, by = Down(at, Wide), j = (at - by * Wide) / Every;
                if (x != deepX || z != deepZ || by != deepY) Fathom(of, x, by, z);
                int until = Mathf.Min(count, (by * Wide + (bare ? Block : j + 1) * Every - y + one - 1) / one);
                if (bare || (int)(Math.Min(deeps[j], deeps[j + 1]) * Every / Whole) >= least) deep |= Bits(k, until);
                else if ((int)(Math.Max(deeps[j], deeps[j + 1]) * Every / Whole) >= least)
                    for (int c = k; c < until; c++)
                        if (DeepAt(of, x, y + c * one, z, out _) >= least) deep |= 1u << c;
                k = until;
            }
            return deep;
        }

        void Fathom(BrokenCliffs of, int x, int by, int z)
        {
            const int Every = (int)Lattice * Unit, Wide = Block * Every, S = Block + 1;
            (deepX, deepY, deepZ) = (x, by, z);
            int bx = Down(x, Wide), bz = Down(z, Wide);
            long k = Key(bx, by, bz);
            if (k != key)
            {
                block = of.BlockAt(bx, by, bz);
                key = k;
            }
            bare = block.Length == 0;
            if (bare) return;
            int u = x - bx * Wide, w = z - bz * Wide, i = u / Every, l = w / Every;
            u -= i * Every;
            w -= l * Every;
            var b = block;
            for (int j = 0; j < S; j++)
            {
                int o = ((l * S + j) * S + i) * 2, p = o + 2 * S * S;
                deeps[j] = (b[o] * (long)(Every - u) + b[o + 2] * (long)u) * (Every - w) + (b[p] * (long)(Every - u) + b[p + 2] * (long)u) * w;
                calms[j] = (b[o + 1] * (long)(Every - u) + b[o + 3] * (long)u) * (Every - w) + (b[p + 1] * (long)(Every - u) + b[p + 3] * (long)u) * w;
            }
        }

        internal ref Cell CellAt(BrokenCliffs of, int x, int z, out int edge, out int other)
        {
            if (x == lastX && z == lastZ)
            {
                (edge, other) = (lastEdge, lastOther);
                return ref nine[lastCell];
            }
            const int Wide = CellWide * Unit;
            int i = Down(x, Wide), j = Down(z, Wide);
            long k = Key(i, 0, j);
            if (k != cellKey)
            {
                for (int c = 0; c < 9; c++) nine[c] = of.CellOf(i + c % 3 - 1, j + c / 3 - 1);
                cellKey = k;
            }
            long least = long.MaxValue, second = long.MaxValue;
            int best = 0, next = 0;
            for (int c = 0; c < 9; c++)
            {
                long dx = x - nine[c].x, dz = z - nine[c].z, d = dx * dx + dz * dz;
                if (d < least)
                {
                    second = least;
                    next = best;
                    least = d;
                    best = c;
                }
                else if (d < second)
                {
                    second = d;
                    next = c;
                }
            }
            long ax = nine[best].x - nine[next].x, az = nine[best].z - nine[next].z;
            edge = (int)((second - least) / Math.Max(1L, 2L * (long)Math.Sqrt((double)(ax * ax + az * az))));
            other = nine[next].pick;
            (lastX, lastZ, lastEdge, lastOther, lastCell) = (x, z, edge, other, best);
            return ref nine[best];
        }
    }

    Cell CellOf(int i, int j)
    {
        int x = i - cellX, z = j - cellX;
        if (x < 0 || z < 0 || x >= cellsX || z >= cellsX) return MakeCell(i, j);
        int at = z * cellsX + x;
        return (System.Threading.Volatile.Read(ref cells[at]) ?? NewCell(at, i, j))[0];
    }

    Cell[] NewCell(int at, int i, int j) => Kept(cells, at, () => new[] { MakeCell(i, j) });

    Cell MakeCell(int i, int j)
    {
        float U(int k) => Seeded.Unit(seed, i, j, Salt + k);
        float x = (i + 0.5f + 0.6f * (U(1) - 0.5f)) * CellWide, z = (j + 0.5f + 0.6f * (U(2) - 0.5f)) * CellWide;
        double sx = 0.0, sz = 0.0;
        float scale = 0f, low = float.MaxValue, top = float.MinValue;
        int q = n - 1, around = Mathf.CeilToInt(40f / step), ci = Mathf.FloorToInt((x + half) / step), cj = Mathf.FloorToInt((z + half) / step);
        for (int b = Mathf.Max(0, cj - around); b <= Mathf.Min(q - 1, cj + around); b++)
            for (int a = Mathf.Max(0, ci - around); a <= Mathf.Min(q - 1, ci + around); a++)
                for (int t = 0; t < 2; t++)
                {
                    int k = b * q + a;
                    if (!steep[k]) continue;
                    Range(a, b, ref low, ref top);
                    if (Mathf.Abs(a - ci) * step < 26f && Mathf.Abs(b - cj) * step < 26f) scale = Mathf.Max(scale, reach[k]);
                    Corners(k, t == 1, out var p, out var u, out var v);
                    double dx = (p.x + u.x + v.x) / 3.0 - x, dz = (p.z + u.z + v.z) / 3.0 - z, w = Math.Max(0.0, 1.0 - (dx * dx + dz * dz) / 676.0);
                    sx -= (t == 1 ? p.y - v.y : u.y - p.y) * w * w;
                    sz -= (t == 1 ? p.y - u.y : v.y - p.y) * w * w;
                }
        double l = Math.Sqrt(sx * sx + sz * sz);
        if (l < 1e-6) (sx, sz, l) = (1.0, 0.0, 1.0);
        float large = Mathf.Max(0.4f, scale) * (scale < 1f ? 1f : 1f + 0.9f * Mathf.Clamp01((top - Mathf.Max(low, Under) - 45f) / 90f)) * (0.85f + 0.4f * U(7));
        int pick = ((i * 5 + j * 7 + (int)(U(3) * 2f) * 6) % 12 + 12) % 12;
        return new Cell
        {
            x = Mathf.FloorToInt(x * Unit), z = Mathf.FloorToInt(z * Unit), ox = (int)Math.Floor(sx / l * 1024.0 + 0.5), oz = (int)Math.Floor(sz / l * 1024.0 + 0.5),
            pick = pick, scale = Mathf.Max(410, Mathf.FloorToInt(scale * 1024f)), wide = Mathf.FloorToInt((0.72f + 0.62f * U(4)) * large * 1024f), large = Mathf.FloorToInt(large * 1024f), lift = Mathf.FloorToInt(U(5) * WallPiece.Tall) * Unit, mirror = U(6) < 0.5f ? -1 : 1, shift = Mathf.FloorToInt((U(8) - 0.5f) * WallPiece.Wide) * Unit, shear = Mathf.FloorToInt((U(9) + U(10) - 1f) * 190f), slant = aslant == null ? 0 : aslant.SlantAt(x, z, U(11), U(12)),
        };
    }

    public struct Place
    {
        public RockSide side;
        public WallPiece piece;
        public int leaf, s, y, deep, calm, ox, oz, turn, part, shear, slant, wide, scale, large;
        public long cell;
        public int cx, cz, bite, block;
        public FreshScar scar;
        public Drum drum;
        public bool layered, hewn;
        public LayerHere here;
        public LayerJoint joint;
        public RockSplit split;
    }

    public RockSide At(Vector3 p, Seen seen, out Place place)
    {
        ref var on = ref seen.column;
        if (on.of != this || on.x != p.x || on.z != p.z) on = new Column { of = this, x = p.x, z = p.z, ground = seen.Unhewn ? Drawn(p.x, p.z) : Ground(p.x, p.z, seen.broad) };
        if (p.y >= on.ground + 14f)
        {
            place = default;
            return RockSide.Air;
        }
        if (!on.spared)
        {
            on.spares = Spare(p.x, p.z, seen);
            on.bare = Mathf.Max(Heaped(p.x, p.z) + 1.6f, WedgedOver(p.x, p.z));
            on.spared = true;
        }
        bool clear = p.y > on.bare;
        if (!clear && !on.heaped)
        {
            on.heap = Heap(p.x, p.z, seen.broad);
            on.heaped = true;
        }
        return At(p, on.ground, clear ? NoHeap : on.heap, on.spares, seen, out place);
    }

    public RockSide At(Vector3 p, float ground, float heaped, in KeptHere spares, Seen seen, out Place place) => At(Mathf.FloorToInt(p.x * Unit + 0.5f), Mathf.FloorToInt(p.y * Unit + 0.5f), Mathf.FloorToInt(p.z * Unit + 0.5f), ground, heaped, spares, seen, out place);

    public float Ground(float x, float z, bool broad = false) => !InHole(x, z) ? Drawn(x, z) - Sunk : broad ? Drawn(x, z) : Notched(x, z, Drawn(x, z));

    public RockSide At(int x, int y, int z, float ground, float heaped, in KeptHere spares, Seen seen, out Place place)
    {
        if (cuts == null || seen.Unhewn || !cuts.Takes(x / (float)Unit, y / (float)Unit, z / (float)Unit)) return Unhewn(x, y, z, ground, heaped, spares, seen, out place);
        if (Unhewn(x, y, z, ground, heaped, spares, seen, out place) != RockSide.Air) place.hewn = true;
        return place.side = RockSide.Air;
    }

    RockSide Unhewn(int x, int y, int z, float ground, float heaped, in KeptHere spares, Seen seen, out Place place)
    {
        var side = Unscarred(x, y, z, ground, heaped, spares, seen, out place);
        bool pocket = side == RockSide.Air && (place.piece != null || place.layered);
        if (side == RockSide.Heap || side == RockSide.Air && !pocket) return side;
        if (place.drum.high > 0) (x, y, z) = (place.drum.x, place.drum.y, place.drum.z);
        foreach (var scar in seen.ScarsAt(this, x, z))
        {
            int bite = scar.Bite(x, y, z, out int block);
            if (block == 0) continue;
            (place.scar, place.block) = (scar, block);
            int melts = pocket && scar.Smooth ? scar.Melts(bite) : 0;
            if (seen.DeepAt(this, x, y, z, out _) >= scar.Rests + bite + melts || spares.Firm(ground, y / (float)Unit)) return place.side = pocket ? RockSide.Wall : side;
            place.bite = bite;
            return place.side = RockSide.Air;
        }
        return side;
    }

    public Vector3 ShellSlope(FreshScar scar, Vector3 at, Seen seen)
    {
        const float E = 0.4f;
        float F(float dx, float dy, float dz)
        {
            int x = Mathf.FloorToInt((at.x + dx) * Unit), y = Mathf.FloorToInt((at.y + dy) * Unit), z = Mathf.FloorToInt((at.z + dz) * Unit);
            return seen.DeepAt(this, x, y, z, out _) - scar.Bite(x, y, z, out _);
        }
        return new Vector3(F(-E, 0f, 0f) - F(E, 0f, 0f), F(0f, -E, 0f) - F(0f, E, 0f), F(0f, 0f, -E) - F(0f, 0f, E)).normalized;
    }

    const int Asked = 5;

    int RestsAt(FreshScar scar)
    {
        var side = new Vector3(-scar.outward.z, 0f, scar.outward.x);
        var seen = new Seen();
        var found = new List<int>();
        for (int k = 0; k < Asked * Asked; k++)
        {
            var from = scar.middle + side * ((k % Asked - 2) * 0.16f * scar.wide) + Vector3.up * ((k / Asked - 2) * 0.16f * scar.tall);
            for (float into = -6f; into < 20f; into += 0.5f)
            {
                var p = from - scar.outward * into;
                int x = Mathf.FloorToInt(p.x * Unit), y = Mathf.FloorToInt(p.y * Unit), z = Mathf.FloorToInt(p.z * Unit);
                if (Unscarred(x, y, z, Drawn(p.x, p.z), NoHeap, default, seen, out _) == RockSide.Air) continue;
                found.Add(seen.DeepAt(this, x, y, z, out _));
                break;
            }
        }
        found.Sort();
        return found.Count == 0 ? 0 : found[found.Count / 2];
    }

    RockSide Unscarred(int x, int y, int z, float ground, float heaped, in KeptHere spares, Seen seen, out Place place)
    {
        place = default;
        float up = y / (float)Unit;
        if (up < heaped) return place.side = heaped < ground + 0.03f && up > heaped - 0.6f && up > ground - 0.6f ? RockSide.Ground : RockSide.Heap;
        if (up >= ground) return place.side = RockSide.Air;
        if (wedged != null && wedged.Holds(x / (float)Unit, up, z / (float)Unit)) return place.side = RockSide.Ground;
        float rims = seen.RimAt(this, x, z);
        if (rims >= RimWhole) return place.side = RockSide.Ground;
        if (layers == null && cut == WallCut.Columns && !seen.broad)
        {
            place.drum = seen.DrumAt(this, x, y, z);
            (x, y, z) = (place.drum.x, place.drum.y, place.drum.z);
        }
        int deep = seen.DeepAt(this, x, y, z, out int calm);
        if (deep >= (int)((CutsTo + Gully + 0.5f) * Unit)) return place.side = RockSide.Ground;
        if (FirmAt(x / (float)Unit, up, z / (float)Unit, ground, spares, seen)) return place.side = RockSide.Ground;
        if (layers != null) return place.side = Laid(ref place, x, y, z, ground, spares, seen, rims * (CutsTo + Gully)) ? RockSide.Wall : RockSide.Air;
        float holds = spares.Holds(up, out float steadies);
        float tops = seen.CrestAt(this, x, z), crested = Mathf.Min(1f, tops), spire = Mathf.Max(0f, tops - 1f), sea = (y / (float)Unit - NotchAt) / NotchTall;
        float stays = holds * (0.85f * back + 0.4f) + CrestHeld * crested + SpireHeld * spire + 2f * steadies - back * (1f - Mathf.Clamp01(2f - 0.5f * step) * crested * 0.6f);
        deep += (int)((folds > 0f ? Mathf.Min(stays, 3f * holds + 4f * spire + 1.5f * crested - folds) : stays) * Unit);
        if (sea > -1f && sea < 1f) deep -= (int)(Notch * (1f - sea * sea) * (1f - steadies) * (1f - 0.7f * spire) * (0.75f + 0.65f * Noise(x / (Unit * 19f), z / (Unit * 19f), 9)) * Unit);
        deep += calm + (int)(rims * (CutsTo + Gully) * Unit);
        if (deep >= (int)((CutsTo + Gully) * Unit)) return place.side = RockSide.Ground;
        ref var c = ref seen.CellAt(this, x, z, out int edge, out int other);
        long dx = x - c.x, dz = z - c.z;
        int along = (int)((dx * -c.oz + dz * c.ox + (long)y * c.slant) / c.wide) * c.mirror, tall = (int)((long)y * 1024 / c.large) + c.lift + (int)((long)along * c.shear / 1024) + 1024 * Unit, stack = tall / (WallPiece.Tall * Unit);
        int both = c.pick + other + stack * 5;
        int gully = both % 3 == 0 ? 0 : (both % 7 + 2) * (int)Gully * Unit / 8, across = (3 + both % 5) * Unit;
        if (edge < across) deep -= (int)((long)gully * (across - edge) / across * (across - edge) / across);
        int scale = (int)(c.scale / ((cut == WallCut.Shells ? 1.25f : 1f) + crested + 2f * steadies + 3.5f * holds));
        deep = (int)((long)deep * 1024 / scale);
        if (deep >= (int)(CutsTo * Unit)) return place.side = RockSide.Ground;
        const int Whole = WallPiece.Wide * Unit;
        int from = along + c.shift + Whole / 2, part = Down(from, Whole), s = from - part * Whole - Whole / 2;
        var piece = pieces[(c.pick + stack * 5 + (part + 8) * 7) % pieces.Length];
        place.part = part;
        place.piece = piece;
        place.s = s;
        place.y = tall - stack * WallPiece.Tall * Unit;
        place.deep = deep;
        place.calm = (int)((long)calm * 1024 / scale);
        place.ox = c.ox;
        place.oz = c.oz;
        place.turn = c.mirror;
        place.shear = c.shear;
        place.slant = c.slant;
        place.wide = c.wide;
        place.scale = scale;
        place.large = c.large;
        (place.cx, place.cz) = (c.x, c.z);
        place.cell = Key(c.x, stack * 32 + part + 8, c.z);
        if (cut == WallCut.Shells) return place.side = Peeled(ref place) ? RockSide.Air : RockSide.Wall;
        place.leaf = piece.LeafAt(s, place.y, deep);
        return place.side = Gone(place) ? RockSide.Air : RockSide.Wall;
    }

    const float RimCut = 4f, RimWhole = 0.85f, NotchFromAfar = 0.15f, NotchWanders = 0.7f;

    bool Laid(ref Place place, int x, int y, int z, float ground, in KeptHere spares, Seen seen, float rimmed)
    {
        float fx = x / (float)Unit, up = y / (float)Unit, fz = z / (float)Unit;
        place.layered = true;
        if (layers.masses != null)
        {
            layers.masses.At(fx, up, fz, seen.Masses, ref place.split);
            place.here = place.split.bed;
            return Fronting(place.split, fx, up, fz, ground, spares, seen) + rimmed >= 0f;
        }
        ref var column = ref seen.StandingAt(this, x, z, fx, fz);
        if (layers.ThroughAll)
        {
            if (column.jointed != Jointed) (column.jointed, column.joint) = (Jointed, Buttress(fx, fz, seen));
            place.joint = column.joint;
            place.here = layers.At(up, column.slants, place.joint);
            if (seen.broad) place.here = place.here.Unsoftened;
        }
        else
        {
            if (layers.Unlike) return Unlike(ref place, fx, up, fz, ground, spares, seen) + rimmed >= 0f;
            place.here = layers.At(up, column.slants);
            if (place.here.Part == LayerPart.Stone && !(seen.broad && layers.page.breaks == LayerBreak.Columns))
            {
                if (column.jointed != place.here.layer) (column.jointed, column.joint) = (place.here.layer, layers.JointAt(place.here, fx, fz));
                place.joint = column.joint;
            }
        }
        float bare = Unworn(place, fx, up, fz, ground, spares, seen, out var on), stands = bare + rimmed;
        if (stands + on.moves * StoneLayers.StandsOut < -Surely) return false;
        if (!layers.page.hollows && stands - on.moves * layers.StandsBackMost > Surely) return true;
        return Worn(place, bare, on, fx, up, fz, ground, seen) + rimmed >= 0f;
    }

    float Unlike(ref Place place, float fx, float up, float fz, float ground, in KeptHere spares, Seen seen)
    {
        place.here = layers.At(fx, up, fz);
        if (place.here.Part is LayerPart.Stone or LayerPart.Soft && !(seen.broad && layers.page.breaks == LayerBreak.Columns)) place.joint = layers.JointAt(place.here, fx, fz);
        if (layers.Fell(ref place.here, place.joint)) place.joint = default;
        place.joint = seen.broad ? layers.PierAt(place.here, fx, fz) : layers.Crumbles(place.here) ? layers.ChunkAt(place.here, fx, fz) : place.joint;
        return Front(place, fx, up, fz, ground, spares, seen);
    }

    const float Surely = 0.01f;
    const int Jointed = int.MaxValue, Unjointed = int.MinValue;

    internal struct Standing
    {
        public int x, z, jointed;
        public Vector3 slants;
        public LayerJoint joint;
    }

    const float AcrossTheFace = 0.75f;

    LayerJoint Buttress(float x, float z, Seen seen)
    {
        var joint = layers.ButtressAt(x, z, true, true, seen.broad);
        if (joint.made == LayerJoint.CleftEast && !IntoTheFace(joint, seen)) joint = layers.ButtressAt(x, z, false, true, seen.broad);
        if (joint.made == LayerJoint.CleftNorth && !IntoTheFace(joint, seen)) joint = layers.ButtressAt(x, z, false, false, seen.broad);
        return joint;
    }

    bool IntoTheFace(in LayerJoint joint, Seen seen)
    {
        ref var c = ref seen.CellAt(this, Mathf.FloorToInt(joint.x * Unit), Mathf.FloorToInt(joint.z * Unit), out _, out _);
        float across = joint.made == LayerJoint.CleftEast ? StoneLayers.East * c.ox + StoneLayers.North * c.oz : StoneLayers.East * c.oz - StoneLayers.North * c.ox;
        return Mathf.Abs(across) < AcrossTheFace * 1024f;
    }

    struct Asking
    {
        public float qx, qz, holds, moves;
    }

    float Front(in Place place, float fx, float up, float fz, float ground, in KeptHere spares, Seen seen) => Worn(place, Unworn(place, fx, up, fz, ground, spares, seen, out var on), on, fx, up, fz, ground, seen);

    float Unworn(in Place place, float fx, float up, float fz, float ground, in KeptHere spares, Seen seen, out Asking on)
    {
        var here = place.here;
        float holds = spares.Holds(up, out float steadies), qx = fx, qz = fz;
        if (place.joint.Any && layers.Whole && holds < 0.3f) (qx, qz) = Toward(place.joint, layers.Keeps(here, place.joint), fx, fz);
        seen.Reads(this, qx, qz, out float tops, out float share);
        float crested = Mathf.Min(1f, tops), spire = Mathf.Max(0f, tops - 1f), moves = share * (1f - holds) * (1f - 0.85f * Mathf.Min(1f, spire)) * (1f - 0.5f * crested);
        if (layers.Unlike) moves = share * (1f - holds) * (1f - 0.45f * Mathf.Min(1f, spire)) * (1f - 0.3f * crested);
        on = new Asking { qx = qx, qz = qz, holds = holds, moves = moves };
        float upon = Mathf.Max(up, Mathf.Min(ground + RimCut * moves, up + moves * Mathf.Max(0f, layers.Upright(here, place.joint, layers.Unlike && place.joint.Any ? Rises(place.joint.x, place.joint.z) : 0f))));
        int deep = seen.Upon.DeepAt(this, Mathf.FloorToInt(qx * Unit), Mathf.FloorToInt(upon * Unit), Mathf.FloorToInt(qz * Unit), out _);
        float front = deep / (float)Unit + holds * (0.85f * back + 0.4f) + 0.5f * CrestHeld * crested + SpireHeld * spire + 2f * steadies - 0.5f * back;
        float sea = (up - NotchAt - (layers.page.turfToTheRim ? NotchWanders * Noise(fx / 13f, fz / 13f, 14) : 0f)) / NotchTall;
        if (sea > -1f && sea < 1f) front -= (seen.broad && layers.page.turfToTheRim ? NotchFromAfar : 1f) * layers.page.notch * Notch * (1f - sea * sea) * (1f - steadies) * (1f - 0.7f * Mathf.Min(1f, spire)) * (0.75f + 0.65f * Noise(fx / 19f, fz / 19f, 9));
        return front;
    }

    float Worn(in Place place, float front, in Asking on, float fx, float up, float fz, float ground, Seen seen)
    {
        front -= on.moves * (layers.StandsBack(place.here, place.joint, on.qx, up, on.qz, 0f) + layers.Brow(fx, fz, ground - up));
        if (!layers.page.hollows || front < 0f || on.holds > 0.05f || on.moves < 0.3f || ground - up < 1.5f) return front;
        float open = layers.Hollow(fx, up, fz, seen.broad, out float round);
        return Mathf.Min(front, Mathf.Max(-open, front - StoneLayers.HollowDeep * round));
    }

    struct Fronts
    {
        public float holds, moves, upon;
    }

    float Fronting(in RockSplit split, float fx, float up, float fz, float ground, in KeptHere spares, Seen seen) => Hollowed(Fronted(split, fx, up, fz, ground, spares, seen, out var on), on, fx, up, fz, ground, seen);

    float Fronted(in RockSplit split, float fx, float up, float fz, float ground, in KeptHere spares, Seen seen, out Fronts on)
    {
        seen.CutAt(this, fx, fz, out float tops, out float cuts, out float cave, out float high);
        float steadies = 0f, holds = spares.Any ? spares.HoldsShallow(up, ground, Faced, out steadies) : 0f, crested = Mathf.Min(1f, tops), spire = Mathf.Max(0f, tops - 1f);
        float moves = cuts * (1f - holds) * (1f - 0.6f * Mathf.Min(1f, spire)) * (1f - 0.35f * crested);
        float upon = Mathf.Max(up, Mathf.Min(ground + RimCut * moves, up + moves * layers.masses.Over(split)));
        on = new Fronts { holds = holds, moves = moves, upon = upon };
        int deep = seen.Upon.DeepAt(this, Mathf.FloorToInt(fx * Unit), Mathf.FloorToInt(upon * Unit), Mathf.FloorToInt(fz * Unit), out _);
        float front = deep / (float)Unit + holds * (0.85f * back + 0.4f) + 0.5f * CrestHeld * crested + SpireHeld * spire + 2f * steadies - 0.5f * back;
        float sea = up > NotchAt + NotchTall + NotchWanders ? 1f : (up - NotchAt - NotchWanders * Noise(fx / 13f, fz / 13f, 14)) / NotchTall;
        if (sea > -1f && sea < 1f) front -= (seen.broad ? NotchFromAfar : 1f) * layers.page.notch * Notch * (1f - sea * sea) * (1f - steadies) * (1f - 0.7f * Mathf.Min(1f, spire)) * (0.75f + 0.65f * Noise(fx / 19f, fz / 19f, 9));
        front -= moves * Mathf.Min(StoneLayers.Farthest, layers.masses.StandsBack(split) + layers.Brow(fx, fz, ground - up) + layers.masses.Cave(cave, up) * (1f - steadies));
        if (up > high) front = Mathf.Min(front, high - up + CutsTo * Mathf.Max(holds, steadies));
        return front;
    }

    float Hollowed(float front, in Fronts on, float fx, float up, float fz, float ground, Seen seen)
    {
        if (!layers.page.hollows || front < 0f || on.holds > 0.05f || on.moves < 0.3f || ground - up < 1.5f) return front;
        float open = layers.Hollow(fx, up, fz, seen.broad, out float round);
        return Mathf.Min(front, Mathf.Max(-open, front - StoneLayers.HollowDeep * round));
    }

    Vector3 SplitSlope(in Place inside, in Place outside, Vector3 hit, Vector3 way, float ground, KeptHere spares, Seen seen)
    {
        const float E = 0.12f;
        var masses = layers.masses;
        bool one = masses.OneFace(inside.split, outside.split);
        if (!one && !inside.split.Same(outside.split)) return masses.Crack(inside.split, outside.split, way);
        var here = inside.split;
        float F(float dx, float dy, float dz)
        {
            float x = hit.x + dx, y = hit.y + dy, z = hit.z + dz;
            return Fronting(one || masses.Rounded ? masses.At(x, y, z, seen.Masses) : masses.Moved(here, dx, dy, dz), x, y, z, ground, spares, seen);
        }
        var n = new Vector3(F(-E, 0f, 0f) - F(E, 0f, 0f), F(0f, -E, 0f) - F(0f, E, 0f), F(0f, 0f, -E) - F(0f, 0f, E));
        return n.sqrMagnitude > 1e-10f ? n.normalized : way.normalized;
    }

    const float RisesOver = 5f;

    float Rises(float x, float z)
    {
        float u = Drawn(x + RisesOver, z) - Drawn(x - RisesOver, z), v = Drawn(x, z + RisesOver) - Drawn(x, z - RisesOver);
        return Mathf.Sqrt(u * u + v * v) / (2f * RisesOver);
    }

    static (float x, float z) Toward(in LayerJoint joint, float keeps, float x, float z) => keeps >= 1f ? (joint.x, joint.z) : (x + keeps * (joint.x - x), z + keeps * (joint.z - z));

    public Vector3 LayerSlope(in Place inside, in Place outside, Vector3 hit, Vector3 way, float ground, in KeptHere spares, Seen seen)
    {
        if (layers.masses != null) return SplitSlope(inside, outside, hit, way, ground, spares, seen);
        if (inside.here.layer != outside.here.layer) return new Vector3(-layers.dipEast, 1f, -layers.dipNorth).normalized * (way.y < 0f ? -1f : 1f);
        if (inside.joint.Any && outside.joint.Any && !inside.joint.Same(outside.joint) && (!layers.Unlike || inside.joint.i != outside.joint.i || inside.joint.j != outside.joint.j)) return layers.JointWay(inside.joint, outside.joint, way);
        if (inside.joint.Any && layers.Whole && !(layers.Keeps(inside.here, inside.joint) < 1f && inside.joint.Same(outside.joint))) return new Vector3(0f, way.y < 0f ? -1f : 1f, 0f);
        const float E = 0.12f;
        var at = inside;
        var held = spares;
        float F(float dx, float dy, float dz)
        {
            var o = at;
            o.here = at.here.Higher(dy);
            return Front(o, hit.x + dx, hit.y + dy, hit.z + dz, ground, held, seen);
        }
        var n = new Vector3(F(-E, 0f, 0f) - F(E, 0f, 0f), F(0f, -E, 0f) - F(0f, E, 0f), F(0f, 0f, -E) - F(0f, 0f, E));
        return n.sqrMagnitude > 1e-10f ? n.normalized : way.normalized;
    }

    static readonly float[] shells = { 0f, 1f, 2.4f, 4.4f, 7.2f, 13f };

    static bool Peeled(ref Place p)
    {
        float wave = 1.3f * Noise(p.s / (Unit * 27f) + (p.cell & 63), p.y / (Unit * 23f), 7), in1 = p.deep / (float)Unit - wave;
        int k = 0;
        while (k < 4 && in1 >= shells[k + 1]) k++;
        int Middle(int shell) => (int)((0.5f * (shells[shell] + shells[shell + 1]) + wave) * Unit);
        int at = Middle(k);
        p.leaf = p.piece.LeafAt(p.s, p.y, at);
        float face = (p.deep - p.calm) / (float)Unit - 0.25f * p.piece.HollowAt(p.s, p.y) / Unit;
        if (face <= 0f || p.piece.Leaf(p.leaf).gone) return true;
        float under = Mathf.Min(face, 9f);
        if (k > 0 && in1 - shells[k] < under && p.piece.Leaf(p.piece.LeafAt(p.s, p.y, Middle(k - 1))).gone) under = in1 - shells[k];
        if (under >= Rounds) return false;
        int back = (int)((Rounds - Mathf.Sqrt(Rounds * Rounds - (Rounds - under) * (Rounds - under))) * Unit);
        return p.piece.Leaf(p.piece.LeafAt(p.s + back, p.y, at)).gone || p.piece.Leaf(p.piece.LeafAt(p.s - back, p.y, at)).gone || p.piece.Leaf(p.piece.LeafAt(p.s, p.y + back, at)).gone || p.piece.Leaf(p.piece.LeafAt(p.s, p.y - back, at)).gone;
    }

    float Calm(int x, int y, int z)
    {
        float along = (x + 0.7f * z) / (Unit * 70f), up = (y - 0.3f * x + 0.2f * z) / (Unit * 55f);
        return CalmMost * Mathf.Clamp01(1.5f * Noise(along + seed % 997, up, 5) + 1.3f * Noise(along * 3.1f, up * 3.1f, 6) - 0.05f);
    }

    float Own(float x, float y, float z)
    {
        float along = x + 0.8f * z, across = 0.7f * x - z;
        return OwnMost * Mathf.Min(0.1f, Noise(along / 24f + seed % 991, (y + 0.3f * across) / 31f, 11) + 0.55f * Noise(along / 11f, (y - 0.4f * across) / 17f, 12) - 0.25f);
    }

    static bool Gone(in Place p)
    {
        ref readonly var l = ref p.piece.Leaf(p.leaf);
        return l.gone || Off(p, l) + p.calm >= 0;
    }

    internal static bool WornAway(in Place at, in Place rock) => Off(at, rock.piece.Leaf(rock.leaf)) + at.calm >= 0;

    static int Off(in Place p, in WallLeaf l) => Off(p.piece, p.s, p.y, p.deep, l);

    static int Off(WallPiece piece, int s, int y, int deep, in WallLeaf l)
    {
        int f = piece.HollowAt(s, y) - deep;
        if (!l.worn) return f;
        long plane = ((long)l.nx * s + (long)l.ny * y + (long)l.nz * deep) / 127 - l.off * Unit / 100;
        long drawn = Math.Min(Math.Max(plane - f, -Unit * 3 / 2), Unit * 3 / 2) * 87 / 100;
        return (int)(f + (l.tone & 3) * (drawn + l.back * Unit / 60) / 3);
    }

    public float Top(float x, float z, Seen seen, float from = float.MaxValue) => Top(x, z, seen, from, true);

    public float TopFromAfar(float x, float z, Seen seen)
    {
        const float Every = 1.5f, Stride = 3f, Deepest = 60f;
        float ground = Ground(x, z, seen.broad), heaped = Heap(x, z, seen.broad), y = Mathf.Max(ground, heaped), least = y - Deepest;
        var spares = Spare(x, z);
        bool Rock(float at) => At(new Vector3(x, at, z), ground, heaped, spares, seen, out _) != RockSide.Air;
        if (Rock(y - 0.02f)) return y;
        while (y > least && !Rock(y)) y -= Stride;
        if (Rock(y + Every)) y += Every;
        return Rock(y + Every * 0.5f) ? y + Every * 0.75f : y + Every * 0.25f;
    }

    float Top(float x, float z, Seen seen, float from, bool held)
    {
        float ground = Ground(x, z, seen.broad), heaped = Heap(x, z, seen.broad), y = Mathf.Min(from, Mathf.Max(ground, heaped)), least = y - 60f;
        if (!InHole(x, z)) return Mathf.Min(from, Drawn(x, z));
        var spares = Spare(x, z);
        bool Rock(float at) => IsRock(new Vector3(x, at, z), ground, heaped, spares, seen);
        while (true)
        {
            if (!Rock(y - 0.02f))
            {
                while (y > least && !Rock(y)) y -= 0.25f;
                float air = y + 0.25f;
                for (int k = 0; k < 6; k++)
                {
                    float half = (y + air) * 0.5f;
                    if (Rock(half)) y = half;
                    else air = half;
                }
            }
            float stone = held && layers?.masses != null && wedged != null ? wedged.HighAt(x, z) : NoHeap;
            if (!held || stone > y - 0.05f) return y;
            float under = y - 0.5f;
            while (under > y - Undercut && Rock(under)) under -= 0.75f;
            if (under <= y - Undercut || y <= least || Holding(x, y, z, seen)) return y;
            if (stone > under) return stone;
            y = under;
        }
    }

    const float Undercut = 12f;

    bool Holding(float x, float y, float z, Seen seen) => Propped(Spare(x, z, seen), Drawn(x, z), y - 0.1f) || Holding(Hold(CliffKey.CellOf(CliffKey.Feet)), x, y, z, seen.Broadly);

    internal bool Propped(in KeptHere spares, float ground, float y) => spares.Propped(ground, y) || layers?.masses != null && spares.UnderAWay(ground, y);

    static bool Holding(CliffHold hold, float x, float y, float z, Seen seen)
    {
        int gx = Mathf.RoundToInt(x / hold.cell), gz = Mathf.RoundToInt(z / hold.cell);
        for (float down = 0.25f; down < 1.3f; down += 0.5f)
            if (hold.Gone(gx, Mathf.RoundToInt((y - down) / hold.cell), gz, seen)) return false;
        return true;
    }

    public bool BearsAt(float x, float y, float z)
    {
        return Bears(x, y, z, MySeen());
    }

    const float BearsWithin = 9f;

    public bool Bears(float x, float y, float z, Seen seen)
    {
        float under = y - 0.5f;
        while (under > y - BearsWithin && At(new Vector3(x, under, z), seen, out _) != RockSide.Air) under -= 0.5f;
        return under <= y - BearsWithin || CliffHold.Stands(this, new Vector3(x, y - 0.3f, z), seen);
    }

    sealed class SeenBy
    {
        public BrokenCliffs of;
        public Seen seen;
    }

    [ThreadStatic] static WeakReference<SeenBy> last;
    readonly System.Collections.Concurrent.ConcurrentDictionary<int, SeenBy> seenBy = new();

    Seen MySeen()
    {
        if (last != null && last.TryGetTarget(out var known) && known.of == this) return known.seen;
        int me = Environment.CurrentManagedThreadId;
        if (!seenBy.TryGetValue(me, out known)) seenBy[me] = known = new SeenBy { of = this, seen = new Seen() };
        if (last == null) last = new WeakReference<SeenBy>(known);
        else last.SetTarget(known);
        return known.seen;
    }

    public float TopAt(float x, float z, float from = float.MaxValue)
    {
        return Top(x, z, MySeen(), from);
    }

    public bool Changed(float x, float z)
    {
        if (!InHole(x, z)) return false;
        float top = TopAt(x, z);
        return Mathf.Abs(top - Drawn(x, z)) > ChangedBy || Slender(x, z, top);
    }

    public const float FootWide = 0.45f, FootDrop = 0.4f;

    public bool Slender(float x, float z) => Slender(x, z, TopAt(x, z));

    bool Slender(float x, float z, float top)
    {
        float least = top - FootDrop;
        return TopAt(x - FootWide, z) < least && TopAt(x + FootWide, z) < least || TopAt(x, z - FootWide) < least && TopAt(x, z + FootWide) < least;
    }

    public const float ChangedBy = 0.15f;

    public Vector3 InWorld(in Place p, Vector3 n, Vector3 inward)
    {
        float s = (n.x + n.y * p.shear / 1024f) * p.turn * 1024f / p.wide;
        return new Vector3(-p.oz / 1024f * s, n.y * 1024f / p.large + s * p.slant / 1024f, p.ox / 1024f * s) + inward * (n.z * 1024f / p.scale);
    }

    public Vector3 Inward(int x, int y, int z, Seen seen)
    {
        const int E = Unit;
        var g = new Vector3(seen.DeepAt(this, x + E, y, z, out _) - seen.DeepAt(this, x - E, y, z, out _), seen.DeepAt(this, x, y + E, z, out _) - seen.DeepAt(this, x, y - E, z, out _), seen.DeepAt(this, x, y, z + E, out _) - seen.DeepAt(this, x, y, z - E, out _));
        return g.sqrMagnitude > 0f ? g.normalized : Vector3.zero;
    }

    public Vector3 WornSlope(in Place p, Vector3 inward)
    {
        const int E = 24;
        var at = p;
        int F(int s, int y, int d)
        {
            var o = at;
            o.s += s;
            o.y += y;
            o.deep += d;
            return Off(o, at.piece.Leaf(at.leaf));
        }
        return InWorld(p, new Vector3(F(E, 0, 0) - F(-E, 0, 0), F(0, E, 0) - F(0, -E, 0), F(0, 0, E) - F(0, 0, -E)) / (2f * E), inward).normalized;
    }

    public Vector3 DrawnSlope(float x, float z)
    {
        const float e = 0.25f;
        return new Vector3(Drawn(x - e, z) - Drawn(x + e, z), 2f * e, Drawn(x, z - e) - Drawn(x, z + e)).normalized;
    }
}
