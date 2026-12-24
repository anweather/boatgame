using UnityEngine;

// The mountain under the city above the clouds as the ground of its isle in play (-town peak-hanging): a massif of ridges (Crowns, metres over the sea), its highest top behind the town and a lower one on either side, one long ridge to the east and one steep one to the west; under the town a bowl and only air. It fills the rock from inside where PeakRock is not skinned and stays inside it wherever the rock is seen (PeakInPlayTests). As broad where the clouds lie as half its foot, or it is taken for a mushroom cloud from the sea.
public sealed class PeakMountain : ITestGround
{
    public const float Sea = -2225f, SeaBed = 28f, Behind = 54f, Inside = 26f, EastFrom = 330f, EastOver = 90f, UnderTown = 1385f, BowlRound = 190f, BowlRises = 0.95f;

    public readonly struct Crown
    {
        public readonly Vector3 from, to;
        public readonly float steep;

        public Crown(float x, float up, float z, float toX, float toUp, float toZ, float steep) => (from, to, this.steep) = (new Vector3(x, up, z), new Vector3(toX, toUp, toZ), steep);
    }

    public static readonly Crown[] Crowns =
    {
        new(310f, 2800f, 790f, 430f, 2960f, 770f, 1.5f), new(430f, 2960f, 770f, 610f, 2800f, 745f, 1.5f), new(610f, 2800f, 745f, 860f, 2420f, 690f, 1.6f), new(860f, 2420f, 690f, 1210f, 2390f, 560f, 1.7f), new(1210f, 2390f, 560f, 1530f, 1560f, 460f, 1.9f), new(1530f, 1560f, 460f, 1880f, 760f, 330f, 1.9f), new(1880f, 760f, 330f, 2480f, 50f, 110f, 1.3f),
        new(310f, 2800f, 790f, 40f, 2500f, 770f, 1.6f), new(40f, 2500f, 770f, -330f, 2190f, 700f, 1.7f), new(-330f, 2190f, 700f, -640f, 2500f, 650f, 1.7f), new(-640f, 2500f, 650f, -950f, 1700f, 600f, 2f), new(-950f, 1700f, 600f, -1210f, 780f, 450f, 1.9f), new(-1210f, 780f, 450f, -1690f, 40f, 250f, 1.3f),
        new(430f, 2960f, 770f, 560f, 1800f, 1230f, 1.7f), new(560f, 1800f, 1230f, 430f, 900f, 1640f, 1.7f), new(430f, 900f, 1640f, 500f, 60f, 2100f, 1.5f),
        new(1210f, 2390f, 560f, 1210f, 1420f, -40f, 1.7f), new(1210f, 1420f, -40f, 1310f, 640f, -680f, 1.7f), new(1310f, 640f, -680f, 1220f, 40f, -1300f, 1.5f),
        new(-640f, 2500f, 650f, -730f, 1430f, 20f, 1.75f), new(-730f, 1430f, 20f, -680f, 640f, -600f, 1.7f), new(-680f, 640f, -600f, -800f, 40f, -1160f, 1.5f),
        new(210f, 1500f, 130f, 270f, 1010f, -330f, 1.55f), new(270f, 1010f, -330f, 130f, 460f, -880f, 1.5f), new(130f, 460f, -880f, 210f, 30f, -1480f, 1.3f),
    };

    static readonly TestPalette Colours = new(new Color(0.27f, 0.36f, 0.17f), new Color(0.47f, 0.46f, 0.28f), new Color(0.7f, 0.63f, 0.48f), new Color(0.52f, 0.47f, 0.38f), new Color(0.44f, 0.4f, 0.33f), new Color(0.46f, 0.43f, 0.37f), new Color(0.26f, 0.27f, 0.25f), new Color(0.4f, 0.38f, 0.34f), new Color(0.8f, 0.77f, 0.7f), new Color(0.5f, 0.47f, 0.42f));

    public const float SeenFor = 2700f, RockOut = 45f, RockEnds = 470f;

    public static readonly Vector2 Middle = new(400f, 560f);

    public static Vector2 Axis => Middle - Vector2.one * 110f;

    public static float OverTheSea(Vector2 fromAxis)
    {
        float x = fromAxis.x + Middle.x, z = fromAxis.y + Middle.y, high = Whole.Height(x, z);
        if (x < -70f - RockOut || x > RockEnds + RockOut || z < 40f - RockOut || z > 330f + RockOut) return high - Sea;
        for (float y = 260f; y > high; y -= 20f)
            if (PeakRock.Mass(new Vector3(x, y, z), true) > -RockOut) return y - Sea;
        return high - Sea;
    }

    static readonly PeakMountain Whole = new();

    public string Key => PeakHanging.Key;
    public float Size => 220f;
    public float Water => Sea;
    public float WaterAt(float x, float z) => float.NegativeInfinity;
    public float Folded(float v) => v;
    public TestPalette Palette => Colours;
    public bool WholeIsle => true;

