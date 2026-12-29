using System;
using System.Linq;
using UnityEngine;

// The shops, the inn and the small works of a city under great caps (#1794), of the same soft shape as its houses (CapCityKit): one round room each with a real door, walked into, its trade's own pieces inside from the kit, its trade's thing hung out on a bracket, and beside the door what one smells or sees it by: dyed cloth between two stalks, a stalk with a great lantern cap, an oven and its flue, eels on a rail over a tub, the inn's second room up in its cap.
public static class CapCityShops
{
    const string Flesh = CapGrowth.Flesh, Shelf = CapGrowth.Shelf, Puff = CapGrowth.Puff, Tuff = CapGrowth.Tuff, Lilac = CapGrowth.Lilac, Dye = CapGrowth.Dye, Lantern = CapGrowth.Lantern;
    const float Front = -Mathf.PI * 0.5f, Floor = 0.16f, Thick = 0.2f, Half = 0.55f, DoorHigh = 2.1f, DoorThick = 0.62f;

    static readonly (string type, string sign, string thing, SolidShape shape, Vector3 size, string[] inside, Action<KitRecipe, Grown, WallForm, int> trade)[] All =
    {
        ("lantern seller", "a glowing cap", Lantern, SolidShape.Dome, new Vector3(0.35f, 0.2f, 0.35f), new[] { "lantern cap", "tuff niche", "lantern cap" }, Lanterns),
        ("dyer", "a cloth", Dye, SolidShape.Box, new Vector3(0.4f, 0.6f, 0.03f), new[] { "tuff niche", "mushroom table", "puffball pouffe" }, Cloths),
        ("flour seller", "a loaf", Puff, SolidShape.Dome, new Vector3(0.45f, 0.25f, 0.3f), new[] { "quern", "spore sieve", "mushroom table" }, Oven),
        ("eel seller", "an eel", Puff, SolidShape.Round, new Vector3(0.08f, 0.5f, 0.08f), new[] { "mushroom table", "tuff niche", "puffball pouffe" }, Eels),
        ("inn", "a cup", Tuff, SolidShape.Round, new Vector3(0.2f, 0.25f, 0.2f), new[] { "mushroom table", "tuff stove", "mushroom table", "puffball pouffe", "puffball pouffe" }, (_, _, _, _) => { }),
        ("workshop", null, null, SolidShape.Box, default, new[] { "tuff niche", "mushroom table", "quern" }, Sorted),
        ("lantern works", null, null, SolidShape.Box, default, new[] { "lantern cap", "mushroom table", "lantern cap", "tuff niche" }, Lanterns),
    };

    public static KitRecipe Of(string type, float wide, float deep, int seed)
    {
        if (type is "spore store" or "spore mill" or "dye house") return Works(type, wide, deep, seed);
        var a = Array.Find(All, s => s.type == type);
        if (a.type == null) return null;
        bool inn = type == "inn";
        var r = new KitRecipe("cap", type, a.sign == null ? BuildingRole.Works : BuildingRole.Shop, true, wide, deep, seed, new KitVariant(seed % KitVariant.Count)) { dressed = true, floor = Floor, sign = a.sign };
        var g = new Grown(r);
        float across = (wide - 1.4f) * 0.5f, back = (deep - 1.7f) * 0.5f, high = Floor + (inn ? 4.9f : 2.8f);
        var w = new WallForm { at = new Vector3(wide * 0.5f, 0f, deep * 0.5f + 0.25f), across = across, deep = back, square = 2.8f, low = 0f, high = high, thick = Thick, belly = 0.05f, flare = 0.07f, number = seed, sides = 20, rows = inn ? 6 : 4, look = Flesh, inside = Flesh, insideFoot = CapGrowth.WornFlesh };
        CapCityKit.Walled(g, w, new[] { new WallHole { angle = Front, half = Half, low = Floor, high = Floor + DoorHigh, frame = Shelf } });
        CapCityKit.Eye(r, g, w, Front + 0.8f, Floor + 1.4f, 0.3f, true);
        CapCityKit.Eye(r, g, w, Front - 0.8f, Floor + 1.4f, 0.3f, true);
        if (inn)
            foreach (float turn in new[] { -0.5f, 0.5f, 1.6f }) CapCityKit.Eye(r, g, w, Front + turn, Floor + 3.7f, 0.32f, true);
        CapCityKit.Roofed(r, g, w, Mathf.Max(across, back), inn ? 1.25f : 0.95f, inn ? 2.3f : 1.7f, seed);
        TheRoom(r, g, w, across, back, high, a.inside);
        if (a.sign != null) KitBuildings.Sign(r, Shelf, Shelf, a.thing, new Vector3(w.at.x + 0.75f, Floor + 2.45f, w.at.z - back - 0.35f), 1f, a.shape, a.size);
        a.trade(r, g, w, seed);
        CapCityBark.Lantern(r, g, CapGrowth.OnWall(w, Front - 0.42f, Floor + 2.6f, 0.42f), 0.3f);
        r.Block(SolidShape.Round, Flesh, new Vector3(w.at.x - across, 0f, w.at.z - back), new Vector3(w.at.x + across, high, w.at.z + back));
        return r;
    }

