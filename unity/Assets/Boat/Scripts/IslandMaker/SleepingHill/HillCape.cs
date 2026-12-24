using UnityEngine;

// The south cape of the greatest sleeping hill (brief 407), shaped for the city in the cave and its two ways in (their own numbers: LandPlan/Hollow; this module knows none of them, a test holds the two together): where the hall's middle lies on the island, the two shores that meet over it, the river's cove with its bar, the sea cave's strand, the town's own cove, and the heights the ground must have where a hole opens (Pins). In the ways' own metres: x into the hill from the south-western shore, z along it, the hall's metres turned by an eighth.
public sealed class HillCape
{
    public readonly struct Pin
    {
        public readonly string name;
        public readonly Vector2 at;
        public readonly float height, whole, gone, towardX, towardY;

        public Pin(string name, Vector2 at, float height, float whole, float gone, float towardX = 0f, float towardY = 0f)
        {
            this.name = name;
            this.at = at;
            this.height = height;
            this.whole = whole;
            this.gone = gone;
            this.towardX = towardX;
            this.towardY = towardY;
        }
    }

    public const float Diagonal = 0.70710678f, WaysX = 309.5f, WaysZ = 50f, LedgeX = -108f, LedgeZ = -58f;
    public const float WestShore = -14f, SouthShore = -238f, WestFrom = 1300f, SouthFrom = 1300f, Within = 1450f;
    public const float CoveX = -112f, CoveZ = -95f, CoveLong = 53f, CoveWide = 46f, CoveLevel = 4f, BarHigh = 4.7f, BarX = -168f, GrooveDeep = 0.3f, StreamSill = 4.06f, ArmsTo = -188f, ArmWide = 30f, CoveRim = 14.4f, CoveRimRise = 0.3f;
    public const float GateX = 409f, GateZ = -210f, GateRound = 17.5f;
    public static readonly Vector2 Hall = new(100f, -1480f);

    public static readonly Pin[] Pins =
    {
        new("the hole in the roof", Hall + new Vector2(8f, -101.3f), 150.4f, 13f, 75f),
        new("the slit over the grey hall", OnIsland(49f, 6.6f), 25.4f, 3f, 34f, 0f, 0f),
    };

    public static Vector2 OnIsland(float x, float z)
    {
        float a = x - WaysX, b = z - WaysZ;
        return Hall + new Vector2(LedgeX + (a - b) * Diagonal, LedgeZ + (a + b) * Diagonal);
    }

    public static Vector2 InWays(Vector2 p)
    {
        float a = p.x - Hall.x - LedgeX, b = p.y - Hall.y - LedgeZ;
        return new Vector2(WaysX + (a + b) * Diagonal, WaysZ + (b - a) * Diagonal);
    }

    public bool Near(Vector2 p) => (p - Hall).sqrMagnitude < Within * Within;

    static float Eased(float from, float to, float x) => SleepingHill.Eased(from, to, x);

    static float Smaller(float a, float b, float soft)
    {
        float t = Mathf.Clamp01(0.5f + 0.5f * (b - a) / soft);
        return Mathf.Lerp(b, a, t) - soft * t * (1f - t);
    }

    static float CoveOff(Vector2 w)
    {
        float x = w.x < CoveX ? 0f : (w.x - CoveX) / CoveLong, z = (w.y - CoveZ) / CoveWide;
        return (Mathf.Sqrt(x * x + z * z) - 1f) * CoveWide;
    }

    public static float StreamAt(float x) => CoveZ + 23f + 3.4f * Mathf.Sin((x - BarX) * 0.11f) + 0.12f * (BarX - x);

    static float GateOff(Vector2 w)
    {
        float x = w.x - GateX, z = Mathf.Max(0f, w.y - GateZ);
        return Mathf.Sqrt(x * x + z * z) - GateRound;
    }

    float Shores(Vector2 p, Vector2 w, SleepingHill hill, out float west, out float south)
    {
        float wild = 58f * hill.Grain(p, 300f, 91) + 20f * hill.Grain(p, 95f, 92) + 7f * hill.Grain(p, 37f, 97);
        west = w.x - WestShore + (wild + 26f * Eased(90f, 420f, w.y)) * Eased(36f, 190f, Mathf.Abs(w.y + 4f));
        south = w.y - SouthShore + (wild + 30f * Eased(80f, 500f, w.x - GateX)) * Eased(50f, 230f, Mathf.Abs(w.x - GateX));
        float land = Smaller(west, south, 150f), wide = Mathf.Abs(w.y - CoveZ), rough = 10f * hill.Grain(p, 52f, 93) + 4f * hill.Grain(p, 21f, 94);
        float thins = Eased(CoveX - 20f, ArmsTo, w.x), arm = ArmWide + CoveWide - 9f * thins - wide + (w.y > CoveZ ? 1f - 11f * thins : 3f + 16f * (1f - thins)) + rough;
        float arms = Smaller(w.x - ArmsTo + rough + (w.y > CoveZ ? -14f : 6f), arm, 22f);
        float beside = Mathf.Abs(w.x - GateX), planed = Eased(GateRound - 1f, GateRound + 9f, beside) * Eased(230f, 90f, beside) * Eased(120f, 60f, Mathf.Abs(south));
        land -= planed * Mathf.Max(0f, 9f + 13f * hill.Grain(p, 44f, 101) + 6f * hill.Grain(p, 15f, 102));
        return Mathf.Max(land, arms);
    }

