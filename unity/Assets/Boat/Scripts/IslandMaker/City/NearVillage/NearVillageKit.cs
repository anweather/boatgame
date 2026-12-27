using System;
using System.Collections.Generic;
using UnityEngine;

// The near village's buildings: the home village's round and long houses (HomeVillageKit) in this isle's dress, their thatch silvered by salt and roped down against the wind with a coral stone at each rope's end, a band and a curtain by the household's trade, furnished by NearInsides; and the hammock house by the landing where a crew sleeps, a long roof open on every side with six hammocks of the village's own rope, a lamp and a shelf, its seaward side a net to lean on.
public static class NearVillageKit
{
    public const string Round = "roped round house", Long = "roped long house", Hammocks = "hammock house";
    public static readonly string[] Kinds = { Round, Long, Hammocks };
    public const int Berths = 6;
    const float RopeEvery = 1.5f;

    public static string KindOf(HomeHut h) => h.Round ? Round : Long;

    public static string BandOf(HomeTrade t) => t switch
    {
        HomeTrade.Salter => CityLooks.SaltWhite,
        HomeTrade.FlaxGrower => CityLooks.FlaxBlue,
        HomeTrade.RopeMaker => CityLooks.FlameDeep,
        HomeTrade.Gleaner => CityLooks.Coral,
        _ => CityLooks.Saffron,
    };

    static readonly HomeStyle Style = new()
    {
        band = BandOf,
        lined = true,
        curtain = t => t is HomeTrade.StallKeeper ? CityLooks.Saffron : t is HomeTrade.RopeMaker ? CityLooks.Linen : CityLooks.FlaxBlue,
        age = h => 1.0f + 0.16f * h.age,
        roofed = RopedDown,
        inside = NearInsides.Lay,
    };

    public static KitRecipe Make(SettlementBuilding b, Func<Vector2, float> below = null) => Make(b, NearVillageMade.Plan, below);

    public static KitRecipe Make(SettlementBuilding b, HomeVillagePlan plan, Func<Vector2, float> below)
    {
        if (b.kit != Hammocks) return HomeVillageKit.House(b, plan, Style, below);
        var c = new KitRecipe("plain", b.kit, BuildingRole.Works, true, 0f, 0f, 17) { floor = 0f };
        HammockHouse(c, p => below?.Invoke(new Vector2(b.wide * 0.5f - p.x, b.deep * 0.5f - p.y)) ?? 0f);
        return HomeVillageKit.Turned(c, b.wide, b.deep);
    }

    static void RopedDown(KitRecipe r, HomeRoof roof)
    {
        int n = Mathf.RoundToInt(roof.rim.length / RopeEvery);
        r.Begin(KitPart.Lashing, CityLooks.Rope);
        for (int k = 0; k < n; k++)
        {
            float run = roof.rim.length * (k + 0.5f) / n;
            Vector3 was = roof.At(run, 0.92f, 0.2f);
            foreach (float v in new[] { 0.7f, 0.48f, 0.28f, 0.1f, 0f })
            {
                var next = roof.At(run, v, 0.17f);
                HomeParts.Bar(r, CityLooks.Linen, was, next, 0.05f, SolidShape.Box);
                was = next;
            }
            var end = was + Vector3.down * (0.42f + 0.16f * HomeParts.U(roof.seed, k, 8601));
            HomeParts.Bar(r, CityLooks.Linen, was, end, 0.035f, SolidShape.Box);
            HomeParts.Ball(r, k % 3 == 0 ? CityLooks.Coral : CityLooks.OldCoral, end + Vector3.down * 0.1f, new Vector3(0.26f, 0.28f, 0.22f));
        }
        for (int ring = 0; ring < 2; ring++)
        {
            float v = ring == 0 ? 0.22f : 0.56f;
            int m = Mathf.Max(12, Mathf.RoundToInt(roof.rim.length / 1.1f));
            for (int k = 0; k < m; k++) HomeParts.Bar(r, CityLooks.Linen, roof.At(roof.rim.length * k / m, v, 0.17f), roof.At(roof.rim.length * (k + 1) / m, v, 0.17f), 0.045f, SolidShape.Box);
        }
    }

