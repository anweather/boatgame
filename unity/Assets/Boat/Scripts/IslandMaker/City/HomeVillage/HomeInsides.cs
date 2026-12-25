using System;
using System.Collections.Generic;
using UnityEngine;

// How each of the home village's eight homes is furnished by who lives in it, no two alike, laid into the house's recipe in its own frame (x across, z to the door, y up from the floor): the growers' strings of fruit and store baskets, the weaver's little loom and her cloths, the net-mender's nets and shelf of shells, the fishers' harpoons and the hammock for their smallest, the young pair's drum, flowers and half-made cradle, the boatwright's bench and model hull, the old couple's shelf of keepsakes, the reef family's shells; and on every sleeping mat its sleeper's neck rest and blanket. All of it stands back against the walls, clear of the door, the hearth and the mats.
public static class HomeInsides
{
    static float U(int k, int salt) => HomeParts.U(271, k, salt);

    public static void Lay(KitRecipe r, HomeVillagePlan plan, HomeHut h, HomeRim rim)
    {
        Beds(r, plan, h);
        switch (h.index)
        {
            case HomeVillageData.Kept: Growers(r, rim); break;
            case HomeVillageData.Weaver: Weaver(r, rim); break;
            case HomeVillageData.NetMender: NetMender(r, rim); break;
            case HomeVillageData.FisherFamily: Fishers(r, rim, h); break;
            case HomeVillageData.FisherPair: Pair(r, rim, h); break;
            case HomeVillageData.Boatwright: Boatwright(r, rim, h); break;
            case HomeVillageData.Elders: Elders(r, rim); break;
            case HomeVillageData.ReefFamily: Reef(r, rim); break;
        }
    }

    public static (Vector3 at, Quaternion by) On(HomeRim rim, float share, float y, float in_)
    {
        float run = rim.length * share;
        var (_, way) = rim.Of(run);
        return (rim.At(run, y, -in_), Quaternion.LookRotation(new Vector3(-way.x, 0f, -way.y), Vector3.up));
    }

    public static void Beds(KitRecipe r, HomeVillagePlan plan, HomeHut h)
    {
        string[] cloths = { CityLooks.Woad, CityLooks.Saffron, CityLooks.Linen, CityLooks.FlameDeep, CityLooks.Madder };
        var g = new Grown(r) { within = true };
        int n = 0;
        foreach (var t in plan.Inside(h.index))
        {
            if (t.kind != ThingKind.SleepingMat || t.variation == 3) continue;
            var at = h.Local(t.at);
            var along = h.Local(t.at + t.Along) - at;
            if (along.y > 0f) along = -along;
            Vector3 head = new(along.x, 0f, along.y), side = new(-along.y, 0f, along.x), mid = new(at.x, 0.05f, at.y);
            int own = h.index * 5 + n;
            g.Rest(mid, Mathf.Atan2(head.x, head.z) * Mathf.Rad2Deg, RestPose.Lying, 1, "sleeping mat");
            string cloth = cloths[(own * 2 + n) % cloths.Length];
            bool thrown = U(own, 8401) < 0.3f;
            g.Leaf(6, 4, (i, j) =>
            {
                float u = i / 6f, v = j / 4f - 0.5f;
                var p = mid - head * (0.92f - (thrown ? 0.75f : 1.15f) * u) + side * (0.84f * v);
                return p + Vector3.up * (Mathf.Abs(v) > 0.49f ? 0.02f : 0.075f + 0.02f * KitNoise.Noise(u * 3f + own, v * 6f, 8403) + (thrown ? 0.03f * Mathf.Sin(u * 7f + v * 5f) + 0.02f : 0f));
            }, cloth, CityLooks.Linen);
            g.Leaf(1, 4, (i, j) => mid - head * (0.92f - (thrown ? 0.75f : 1.15f) + 0.12f * i) + side * (0.84f * (j / 4f - 0.5f)) + Vector3.up * 0.095f, CityLooks.Linen);
            r.Within = true;
            r.Begin(KitPart.Plank, CityLooks.DarkWood);
            var rest = mid + head * 0.8f;
            HomeParts.Bar(r, cloth == CityLooks.Saffron ? CityLooks.Indigo : CityLooks.Pandanus, rest - side * 0.24f + Vector3.up * 0.07f, rest + side * 0.24f + Vector3.up * 0.07f, 0.15f);
            r.Within = false;
            n++;
        }
    }

