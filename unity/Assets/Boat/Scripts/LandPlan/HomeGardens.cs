using System.Collections.Generic;
using UnityEngine;

// The taro gardens at the back of home's village (#202): two beds of rows on the levellest low ground near the huts, clear of the path, what is built and each other, forty-two rows in all as Nel counts them (two down and forty up after a storm), the nearer to the hill path standing well and the other lazy, water standing between the rows; and the tall breadfruit Kas climbs, the tallest tree on the island, off to one side of the view from the top and near enough to the huts to see what is cooking. Found on the ground, never written down as places.
public sealed class HomeGardens
{
    public const int Rows = 42;
    public const float RowApart = 1.15f, PlantApart = 0.92f, WayClear = 2.4f, Lowest = 1.7f, Highest = 9f, Near = 24f, Far = 95f, Water = 1.9f;
    public const float TreeNear = 40f, TreeFar = 92f, TreeSeen = 12f, TreeClear = 8f, TreeSide = 25f;

    static readonly float[] Levels = { 0.16f, 0.24f, 0.36f };

    public struct Bed
    {
        public Vector2 middle, along;
        public float length;
        public int rows;
        public bool lazy;

        public Vector2 Across => new Vector2(-along.y, along.x);
        public float Deep => rows * RowApart;

        public bool Holds(Vector2 p, float past)
        {
            var off = p - middle;
            return Mathf.Abs(Vector2.Dot(off, along)) < length * 0.5f + past && Mathf.Abs(Vector2.Dot(off, Across)) < Deep * 0.5f + past;
        }
    }

    public readonly List<Bed> beds = new();
    public Vector2? tree;

    public HomeGardens(HomeWalk walk, System.Func<Vector2, float> height, System.Func<Vector2, bool> taken, System.Func<Vector2, float> fromPath)
    {
        var first = walk.bends.Count > 1 ? walk.bends[1].at : walk.village - walk.toVillage * 30f;
        int left = Rows;
        foreach (float level in Levels)
        {
            foreach (var (rows, length) in new[] { (20, 21f), (18, 17f), (15, 14f), (12, 12f), (7, 10f) })
            {
                if (beds.Count > 0 || Found(walk, height, taken, fromPath, first, rows, length, false, null, level) is not { } bed) continue;
                beds.Add(bed);
                left -= rows;
            }
            if (beds.Count > 0) break;
        }
        foreach (float level in Levels)
            foreach (var (rows, length) in new[] { (Rows, 22f), (Rows, 16f), (11, 14f), (7, 12f), (4, 9f) })
                while (left > 0 && Found(walk, height, taken, fromPath, walk.village, Mathf.Min(rows, left), length, true, beds, level) is { } bed)
                {
                    beds.Add(bed);
                    left -= bed.rows;
                }
        tree = Tree(walk, height, taken, fromPath);
    }

    public bool Holds(Vector2 p, float past = 0f)
    {
        foreach (var b in beds)
            if (b.Holds(p, past)) return true;
        return false;
    }

    static Bed? Found(HomeWalk walk, System.Func<Vector2, float> height, System.Func<Vector2, bool> taken, System.Func<Vector2, float> fromPath, Vector2 by, int rows, float length, bool lazy, List<Bed> others, float level)
    {
        if (rows <= 0) return null;
        Bed? best = null;
        float least = float.MaxValue;
        for (float y = -Far; y <= Far; y += 3f)
            for (float x = -Far; x <= Far; x += 3f)
            {
                var at = walk.village + new Vector2(x, y);
                float from = (at - walk.village).magnitude;
                if (from < Near || from > Far) continue;
                float here = height(at);
                if (here < Lowest || here > Highest) continue;
                var down = new Vector2(height(at + new Vector2(6f, 0f)) - height(at - new Vector2(6f, 0f)), height(at + new Vector2(0f, 6f)) - height(at - new Vector2(0f, 6f)));
                var along = down.sqrMagnitude > 1e-4f ? new Vector2(-down.y, down.x).normalized : Vector2.right;
                var bed = new Bed { middle = at, along = along, length = length, rows = rows, lazy = lazy };
                float uneven = 0f;
                bool fits = true;
                for (int i = -2; i <= 2 && fits; i++)
                    for (int j = -2; j <= 2 && fits; j++)
                    {
                        var p = at + along * (i * 0.25f * length) + bed.Across * (j * 0.25f * bed.Deep);
                        float h = height(p);
                        uneven = Mathf.Max(uneven, Mathf.Abs(h - here));
                        fits = h > Lowest - 0.4f && !taken(p) && fromPath(p) > WayClear;
                        if (fits && others != null)
                            foreach (var o in others) fits &= !o.Holds(p, 4f);
                    }
                if (!fits || uneven / (0.5f * Mathf.Max(length, bed.Deep)) > level) continue;
                float cost = uneven * 4f + 0.12f * (at - by).magnitude;
                if (cost >= least) continue;
                least = cost;
                best = bed;
            }
        return best;
    }

