using UnityEngine;

// The water under the surface clear and lit, and the line crossed slowly (-under-clear, on with the other looks since D65; -not under-clear leaves it out, a number after it is its strength): what the eye's own place under the sea gives Shaders/UnderClear.hlsl. The line stands on a lens a hand before the eye, so going under takes as long as the lens is tall; Side says whether the view is all over the water, all under it, or cut by it; the bed's depth round the eye says where the water is turquoise and where deep blue. Underwater.cs hands it over, and the sea bench does the same.
public static class UnderwaterClear
{
    public const string Flag = "-under-clear";

    public static float Shown = Asked(CommandLine.Given);

    public const float Lens = 0.2f, Edge = 0.012f, BendWider = 1.3f, BedReach = 14f, OpenBed = 100f, Step = 0.5f;
    public const float LargerNear = 0.13f, LeastSun = 0.02f, Fades = 0.055f, Thickens = 0.02f, FarFrom = 1f;

    public const int Over = 0, Under = 1, Cut = 2;

    public const int Unbroken = 0, WentUnder = 1, CameUp = 2;

    public struct Crossing
    {
        bool dry, wet;

        public int Step(int side, float depth)
        {
            int broke = dry && depth > 0f ? WentUnder : wet && depth < 0f ? CameUp : Unbroken;
            dry = side == Over || dry && depth < 0f;
            wet = side == Under || wet && depth > 0f;
            return broke;
        }
    }

    public static float Asked(string[] args) => AllLooks.Strength(args, Flag);

    public struct Water
    {
        public float here, depth;
        public Vector2 slope;
        public Vector3 bend;

        public float High(Vector2 off)
        {
            var wide = off * BendWider;
            return here + Vector2.Dot(off, slope) + bend.x * wide.x * wide.x + bend.y * wide.y * wide.y + bend.z * wide.x * wide.y;
        }
    }

    public struct Line
    {
        public int side;
        public float overShare;
    }

    public static bool FarFromTheLine(float depth) => Mathf.Abs(depth) > FarFrom;

    public static (Water water, Line line) Still(float here, float eye) =>
        (new Water { here = here, depth = here - eye }, new Line { side = here > eye ? Under : Over, overShare = here > eye ? 0f : 1f });

    public static Water Round(System.Func<Vector2, float> high, float eye)
    {
        float here = high(Vector2.zero), east = high(Vector2.right * Step), west = high(Vector2.left * Step), north = high(Vector2.up * Step), south = high(Vector2.down * Step), corner = high(Vector2.one * Step);
        var slope = new Vector2(east - west, north - south) / (2f * Step);
        float square = Step * Step, x = (east + west - 2f * here) / (2f * square), y = (north + south - 2f * here) / (2f * square);
        float across = (corner - here) / square - (slope.x + slope.y) / Step - x - y;
        return new Water { here = here, depth = here - eye, slope = slope, bend = new Vector3(x, y, across) };
    }

    public static Line Seen(Water water, Vector3 forward, Vector3 right, Vector3 up, float tanUp, float aspect)
    {
        float least = float.MaxValue, most = float.MinValue;
        for (int j = -1; j <= 1; j++)
            for (int i = -1; i <= 1; i++)
            {
                var lens = (forward + right * (i * tanUp * aspect) + up * (j * tanUp)) * Lens;
                float over = water.High(new Vector2(lens.x, lens.z)) - water.here + water.depth - lens.y;
                least = Mathf.Min(least, over);
                most = Mathf.Max(most, over);
            }
        return new Line
        {
            side = least > Edge ? Under : most < -Edge ? Over : Cut,
            overShare = Mathf.Clamp01(-least / Mathf.Max(most - least, 1e-4f)),
        };
    }

    public static float Larger(float overShare) => LargerNear * Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(overShare * 4f));

    public static Vector3 Bed(System.Func<Vector2, float> deep)
    {
        float Kept(Vector2 off) => Mathf.Clamp(deep(off), 0f, OpenBed);
        float here = Kept(Vector2.zero), half = BedReach * 0.5f;
        float east = Kept(Vector2.right * half) + Kept(Vector2.right * BedReach), west = Kept(Vector2.left * half) + Kept(Vector2.left * BedReach);
        float north = Kept(Vector2.up * half) + Kept(Vector2.up * BedReach), south = Kept(Vector2.down * half) + Kept(Vector2.down * BedReach);
        return new Vector3((here * 4f + east + west + north + south) / 12f, (east - west) / (3f * BedReach), (north - south) / (3f * BedReach));
    }

    static readonly Vector3 Falls = new(0.24f, 0.048f, 0.026f), ShoalFalls = new(0.15f, 0.046f, 0.034f), Sent = new(0.004f, 0.056f, 0.17f), ShoalSent = new(0.022f, 0.17f, 0.29f);
    const float ShoalFades = 6f, SkyEnters = 0.93f, SunSpread = 0.55f, SunEnters = 0.9f, SkySent = 1.9f;

    public static Color Level(Color sky, Color sun, float sunUp, float through, float under, float bed)
    {
        float shoal = Mathf.Exp(-Mathf.Max(bed, 0.3f) / ShoalFades), up = Mathf.Clamp01(sunUp), enters = SunSpread * through * Mathf.Pow(up, SunEnters);
        var falls = Vector3.Lerp(Falls, ShoalFalls, shoal);
        var sent = Vector3.Lerp(Sent, ShoalSent, shoal);
        float Of(float s, float by, float skyward, float sunward) => s * SkyEnters * Mathf.Exp(-by * under) * (Mathf.Max(skyward, 0f) * SkySent + sunward * enters);
        return new Color(Of(sent.x, falls.x, sky.r, sun.r), Of(sent.y, falls.y, sky.g, sun.g), Of(sent.z, falls.z, sky.b, sun.b), 1f);
    }

    public static float SunThrough(float throughClouds, float sunUp) => Mathf.Clamp01(throughClouds) * Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0f, LeastSun * 3f, sunUp));
}
