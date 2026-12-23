using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The kinds of building the stilt quarter needs to work as a town (docs/design/studies/city-from-ground/quarters/stilt/town/kinds.md), beside StiltQuarterKit and of the same parts (StiltParts): the rain house (a nipa roof turned over like an open hand, its water run down into a staved cistern with spouts and a bench round it), the smokehouse (blind mud walls, a louvred ridge), the bark tannery (vats under a long roof on poles and tall racks of red cloth behind), the canoe yard (a hull on its cradle under a high roof like a hull turned over, open to the water at its back), the watch (a hut on four raking legs with a stair, a shell bell and a beacon) and the long house (three gables over one verandah, the works' crews' home). The front, z = 0, is the side on the boardwalk; y = 0 is the building's own floor, h.floor over the sea at high water.
public static class StiltTownKit
{
    public const string RainHouse = "rain house", Smokehouse = "smokehouse", Tannery = "bark tannery", Yard = "canoe yard", Watch = "watch", LongHouse = "stilt long house";
    public static readonly string[] Kinds = { RainHouse, Smokehouse, Tannery, Yard, Watch, LongHouse };
    public const float WatchUp = 7.6f, Head = 2.02f;

    const string Mangrove = StiltParts.Mangrove, Black = StiltParts.Black, Nipa = StiltParts.Nipa, Mud = StiltParts.Mud, Shell = StiltParts.Shell, Tannin = StiltParts.Tannin, Wax = StiltParts.Wax, Mat = StiltParts.Mat, Grey = StiltParts.GreyPole, Pale = StiltParts.Pale;

    static float U(int seed, int k, int salt) => StiltParts.U(seed, k, salt);

    public static KitRecipe Make(SettlementBuilding h, Func<Vector2, float> below = null)
    {
        var r = new KitRecipe(StiltQuarterKit.Id, h.kit, h.kit == LongHouse ? BuildingRole.PoorHouse : BuildingRole.Works, h.kit is not (Smokehouse or LongHouse), h.wide, h.deep, h.seed) { floor = 0f };
        float sea = -h.floor;
        below ??= _ => sea - 0.6f;
        switch (h.kit)
        {
            case RainHouse: RainOf(r, h, below, sea); break;
            case Smokehouse: SmokeOf(r, h, below, sea); break;
            case Tannery: TanneryOf(r, h, below, sea); break;
            case Yard: YardOf(r, h, below, sea); break;
            case Watch: WatchOf(r, h, below, sea); break;
            case LongHouse: LongOf(r, h, below, sea); break;
            default: throw new ArgumentException($"the stilt town has no kind {h.kit}: one of {string.Join(", ", Kinds)}");
        }
        return r;
    }

    static void Entered(KitRecipe r, float door, float wide, float high, float face, Vector3 lo, Vector3 hi, bool walled)
    {
        r.Door(door, wide, high, face, 0f);
        r.Threshold(new Vector3(door - wide * 0.5f + 0.06f, 0f, face), new Vector3(door + wide * 0.5f - 0.06f, high - 0.08f, lo.z + 0.05f), face);
        r.Room(lo, hi, walled);
    }

    public static void Cup(KitRecipe r, Vector3 neck, float rim, float reach, int petals, int seed, float narrow = 0.42f)
    {
        float rise = rim - neck.y;
        Vector3 On(float v, float a) => new Vector3(neck.x, neck.y, neck.z) + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * (Mathf.Lerp(narrow, reach, v) * (1f + 0.07f * v * v * Mathf.Cos(a * petals * 0.5f))) + Vector3.up * (rise * (0.72f * v + 0.28f * v * v + 0.16f * v * v * v * Mathf.Cos(a * petals * 0.5f)));
        r.Begin(KitPart.ShingleRoof, Nipa);
        float slope = Vector3.Distance(On(0f, 0f), On(1f, 0f));
        int rows = Mathf.Max(3, Mathf.RoundToInt(slope / 0.5f)), k = 0;
        for (int c = 0; c < rows; c++)
        {
            float v0 = (float)c / rows, v1 = Mathf.Min(1.02f, (c + 1.35f) / rows);
            int n = Mathf.Max(petals, Mathf.RoundToInt(2f * Mathf.PI * Mathf.Lerp(narrow, reach, v1) / 0.8f));
            for (int i = 0; i < n; i++, k++)
            {
                float turn = (c % 2) * Mathf.PI / n, a0 = turn + 2f * Mathf.PI * i / n, a1 = turn + 2f * Mathf.PI * (i + 1f) / n;
                var along = (On(v1, a1) - On(v1, a0)) * 1.04f;
                StiltParts.Leafed(r, StiltParts.Thatched(seed, i * 0.7f, c * 0.3f, k, 0.3f), (On(v0, a0) + On(v0, a1)) * 0.5f, (On(v1, a0) + On(v1, a1)) * 0.5f, along, seed, k);
            }
        }
        r.Begin(KitPart.Beam, Mangrove);
        for (int i = 0; i < petals; i++)
        {
            float a = 2f * Mathf.PI * i / petals, b = 2f * Mathf.PI * (i + 1f) / petals;
            for (int m = 0; m < 4; m++) StiltParts.Bar(r, Mangrove, On(m / 4f, a) + Vector3.down * 0.13f, On((m + 1f) / 4f + (m == 3 ? 0.06f : 0f), a) + Vector3.down * 0.13f, 0.11f);
            foreach (float v in new[] { 0.55f, 0.985f }) StiltParts.Bar(r, Mangrove, On(v, a) + Vector3.down * 0.17f, On(v, b) + Vector3.down * 0.17f, v > 0.9f ? 0.13f : 0.09f);
            r.Add(SolidShape.Round, Shell, On(1.05f, a) + Vector3.down * 0.13f, new Vector3(0.2f, 0.12f, 0.2f), Quaternion.identity);
        }
    }