    Vector2? Tree(HomeWalk walk, System.Func<Vector2, float> height, System.Func<Vector2, bool> taken, System.Func<Vector2, float> fromPath)
    {
        Vector2? best = null;
        float least = float.MaxValue;
        var from = walk.bends.Count > 0 ? walk.bends[0].at : walk.At(walk.length * 0.4f, out _);
        for (float y = -TreeFar; y <= TreeFar; y += 2f)
            for (float x = -TreeFar; x <= TreeFar; x += 2f)
            {
                var at = walk.village + new Vector2(x, y);
                float away = (at - walk.village).magnitude;
                if (away < TreeNear || away > TreeFar || taken(at) || fromPath(at) < TreeClear || Holds(at, 5f)) continue;
                var off = at - walk.top;
                float along = Vector2.Dot(off, walk.toVillage), aside = Mathf.Abs(off.x * walk.toVillage.y - off.y * walk.toVillage.x);
                if (along < 10f || aside < TreeSide * Mathf.Clamp01(along / 60f) + 6f) continue;
                float h = height(at);
                if (h < 3f || h > 16f) continue;
                float rise = new Vector2(height(at + new Vector2(2f, 0f)) - height(at - new Vector2(2f, 0f)), height(at + new Vector2(0f, 2f)) - height(at - new Vector2(0f, 2f))).magnitude / 4f;
                if (rise > 0.4f) continue;
                float cost = Mathf.Abs((at - from).magnitude - 15f) + 0.35f * away + 20f * rise;
                if (cost >= least) continue;
                least = cost;
                best = at;
            }
        return best;
    }

    static float U(int seed, int salt, int i, int j) => Seeded.Grain(unchecked(seed * 13 + salt * 7919), i, j);

    public void Lay(int seed, System.Func<Vector2, float> height, System.Func<Vector2, bool> taken, List<PlantedPiece> pieces)
    {
        for (int b = 0; b < beds.Count; b++)
        {
            var bed = beds[b];
            int plants = Mathf.FloorToInt(bed.length / PlantApart), waters = Mathf.FloorToInt(bed.length / Water);
            for (int r = 0; r < bed.rows; r++)
            {
                float across = (r - (bed.rows - 1) * 0.5f) * RowApart;
                for (int k = 0; k < plants; k++)
                {
                    if (bed.lazy && U(seed, 71 + b, r, k) < 0.16f) continue;
                    var p = bed.middle + bed.along * ((k - (plants - 1) * 0.5f) * PlantApart + 0.16f * (U(seed, 72 + b, r, k) - 0.5f)) + bed.Across * (across + 0.14f * (U(seed, 73 + b, r, k) - 0.5f));
                    if (taken(p)) continue;
                    float size = (bed.lazy ? 0.72f : 1.08f) * Mathf.Lerp(0.8f, 1.2f, U(seed, 74 + b, r, k));
                    pieces.Add(new PlantedPiece { kind = IslandPlant.Taro, shape = (byte)(U(seed, 75 + b, r, k) < 0.5f ? 0 : 1), at = new Vector3(p.x, height(p) - 0.02f, p.y), size = size, high = size, turn = U(seed, 76 + b, r, k) * 360f, up = Vector3.up });
                }
                if (r + 1 == bed.rows) continue;
                for (int k = 0; k < waters; k++)
                {
                    var p = bed.middle + bed.along * ((k - (waters - 1) * 0.5f) * Water) + bed.Across * (across + RowApart * 0.5f);
                    if (taken(p)) continue;
                    float turn = Mathf.Atan2(bed.along.x, bed.along.y) * Mathf.Rad2Deg;
                    var ahead = bed.along * (Water * 0.5f);
                    float climb = (height(p + ahead) - height(p - ahead)) / Water, side = (height(p + bed.Across * 0.3f) - height(p - bed.Across * 0.3f)) / 0.6f;
                    var up = new Vector3(-bed.along.x * climb - bed.Across.x * side, 1f, -bed.along.y * climb - bed.Across.y * side).normalized;
                    pieces.Add(new PlantedPiece { kind = IslandPlant.RowWater, shape = (byte)((r + k) % 2), at = new Vector3(p.x, height(p) + 0.05f, p.y), size = 1f, high = 1f, turn = turn, up = up });
                }
            }
        }
    }
}
