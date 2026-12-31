using UnityEngine;

// What makes a cliff city's houses and long walls somebody's (707): on a gallery house's flat roof an upper room, a stepped front, a drying frame or a cleit, and a flue, so a row has an outline from the bay; on the blind walls of the store, the yard and the works buttresses every few metres and between them shutters, nest ledges, washing on a line or an outside stair. Nothing of it is where a door or a way is.
public static class HillHouses
{
    public const float BayLong = 3.9f, ButtressOut = 0.5f, ButtressWide = 0.85f, LongFrom = 5.2f, ShopFrom = 3f, HighFrom = 3.2f, RoomHigh = 2.1f, TurfOver = 0.3f;

    static float U(int house, int n) => Seeded.Unit(house, 7200 + n);

    static string White(HillLooks h, int tone) => h.walls[tone <= 0 ? 0 : tone == 1 ? 2 : 1];

    readonly struct Asked
    {
        public readonly BuildingRole role;
        public readonly int tone, age, house;

        public Asked(KitRecipe r, int house) => (role, tone, age, this.house) = (r.role, r.tone, r.variant.age, house);
    }

    public static void Dress(KitRecipe r, HillLooks h, int house)
    {
        var a = new Asked(r, house);
        if (!CityDressParts.Body(r, out var lo, out var hi)) return;
        if (h.openBefore(r.type)) Tallest(r, out lo, out hi);
        if (a.role == BuildingRole.PoorHouse && U(a.house, 1) < 0.45f) Flue(r, h, new Vector3(Mathf.Lerp(lo.x, hi.x, U(a.house, 2) < 0.5f ? 0.22f : 0.78f), hi.y, Mathf.Lerp(lo.z, hi.z, 0.7f)), 1.1f);
        if (a.role == BuildingRole.House && CityDressParts.TopIn(r, lo, hi) < hi.y + TurfOver) Roof(r, h, a, lo, hi);
        if (a.role is BuildingRole.Store or BuildingRole.Shipyard or BuildingRole.Works && hi.y - lo.y > HighFrom || h.longWalled(r.type)) LongWalls(r, h, a, lo, hi);
    }

    static void Tallest(KitRecipe r, out Vector3 lo, out Vector3 hi)
    {
        (lo, hi) = (Vector3.zero, Vector3.zero);
        foreach (var b in r.block)
        {
            b.Bounds(out var a, out var c);
            if (c.y - a.y > hi.y - lo.y) (lo, hi) = (a, c);
        }
    }

    static void Both(KitRecipe r, string look, Vector3 lo, Vector3 hi)
    {
        r.Box(look, lo, hi);
        r.Block(SolidShape.Box, look, lo, hi);
    }

    static void Flue(KitRecipe r, HillLooks h, Vector3 foot, float high)
    {
        r.Begin(KitPart.Wall, h.cap);
        Both(r, h.cap, foot + new Vector3(-0.32f, -0.3f, -0.32f), foot + new Vector3(0.32f, high, 0.32f));
        r.Box(h.cap, foot + new Vector3(-0.4f, high, -0.4f), foot + new Vector3(0.4f, high + 0.12f, 0.4f));
    }

