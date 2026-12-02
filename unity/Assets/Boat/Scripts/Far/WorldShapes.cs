// The world's shape the pace asks for (B175, R15, unity/docs/islands-and-land.md "The world's radius"): the radius in km the pace hands it (Km) from the sky's dial WorldRadius.Km (2,000 km for a new game since F01, the horizon 2.8 km from the deck and a low island found by sailing, 600 km from B181; a save keeps the radius it was made with; a save from before the dial keeps the earth's 6,371 km; 0 flat, 0.5 to 20,000 km; pace.json, -world-radius-km, the debug panel's storms row, kept in a save), and the shape it makes, kept until the dial moves.
public static class WorldShapes
{
    public const float EarthKm = 6371f, EarthRadius = EarthKm * 1000f, MostKm = 20000f, NewGameKm = 2000f;

    public const float LowestEye = 0.5f;

    public static readonly float[] Steps = { 0f, 0.5f, 1f, 2f, 5f, 10f, 20f, 38f, 60f, 100f, 200f, 300f, 600f, 1000f, 2000f, 4000f, EarthKm, MostKm };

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

    public static float Km { get; set; } = NewGameKm;

    public static IWorldShape Now
    {
        get
        {
            float km = Km;
            var m = made;
            if (m.km == km) return m.shape;
            m = new Made(km, Of(km));
            made = m;
            return m.shape;
        }
    }
}
