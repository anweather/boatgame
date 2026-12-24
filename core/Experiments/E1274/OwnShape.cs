// What an island's own shape costs from afar and how many are wanted (#1672): each kind and size made alone on one thread, at 48, 64 and 96 points a side beside the stand-in and the coarse island, and how far its outline at 12 km stands from the coarse island's; then the islands round a ship on five seeds, at a start and under way at 20 knots.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

public static class OwnShape
{
    public static readonly int[] Points = { 48, 64, 96 };
    public const float Knots = 0.514444f, Speed = 20f * Knots, Eye = Outline.Eye;
    public const int Sides = 8;

    static double Ms(Action act) => Timed.Ms(act);

    static float Middle(IEnumerable<float> of)
    {
        var all = of.OrderBy(x => x).ToList();
        return all.Count == 0 ? 0f : all[all.Count / 2];
    }

    static float Tenth(IEnumerable<float> of)
    {
        var all = of.OrderBy(x => x).ToList();
        return all.Count == 0 ? 0f : all[Math.Min(all.Count - 1, (int)(all.Count * 0.9f))];
    }

    public static float MostMoved(ForestFar.Shape a, float halfA, ForestFar.Shape b, float halfB, float away, int sides = Sides)
    {
        float most = 0f;
        for (int k = 0; k < sides; k++)
        {
            var toEye = IslandShape.Compass(k * 360f / sides);
            most = Mathf.Max(most, FarSkyline.Moved(FarSkyline.Of(a, halfA, away, toEye, WorldShapes.Now, Eye, Outline.Pixel), FarSkyline.Of(b, halfB, away, toEye, WorldShapes.Now, Eye, Outline.Pixel)));
        }
        return most;
    }

    sealed class Row
    {
        public string kind;
        public IslandScale scale;
        public float outline, standIn, fitted, coarse, standInMoved;
        public float[] made = new float[Points.Length], moved = new float[Points.Length], tris = new float[Points.Length];
        public float standInTris, coarseTris;
    }

    static Row Measured(World1 w, PlacedIsland p)
    {
        var row = new Row { kind = p.recipe.biome.name, scale = p.recipe.scale };
        IslandPlan outline = null;
        ForestFar.Shape standIn = null, coarseFar = null;
        IslandShape shape = null;
        row.outline = (float)Ms(() => outline = MadeIslands.Outline(p));
        row.standIn = (float)Ms(() => standIn = IslandFar.For(new IslandSeen(outline), w.seed).Packed());
        row.fitted = (float)Ms(() => shape = IslandMaker.Fitted(p.recipe, out _));
        IslandPlan coarse = null;
        row.coarse = (float)Ms(() =>
        {
            coarse = MadeIslands.CoarseOf(p, shape);
            coarseFar = IslandFar.For(new IslandSeen(coarse), w.seed).Packed();
        });
        row.standInTris = standIn.tris.Length / 3;
        row.coarseTris = coarseFar.tris.Length / 3;
        row.standInMoved = MostMoved(standIn, outline.half, coarseFar, coarse.half, 12000f + p.recipe.Reach);
        for (int k = 0; k < Points.Length; k++)
        {
            var fresh = IslandMaker.Fitted(p.recipe, out _);
            ForestFar.Shape own = null;
            int n = Points[k];
            row.made[k] = (float)Ms(() => own = IslandFar.For(new IslandSeen(MadeIslands.OwnFarOf(p, fresh, n)), w.seed).Packed());
            if (own.n != n) throw new Exception($"{own.n} points and not {n}");
            row.tris[k] = own.tris.Length / 3;
            row.moved[k] = MostMoved(own, coarse.half, coarseFar, coarse.half, 12000f + p.recipe.Reach);
        }
        return row;
    }

    static string Line(string name, List<Row> r)
    {
        string N(Func<Row, float> of, string f = "0.0") => $"{Middle(r.Select(of)).ToString(f)} / {Tenth(r.Select(of)).ToString(f)}";
        var s = new StringBuilder($"| {name} | {r.Count} | {N(x => x.outline + x.standIn)} | {N(x => x.fitted)} |");
        for (int k = 0; k < Points.Length; k++)
        {
            int q = k;
            s.Append($" {N(x => x.made[q])} |");
        }
        s.Append($" {N(x => x.coarse)} | {N(x => x.standInMoved)} |");
        for (int k = 0; k < Points.Length; k++)
        {
            int q = k;
            s.Append($" {N(x => x.moved[q])} |");
        }
        s.Append($" {N(x => x.standInTris, "0")} | {N(x => x.tris[1], "0")} | {N(x => x.coarseTris, "0")} |");
        return s.ToString();
    }

