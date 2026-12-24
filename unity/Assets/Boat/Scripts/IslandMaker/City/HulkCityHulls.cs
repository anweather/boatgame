using UnityEngine;

// The city of lashed hulks' hulls and what goes with every one: her lines at nine stations, her strakes drawn between them, her deck and landing, gangplanks, lanterns and shores, and a hull afloat at her mooring.
public static class HulkCityHulls
{
    public const string Worn = CityLooks.WornPlank, Tar = CityLooks.Tarred, Fresh = CityLooks.FreshPlank, Rope = CityLooks.Rope, Canvas = CityLooks.SailLook, Cloth = CityLooks.Cloth, Stone = CityLooks.Stone;
    public const int Strakes = 5;
    public const float PlankThick = 0.08f, Bulwark = 0.9f, StreetAbove = 0.5f, WaterShare = 0.55f, LandingDeep = 0.6f, SternAt = 1.2f;

    public static readonly KitHullLines Ship = new KitHullLines("ship", 28f, 7f, 4.6f, 0.4f,
        new[] { 0.58f, 0.788f, 0.915f, 0.982f, 1f, 0.966f, 0.838f, 0.58f, 0f },
        new[] { 2.99f, 3.694f, 4.198f, 4.499f, 4.6f, 4.499f, 4.198f, 3.694f, 2.99f });

    public static readonly KitHullLines Longship = new KitHullLines("longship", 14f, 3.2f, 1.05f, 0.5f,
        new[] { 0f, 0.529f, 0.814f, 0.96f, 1f, 0.96f, 0.814f, 0.529f, 0f },
        new[] { 0.682f, 0.843f, 0.958f, 1.027f, 1.05f, 1.027f, 0.958f, 0.843f, 0.682f });

    public static readonly KitHullLines MotorCanoe = new KitHullLines("motor canoe", 5.5f, 1.15f, 0.5f, 0.2f,
        new[] { 0f, 0.607f, 0.85f, 0.968f, 1f, 0.968f, 0.85f, 0.607f, 0f },
        new[] { 0.325f, 0.402f, 0.456f, 0.489f, 0.5f, 0.489f, 0.456f, 0.402f, 0.325f });

    public static readonly KitHullLines[] Lines = { Ship, Longship, MotorCanoe };

    public static float Hull(KitRecipe r, KitHullLines h, float xc, float z0, float cut, bool flip = false, float lift = 0f, int brokenAft = -1, int from = 0, int strakes = Strakes, int gapAt = -1, bool rail = true, bool alongZ = true)
    {
        float Y(float y) => flip ? lift - y : y + h.depth + lift;
        float A(int i) => z0 + h.Z(i) - h.Z(from);
        Vector3 P(float along, float y, float across) => alongZ ? new Vector3(xc + across, y, along) : new Vector3(along, y, xc + across);
        void Slab(string look, Vector3 a, Vector3 b) => r.Box(look, Vector3.Min(a, b), Vector3.Max(a, b));
        float top = Mathf.Min(h.depth, cut);
        r.Begin(KitPart.Plank, Tar);
        for (int i = from; i + 1 < KitHullLines.Stations; i++)
        {
            for (int k = 0; k < strakes; k++)
            {
                float f0 = (k + 0.5f) / strakes;
                float Height(int s) => h.Bottom(s) + (Mathf.Min(h.Top(s), top - h.depth) - h.Bottom(s)) * f0;
                float Width(int s) => h.HalfWidth(s) * (0.55f + 0.45f * f0);
                if (i < brokenAft && k >= strakes - 2) continue;
                float rowHigh = (Mathf.Min(h.Top(i), top - h.depth) - h.Bottom(i)) / strakes + 0.02f;
                string look = k * Strakes < 2 * strakes ? Tar : (Seeded.Unit(r.seed, i, k) < 0.15f ? Fresh : Worn);
                for (int side = -1; side <= 1; side += 2)
                    Plank(r, look, P(A(i), Y(Height(i)), side * Width(i)), P(A(i + 1), Y(Height(i + 1)), side * Width(i + 1)), rowHigh);
            }
        }
        float deck = Y(flip ? h.Bottom(4) : top - h.depth);
        if (flip) return deck;
        if (from > 0)
        {
            float hw = h.HalfWidth(from) - PlankThick;
            Slab(Fresh, P(A(from), Y(h.Bottom(from)) + 0.1f, -hw), P(A(from) + PlankThick, deck, hw));
        }
        r.Begin(KitPart.Decking, Worn);
        for (int i = from; i + 1 < KitHullLines.Stations; i++)
        {
            float hw = Mathf.Min(h.HalfWidth(i), h.HalfWidth(i + 1)) - PlankThick;
            if (hw < 0.2f || i < brokenAft) continue;
            Slab(Worn, P(A(i), deck - PlankThick, -hw), P(A(i + 1), deck, hw));
        }
        if (brokenAft < 0 && rail)
        {
            r.Begin(KitPart.Plank, Worn);
            for (int i = from; i + 1 < KitHullLines.Stations; i++)
            {
                if (i == gapAt || h.HalfWidth(i) + h.HalfWidth(i + 1) <= 0.4f) continue;
                for (int side = -1; side <= 1; side += 2)
                    Plank(r, Worn, P(A(i), deck + Bulwark * 0.5f, side * (h.HalfWidth(i) - PlankThick)), P(A(i + 1), deck + Bulwark * 0.5f, side * (h.HalfWidth(i + 1) - PlankThick)), Bulwark);
            }
        }
        int patches = 1 + Mathf.FloorToInt(Seeded.Unit(r.seed, 41) * 3f);
        r.Begin(KitPart.Panel, Canvas);
        for (int p = 0; p < patches; p++)
        {
            int i = Mathf.Clamp(2 + Mathf.FloorToInt(Seeded.Unit(r.seed, 42, p) * 4f), from, KitHullLines.Stations - 2);
            float y = Y(h.Bottom(i) + h.height[i] * 0.7f);
            float hw = h.HalfWidth(i) + PlankThick * 0.6f, run = Mathf.Min(1.3f, A(i + 1) - A(i));
            Slab(p % 2 == 0 ? Canvas : Fresh, P(A(i) + 0.3f * run / 1.3f, y - 0.25f, -hw - 0.02f), P(A(i) + run, y + 0.25f, -hw + 0.02f));
        }
        return deck;
    }