    public static void Cistern(KitRecipe r, Vector3 foot, float wide, float high, int spouts, int seed, float first = 0f)
    {
        r.Begin(KitPart.Tub, Black);
        int staves = Mathf.RoundToInt(Mathf.PI * wide / 0.3f);
        for (int k = 0; k < staves; k++)
        {
            float a = 2f * Mathf.PI * k / staves;
            var way = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
            r.Add(SolidShape.Box, U(seed, k, 7201) < 0.3f ? Mangrove : U(seed, k, 7201) < 0.42f ? Grey : Black, foot + way * (wide * 0.5f) + Vector3.up * (high * 0.5f), new Vector3(0.09f, high, Mathf.PI * wide / staves * 1.03f), Quaternion.Euler(0f, -a * Mathf.Rad2Deg, 0f));
        }
        r.Add(SolidShape.Smooth, Black, foot + Vector3.up * (high * 0.94f), new Vector3(wide * 0.98f, 0.08f, wide * 0.98f), Quaternion.identity);
        foreach (float y in new[] { 0.14f, 0.5f, 0.86f }) r.Add(SolidShape.Smooth, y == 0.5f ? Shell : CityLooks.Rope, foot + Vector3.up * (high * y), new Vector3(wide * 1.09f, y == 0.5f ? 0.16f : 0.09f, wide * 1.09f), Quaternion.identity);
        for (int k = 0; k < spouts; k++)
        {
            float a = first + 2f * Mathf.PI * k / spouts;
            var way = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
            var from = foot + way * (wide * 0.5f) + Vector3.up * (high * 0.36f);
            StiltParts.Bar(r, Pale, from, from + way * 0.42f + Vector3.down * 0.04f, 0.09f);
            r.Add(SolidShape.Round, Wax, from + way * 0.43f + Vector3.down * 0.04f, new Vector3(0.12f, 0.1f, 0.12f), Quaternion.Euler(0f, 0f, 90f));
        }
    }

    static void RainOf(KitRecipe r, SettlementBuilding h, Func<Vector2, float> below, float sea)
    {
        int seed = h.seed;
        float w = h.wide, d = h.deep, mid = w * 0.5f, cz = d * 0.5f + 0.3f, tank = 2.7f, deep = 1.95f;
        StiltParts.Under(r, 0.1f, 0.1f, w - 0.1f, d - 0.1f, 0f, below, sea, seed, 2.2f, 0.26f, false, 0.4f);
        StiltParts.Deck(r, 0f, 0f, w, d, 0f, true, seed, 0.34f);
        var c = new Vector3(mid, 0f, cz);
        Cistern(r, c, tank, deep, 6, seed, Mathf.PI / 6f);
        Cup(r, c + Vector3.up * 2.5f, h.eaves, 5.3f, 16, seed);
        r.Add(SolidShape.Round, Black, c + Vector3.up * 2.2f, new Vector3(0.5f, 0.75f, 0.5f), Quaternion.identity);
        r.Begin(KitPart.Post, Mangrove);
        for (int k = 0; k < 8; k++)
        {
            float a = (45f * k + 22.5f) * Mathf.Deg2Rad;
            var way = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
            StiltParts.Bar(r, Mangrove, c + way * 1.62f, c + way * 3.7f + Vector3.up * 4.05f, 0.19f);
            StiltParts.Bar(r, Mangrove, c + way * 2.3f + Vector3.up * 1.4f, c + way * 1.35f + Vector3.up * 2.9f, 0.09f);
            r.Add(SolidShape.Round, Shell, c + way * 1.85f + Vector3.up * 0.45f, new Vector3(0.27f, 0.12f, 0.27f), Quaternion.identity);
        }
        for (int k = 0; k < 6; k++)
        {
            float a = Mathf.PI / 6f + Mathf.PI * k / 3f;
            var way = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
            var p = c + way * 2.02f;
            r.Begin(KitPart.Tub, Black);
            r.Add(SolidShape.Smooth, Black, p + Vector3.up * 0.09f, new Vector3(0.7f, 0.18f, 0.7f), Quaternion.identity);
            if (k % 3 != 1) StiltParts.Jar(r, p + Vector3.up * 0.18f, 0.46f, 0.6f, k % 2 == 0 ? CityLooks.OldPlank : Wax, Black, seed + k);
        }
        foreach (var (a0, a1) in new[] { (35f, 75f), (105f, 145f), (152f, 176f), (4f, 28f) })
            for (int j = 0; j < 3; j++)
            {
                float a = Mathf.Lerp(a0, a1, j / 3f) * Mathf.Deg2Rad, b = Mathf.Lerp(a0, a1, (j + 1f) / 3f) * Mathf.Deg2Rad;
                Vector3 p = c + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * 3.65f, q = c + new Vector3(Mathf.Cos(b), 0f, Mathf.Sin(b)) * 3.65f;
                r.Begin(KitPart.Plank, Pale);
                StiltParts.Slat(r, Pale, p + Vector3.up * 0.45f, q + Vector3.up * 0.45f, 0.46f, 0.08f, Vector3.up);
                r.Add(SolidShape.Round, Mangrove, (p + q) * 0.5f + Vector3.up * 0.21f, new Vector3(0.24f, 0.42f, 0.24f), Quaternion.identity);
            }
        for (int k = 0; k < 4; k++)
        {
            float a = (90f * k + 45f) * Mathf.Deg2Rad;
            StiltParts.Lamp(r, c + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * 3.1f + Vector3.up * 3.6f, 1f, seed + k);
        }
        foreach (var (x0, z0, x1, z1) in new[] { (0.15f, 1.6f, 0.15f, d - 0.4f), (w - 0.15f, 1.6f, w - 0.15f, d - 0.4f), (0.4f, d - 0.12f, mid - 1f, d - 0.12f), (mid + 1f, d - 0.12f, w - 0.4f, d - 0.12f) })
            StiltParts.Rail(r, new Vector3(x0, 0f, z0), new Vector3(x1, 0f, z1), 0.9f, seed);
        foreach (var (x, z) in new[] { (0.9f, 1.2f), (w - 0.8f, 1.1f), (w - 1.5f, 0.85f) }) StiltParts.Jar(r, new Vector3(x, 0f, z), 0.5f, 0.72f, x < 2f ? Wax : CityLooks.OldPlank, Black, seed + (int)(x * 9f));
        Entered(r, mid, 2.4f, 2.2f, 0f, new Vector3(mid - 1.1f, 0f, 0.35f), new Vector3(mid + 1.1f, 2.2f, 1.5f), false);
        r.Block(SolidShape.Round, Black, new Vector3(mid - 1.3f, 0f, cz - 1.3f), new Vector3(mid + 1.3f, 2.4f, cz + 1.3f));
        r.Block(SolidShape.Round, Nipa, new Vector3(mid - 4.6f, h.eaves - 1.1f, cz - 4.6f), new Vector3(mid + 4.6f, h.eaves - 0.2f, cz + 4.6f));
    }

