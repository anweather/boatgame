// The clefts and pockets of an island's broken cliffs choked with fallen stone (brief 601, HollowsChoked), looked for over the whole of it once the rock is worked out, in the metre cubes the rock close by is drawn from; what is found is kept with the rock, the cubes are let go.
using System;
using System.Collections.Generic;
using UnityEngine;

public sealed partial class BrokenCliffs
{
    const int AirOver = 2;
    ChokedPockets pockets;

    sealed class CubeTiles
    {
        public const int Side = CliffHold.Side;
        public readonly Dictionary<(int x, int z), (int lo, int hi)> spans = new();
        public readonly List<(int x, int z)> all;
        public readonly int x = int.MaxValue, z = int.MaxValue, wide, deep;
        public readonly (int[] many, float[] floor, float[] roof)[] made;

        public CubeTiles(List<(int x, int y, int z)> chunks)
        {
            foreach (var (cx, cy, cz) in chunks) spans[(cx, cz)] = spans.TryGetValue((cx, cz), out var had) ? (Mathf.Min(had.lo, cy), Mathf.Max(had.hi, cy)) : (cy, cy);
            all = new List<(int x, int z)>(spans.Keys);
            all.Sort();
            made = new (int[], float[], float[])[all.Count];
            int east = int.MinValue, north = int.MinValue;
            foreach (var (tx, tz) in all) (x, z, east, north) = (Mathf.Min(x, tx), Mathf.Min(z, tz), Mathf.Max(east, tx), Mathf.Max(north, tz));
            if (all.Count > 0) (wide, deep) = ((east - x + 1) * Side, (north - z + 1) * Side);
        }

        public int Cell(int t, int o) => ((all[t].z - z) * Side + o / Side) * wide + (all[t].x - x) * Side + o % Side;

        bool Ends(int t, int o)
        {
            var (tx, tz) = all[t];
            int i = o % Side, j = o / Side;
            return i == 0 && !spans.ContainsKey((tx - 1, tz)) || i == Side - 1 && !spans.ContainsKey((tx + 1, tz)) || j == 0 && !spans.ContainsKey((tx, tz - 1)) || j == Side - 1 && !spans.ContainsKey((tx, tz + 1));
        }

        public HollowsChoked Choked()
        {
            var first = new int[wide * deep + 1];
            var free = new bool[wide * deep];
            for (int t = 0; t < all.Count; t++)
                for (int o = 0; o < Side * Side; o++) (first[Cell(t, o) + 1], free[Cell(t, o)]) = (made[t].many[o], Ends(t, o));
            for (int c = 0; c < wide * deep; c++) first[c + 1] += first[c];
            float[] floors = new float[first[wide * deep]], roofs = new float[floors.Length];
            for (int t = 0; t < all.Count; t++)
                for (int o = 0, k = 0; o < Side * Side; o++)
                    for (int g = first[Cell(t, o)]; g < first[Cell(t, o) + 1]; g++, k++) (floors[g], roofs[g]) = (made[t].floor[k], made[t].roof[k]);
            return new HollowsChoked(wide, deep, first, floors, roofs, free);
        }
    }

    const float SurelyJumps = 0.7f, SurelyJumpsLeaning = 0.4f, SurelyFits = 2.5f;
    const int DoubtLeast = 3;

