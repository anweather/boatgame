// The clefts and pockets of an island's broken cliffs choked with fallen stone (brief 601, HollowsChoked), looked for over the whole of it once the rock is worked out, in the metre cubes the rock close by is drawn from; what is found is kept with the rock, the cubes are let go.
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
        public readonly (int[] many, List<float> floor, List<float> roof)[] made;

        public CubeTiles(List<(int x, int y, int z)> chunks)
        {
            foreach (var (cx, cy, cz) in chunks) spans[(cx, cz)] = spans.TryGetValue((cx, cz), out var had) ? (Mathf.Min(had.lo, cy), Mathf.Max(had.hi, cy)) : (cy, cy);
            all = new List<(int x, int z)>(spans.Keys);
            all.Sort();
            made = new (int[], List<float>, List<float>)[all.Count];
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

    void ChokePockets()
    {
        var hold = new CliffHold(this, 1f, Hold(CliffKey.CellOf(CliffKey.Feet)));
        var tiles = new CubeTiles(BrokenSkin.Chunks(this, 1f));
        if (tiles.all.Count == 0) return;
        LowWork.For(0, tiles.all.Count, t =>
        {
            var seen = new Seen();
            var at = tiles.all[t];
            var (many, floor, roof) = tiles.made[t] = (new int[CubeTiles.Side * CubeTiles.Side], new List<float>(), new List<float>());
            for (int o = 0; o < many.Length; o++)
            {
                int had = floor.Count;
                Floors(hold, at.x, at.z, o, tiles.spans[at].lo, tiles.spans[at].hi, seen, floor, roof);
                many[o] = floor.Count - had;
            }
        });
        Kept(tiles.Choked(), hold, tiles.x * CubeTiles.Side, tiles.z * CubeTiles.Side, tiles.wide, tiles.deep);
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
                if (!said.TryGetValue(o, out float had) || had < h) said[o] = h;
            }
        if (said.Count == 0) return;
        var at = new int[2 * said.Count];
        var high = new float[said.Count];
        int k = 0;
        foreach (var (c, h) in said) (at[2 * k], at[2 * k + 1], high[k++]) = (x0 + c % wide, z0 + c / wide, h);
        pockets = new ChokedPockets(at, high);
    }

    static bool InCubes(CliffHold hold, int x, int y, int z, Seen seen) => (CliffHold.Column(hold.Rock(x >> 5, y >> 5, z >> 5, seen), (z & 31) * CliffHold.Side + (x & 31)) >> (y & 31) & 1u) != 0u;

    void Floors(CliffHold hold, int x, int z, int o, int lo, int hi, Seen seen, List<float> floor, List<float> roof)
    {
        const int side = CliffHold.Side;
        float px = x * side + o % side, pz = z * side + o / side;
        int solid = lo * side - 1, most = (hi + 1) * side;
        bool rock = true;
        uint bits = 0u;
        for (int y = lo * side; y <= most; y++)
        {
            if ((y & 31) == 0) bits = y == most ? 0u : CliffHold.Column(hold.Rock(x, y >> 5, z, seen), o);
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

        float Surface(int y, bool rockLow)
        {
            float low = y, high = y + 1f;
            for (int k = 0; k < 4; k++)
            {
                float half = (low + high) * 0.5f;
                if (At(new Vector3(px, half, pz), seen, out _) != RockSide.Air == rockLow) low = half;
                else high = half;
            }
            return low;
        }
    }
}