    public static void Shelf(KitRecipe r, HomeRim rim, float share, float y, float wide, Action<int, Vector3> put, int count, string look = CityLooks.DarkWood)
    {
        var (at, by) = On(rim, share, y, 0.24f);
        Vector3 side = by * Vector3.right, out_ = by * Vector3.forward;
        StiltParts.Slat(r, look, at - side * (wide * 0.5f), at + side * (wide * 0.5f), 0.32f, 0.045f, Vector3.up);
        foreach (float s in new[] { -0.4f, 0.4f }) HomeParts.Bar(r, CityLooks.Drift, at + side * (s * wide) + out_ * 0.13f, at + side * (s * wide) - out_ * 0.16f + Vector3.down * 0.3f, 0.045f);
        for (int k = 0; k < count; k++) put(k, at + side * (wide * ((k + 0.5f) / count - 0.5f)) + Vector3.up * 0.03f);
    }

    public static void Row(KitRecipe r, HomeRim rim, float from, float to, int count, Action<int, Vector3, Quaternion> put, float in_)
    {
        for (int k = 0; k < count; k++)
        {
            var (at, by) = On(rim, Mathf.Lerp(from, to, count == 1 ? 0f : k / (count - 1f)), 0f, in_);
            put(k, at, by);
        }
    }

    public static void Hanging(KitRecipe r, HomeRim rim, float share, float y, float wide, float drop, string look, string stripe)
    {
        var (at, by) = On(rim, share, y, 0.1f);
        var side = by * Vector3.right;
        var g = new Grown(r);
        Vector3 P(float u, float v) => rim.At(rim.length * share + wide * (u - 0.5f), y - drop * v, -0.1f) + by * Vector3.forward * (0.03f * Mathf.Sin(u * 14f) * v);
        g.Leaf(8, 4, (i, j) => P(i / 8f, j / 4f), look);
        foreach (float band in new[] { 0.16f, 0.72f }) g.Leaf(8, 1, (i, j) => P(i / 8f, band + 0.1f * j) + by * Vector3.forward * 0.02f, stripe);
        for (int k = 0; k < 6; k++) r.Add(SolidShape.Box, stripe, P((k + 0.5f) / 6f, 0.49f) + by * Vector3.forward * 0.03f, new Vector3(0.13f, 0.13f, 0.01f), by * Quaternion.Euler(0f, 0f, 45f));
        HomeParts.Bar(r, CityLooks.DarkWood, at - side * (wide * 0.45f), at + side * (wide * 0.45f), 0.04f);
    }

    public static void Garland(KitRecipe r, Vector3 a, Vector3 b, float sag, int count, params string[] looks)
    {
        StiltParts.Line(r, a, b, sag, 0.016f, 6);
        for (int k = 0; k < count; k++)
        {
            float t = (k + 0.5f) / count;
            r.Add(SolidShape.Dome, looks[k % looks.Length], Vector3.Lerp(a, b, t) + Vector3.down * (sag * 4f * t * (1f - t)), new Vector3(0.1f, 0.08f, 0.1f), Quaternion.Euler(40f * k, 70f * k, 0f));
        }
    }

    static void Growers(KitRecipe r, HomeRim rim)
    {
        Row(r, rim, 0.19f, 0.29f, 3, (k, at, _) => HomeParts.Basket(r, at, 0.5f, 0.42f, k == 0 ? CityLooks.LeafLight : k == 1 ? CityLooks.Saffron : CityLooks.TreeBark, 300 + k), 0.42f);
        Row(r, rim, 0.7f, 0.76f, 2, (k, at, _) => HomeParts.Jar(r, at, 0.46f - 0.08f * k, 0.6f, k == 0 ? CityLooks.OldPlait : CityLooks.GourdSkin, 310 + k), 0.38f);
        Shelf(r, rim, 0.245f, 1.25f, 1.7f, (k, at) => { if (k % 2 == 0) HomeParts.Lathe(new Grown(r), at, new[] { new Vector2(0.08f, 0f), new Vector2(0.12f, 0.09f), new Vector2(0.05f, 0.17f), new Vector2(0.03f, 0.24f) }, 1f, 9, CityLooks.GourdSkin); else r.Add(SolidShape.Dome, CityLooks.DarkWood, at + Vector3.up * 0.05f, new Vector3(0.24f, 0.1f, 0.24f), Quaternion.Euler(180f, 0f, 0f)); }, 6);
        for (int k = 0; k < 5; k++)
        {
            var (at, by) = On(rim, 0.6f + 0.012f * k, 0f, 0.14f);
            HomeParts.Bar(r, CityLooks.Drift, at + by * Vector3.forward * 0.25f, at + Vector3.up * (1.5f + 0.1f * (k % 2)), 0.045f);
        }
        Garland(r, new Vector3(-2f, 2.2f, 1.4f), new Vector3(2f, 2.2f, 1.4f), 0.2f, 14, CityLooks.FlameGold, CityLooks.LeafLight, CityLooks.Flame);
    }

