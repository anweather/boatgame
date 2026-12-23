using System;
using System.Collections.Generic;
using UnityEngine;

// How each of the near village's five homes is furnished by who lives in it, laid into the house's recipe in its own frame (x across, z to the door, y up from the floor): the salters' white cones, rakes and the strings of salt crystals their children hang in the light; the flax growers' ceiling of drying hanks, their hackle and seed jars; the rope-maker's wall of coils, the old father's rope chair and his board of knots; the gleaners' lines of shells, their clam basin and pots; the stall-keeper's shelves of things from elsewhere and the knotted cords the village's reckoning is kept in. Everything stands back by the walls.
public static class NearInsides
{
    public static void Lay(KitRecipe r, HomeVillagePlan plan, HomeHut h, HomeRim rim)
    {
        HomeInsides.Beds(r, plan, h);
        foreach (var t in plan.Inside(h.index))
        {
            var p = h.Local(t.at);
            ThingPieces.Put(r, ThingKit.Make(t.kind, t.variation, t.onWall), new Vector3(p.x, t.y - h.floor + ThingPieces.FloorHigh, p.y), ThingPieces.Facing(t.turn - h.doorTo, t.tipped));
        }
        switch (h.index)
        {
            case NearVillage.Salters: Salters(r, rim, h); break;
            case NearVillage.FlaxGrowers: Flax(r, rim, h); break;
            case NearVillage.RopeMaker: Rope(r, rim); break;
            case NearVillage.Gleaners: Gleaners(r, rim); break;
            default: Keeper(r, rim, h); break;
        }
    }

    public static void Coil(KitRecipe r, Vector3 at, float round, float thick, int turns, string look, Quaternion by, int sides = 12)
    {
        r.Begin(KitPart.Lashing, look);
        for (int t = 0; t < turns; t++)
            for (int k = 0; k < sides; k++)
            {
                Vector3 On(int i) => at + by * (HomeParts.Way(360f * i / sides) * (round - 0.25f * thick * (t % 2)) + Vector3.up * (thick * (t + 0.5f)));
                HomeParts.Bar(r, look, On(k), On(k + 1), thick);
            }
        for (int k = 0; k < 3; k++)
        {
            var way = HomeParts.Way(120f * k + 20f) * (round + 0.42f * thick);
            HomeParts.Bar(r, CityLooks.FlameDeep, at + by * (way + Vector3.up * (thick * 0.1f)), at + by * (way + Vector3.up * (thick * (turns - 0.1f))), thick * 0.5f, SolidShape.Box);
        }
    }

    public static void Hank(KitRecipe r, Vector3 hook, float drop, float wide, string look, int seed)
    {
        r.Begin(KitPart.Lashing, look);
        var tie = hook + Vector3.down * (drop * 0.22f);
        HomeParts.Bar(r, look, hook, tie, wide * 0.4f);
        r.Add(SolidShape.Cone, look, tie + Vector3.down * (drop * 0.38f), new Vector3(wide, drop * 0.8f, wide * 0.7f), Quaternion.Euler(0f, 70f * HomeParts.U(seed, 1, 8621), 5f * (HomeParts.U(seed, 2, 8621) - 0.5f)));
        r.Add(SolidShape.Round, CityLooks.FlameDeep, tie, new Vector3(wide * 0.5f, 0.05f, wide * 0.45f), Quaternion.identity);
    }