    static void SmokeOf(KitRecipe r, SettlementBuilding h, Func<Vector2, float> below, float sea)
    {
        int seed = h.seed;
        float w = h.wide, d = h.deep, mid = w * 0.5f, zf = 1.7f, x0 = 0.4f, x1 = w - 0.4f, zb = d - 0.45f, top = h.eaves, door = w * 0.62f;
        StiltParts.Under(r, 0.05f, 0.05f, w - 0.05f, d - 0.05f, 0f, below, sea, seed, 2f, 0.3f, true, 0.1f);
        StiltParts.Deck(r, 0f, 0f, w, d, 0f, true, seed, 0.12f);
        var entry = new StiltParts.Hole(door, 0f, 1.1f, Head);
        StiltParts.Daubed(r, true, x0, x1, zf, -1, 0f, top, Mud, 0f, new List<StiltParts.Hole> { entry, new(x0 + 1.1f, 0.18f, 0.9f, 0.55f) }, seed);
        StiltParts.Framed(r, true, zf, -1, entry, false, 0f, seed);
        for (int s = 0; s < 2; s++) StiltParts.Daubed(r, false, zf, zb, s == 0 ? x0 : x1, s == 0 ? -1 : 1, 0f, top, Mud, 0f, new List<StiltParts.Hole> { new(zf + 1.6f, 0.2f, 0.7f, 0.4f), new(zb - 1.6f, 0.2f, 0.7f, 0.4f) }, seed + 2 + s);
        StiltParts.Daubed(r, true, x0, x1, zb, 1, 0f, top, Mud, 0f, Array.Empty<StiltParts.Hole>(), seed + 5);
        foreach (float x in new[] { x0, x1 })
            for (int k = 0; k < 4; k++) KitParts.Post(r, Mangrove, new Vector3(x, 0f, Mathf.Lerp(zf, zb, k / 3f)), top, 0.2f);
        var f = new StiltParts.Roof(true, x0, x1, 0.25f, zb, top, h.rise, 0.6f, 0.35f, 0.5f, 0.18f, 0.7f, 0.5f);
        StiltParts.Gabled(r, f, seed, 0.95f, false);
        StiltParts.Gable(r, f, zf - 0.02f, top, seed, true, CityLooks.Smoked, false);
        StiltParts.Gable(r, f, zb + 0.02f, top, seed + 1, true, CityLooks.Smoked, false);
        float ridge = f.High(0.86f, 0.5f), l0 = zf + 0.7f, l1 = zb - 0.7f;
        r.Begin(KitPart.Panel, Grey);
        foreach (float s in new[] { -1f, 1f })
        {
            for (int k = 0; k < 4; k++) StiltParts.Slat(r, k % 2 == 0 ? Black : Grey, new Vector3(mid + s * 0.62f, ridge + 0.15f + 0.24f * k, l0), new Vector3(mid + s * 0.62f, ridge + 0.15f + 0.24f * k, l1), 0.2f, 0.05f, new Vector3(s, 0.8f, 0f).normalized);
            for (int k = 0; k < 5; k++) KitParts.Post(r, Mangrove, new Vector3(mid + s * 0.55f, ridge - 0.5f, Mathf.Lerp(l0, l1, k / 4f)), 1.6f, 0.1f);
        }
        var cap = new StiltParts.Roof(true, mid - 0.6f, mid + 0.6f, l0, l1, ridge + 1.1f, 0.75f, 0.5f, 0.35f, 0.35f, 0.3f, 0.6f, 0.6f);
        StiltParts.Gabled(r, cap, seed + 3, 0.8f, true, 0.4f, 1.2f);
        foreach (float x in new[] { 0.2f, w - 0.2f }) KitParts.Post(r, Grey, new Vector3(x, 0f, 0.2f), top, 0.15f);
        r.Begin(KitPart.Beam, Mangrove);
        StiltParts.Bar(r, Mangrove, new Vector3(0f, top, 0.2f), new Vector3(w, top, 0.2f), 0.14f);
        StiltParts.Bar(r, Mangrove, new Vector3(0.2f, top - 0.3f, 0.75f), new Vector3(w - 0.2f, top - 0.3f, 0.75f), 0.07f);
        for (int k = 0; k < 15; k++)
        {
            float x = 0.45f + (w - 0.9f) * k / 14f;
            if (Mathf.Abs(x - door) > 0.75f) StiltParts.Fish(r, new Vector3(x, top - 0.32f, 0.75f), 0.4f + 0.2f * U(seed, k, 7211), 80f * U(seed, k, 7213), k % 4 == 0 ? CityLooks.Stockfish : CityLooks.Smoked);
        }
        for (int k = 0; k < 12; k++) r.Add(SolidShape.Round, k % 3 == 0 ? Mangrove : Black, new Vector3(0.5f + 0.16f * (k % 5) + 0.08f * (k / 5), 0.1f + 0.15f * (k / 5), 1.05f), new Vector3(0.15f, 0.95f, 0.15f), Quaternion.Euler(90f, 5f * (U(seed, k, 7215) - 0.5f), 0f));
        StiltParts.Basket(r, new Vector3(w - 0.65f, 0f, 1f), 0.75f, 0.45f, CityLooks.Smoked, seed);
        r.Glow(SolidShape.Box, CityLooks.Glow, new Vector3(x0 + 1.1f, 0.45f, zf + 0.12f), new Vector3(0.9f, 0.5f, 0.02f), Quaternion.identity);
        StiltParts.Lamp(r, new Vector3(door - 0.95f, top, 0.3f), 0.42f, seed);
        r.Within = true;
        r.Box(CityLooks.OldPlank, new Vector3(x0 + 0.07f, 0f, zf + 0.07f), new Vector3(x1 - 0.07f, 0.015f, zb - 0.07f));
        r.Within = false;
        float body = KitRecipe.Body + 0.12f;
        Entered(r, door, 1.1f, Head, zf - 0.07f, new Vector3(x0 + body, 0f, zf + 0.12f + body), new Vector3(x1 - body, Head, zb - body), true);
        TimberParts.Hang(r, Black, door, zf + 0.08f + TimberParts.LeafThick, 1.1f, Head, 0f, zf - 0.07f, 1, false);
        r.Block(SolidShape.Box, Mud, new Vector3(x0, 0f, zf), new Vector3(x1, top, zb));
        r.Block(SolidShape.Prism, Nipa, new Vector3(-0.2f, top - 0.4f, 0f), new Vector3(w + 0.2f, top + h.rise, d));
    }