    static void Weaver(KitRecipe r, HomeRim rim)
    {
        Hanging(r, rim, 0.3f, 2f, 1.7f, 1.15f, CityLooks.Saffron, CityLooks.Indigo);
        Hanging(r, rim, 0.7f, 2f, 1.5f, 1.05f, CityLooks.Indigo, CityLooks.Linen);
        var (at, by) = On(rim, 0.17f, 0f, 0.55f);
        Vector3 side = by * Vector3.right, out_ = by * Vector3.forward;
        foreach (float s in new[] { -0.5f, 0.5f }) HomeParts.Bar(r, CityLooks.DarkWood, at + side * s + out_ * 0.25f, at + side * s - out_ * 0.18f + Vector3.up * 1.35f, 0.06f);
        foreach (float t in new[] { 0.2f, 0.95f }) HomeParts.Bar(r, CityLooks.DarkWood, Vector3.Lerp(at + out_ * 0.25f, at - out_ * 0.18f + Vector3.up * 1.35f, t) - side * 0.58f, Vector3.Lerp(at + out_ * 0.25f, at - out_ * 0.18f + Vector3.up * 1.35f, t) + side * 0.58f, 0.05f);
        for (int k = 0; k < 15; k++)
        {
            Vector3 foot = at + out_ * 0.25f + side * (-0.42f + 0.06f * k), top = at - out_ * 0.18f + Vector3.up * 1.35f + side * (-0.42f + 0.06f * k);
            HomeParts.Bar(r, k % 5 == 2 ? CityLooks.FlameDeep : CityLooks.Linen, Vector3.Lerp(foot, top, 0.2f), Vector3.Lerp(foot, top, 0.95f), k % 5 == 2 ? 0.03f : 0.022f, SolidShape.Box);
        }
        for (int k = 0; k < 7; k++)
        {
            var (p, q) = On(rim, 0.42f + 0.016f * k, 2.05f, 0.16f);
            HomeParts.Bar(r, new[] { CityLooks.Saffron, CityLooks.LeafLight, CityLooks.FlameDeep, CityLooks.Indigo, CityLooks.HomeStraw, CityLooks.Coral, CityLooks.FlameGold }[k], p, p + Vector3.down * 0.5f, 0.09f);
            _ = q;
        }
        Row(r, rim, 0.8f, 0.85f, 2, (k, p, _) => HomeParts.Basket(r, p, 0.44f, 0.34f, k == 0 ? CityLooks.HomeStraw : CityLooks.Indigo, 320 + k), 0.4f);
    }

    static void NetMender(KitRecipe r, HomeRim rim)
    {
        for (int k = 0; k < 4; k++) HomeParts.Net(r, rim.At(rim.length * (0.2f + 0.16f * k), 2.1f, -0.16f), rim.At(rim.length * (0.33f + 0.16f * k), 2.1f, -0.16f), 0.55f, 0.18f, 330 + k, 0.19f);
        Shelf(r, rim, 0.27f, 1.05f, 1.3f, (k, at) =>
        {
            if (k % 3 == 1) r.Add(SolidShape.Cone, CityLooks.Coral, at + Vector3.up * 0.09f, new Vector3(0.17f, 0.2f, 0.15f), Quaternion.Euler(0f, 40f * k, 20f));
            else r.Add(SolidShape.Dome, k % 2 == 0 ? CityLooks.FlameGold : CityLooks.Stockfish, at + Vector3.up * 0.05f, new Vector3(0.18f, 0.12f, 0.14f), Quaternion.Euler(0f, 60f * k, 0f));
        }, 6, CityLooks.Drift);
        var (oar, by) = On(rim, 0.74f, 0f, 0.14f);
        HomeParts.Bar(r, CityLooks.HomeGrey, oar + by * Vector3.forward * 0.2f, oar + Vector3.up * 1.5f, 0.05f);
        StiltParts.Slat(r, CityLooks.HomeGrey, oar + Vector3.up * 1.45f, oar + Vector3.up * 1.95f, 0.2f, 0.035f, by * Vector3.forward);
        for (int k = 0; k < 8; k++)
        {
            var (at, _) = On(rim, 0.66f + 0.004f * k, 0.1f + 0.17f * (k / 3), 0.35f + 0.1f * (k % 3));
            r.Add(SolidShape.Round, k % 3 == 0 ? CityLooks.Saffron : CityLooks.Drift, at, new Vector3(0.2f, 0.18f, 0.2f), Quaternion.Euler(30f * k, 0f, 0f));
        }
    }

