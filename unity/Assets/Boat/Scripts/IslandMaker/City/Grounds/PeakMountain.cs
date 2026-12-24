using UnityEngine;

// The mountain under the city above the clouds as the ground of its isle in play (-town peak-hanging): a massif of ridges (Crowns, metres over the sea) and out of it rows of tall spires along the joints of its rock (Spires), the greatest behind the town, the last ones in the sea; under the town a bowl and only air. It fills the rock from inside where PeakRock is not skinned and stays inside it wherever the rock is seen (PeakInPlayTests). As broad where the clouds lie as half its foot, or it is taken for a mushroom cloud from the sea.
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
        new(80f, 2440f, 335f, 400f, 2470f, 350f, 2.16f), new(330f, 2560f, 540f, 690f, 2190f, 640f, 2.03f), new(690f, 2190f, 640f, 1210f, 1760f, 560f, 2.16f), new(1210f, 1760f, 560f, 1570f, 1180f, 460f, 2.41f), new(1570f, 1180f, 460f, 2060f, 520f, 330f, 2.41f), new(2060f, 520f, 330f, 2690f, 40f, 110f, 1.65f),
        new(330f, 2560f, 540f, -40f, 2200f, 650f, 2.03f), new(-40f, 2200f, 650f, -330f, 1850f, 670f, 2.16f), new(-330f, 1850f, 670f, -620f, 1790f, 650f, 2.16f), new(-620f, 1790f, 650f, -960f, 1240f, 600f, 2.54f), new(-960f, 1240f, 600f, -1370f, 540f, 450f, 2.41f), new(-1370f, 540f, 450f, -1900f, 40f, 250f, 1.65f),
        new(330f, 2560f, 540f, 480f, 2060f, 920f, 2.16f), new(480f, 2060f, 920f, 560f, 1500f, 1330f, 2.16f), new(560f, 1500f, 1330f, 500f, 60f, 2060f, 2.03f),
        new(1210f, 1760f, 560f, 1170f, 1540f, 0f, 1.9f), new(1170f, 1540f, 0f, 1290f, 960f, -620f, 2f), new(1290f, 960f, -620f, 1210f, 40f, -1420f, 1.9f),
        new(1570f, 1180f, 460f, 1900f, 820f, -130f, 2f), new(1900f, 820f, -130f, 2210f, 40f, -640f, 1.8f),
        new(-620f, 1790f, 650f, -700f, 1560f, 40f, 1.9f), new(-700f, 1560f, 40f, -600f, 920f, -600f, 2f), new(-600f, 920f, -600f, -760f, 40f, -1290f, 1.9f),
        new(-950f, 1700f, 600f, -1330f, 760f, 40f, 2f), new(-1330f, 760f, 40f, -1580f, 40f, -400f, 1.8f),
        new(210f, 1500f, 130f, 330f, 1220f, -330f, 1.8f), new(330f, 1220f, -330f, 190f, 760f, -900f, 1.9f), new(190f, 760f, -900f, 290f, 30f, -1600f, 1.7f),
    };

    public readonly struct Spire
    {
        public readonly Vector2 at;
        public readonly float top, round, fin;

        public Spire(float x, float z, float top, float round, float fin = 1f) => (at, this.top, this.round, this.fin) = (new Vector2(x, z), top, round, fin);
    }

    public const float JointTurn = 0.2f, TownHalf = 110f;

    public static readonly Spire[] Spires =
    {
        new(330f, 560f, 3240f, 92f), new(462f, 580f, 2790f, 46f, 1.5f), new(205f, 596f, 2690f, 48f), new(588f, 612f, 2930f, 56f, 1.3f), new(752f, 640f, 2570f, 38f), new(872f, 622f, 2440f, 31f, 1.6f), new(1112f, 588f, 2480f, 52f), new(1236f, 566f, 2150f, 32f),
        new(14f, 650f, 2520f, 40f, 1.4f), new(-168f, 668f, 2400f, 33f), new(-404f, 676f, 2420f, 44f), new(-560f, 668f, 2640f, 57f, 1.2f), new(-704f, 640f, 2210f, 36f),
        new(478f, 900f, 2540f, 46f), new(150f, 880f, 2330f, 38f), new(770f, 930f, 2230f, 40f),
        new(-690f, 150f, 2290f, 42f), new(-668f, -160f, 1890f, 36f, 1.4f), new(-606f, -430f, 1640f, 42f), new(-640f, -800f, 1130f, 34f),
        new(1176f, 120f, 2340f, 46f), new(1222f, -205f, 1960f, 34f), new(1284f, -560f, 1720f, 46f), new(1250f, -930f, 1050f, 34f),
        new(338f, -430f, 1500f, 34f), new(196f, -880f, 1140f, 40f),
        new(-1284f, 60f, 1420f, 42f), new(-1470f, -210f, 730f, 30f), new(1888f, -110f, 1480f, 44f), new(2062f, -390f, 880f, 32f),
        new(-790f, -1590f, 390f, 36f), new(-700f, -1735f, 150f, 27f), new(300f, -1850f, 400f, 38f), new(395f, -1965f, 170f, 26f), new(1190f, -1690f, 250f, 32f), new(2300f, -880f, 300f, 34f), new(-1850f, -560f, 270f, 33f),
    };

    static readonly TestPalette Colours = new(new Color(0.17f, 0.25f, 0.11f), new Color(0.47f, 0.46f, 0.28f), new Color(0.7f, 0.63f, 0.48f), new Color(0.52f, 0.47f, 0.38f), new Color(0.44f, 0.4f, 0.33f), new Color(0.46f, 0.43f, 0.37f), new Color(0.26f, 0.27f, 0.25f), new Color(0.4f, 0.38f, 0.34f), new Color(0.8f, 0.77f, 0.7f), new Color(0.5f, 0.47f, 0.42f));

    public const float SeenFor = 2700f, RockOut = 45f, RockEnds = 470f;

    public static readonly Vector2 Middle = new(400f, 560f);

    public static Vector2 Axis => Middle - Vector2.one * 110f;

    public static float OverTheSea(Vector2 fromAxis)
    {
        float x = fromAxis.x + Middle.x, z = fromAxis.y + Middle.y, high = Whole.Height(x, z);
        if (x < -70f - RockOut || x > RockEnds + RockOut || z < 40f - RockOut || z > 330f + RockOut) return high - Sea;
        for (float y = Mathf.Min(260f, PeakRock.CapAt(x, z) + RockOut); y > high; y -= 20f)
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

    public readonly struct Cut
    {
        public readonly Vector2 off;
        public readonly float wide, top;
        public readonly Form form;

        public Cut(float along, float across, float wide, int salt, float top) => (off, this.wide, form, this.top) = (new Vector2(along, across), wide, new Form(salt), top);
    }

    public static readonly Cut[][] Cuts = System.Array.ConvertAll(System.Linq.Enumerable.ToArray(System.Linq.Enumerable.Range(0, Spires.Length)), CutsOf);

    static Cut[] CutsOf(int k)
    {
        var s = Spires[k];
        float side = k % 2 == 0 ? 1f : -1f, lower = 90f + 41f * (k * 7 % 5), wide = s.round * Between(k, 40, 0.45f, 1.05f);
        return new Cut[]
        {
            new(0f, 0f, wide, k, s.top),
            new(side * wide * 1.5f, -0.3f * wide, wide * Between(k, 41, 0.5f, 1.1f), k + 50, s.top - lower),
            new(-side * wide * 1.45f, 0.5f * wide, wide * Between(k, 42, 0.45f, 1f), k + 90, s.top - 2.1f * lower),
        };
    }

    public static float Needles(float x, float z)
    {
        float high = float.MinValue;
        for (int k = 0; k < Spires.Length; k++)
        {
            var s = Spires[k];
            float dx = x - s.at.x, dz = z - s.at.y;
            if (dx * dx + dz * dz > 480f * 480f) continue;
            float along = (dx * Mathf.Cos(JointTurn) - dz * Mathf.Sin(JointTurn)) / s.fin, across = dx * Mathf.Sin(JointTurn) + dz * Mathf.Cos(JointTurn);
            foreach (var c in Cuts[k]) high = Mathf.Max(high, Blade(along - c.off.x, across - c.off.y, c.wide, c.form, c.top));
        }
        return high - 12f * (1f - Ridged(x, z, 34f, 156));
    }

    static float Chance(int k, int n) => 0.5f + 0.5f * PeakRock.Noise(k * 7.31f + 0.37f, n * 3.17f + 0.61f, 0.5f, 157);

    static float Between(int k, int n, float least, float most) => Mathf.Lerp(least, most, Mathf.Clamp01(1.6f * Chance(k, n) - 0.3f));

    public sealed class Form
    {
        public const int Sides = 6;
        public readonly float[] cos = new float[Sides], sin = new float[Sides], sheer = new float[Sides], flat = new float[Sides];
        public readonly float brokenCos, brokenSin, sloped, fallen, from, way, split;
        public readonly bool cleft;

        public Form(int k)
        {
            for (int side = 0; side < Sides; side++)
            {
                float turn = side * Mathf.PI / 3f + Between(k, side, -0.24f, 0.24f);
                (cos[side], sin[side], sheer[side]) = (Mathf.Cos(turn), Mathf.Sin(turn), Between(k, side + 10, 7f, 19f));
                flat[side] = (side % 3 == 0 ? 1.15f : 0.62f) * Between(k, side + 20, 0.75f, 1.25f);
            }
            float broken = Between(k, 30, 0f, 2f * Mathf.PI);
            (brokenCos, brokenSin, sloped) = (Mathf.Cos(broken), Mathf.Sin(broken), Between(k, 31, 0.9f, 3f));
            (fallen, from, way) = (Between(k, 32, 70f, 330f), Between(k, 33, 0.1f, 0.5f), Chance(k, 34) < 0.5f ? 1f : -1f);
            (cleft, split) = (Chance(k, 35) > 0.55f, Between(k, 36, 90f, 260f));
        }
    }

    public static float Blade(float along, float across, float wide, Form f, float top)
    {
        float high = top;
        for (int side = 0; side < Form.Sides; side++) high = Mathf.Min(high, top + f.sheer[side] * (wide * f.flat[side] - along * f.cos[side] - across * f.sin[side]));
        high = Mathf.Min(high, top - f.sloped * (along * f.brokenCos + across * f.brokenSin + 0.5f * wide));
        float off = along * f.way - f.from * wide;
        if (off > 0f) high = Mathf.Min(high, top - f.fallen - 0.5f * off);
        if (f.cleft) high = Mathf.Min(high, top - f.split + 11f * Mathf.Abs(along + 0.25f * f.way * wide));
        return high;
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

    public float Height(float x, float z) => Sea + PeakSeats.Sunk(x, z);

    public const float RoomUnder = 14f, RoomSteep = 2.2f, RoomBack = 410f;

    static float CrownsRoom(float x, float z)
    {
        float past = Mathf.Max(Mathf.Max(20f - x, x - EastFrom), Mathf.Max(0f, z - RoomBack));
        return z < 80f || past > 700f ? float.MaxValue : PeakRock.CapAt(x, z) - RoomUnder + RoomSteep * past;
    }

    public static float Slopes(float x, float z) => Mathf.Min(Sloped(x, z), CrownsRoom(x, z));

    public static float Natural(float x, float z) => Grown(Slopes(x, z), Sea + Needles(x, z)) - Sea;

    static float Grown(float slope, float needle)
    {
        float near = Mathf.Max(210f - Mathf.Abs(slope - needle), 0f) / 210f;
        return Mathf.Max(slope, needle) + (slope > Sea + 40f ? near * near * 52f : 0f);
    }

    static float Sloped(float x, float z)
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
