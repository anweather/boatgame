using System.Collections.Generic;
using UnityEngine;

// The fresh water an island's own ground holds, before its sites are placed (#1593): on a wet, high island (as its river needs) every hollow is full: the largest that are over 1 m deep, 2,000 m2 and a five-hundredth of the island are lakes, flat at their lip, and the rest are ground filled to theirs. And where its springs rise: at a hill lake's outlet, else at the stream heads, where 1% of the land has first drained together, the highest first, off the shore and never on a crest. An island of inner valleys (`IslandValleys`) is drained by its own streams and holds no lake. Nothing is rolled: it is read from the ground.
public sealed class HillWater
{
    public const float LakeDeep = 1f, LakeLeast = 2000f, LakeShare = 0.002f, Hollow = 0.01f, LandingClear = 40f;
    public const int MostLakes = 5;
    public const float HeadShare = 0.01f, HeadShore = 25f, HeadLowest = 2f, CrestRing = 16f, SpringRoom = 7f;

    public readonly List<HillLake> lakes = new();
    float[] fill;
    int wide;
    float reach, step;
    List<Vector2> springs;

    public static bool Wants(IslandRecipe recipe) => OldLand.Holds(recipe) || recipe.form != Landform.Valleys && recipe.wetness >= IslandMaker.RiverWetness && recipe.peak >= IslandMaker.RiverPeak;

    public static Flood Of(IslandShape shape, System.Func<Vector2, float> height) => new(shape.recipe.Reach, height, shape.Old is { Whole: true } ? Flood.WideOnAGreat : Flood.MostWide);

    public static void Lay(IslandShape shape, bool full)
    {
        shape.Water = null;
        var water = new HillWater();
        if (full && Wants(shape.recipe))
        {
            var flood = Of(shape, shape.Natural);
            water.Fill(flood, shape);
            shape.Water = water;
            if (!IslandCheck.Fit(shape)) shape.Water = water = new HillWater();
            water.springs = water.Rising(flood, shape);
        }
        shape.Water = water;
    }

    public List<Vector2> Springs(IslandShape shape) => springs ??= Rising(new Flood(shape.recipe.Reach, shape.Natural), shape);

    public static List<List<int>> Hollows(Flood flood)
    {
        int n = flood.ground.Length;
        bool Full(int c) => flood.ground[c] > 0f && flood.filled[c] - flood.ground[c] > Hollow;
        var seen = new bool[n];
        var hollows = new List<List<int>>();
        var stack = new Stack<int>();
        for (int first = 0; first < n; first++)
        {
            if (seen[first] || !Full(first)) continue;
            var cells = new List<int>();
            seen[first] = true;
            stack.Push(first);
            while (stack.Count > 0)
            {
                int c = stack.Pop();
                cells.Add(c);
                for (int dy = -1; dy <= 1; dy++)
                    for (int dx = -1; dx <= 1; dx++)
                    {
                        int o = c + dy * flood.wide + dx;
                        if (seen[o] || !Full(o)) continue;
                        seen[o] = true;
                        stack.Push(o);
                    }
            }
            hollows.Add(cells);
        }
        return hollows;
    }

    static float Least(Flood flood) => Mathf.Max(LakeLeast, flood.Land * LakeShare);

    public static List<List<int>> LakesOf(Flood flood, List<List<int>> hollows)
    {
        var found = hollows.FindAll(h => h.Count * flood.step * flood.step > Least(flood) && h.Exists(c => flood.filled[c] - flood.ground[c] > LakeDeep));
        found.Sort((a, b) => a.Count != b.Count ? b.Count.CompareTo(a.Count) : a[0].CompareTo(b[0]));
        return found;
    }