    static void Fishers(KitRecipe r, HomeRim rim, HomeHut h)
    {
        float w = h.wide * 0.5f, d = h.deep * 0.5f;
        for (int k = 0; k < 4; k++)
        {
            float along = -w * 0.12f + 0.3f * k;
            Vector3 a = new(along, 2.37f, -d * 0.8f), b = new(along + 0.05f, 2.37f, d * 0.72f);
            HomeParts.Bar(r, CityLooks.HomeStraw, a, b, 0.045f);
            r.Add(SolidShape.Cone, CityLooks.Coral, b + Vector3.forward * 0.13f, new Vector3(0.09f, 0.3f, 0.09f), Quaternion.Euler(90f, 0f, 0f));
        }
        HomeVillageWorks.Hammock(r, new Vector3(w * 0.5f, 1.85f, -d * 0.86f), new Vector3(w * 0.93f, 1.85f, d * 0.4f), CityLooks.FlameDeep);
        foreach (var (x, y) in new[] { (-w * 0.55f, 1.9f), (-w * 0.35f, 1.75f) })
        {
            HomeParts.Bar(r, CityLooks.Rope, new Vector3(x, 2.3f, -d * 0.4f), new Vector3(x, y, -d * 0.4f), 0.02f, SolidShape.Box);
            StiltParts.CrabPot(r, new Vector3(x, y - 0.3f, -d * 0.4f), 0.42f, 40f * x, 340);
        }
        Shelf(r, rim, 0.77f, 1.2f, 1.2f, (k, at) => r.Add(k % 2 == 0 ? SolidShape.Dome : SolidShape.Round, k % 2 == 0 ? CityLooks.DarkWood : CityLooks.GourdSkin, at + Vector3.up * 0.07f, new Vector3(0.17f, 0.13f, 0.17f), Quaternion.identity), 5);
        Garland(r, rim.At(rim.length * 0.4f, 1.95f, -0.12f), rim.At(rim.length * 0.6f, 1.95f, -0.12f), 0.22f, 16, CityLooks.Coral, CityLooks.Stockfish, CityLooks.Coral, CityLooks.Indigo);
        Row(r, rim, 0.24f, 0.27f, 2, (k, at, _) => HomeParts.Basket(r, at, 0.4f, 0.32f, k == 0 ? CityLooks.Stockfish : null, 345 + k), 0.36f);
    }

    static void Pair(KitRecipe r, HomeRim rim, HomeHut h)
    {
        float w = h.wide * 0.5f, d = h.deep * 0.5f;
        var drum = new Vector3(w * 0.68f, 0f, -d * 0.35f);
        HomeParts.Lathe(new Grown(r), drum, new[] { new Vector2(0.2f, 0f), new Vector2(0.17f, 0.2f), new Vector2(0.24f, 0.62f), new Vector2(0.25f, 0.7f) }, 1f, 14, CityLooks.DarkWood);
        r.Add(SolidShape.Smooth, CityLooks.Linen, drum + Vector3.up * 0.7f, new Vector3(0.5f, 0.03f, 0.5f), Quaternion.identity);
        for (int k = 0; k < 10; k++) HomeParts.Bar(r, CityLooks.Rope, drum + HomeParts.Way(36f * k) * 0.25f + Vector3.up * 0.68f, drum + HomeParts.Way(36f * k + 18f) * 0.2f + Vector3.up * 0.3f, 0.016f, SolidShape.Box);
        var cradle = new Vector3(-w * 0.66f, 0.28f, -d * 0.3f);
        for (int k = 0; k < 7; k++)
        {
            float a = -60f + 20f * k;
            var o = new Vector3(Mathf.Sin(a * Mathf.Deg2Rad) * 0.3f, -Mathf.Cos(a * Mathf.Deg2Rad) * 0.24f + 0.1f, 0f);
            HomeParts.Bar(r, k == 6 ? CityLooks.TreeBark : CityLooks.HomeStraw, cradle + o + Vector3.back * 0.42f, cradle + o + Vector3.forward * (k == 5 ? 0.1f : 0.42f), 0.05f);
        }
        foreach (float z in new[] { -0.4f, 0.4f }) HomeParts.Bar(r, CityLooks.DarkWood, cradle + new Vector3(-0.36f, 0.05f, z), cradle + new Vector3(0.36f, 0.05f, z), 0.05f);
        for (int k = 0; k < 12; k++) r.Add(SolidShape.Box, CityLooks.HomeStraw, new Vector3(cradle.x + 0.9f * (U(k, 8411) - 0.5f), 0.03f, cradle.z + 0.9f * (U(k, 8413) - 0.5f)), new Vector3(0.1f, 0.015f, 0.04f), Quaternion.Euler(0f, 300f * U(k, 8415), 0f));
        Garland(r, new Vector3(-w * 0.8f, 2.22f, -d * 0.4f), new Vector3(w * 0.8f, 2.22f, -d * 0.4f), 0.3f, 26, CityLooks.Flame, CityLooks.FlameGold, CityLooks.Coral);
        Hanging(r, rim, 0.5f, 1.95f, 2f, 0.9f, CityLooks.Linen, CityLooks.FlameDeep);
        Shelf(r, rim, 0.27f, 1.1f, 0.8f, (k, at) => HomeParts.Bush(r, at, new Vector3(0.26f, 0.3f, 0.26f), CityLooks.Flame, 350 + k), 2);
    }