    static void Salters(KitRecipe r, HomeRim rim, HomeHut h)
    {
        float w = h.wide * 0.5f, d = h.deep * 0.5f;
        HomeInsides.Shelf(r, rim, 0.5f, 1.25f, 2.8f, (k, at) => r.Add(SolidShape.Cone, k == 4 ? CityLooks.Coral : CityLooks.SaltWhite, at + Vector3.up * 0.15f, new Vector3(0.2f, 0.3f + 0.05f * (k % 3), 0.2f), Quaternion.identity), 9);
        HomeInsides.Row(r, rim, 0.24f, 0.29f, 2, (k, at, _) => HomeParts.Basket(r, at, 0.5f, 0.4f, CityLooks.SaltWhite, 610 + k), 0.42f);
        for (int k = 0; k < 3; k++)
        {
            var (at, by) = HomeInsides.On(rim, 0.69f + 0.02f * k, 0f, 0.13f);
            HomeParts.Bar(r, CityLooks.Drift, at + by * Vector3.forward * 0.22f, at + Vector3.up * 1.75f, 0.045f);
            HomeParts.Bar(r, CityLooks.DarkWood, at + by * new Vector3(-0.32f, 1.75f, 0f), at + by * new Vector3(0.32f, 1.75f, 0f), 0.09f, SolidShape.Box);
        }
        for (int k = 0; k < 13; k++)
        {
            float x = -w * 0.55f + w * 1.1f * k / 12f, l = 0.22f + 0.34f * HomeParts.U(61, k, 8631);
            HomeParts.Bar(r, CityLooks.Linen, new Vector3(x, 2.24f, d * 0.55f), new Vector3(x, 2.24f - l, d * 0.55f), 0.014f, SolidShape.Box);
            r.Add(SolidShape.Box, k % 4 == 1 ? CityLooks.PanSky : CityLooks.SaltWhite, new Vector3(x, 2.2f - l, d * 0.55f), Vector3.one * (0.07f + 0.04f * (k % 3)), Quaternion.Euler(35f, 45f + 20f * k, 0f));
        }
        HomeInsides.Hanging(r, rim, 0.36f, 1.95f, 1.5f, 0.95f, CityLooks.FlaxBlue, CityLooks.SaltWhite);
        HomeInsides.Row(r, rim, 0.79f, 0.79f, 1, (_, at, _) => HomeParts.Jar(r, at, 0.5f, 0.66f, CityLooks.OldPlait, 615), 0.4f);
    }

    static void Flax(KitRecipe r, HomeRim rim, HomeHut h)
    {
        for (int row = 0; row < 3; row++)
        {
            float z = -0.95f + 0.75f * row, half = 2.05f - 0.25f * Mathf.Abs(row - 1);
            HomeParts.Bar(r, CityLooks.Drift, new Vector3(-half, 2.62f, z), new Vector3(half, 2.62f, z), 0.06f);
            for (int k = 0; k < 8; k++)
            {
                float x = Mathf.Lerp(-half, half, (k + 0.5f) / 8f);
                if (new Vector2(x, z).magnitude < 0.75f) continue;
                Hank(r, new Vector3(x, 2.62f, z), 0.62f + 0.12f * (k % 3), 0.2f, k % 5 == 2 ? CityLooks.LeafLight : k % 2 == 0 ? CityLooks.HomeStraw : CityLooks.Linen, 620 + row * 9 + k);
            }
        }
        var (at, by) = HomeInsides.On(rim, 0.24f, 0f, 0.6f);
        foreach (float s in new[] { -0.4f, 0.4f }) HomeParts.Bar(r, CityLooks.DarkWood, at + by * new Vector3(s, 0f, 0f), at + by * new Vector3(s, 0.55f, 0f), 0.09f);
        StiltParts.Slat(r, CityLooks.TreeBark, at + by * new Vector3(-0.6f, 0.58f, 0f), at + by * new Vector3(0.6f, 0.58f, 0f), 0.3f, 0.07f, Vector3.up);
        for (int k = 0; k < 18; k++) HomeParts.Bar(r, CityLooks.Coral, at + by * new Vector3(-0.2f + 0.05f * (k % 9), 0.6f, -0.05f + 0.1f * (k / 9)), at + by * new Vector3(-0.2f + 0.05f * (k % 9), 0.78f, -0.05f + 0.1f * (k / 9)), 0.016f, SolidShape.Box);
        Hank(r, at + by * new Vector3(0.42f, 1.05f, 0.05f), 0.6f, 0.2f, CityLooks.Linen, 655);
        HomeInsides.Row(r, rim, 0.7f, 0.79f, 3, (k, p, _) => HomeParts.Jar(r, p, 0.42f - 0.05f * k, 0.56f, k == 1 ? CityLooks.GourdSkin : CityLooks.OldPlait, 640 + k), 0.38f);
        HomeInsides.Shelf(r, rim, 0.31f, 1.3f, 1.3f, (k, p) => { if (k % 2 == 0) HomeParts.Bush(r, p, new Vector3(0.24f, 0.28f, 0.24f), CityLooks.FlaxBlue, 645 + k); else r.Add(SolidShape.Dome, CityLooks.DarkWood, p + Vector3.up * 0.05f, new Vector3(0.22f, 0.1f, 0.22f), Quaternion.Euler(180f, 0f, 0f)); }, 5);
        HomeInsides.Garland(r, rim.At(rim.length * 0.4f, 1.95f, -0.12f), rim.At(rim.length * 0.6f, 1.95f, -0.12f), 0.2f, 16, CityLooks.FlaxBlue, CityLooks.Linen, CityLooks.FlaxBlue);
        _ = h;
    }

