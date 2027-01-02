// Which islands of a world have a cliff a plank walk can lie on (brief 700): every island whose peak is high enough, its ground as the game makes it, asked at 26, 31 and 36 m for a stretch with deep water close under it; then a walk is laid there on the land's own heights, walked from end to end and stepped off every two metres, and only where all that goes well is it said to hold one. `plank-rock` lays it on the island's cliffs as the game breaks and draws them, not on its heights. Usage: islands plank-sites <world> [<world> ...], or islands plank-rock <world>:<key> ...
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class PlankSitesTool
{
    static readonly float[] Highs = { 26f, 31f, 36f };
    const float Reach = 9f;

    public static int Run(string[] args)
    {
        foreach (int world in args.Skip(1).Select(int.Parse))
        {
            var source = MadeIslands.Use(new IslandWorld());
            int asked = 0;
            foreach (var placed in IslandLayout.All(world, source.InWorld.HandMade(world)).Where(p => p.recipe.peak > 40f).OrderBy(p => (p.centre - World.HomeCentre).magnitude))
            {
                asked++;
                var plans = new List<IslandPlan>();
                source.In(world, placed.i, placed.j, plans);
                var plan = plans.Find(p => (p.centre - placed.centre).magnitude < 1f);
                if (plan == null) continue;
                float H(Vector2 q) => plan.Shape(plan.centre + q, out _, out _, out _);
                Tell(world, placed, plan, H);
            }
            Console.WriteLine($"world {world}: {asked} islands over 40 m asked");
        }
        return 0;
    }

    public static int Rock(string[] args)
    {
        foreach (string which in args.Skip(1))
        {
            var isle = new BrokenCliffsIsle(which);
            var broken = isle.Broken(Walls, true);
            var seen = new BrokenCliffs.Seen();
            bool Solid(Vector3 p) => broken.InHole(p.x, p.z) ? broken.At(p, seen, out _) != RockSide.Air : p.y < broken.Drawn(p.x, p.z);
            string said = null, why = "no stretch even enough";
            foreach (float high in Highs)
                foreach (var s in PlankSites.Of(q => broken.Drawn(q.x, q.y), isle.half - 30f, high, Reach))
                    said ??= Laid(q => broken.Drawn(q.x, q.y), s, Solid, ref why);
            Console.WriteLine($"{which}\t{(said == null ? $"not on its broken rock: {why}" : $"HOLDS ONE on its broken rock\t{said}")}");
        }
        return 0;
    }

    const string Walls = "unity/Assets/StreamingAssets/Cliffs";

    static void Tell(int world, PlacedIsland placed, IslandPlan plan, Func<Vector2, float> height)
    {
        string first = null;
        foreach (float high in Highs)
            foreach (var s in PlankSites.Of(height, Mathf.Min(plan.half, 900f), high, Reach))
            {
                first ??= FormattableString.Invariant($"a cliff {s.length:0} m long at {high:0} m up");
                string why = null, said = Laid(height, s, null, ref why);
                if (said == null) continue;
                Console.WriteLine($"{world}:{placed.key}\t{placed.recipe.biome.id}\t{(placed.centre - World.HomeCentre).magnitude / 1000f:0.0} km\tHOLDS ONE\t{said}");
                return;
            }
        if (first != null) Console.WriteLine($"{world}:{placed.key}\t{placed.recipe.biome.id}\t{(placed.centre - World.HomeCentre).magnitude / 1000f:0.0} km\tnot quite\t{first}, too crooked, or a fall would meet rock");
    }

    static string Laid(Func<Vector2, float> height, PlankSite site, Func<Vector3, bool> solid, ref string why)
    {
        foreach (float length in new[] { 78f, 62f })
        foreach (var stretch in PlankSites.Stretches(site, length).Take(solid == null ? 1 : 8))
        {
            var middle = stretch[stretch.Count / 2];
            var near = Near(height, middle);
            Vector2 on = stretch[^1] - stretch[0], left = new(-on.y, on.x);
            bool seaLeft = near(middle + left.normalized * 9f) < near(middle - left.normalized * 9f);
            IPlankRock Stone(PlankLine l) => solid == null ? new PlankHeightRock(l, near) : new PlankAskedRock(l, solid);
            var points = solid == null ? stretch : PlankSites.Onto(stretch, seaLeft, Stone, site.high);
            var line = new PlankLine(-PlankSites.Runs, points, seaLeft);
            var rock = Stone(line);
            Func<Vector3, bool> hard = solid ?? (p => near(new Vector2(p.x, p.z)) > p.y);
            var walk = new PlankWalk(line, rock, length, site.high, 7);
            var feet = new PlankFeet();
            feet.Lay(walk);
            if (!Walked(walk, feet))
            {
                why = FormattableString.Invariant($"one cannot walk it to its end at {middle.x:0}:{middle.y:0}");
                continue;
            }
            float clear = Falls(walk, feet, hard);
            if (clear < 0.8f)
            {
                why = FormattableString.Invariant($"a fall meets rock ({clear:0.0} m) at {middle.x:0}:{middle.y:0}, {site.high:0} m up");
                continue;
            }
            float bends = Enumerable.Range(0, (int)length / 4).Sum(k => Mathf.Abs(line.Turns(4f * k + 2f, 4f))) * Mathf.Rad2Deg;
            return FormattableString.Invariant($"{length:0} m long, {site.high:0} m up, bends {bends:0} degrees in all, at {middle.x:0}:{middle.y:0} from the island's middle; a fall clears the rock by {clear:0.0} m");
        }
        return null;
    }

    static Func<Vector2, float> Near(Func<Vector2, float> height, Vector2 middle)
    {
        const int n = 221;
        const float half = 110f;
        var kept = new float[n * n];
        for (int j = 0; j < n; j++)
            for (int i = 0; i < n; i++) kept[j * n + i] = height(middle + new Vector2(i - half, j - half));
        return p =>
        {
            float u = Mathf.Clamp(p.x - middle.x + half, 0f, n - 1.001f), v = Mathf.Clamp(p.y - middle.y + half, 0f, n - 1.001f);
            int i = (int)u, j = (int)v;
            return Mathf.Lerp(Mathf.Lerp(kept[j * n + i], kept[j * n + i + 1], u - i), Mathf.Lerp(kept[(j + 1) * n + i], kept[(j + 1) * n + i + 1], u - i), v - j);
        };
    }

    static bool Walked(PlankWalk walk, PlankFeet feet)
    {
        var body = new PlankBody();
        body.Stand(feet, walk.line.Place(0.4f, walk.Tread(0.4f), 0.5f * (walk.Inner(0.4f) + walk.Outer(0.4f))));
        for (int k = 0; k < 60 * 90; k++)
        {
            float s = walk.line.Near(body.at).x, ahead = Mathf.Min(s + 0.6f, walk.length - 0.1f);
            if (s > walk.length - 0.6f) return body.falls == 0;
            Vector3 goal = walk.line.Place(ahead, 0f, 0.4f * walk.Inner(ahead) + 0.6f * walk.Outer(ahead));
            body.Step(1f / 60f, feet, walk.line, new Vector2(goal.x - body.at.x, goal.z - body.at.z).normalized * PlankBody.Pace, 1f, 0f, null);
        }
        return false;
    }

    static float Falls(PlankWalk walk, PlankFeet feet, Func<Vector3, bool> solid)
    {
        float least = float.MaxValue;
        for (float s = 1f; s < walk.length - 1f; s += 2f)
        {
            if (Mathf.Abs(s - walk.niche.along) < walk.niche.half) continue;
            var body = new PlankBody();
            body.Stand(feet, walk.line.Place(s, walk.Tread(s), walk.Outer(s) - 0.2f));
            for (int k = 0; k < 60 * 3 && body.state == PlankIs.Walks; k++) body.Step(1f / 60f, feet, walk.line, walk.line.Seaward(s) * 1.5f, 1f, 0f, null);
            if (body.state == PlankIs.Walks) return -1f;
            for (int k = 0; k < 60 * 9 && body.state == PlankIs.Falls; k++)
            {
                body.Step(1f / 60f, feet, walk.line, Vector2.zero, 1f, 0f, null);
                for (float round = 0f; round < 6.2f; round += 0.785f)
                    for (float d = 0f; d < 1.6f; d += 0.4f)
                        if (solid(body.at + new Vector3(d * Mathf.Cos(round), 0f, d * Mathf.Sin(round)))) least = Mathf.Min(least, d);
            }
            if (solid(new Vector3(body.at.x, -3f, body.at.z))) return -1f;
        }
        return Mathf.Min(least, 1.6f);
    }
}