    static void TanneryOf(KitRecipe r, SettlementBuilding h, Func<Vector2, float> below, float sea)
    {
        int seed = h.seed;
        float w = h.wide, d = h.deep, mid = w * 0.5f, zr = 7.8f, top = h.eaves, x0 = 0.4f, x1 = w - 0.4f;
        StiltParts.Under(r, 0.05f, 0.05f, w - 0.05f, d - 0.05f, 0f, below, sea, seed, 2.4f, 0.26f, false, 0.2f);
        StiltParts.Deck(r, 0f, 0f, w, d, 0f, true, seed, 0.2f);
        foreach (float x in new[] { x0, x1 })
            for (int k = 0; k < 4; k++)
            {
                float z = Mathf.Lerp(0.5f, zr, k / 3f);
                KitParts.Post(r, Mangrove, new Vector3(x, 0f, z), top, 0.22f);
                StiltParts.Bar(r, Mangrove, new Vector3(x, top - 0.8f, z), new Vector3(x + (x < mid ? 0.7f : -0.7f), top, z), 0.1f);
            }
        r.Begin(KitPart.Beam, Mangrove);
        foreach (float x in new[] { x0, x1 }) StiltParts.Bar(r, Mangrove, new Vector3(x, top, 0f), new Vector3(x, top, zr + 0.4f), 0.19f);
        for (int k = 0; k < 4; k++) StiltParts.Bar(r, Mangrove, new Vector3(0f, top + 0.02f, Mathf.Lerp(0.5f, zr, k / 3f)), new Vector3(w, top + 0.02f, Mathf.Lerp(0.5f, zr, k / 3f)), 0.17f);
        var f = new StiltParts.Roof(true, x0, x1, 0.5f, zr, top, h.rise, 0.75f, 0.7f, 0.6f, 0.3f, 1.4f, 0.8f);
        StiltParts.Gabled(r, f, seed, 0.55f);
        StiltParts.Gable(r, f, zr - 0.1f, top, seed, true);
        for (int k = 0; k < 7; k++)
        {
            float x = mid + (k - 3) * 0.8f, high = f.HalfAt(top + 0.5f, f.TAt(0.5f));
            if (Mathf.Abs(x - mid) + 0.4f < high) StiltParts.Slat(r, k % 3 == 1 ? CityLooks.Madder : Tannin, new Vector3(x, top + 0.45f + 1.1f * (1f - Mathf.Abs(k - 3) / 3.6f), 0.42f), new Vector3(x, top - 0.15f, 0.36f), 0.72f, 0.03f, Vector3.back);
        }
        for (int s = 0; s < 2; s++)
            for (int k = 0; k < 3; k++)
            {
                var p = new Vector3(s == 0 ? 1.75f : w - 1.75f, 0f, 1.9f + 2.2f * k);
                float wide = 1.75f + 0.2f * U(seed, k + s * 3, 7221);
                r.Begin(KitPart.Tub, Black);
                int staves = 18;
                for (int j = 0; j < staves; j++)
                {
                    float a = 2f * Mathf.PI * j / staves;
                    r.Add(SolidShape.Box, U(seed + k + s * 7, j, 7223) < 0.35f ? Mangrove : Black, p + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * (wide * 0.5f) + Vector3.up * 0.42f, new Vector3(0.08f, 0.84f, Mathf.PI * wide / staves * 1.04f), Quaternion.Euler(0f, -a * Mathf.Rad2Deg, 0f));
                }
                r.Add(SolidShape.Smooth, (k + s) % 2 == 0 ? Tannin : CityLooks.Madder, p + Vector3.up * 0.66f, new Vector3(wide * 0.95f, 0.06f, wide * 0.95f), Quaternion.identity);
                r.Add(SolidShape.Smooth, CityLooks.Rope, p + Vector3.up * 0.3f, new Vector3(wide * 1.1f, 0.08f, wide * 1.1f), Quaternion.identity);
                if (k != 1) StiltParts.Bar(r, Grey, p + new Vector3(0.2f, 0.5f, -0.3f), p + new Vector3(-0.5f, 1.9f, 0.5f), 0.07f);
                else
                {
                    StiltParts.Bar(r, Grey, p + new Vector3(0f, 1.55f, -1.1f), p + new Vector3(0f, 1.55f, 1.1f), 0.08f);
                    foreach (float e in new[] { -1.1f, 1.1f }) KitParts.Post(r, Grey, p + new Vector3(0f, 0f, e), 1.6f, 0.1f);
                    StiltParts.Hung(r, p + new Vector3(0f, 1.53f, -0.75f), p + new Vector3(0f, 1.53f, 0.7f), 0.85f, Tannin, seed + s, 0.02f, 3);
                }
            }
        for (int k = 0; k < 11; k++)
        {
            int row = k < 5 ? 0 : k < 9 ? 1 : 2;
            r.Add(SolidShape.Round, k % 3 == 1 ? Mangrove : Tannin, new Vector3(0.85f + 0.36f * (k - (row == 0 ? 0 : row == 1 ? 4.5f : 8f)), 0.18f + 0.31f * row, 0.72f), new Vector3(0.35f, 1.0f, 0.35f), Quaternion.Euler(90f, 0f, 0f));
        }
        for (int j = 0; j < 3; j++)
        {
            float z = zr + 1.1f + 1.75f * j, high = 4.6f - 0.35f * j;
            foreach (float x in new[] { 0.35f, mid - 1.15f, mid + 1.15f, w - 0.35f })
            {
                KitParts.Post(r, Grey, new Vector3(x, 0f, z), high, 0.15f);
                r.Add(SolidShape.Cone, Shell, new Vector3(x, high + 0.12f, z), new Vector3(0.2f, 0.26f, 0.2f), Quaternion.identity);
            }
            foreach (var (a, b, n) in new[] { (0.35f, mid - 1.15f, 0), (mid + 1.15f, w - 0.35f, 1) })
            {
                r.Begin(KitPart.Beam, Grey);
                StiltParts.Bar(r, Grey, new Vector3(a - 0.2f, high - 0.12f, z), new Vector3(b + 0.2f, high - 0.12f, z), 0.1f);
                for (int k = 0; k < 2; k++)
                {
                    float l = (b - a) / 2f;
                    StiltParts.Hung(r, new Vector3(a + l * k + 0.12f, high - 0.15f, z), new Vector3(a + l * (k + 1f) - 0.08f, high - 0.15f, z), high - 1.2f - 0.7f * U(seed + j, k + n * 2, 7225), (j + k + n) % 3 == 0 ? CityLooks.Madder : (j * 2 + k + n) % 5 == 4 ? CityLooks.OldLimewash : Tannin, seed + j * 7 + k + n * 3, 0.03f, 4);
                }
            }
        }
        StiltParts.Lamp(r, new Vector3(mid - 1.4f, top, 0.5f), 0.55f, seed);
        StiltParts.Lamp(r, new Vector3(mid, top, zr), 0.6f, seed + 1);
        Entered(r, mid, 2.2f, 2.3f, 0f, new Vector3(mid - 0.75f, 0f, 0.5f), new Vector3(mid + 0.75f, 2.2f, zr - 0.3f), false);
        r.Block(SolidShape.Prism, Nipa, new Vector3(-0.3f, top - 0.3f, 0f), new Vector3(w + 0.3f, top + h.rise, zr + 0.6f));
        r.Block(SolidShape.Box, Tannin, new Vector3(0.4f, 1f, zr + 1f), new Vector3(w - 0.4f, 4f, d - 0.6f));
    }

