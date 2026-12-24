// Whether what lies or stands on the ground does: every palm, tree, plant, log, fallen palm, hut, bench, fire and boat pulled up that the game's own raising steps and village plans put on a world's first islands (home, the starting cay, the near isle, the nearest made ones, with their broken cliffs), asked by its own shape against the ground as drawn under it: it floats where its lowest corner is over Slack above the ground, hangs where a log's end is, and is sunk where its top is under it or its foot is deeper than Slack past what its step means it to be.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class Grounded
{
    const float Slack = 0.15f;

    sealed class Row
    {
        public int all, floats, hangs, sunk;
        public float highest, longest, deepest;
        public string where = "";

        public void Add(float over, float end, float under, string at)
        {
            all++;
            if (over > Slack) floats++;
            if (end > Slack) hangs++;
            if (under > Slack) sunk++;
            if (Mathf.Max(over, Mathf.Max(end, under)) > Mathf.Max(Slack, Mathf.Max(highest, Mathf.Max(longest, deepest)))) where = at;
            (highest, longest, deepest) = (Mathf.Max(highest, over), Mathf.Max(longest, end), Mathf.Max(deepest, under));
        }
    }

    static readonly SortedDictionary<string, Row> rows = new(StringComparer.Ordinal);

    static void Add(string kind, float over, float end, float under, string at)
    {
        if (!rows.TryGetValue(kind, out var row)) rows[kind] = row = new Row();
        row.Add(over, end, under, at);
    }

    public static void Said(IEnumerable<int> worlds, int made)
    {
        foreach (int seed in worlds)
        {
            Home(seed);
            Cay(seed);
            Near(seed);
            foreach (var p in IslandLayout.All(seed, IslandWorld.Current.HandMade(seed)).Where(p => p.recipe.radius < 700f).OrderBy(p => (p.centre - World.HomeCentre).magnitude).Take(made)) Made(seed, p);
            Console.Error.WriteLine($"world {seed} asked");
        }
        Console.WriteLine("what\tasked\tfloat\thighest m\thang at an end\tlongest m\tsunk\tdeepest m\tthe worst");
        foreach (var (kind, r) in rows) Console.WriteLine($"{kind}\t{r.all}\t{r.floats}\t{r.highest:0.00}\t{r.hangs}\t{r.longest:0.00}\t{r.sunk}\t{r.deepest:0.00}\t{r.where}");
    }

    static void Home(int seed)
    {
        var stands = HomeScene.Raised(seed, true, out var plan, out var island);
        string at = $"{seed}:home";
        var ground = Ground(island);
        Stood(at, stands, ground);
        var laid = HomeVillageLaid.PlanOf(plan);
        HomeVillageMade.Hand(() => laid, null);
        Village(at, HomeVillageMade.Settlement(laid), (x, z) => laid.Ground(new Vector2(x, z)), plan, ground, SettlementKinds.Make);
    }

    static void Cay(int seed)
    {
        var plan = new IslandWorld(new IslandOptions(cayMade: true)).Wreck(seed);
        var island = Raised(plan, seed);
        Stood($"{seed}:cay", Stands.Today(island), Ground(island));
    }

    static void Near(int seed)
    {
        var laid = NearIsleHanded.HandInLaid(IslandWorld.Current);
        NearVillageMade.Hand(() => laid.Plan, null, null, null);
        var village = NearVillageMade.Settlement(laid.Plan);
        var plan = IslandPlan.NearIsle(seed);
        var island = Raised(plan, seed);
        var on = ((NearIsleLaid)plan.made).Plan;
        var ground = Ground(island);
        Stood($"{seed}:near", Stands.Today(island), ground);
        Village($"{seed}:near", village, (x, z) => on.Ground(new Vector2(x, z)), null, ground, NearVillageKit.Make);
    }

    static void Made(int seed, PlacedIsland placed)
    {
        IslandPlantsSwitch.On = true;
        var source = MadeIslands.Use();
        source.Only = placed.key;
        var into = new List<IslandPlan>();
        source.In(seed, placed.i, placed.j, into);
        if (into.Count == 0) return;
        var island = Raised(into[0], seed);
        Stood($"{seed}:{placed.key}", Stands.Today(island), Ground(island));
    }

    static RaisedIsland Raised(IslandPlan plan, int seed)
    {
        var island = new RaisedIsland(plan, seed);
        foreach (var step in RaisingStep.ByMake) step.Make(island);
        return island;
    }

    static Func<float, float, float> Ground(RaisedIsland island)
    {
        var rock = island.Of<BrokenCliffsStep.Made>().rock;
        float Grid(float x, float z) => BeachPlants.GroundAt(island.heights, island.n, island.step, island.plan.half, new Vector2(x, z));
        return (x, z) => rock != null && rock.InHole(x, z) ? rock.TopAt(x, z) : Grid(x, z);
    }

    static bool Lies(string name) => name.StartsWith("Driftwood", StringComparison.Ordinal) || name is "FallenPalm" or "RottenPalm";

    static void Stood(string at, List<Stand> stands, Func<float, float, float> ground)
    {
        foreach (var stand in stands)
        {
            if (stand.name.StartsWith("Village", StringComparison.Ordinal) || stand.name == "Fall ferns") continue;
            var verts = stand.levels[0].shape.verts;
            if (verts.Count == 0) verts = new List<Vector3> { Vector3.zero };
            float low = verts.Min(v => v.y), high = verts.Max(v => v.y);
            var feet = verts.Where(v => v.y <= low + 0.15f * (high - low)).ToList();
            foreach (var m in stand.places) One(stand.name.Split(' ')[0], $"{at} {m.m03:0.0},{m.m23:0.0}", m, verts, feet, ground, Lies(stand.name));
        }
    }

    static void One(string kind, string at, Matrix4x4 m, List<Vector3> verts, List<Vector3> feet, Func<float, float, float> ground, bool lies)
    {
        float Over(Vector3 v)
        {
            var p = m.MultiplyPoint3x4(v);
            return p.y - ground(p.x, p.z);
        }
        float under = ground(m.m03, m.m23) - m.m13;
        if (!lies)
        {
            Add(kind, feet.Min(Over), 0f, under, at);
            return;
        }
        float from = verts.Min(v => v.z), to = verts.Max(v => v.z), third = (to - from) / 5f;
        float Low(Func<Vector3, bool> of) => verts.Where(of).Min(Over);
        float a = Low(v => v.z < from + third), b = Low(v => v.z > to - third);
        Add(kind, Mathf.Min(verts.Min(Over), Mathf.Min(a, b)), Mathf.Max(a, b), -verts.Max(Over), at);
    }

    static void Village(string at, SettlementPlan village, Func<float, float, float> own, IslandPlan plan, Func<float, float, float> ground, Func<SettlementBuilding, Func<Vector2, float>, KitRecipe> make)
    {
        var c = plan == null ? Vector2.zero : plan.centre;
        void Kit(string kind, KitRecipe recipe, Vector3 corner, float turn, bool mirrored)
        {
            var mesh = KitMesh.Made();
            mesh.Add(recipe, corner, Quaternion.Euler(0f, turn, 0f), mirrored);
            var verts = mesh.skins.SelectMany(k => k.vertices).ToList();
            if (verts.Count == 0) return;
            float Over(Vector3 v) => v.y - ground(v.x - c.x, v.z - c.y);
            Add("village: " + kind, verts.Min(Over), 0f, -verts.Max(Over), $"{at} {corner.x - c.x:0.0},{corner.z - c.y:0.0}");
        }
        foreach (var b in village.buildings)
        {
            var foot = CottageDress.Corner(b);
            Kit("building", make(b, CottageDress.Below(b, own)), new Vector3(foot.x, b.floor, foot.y), b.Turn, b.mirrored);
        }
        foreach (var (recipe, corner, turn) in village.pieces) Kit(recipe.type, recipe, corner, turn, false);
    }
}
