using System.Collections.Generic;
using UnityEngine;

// The recipes kept in the game answered to the island maker (#1794, -land-first): which islands a kind's city may stand on, always in the same order, and a city planned on one, told as its plan, its ground and its streets' beds with nothing left of the planner. An island takes a city when what its people cannot do without is promised (CityPromises), and its pier stands in the sea and not on a beach.
public sealed class LandFirstCities : ILandFirst
{
    public const string Chosen = "chosen";
    public const int Islands = 40;
    public const float DryMost = 24f;

    public static readonly string[] CannotDoWithout = { "homes", "houses at their street", "streets no steeper than who goes there can take", "one whole net of streets", "doors walked to from the landing", CityPromises.ToAbove, CityPromises.IntoTheAir };

    readonly Dictionary<string, (CityRecipe recipe, string print, string words)> byTheme = new();
    readonly Dictionary<string, List<CityRecipe>> towns = new();
    public readonly bool dirtStays;

    public LandFirstCities(IEnumerable<(string file, string text)> recipes, string shipped = null, IReadOnlyList<(string file, string text)> towns = null, bool dirtStays = false)
    {
        this.dirtStays = dirtStays;
        Shipped = shipped;
        string code = typeof(LandFirstCities).Assembly.ManifestModule.ModuleVersionId.ToString("N");
        foreach (var (file, text) in recipes)
        {
            var recipe = RecipeRead.Of(text, file);
            recipe.land.DirtStays = dirtStays;
            string itsTowns = "";
            var its = this.towns[recipe.theme] = new List<CityRecipe>();
            foreach (var (named, said) in towns ?? System.Array.Empty<(string, string)>())
            {
                if (!named.StartsWith(recipe.kind + "-", System.StringComparison.Ordinal)) continue;
                its.Add(RecipeRead.Town(text, said, named));
                itsTowns += said;
            }
            string life = LifeFirst.Of(recipe) ? LifeFirst.Flag : "";
            byTheme[recipe.theme] = (recipe, IslandsKept.Short(code + text + itsTowns + life), IslandsKept.Short(text.Replace("\r", "") + life));
        }
    }

    public string Shipped { get; }

    public string WordsOf(CityTheme theme) => byTheme[theme.id].words + DirtStays.Said(dirtStays);

    public string PrintOf(CityTheme theme) => byTheme.TryGetValue(theme.id, out var known) ? known.print + DirtStays.Said(dirtStays) : null;

    public IslandRecipe Island(CityTheme theme, int worldSeed, int key, int turn)
    {
        var recipe = byTheme[theme.id].recipe;
        int[] known = LifeFirst.Of(recipe) && recipe.land.standsAlive.Length > 0 ? recipe.land.standsAlive : recipe.land.stands;
        int seed = known.Length == 0 || worldSeed == WorldSites.GameSeed && turn == 0 ? SeedOf(recipe.seed, worldSeed, key, turn) : known[((int)(Seeded.Unit(worldSeed, key, 1794) * known.Length) + turn) % known.Length];
        return FreshIsland.Shape(recipe.land, seed).recipe;
    }

    public static int SeedOf(int own, int worldSeed, int key, int turn) => worldSeed == WorldSites.GameSeed && turn == 0 ? own : ((int)(Seeded.Unit(worldSeed, key, 1794) * Islands) + turn) % Islands;

    public LaidFirst Lay(IslandShape shape, CityOrder order)
    {
        var recipe = byTheme[order.theme.id].recipe;
        var city = new FreshCity(shape, order.weatherFrom, order.key, recipe);
        var said = new CityPromises(city, CannotDoWithout);
        foreach (var p in said.all)
            if (!p.Kept && System.Array.IndexOf(CannotDoWithout, p.name) >= 0) return null;
        if (DryPier(p => city.land.bed[p], city.Plan) > DryMost) return null;
        CityTowns.Lay(city, towns[order.theme.id], order.key);
        city.Plan.name = order.name;
        var on = new IslandShape(shape.recipe);
        city.life.Give(on);
        var ground = GroundOf(city);
        return new LaidFirst { lived = LivingChanged.Of(city), townsBehind = CityTowns.Behind(city), plan = city.Plan, ground = ground, beds = city.level.OnBoards ? BedsOnLand.Of(on.beds, ground) : on.beds };
    }

    public ShipsMade Ships(CityPlan plan) => null;

    public static float DryPier(System.Func<Vector2, float> land, CityPlan plan)
    {
        float dry = 0f, end = (plan.quayEnd - plan.quay).magnitude;
        for (float along = 0f; along < end; along += 1f)
            if (land(plan.quay + plan.seaward * along) > 0f) dry += 1f;
        return dry;
    }

    public static FirstGround GroundOf(FreshCity city)
    {
        var life = city.life;
        var land = city.land;
        bool boarded = city.level.OnBoards;
        var under = boarded || DikeGrid.Of(city.level.Recipe) ? land.bed : land.worn;
        var ground = new FirstGround { left = land.left, land = under, levelled = boarded ? null : new LevelledTiles(city.level.ground, under), streams = new StreamCells(city.read.toStream, city.read.overStream) { runs = land.Runs } };
        if (boarded) return ground;
        (ground.quay, ground.seaward) = (life.plan.quay, life.plan.seaward);
        (ground.pier, ground.pierHalf, ground.underPier) = ((life.plan.quayEnd - life.plan.quay).magnitude, FreshLife.QuayHalf, FreshLife.UnderTheBoards);
        (ground.sunk, ground.stepsSunk, ground.squareRim) = (FreshLife.SquareSunk, FreshLife.StepsSunk, 0.2f);
        if (LashedGround.Of(city.level.Recipe)) return ground;
        foreach (var c in city.level.courts.FindAll(c => c.sunk))
            if (c.form != null) ground.shaped.Add(c.form);
            else ground.squares.Add(new Vector3(c.at.x, c.at.y, c.radius));
        foreach (var t in life.towns)
        {
            ground.towns.Add(new LevelledTiles(t.level.ground, under));
            foreach (var c in t.level.courts.FindAll(c => c.sunk))
                if (c.form != null) ground.shaped.Add(c.form);
                else ground.squares.Add(new Vector3(c.at.x, c.at.y, c.radius));
        }
        return ground;
    }
}