    static void YardOf(KitRecipe r, SettlementBuilding h, Func<Vector2, float> below, float sea)
    {
        int seed = h.seed;
        float w = h.wide, d = h.deep, mid = w * 0.5f, stage = 4.4f, side = 1.55f, top = h.eaves, bed = -0.95f;
        StiltParts.Under(r, 0.05f, 0.05f, w - 0.05f, stage, 0f, below, sea, seed, 2.3f, 0.28f, false, 0.35f);
        StiltParts.Deck(r, 0f, 0f, w, stage, 0f, true, seed, 0.3f);
        foreach (float x in new[] { 0f, w - side })
        {
            StiltParts.Under(r, x + 0.05f, stage + 0.4f, x + side - 0.05f, d - 0.05f, 0f, below, sea, seed + (int)x, 2.6f, 0.24f, false, 0.35f);
            StiltParts.Deck(r, x, stage, x + side, d, 0f, true, seed + 1 + (int)x, 0.3f);
        }
        const int bays = 5;
        r.Begin(KitPart.Post, Mangrove);
        for (int k = 0; k <= bays; k++)
        {
            float z = Mathf.Lerp(1.7f, d - 0.6f, (float)k / bays);
            foreach (float s in new[] { -1f, 1f })
            {
                float x = mid + s * (w * 0.5f - 0.35f);
                StiltParts.Bar(r, Mangrove, new Vector3(x, 0f, z), new Vector3(x - s * 0.35f, top, z), 0.27f);
                StiltParts.Bar(r, Mangrove, new Vector3(x - s * 0.2f, top - 1.5f, z), new Vector3(mid + s * 2.6f, top + 0.6f, z), 0.14f);
                r.Add(SolidShape.Round, Shell, new Vector3(x - s * 0.1f, 1.5f, z), new Vector3(0.36f, 0.14f, 0.36f), Quaternion.identity);
            }
            StiltParts.Bar(r, Mangrove, new Vector3(0.5f, top + 0.62f, z), new Vector3(w - 0.5f, top + 0.62f, z), 0.18f);
        }
        foreach (float s in new[] { -1f, 1f }) StiltParts.Bar(r, Mangrove, new Vector3(mid + s * (w * 0.5f - 0.7f), top, 1.2f), new Vector3(mid + s * (w * 0.5f - 0.7f), top, d - 0.2f), 0.24f);
        var f = new StiltParts.Roof(true, 0.7f, w - 0.7f, 1.7f, d - 0.6f, top, h.rise, 0.95f, 1.1f, 1.1f, 0.42f, 2f, 2f);
        StiltParts.Gabled(r, f, seed, 0.38f, true, 0.52f, 1.7f);
        StiltParts.Gable(r, f, 1.72f, top + h.rise * 0.45f, seed, false);

        float len = 13.4f, cz = 12f;
        r.Begin(KitPart.Beam, Black);
        foreach (float s in new[] { -1.05f, 1.05f }) StiltParts.Slat(r, Black, new Vector3(mid + s, bed - 0.05f, stage + 0.3f), new Vector3(mid + s, bed - 1.0f, d + 4.4f), 0.34f, 0.3f, Vector3.up);
        for (int k = 0; k < 7; k++)
        {
            float z = stage + 0.8f + 2.4f * k, y = bed - 0.05f - 0.95f * (z - stage) / (d + 4.4f - stage);
            StiltParts.Bar(r, Mangrove, new Vector3(mid - 2.4f, y - 0.24f, z), new Vector3(mid + 2.4f, y - 0.24f, z), 0.22f);
            foreach (float s in new[] { -2.2f, 0f, 2.2f }) StiltParts.Stilt(r, new Vector3(mid + s, below(new Vector2(mid + s, Mathf.Min(z, d))) - 0.4f, z), new Vector3(mid + s, y - 0.3f, z), 0.24f, sea, seed + k * 3 + (int)s);
        }
        float keel = bed + 0.42f;
        for (int k = 0; k < 5; k++)
        {
            float z = cz - 4.6f + 2.3f * k, drop = 0.95f * (z - stage) / (d + 4.4f - stage);
            r.Box(Black, new Vector3(mid - 0.28f, bed - drop, z - 0.22f), new Vector3(mid + 0.28f, keel + 0.06f, z + 0.22f));
            foreach (float s in new[] { -1f, 1f }) StiltParts.Bar(r, Mangrove, new Vector3(mid + s * 1.75f, bed - drop, z), new Vector3(mid + s * 0.95f, keel + 1.05f, z), 0.13f);
        }
        StiltParts.Canoe(r, new Vector3(mid, keel, cz), 180f, len, seed, true, Pale, false, 0f, 2.7f);
        r.Begin(KitPart.Beam, Mangrove);
        for (int k = 0; k < 11; k++)
        {
            float t = (k + 0.5f) / 11f, e = Mathf.Abs(2f * t - 1f), beam = 1.12f * Mathf.Pow(1f - Mathf.Pow(e, 2.6f), 0.75f) + 0.05f, z = cz + (t - 0.5f) * len * 0.92f, high = keel + 1.22f + 0.6f * Mathf.Pow(e, 3f) + (k < 5 ? 0.45f : 0.1f);
            foreach (float s in new[] { -1f, 1f }) StiltParts.Bar(r, k % 2 == 0 ? Mangrove : Pale, new Vector3(mid + s * beam * 0.72f, keel + 0.3f, z), new Vector3(mid + s * beam, high, z), 0.09f);
        }
        foreach (float z in new[] { cz - 3.2f, cz + 3f })
        {
            StiltParts.Bar(r, CityLooks.Rope, new Vector3(mid, top + 0.6f, z), new Vector3(mid, keel + 2.2f, z), 0.05f);
            r.Add(SolidShape.Round, Black, new Vector3(mid, keel + 2.3f, z), new Vector3(0.34f, 0.16f, 0.34f), Quaternion.Euler(0f, 0f, 90f));
        }
        foreach (float y in new[] { 0.2f, 0.37f, 0.54f })
            for (int k = 0; k < 4; k++) r.Box(k % 2 == 0 ? Pale : Black, new Vector3(0.35f + 0.36f * k, y - 0.06f, 1.5f), new Vector3(0.66f + 0.36f * k, y + 0.06f, 4.2f));
        foreach (float z in new[] { 1.9f, 3.8f }) r.Box(Mangrove, new Vector3(0.3f, 0f, z - 0.08f), new Vector3(1.85f, 0.13f, z + 0.08f));
        foreach (float z in new[] { 1.7f, 3.7f })
        {
            foreach (float s in new[] { -0.4f, 0.4f }) StiltParts.Bar(r, Grey, new Vector3(w - 1.6f + s, 0f, z), new Vector3(w - 1.6f - s * 0.3f, 0.7f, z), 0.1f);
            StiltParts.Bar(r, Grey, new Vector3(w - 2.1f, 0.62f, z), new Vector3(w - 1.1f, 0.62f, z), 0.1f);
        }
        StiltParts.Canoe(r, new Vector3(w - 1.35f, 0.68f, 2.6f), 4f, 4.4f, seed + 5, false, Mangrove, false);
        for (int k = 0; k < 22; k++) r.Add(SolidShape.Box, U(seed, k, 7231) < 0.7f ? Pale : Mangrove, new Vector3(mid + 3.4f * (U(seed, k, 7233) - 0.35f), 0.02f, 1.2f + 3f * U(seed, k, 7235)), new Vector3(0.15f, 0.03f, 0.07f), Quaternion.Euler(0f, 170f * U(seed, k, 7237), 0f));
        for (int k = 0; k < 5; k++) StiltParts.Bar(r, k % 2 == 0 ? Mangrove : Grey, new Vector3(0.55f + 0.13f * k, 0f, d - 2.4f), new Vector3(0.4f + 0.13f * k, 3.4f + 0.3f * U(seed, k, 7239), d - 1.6f), 0.1f);
        StiltParts.Lamp(r, new Vector3(mid - 1.6f, top + 0.6f, 1.7f), 1.5f, seed);
        StiltParts.Lamp(r, new Vector3(0.9f, top, d * 0.55f), 0.8f, seed + 1);
        StiltParts.Lamp(r, new Vector3(w - 0.9f, top, d - 1.6f), 0.8f, seed + 2);
        foreach (var (a, b) in new[] { (side + 0.05f, mid - 1.7f), (mid + 1.7f, w - side - 0.05f) }) StiltParts.Rail(r, new Vector3(a, 0f, stage - 0.08f), new Vector3(b, 0f, stage - 0.08f), 0.85f, seed);
        Entered(r, mid, 2.6f, 2.4f, 0f, new Vector3(mid - 1.1f, 0f, 0.4f), new Vector3(mid + 1.1f, 2.3f, stage - 0.6f), false);
        r.Block(SolidShape.Prism, Nipa, new Vector3(-0.2f, top - 0.3f, 0.6f), new Vector3(w + 0.2f, top + h.rise, d + 0.5f));
        r.Block(SolidShape.Box, Pale, new Vector3(mid - 1f, bed, cz - 6f), new Vector3(mid + 1f, 0.6f, cz + 6f));
    }