    static void Roof(KitRecipe r, HillLooks h, Asked a, Vector3 lo, Vector3 hi)
    {
        float wide = hi.x - lo.x, deep = hi.z - lo.z, top = hi.y + 0.18f, roll = U(a.house, 3);
        bool left = U(a.house, 4) < 0.5f;
        string white = White(h, a.tone), turf = a.age < 2 ? CityLooks.TussockNew : CityLooks.TussockOld;
        if (roll < 0.36f)
        {
            float w = wide * Mathf.Lerp(0.42f, 0.58f, U(a.house, 6)), high = RoomHigh * Mathf.Lerp(0.9f, 1.15f, U(a.house, 7)), x = left ? lo.x : hi.x - w, z = lo.z + deep * 0.22f;
            r.Begin(KitPart.Wall, white);
            Both(r, white, new Vector3(x, top, z), new Vector3(x + w, top + high, hi.z));
            r.Box(h.cap, new Vector3(x - 0.12f, top + high, z - 0.15f), new Vector3(x + w + 0.12f, top + high + 0.14f, hi.z + 0.1f));
            Both(r, turf, new Vector3(x - 0.08f, top + high + 0.14f, z - 0.1f), new Vector3(x + w + 0.08f, top + high + 0.36f, hi.z + 0.08f));
            r.Box(h.pole, new Vector3(x + w * 0.5f - 0.36f, top + 0.7f, z - 0.05f), new Vector3(x + w * 0.5f + 0.36f, top + 1.55f, z + 0.02f));
            r.Box(h.cap, new Vector3(x + w * 0.5f - 0.5f, top + 0.58f, z - 0.12f), new Vector3(x + w * 0.5f + 0.5f, top + 0.7f, z + 0.02f));
        }
        else if (roll < 0.6f)
        {
            r.Begin(KitPart.Wall, white);
            float mid = Mathf.Lerp(0.35f, 0.65f, U(a.house, 8)) * wide + lo.x, half = wide * 0.24f;
            Both(r, white, new Vector3(lo.x, top - 0.1f, lo.z), new Vector3(hi.x, top + 0.45f, lo.z + 0.4f));
            Both(r, white, new Vector3(mid - half, top + 0.45f, lo.z), new Vector3(mid + half, top + 1.15f, lo.z + 0.4f));
            r.Box(h.cap, new Vector3(mid - half - 0.1f, top + 1.15f, lo.z - 0.08f), new Vector3(mid + half + 0.1f, top + 1.28f, lo.z + 0.48f));
        }
        else if (roll < 0.82f) DryingFrame(r, h, turf, a, lo, hi, top);
        else
        {
            r.Begin(KitPart.Wall, h.cap);
            var at = new Vector3(left ? lo.x + 1.1f : hi.x - 1.1f, top, hi.z - 1f);
            Both(r, h.cap, at + new Vector3(-0.85f, -0.1f, -0.75f), at + new Vector3(0.85f, 1.05f, 0.75f));
            r.Add(SolidShape.Dome, turf, at + new Vector3(0f, 1.3f, 0f), new Vector3(1.95f, 0.55f, 1.75f), Quaternion.identity);
        }
        if (U(a.house, 9) < 0.6f) Flue(r, h, new Vector3(left ? hi.x - 0.7f : lo.x + 0.7f, top, hi.z - 0.7f), Mathf.Lerp(0.8f, 1.5f, U(a.house, 10)));
    }

    static void DryingFrame(KitRecipe r, HillLooks h, string turf, Asked a, Vector3 lo, Vector3 hi, float top)
    {
        float x0 = lo.x + 0.35f, x1 = hi.x - 0.35f, z0 = lo.z + 0.45f, z1 = hi.z - 0.5f, high = 1.9f;
        r.Begin(KitPart.Post, h.pole);
        foreach (float x in new[] { x0, (x0 + x1) * 0.5f, x1 })
            foreach (float z in new[] { z0, z1 }) KitParts.Beam(r, h.pole, new Vector3(x, top - 0.1f, z), new Vector3(x + 0.05f, top + high, z), 0.1f);
        foreach (float z in new[] { z0, z1 }) KitParts.Beam(r, h.pole, new Vector3(x0 - 0.25f, top + high, z), new Vector3(x1 + 0.25f, top + high, z), 0.1f);
        for (int k = 0; k < 5; k++) KitParts.Beam(r, h.pole, new Vector3(Mathf.Lerp(x0, x1, k / 4f), top + high + 0.06f, z0 - 0.2f), new Vector3(Mathf.Lerp(x0, x1, k / 4f), top + high + 0.06f, z1 + 0.2f), 0.07f);
        r.Block(SolidShape.Box, turf, new Vector3(x0, top + high - 0.05f, z0), new Vector3(x1, top + high + 0.2f, z1));
        r.Box(turf, new Vector3(x0 - 0.1f, top + high + 0.08f, z0 - 0.1f), new Vector3(U(a.house, 11) < 0.5f ? x1 + 0.1f : (x0 + x1) * 0.5f, top + high + 0.24f, z1 + 0.1f));
    }