    static void Rope(KitRecipe r, HomeRim rim)
    {
        for (int k = 0; k < 9; k++)
        {
            var (at, by) = HomeInsides.On(rim, 0.2f + 0.055f * k, k % 2 == 0 ? 1.5f : 1.15f, 0.12f);
            float thick = 0.03f + 0.008f * k;
            Coil(r, at, 0.24f + 0.02f * (k % 3), thick, 3, k % 3 == 1 ? CityLooks.Linen : CityLooks.Rope, by * Quaternion.Euler(90f, 0f, 0f), 10);
            HomeParts.Bar(r, CityLooks.DarkWood, at + Vector3.up * 0.24f - by * Vector3.forward * 0.08f, at + Vector3.up * 0.27f + by * Vector3.forward * 0.18f, 0.045f);
        }
        var (board, on) = HomeInsides.On(rim, 0.755f, 1.3f, 0.16f);
        StiltParts.Slat(r, CityLooks.TreeBark, board + on * new Vector3(-0.75f, 0f, 0f), board + on * new Vector3(0.75f, 0f, 0f), 0.9f, 0.05f, on * Vector3.forward);
        for (int k = 0; k < 12; k++)
        {
            var p = board + on * new Vector3(-0.62f + 0.25f * (k % 6), 0.2f - 0.42f * (k / 6), 0.06f);
            string look = k == 7 ? CityLooks.FlameDeep : CityLooks.Linen;
            r.Add(SolidShape.Round, look, p, new Vector3(0.12f, 0.1f, 0.08f), Quaternion.Euler(0f, 0f, 40f * k));
            HomeParts.Bar(r, look, p + on * new Vector3(-0.1f, 0.08f, 0f), p + on * new Vector3(0.1f, -0.09f, 0f), 0.035f);
            HomeParts.Bar(r, look, p + on * new Vector3(0.09f, 0.09f, 0f), p + on * new Vector3(-0.08f, -0.1f, 0f), 0.035f);
        }
        var (chair, to) = HomeInsides.On(rim, 0.86f, 0f, 0.62f);
        foreach (float s in new[] { -0.3f, 0.3f })
        {
            HomeParts.Bar(r, CityLooks.DarkWood, chair + to * new Vector3(s, 0f, 0.28f), chair + to * new Vector3(s, 1.15f, -0.32f), 0.07f);
            HomeParts.Bar(r, CityLooks.DarkWood, chair + to * new Vector3(s, 0f, -0.25f), chair + to * new Vector3(s, 0.55f, 0.32f), 0.07f);
        }
        for (int k = 0; k < 6; k++) HomeParts.Bar(r, k == 2 ? CityLooks.FlameDeep : CityLooks.Linen, chair + to * new Vector3(-0.3f, 0.42f + 0.02f * k, 0.2f - 0.08f * k), chair + to * new Vector3(0.3f, 0.42f + 0.02f * k, 0.2f - 0.08f * k), 0.06f);
        for (int k = 0; k < 4; k++) HomeParts.Bar(r, CityLooks.Linen, chair + to * new Vector3(-0.3f, 0.62f + 0.15f * k, -0.06f - 0.075f * k), chair + to * new Vector3(0.3f, 0.62f + 0.15f * k, -0.06f - 0.075f * k), 0.06f);
        HomeInsides.Row(r, rim, 0.67f, 0.7f, 2, (k, at, _) => HomeParts.Basket(r, at, 0.46f, 0.36f, k == 0 ? CityLooks.HomeStraw : CityLooks.FlameDeep, 660 + k), 0.4f);
    }

    static void Gleaners(KitRecipe r, HomeRim rim)
    {
        for (int k = 0; k < 3; k++) HomeInsides.Garland(r, rim.At(rim.length * (0.2f + 0.19f * k), 2.05f, -0.12f), rim.At(rim.length * (0.36f + 0.19f * k), 2.05f, -0.12f), 0.3f, 14, CityLooks.Coral, CityLooks.PanSky, CityLooks.Stockfish, CityLooks.OldCoral);
        var (clam, by) = HomeInsides.On(rim, 0.25f, 0f, 0.62f);
        NearIsleFinds.Clam(r, clam, by, 0.55f, CityLooks.Tidepool, 670);
        HomeInsides.Shelf(r, rim, 0.5f, 1.2f, 1.7f, (k, at) => r.Add(k % 2 == 0 ? SolidShape.Cone : SolidShape.Dome, k % 3 == 0 ? CityLooks.Coral : k % 3 == 1 ? CityLooks.FlameDeep : CityLooks.OldCoral, at + Vector3.up * 0.09f, new Vector3(0.22f, 0.2f, 0.18f), Quaternion.Euler(12f * k, 50f * k, 14f)), 8, CityLooks.Drift);
        foreach (int k in new[] { 0, 1 }) StiltParts.CrabPot(r, HomeInsides.On(rim, 0.69f + 0.055f * k, 0f, 0.42f).at, 0.5f, 40f * k, 675 + k);
        for (int k = 0; k < 4; k++)
        {
            var (at, on) = HomeInsides.On(rim, 0.36f + 0.015f * k, 0f, 0.12f);
            HomeParts.Bar(r, CityLooks.Drift, at + on * Vector3.forward * 0.22f, at + Vector3.up * (1.7f + 0.1f * k), 0.04f);
            if (k > 1) HomeParts.Bar(r, CityLooks.DarkWood, at + Vector3.up * (1.7f + 0.1f * k), at + on * new Vector3(0.14f, 1.62f + 0.1f * k, 0.1f), 0.035f);
        }
    }