    static KitRecipe Works(string type, float wide, float deep, int seed)
    {
        var r = new KitRecipe("cap", type, type == "spore store" ? BuildingRole.Store : BuildingRole.Works, false, wide, deep, seed, new KitVariant(seed % KitVariant.Count)) { dressed = true };
        var g = new Grown(r);
        float mid = wide * 0.5f;
        if (type == "spore store")
        {
            Body(r, g, new Vector3(mid, 0f, 4.4f), wide * 0.5f - 1.5f, 3.1f, 1f, 2.3f, seed, true);
            Body(r, g, new Vector3(mid, 0f, deep - 4.6f), wide * 0.5f - 1.2f, 4.3f, 1.1f, 2.8f, seed + 1, false);
        }
        if (type == "spore mill")
        {
            Body(r, g, new Vector3(mid, 0f, 3.6f), wide * 0.5f - 1.3f, 2.7f, 0.9f, 1.8f, seed, true);
            Body(r, g, new Vector3(mid + 0.6f, 0f, deep - 2.5f), 1.5f, 6.6f, 0.8f, 1.6f, seed + 1, false);
        }
        if (type != "dye house") return r;
        Body(r, g, new Vector3(mid - 1f, 0f, deep - 3.2f), 2.1f, 2.8f, 0.9f, 1.7f, seed, true);
        foreach (float x in new[] { mid - 2.4f, mid, mid + 2.4f })
        {
            KitParts.Tub(r, Tuff, new Vector3(x, 0f, 1.7f), 1.7f, 0.7f);
            CapGrowth.Boulder(g, new Vector3(x, 0.62f, 1.7f), new Vector3(0.72f, 0.05f, 0.72f), 0f, seed, Dye, 9, 2);
        }
        foreach (float x in new[] { mid - 3.4f, mid + 3.4f }) g.Tube(new[] { new Vector3(x, -0.2f, 3.3f), new Vector3(x, 4.2f, 3.4f) }, _ => 0.09f, 5, (_, _) => Flesh);
        CapLandingKit.Cloth(g, new Vector3(mid - 3.4f, 4f, 3.4f), new Vector3(mid + 3.4f, 4f, 3.4f), 1.9f, Dye, seed);
        return r;
    }