    static void WatchOf(KitRecipe r, SettlementBuilding h, Func<Vector2, float> below, float sea)
    {
        int seed = h.seed;
        float w = h.wide, d = h.deep, mid = w * 0.5f, cz = d * 0.5f + 0.2f, up = WatchUp, half = 2.05f;
        StiltParts.Under(r, 0.1f, 0.05f, w - 0.1f, d - 0.05f, 0f, below, sea, seed, 2.5f, 0.24f, false, 0.3f);
        StiltParts.Deck(r, 0f, 0f, w, d, 0f, true, seed, 0.3f);
        r.Begin(KitPart.Post, Mangrove);
        foreach (float sx in new[] { -1f, 1f })
            foreach (float sz in new[] { -1f, 1f })
            {
                Vector3 foot = new(mid + sx * (w * 0.5f - 0.2f), 0f, cz + sz * (d * 0.5f - 0.45f)), head = new(mid + sx * 1.6f, up + 2.3f, cz + sz * 1.6f);
                StiltParts.Stilt(r, foot + (foot - head) * 0.24f + Vector3.up * (below(new Vector2(foot.x, foot.z)) - (foot.y + (foot - head).y * 0.24f) - 0.4f), foot, 0.36f, sea, seed + (int)(sx + 2f * sz), true);
                StiltParts.Bar(r, Mangrove, foot, head, 0.32f);
                foreach (float y in new[] { 1.9f, 2.3f, 2.7f }) r.Add(SolidShape.Round, y == 2.3f ? Tannin : Shell, Vector3.Lerp(foot, head, y / (up + 2.3f)), new Vector3(0.44f, 0.24f, 0.44f), Quaternion.identity);
            }
        for (int k = 0; k < 4; k++)
        {
            float a = (90f * k + 45f) * Mathf.Deg2Rad, b = a + Mathf.PI * 0.5f;
            foreach (float y in new[] { 3.5f, up - 0.35f })
            {
                float o = Mathf.Lerp(w * 0.5f - 0.2f, 1.6f, y / (up + 2.3f)) * 1.41f;
                StiltParts.Bar(r, Mangrove, new Vector3(mid + Mathf.Cos(a) * o, y, cz + Mathf.Sin(a) * o), new Vector3(mid + Mathf.Cos(b) * o, y, cz + Mathf.Sin(b) * o), 0.16f);
            }
        }
        r.Begin(KitPart.Decking, Black);
        for (int k = 0; k < 14; k++)
        {
            float z = cz - half + (k + 0.5f) * half * 2f / 14f;
            bool well = z < cz + 0.75f;
            r.Box(StiltParts.BoardLook(seed, k, 0.35f), new Vector3(mid - half, up - StiltParts.Board, z - 0.14f), new Vector3(well ? mid + 0.55f : mid + half, up, z + 0.14f));
        }
        void Flight(float x, float za, float zb, float ya, float yb, int n)
        {
            r.Begin(KitPart.Stair, Black);
            for (int k = 1; k <= n; k++)
            {
                float t = k / (float)n;
                r.Box(StiltParts.BoardLook(seed, k + 40, 0.5f), new Vector3(x - 0.42f, Mathf.Lerp(ya, yb, t) - 0.06f, Mathf.Lerp(za, zb, t) - 0.15f), new Vector3(x + 0.42f, Mathf.Lerp(ya, yb, t), Mathf.Lerp(za, zb, t) + 0.13f));
            }
            foreach (float s in new[] { -0.46f, 0.46f })
            {
                StiltParts.Slat(r, Mangrove, new Vector3(x + s, ya - 0.05f, za), new Vector3(x + s, yb - 0.05f, zb), 0.07f, 0.22f, Vector3.right);
                StiltParts.Bar(r, Grey, new Vector3(x + s, ya + 0.95f, za), new Vector3(x + s, yb + 0.95f, zb), 0.06f);
            }
        }
        float turn = up * 0.5f, back = cz + 1.75f;
        Flight(mid + 0.1f, cz - 1.45f, back - 0.55f, 0f, turn, 19);
        r.Box(Black, new Vector3(mid - 0.45f, turn - 0.12f, back - 0.5f), new Vector3(mid + 1.75f, turn, back + 0.55f));
        StiltParts.Rail(r, new Vector3(mid - 0.45f, turn, back + 0.5f), new Vector3(mid + 1.75f, turn, back + 0.5f), 0.95f, seed);
        Flight(mid + 1.15f, back - 0.5f, cz - 1.55f, turn, up, 19);
        foreach (var (x0, z0, x1, z1) in new[] { (-half, -half, -half, half), (-half, half, half, half), (-half, -half, half, -half), (half, 0.8f, half, half), (half, -half, half, 0.8f), (0.58f, -0.9f, 0.58f, 0.75f) })
            StiltParts.Rail(r, new Vector3(mid + x0, up, cz + z0), new Vector3(mid + x1, up, cz + z1), 1f, seed);
        foreach (float s in new[] { -1f, 1f })
        {
            r.Begin(KitPart.Panel, Mat);
            r.Box(Mat, new Vector3(mid + s * half - 0.03f, up + 0.1f, cz - half), new Vector3(mid + s * half + 0.03f, up + 0.86f, cz + half));
            r.Box(Mat, new Vector3(mid - half, up + 0.1f, cz + s * half - 0.03f), new Vector3(mid + half, up + 0.86f, cz + s * half + 0.03f));
        }
        float eaves = up + 2.3f, rise = h.floor + h.eaves + h.rise - h.floor - eaves + 0.4f;
        StiltParts.Hat(r, new Vector3(mid, eaves - 0.3f, cz), v => (3f * Mathf.Pow(1f - 0.96f * v, 1.35f), rise * (0.5f * v + 0.5f * v * v)), 16, 0.35f, seed, 0.3f, 0.46f, 0.8f, true, 90);
        var tip = new Vector3(mid, eaves + rise, cz);
        KitParts.Post(r, Mangrove, tip - Vector3.up * 0.3f, 1.2f, 0.1f);
        StiltParts.Pennant(r, tip, 2.2f, new Vector2(0.95f, 0.3f), CityLooks.Madder, seed);
        StiltParts.Bar(r, Mangrove, new Vector3(mid - 1.4f, eaves - 0.35f, cz + half), new Vector3(mid - 1.4f, eaves - 0.2f, cz + half + 1.7f), 0.14f);
        StiltParts.Lamp(r, new Vector3(mid - 1.4f, eaves - 0.2f, cz + half + 1.55f), 0.9f, seed);
        r.Glow(SolidShape.Round, CityLooks.Glow, new Vector3(mid - 1.4f, eaves - 0.98f, cz + half + 1.55f), new Vector3(0.5f, 0.6f, 0.5f), Quaternion.identity);
        var bell = new Vector3(mid - 1.3f, up + 1.75f, cz - 1.2f);
        StiltParts.Bar(r, CityLooks.Rope, bell + Vector3.up * 0.5f, bell, 0.04f);
        r.Handled(HandWords.ShellBell, () => r.Add(SolidShape.Cone, Shell, bell - Vector3.up * 0.28f, new Vector3(0.62f, 0.62f, 0.62f), Quaternion.identity));
        StiltParts.Bar(r, Mangrove, bell - Vector3.up * 0.3f, bell - Vector3.up * 0.78f, 0.07f);
        r.Begin(KitPart.Plank, Pale);
        StiltParts.Slat(r, Pale, new Vector3(mid - 1.6f, up + 0.46f, cz + 1.65f), new Vector3(mid + 0.4f, up + 0.46f, cz + 1.65f), 0.4f, 0.07f, Vector3.up);
        StiltParts.Bar(r, Mangrove, new Vector3(mid - 0.6f, up, cz + 1.65f), new Vector3(mid - 0.6f, up + 0.44f, cz + 1.65f), 0.3f);
        StiltParts.Lamp(r, new Vector3(mid - 1.7f, 2.9f, 0.3f), 0.5f, seed + 1);
        StiltParts.Bar(r, Mangrove, new Vector3(mid - 2.3f, 2.9f, 0.45f), new Vector3(mid - 1.6f, 2.95f, 0.28f), 0.08f);
        Entered(r, mid, 1.6f, 2.1f, 0f, new Vector3(mid - 0.7f, 0f, 0.3f), new Vector3(mid + 0.5f, 2.1f, 1.2f), false);
        r.Block(SolidShape.Pyramid, Nipa, new Vector3(mid - 2.8f, eaves - 0.3f, cz - 2.8f), new Vector3(mid + 2.8f, eaves + rise, cz + 2.8f));
        r.Block(SolidShape.Box, Mangrove, new Vector3(mid - 1.9f, up - 0.2f, cz - 1.9f), new Vector3(mid + 1.9f, up + 1f, cz + 1.9f));
    }

