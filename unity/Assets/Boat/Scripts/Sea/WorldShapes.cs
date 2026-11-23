// The world's shape the pace asks for (B175, unity/docs/islands-and-land.md "The world's radius"): the dial worldRadiusKm (2,000 km for a new game since F01, the horizon 2.8 km from the deck and a low island found by sailing, 600 km from B181; a save keeps the radius it was made with; a save from before the dial keeps the earth's 6,371 km; 0 flat, 0.5 to 20,000 km; pace.json, -world-radius-km, the debug panel's storms row, kept in a save), and the shape it makes, kept until the dial moves.
public static class WorldShapes
{
    public const float EarthKm = 6371f, EarthRadius = EarthKm * 1000f, MostKm = 20000f, NewGameKm = 2000f;

    public const float LowestEye = 0.5f;

    public static readonly float[] Steps = { 0f, 0.5f, 1f, 2f, 5f, 10f, 20f, 38f, 60f, 100f, 200f, 300f, 600f, 1000f, 2000f, 4000f, EarthKm, MostKm };

    public static readonly WeatherSetting RadiusKm = new("worldRadiusKm", NewGameKm, 0f, MostKm, "the world's radius in the drawing, in km: how fast the sea falls away and how far the horizon is (0 flat); the boats and the waves stay flat", "world {0:#,0.#' km';;'flat'}", steps: Steps);

    public static readonly IWorldShape Earth = new SphereWorld(EarthRadius), Flat = new FlatWorld();

    sealed class Made
    {
        public readonly float km;
        public readonly IWorldShape shape;

        public Made(float km, IWorldShape shape)
        {
            this.km = km;
            this.shape = shape;
        }
    }

    static Made made = new(EarthKm, Earth);

    public static IWorldShape Of(float km) => km <= 0f ? Flat : km == EarthKm ? Earth : new SphereWorld(km * 1000f);

    public static IWorldShape Of(PaceSettings pace) => Of(pace[RadiusKm]);

    public static IWorldShape Now
    {
        get
        {
            float km = Pace.Settings[RadiusKm];
            var m = made;
            if (m.km == km) return m.shape;
            m = new Made(km, Of(km));
            made = m;
            return m.shape;
        }
    }
}
