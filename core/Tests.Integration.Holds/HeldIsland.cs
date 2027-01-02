// An island as the game raises it, asked whether any place on it holds a player (brief 601): its drawn ground (where people worked it the fine skin the game stands one on, for the grid is cut away there), its broken rock as hard as it is close by, its loose rocks, the stones, wood and planks of its rivers and brooks, a gorge's bridge, the farmsteads and small villages on it, and the water of each.
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class HeldIsland
{
    public static RaisedIsland Raised(IslandPlan plan, int world, bool looksAgain = true)
    {
        var island = new RaisedIsland(plan, world);
        IslandPlan.MakingBegins();
        try { RaisingStep.MakeAll(island, () => 0.0); }
        finally { IslandPlan.MakingEnds(); }
        if (!looksAgain) return island;
        (island.Of<BrokenCliffsStep.Made>().rock as ILooksAgain)?.LookAgain();
        MadeWhole.Fill(island);
        return island;
    }

    public static HeldPlaces.Asked Asked(RaisedIsland island, string name, float cell)
    {
        var plan = island.plan;
        int n = island.n;
        float step = island.step, half = plan.half;
        var rock = island.Of<BrokenCliffsStep.Made>().rock;
        var patches = island.Of<GroundOpeningsStep.Made>().patches;
        var a = new HeldPlaces.Asked { name = name, cell = cell, lo = Vector2.one * -half, hi = Vector2.one * half };
        a.ground = Ground(island.fine, island.heights, n, step, half, (i, j) => rock != null && rock.Hole(i, j) || patches != null && patches.Exists(p => p.Holds(i, j)));
        a.solids.AddRange(Skin(island.fine));
        Land(a, island);
        if (patches != null) foreach (var p in patches) a.solids.Add(Of("opening " + p.name, p.verts, p.tris));
        if (rock != null) Rock(a, rock);
        if (island.Of<RocksStep.Made>().rocks is { tris: not null } loose) a.solids.Add(Of("loose rock", loose.verts, loose.tris));
        foreach (var quarter in island.Of<LedgesStep.Made>().quarters ?? new List<LedgesStep.Quarter>()) a.solids.Add(Of("ledges", quarter.levels[0].verts, quarter.levels[0].tris));
        foreach (var piece in island.Of<PathStepsStep.Made>().pieces ?? new List<PathStepsStep.Piece>())
            foreach (var form in new[] { piece.earth[1], piece.things[1] })
                if (form.tris.Length > 0) a.solids.Add(Of("steps in the path", form.verts, form.tris));
        if (island.Of<CliffRockStep.Made>().midPieces is { } pieces) foreach (var p in pieces) if (p != null) a.solids.Add(Of("forest cliff", p.verts, p.tris));
        foreach (var s in island.Of<CayStep.Made>().solids) Box(a, s.what, s.at, s.size, s.turn);
        if (Homes(plan.made) is { } homes)
            foreach (var laid in homes.places)
            {
                var moved = new Vector3(homes.corner.x, 0f, homes.corner.y);
                foreach (var b in PlaceSolids.Of(laid.Plan(), homes.HeightHere)) Box(a, $"{laid.home.name}'s {b.what}", b.middle + moved, b.size, b.turn);
                var (at, triangles) = PlaceSolids.Walls(laid.Plan(), homes.HeightHere);
                a.solids.Add(Of($"{laid.home.name}'s walls", at.Select(p => p + moved).ToList(), triangles));
            }
        var waters = new List<System.Func<Vector3, float>>();
        if (island.Of<RiverRaisingStep.Made>().land is { } river)
        {
            var made = new RiverMade(river, Color.black);
            foreach (var lot in made.lots)
            {
                var piece = RiverPieces.Made(made.things, lot, RiverKey.Solid);
                a.solids.Add(Of("river stone or wood", piece.at, piece.tris));
            }
            waters.Add(at => RiverWading.At(river, at, out float level, out _) ? level : HeldPlaces.Dry);
        }
        if (island.Of<BrookRaisingStep.Made>().land is { } brooks)
        {
            var made = new BrookMade(brooks, Color.black, Color.black);
            foreach (var s in made.stretches) a.solids.Add(Of("brook stone or plank", s.far.at, s.far.tris));
        }
        if (island.Of<GorgeRaisingStep.Made>() is { rock: { } gorge } g)
        {
            waters.Add(at => GorgeWading.At(gorge, at, out float level, out _) ? level : HeldPlaces.Dry);
            var bridge = g.things.bridge;
            for (int k = 0; k < bridge.planks; k++)
            {
                float along = (k + 0.5f) * RopeBridge.PlankEvery;
                if (!bridge.Holds(along, 0f)) continue;
                Vector3 middle = bridge.Place(along, 0f, 0f), ahead = bridge.Place(along + 0.1f, 0f, 0f) - middle, up = bridge.Place(along, 0f, 0.1f) - middle;
                Box(a, "rope bridge", middle, new Vector3(0.9f, 0.06f, RopeBridge.PlankEvery * 1.2f), Quaternion.LookRotation(ahead, up));
            }
        }
        var bed = Bed(a.ground, island.fine);
        a.water = (x, z) =>
        {
            float most = 0f, high = float.NaN;
            foreach (var w in waters)
            {
                if (float.IsNaN(high)) high = rock != null && rock.InHole(x, z) ? rock.TopAt(x, z) : bed(x, z);
                most = Mathf.Max(most, w(new Vector3(x, high, z)));
            }
            return most;
        };
        return a;
    }

    public static System.Func<float, float, float> Ground(FineGround fine, float[] heights, int n, float step, float half, System.Func<int, int, bool> hole) => (x, z) =>
    {
        int i = Mathf.Clamp(Mathf.FloorToInt((x + half) / step), 0, n - 2), j = Mathf.Clamp(Mathf.FloorToInt((z + half) / step), 0, n - 2);
        return fine != null && fine.Holds(i, j) || hole(i, j) ? float.NaN : BeachPlants.GroundAt(heights, n, step, half, new Vector2(x, z));
    };

    public static System.Func<float, float, float> Bed(System.Func<float, float, float> ground, FineGround fine) => (x, z) =>
        ground(x, z) is var high && float.IsNaN(high) && fine != null && fine.HeightAt(new Vector2(x, z), out float skin) ? skin : high;

    const float SkinSquare = 32f;

    public static IEnumerable<HeldPlaces.Solid> Skin(FineGround fine)
    {
        var squares = new Dictionary<(int, int), HeldPlaces.Solid>();
        for (int t = 0; fine != null && t < fine.tris.Length; t += 3)
        {
            Vector3 a = fine.Drawn[fine.tris[t]], b = fine.Drawn[fine.tris[t + 1]], c = fine.Drawn[fine.tris[t + 2]];
            var key = (Mathf.FloorToInt(a.x / SkinSquare), Mathf.FloorToInt(a.z / SkinSquare));
            if (!squares.TryGetValue(key, out var square)) squares[key] = square = new HeldPlaces.Solid("worked ground");
            square.Face(a, b, c);
        }
        return squares.Values;
    }

    static HomesLand Homes(IMadeGround made) => made switch { HomesLand homes => homes, RiverGround river => Homes(river.before), BrookGround brook => Homes(brook.before), _ => null };

    const float Shallows = -2f, Round = 12f;

    static void Land(HeldPlaces.Asked a, RaisedIsland island)
    {
        Vector2 lo = Vector2.one * float.MaxValue, hi = -lo;
        for (int k = 0; k < island.heights.Length; k++)
        {
            if (island.heights[k] < Shallows) continue;
            var p = new Vector2(k % island.n, k / island.n) * island.step - Vector2.one * island.plan.half;
            (lo, hi) = (Vector2.Min(lo, p), Vector2.Max(hi, p));
        }
        (a.lo, a.hi) = (Vector2.Max(a.lo, lo - Vector2.one * Round), Vector2.Min(a.hi, hi + Vector2.one * Round));
    }

    public static void Rock(HeldPlaces.Asked a, IBrokenRock rock)
    {
        var keys = new List<CliffKey>();
        for (int level = CliffKey.Near; level >= 0 && keys.Count == 0; level--) keys.AddRange(rock.Chunks.At(level));
        var solids = new HeldPlaces.Solid[keys.Count];
        System.Threading.Tasks.Parallel.For(0, keys.Count, k =>
        {
            rock.Piece(keys[k], out var solid);
            if (solid == null || solid.Empty && solid.stones.Count == 0) return;
            var at = new List<Vector3>(solid.at);
            var tris = new List<int>(solid.tris);
            foreach (var stone in solid.stones) CliffSolid.Lay(stone, at, tris);
            solids[k] = Of("rock", at, tris);
        });
        a.solids.AddRange(solids.Where(s => s != null));
        foreach (var (_, solid) in rock.Standing()) if (!solid.Empty) a.solids.Add(Of("standing rock", solid.at, solid.tris));
        foreach (var s in a.solids.Where(s => s.name is "rock" or "standing rock").ToList()) s.name = "rock";
    }

    public static HeldPlaces.Solid Of(string name, IReadOnlyList<Vector3> at, IReadOnlyList<int> tris)
    {
        var s = new HeldPlaces.Solid(name);
        s.Mesh(at, tris);
        return s;
    }

    public static void Box(HeldPlaces.Asked a, string what, Vector3 middle, Vector3 size, Quaternion turn)
    {
        var s = new HeldPlaces.Solid(what);
        s.Box(middle, size, turn);
        a.solids.Add(s);
    }
}