    public float Joined(Vector2 p, float own, SleepingHill hill)
    {
        var w = InWays(p);
        float land = Shores(p, w, hill, out _, out _);
        land = Mathf.Min(land, WestFrom - w.x);
        land = Mathf.Min(land, SouthFrom - w.y);
        float t = Mathf.Clamp01(0.5f + 0.5f * (land - own) / 160f), both = Mathf.Lerp(own, land, t) + 160f * t * (1f - t) * Eased(-20f, 200f, Mathf.Max(own, land));
        return Mathf.Min(both, GateOff(w) - Mathf.Max(0f, 5f * hill.Grain(p, 26f, 99) + 3f * hill.Grain(p, 9f, 100)) * Eased(GateZ - 2f, GateZ - 14f, w.y));
    }

    public float Cliffs(Vector2 p, float share)
    {
        if (!Near(p)) return share;
        var w = InWays(p);
        float strand = 1f - Eased(16f, 34f, Mathf.Abs(w.y + 4f)), here = Eased(900f, 500f, (p - Hall).magnitude);
        if (w.x > 60f) strand = 0f;
        return Mathf.Lerp(Mathf.Lerp(share, 1f, here), 0f, strand * (w.x < WestShore + 1.5f ? 1f : 0f));
    }

    public float Raised(Vector2 p, float own, float inland, SleepingHill hill)
    {
        var w = InWays(p);
        Shores(p, w, hill, out float west, out float south);
        west = Mathf.Max(0f, west);
        south = Mathf.Max(0f, south);
        float fromWest = 13f + 0.125f * west + 0.00073f * west * west, fromSouth = 30f + 0.69f * south + (13f * hill.Grain(p, 62f, 103) + 6f * hill.Grain(p, 21f, 104)) * Eased(GateRound, GateRound + 22f, Mathf.Abs(w.x - GateX)) * Eased(200f, 60f, south);
        float high = Smaller(fromWest, fromSouth, 34f) + 4f * hill.Grain(p, 70f, 95) * Eased(20f, 90f, inland);
        if (w.x < 60f) high = Mathf.Lerp(high, Rim(p, w, hill), Eased(ArmWide + 26f, 6f, CoveOff(w)) * Eased(60f, -20f, w.x));
        high = Smaller(high, 270f + 0.12f * (p.y - Hall.y), 90f);
        float fade = Eased(1180f, 480f, (p - Hall).magnitude);
        float t = Mathf.Clamp01(0.5f + 0.5f * (high * fade - own) / 40f);
        return Mathf.Lerp(own, high * fade, t) + 40f * t * (1f - t) * fade;
    }

    static float Rim(Vector2 p, Vector2 w, SleepingHill hill) => CoveRim + CoveRimRise * Mathf.Max(0f, w.x - CoveX) + 2f * hill.Grain(p, 40f, 96) - (w.y > CoveZ ? 4f : 13f) * Eased(-114f, ArmsTo + 4f, w.x) + 2.6f * hill.Grain(p, 17f, 98);

    public float RimMost(Vector2 p, SleepingHill hill)
    {
        var w = InWays(p);
        return w.x > 60f ? float.MaxValue : Mathf.Lerp(Rim(p, w, hill), 60f, Eased(8f, ArmWide + 26f, CoveOff(w)));
    }

    public bool Keeps(Vector2 p, float within)
    {
        var w = InWays(p);
        return w.x > BarX - within && w.x < 640f + within && w.y > SouthShore - within && w.y < 330f + within;
    }

    public float Pinned(Vector2 p, float h, float inland)
    {
        if (!Near(p)) return h;
        var w = InWays(p);
        foreach (var pin in Pins)
        {
            var off = p - pin.at;
            float r = off.magnitude;
            if (r >= pin.gone) continue;
            h = Mathf.Lerp(pin.height + pin.towardX * off.x + pin.towardY * off.y, h, Eased(pin.whole, pin.gone, r));
        }
        float cove = CoveOff(w);
        if (cove < 6f && w.x > ArmsTo - 60f)
        {
            float aside = (w.y - CoveZ) / CoveWide, barAt = BarX - 15f * aside * aside * Eased(0.24f, 0.5f, Mathf.Abs(aside)), stream = Eased(3.4f, 1.1f, Mathf.Abs(w.y - StreamAt(w.x)));
            float bar = BarHigh * Mathf.Exp(-(w.x - barAt) * (w.x - barAt) / 90f), floor = w.x < barAt ? Mathf.Max(BarHigh + (w.x - barAt) * 0.115f, SleepingHill.SeaBed) : Mathf.Max(bar, Mathf.Lerp(BarHigh, CoveLevel - 6.4f, Eased(barAt, barAt + 26f, w.x)));
            if (stream > 0f && w.x < barAt + 14f && floor > 0f) floor = Mathf.Lerp(floor, Mathf.Max(0f, Mathf.Min(floor - 0.12f, floor * (StreamSill / BarHigh))), stream);
            float worn = GrooveDeep * Mathf.Exp(-(w.y - CoveZ - 3f) * (w.y - CoveZ - 3f) / 1.6f) * Eased(BarX - 44f, BarX - 36f, w.x) * Eased(BarX + 14f, BarX + 6f, w.x);
            h = Mathf.Lerp(floor - worn, Mathf.Max(h, floor), Eased(-1.5f, 4f, cove));
        }
        float strand = Mathf.Abs(w.y + 4f) - 13f;
        if (strand < 10f && w.x < WestShore + 3f && w.x > -420f)
        {
            float floor = Mathf.Lerp(-1.4f, 0.9f, Eased(3f, 8f, w.y + 4f + 1.5f)) + (w.x < WestShore ? 0.17f : 0.085f) * (w.x - WestShore) - (w.y < 0f ? 1.4f : 0f);
            h = Mathf.Lerp(Mathf.Min(h, Mathf.Max(floor, -18f)), h, Eased(0f, 10f, strand));
        }
        return h;
    }
}