    static float Ridged(float x, float z, float wide, int salt) => 1f - Mathf.Abs(PeakRock.Noise(x / wide, 0f, z / wide, salt));

    static float Under(in Crown c, float x, float z)
    {
        float dx = c.to.x - c.from.x, dz = c.to.z - c.from.z, t = Mathf.Clamp01(((x - c.from.x) * dx + (z - c.from.z) * dz) / (dx * dx + dz * dz)), ex = c.from.x + dx * t - x, ez = c.from.z + dz * t - z;
        float off = Mathf.Sqrt(ex * ex + ez * ez), round = Mathf.Sqrt(off * off + 900f) - 30f;
        return Mathf.Lerp(c.from.y, c.to.y, t) - c.steep * round * (0.78f + 0.34f * Mathf.Clamp01(round / 420f) - 0.16f * Mathf.Clamp01((round - 420f) / 900f));
    }

    static float Massif(float x, float z)
    {
        float wx = x + 85f * PeakRock.Noise(x / 330f, 0f, z / 330f, 141) + 26f * PeakRock.Noise(x / 95f, 0f, z / 95f, 146), wz = z + 85f * PeakRock.Noise(x / 330f, 4f, z / 330f, 142) + 26f * PeakRock.Noise(x / 95f, 4f, z / 95f, 147), high = float.MinValue;
        foreach (var c in Crowns)
        {
            float under = Under(c, wx, wz), more = Mathf.Max(70f - Mathf.Abs(high - under), 0f) / 70f;
            high = Mathf.Max(high, under) + more * more * 17f;
        }
        float stands = Mathf.Clamp01(high / 260f);
        float ribs = 340f * (Ridged(wx, wz, 520f, 153) - 0.74f) + 150f * (Ridged(wx, wz, 250f, 143) - 0.65f) + 74f * (Ridged(wx, wz, 118f, 144) - 0.6f) + 26f * (Ridged(x, z, 47f, 148) - 0.6f);
        return high <= 0f ? Mathf.Max(-SeaBed, high * 0.6f) : Mathf.Max(high + stands * ribs, 3f * Mathf.Clamp01(high / 12f));
    }

    static float Bowl(float x, float z)
    {
        float along = x - Mathf.Clamp(x, 40f, 330f), across = z - 95f;
        return UnderTown - 0.25f * Mathf.Clamp(95f - z, 0f, 200f) + BowlRises * Mathf.Max(0f, Mathf.Sqrt(along * along + across * across) - BowlRound) + 40f * PeakRock.Noise(x / 70f, 0f, z / 70f, 149);
    }

    static float Leaning(float over) => over <= 16.5f ? 40f + over / 0.3f : 95f + (over - 16.5f) / 0.65f;

    static float Crest(float x, float z)
    {
        float front = z - PeakRock.Face(x) - Inside, west = (x - PeakRock.WestAt - Inside) / 0.9f + 2.5f * Mathf.Max(0f, z - 240f);
        float top = Mathf.Min(Leaning(front), Leaning(west));
        return (top < 0f ? top * 2f : top) - 14f * (1f - Ridged(x, z, 60f, 144));
    }

    public float Height(float x, float z)
    {
        float massif = Sea + Massif(x, z), behind = z - PeakRock.Face(x) - Behind, beside = x - PeakRock.WestAt - Behind + 1.6f * Mathf.Max(0f, z - 260f);
        float out_ = Mathf.Max(Mathf.SmoothStep(0f, 1f, (x - EastFrom) / EastOver), Mathf.SmoothStep(0f, 1f, (z - 262f) / 60f) * Mathf.Clamp01((130f - x) / 50f)), steep = Mathf.Lerp(400f, 2.1f, out_);
        float inside = Mathf.Min(behind, beside) + out_ * (110f * PeakRock.Noise(x / 210f, 0f, z / 210f, 151) + 45f * PeakRock.Noise(x / 70f, 0f, z / 70f, 152)), up = Sea + Bowl(x, z) + steep * Mathf.Max(0f, inside);
        return Mathf.Min(massif, inside > 0f ? Mathf.Min(up, Mathf.Max(Crest(x, z), Sea + Bowl(x, z))) : up);
    }

    public TestLook Look(float x, float z, float height, float slope, float hollow)
    {
        float up = height - Sea, bare = Mathf.Clamp01(Mathf.InverseLerp(1.35f, 2.3f, slope + 0.3f * PeakRock.Noise(x / 23f, 0f, z / 23f, 145)) + Mathf.InverseLerp(900f, 1700f, up + 260f * PeakRock.Noise(x / 210f, 0f, z / 210f, 150)));
        return new TestLook(0f, 0f, 0f, 0.12f * (1f - bare), 0.8f, 0.1f * (1f - bare), bare);
    }

    public TestGroundScatter Scatter() => new();
}
