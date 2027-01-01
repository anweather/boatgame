// An island from the sea near and far at once, for the ashore bench (#1709): the eyes off<metres>[:<bearing>], so far from the island's middle (its landing's side when no bearing is said), 2.2 m over the water; mid<metres>[@<degrees>[@<up>]], measured from the middle as the game's hand-over is and turned from the village's way, for far-near.mjs; and, after any eye, ~near (the island itself, however far), ~far (its far shape, FarShapes' own mesh drawn by FarIsland.shader, however near) ~ground and ~farground (each without what stands on it) ~play what the game shows there, the far shape fading over the island across the hand-over, and ~none (neither: what is sea and sky, so that a measure knows what is island).
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEngine;

public static class FarScene
{
    public const string Near = "~near", Far = "~far", None = "~none", Ground = "~ground", FarGround = "~farground", Play = "~play";
    const float EyeUp = 2.2f, LooksUp = 0.35f;

    static string Bare(string name) => name.Contains('~') ? name.Substring(0, name.IndexOf('~')) : name;

    public static bool Afar(IslandPlan plan, string name, Vector3 eye) => name.EndsWith(Far, StringComparison.Ordinal) || plan.Grown == null && name.StartsWith("farsea", StringComparison.Ordinal) || name.EndsWith(FarGround, StringComparison.Ordinal) || Left(plan, name, eye) >= 1f || !name.EndsWith(Play, StringComparison.Ordinal) && !name.EndsWith(Ground, StringComparison.Ordinal) && !name.EndsWith(Near, StringComparison.Ordinal) && plan.Grown != null && new Vector2(eye.x, eye.z).magnitude > plan.half * 2f;

    public static float Left(IslandPlan plan, string name, Vector3 eye)
    {
        if (!name.EndsWith(Play, StringComparison.Ordinal)) return 0f;
        var seen = new IslandSeen(plan);
        float away = Reach.Away(plan.centre, plan.centre + new Vector2(eye.x, eye.z), eye.y);
        return Reach.ShownNear(seen, away) ? Reach.FarLeft(seen, away) : 1f;
    }

    static Vector2 Landing(IslandPlan plan)
    {
        var way = plan.DockHead - plan.centre;
        if (way.sqrMagnitude < 1f) way = plan.Anchor - plan.centre;
        return way.sqrMagnitude < 1f ? new Vector2(0f, -1f) : way.normalized;
    }

    public static (Vector3, Vector3) Eye(string name, IslandPlan plan, Func<string, (Vector3, Vector3)> others)
    {
        name = Bare(name);
        if (name.StartsWith("at", StringComparison.Ordinal) && name.Contains('>'))
        {
            var ends = Array.ConvertAll(name.Substring(2).Split('>'), end => Array.ConvertAll(end.Split(':'), x => float.Parse(x, CultureInfo.InvariantCulture)));
            return (new Vector3(ends[0][0], ends[0][1], ends[0][2]), new Vector3(ends[1][0], ends[1][1], ends[1][2]));
        }
        if (name.StartsWith("mid", StringComparison.Ordinal) && name.Length > 3 && char.IsDigit(name[3])) return MidEye(name, plan);
        if (!name.StartsWith("off", StringComparison.Ordinal)) return others(name);
        var said = name.Substring(3).Split(':');
        float away = float.Parse(said[0], CultureInfo.InvariantCulture);
        var way = Landing(plan);
        if (said.Length > 1)
        {
            float bearing = float.Parse(said[1], CultureInfo.InvariantCulture) * Mathf.Deg2Rad;
            way = new Vector2(Mathf.Sin(bearing), Mathf.Cos(bearing));
        }
        float peak = plan.tall != null ? plan.tall.highest : plan.Grown != null ? plan.Grown.Highest : plan.peak;
        return (new Vector3(way.x * away, EyeUp, way.y * away), new Vector3(0f, peak * LooksUp, 0f));
    }

    static (Vector3, Vector3) MidEye(string name, IslandPlan plan)
    {
        var said = Array.ConvertAll(name.Substring(3).Split('@'), x => float.Parse(x, CultureInfo.InvariantCulture));
        var from = plan.Grown == null ? Vector2.right : plan.villageWay;
        float turn = (said.Length > 1 ? said[1] : 0f) * Mathf.Deg2Rad;
        var way = new Vector2(from.x * Mathf.Cos(turn) + from.y * Mathf.Sin(turn), from.y * Mathf.Cos(turn) - from.x * Mathf.Sin(turn));
        return (new Vector3(way.x * said[0], said.Length > 2 ? said[2] : EyeUp, way.y * said[0]), new Vector3(0f, 90f, 0f));
    }