    static void HammockHouse(KitRecipe r, Func<Vector2, float> under)
    {
        const float top = 2.62f, w = NearVillageMade.HammocksWide * 0.5f, d = NearVillageMade.HammocksDeep * 0.5f;
        const int seed = 57;
        var rim = new HomeRim(w, d, 0.9f);
        var roof = HomeVillageKit.RoofOver(rim, top, 0.95f, 0.95f, 0.75f, 0.5f, 1.05f, seed, true);
        roof.Lay(r);
        RopedDown(r, roof);
        HomeVillageKit.Finial(r, roof, HomeTrade.Gleaner, seed);
        HomeParts.Ring(r, CityLooks.Drift, rim, top, 0.15f);
        r.Begin(KitPart.Post, CityLooks.TreeBark);
        for (int i = 0; i <= Berths; i++)
            foreach (float z in new[] { -d + 0.12f, d - 0.12f })
            {
                float x = -w + 0.15f + (2f * w - 0.3f) * i / Berths;
                if (z > 0f && i == Berths / 2) continue;
                HomeParts.Bar(r, CityLooks.TreeBark, new Vector3(x, under(new Vector2(x, z)) - 0.35f, z), new Vector3(x, top, z), 0.19f);
                r.Add(SolidShape.Round, i % 2 == 0 ? CityLooks.FlameDeep : CityLooks.Linen, new Vector3(x, top - 0.22f, z), new Vector3(0.26f, 0.2f, 0.26f), Quaternion.identity);
            }
        foreach (float z in new[] { -d + 0.2f, 0f, d - 0.2f }) HomeParts.Bar(r, CityLooks.TreeBark, new Vector3(-w - 0.3f, -0.24f, z), new Vector3(w + 0.3f, -0.24f, z), 0.17f);
        r.Begin(KitPart.Decking, CityLooks.Drift);
        int n = Mathf.RoundToInt((2f * d + 0.7f) / 0.25f);
        for (int k = 0; k < n; k++)
        {
            float z = -d - 0.35f + (k + 0.5f) * (2f * d + 0.7f) / n, half = w + 0.28f + 0.09f * HomeParts.U(seed, k, 8611);
            StiltParts.Slat(r, HomeParts.U(seed, k, 8613) < 0.25f ? CityLooks.WornPlank : CityLooks.Drift, new Vector3(-half, -0.09f, z), new Vector3(half, -0.09f, z), 0.235f, 0.165f, Vector3.up);
        }
        foreach (float x in new[] { -w * 0.5f, 0f, w * 0.5f }) HomeParts.Bar(r, CityLooks.DarkWood, new Vector3(x, top + 0.02f, -d), new Vector3(x, top + 0.02f, d), 0.14f);
        string[] stripes = { CityLooks.FlaxBlue, CityLooks.FlameDeep, CityLooks.Saffron, CityLooks.FlaxBlue, CityLooks.Linen, CityLooks.FlameDeep };
        float bay = (2f * w - 0.3f) / Berths;
        for (int i = 0; i < Berths; i++)
        {
            float x = -w + 0.15f + bay * (i + 0.5f), lift = i % 2 == 0 ? 0f : 0.12f, swing = i is 2 or 3 ? 0.42f * (i == 2 ? -1f : 1f) : 0f;
            VillageLayer.Hammock(r, new Vector3(x + swing, 1.66f + lift, d - 0.16f), new Vector3(x + swing * 0.4f, 1.66f + lift, -d + 0.16f), stripes[i], 2.7f);
            r.rests.Add(new KitRest(new Vector3(x + swing * 0.7f, 0.62f + lift, 0f), 0f, RestPose.Slung, 1, "hammock"));
        }
        foreach (float z in new[] { -d + 0.12f, d - 0.12f })
            foreach (float s in new[] { -1f, 1f })
                if (z < 0f) HomeParts.Bar(r, CityLooks.Drift, new Vector3(0f, 1.76f, z), new Vector3(s * w, 1.76f, z), 0.1f);
                else HomeParts.Bar(r, CityLooks.Drift, new Vector3(s * bay * 0.95f, 1.76f, z), new Vector3(s * w, 1.76f, z), 0.1f);
        for (int s = -1; s <= 1; s += 2) HomeParts.Net(r, new Vector3(s < 0 ? -w : 0.05f, 0.95f, -d + 0.1f), new Vector3(s < 0 ? -0.05f : w, 0.95f, -d + 0.1f), 0.85f, 0.03f, 70 + s, 0.24f);
        foreach (float x in new[] { -w * 0.55f, w * 0.55f }) HomeParts.Lamp(r, new Vector3(x, top - 0.05f, d - 0.9f), 0.32f, (int)(x * 3f) + 20, 1.15f);
        HomeParts.Lamps(r, new Vector3(-w - 0.5f, top - 0.1f, -d - 0.5f), new Vector3(w + 0.5f, top - 0.1f, -d - 0.5f), 0.12f, 5, 83, false);
        foreach (float s in new[] { -1f, 1f })
        {
            float x = s * (w - 0.35f);
            HomeParts.Jar(r, new Vector3(x, 0f, d - 0.75f), 0.44f, 0.6f, CityLooks.OldPlait, 90 + (int)s);
        }
        HomeParts.Basket(r, new Vector3(-w + 0.4f, 0f, 0f), 0.44f, 0.32f, CityLooks.Linen, 93);
        HomeParts.Basket(r, new Vector3(w - 0.4f, 0f, 0.1f), 0.44f, 0.32f, CityLooks.LeafLight, 94);
        float low = under(new Vector2(0f, d + 0.8f));
        if (low < -0.2f) StiltParts.Slat(r, CityLooks.WornPlank, new Vector3(-0.8f, low * 0.5f, d + 0.55f), new Vector3(0.8f, low * 0.5f, d + 0.55f), 0.42f, 0.12f, Vector3.up);
        r.Door(0f, 1.3f, 1.95f, d, 0f);
        r.Room(new Vector3(-0.5f, 0f, 0.4f), new Vector3(0.5f, 1.9f, d - 0.3f), false);
        r.Block(SolidShape.Prism, CityLooks.HomeGrey, new Vector3(-w - 0.8f, roof.eaves, -d - 0.8f), new Vector3(w + 0.8f, roof.eaves + roof.rise, d + 0.8f));
    }
}