    void ChokePockets()
    {
        var hold = Hold(CliffKey.CellOf(CliffKey.Near));
        var tiles = new CubeTiles(BrokenSkin.Chunks(this, 1f));
        if (tiles.all.Count == 0) return;
        using var filling = new System.Threading.ThreadLocal<(List<float> floor, List<float> roof)>(() => (new List<float>(), new List<float>()));
        LowWork.For(0, tiles.all.Count, t =>
        {
            var seen = new Seen();
            var at = tiles.all[t];
            var stands = new uint[tiles.spans[at].hi - tiles.spans[at].lo + 1][];
            for (int y = 0; y < stands.Length; y++) stands[y] = hold.Tidied(at.x, tiles.spans[at].lo + y, at.z, seen);
            var (floor, roof) = filling.Value;
            floor.Clear();
            roof.Clear();
            var many = new int[CubeTiles.Side * CubeTiles.Side];
            var tops = hold.Tops(at.x, at.z, seen);
            for (int o = 0; o < many.Length; o++)
            {
                int had = floor.Count;
                Floors(stands, at.x, at.z, o, tiles.spans[at].lo, tops[2 * o], tops[2 * o + 1], seen, floor, roof);
                many[o] = floor.Count - had;
            }
            tiles.made[t] = (many, floor.ToArray(), roof.ToArray());
        });
        var hollows = tiles.Choked();
        int x0 = tiles.x * CubeTiles.Side, z0 = tiles.z * CubeTiles.Side;
        Kept(hollows, hold, x0, z0, tiles.wide, tiles.deep);
        doubted = Waiting(new HollowsChoked.Packed(hollows), x0, z0, tiles.wide, layers?.masses != null);
    }

    static Func<StandsOnRock, (List<Look> looks, Func<Vector3, bool> surely)> Waiting(HollowsChoked.Packed hollows, int x0, int z0, int across, bool leaning) => town => Doubts(hollows.Whole(), x0, z0, across, leaning, town);

    static (List<Look> looks, Func<Vector3, bool> surely) Doubts(HollowsChoked hollows, int x0, int z0, int across, bool leaning, StandsOnRock town)
    {
        var looks = new List<Look>();
        foreach (var (c, wide, deep) in hollows.Doubts(leaning ? SurelyJumpsLeaning : SurelyJumps, SurelyFits, leaning ? 1 : DoubtLeast, leaning, town == null ? null : (i, j, floor) => town.Bars(x0 + i, z0 + j, floor)))
        {
            var lo = new Vector2(x0 + c % across, z0 + c / across);
            looks.Add(new Look(lo, lo + new Vector2(wide, deep), 0, 0));
        }
        bool Surely(Vector3 p, int x, int z) => hollows.Surely(x - x0, z - z0, p.y) && !(town?.Bars(x, z, p.y) ?? false);
        return (looks, p => Surely(p, Mathf.RoundToInt(p.x), Mathf.RoundToInt(p.z)));
    }

    void Kept(HollowsChoked hollows, CliffHold hold, int x0, int z0, int wide, int deep)
    {
        var seen = new Seen();
        var said = new SortedDictionary<int, float>();
        foreach (var (c, h) in hollows.heaped)
            for (int d = 0; d < 9; d++)
            {
                int i = c % wide + d % 3 - 1, j = c / wide + d / 3 - 1, o = j * wide + i;
                if (i < 0 || j < 0 || i >= wide || j >= deep) continue;
                if (d != 4 && (hollows.heaped.ContainsKey(o) || !InCubes(hold, x0 + i, Mathf.FloorToInt(h), z0 + j, seen))) continue;
                if (layers?.masses != null && Hollowed(hold, x0 + i, Mathf.FloorToInt(h), z0 + j, seen)) continue;
                if (!said.TryGetValue(o, out float had) || had < h) said[o] = h;
            }
        if (layers?.masses != null) LetPillarsGo(said, hold, x0, z0, wide, seen);
        if (said.Count == 0) return;
        var at = new int[2 * said.Count];
        var high = new float[said.Count];
        int k = 0;
        foreach (var (c, h) in said) (at[2 * k], at[2 * k + 1], high[k++]) = (x0 + c % wide, z0 + c / wide, h);
        pockets = new ChokedPockets(at, high);
        var changed = new HashSet<(int x, int z)>();
        for (int c = 0; c < high.Length; c++) changed.Add((at[2 * c] >> 5, at[2 * c + 1] >> 5));
        ChangedAfar(changed);
    }

    const int OpenSides = 2, OpenHigh = 2, PillarRounds = 12;

