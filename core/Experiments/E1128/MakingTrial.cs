// The parts of an island's making the core can run, copied from the raising steps' Make (GroundStep, CliffsStep, CliffRockStep, PalmsStep, ForestStep, WaterfallStep, RocksStep, PlantsStep, PathStonesStep) in their make order, one after another, each timed in processor seconds, and what each would draw counted.
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public sealed class MakingTrial
{
    public static readonly string[] Steps = { "ground", "cliffs", "palms", "forest", "falls", "rocks", "plants", "stones" };

    public readonly Dictionary<string, double> seconds = new();
    public int n, groundTris, farTris, cliffTris, rocks, rockTris, rockFarTris, trees, palms, fallen, beach, flora, inland, stones;
    public double Total
    {
        get
        {
            double t = 0;
            foreach (var s in seconds.Values) t += s;
            return t;
        }
    }

    public int Plants => beach + flora + inland + fallen;
    public int Tris => groundTris + cliffTris + rockTris;

    public static MakingTrial Make(IslandPlan plan, int worldSeed)
    {
        var m = new MakingTrial();
        double last = Work.Seconds();
        void Took(string step)
        {
            double now = Work.Seconds();
            m.seconds[step] = (m.seconds.TryGetValue(step, out var had) ? had : 0) + now - last;
            last = now;
        }

        var cliffs = plan.tall != null ? ForestCliffs.Of(plan) : null;
        Took("cliffs");
        var palmList = PalmGroves.Place(plan, worldSeed);
        m.palms = palmList.Count;
        Took("palms");

        int n = plan.GridPoints(out float step);
        m.n = n;
        var heights = new float[n * n];
        var verts = new Vector3[n * n];
        var normals = new Vector3[n * n];
        var colors = new Color[n * n];
        var made = plan.made;
        var areasOf = IslandPlan.FineAreasOf;
        var areas = areasOf == null ? null : areasOf(plan);
        var looks = made != null ? new Color[n * n] : null;
        var overs = made != null ? new Vector4[n * n] : null;
        void Row(int j)
        {
            for (int i = 0; i < n; i++)
            {
                var local = new Vector2(-plan.half + i * step, -plan.half + j * step);
                float h = plan.Shape(plan.centre + local, out float coral, out float rock, out _);
                heights[j * n + i] = h;
                verts[j * n + i] = new Vector3(local.x, h, local.y);
                colors[j * n + i] = new Color(coral, rock, 0f, 1f);
                if (made == null) continue;
                var c = MadeLooks.Drawn(made, local, out bool water, out overs[j * n + i]);
                looks[j * n + i] = c;
                if (water) colors[j * n + i].a = 0f;
            }
        }
        if (made == null) GridRows.Each(n, Row);
        else for (int j = 0; j < n; j++) Row(j);
        GridRows.Each(n, j =>
        {
            for (int i = 0; i < n; i++) normals[j * n + i] = GrassPlan.GroundNormal(heights, n, step, i, j);
        });
        var skin = areas != null && areas.Count > 0 ? FineGround.Of(areas, heights, colors, n, step, plan.half, plan.centre, plan.DrawnFine) : null;
        if (skin != null && !skin.Any) skin = null;
        System.Func<int, int, bool> fineHole = skin == null ? null : skin.Holds;
        Took("ground");
        ForestRock cliffRock = null;
        if (cliffs != null)
        {
            cliffRock = ForestRock.Of(cliffs, heights, n, step, plan.half);
        }
        Took("cliffs");
        System.Func<int, int, bool> cliffHole = cliffRock == null ? null : cliffRock.Holds;
        System.Func<int, int, bool> hole = cliffHole == null ? fineHole : fineHole == null ? cliffHole : (i, j) => fineHole(i, j) || cliffHole(i, j);
        var tris = GroundTiles.Grid(n, n, hole);
        m.groundTris = tris.Length / 3;
        if (GroundTiles.Across(n) > 1) GroundTiles.Cut(verts, n, hole);
        var layers = GroundLayers.Make(heights, n, step, plan.half, GroundLayers.WeatherFrom(worldSeed), plan.seed, plan.AnchorShift, GrownGroundLook.WetOf(plan));
        int far = (n - 1) / 4 + 1;
        m.farTris = GroundTiles.Grid(far, far).Length / 3;
        Took("ground");

        var standing = new List<Vector2>();
        foreach (var p in palmList) standing.Add(p.Foot);

        if (cliffRock != null)
        {
            var keys = cliffRock.Chunks(ForestRock.Mid);
            var pieces = new ForestRock.Piece[keys.Count];
            Parallel.For(0, keys.Count, k => pieces[k] = cliffRock.Mesh(keys[k]));
            foreach (var p in pieces) if (p != null && !p.Empty) m.cliffTris += p.tris.Length / 3;
        }
        Took("cliffs");

        if (plan.tall != null || plan.Grown != null)
        {
            var trees = plan.Grown != null ? GrownForest.Place(plan, heights, n, step) : ForestTrees.Place(plan);
            m.trees = trees.Count;
            foreach (var t in trees) if (!ForestTrees.Low(t.kind)) standing.Add(new Vector2(t.foot.x, t.foot.z));
        }
        Took("forest");

        float Drawn(Vector2 xz)
        {
            var local = xz - plan.centre;
            float fx = (local.x + plan.half) / step, fy = (local.y + plan.half) / step;
            int i = Mathf.Clamp((int)fx, 0, n - 2), j = Mathf.Clamp((int)fy, 0, n - 2);
            float u = Mathf.Clamp01(fx - i), v = Mathf.Clamp01(fy - j);
            return IslandPlan.Between(heights[j * n + i], heights[j * n + i + 1], heights[(j + 1) * n + i], heights[(j + 1) * n + i + 1], u, v);
        }
        if (plan.tall != null) FallsShape.Of(plan, Drawn);
        else if (plan.Grown != null) FallsShape.OfGrown(plan, Drawn);
        Took("falls");

        var rockMade = IslandRocks.Build(IslandWorld.Current.Options, plan, heights, n, step, standing, GroundLayers.WeatherFrom(worldSeed));
        m.rocks = rockMade.rocks.Count;
        m.rockTris = rockMade.tris == null ? 0 : rockMade.tris.Length / 3;
        m.rockFarTris = rockMade.farTris == null ? 0 : rockMade.farTris.Length / 3;
        if (rockMade.verts != null && rockMade.tris != null) LandLevels.BySize(rockMade.verts, rockMade.tris, RocksStep.Square, RocksStep.From, RocksStep.Least);
        Took("rocks");

        if (plan.tall != null)
        {
            m.flora = ZoneFlora.Build(plan, heights, n, step, layers, null, standing).Count;
        }
        else
        {
            var fallenLogs = FallenPalms.Place(plan, palmList, heights, n, step);
            m.fallen = fallenLogs.Count;
            var stems = new List<Vector2>(standing);
            foreach (var f in fallenLogs) stems.Add(f.Middle);
            var beachPieces = BeachPlants.Build(plan, heights, n, step, stems);
            m.beach = beachPieces.Count;
            var shade = PalmGroves.Shade(palmList);
            var floraPieces = ShoreFlora.Build(plan, heights, n, step, layers, shade, beachPieces, stems);
            floraPieces.AddRange(GardenFlora.Build(plan, heights, n, step, layers, shade, stems));
            floraPieces.AddRange(ZoneFlora.ClearOf(ZoneFlora.Build(plan, heights, n, step, layers, shade, stems), floraPieces));
            m.flora = floraPieces.Count;
            var rounds = new List<InlandPlants.Round>();
            foreach (var f in floraPieces) rounds.Add(new InlandPlants.Round { at = f.Local, reach = f.Reach * 1.1f });
            foreach (var f in fallenLogs)
                for (int k = -2; k <= 2; k++) rounds.Add(new InlandPlants.Round { at = f.Middle + f.Way * (f.length * 0.25f * k), reach = f.length * 0.15f });
            m.inland = InlandPlants.Build(plan, heights, n, step, layers, shade, beachPieces, rounds).Count;
        }
        Took("plants");

        System.Func<Vector2, float> groundAt = local => skin != null && skin.HeightAt(local, out float h) ? h : IslandRocks.GroundAt(heights, n, step, plan.half, local);
        var pathStones = PathStones.Of(plan.WornPaths(), groundAt, plan.centre);
        m.stones = pathStones == null ? 0 : pathStones.stones.Count;
        Took("stones");
        return m;
    }
}