    static void Boatwright(KitRecipe r, HomeRim rim, HomeHut h)
    {
        float w = h.wide * 0.5f, d = h.deep * 0.5f;
        var bench = new Vector3(w * 0.66f, 0f, -d * 0.15f);
        foreach (float x in new[] { -0.3f, 0.3f }) foreach (float z in new[] { -0.85f, 0.85f }) HomeParts.Bar(r, CityLooks.Drift, bench + new Vector3(x, 0f, z), bench + new Vector3(x * 0.8f, 0.72f, z), 0.08f);
        StiltParts.Slat(r, CityLooks.TreeBark, bench + new Vector3(0f, 0.75f, -1.05f), bench + new Vector3(0f, 0.75f, 1.05f), 0.68f, 0.08f, Vector3.up);
        HomeParts.Canoe(r, bench + new Vector3(0f, 0.86f, 0.1f), 4f, 1.25f, 361, null, false, false);
        for (int k = 0; k < 6; k++)
        {
            var (at, by) = On(rim, 0.33f + 0.028f * k, 1.35f, 0.1f);
            HomeParts.Bar(r, CityLooks.DarkWood, at + Vector3.down * 0.42f, at + Vector3.up * 0.1f, 0.045f);
            r.Add(SolidShape.Prism, CityLooks.OldCoral, at + by * new Vector3(0f, 0.12f, 0.09f), new Vector3(0.08f, 0.1f, 0.24f - 0.02f * k), by);
        }
        Row(r, rim, 0.66f, 0.72f, 4, (k, at, by) => StiltParts.Slat(r, k % 2 == 0 ? CityLooks.HomeStraw : CityLooks.TreeBark, at + by * Vector3.forward * 0.2f, at + Vector3.up * (1.7f + 0.12f * (k % 3)), 0.2f, 0.05f, by * Vector3.forward), 0.13f);
        for (int k = 0; k < 24; k++) r.Add(SolidShape.Box, CityLooks.HomeStraw, new Vector3(bench.x - 0.7f + 0.7f * U(k, 8421), 0.03f, bench.z + 2f * (U(k, 8423) - 0.5f)), new Vector3(0.12f, 0.02f, 0.04f), Quaternion.Euler(0f, 300f * U(k, 8425), 0f));
        r.Add(SolidShape.Round, CityLooks.Rope, new Vector3(-w * 0.75f, 0.09f, -d * 0.1f), new Vector3(0.5f, 0.16f, 0.5f), Quaternion.identity);
    }