    static void Plank(KitRecipe r, string look, Vector3 a, Vector3 b, float high)
    {
        var d = b - a;
        float run = Mathf.Sqrt(d.x * d.x + d.z * d.z);
        float yaw = -Mathf.Atan2(d.z, d.x) * Mathf.Rad2Deg, pitch = Mathf.Atan2(d.y, run) * Mathf.Rad2Deg;
        r.Add(SolidShape.Box, look, (a + b) * 0.5f, new Vector3(d.magnitude + 0.04f, high, PlankThick), Quaternion.Euler(0f, yaw, pitch));
    }

    public static float Boarded(KitHullLines h, int from) => h.half[from] < 0.3f ? h.Z(from + 1) - h.Z(from) : 0.3f;

    public static void Landing(KitRecipe r, float x, float wide, float level)
    {
        KitParts.Post(r, Tar, new Vector3(x - wide * 0.5f, 0f, 0.15f), level, 0.22f);
        KitParts.Post(r, Tar, new Vector3(x + wide * 0.5f, 0f, 0.15f), level, 0.22f);
        KitParts.Decking(r, Worn, new Vector3(x - wide * 0.5f - 0.1f, level - 0.06f, 0.05f), wide + 0.2f, LandingDeep - 0.05f, 0.06f, 0.3f, true);
    }

    public static void Gangplank(KitRecipe r, float x, float wide, float z0, float z1, float y0, float y1)
    {
        float lo = Mathf.Min(y0, y1), hi = Mathf.Max(y0, y1);
        if (hi - lo < 0.15f) KitParts.Decking(r, Worn, new Vector3(x - wide * 0.5f, hi - 0.06f, z0), wide, z1 - z0, 0.06f, 0.3f, true);
        else KitParts.Stair(r, Worn, null, new Vector3(x - wide * 0.5f, lo, z0), wide, z1 - z0, lo, hi, true, y1 > y0);
    }

    public static float Afloat(KitRecipe r, KitHullLines h, float xc, float zs, float cut, float lift, int from = 0, int strakes = Strakes)
    {
        float deck = Hull(r, h, xc, zs, cut, false, lift, -1, from, strakes, from);
        r.waterline = lift + h.depth * WaterShare;
        float street = r.waterline + StreetAbove, on = zs + Boarded(h, from);
        Landing(r, xc, 1.4f, street);
        Gangplank(r, xc, 0.9f, LandingDeep, on, street, deck);
        r.floor = deck;
        r.Door(xc, 0.9f, 2f, on - 0.15f, deck);
        return deck;
    }

    public static void Lantern(KitRecipe r, Vector3 at)
    {
        KitParts.Beam(r, Rope, at, at - new Vector3(0f, 0.3f, 0f), 0.015f);
        r.Begin(KitPart.Tub, Canvas);
        r.Add(SolidShape.Round, Canvas, at - new Vector3(0f, 0.45f, 0f), new Vector3(0.2f, 0.3f, 0.2f), Quaternion.identity);
    }

    public static void Shore(KitRecipe r, Vector3 foot, Vector3 head) => KitParts.Beam(r, Worn, foot, head, 0.16f);

    public static void ShopSign(KitRecipe r, float xc, float deck, float z, string thing, SolidShape shape, Vector3 size, string word)
    {
        KitBuildings.Sign(r, Fresh, Tar, thing, new Vector3(xc + 0.55f, deck + 2.3f, z), 1f, shape, size);
        r.sign = word;
    }
}