    static void Washing(KitRecipe r, HillLooks h, Vector3 from, Vector3 to, float most, int seed)
    {
        KitParts.Beam(r, h.rope, from, to, 0.03f);
        var way = to - from;
        float length = way.magnitude, at = 0.25f;
        way /= length;
        var turn = Quaternion.LookRotation(new Vector3(way.x, 0f, way.z)) * Quaternion.Euler(0f, 90f, 0f);
        r.Begin(KitPart.Panel, h.cloth);
        for (int k = 0; at < length - 0.8f; k++)
        {
            float wide = Mathf.Lerp(0.45f, 0.95f, U(seed + k, 21)), drop = most * Mathf.Lerp(0.55f, 1f, U(seed + k, 22));
            r.Add(SolidShape.Box, h.cloth, from + way * (at + wide * 0.5f) + Vector3.down * (drop * 0.5f), new Vector3(wide, drop, 0.04f), turn);
            at += wide + Mathf.Lerp(0.12f, 0.6f, U(seed + k, 24));
        }
    }

    static void LongWalls(KitRecipe r, HillLooks h, Asked a, Vector3 lo, Vector3 hi)
    {
        for (int side = h.openBefore(r.type) ? 2 : 0; side < 3; side++)
        {
            bool alongZ = side < 2;
            float from = alongZ ? lo.z : lo.x, run = (alongZ ? hi.z : hi.x) - from, high = hi.y - lo.y;
            if (run < (a.role == BuildingRole.Shop ? ShopFrom : LongFrom)) continue;
            int bays = Mathf.Max(1, Mathf.RoundToInt(run / BayLong));
            Vector3 P(float along, float y, float out_) => side == 0 ? new Vector3(lo.x - out_, y, from + along) : side == 1 ? new Vector3(hi.x + out_, y, from + along) : new Vector3(from + along, y, hi.z + out_);
            void Box(string look, float a0, float a1, float y0, float y1, float o0, float o1, bool afar = false)
            {
                Vector3 p = P(a0, y0, o0), q = P(a1, y1, o1), l = Vector3.Min(p, q), m = Vector3.Max(p, q);
                r.Box(look, l, m);
                if (afar) r.Block(SolidShape.Box, look, l, m);
            }
            for (int k = 0; k <= bays; k++)
            {
                float at = Mathf.Clamp(run * k / bays, ButtressWide * 0.5f, run - ButtressWide * 0.5f), tall = high * Mathf.Lerp(0.62f, 0.8f, U(a.house + side * 31 + k, 31));
                r.Begin(KitPart.Footing, h.cap);
                Box(h.cap, at - ButtressWide * 0.5f, at + ButtressWide * 0.5f, lo.y, lo.y + tall * 0.55f, -0.05f, ButtressOut, true);
                Box(White(h, a.tone), at - ButtressWide * 0.42f, at + ButtressWide * 0.42f, lo.y + tall * 0.55f, lo.y + tall, -0.05f, ButtressOut * 0.6f, true);
                Box(h.cap, at - ButtressWide * 0.5f, at + ButtressWide * 0.5f, lo.y + tall, lo.y + tall + 0.14f, -0.05f, ButtressOut * 0.7f);
            }
            r.Begin(KitPart.Wall, h.cap);
            Box(h.cap, 0f, run, lo.y + high * 0.84f, lo.y + high * 0.84f + 0.2f, -0.02f, 0.14f, true);
            int stair = bays > 2 ? (int)(U(a.house + side, 32) * (bays - 1)) : -1;
            for (int k = 0; k < bays; k++)
            {
                float a0 = run * k / bays + ButtressWide * 0.6f, a1 = run * (k + 1) / bays - ButtressWide * 0.6f, mid = (a0 + a1) * 0.5f, roll = U(a.house + side * 37 + k, 33);
                if (a1 - a0 < 1.2f) continue;
                if (k == stair) Stair(r, h, Box, a0, a1, lo.y);
                else if (roll < 0.35f) Shutters(h, Box, mid, lo.y + high * 0.5f, high > 6f, lo.y);
                else if (roll < 0.65f) Nests(h, Box, a0, a1, lo.y + 1.5f, a.house + k);
                else
                {
                    Shutters(h, Box, mid, lo.y + high * 0.58f, false, lo.y);
                    float y = lo.y + Mathf.Min(2.6f, high * 0.45f);
                    foreach (float at in new[] { a0, a1 }) Box(h.pole, at - 0.05f, at + 0.05f, y - 0.05f, y + 0.05f, -0.02f, 0.45f);
                    Washing(r, h, P(a0, y, 0.38f), P(a1, y, 0.38f), 1.2f, a.house + side * 41 + k);
                }
            }
        }
    }