    static void Body(KitRecipe r, Grown g, Vector3 at, float round, float high, float over, float rise, int seed, bool door)
    {
        const float foot = 0.8f;
        var w = new WallForm { at = at, across = round, deep = round, square = 2.2f, low = foot, high = high, belly = 0.06f, flare = 0.09f, number = seed, sides = 18, rows = high > 5f ? 5 : 3, look = Flesh };
        g.Tube(new[] { at - Vector3.up * 0.5f, at + Vector3.up * (foot + 0.05f) }, t => round * (1.2f - 0.08f * t), 14, (_, _) => Tuff, (a, _) => 1f + 0.03f * CapGrowth.Wave(a, seed, 3, 7));
        CapCityKit.Walled(g, w, Array.Empty<WallHole>());
        if (door)
        {
            CapGrowth.Bracket(g, CapGrowth.OnWall(w, Front, foot + 1.9f, -0.05f), 180f, 1.9f, 0.9f, 0.2f, seed, 0f, false, Shelf, 6, 2);
            r.Box(CityLooks.ShelfBoards, at + new Vector3(-0.7f, 0f, -round * 1.17f - 0.02f), at + new Vector3(0.7f, foot + 1.75f, -round * 0.9f));
            r.Door(at.x, 1.4f, foot + 1.7f, at.z - round * 1.18f, 0.02f);
        }
        CapCityKit.Eye(r, g, w, Front + 0.9f, high - 1.1f, 0.3f, true);
        CapCityKit.Eye(r, g, w, Front - 0.9f, high - 1.1f, 0.3f, seed % 2 == 0);
        CapCityKit.Roofed(r, g, w, round, over, rise, seed);
        r.Block(SolidShape.Round, Flesh, at - new Vector3(round, 0f, round), at + new Vector3(round, high, round));
    }

    static void TheRoom(KitRecipe r, Grown g, WallForm w, float across, float back, float high, string[] inside)
    {
        r.Begin(KitPart.Footing, Tuff);
        r.Add(SolidShape.Round, Tuff, new Vector3(w.at.x, Floor * 0.5f - 0.02f, w.at.z), new Vector3(across * 2f + 0.4f, Floor, back * 2f + 0.4f), Quaternion.identity);
        r.Box(Tuff, new Vector3(w.at.x - 0.8f, 0f, w.at.z - back - 0.7f), new Vector3(w.at.x + 0.8f, Floor * 0.9f, w.at.z - back + 0.15f));
        float face = w.at.z - back - 0.12f, front = w.at.z - back + DoorThick, wide = across - Thick - 0.45f, deep = back - Thick - 0.1f;
        r.Door(w.at.x, Half * 2f, DoorHigh - 0.05f, face, Floor);
        r.Threshold(new Vector3(w.at.x - Half + 0.05f, Floor, face), new Vector3(w.at.x + Half - 0.05f, Floor + DoorHigh - 0.06f, front), face);
        r.Room(new Vector3(w.at.x - wide, Floor, front), new Vector3(w.at.x + wide, Floor + 2.35f, w.at.z + deep));
        r.Within = true;
        TimberParts.Hang(r, Shelf, w.at.x, w.at.z - back + Thick + 0.1f, Half * 2f - 0.03f, DoorHigh - 0.1f, Floor, face, 1, false);
        r.Within = false;
        g.within = true;
        g.Sheet(20, 1, (i, j) => j == 0 ? w.at + Vector3.up * (Floor + 0.012f) : CapGrowth.OnWall(w, i * Mathf.PI * 0.1f, Floor + 0.012f, -Thick * 0.5f), (_, _) => Lilac, true, true);
        g.within = false;
        r.Inside = true;
        for (int k = 0; k < inside.Length; k++)
        {
            float a = Mathf.PI * (0.12f + 0.76f * (k + 0.5f) / inside.Length);
            r.Place(CapKit.Piece(inside[k]), w.at.x + Mathf.Cos(a) * (wide - 0.2f), w.at.z + Mathf.Sin(a) * (deep - 0.55f), 180f + 90f - a * Mathf.Rad2Deg);
        }
        r.Inside = false;
        r.Glow(SolidShape.Dome, Lantern, new Vector3(w.at.x, Floor + 2.3f, w.at.z), Vector3.one * 0.35f, Quaternion.identity);
    }

    static void Sorted(KitRecipe r, Grown g, WallForm w, int seed)
    {
        float z = w.at.z - w.deep - 0.3f;
        for (int k = 0; k < 5; k++) g.Tube(new[] { new Vector3(w.at.x + 0.9f + 0.16f * k, 0f, z - 0.25f), new Vector3(w.at.x + 0.95f + 0.2f * k, 1.5f + 0.25f * (k % 3), z + 0.2f) }, _ => 0.055f, 5, (_, _) => k % 2 == 0 ? Shelf : Flesh);
        CapGrowth.Boulder(g, new Vector3(w.at.x - 1.3f, 0.2f, z), new Vector3(0.35f, 0.3f, 0.3f), 20f, seed, Tuff, 8, 5);
        CapGrowth.Boulder(g, new Vector3(w.at.x - 1.75f, 0.14f, z + 0.15f), new Vector3(0.24f, 0.2f, 0.26f), 70f, seed + 1, Tuff, 8, 5);
    }

