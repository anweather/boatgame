using UnityEngine;
using static HulkCityHulls;

// What makes the city of lashed hulks read as ships from afar (#1785): masts with their yards, furled or torn sail and stays, a raised stern with its rail and lantern and a bowsprit, put on every hull whose recipe has none (Rigged); and the dead hulls nobody lives in, moored where the water between the walkways was empty (Moored).
public static class HulkCityRigs
{
    const int Salt = 6151;
    public const float MastLeast = 8f, MastMost = 14.5f, CastleHigh = 1.7f;

    public static void Rigged(KitRecipe r, BuildingRole role, int house)
    {
        if (!r.Rides || role is BuildingRole.Sacred or BuildingRole.Street or BuildingRole.Furniture || !Under(r, out var lo, out var hi)) return;
        float long_ = hi.z - lo.z, beam = hi.x - lo.x;
        if (long_ < 6f || beam > 9f || CityDressParts.TopIn(r, lo, hi) > hi.y + 8.5f) return;
        int before = r.near.Count;
        Rig(r, lo, hi, house, CityLooks.BareWarm, Seeded.Unit(house, Salt) < 0.3f ? CityLooks.SailRed : CityLooks.SailPatched, CityLooks.HempCord, long_ > 16f);
        if (long_ > 11f) Castle(r, lo, hi, Seeded.Unit(house, Salt + 1) < 0.5f ? CityLooks.TarBrown : CityLooks.BareWarm, CityLooks.BareGrey);
        for (int i = before; i < r.near.Count; i++)
            if (r.near[i].look is Rope or HulkCityHulls.Canvas) r.near[i] = r.near[i].Looked(r.near[i].look == Rope ? CityLooks.HempCord : CityLooks.SailPatched);
    }

    static bool Under(KitRecipe r, out Vector3 lo, out Vector3 hi)
    {
        (lo, hi) = (Vector3.zero, Vector3.zero);
        float most = 0f;
        foreach (var b in r.block)
        {
            if (b.shape != SolidShape.Box) continue;
            b.Bounds(out var a, out var c);
            if ((c.x - a.x) * (c.z - a.z) <= most) continue;
            (most, lo, hi) = ((c.x - a.x) * (c.z - a.z), a, c);
        }
        return most > 0f;
    }

    static void Rig(KitRecipe r, Vector3 lo, Vector3 hi, int seed, string wood, string sail, string rope, bool two)
    {
        float xc = (lo.x + hi.x) * 0.5f, long_ = hi.z - lo.z, half = (hi.x - lo.x) * 0.5f;
        for (int m = 0; m < (two ? 2 : 1); m++)
        {
            float z = lo.z + long_ * (two ? m == 0 ? 0.4f : 0.7f : 0.56f), high = Mathf.Lerp(MastLeast, MastMost, Seeded.Unit(seed, Salt + 2, m)) * (m == 1 ? 0.8f : 1f) * Mathf.Clamp(long_ / 16f, 0.75f, 1f);
            bool broken = Seeded.Unit(seed, Salt + 3, m) < 0.18f;
            if (broken) high *= 0.5f;
            var head = new Vector3(xc, hi.y + high, z);
            KitParts.Post(r, wood, new Vector3(xc, lo.y + 0.4f, z), hi.y - lo.y - 0.4f + high, 0.36f);
            foreach (float s in new[] { -1f, 1f })
                foreach (float along in new[] { -0.7f, 0.7f })
                    KitParts.Beam(r, rope, head - new Vector3(0f, 0.4f, 0f), new Vector3(xc + s * half * 0.85f, hi.y + 0.1f, z + along), 0.045f, false);
            if (m == 0) KitParts.Beam(r, rope, head - new Vector3(0f, 0.3f, 0f), new Vector3(xc, hi.y + 0.4f, hi.z - 0.4f), 0.05f, false);
            if (broken) continue;
            float yard = Mathf.Min(7.5f, 2.4f + high * 0.45f), at = hi.y + high * 0.84f, lean = (Seeded.Unit(seed, Salt + 4, m) - 0.5f) * 0.9f;
            Vector3 left = new(xc - yard * 0.5f, at - lean, z + 0.22f), right = new(xc + yard * 0.5f, at + lean, z + 0.22f);
            KitParts.Beam(r, wood, left, right, 0.17f, false);
            if (Seeded.Unit(seed, Salt + 5, m) < 0.6f) Hung(r, sail, left, right, high * 0.46f, seed + m);
            else KitParts.Beam(r, sail, left * 0.93f + right * 0.07f + Vector3.down * 0.2f, right * 0.93f + left * 0.07f + Vector3.down * 0.2f, 0.34f, false);
        }
    }

    static void Hung(KitRecipe r, string sail, Vector3 left, Vector3 right, float drop, int seed)
    {
        const int cloths = 4;
        r.Begin(KitPart.Panel, sail);
        for (int i = 0; i < cloths; i++)
        {
            var top = Vector3.Lerp(left, right, (i + 0.5f) / cloths);
            float down = drop * (0.62f + 0.38f * Seeded.Unit(seed, Salt + 6, i)), wide = (right.x - left.x) / cloths;
            r.Add(SolidShape.Box, sail, top + new Vector3(0f, -down * 0.5f - 0.1f, 0.06f + 0.05f * (i % 2)), new Vector3(wide + 0.03f, down, 0.03f), Quaternion.identity);
        }
    }