    delegate void Boxed(string look, float a0, float a1, float y0, float y1, float o0, float o1, bool afar = false);

    static void Shutters(HillLooks h, Boxed box, float mid, float y, bool two, float foot)
    {
        foreach (float at in two ? new[] { y, y - 2.6f } : new[] { y })
        {
            if (at - 0.6f < foot + 0.4f) continue;
            box(h.cap, mid - 0.75f, mid + 0.75f, at + 0.5f, at + 0.72f, -0.02f, 0.12f);
            box(h.cap, mid - 0.7f, mid + 0.7f, at - 0.68f, at - 0.52f, -0.02f, 0.2f);
            box(h.cap, mid - 0.5f, mid + 0.5f, at - 0.52f, at + 0.5f, -0.02f, 0.03f, true);
            box(h.pole, mid - 0.48f, mid - 0.03f, at - 0.5f, at + 0.48f, 0f, 0.09f);
            box(h.pole, mid + 0.52f, mid + 0.98f, at - 0.5f, at + 0.48f, 0f, 0.09f);
        }
    }

    static void Nests(HillLooks h, Boxed box, float a0, float a1, float y, int seed)
    {
        int across = Mathf.Max(2, Mathf.FloorToInt((a1 - a0) / 0.62f));
        for (int row = 0; row < 4; row++)
            for (int k = 0; k < across; k++)
            {
                if (U(seed + row * 17 + k, 41) < 0.18f) continue;
                float at = a0 + (a1 - a0) * (k + (row % 2 == 0 ? 0.35f : 0.65f)) / across, up = y + row * 0.6f;
                box(h.cap, at - 0.24f, at + 0.24f, up, up + 0.08f, -0.02f, 0.24f);
                box(h.cap, at - 0.17f, at + 0.17f, up + 0.08f, up + 0.36f, -0.02f, 0.025f);
            }
    }

    static void Stair(KitRecipe r, HillLooks h, Boxed box, float a0, float a1, float foot)
    {
        int steps = Mathf.Max(4, Mathf.FloorToInt((a1 - a0 - 0.9f) / 0.27f));
        for (int k = 0; k < steps; k++) box(h.cap, a0 + 0.27f * k, a0 + 0.27f * (k + 1) + 0.02f, foot, foot + 0.21f * (k + 1), -0.02f, 0.48f);
        float top = foot + 0.21f * steps, from = a0 + 0.27f * steps;
        box(h.cap, from, a1, foot, top, -0.02f, 0.48f);
        box(h.pole, from + 0.05f, Mathf.Min(a1, from + 0.9f), top, top + 1.95f, -0.02f, 0.05f);
        box(h.cap, from - 0.1f, Mathf.Min(a1, from + 1.05f), top + 1.95f, top + 2.15f, -0.02f, 0.2f);
    }
}