    static void Elders(KitRecipe r, HomeRim rim)
    {
        Shelf(r, rim, 0.5f, 1.3f, 2.2f, (k, at) =>
        {
            switch (k % 5)
            {
                case 0: r.Add(SolidShape.Cone, CityLooks.Coral, at + Vector3.up * 0.12f, new Vector3(0.22f, 0.26f, 0.2f), Quaternion.Euler(0f, 30f, 25f)); break;
                case 1: HomeParts.Canoe(r, at + Vector3.up * 0.02f, 90f, 0.42f, 371, null, false, false); break;
                case 2: r.Add(SolidShape.Round, CityLooks.Indigo, at + Vector3.up * 0.1f, new Vector3(0.18f, 0.18f, 0.18f), Quaternion.identity); break;
                case 3: HomeParts.Bush(r, at, new Vector3(0.24f, 0.3f, 0.24f), CityLooks.FlameGold, 372); break;
                default: r.Add(SolidShape.Smooth, CityLooks.DarkWood, at + Vector3.up * 0.13f, new Vector3(0.1f, 0.26f, 0.1f), Quaternion.identity); r.Add(SolidShape.Dome, CityLooks.DarkWood, at + Vector3.up * 0.29f, new Vector3(0.14f, 0.16f, 0.14f), Quaternion.identity); break;
            }
        }, 9);
        Hanging(r, rim, 0.36f, 1.95f, 1.2f, 1f, CityLooks.FlameDeep, CityLooks.Saffron);
        Row(r, rim, 0.62f, 0.68f, 3, (k, at, by) => HomeParts.Bar(r, k == 1 ? CityLooks.Saffron : CityLooks.Pandanus, at + by * new Vector3(-0.45f, 0.12f + 0.2f * (k / 2), 0.1f), at + by * new Vector3(0.45f, 0.12f + 0.2f * (k / 2), 0.1f), 0.2f), 0.3f);
        Row(r, rim, 0.24f, 0.24f, 1, (_, at, _) => HomeParts.Jar(r, at, 0.5f, 0.68f, CityLooks.OldPlait, 375), 0.4f);
        Garland(r, new Vector3(-1.6f, 2.2f, -1f), new Vector3(1.6f, 2.2f, -1f), 0.25f, 18, CityLooks.Coral, CityLooks.Coral, CityLooks.OldCoral);
    }

    static void Reef(KitRecipe r, HomeRim rim)
    {
        for (int k = 0; k < 3; k++) Garland(r, rim.At(rim.length * (0.28f + 0.15f * k), 2.05f, -0.12f), rim.At(rim.length * (0.4f + 0.15f * k), 2.05f, -0.12f), 0.24f, 13, CityLooks.Coral, CityLooks.FlameGold, CityLooks.OldCoral, CityLooks.Stockfish);
        Shelf(r, rim, 0.31f, 1.1f, 1.5f, (k, at) => r.Add(k % 2 == 0 ? SolidShape.Cone : SolidShape.Dome, k % 3 == 0 ? CityLooks.Coral : k % 3 == 1 ? CityLooks.FlameGold : CityLooks.OldCoral, at + Vector3.up * 0.08f, new Vector3(0.2f, 0.18f, 0.16f), Quaternion.Euler(10f * k, 50f * k, 12f)), 7, CityLooks.Drift);
        for (int k = 0; k < 4; k++)
        {
            var (at, _) = On(rim, 0.69f + 0.02f * k, 2.1f, 0.3f);
            HomeParts.Bar(r, CityLooks.DarkWood, On(rim, 0.69f + 0.02f * k, 2.12f, 0f).at, at + Vector3.up * 0.02f, 0.04f);
            HomeParts.Bar(r, CityLooks.Rope, at, at + Vector3.down * (0.5f + 0.14f * (k % 2)), 0.018f, SolidShape.Box);
            r.Add(SolidShape.Dome, CityLooks.Coral, at + Vector3.down * (0.56f + 0.14f * (k % 2)), new Vector3(0.16f, 0.18f, 0.16f), Quaternion.identity);
            for (int j = 0; j < 4; j++) HomeParts.Bar(r, CityLooks.FlameDeep, at + Vector3.down * (0.58f + 0.14f * (k % 2)), at + Vector3.down * (0.85f + 0.14f * (k % 2)) + HomeParts.Way(90f * j) * 0.08f, 0.02f, SolidShape.Box);
        }
        Row(r, rim, 0.2f, 0.24f, 2, (k, at, _) => HomeParts.Basket(r, at, 0.48f, 0.3f, k == 0 ? CityLooks.Coral : CityLooks.FlameGold, 385 + k), 0.4f);
        var (spear, by) = On(rim, 0.78f, 0f, 0.12f);
        for (int k = 0; k < 3; k++) HomeParts.Bar(r, CityLooks.Drift, spear + by * new Vector3(0.12f * k, 0f, 0.22f), spear + by * new Vector3(0.12f * k, 2f, 0f), 0.035f);
    }
}