    static void LetPillarsGo(SortedDictionary<int, float> said, CliffHold hold, int x0, int z0, int wide, Seen seen)
    {
        for (int round = 0; round < PillarRounds; round++)
        {
            var stands = new List<int>();
            foreach (var (c, h) in said)
                if (Bared(said, hold, c, h, x0, z0, wide, seen) > OpenHigh) stands.Add(c);
            foreach (int c in stands) said.Remove(c);
            if (stands.Count == 0) return;
        }
    }

    static int Bared(SortedDictionary<int, float> said, CliffHold hold, int c, float h, int x0, int z0, int wide, Seen seen)
    {
        int x = x0 + c % wide, z = z0 + c / wide, bared = 0;
        for (int y = Mathf.FloorToInt(h) - 1; y > h - 4 * ShelvesUnder && !InCubes(hold, x, y, z, seen); y--)
        {
            int open = 0;
            for (int d = 0; d < 4; d++)
            {
                int i = d == 0 ? 1 : d == 1 ? -1 : 0, j = d == 2 ? 1 : d == 3 ? -1 : 0;
                if (!InCubes(hold, x + i, y, z + j, seen) && !(said.TryGetValue(c + j * wide + i, out float beside) && beside > y)) open++;
            }
            if (open >= OpenSides) bared++;
        }
        return bared;
    }

    const int ShelvesUnder = 14;

    static bool Hollowed(CliffHold hold, int x, int y, int z, Seen seen)
    {
        int air = 0, down = 0;
        while (down < ShelvesUnder && !InCubes(hold, x, y - down, z, seen)) down++;
        for (; down < ShelvesUnder; down++)
            if (!InCubes(hold, x, y - down, z, seen)) air++;
        return air > 1;
    }

    static bool InCubes(CliffHold hold, int x, int y, int z, Seen seen) => (CliffHold.Column(hold.Rock(x >> 5, y >> 5, z >> 5, seen), (z & 31) * CliffHold.Side + (x & 31)) >> (y & 31) & 1u) != 0u;

    void Floors(uint[][] stands, int x, int z, int o, int lo, float ground, float heap, Seen seen, List<float> floor, List<float> roof)
    {
        const int side = CliffHold.Side;
        float px = x * side + o % side, pz = z * side + o / side;
        int ix = (x * side + o % side) * Unit, iz = (z * side + o / side) * Unit;
        bool plain = cuts == null && seen.ScarsAt(this, ix, iz).Length == 0;
        int solid = lo * side - 1, most = (lo + stands.Length) * side;
        bool rock = true;
        uint bits = 0u;
        for (int y = lo * side; y <= most; y++)
        {
            if ((y & 31) == 0) bits = y == most ? 0u : CliffHold.Column(stands[(y >> 5) - lo], o);
            bool here = (bits >> (y & 31) & 1u) != 0u;
            if (here && !rock)
            {
                if (y - solid - 1 < AirOver) RemoveLast();
                else roof[roof.Count - 1] = Surface(y - 1, false);
            }
            if (!here && rock)
            {
                floor.Add(Mathf.Max(0f, Surface(y - 1, true)));
                roof.Add(float.MaxValue);
                solid = y - 1;
            }
            rock = here;
        }

        void RemoveLast()
        {
            floor.RemoveAt(floor.Count - 1);
            roof.RemoveAt(roof.Count - 1);
        }

        bool Stone(float up)
        {
            if (up >= ground && up >= heap) return false;
            return plain ? Rocky(ix, (int)(up * Unit), iz, ground, heap, seen) : At(new Vector3(px, up, pz), seen, out _) != RockSide.Air;
        }

        float Surface(int y, bool rockLow)
        {
            float low = y, high = y + 1f;
            for (int k = 0; k < 4; k++)
            {
                float half = (low + high) * 0.5f;
                if (Stone(half) == rockLow) low = half;
                else high = half;
            }
            return low;
        }
    }
}
