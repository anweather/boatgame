// The home island seen from above for whoever plants it: where its village, path, bends, streams, places and shores are, in metres from the island's middle, and a shaded map of its heights.
using System;
using System.IO;
using System.Linq;
using UnityEngine;

public static class HomeMap
{
    public static void Said(int seed, string file)
    {
        IslandWorld.Current.GrowHome(true);
        var plan = IslandPlan.Home(seed);
        var g = plan.Grown;
        Vector2 L(Vector2 p) => p - plan.centre;
        string P(Vector2 p) => $"({p.x:0}, {p.y:0}) {plan.Height(plan.centre + p):0.0} m";
        Console.WriteLine($"centre {plan.centre.x:0},{plan.centre.y:0} half {plan.half} step {plan.GridStep}");
        Console.WriteLine($"village {P(L(plan.village))} way {plan.villageWay.x:0.00},{plan.villageWay.y:0.00} round {plan.villageRound} dock from {P(L(plan.dockFrom))} head {P(L(plan.DockHead))}");
        Console.WriteLine($"weather from {GroundLayers.WeatherFrom(seed)}; summit {P(L(g.HighestAt))}; west peak {P(L(g.WestPeak))}; falls {P(L(g.FallsAt))}; wreck {P(L(g.wreckCentre))}; gap {P(L(g.gap))}");
        var pts = plan.path.points;
        float run = 0f;
        for (int i = 0; i < pts.Count; i++)
        {
            if (i > 0) run += new Vector2(pts[i].x - pts[i - 1].x, pts[i].z - pts[i - 1].z).magnitude;
            if (i % 6 == 0 || i == pts.Count - 1) Console.Write($"{run:0}m {P(L(new Vector2(pts[i].x, pts[i].z)))}; ");
        }
        Console.WriteLine($"\npath top {P(L(plan.path.Top))}");
        foreach (var s in g.streams) Console.WriteLine($"stream {s.Length:0} m from {P(L(s.at[0]))} to mouth {P(L(s.mouth))}, nearest the village {s.at.OrderBy(p => (p - plan.village).magnitude).Select(p => P(L(p)) + " " + (p - plan.village).magnitude.ToString("0")).First()}, nearest the path's top {s.at.Min(p => (p - plan.path.Top).magnitude):0}");
        foreach (var p in HomePlaces.Of(g).all) Console.WriteLine($"{p.kind} {P(p.local)}");
        foreach (var f in Flax.Stands(plan)) Console.WriteLine($"flax {P(new Vector2(f.x, f.z) - plan.centre)}");
        foreach (var k in g.kept) Console.WriteLine($"kept {k.name} {L(k.from)} {L(k.to)} {k.round} {k.water}");
        HomeVillageLaid.Made = true;
        HomeVillageLaid.Fill();
        for (float y = 250f; y >= 40f; y -= 8f)
        {
            Console.Write($"{y,4:0} ");
            for (float x = 680f; x <= 890f; x += 8f)
            {
                var q = plan.centre + new Vector2(x, y);
                float h = plan.Height(q);
                Console.Write((q - plan.village).magnitude < 4f ? "  VV" : plan.path.From(q) < 2.5f ? $" *{h:0}".PadLeft(4) : IslandPlan.VillageStandsOn(plan, q) ? "  HH" : $"{h,4:0}");
            }
            Console.WriteLine();
        }
        var laid = HomeVillageLaid.PlanOf(plan);
        Console.WriteLine("village reach " + plan.VillageReach + " spring " + (laid.site.At(HomeVillageWorks.SpringAt.x, HomeVillageWorks.SpringAt.y) - plan.centre) + " garden " + (laid.site.At(2.6f, -21f) - plan.centre) + " tree " + (laid.site.At(HomeVillageWorks.Tree.x, HomeVillageWorks.Tree.y) - plan.centre));
        foreach (var h in laid.huts) Console.WriteLine($"  {h.name} {h.at - plan.centre}");
        var birds = new System.Collections.Generic.List<Colony>();
        Colony.Of(plan, birds);
        foreach (var b in birds) Console.WriteLine($"roost {b.kind.name} {b.count} at {P(new Vector2(b.roost.x, b.roost.z) - plan.centre)}");
        var home = IslandPlan.MakeGrownHome(seed, false, true).planted.home;
        home.Ready();
        foreach (var b in home.walk.bends) Console.WriteLine($"bend {b.along:0} m {b.at} turned {b.turned:0}");
        foreach (var b in home.gardens.beds) Console.WriteLine($"bed {b.middle} along {b.along} {b.rows} rows of {b.length} m lazy {b.lazy}, {home.Height(b.middle):0.0} m up");
        Console.WriteLine($"tall tree {home.gardens.tree} uncut {home.oldTree} seat {home.walk.seat} grove {home.groveAt} onward {string.Join(" ", home.walk.onward)}");
        int w = 1000;
        float a = plan.half;
        var px = new byte[w * w * 3];
        System.Threading.Tasks.Parallel.For(0, w, j =>
        {
            for (int i = 0; i < w; i++)
            {
                var p = new Vector2(-a + 2f * a * i / w, a - 2f * a * j / w);
                var q = plan.centre + p;
                float h = plan.Height(q), e = plan.Height(q + new Vector2(3f, 0f)), n = plan.Height(q + new Vector2(0f, 3f));
                float shade = Mathf.Clamp(0.75f + (h - e) * 0.12f + (n - h) * -0.12f, 0.2f, 1.2f);
                var z = g.Zone(q);
                var c = z switch { GrownZone.Deep => new Color(0.1f, 0.2f, 0.4f), GrownZone.Reef => new Color(0.5f, 0.6f, 0.5f), GrownZone.Lagoon => new Color(0.3f, 0.7f, 0.7f), GrownZone.Strand => new Color(0.9f, 0.85f, 0.6f), GrownZone.SaltScrub => new Color(0.6f, 0.7f, 0.4f), GrownZone.Gardens => new Color(0.95f, 0.7f, 0.3f), GrownZone.Lowland => new Color(0.4f, 0.65f, 0.3f), GrownZone.StreamBank => new Color(0.2f, 0.5f, 0.6f), GrownZone.Montane => new Color(0.2f, 0.45f, 0.2f), GrownZone.CloudForest => new Color(0.5f, 0.5f, 0.7f), GrownZone.DryLee => new Color(0.75f, 0.6f, 0.35f), _ => new Color(0.8f, 0.8f, 0.8f) } * shade;
                if (plan.path.From(q) < 1.6f) c = new Color(1f, 0f, 0f);
                if ((q - plan.village).magnitude < 3f) c = new Color(1f, 0f, 1f);
                int k = (j * w + i) * 3;
                px[k] = (byte)(Mathf.Clamp01(c.r) * 255f); px[k + 1] = (byte)(Mathf.Clamp01(c.g) * 255f); px[k + 2] = (byte)(Mathf.Clamp01(c.b) * 255f);
            }
        });
        using var o = File.Create(file);
        o.Write(System.Text.Encoding.ASCII.GetBytes($"P6 {w} {w} 255\n"));
        o.Write(px);
    }
}
