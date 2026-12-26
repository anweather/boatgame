using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

// The home village's shapes worked out apart from their drawing (HomeVillageDrawn, HomeVillageMadeShown): the ground its walls are stained from and its flat stones, and as it is made (D56) its houses, what stands between them, its lamps and seats, what is heard in it and the parts a shower or a storm changes. They take seconds, so play begins them on a worker as it starts (Ahead) and the village takes them when it is laid (Of); for a village nobody began they are worked out there and then. Its stones, its houses and the parts that change are worked out side by side, for the main thread waits for the last of them; the houses take the longest, so they are begun first.
public sealed class HomeVillageShapes
{
    const string TheTree = "flame tree";

    public readonly KitMesh homes = KitMesh.Made(), between = KitMesh.Made(), stops = KitMesh.Made(), waits = KitMesh.Made(), waitsAndStops = KitMesh.Made();
    public readonly KitMesh far = new(), farTree = new() { plain = true };
    public readonly AfarSheet farSheet = new();
    public readonly List<(Vector3 at, float wide)> lamps = new();
    public readonly List<LaidSeat> rests = new();
    public readonly List<ClimbLine> ladders = new();
    public readonly (float[] heights, int wide, int high, Vector2 from) stain;
    public readonly TownHeard heard;
    public readonly HomeVillageParts parts;
    public readonly HomeHeadRoom room;
    public readonly List<(HomeVillageParts.Part part, KitMesh mesh)> apart = new();

    readonly HomeVillagePlan plan;

    public static Task<HomeVillageShapes> Ahead(int worldSeed, bool weather, bool sounds) => LowWork.First(() =>
    {
        var island = IslandPlan.Home(worldSeed);
        if (island.villageRound <= 0f) return null;
        var plan = HomeVillageLaid.PlanOf(island);
        return new HomeVillageShapes(plan, weather, sounds, island);
    });

    public static HomeVillageShapes Of(HomeVillagePlan plan, Task<HomeVillageShapes> ahead, bool weather, bool sounds)
    {
        var shapes = ahead?.Result;
        return shapes != null && ReferenceEquals(shapes.plan, plan) ? shapes : new HomeVillageShapes(plan, weather, sounds);
    }

    public HomeVillageShapes(HomeVillagePlan plan, bool weather, bool sounds, IslandPlan island = null)
    {
        this.plan = plan;
        var stones = LowWork.First(() => { HomeVillageStones.Of(plan); });
        if (!HomeVillageLaid.Made)
        {
            stain = HomeVillageGround.StainOf(plan);
            stones.Wait();
            return;
        }
        parts = !weather ? null : island != null ? HomeVillageParts.Kept(plan, island) : new HomeVillageParts(plan, true);
        var laid = LowWork.First(() => { HomeVillageMade.In(HomeStorm.Calm, Laid); });
        stain = HomeVillageGround.StainOf(plan);
        heard = weather && sounds ? HomeVillageHeard.Of(plan) : null;
        if (parts != null)
            foreach (var p in parts.Made(HomeStorm.Calm, parts.showers)) apart.Add((p, Meshed(p)));
        Task.WaitAll(stones, laid);
        room = new HomeHeadRoom(plan, homes, between, stops, waits, waitsAndStops);
    }

    float OnTheGround(Vector3 corner, Quaternion way, Vector2 p)
    {
        var at = corner + way * new Vector3(p.x, 0f, p.y);
        return plan.Ground(new Vector2(at.x, at.z)) - corner.y;
    }

    public static KitMesh Meshed(HomeVillageParts.Part p)
    {
        var mesh = KitMesh.Made();
        mesh.Add(p.recipe, p.corner, p.turn, p.mirrored);
        return mesh;
    }

    KitMesh Into(string key, bool stopping, KitMesh usual)
    {
        if (parts == null || !parts.changes.Contains(key)) return stopping ? stops : usual;
        return parts.showers.Contains(key) ? null : stopping ? waitsAndStops : waits;
    }

    void Lit(KitRecipe recipe, Vector3 corner, Quaternion way)
    {
        foreach (var g in recipe.glows)
            if (g.look == CityLooks.Glow) lamps.Add((corner + way * g.at, g.size.x));
    }

    void Afar(List<(SettlementBuilding house, KitRecipe recipe, Vector3 corner, Quaternion way)> houses)
    {
        var skins = new KitMesh.Skin[houses.Count];
        var sheets = new AfarSheet[houses.Count];
        LowWork.For(0, houses.Count, i => skins[i] = HomeAfar.Seen(houses[i].house, plan, houses[i].recipe, sheets[i] = new AfarSheet()));
        foreach (var s in sheets) farSheet.Take(s);
        farSheet.Pack();
        for (int i = 0; i < skins.Length; i++)
        {
            var (_, _, corner, way) = houses[i];
            far.Of(AfarSheet.Look).Lay(skins[i], p => corner + way * p, n => way * n);
        }
    }

    bool Laid()
    {
        var made = HomeVillageMade.Settlement(plan);
        var afar = new List<(SettlementBuilding house, KitRecipe recipe, Vector3 corner, Quaternion way)>();
        foreach (var b in made.buildings)
        {
            var recipe = made.Make(b, CottageDress.Below(b, (x, z) => plan.Ground(new Vector2(x, z))));
            var at = CottageDress.Corner(b);
            var corner = new Vector3(at.x, b.floor, at.y);
            var way = Quaternion.Euler(0f, b.Turn, 0f);
            Into("house " + b.seed, b.kit == HomeVillageKit.Sails, homes)?.Add(recipe, corner, way, b.mirrored);
            afar.Add((b, recipe, corner, way));
            Lit(recipe, corner, way);
            VillageSeats.Add(rests, recipe, corner, way, b.mirrored);
        }
        Afar(afar);
        var times = new Dictionary<string, int>();
        foreach (var (recipe, corner, turn) in made.pieces)
        {
            times.TryGetValue(recipe.type, out int nth);
            times[recipe.type] = nth + 1;
            if (HomeVillageParts.KeptByTheVillage.Contains(recipe.type)) continue;
            var way = Quaternion.Euler(0f, turn, 0f);
            Into(recipe.type + " " + nth, HomeVillageParts.Stopping.Contains(recipe.type), between)?.Add(recipe, corner, way);
            if (recipe.type == TheTree)
            {
                ladders.Add(HomeFlameTree.Ladder(p => OnTheGround(corner, way, p)).Moved(way, corner));
                farTree.Add(recipe, corner, way);
            }
            else if (recipe.block.Count > 0) far.AddBlock(recipe, corner, way);
            Lit(recipe, corner, way);
            VillageSeats.Add(rests, recipe, corner, way, false);
        }
        var gong = HomeVillageWorks.TheGong(plan);
        between.Add(gong.recipe, gong.corner, Quaternion.Euler(0f, gong.turn, 0f));
        return true;
    }
}
