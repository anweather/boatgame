using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The home village in parts by what the weather does to them (-village-weather): the few of its pieces and houses that a shower or a storm changes (mats taken in, washing down, walls shut, trunks on the roofs), found by making the village in the states it can be in and seeing which recipes differ, so that all the rest stays drawn once as it always was: what a shower changes (showers) stands by itself always, what only a storm does (the others of changes) from the word of one until it is mended; and one part made in a state. Plain, so what changes is counted without Unity.
public sealed class HomeVillageParts
{
    public struct Part
    {
        public string key;
        public KitRecipe recipe;
        public Vector3 corner;
        public Quaternion turn;
        public bool mirrored, stops;
        public long sum;
    }

    public static readonly HashSet<string> KeptByTheVillage = new() { "dock", "round the fire", "canoe yard", HomeVillageWorks.NetFloats };
    public static readonly HashSet<string> Stopping = new() { "flame tree", "canoe gate", "sail walk" };

    public static readonly HashSet<string> TakenIn = new() { HomeStorm.Fire, HomeStorm.Mats, HomeStorm.Washing, HomeStorm.FlaxHung, HomeStorm.FishRacks };

    readonly HomeVillagePlan plan;
    public readonly HashSet<string> changes = new(), showers = new();

    public HomeVillageParts(HomeVillagePlan plan, bool storms)
    {
        this.plan = plan;
        var states = new List<HomeStorm> { HomeStorm.Calm, HomeStorm.Shower(id => TakenIn.Contains(id) ? 1f : 0f) };
        if (storms) foreach (float since in new[] { -400f, -2f, 60f }) states.Add(new HomeStorm(since, 50f));
        var sums = new Dictionary<string, long>[states.Count];
        LowWork.For(0, states.Count, i => sums[i] = Made(states[i]).ToDictionary(p => p.key, p => p.sum));
        var calm = sums[0];
        for (int i = 1; i < states.Count; i++)
        {
            var then = sums[i];
            foreach (var kv in calm)
                if (!then.TryGetValue(kv.Key, out long sum) || sum != kv.Value) changes.Add(kv.Key);
            foreach (var key in then.Keys)
                if (!calm.ContainsKey(key)) changes.Add(key);
            if (!states[i].Any) showers.UnionWith(changes);
        }
        Loose();
    }

    HomeVillageParts(HomeVillagePlan plan, string[] changes, string[] showers)
    {
        this.plan = plan;
        this.changes.UnionWith(changes);
        this.showers.UnionWith(showers);
        Loose();
    }

    public static IEnumerable<HomeShore> Canoes(HomeVillagePlan plan) => plan.shore.Where(s => s.kind == HomeShoreKind.Canoe && s.hut != HomeVillageData.Boatwright);

    public static string CanoeKey(string name) => name + " 0";

    void Loose()
    {
        foreach (var s in Canoes(plan))
        {
            changes.Add(CanoeKey(s.name));
            showers.Add(CanoeKey(s.name));
        }
    }

    public static HomeVillageParts Kept(HomeVillagePlan plan, IslandPlan island)
    {
        string print = WorkKept.Print("the home village's parts by weather", island).Said();
        string[] changes = null, showers = null;
        if (WorkKept.Read(print, r => (changes, showers) = (r.ReadString().Split('\n'), r.ReadString().Split('\n')))) return new HomeVillageParts(plan, changes, showers);
        var parts = new HomeVillageParts(plan, true);
        if (WorkKept.On) RockKept.Write(print, w =>
        {
            w.Write(string.Join("\n", parts.changes));
            w.Write(string.Join("\n", parts.showers));
        });
        return parts;
    }

    public HashSet<string> Apart(HomeStorm state) => state.Any ? changes : showers;

    public static bool Moves(string key) => key.StartsWith("a boat before the storm") || key.StartsWith("the storm sail");

    public List<Part> Made(HomeStorm state, ICollection<string> only = null) => HomeVillageMade.In(state, () => All(state, only));

    List<Part> All(HomeStorm state, ICollection<string> only)
    {
        var all = new List<Part>();
        var times = new Dictionary<string, int>();
        foreach (var (recipe, corner, turn) in HomeVillageWorks.Of(plan, state))
        {
            times.TryGetValue(recipe.type, out int n);
            times[recipe.type] = n + 1;
            string key = recipe.type + " " + n;
            if (KeptByTheVillage.Contains(recipe.type) || Moves(key) || only != null && !only.Contains(key)) continue;
            all.Add(new Part { key = key, recipe = recipe, corner = corner, turn = Quaternion.Euler(0f, turn, 0f), stops = Stopping.Contains(recipe.type), sum = Sum(recipe) });
        }
        foreach (var b in HomeVillageMade.Buildings(plan))
        {
            string key = "house " + b.seed;
            if (only != null && !only.Contains(key)) continue;
            var recipe = HomeVillageKit.Make(b, plan, CottageDress.Below(b, (x, z) => plan.Ground(new Vector2(x, z))), null);
            var at = CottageDress.Corner(b);
            all.Add(new Part { key = key, recipe = recipe, corner = new Vector3(at.x, b.floor, at.y), turn = Quaternion.Euler(0f, b.Turn, 0f), mirrored = b.mirrored, stops = b.kit == HomeVillageKit.Sails, sum = Sum(recipe) });
        }
        return all;
    }

    static long Sum(KitRecipe r)
    {
        long sum = 17;
        void In(float v) => sum = unchecked(sum * 1000003 + Mathf.RoundToInt(v * 1000f));
        foreach (var s in r.near)
        {
            In(s.at.x);
            In(s.at.y);
            In(s.at.z);
            In(s.size.x + 7f * s.size.y + 13f * s.size.z);
            sum = unchecked(sum * 31 + s.look.Length * 7 + s.look[^1]);
        }
        foreach (var g in r.grown)
        {
            sum = unchecked(sum * 31 + g.vertices.Count);
            if (g.vertices.Count > 0) In(g.vertices[^1].x + 3f * g.vertices[^1].y);
        }
        return unchecked(sum * 31 + r.glows.Count);
    }

    public static string Said(HomeStorm state)
    {
        var said = new System.Text.StringBuilder();
        foreach (string id in HomeStorm.Ids) said.Append((char)('a' + Mathf.FloorToInt(state.Put(id) * 12f + 1e-3f)));
        said.Append(state.Any ? 's' : 'c').Append(state.Fallen > 0f ? 'f' : 'n');
        return said.ToString();
    }

    public static string Shaped(HomeVillagePlan plan, HomeStorm state)
    {
        var said = new System.Text.StringBuilder().Append(Mathf.RoundToInt(state.Raised * 30f));
        var boats = HomeStormBoats.Of(plan);
        for (int k = 0; k < boats.Ways.Count; k++)
        {
            var b = boats.At(state, k);
            said.Append(b.rigged ? 'r' : 's').Append(b.tied ? 't' : 'l').Append(Mathf.RoundToInt(b.roll / 6f)).Append(b.moves ? '>' : '.');
        }
        return said.ToString();
    }

    public static (Vector3 at, Quaternion turn) Stood(HomeVillagePlan plan, HomeBoatNow now, float lng)
    {
        var p = plan.site.At(now.at.x, now.at.y);
        return (new Vector3(p.x, Mathf.Max(-0.2f, plan.Ground(p)), p.y), Quaternion.Euler(0f, now.turn + plan.site.Facing, 0f));
    }
}