    static void LongOf(KitRecipe r, SettlementBuilding h, Func<Vector2, float> below, float sea)
    {
        int seed = h.seed;
        float w = h.wide, d = h.deep, zf = 1.75f, x0 = 0.35f, x1 = w - 0.35f, zb = d - 0.8f, top = h.eaves, bay = (x1 - x0) / 3f, mid = w * 0.5f;
        StiltParts.Under(r, 0.05f, 0.05f, w - 0.05f, d - 0.05f, 0f, below, sea, seed, 2.4f, 0.22f, false, 0.5f);
        StiltParts.Deck(r, 0f, 0f, w, d, 0f, true, seed, 0.4f);
        StiltParts.Slat(r, Black, new Vector3(0f, -0.2f, 0.04f), new Vector3(w, -0.2f, 0.04f), 0.08f, 0.24f, Vector3.forward);
        var entry = new StiltParts.Hole(mid, 0f, 1.05f, Head);
        var front = new List<StiltParts.Hole> { entry };
        for (int b = 0; b < 3; b += 2)
        {
            float c = x0 + bay * (b + 0.5f), o = b == 0 ? 0.75f : -0.75f;
            front.Add(new StiltParts.Hole(c + o, 0.03f, 0.95f, Head - 0.05f));
            front.Add(new StiltParts.Hole(c - o, 0.85f, 0.95f, 0.8f));
        }
        StiltParts.Daubed(r, true, x0, x1, zf, -1, 0f, top, Mud, 0f, front, seed);
        foreach (var p in front) StiltParts.Framed(r, true, zf, -1, p, p.y > 0.3f, 20f + 30f * U(seed, (int)(p.x * 7f), 7241), seed);
        foreach (var p in front)
            if (p.y > 0f && p.y < 0.3f) StiltParts.Slat(r, p.x < mid ? Tannin : CityLooks.OldLimewash, new Vector3(p.Middle, p.high, zf - 0.12f), new Vector3(p.Middle, 0.2f, zf - 0.17f), 0.92f, 0.03f, Vector3.back);
        var back = new List<StiltParts.Hole> { new(x0 + bay * 0.5f, 0.9f, 0.9f, 0.8f), new(x1 - bay * 0.5f, 0.9f, 0.9f, 0.8f) };
        StiltParts.Daubed(r, true, x0, x1, zb, 1, 0f, top, Mud, 0f, back, seed + 1);
        for (int s = 0; s < 2; s++) StiltParts.Daubed(r, false, zf, zb, s == 0 ? x0 : x1, s == 0 ? -1 : 1, 0f, top, Mud, 0f, new List<StiltParts.Hole> { new((zf + zb) * 0.5f, 0.9f, 0.95f, 0.8f) }, seed + 2 + s);
        for (int s = 0; s < 2; s++)
        {
            float x = s == 0 ? x0 : x1, o = s == 0 ? -1f : 1f, z = (zf + zb) * 0.5f;
            StiltParts.Framed(r, false, x, (int)o, new StiltParts.Hole(z, 0.9f, 0.95f, 0.8f), true, 34f, seed + s);
            StiltParts.Bar(r, Grey, new Vector3(x + o * 0.16f, top - 0.32f, zf + 0.2f), new Vector3(x + o * 0.16f, top - 0.32f, z - 0.75f), 0.07f);
            StiltParts.Netted(r, new Vector3(x + o * 0.17f, top - 0.34f, zf + 0.25f), new Vector3(x + o * 0.17f, top - 0.34f, z - 0.8f), 1.5f, 0.05f, seed + s, 0.3f);
            for (int k = 0; k < 4; k++) StiltParts.Fish(r, new Vector3(x + o * 0.16f, top - 0.3f, z + 0.85f + 0.28f * k), 0.42f, 90f, k % 2 == 0 ? CityLooks.Smoked : CityLooks.Stockfish);
        }
        for (int k = 0; k <= 3; k++)
        {
            float x = x0 + bay * k;
            foreach (float z in new[] { zf, zb }) KitParts.Post(r, Grey, new Vector3(x, 0f, z), top, 0.18f);
            KitParts.Post(r, Grey, new Vector3(x, 0f, 0.18f), top, 0.16f);
            r.Begin(KitPart.Beam, Mangrove);
            StiltParts.Bar(r, Mangrove, new Vector3(x, top, 0f), new Vector3(x, top, d - 0.3f), 0.18f);
        }
        StiltParts.Bar(r, Mangrove, new Vector3(0f, top - 0.02f, 0.18f), new Vector3(w, top - 0.02f, 0.18f), 0.15f);
        for (int b = 0; b < 3; b++)
        {
            float a0 = x0 + bay * b, a1 = a0 + bay, rise = h.rise * (b == 1 ? 1.18f : b == 0 ? 0.98f : 0.88f);
            var f = new StiltParts.Roof(true, a0 + 0.1f, a1 - 0.1f, 0.15f, zb, top + 0.06f, rise, 0.1f, 0.35f + (b == 1 ? 0.25f : 0f), 0.5f, 0.24f, b == 1 ? 0.95f : 0.6f, 0.4f);
            StiltParts.Gabled(r, f, seed + b * 13, b == 2 ? 0.45f : 0.78f, true, 0.46f, 1.3f);
            StiltParts.Gable(r, f, zf - 0.02f, top, seed + b, b == 1, b == 1 ? CityLooks.Plait : Mat);
            StiltParts.Gable(r, f, zb + 0.02f, top, seed + b, false);
            StiltParts.Lamp(r, new Vector3(a0 + bay * 0.5f + (b == 1 ? 0.9f : 0f), top, 0.3f), 0.42f, seed + b);
        }
        for (int k = 0; k < 2; k++)
        {
            r.Begin(KitPart.Beam, Pale);
            float x = x0 + bay * (k + 1f);
            StiltParts.Slat(r, Pale, new Vector3(x, top + 0.02f, -0.25f), new Vector3(x, top + 0.12f, d + 0.1f), 0.34f, 0.08f, Vector3.up);
            StiltParts.Jar(r, new Vector3(x, 0f, 0.55f), 0.66f, 0.95f, CityLooks.OldPlank, Black, seed + k);
            StiltParts.Slat(r, Grey, new Vector3(x, top, -0.2f), new Vector3(x, 1f, 0.5f), 0.1f, 0.05f, Vector3.right);
        }
        StiltParts.Rail(r, new Vector3(0.1f, 0f, 0.12f), new Vector3(x0 + 0.55f, 0f, 0.12f), 0.82f, seed);
        StiltParts.Rail(r, new Vector3(w - 0.9f, 0f, 0.12f), new Vector3(w - 0.1f, 0f, 0.12f), 0.82f, seed);
        StiltParts.Slat(r, Pale, new Vector3(x1 - bay + 0.9f, 0.44f, zf - 0.32f), new Vector3(x1 - bay + 1.75f, 0.44f, zf - 0.32f), 0.38f, 0.07f, Vector3.up);
        StiltParts.Basket(r, new Vector3(x0 + 0.5f, 0f, zf - 0.45f), 0.6f, 0.42f, CityLooks.Smoked, seed);
        StiltParts.Ladder(r, new Vector3(w - 0.9f, 0f, d + 0.02f), new Vector3(w - 0.9f, below(new Vector2(w - 0.9f, d)) - 0.15f, d + 0.5f), 0.62f, sea, seed);
        r.Within = true;
        r.Box(CityLooks.OldPlank, new Vector3(x0 + 0.07f, 0f, zf + 0.07f), new Vector3(x1 - 0.07f, 0.015f, zb - 0.07f));
        r.Within = false;
        float body = KitRecipe.Body + 0.12f;
        Entered(r, mid, 1.05f, Head, zf - 0.07f, new Vector3(x0 + body, 0f, zf + 0.12f + body), new Vector3(x1 - body, Head, zb - body), true);
        TimberParts.Hang(r, CityLooks.WornPlank, mid, zf + 0.08f + TimberParts.LeafThick, 1.05f, Head, 0f, zf - 0.07f, 1, false);
        var side = new StiltParts.Hole((zf + zb) * 0.5f, 0.9f, 0.95f, 0.8f);
        var windows = front.Skip(1).Select(o => (StiltRoom.Front, o)).Concat(back.Select(o => (StiltRoom.Back, o))).Append((StiltRoom.Left, side)).Append((StiltRoom.Right, side)).ToList();
        StiltInside.Furnish(r, h, () =>
        {
            StiltInside.Long(r, h, x0, zf, x1, zb, mid, 1.05f, top, windows);
            return StiltInside.Left();
        });
        r.Block(SolidShape.Box, Mud, new Vector3(x0, 0f, zf), new Vector3(x1, top, zb));
        for (int b = 0; b < 3; b++) r.Block(SolidShape.Prism, Nipa, new Vector3(x0 + bay * b - 0.1f, top - 0.2f, 0f), new Vector3(x0 + bay * (b + 1f) + 0.1f, top + h.rise, d));
    }

    public static string[] Features(SettlementBuilding h) => new[] { h.household.name, h.mirrored ? "mirrored" : "", $"{h.wide:0.0}" };

    public static string Said(SettlementBuilding h) => h.household.name;
}