    static void Castle(KitRecipe r, Vector3 lo, Vector3 hi, string wall, string deck)
    {
        float xc = (lo.x + hi.x) * 0.5f, half = (hi.x - lo.x) * 0.32f, z1 = hi.z - 0.9f, z0 = z1 - Mathf.Min(3.6f, (hi.z - lo.z) * 0.17f), top = hi.y + CastleHigh;
        r.Begin(KitPart.Plank, wall);
        r.Add(SolidShape.Box, wall, new Vector3(xc, hi.y + CastleHigh * 0.5f - 0.2f, (z0 + z1) * 0.5f), new Vector3(half * 2f, CastleHigh + 0.4f, z1 - z0), Quaternion.identity);
        r.Add(SolidShape.Box, wall, new Vector3(xc, hi.y + CastleHigh * 0.62f, z1 + 0.35f), new Vector3(half * 1.7f, CastleHigh * 0.9f, 0.9f), Quaternion.Euler(-14f, 0f, 0f));
        r.Begin(KitPart.Decking, deck);
        r.Box(deck, new Vector3(xc - half - 0.12f, top, z0 - 0.15f), new Vector3(xc + half + 0.12f, top + 0.09f, z1 + 0.75f));
        foreach (float s in new[] { -1f, 1f })
        {
            KitParts.Beam(r, deck, new Vector3(xc + s * half, top + 0.85f, z0), new Vector3(xc + s * half, top + 1.05f, z1 + 0.7f), 0.09f, false);
            foreach (float z in new[] { z0 + 0.05f, (z0 + z1) * 0.5f, z1 + 0.65f }) KitParts.Post(r, deck, new Vector3(xc + s * half, top, z), 1f, 0.09f);
        }
        KitParts.Beam(r, deck, new Vector3(xc - half, top + 1.05f, z1 + 0.7f), new Vector3(xc + half, top + 1.05f, z1 + 0.7f), 0.09f, false);
        KitParts.Post(r, deck, new Vector3(xc, top, z1 + 0.68f), 1.7f, 0.1f);
        Lantern(r, new Vector3(xc, top + 1.75f, z1 + 0.72f));
        r.Block(SolidShape.Box, wall, new Vector3(xc - half, hi.y, z0), new Vector3(xc + half, top, z1 + 0.5f));
    }

    static readonly int[] stations = { 0, 1, 3, 5, 7, 8 };

    static float Light(KitRecipe r, KitHullLines h, float xc, float z0, int seed)
    {
        const int rows = 2;
        string upper = Seeded.Unit(seed, Salt + 9) < 0.5f ? Worn : Tar;
        r.Begin(KitPart.Plank, Tar);
        for (int i = 0; i + 1 < stations.Length; i++)
        {
            int a = stations[i], b = stations[i + 1];
            for (int k = 0; k < rows; k++)
            {
                float f = (k + 0.5f) / rows, high = (h.Top(a) - h.Bottom(a)) / rows + 0.03f;
                Vector3 At(int s, int side) => new(xc + side * h.HalfWidth(s) * (0.55f + 0.45f * f), h.depth + h.Bottom(s) + (h.Top(s) - h.Bottom(s)) * f, z0 + h.Z(s));
                foreach (int side in new[] { -1, 1 }) Plank(r, k == 0 ? Tar : upper, At(a, side), At(b, side), high);
            }
        }
        float deck = h.depth * 0.8f;
        r.Begin(KitPart.Decking, Worn);
        for (int i = 1; i + 2 < stations.Length; i++)
        {
            float half = Mathf.Min(h.HalfWidth(stations[i]), h.HalfWidth(stations[i + 1])) - 0.05f;
            r.Box(Worn, new Vector3(xc - half, deck - 0.06f, z0 + h.Z(stations[i])), new Vector3(xc + half, deck, z0 + h.Z(stations[i + 1])));
        }
        return deck;
    }

    public static KitRecipe Moored(int seed)
    {
        bool long_ = Seeded.Unit(seed, Salt + 7) < 0.7f;
        var h = long_ ? Longship : MotorCanoe;
        var r = new KitRecipe(HulkKit.Id, "moored hull", BuildingRole.Street, true, h.beam + 0.3f, h.length + 0.4f, seed);
        float xc = r.frontage * 0.5f, zs = 0.2f, deck = Light(r, h, xc, zs, seed);
        r.waterline = h.depth * (long_ ? 0.42f : 0.36f);
        Vector3 lo = new(xc - h.beam * 0.5f, 0f, zs), hi = new(xc + h.beam * 0.5f, deck, zs + h.length);
        r.Block(SolidShape.Box, Tar, lo, hi);
        if (long_ && Seeded.Unit(seed, Salt + 8) < 0.75f) Rig(r, lo, hi, seed, Worn, HulkCityHulls.Canvas, Rope, false);
        else if (long_)
        {
            KitParts.Pitch(r, HulkCityHulls.Canvas, new Vector3(xc, deck + 0.7f, zs + h.length * 0.5f), h.beam * 0.95f, h.length * 0.4f, 1.1f, false);
            KitParts.Beam(r, Worn, new Vector3(xc, deck + 1.7f, zs + h.length * 0.28f), new Vector3(xc, deck + 1.7f, zs + h.length * 0.72f), 0.12f);
        }
        return r;
    }
}
