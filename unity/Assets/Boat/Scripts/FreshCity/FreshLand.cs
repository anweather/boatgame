using UnityEngine;

// Step 1 of a fresh city (#1792): the land, with no city in mind. A made island's hills whole, then thousands of years of water over them by the long ages (LandPlan/Erosion), its streams in their beds. The hills as they were are kept beside it, so what the water did can be drawn.
public sealed class FreshLand
{
    public const float Cell = 4f, HeldTo = 10f, WornFrom = 30f, Past = 60f, SeaBed = 1f;

    public readonly CityRecipe recipe;
    public readonly IslandShape shape;
    public readonly LandField hills, worn, bed;
    public readonly TideFlats flats;
    public readonly System.Collections.Generic.List<GreatWhale> whales;
    public readonly StreamBeds streams;
    public readonly LongAges ages;
    public readonly DirtLaid dirt;
    public readonly WaterLeft left;
    public readonly Vector2 weatherFrom;

    public FreshLand(IslandShape shape, Vector2 weatherFrom, CityRecipe recipe)
    {
        this.recipe = recipe;
        this.shape = shape;
        this.weatherFrom = weatherFrom.normalized;
        float reach = shape.recipe.OwnLandReach + Past + (recipe.land.flats > 0f ? recipe.land.flatsTo : 0f);
        int wide = Mathf.CeilToInt(2f * reach / Cell / 8f) * 8 + 1;
        var from = -new Vector2(wide / 2, wide / 2) * Cell;
        var inland = new LandField(wide, Cell, from);
        hills = inland.Like();
        for (int c = 0; c < hills.v.Length; c++) hills.v[c] = shape.NaturalFrom(hills.At(c), out inland.v[c]);
        if (recipe.land.flats > 0f) hills = (flats = new TideFlats(shape, recipe.land)).Laid(hills, inland);
        var a = new AgesAsked { seed = shape.recipe.seed, wide = wide, cell = Mathf.RoundToInt(Cell * 256f), years = recipe.land.years, dirtStays = recipe.land.DirtStays, ground = new int[wide * wide], holds = new int[wide * wide] };
        for (int c = 0; c < a.ground.Length; c++)
        {
            a.ground[c] = Mathf.RoundToInt(hills.v[c] * 100f) * 655;
            a.holds[c] = inland.v[c] <= 0f || SleepingFolds.OnTheHead(shape.recipe, hills.At(c)) ? 0 : Mathf.RoundToInt(IslandShape.Edge(HeldTo, WornFrom, inland.v[c]) * 256f);
        }
        if (a.dirtStays) a.strand = StrandOf(shape, hills);
        a.RainFrom(Mathf.RoundToInt(this.weatherFrom.x * 100f), Mathf.RoundToInt(this.weatherFrom.y * 100f));
        ages = new LongAges(a);
        var beds = new StreamBeds(ages, recipe.land.leastStream);
        worn = hills.Like();
        dirt = recipe.land.DirtStays ? new DirtLaid(beds) : null;
        streams = dirt?.streams ?? beds;
        left = dirt == null ? null : WaterLeft.Of(dirt, streams, from);
        var laid = dirt?.ground ?? streams.Whole();
        for (int c = 0; c < laid.Length; c++) worn.v[c] = dirt == null && hills.v[c] < -SeaBed ? hills.v[c] : laid[c] / (float)WaterCuts.One;
        bed = worn;
        if (recipe.ground.by is LevelledBy.Boards or LevelledBy.Dikes) worn = BoardedGround.Over(bed, recipe.land);
        whales = LandLife.Of(recipe.land.biome).WhalesFirst(worn, shape, recipe.land);
    }

    public const float StrandHigh = 40f;

    public static int[] StrandOf(IslandShape shape, LandField hills)
    {
        var to = new int[hills.v.Length];
        for (int c = 0; c < to.Length; c++) if (hills.v[c] is > 0f and < StrandHigh) to[c] = Mathf.RoundToInt(256f * shape.BeachAt(hills.At(c)));
        return to;
    }

    public FreshLand(FreshLand under, TownSite site, CityRecipe recipe)
    {
        this.recipe = recipe;
        (shape, hills, worn, bed, flats, whales, streams, ages, dirt, left, weatherFrom) = (under.shape, under.hills, site.quarried ?? under.worn, under.bed, under.flats, new(), under.streams, under.ages, under.dirt, under.left, under.weatherFrom);
    }

    public Vector2 Station(StreamBed s, int k) => hills.from + new Vector2(s.x[k], s.y[k]) / 256f;

    public StreamRuns Runs => StreamRuns.Of(streams, hills.from);

    public static float Bed(StreamBed s, int k) => s.bed[k] / (float)WaterCuts.One;

    public static float Half(StreamBed s, int k) => s.half[k] / 256f;
}