    static void Keeper(KitRecipe r, HomeRim rim, HomeHut h)
    {
        float w = h.wide * 0.5f, d = h.deep * 0.5f;
        HomeInsides.Shelf(r, rim, 0.5f, 1.45f, 2.6f, (k, at) => Far(r, k, at), 8);
        HomeInsides.Shelf(r, rim, 0.5f, 0.95f, 2.6f, (k, at) => Far(r, k + 3, at), 8);
        for (int k = 0; k < 15; k++)
        {
            float x = -w * 0.62f + 0.13f * k, l = 0.55f + 0.5f * HomeParts.U(68, k, 8641), z = d * 0.52f;
            string look = k % 5 == 0 ? CityLooks.FlaxBlue : k % 7 == 3 ? CityLooks.FlameDeep : CityLooks.Linen;
            HomeParts.Bar(r, look, new Vector3(x, 2.2f, z), new Vector3(x + 0.02f, 2.2f - l, z), 0.024f);
            for (int n = 0; n < 2 + k % 4; n++) HomeParts.Ball(r, look, new Vector3(x, 2.05f - 0.13f * n, z), new Vector3(0.065f, 0.06f, 0.065f));
        }
        HomeParts.Bar(r, CityLooks.DarkWood, new Vector3(-w * 0.7f, 2.2f, d * 0.52f), new Vector3(w * 0.1f, 2.2f, d * 0.52f), 0.05f);
        HomeVillageKit.Chest(r, new Vector3(w * 0.68f, 0f, -d * 0.2f), 90f);
        HomeInsides.Hanging(r, rim, 0.77f, 1.95f, 1.2f, 1f, CityLooks.Saffron, CityLooks.Indigo);
        HomeInsides.Row(r, rim, 0.24f, 0.24f, 1, (_, at, _) => HomeParts.Jar(r, at, 0.5f, 0.68f, CityLooks.GourdSkin, 685), 0.42f);
    }

    static void Far(KitRecipe r, int k, Vector3 at)
    {
        switch (k % 8)
        {
            case 0: HomeParts.Ball(r, CityLooks.GlassGreen, at + Vector3.up * 0.13f, Vector3.one * 0.24f); break;
            case 1: r.Add(SolidShape.Box, CityLooks.OldRed, at + Vector3.up * 0.09f, new Vector3(0.26f, 0.16f, 0.2f), Quaternion.Euler(0f, 14f, 0f)); break;
            case 2: HomeParts.Lathe(new Grown(r), at, new[] { new Vector2(0.07f, 0f), new Vector2(0.12f, 0.1f), new Vector2(0.05f, 0.2f), new Vector2(0.075f, 0.28f) }, 1f, 10, CityLooks.Indigo); break;
            case 3: r.Add(SolidShape.Cone, CityLooks.OldBone, at + Vector3.up * 0.16f, new Vector3(0.1f, 0.34f, 0.1f), Quaternion.Euler(0f, 0f, 14f)); break;
            case 4: r.Add(SolidShape.Smooth, CityLooks.Copper, at + Vector3.up * 0.1f, new Vector3(0.18f, 0.2f, 0.18f), Quaternion.identity); break;
            case 5: r.Add(SolidShape.Dome, CityLooks.BlackGlass, at + Vector3.up * 0.06f, new Vector3(0.2f, 0.14f, 0.15f), Quaternion.Euler(0f, 40f, 0f)); break;
            case 6: Coil(r, at, 0.1f, 0.03f, 4, CityLooks.HullTar, Quaternion.identity, 8); break;
            default: HomeParts.Ball(r, CityLooks.GourdSkin, at + Vector3.up * 0.12f, new Vector3(0.2f, 0.24f, 0.2f)); break;
        }
    }
}