    static IslandPlan PlanOf(int seed, string key, bool plants)
    {
        if (key == "home") return HomeScene.PlanOf(seed, plants);
        if (key == "forest") return IslandPlan.Forest(seed);
        IslandPlantsSwitch.On = plants;
        if (key == "near")
        {
            NearIsleHanded.HandInLaid(IslandWorld.Current);
            return IslandPlan.NearIsle(seed);
        }
        var placed = IslandLayout.All(seed, IslandWorld.Current.HandMade(seed)).Find(p => p.key == int.Parse(key, CultureInfo.InvariantCulture));
        var source = MadeIslands.Use();
        source.Only = placed.key;
        var into = new List<IslandPlan>();
        source.In(seed, placed.i, placed.j, into);
        return into[0];
    }

    public static void Cities(int seed)
    {
        var source = MadeIslands.Use();
        foreach (var p in IslandLayout.All(seed, IslandWorld.Current.HandMade(seed)))
            if (source.CityAt(seed, p.centre, out string theme) != null) Console.WriteLine($"{seed}\t{p.key}\t{theme}\t{p.recipe.biome.id}\t{p.recipe.radius:0}\t{(p.centre - World.HomeCentre).magnitude / 1000f:0.0}");
    }

    public static void Again(string folder, int seed, string key, bool plants) => Write(folder, PlanOf(seed, key, plants), seed);

    static IslandPlan AsFirstSeen(IslandPlan plan, int seed)
    {
        var placed = MadeIslands.Use().PlacedIn(seed).Find(p => (p.centre - plan.centre).magnitude < 1f);
        return FarWoodsSaid.FirstSeen(MadeIslands.Use(), placed, seed);
    }

    public static void Put(string folder, ForestFar.Shape far, double took)
    {
        var v = new List<float>(far.verts.Length * 19);
        for (int k = 0; k < far.verts.Length; k++)
        {
            Vector3 a = far.verts[k], n = far.normals[k];
            var c = far.colors[k];
            var lets = far.lets?[k] ?? Vector2.zero;
            v.AddRange(new[] { a.x, a.y, a.z, n.x, n.y, n.z, c.r, c.g, c.b, c.a, 0f, 0f, 0f, 0f, 0f, 0f, 0f, lets.x, lets.y });
        }
        Bytes.Write(Path.Combine(folder, "far.bin"), v);
        Bytes.Write(Path.Combine(folder, "far-tris.bin"), new List<int>(far.tris));
        File.WriteAllText(Path.Combine(folder, "far.json"), string.Format(CultureInfo.InvariantCulture, "{{\"count\":{0},\"ground\":{4},\"corners\":{1},\"highest\":{2:0.0},\"seconds\":{3:0.00}}}", far.tris.Length, far.verts.Length, far.highest, took, far.tris.Length - (far.things?.Length ?? 0)));
    }

    public static void Write(string folder, IslandPlan plan, int seed)
    {
        if (Environment.GetEnvironmentVariable("BENCH_FAR_SHAPE") is { } kept)
        {
            foreach (string file in new[] { "far.bin", "far-tris.bin", "far.json" }) File.Copy(Path.Combine(kept, file), Path.Combine(folder, file), true);
            return;
        }
        if (Environment.GetEnvironmentVariable("BENCH_FAR_FIRST") == "1") plan = AsFirstSeen(plan, seed);
        IslandFar.Own = Environment.GetEnvironmentVariable("BENCH_FAR_PLAIN") == "1" ? null : HomeFar.OrTheDoors;
        var clock = System.Diagnostics.Stopwatch.StartNew();
        var seen = new IslandSeen(plan);
        seen.Palms(seed);
        double standing = clock.Elapsed.TotalSeconds;
        IslandFar.For(seen, seed);
        clock.Restart();
        bool bare = Environment.GetEnvironmentVariable("BENCH_FAR_BARE") == "1";
        var far = (bare ? IslandFar.Make(seen, new List<IslandSeen.Palm>(), seed) : IslandFar.For(seen, seed)).Packed();
        double took = clock.Elapsed.TotalSeconds;
        Put(folder, far, took);
        Console.WriteLine($"far shape: {far.tris.Length / 3} triangles, {far.verts.Length} corners, {took:0.00} s, and {standing:0.00} s before it for what stands there");
    }
}