    static void Lanterns(KitRecipe r, Grown g, WallForm w, int seed)
    {
        var foot = new Vector3(w.at.x - w.across - 0.1f, 0f, w.at.z - w.deep + 0.1f);
        CapGrowth.Little(g, foot, 5.6f, 1.05f, seed, Lantern, false);
        r.Glow(SolidShape.Dome, Lantern, foot + Vector3.up * 5.2f, Vector3.one * 1.7f, Quaternion.identity);
        for (int k = 0; k < 4; k++) CapCityBark.Lantern(r, g, CapGrowth.OnWall(w, Front + 0.5f + 0.22f * k, Floor + 2.5f, 0.35f), 0.3f + 0.12f * (k % 2), 0.15f);
    }

    static void Cloths(KitRecipe r, Grown g, WallForm w, int seed)
    {
        float z = w.at.z - w.deep - 0.15f;
        foreach (int hand in new[] { -1, 1 })
        {
            float x = w.at.x + hand * (w.across - 0.1f), from = w.at.x + hand * 0.9f;
            g.Tube(new[] { new Vector3(x, -0.1f, z), new Vector3(x, 3.5f, z) }, _ => 0.07f, 5, (_, _) => Flesh);
            CapGrowth.Rope(g, new Vector3(x, 3.3f, z), new Vector3(from, 3.2f, z + 0.3f), 0.1f, 0.03f, 4);
            CapLandingKit.Cloth(g, new Vector3(x, 3.3f, z), new Vector3(from, 3.2f, z + 0.3f), 1.5f + 0.4f * hand, hand < 0 ? Dye : CityLooks.Madder, seed + hand);
        }
    }

    static void Oven(KitRecipe r, Grown g, WallForm w, int seed)
    {
        var at = new Vector3(w.at.x + w.across + 0.05f, 0f, w.at.z + 0.3f);
        CapGrowth.Boulder(g, at + Vector3.up * 0.55f, new Vector3(0.62f, 0.9f, 0.85f), 0f, seed, Tuff, 9, 5);
        g.Tube(new[] { at + new Vector3(0f, 0.8f, 0.5f), at + new Vector3(0.05f, 4.4f, 0.45f) }, t => 0.27f - 0.08f * t, 7, (_, _) => Tuff);
        r.Glow(SolidShape.Box, Lantern, at + new Vector3(0f, 0.6f, -0.82f), new Vector3(0.4f, 0.3f, 0.08f), Quaternion.identity);
    }

    static void Eels(KitRecipe r, Grown g, WallForm w, int seed)
    {
        float z = w.at.z - w.deep - 0.35f, x0 = w.at.x + 0.75f, x1 = w.at.x + w.across + 0.1f;
        KitParts.Tub(r, Tuff, new Vector3((x0 + x1) * 0.5f, 0f, z + 0.1f), 0.95f, 0.55f);
        foreach (float x in new[] { x0, x1 }) g.Tube(new[] { new Vector3(x, -0.1f, z - 0.15f), new Vector3(x, 2.1f, z - 0.15f) }, _ => 0.05f, 5, (_, _) => Shelf);
        g.Tube(new[] { new Vector3(x0, 2.05f, z - 0.15f), new Vector3(x1, 2.05f, z - 0.15f) }, _ => 0.04f, 4, (_, _) => Shelf);
        foreach (int k in Enumerable.Range(0, 5)) g.Tube(new[] { new Vector3(Mathf.Lerp(x0, x1, (k + 0.7f) / 5.4f), 2.03f, z - 0.15f), new Vector3(Mathf.Lerp(x0, x1, (k + 0.7f) / 5.4f) + 0.03f, 1.3f - 0.1f * (k % 2), z - 0.15f) }, t => 0.045f - 0.03f * t, 5, (_, _) => k % 2 == 0 ? CityLooks.CapBrown : Puff);
    }
}