    public static string Cost(int each)
    {
        var rows = new List<Row>();
        for (int seed = 1; seed <= 5; seed++)
        {
            var w = World1.Of(seed);
            var sample = w.Sample(int.MaxValue).Select(i => i.placed).GroupBy(p => p.recipe.scale).SelectMany(g => g.Take(each)).ToList();
            if (seed == 1) Measured(w, sample[0]);
            foreach (var p in sample) rows.Add(Measured(w, p));
        }
        var said = new StringBuilder("Milliseconds on one thread, the middle one / the worst tenth. Moved: pixels the outline at 12 km off the shore stands from the coarse island's, the worst of eight sides.\n\n");
        string head = "| | islands | stand-in, all | its recipe fitted | own, 48 | own, 64 | own, 96 | coarse, 160 | moved: stand-in | moved: 48 | moved: 64 | moved: 96 | triangles: stand-in | own, 64 | coarse |\n|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|";
        said.AppendLine(head);
        foreach (var g in rows.GroupBy(r => r.scale).OrderBy(g => g.Key)) said.AppendLine(Line(g.Key.ToString(), g.ToList()));
        said.AppendLine(Line("**all**", rows));
        said.AppendLine().AppendLine(head);
        foreach (var g in rows.GroupBy(r => r.kind).OrderBy(g => g.Key)) said.AppendLine(Line(g.Key, g.ToList()));
        return said.ToString();
    }

    static float SeenFrom(PlacedIsland p, float up) => Mathf.Min(Reach.LowSeenTo, Reach.OverHorizon(up, p.recipe.peak + Reach.PalmsTallest));

    static List<PlacedIsland> Round(World1 w, Vector2 at, Func<PlacedIsland, float> within) => w.placed.Where(p => World.Distance(p.centre, at) - p.recipe.Reach < within(p)).ToList();

    public static string Wanted()
    {
        const float Step = 250f, Long = 100000f;
        const int Ways = 12;
        var said = new StringBuilder("| seed | within 25 km at the start | its top over the horizon, start | from 25 m up, start | past 12 km of those | under way, within 25 km: middle / most | from 25 m up: middle / most | new ones an hour at 20 knots, within 25 km | new from 25 m up |\n|---|---|---|---|---|---|---|---|---|\n");
        for (int seed = 1; seed <= 5; seed++)
        {
            var w = World1.Of(seed);
            var home = IslandPlan.Home(seed).DockHead;
            float Looks(PlacedIsland p) => SeenFrom(p, Eye + Reach.LooksFrom);
            float Now(PlacedIsland p) => SeenFrom(p, Eye);
            var wide = Round(w, home, _ => 25000f);
            var looks = Round(w, home, Looks);
            var counts = new List<float>();
            var looked = new List<float>();
            int fresh = 0, freshLooked = 0;
            float sailed = 0f;
            for (int k = 0; k < Ways; k++)
            {
                var from = home + IslandShape.Compass(k * 360f / Ways) * 3000f;
                var way = IslandShape.Compass(k * 360f / Ways + (Seeded.Unit(seed, k, 1672) - 0.5f) * 40f);
                HashSet<int> had = null, hadLooked = null;
                for (float s = 0f; s < Long; s += Step)
                {
                    var at = from + way * s;
                    var a = Round(w, at, _ => 25000f).Select(p => p.key).ToHashSet();
                    var b = Round(w, at, Looks).Select(p => p.key).ToHashSet();
                    counts.Add(a.Count);
                    looked.Add(b.Count);
                    if (had != null)
                    {
                        fresh += a.Count(x => !had.Contains(x));
                        freshLooked += b.Count(x => !hadLooked.Contains(x));
                        sailed += Step;
                    }
                    had = a;
                    hadLooked = b;
                }
            }
            float hours = sailed / Speed / 3600f;
            said.AppendLine($"| {seed} | {wide.Count} | {Round(w, home, Now).Count} | {looks.Count} | {looks.Count(p => World.Distance(p.centre, home) - p.recipe.Reach > MadeIslands.MakeWithin)} | {Middle(counts):0} / {counts.Max():0} | {Middle(looked):0} / {looked.Max():0} | {fresh / hours:0.0} | {freshLooked / hours:0.0} |");
        }
        return said.ToString();
    }

    public static string Cities()
    {
        var said = new StringBuilder("| city | fitted and own shape, ms | settled, ms | moved at 12 km between them, pixels | at 20 km |\n|---|---|---|---|---|\n");
        var w = World1.Of(1);
        foreach (var p in w.placed.Where(p => w.sites.cityKeys.Contains(p.key)))
        {
            ForestFar.Shape own = null, settled = null;
            IslandPlan plan = null;
            double a = Ms(() => own = IslandFar.For(new IslandSeen(plan = MadeIslands.OwnFarOf(p, IslandMaker.Fitted(p.recipe, out _))), 1).Packed());
            IslandShape s = null;
            double b = Ms(() => s = w.Isle(p).Settled());
            settled = IslandFar.For(new IslandSeen(MadeIslands.CoarseOf(p, s)), 1).Packed();
            said.AppendLine($"| {w.sites.NameOf(p.key)}, {p.recipe.Line()} | {a:0} | {b:0} | {MostMoved(own, plan.half, settled, plan.half, 12000f + p.recipe.Reach):0.00} | {MostMoved(own, plan.half, settled, plan.half, 20000f + p.recipe.Reach):0.00} |");
        }
        return said.ToString();
    }
}