    void Fill(Flood flood, IslandShape shape)
    {
        var hollows = Hollows(flood);
        var wanted = LakesOf(flood, hollows);
        if (wanted.Count > 0)
        {
            var landings = IslandCheck.Landings(shape);
            wanted.RemoveAll(cells => cells.Exists(c => landings.Exists(l => (l.shore - flood.At(c)).magnitude < LandingClear + HillLake.Bank)));
        }
        if (wanted.Count > MostLakes) wanted.RemoveRange(MostLakes, wanted.Count - MostLakes);
        wide = flood.wide;
        reach = flood.reach;
        step = flood.step;
        fill = new float[flood.ground.Length];
        void Level(List<int> cells)
        {
            foreach (int c in cells) fill[c] = flood.filled[c] - flood.ground[c];
        }
        foreach (var h in hollows)
            if (!wanted.Contains(h)) Level(h);
        foreach (var cells in wanted)
        {
            var lake = HillLake.In(flood, cells, p => Raised(p, shape.Dry(p)));
            if (lake != null && lake.area > Least(flood) && lake.deepest > LakeDeep) lakes.Add(lake);
            else Level(cells);
        }
        lakes.Sort((a, b) => b.surface.CompareTo(a.surface));
    }

    public float Raised(Vector2 p, float ground)
    {
        if (fill == null || ground <= 0f || Mathf.Abs(p.x) >= reach || Mathf.Abs(p.y) >= reach) return ground;
        return ground + Flood.Between(fill, wide, reach, step, p);
    }

    public HillLake LakeAt(Vector2 p, float raised)
    {
        foreach (var l in lakes)
            if (l.Holds(p, raised)) return l;
        return null;
    }

    public bool Within(Vector2 p, float far)
    {
        foreach (var l in lakes)
            if (l.Within(p, far)) return true;
        return false;
    }

    public float Banked(Vector2 p, float own, float worked)
    {
        if (worked >= own) return worked;
        foreach (var l in lakes)
            if (l.Off(p) <= HillLake.Bank) worked = Mathf.Max(worked, Mathf.Min(own, l.surface));
        return worked;
    }

    List<Vector2> Rising(Flood flood, IslandShape shape)
    {
        var rise = new List<Vector2>();
        foreach (var l in lakes)
        {
            var p = l.Outlet(SpringRoom);
            if (!Within(p, SpringRoom) && !OnACrest(shape, p)) rise.Add(p);
        }
        foreach (var p in Heads(flood, shape))
            if (!Within(p, SpringRoom)) rise.Add(p);
        return rise;
    }

    static List<Vector2> Heads(Flood flood, IslandShape shape)
    {
        float least = Mathf.Max(flood.Land * HeadShare, 3f * flood.step * flood.step);
        int n = flood.ground.Length;
        var fed = new bool[n];
        for (int c = 0; c < n; c++)
            if (flood.drains[c] >= least && flood.flow[c] >= 0) fed[flood.flow[c]] = true;
        var heads = new List<int>();
        for (int c = 0; c < n; c++)
        {
            if (fed[c] || flood.ground[c] <= HeadLowest || flood.drains[c] < least) continue;
            var p = flood.At(c);
            if (shape.Inland(p, out _) >= HeadShore && !OnACrest(shape, p)) heads.Add(c);
        }
        heads.Sort((a, b) => flood.ground[a] != flood.ground[b] ? flood.ground[b].CompareTo(flood.ground[a]) : a.CompareTo(b));
        return heads.ConvertAll(flood.At);
    }

    public static float OverIts(IslandShape shape, Vector2 p)
    {
        float round = 0f;
        for (int k = 0; k < 8; k++)
        {
            float a = k * Mathf.PI / 4f;
            round += shape.Natural(p + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * CrestRing);
        }
        return shape.Natural(p) - round / 8f;
    }

    public float DrainedTo(Flood flood, Vector2 p)
    {
        int x = Mathf.RoundToInt((p.x + flood.reach) / flood.step), y = Mathf.RoundToInt((p.y + flood.reach) / flood.step);
        float most = 0f;
        for (int k = 0; k < 9; k++) most = Mathf.Max(most, flood.drains[Mathf.Clamp(y + k / 3 - 1, 0, flood.wide - 1) * flood.wide + Mathf.Clamp(x + k % 3 - 1, 0, flood.wide - 1)]);
        foreach (var l in lakes)
            if ((l.Outlet(SpringRoom) - p).sqrMagnitude < 1f)
                for (int c = 0; c < flood.drains.Length; c++)
                    if (l.Off(flood.At(c)) == 0f) most = Mathf.Max(most, flood.drains[c]);
        return most;
    }

    static bool OnACrest(IslandShape shape, Vector2 p) => OverIts(shape, p) > 0f;
}
