using UnityEngine;

// A palm's fronds as numbers (B143), the same for the same palm (D2): each frond's way round the crown, how
// it stands or hangs, its length, how far it droops, its age (fresh green, yellowing, or dead and brown and
// hanging low) and how torn it is; each leaflet's place along its frond, its length and where it is torn
// away; and the colours the fronds' texture is painted with, its u the face (top or underside) and the age,
// its v the way along a leaflet from the frond's midrib to the leaflet's tip.
public static class FrondPlan
{
    public const float Fresh = 0.12f, Yellowing = 0.7f, DeadAge = 0.94f;
    public const int FullLeaflets = 26, FarLeaflets = 7;

    public struct Frond
    {
        public float way, rise, length, droop, age, damage;
        public bool dead;
    }

    public struct Leaflet
    {
        public float along, length, age;
        public bool torn;
    }

    public static int Count(int seed) => 9 + Mathf.FloorToInt(PalmPlan.Unit(seed, 2) * 4f);

    public static int DeadCount(int seed) => Mathf.FloorToInt(PalmPlan.Unit(seed, 3) * 2.6f);

    public static Frond Of(int seed, float height, int f)
    {
        int count = Count(seed);
        bool dead = f >= count - DeadCount(seed);
        float way = (f + PalmPlan.Unit(seed, 10 + f) * 0.6f) / count * Mathf.PI * 2f;
        float stand = PalmPlan.Unit(seed, 30 + f);
        float tear = PalmPlan.Unit(seed, 110 + f);
        if (dead)
            return new Frond
            {
                way = way,
                rise = Mathf.Lerp(-1.3f, -1.0f, stand),
                length = height * Mathf.Lerp(0.3f, 0.42f, PalmPlan.Unit(seed, 50 + f)) + 0.5f,
                droop = Mathf.Lerp(1.3f, 1.8f, PalmPlan.Unit(seed, 90 + f)),
                age = DeadAge + 0.05f * PalmPlan.Unit(seed, 70 + f),
                damage = Mathf.Lerp(0.3f, 0.6f, tear),
                dead = true,
            };
        float rise = Mathf.Lerp(-0.25f, 1.1f, stand);
        bool old = stand < 0.22f && PalmPlan.Unit(seed, 130 + f) < 0.65f;
        return new Frond
        {
            way = way,
            rise = rise,
            length = height * Mathf.Lerp(0.36f, 0.5f, PalmPlan.Unit(seed, 50 + f)) + 0.6f,
            droop = Mathf.Lerp(0.75f, 1.35f, PalmPlan.Unit(seed, 90 + f)) + (1f - stand) * 0.25f,
            age = old ? Mathf.Lerp(0.55f, 0.8f, PalmPlan.Unit(seed, 70 + f)) : Mathf.Lerp(0.02f, 0.38f, (1f - stand) * 0.6f + PalmPlan.Unit(seed, 70 + f) * 0.4f),
            damage = tear * tear * 0.45f + (old ? 0.1f : 0f),
            dead = false,
        };
    }

    public static Leaflet LeafletOf(int seed, int f, int side, int k, int n, Frond frond)
    {
        int key = 1000 + f * 997 + (side > 0 ? 499 : 0);
        float along = (k + 0.5f + (PalmPlan.Unit(seed, key + k) - 0.5f) * 0.5f) / n;
        float profile = Mathf.Pow(Mathf.Sin(Mathf.PI * (0.06f + 0.9f * along)), 0.8f);
        float length = frond.length * 0.24f * profile * Mathf.Lerp(0.82f, 1.08f, PalmPlan.Unit(seed, key + 200 + k));
        int run = k / 3;
        bool gone = PalmPlan.Unit(seed, key + 400 + run) < frond.damage * 0.55f;
        bool torn = !gone && PalmPlan.Unit(seed, key + 300 + k) < frond.damage;
        if (torn) length *= 0.5f;
        float age = Mathf.Clamp01(frond.age + (PalmPlan.Unit(seed, key + 100 + k) - 0.5f) * 0.1f);
        return new Leaflet { along = along, length = gone ? 0f : length, age = age, torn = torn };
    }

    public static float U(bool top, float age) => (top ? 0f : 0.5f) + 0.02f + Mathf.Clamp01(age) * 0.46f;

    public static bool IsTop(float u) => u < 0.5f;

    public static float AgeOf(float u) => Mathf.Clamp01(((u < 0.5f ? u : u - 0.5f) - 0.02f) / 0.46f);

    public static Color Colour(float age, float along)
    {
        var fresh = new Color(0.17f, 0.36f, 0.11f);
        var ripe = new Color(0.27f, 0.42f, 0.12f);
        var yellow = new Color(0.56f, 0.5f, 0.16f);
        var brown = new Color(0.42f, 0.3f, 0.17f);
        var dead = new Color(0.33f, 0.25f, 0.17f);
        Color c;
        if (age < 0.4f) c = Color.Lerp(fresh, ripe, age / 0.4f);
        else if (age < Yellowing) c = Color.Lerp(ripe, yellow, (age - 0.4f) / (Yellowing - 0.4f));
        else if (age < 0.88f) c = Color.Lerp(yellow, brown, (age - Yellowing) / (0.88f - Yellowing));
        else c = Color.Lerp(brown, dead, (age - 0.88f) / 0.12f);
        float shade = Mathf.Lerp(0.78f, 1.05f, Mathf.Clamp01(along / 0.45f));
        var tip = Color.Lerp(c, yellow, 0.18f * Mathf.Clamp01((along - 0.75f) / 0.25f) * (1f - Mathf.Clamp01((age - Yellowing) / 0.2f)));
        return new Color(tip.r * shade, tip.g * shade, tip.b * shade);
    }

    public static Color Painted(float u, float v)
    {
        var c = Colour(AgeOf(u), v);
        if (IsTop(u)) return c;
        float grey = (c.r + c.g + c.b) / 3f;
        var under = Color.Lerp(c, new Color(grey, grey, grey), 0.25f);
        return new Color(under.r * PalmPlan.Underside, under.g * PalmPlan.Underside, under.b * PalmPlan.Underside);
    }
}
