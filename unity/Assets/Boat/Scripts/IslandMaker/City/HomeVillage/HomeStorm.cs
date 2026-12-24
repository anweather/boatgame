using System;
using System.Collections.Generic;
using UnityEngine;

// The home village's hour before a storm and the hours after it (#1153), as plain rows: each deed one person's, at a place in the village's own frame (u across, v to the sea), from so many seconds before the first gust to so many, and who undoes it how long after the wind is gone. HomeStorm is the village's state at one moment, by nothing but the seconds since the first gust and how long the wind lasts, so it is the same on every machine: Put says how far a thing is put away, Gone whether the k-th of n is, Raised how much of the sail hangs over the great tree. The order is the one island people keep (docs/design/studies/1153-before-the-storm): the word, the boats, what flies, food and water, the roofs weighted, the children in, the fire covered, the walls shut. The boats' ways are HomeStormBoats'; the people walk between the deeds by City/Game's HomeStormFolk.
public enum HomeOrder { Word, Boats, Flies, Food, Roofs, Children, Fire, Shut, Wait }

public sealed class HomeDeed
{
    public int who, boat = -1;
    public HomeOrder order;
    public string id, does, carries = "walking";
    public float from, to, u, v, turn;
    public bool sits, leads, takesHome = true, aloft, after;

    public float Lasts => Mathf.Abs(to - from);

    public HomeDeed Carrying(string going)
    {
        carries = going;
        return this;
    }

    public HomeDeed Sitting()
    {
        sits = true;
        return this;
    }

    public HomeDeed Aloft()
    {
        aloft = true;
        return this;
    }
}

public sealed class HomeStorm
{
    public const float Begins = 660f, WordAt = 604f, SailUpBy = 578f, SailDownFrom = 96f, SailDownBy = 76f, LastShutter = 24.5f, GivesInAt = 22f, LastDoor = 19.4f, HearthsFrom = 470f, BackBy = 500f, Knots = 0.7f, TurnsOver = 4f;
    public const string Sail = "sail", Fire = "fire", Mats = "mats", Washing = "washing", StallGoods = "stall", Lane = "lane", Racks = "racks", FishRacks = "fish", Walk = "walk", Lamps = "lamps", TreeLamps = "tree lamps", Floats = "floats", Mast = "mast", Hammocks = "hammocks", FlaxHung = "flax", Taro = "taro", Litter = "litter", Water = "water";

    public static string Roof(int hut) => "roof " + hut;

    public static string Shut(int hut) => "shut " + hut;

    public static string Boat(int boat) => "boat " + boat;

    public const int SailHouse = 9, Outrigger = 0, Small = 1, Young = 2, Upturned = 3, InShed = 4, Saffron = 5, Indigo = 6, Red = 7, InYard = 8;

    public static readonly HomeStorm Calm = new(float.NegativeInfinity, 1f);

    public readonly float since, lasts;
    readonly Func<string, float> takenIn;

    public static HomeStorm Shower(Func<string, float> takenIn) => new(float.NegativeInfinity, 1f, takenIn);

    public HomeStorm(float since, float lasts, Func<string, float> takenIn = null)
    {
        this.takenIn = takenIn;
        this.since = since;
        this.lasts = lasts;
    }

    public bool Any => since > -Begins && since < lasts + BackBy;

    public float Before => -since;

    public float After => since - lasts;

    public bool Blows => since >= 0f && After < 0f;

    static Dictionary<string, (HomeDeed put, HomeDeed back)> made;

    static Dictionary<string, (HomeDeed put, HomeDeed back)> ById => made ??= Joined();

    static Dictionary<string, (HomeDeed put, HomeDeed back)> Joined()
    {
        var byId = new Dictionary<string, (HomeDeed put, HomeDeed back)>();
        foreach (var d in HomeStormDeeds.All)
        {
            if (d.id == null || d.leads == false && d.boat >= 0) continue;
            byId.TryGetValue(d.id, out var had);
            if (d.after) had.back = Longer(had.back, d);
            else had.put = Longer(had.put, d);
            byId[d.id] = had;
        }
        return byId;
    }

    static HomeDeed Longer(HomeDeed a, HomeDeed b) => a == null ? b : new HomeDeed { id = a.id, who = a.who, after = a.after, from = a.after ? Mathf.Min(a.from, b.from) : Mathf.Max(a.from, b.from), to = a.after ? Mathf.Max(a.to, b.to) : Mathf.Min(a.to, b.to) };

    public static bool Knows(string id) => ById.ContainsKey(id);

    public static IEnumerable<string> Ids => ById.Keys;

    public static (HomeDeed put, HomeDeed back) Of(string id) => ById[id];

    public float Put(string id)
    {
        if (!Any) return takenIn?.Invoke(id) ?? 0f;
        if (!ById.TryGetValue(id, out var d)) return 0f;
        if (After >= 0f && d.back != null) return 1f - Mathf.Clamp01((After - d.back.from) / Mathf.Max(0.01f, d.back.to - d.back.from));
        if (d.put == null) return since >= 0f ? 1f : 0f;
        return Mathf.Clamp01((d.put.from - Before) / Mathf.Max(0.01f, d.put.from - d.put.to));
    }

    public bool Barred(int hut) => Put(Shut(hut)) >= 1f && (hut != HomeVillageData.Weaver || Before <= LastDoor);

    public bool Gone(string id, int k, int n)
    {
        float put = Put(id);
        return put >= 1f || put > (k + 0.5f) / n;
    }

    public float Raised => !Any || since > -SailDownBy ? 0f : Before > SailDownFrom ? Mathf.Clamp01((WordAt - Before) / (WordAt - SailUpBy)) : Mathf.Clamp01((Before - SailDownBy) / (SailDownFrom - SailDownBy));

    public bool Smokes(int hut) => Any && Before <= HearthsFrom - 9f * hut && since < 0f || After > 120f + 11f * hut && After < BackBy;

    public float SmokesFor(int hut) => since < 0f ? HearthsFrom - 9f * hut - Before : After - 120f - 11f * hut;

    public float Fallen => After < 0f || After >= BackBy ? 0f : 1f;
}

public static class HomeStormDeeds
{
    static readonly List<HomeDeed> all = new();

    public static IReadOnlyList<HomeDeed> All => all;

    static HomeDeed Add(int who, HomeOrder order, string id, float from, float to, float u, float v, float turn, string does, bool after)
    {
        var d = new HomeDeed { who = who, order = order, id = id, from = from, to = to, u = u, v = v, turn = turn, does = does, after = after, leads = true };
        all.Add(d);
        return d;
    }

    static HomeDeed Do(int who, HomeOrder order, string id, float from, float to, float u, float v, float turn, string does) => Add(who, order, id, from, to, u, v, turn, does, false);

    static HomeDeed Back(int who, string id, float from, float to, float u, float v, float turn, string does) => Add(who, HomeOrder.Wait, id, from, to, u, v, turn, does, true);

    static void Hauled(int puller, int pusher, int boat, float from, bool after)
    {
        foreach (bool leads in new[] { true, false })
        {
            var d = Add(leads ? puller : pusher, HomeOrder.Boats, HomeStorm.Boat(boat), from, after ? from + 60f : from - 60f, 0f, 0f, 0f, leads ? "towing a boat" : "pushing a boat", after);
            d.boat = boat;
            d.leads = leads;
        }
    }

    static HomeStormDeeds()
    {
        const int Nel = 0, Kas = 1, Ratasen = 2, Pogok = 3, Vikir = 4, Nek = 5, Riramu = 6, Famer = 7, Moralik = 8, Sano = 9, Tarith = 10, Kal = 11, Sugon = 12, Rar = 13, Niloth = 14, Sukir = 15, Loth = 16, Kemu = 17, Neth = 18, Zer = 19, Zenogok = 20, Viri = 21, Pono = 22, Potath = 23;
        const HomeOrder Word = HomeOrder.Word, Flies = HomeOrder.Flies, Food = HomeOrder.Food, Roofs = HomeOrder.Roofs, In = HomeOrder.Children, Covers = HomeOrder.Fire, Shuts = HomeOrder.Shut, Waits = HomeOrder.Wait;
        const string Loads = "laying fronds on a roof", Takes = "taking down", Shuttering = "drawing a wall shut", Log = "carrying a log", Bundle = "carrying rolled mats", Basket = "carrying a basket";

        Do(Pogok, Word, null, 624f, 124f, -7.2f, -13f, 0f, "hailing").Aloft();
        Do(Famer, Word, null, HomeStorm.WordAt, 548f, -6.3f, 1.5f, 90f, "striking the gong");
        Do(Kas, Word, HomeStorm.Sail, HomeStorm.WordAt, HomeStorm.SailUpBy, -5.6f, -9.6f, 230f, "hauling");
        Do(Sano, Word, HomeStorm.Sail, HomeStorm.WordAt, HomeStorm.SailUpBy, -10.6f, -9.4f, 160f, "paying out a rope");
        Do(Nek, Word, HomeStorm.Sail, HomeStorm.WordAt, HomeStorm.SailUpBy, -4f, -7.4f, 220f, "pointing up");

        Hauled(Moralik, Zenogok, HomeStorm.Red, 566f, false);
        Hauled(Rar, Niloth, HomeStorm.Saffron, 538f, false);
        Hauled(Rar, Niloth, HomeStorm.Indigo, 486f, false);
        Hauled(Moralik, Zenogok, HomeStorm.Outrigger, 476f, false);
        Hauled(Moralik, Zenogok, HomeStorm.Small, 420f, false);
        Hauled(Rar, Niloth, HomeStorm.Young, 420f, false);
        Do(Sukir, HomeOrder.Boats, HomeStorm.Boat(HomeStorm.InYard), 560f, 530f, 12.4f, 44.4f, 90f, "bracing");
        Do(Loth, HomeOrder.Boats, HomeStorm.Boat(HomeStorm.InYard), 560f, 530f, 16.4f, 44.4f, 270f, "tying down");
        Do(Sukir, HomeOrder.Boats, HomeStorm.Mast, 505f, 485f, 3.4f, 34.5f, 270f, "tying down");

        Do(Viri, Flies, HomeStorm.Washing, 556f, 512f, 14f, 10.5f, 180f, Takes).Carrying(Bundle);
        Do(Tarith, Flies, HomeStorm.FishRacks, 552f, 506f, -9f, 19.4f, 0f, "hanging fish").Carrying(Basket);
        Do(Sano, Flies, HomeStorm.Lane, 540f, 470f, -17.2f, 3.4f, 300f, Takes).Carrying(Bundle);
        Do(Nek, Flies, HomeStorm.Walk, 536f, 466f, -1.3f, 15.6f, 0f, Takes).Carrying(Bundle);
        foreach (var (from, u, v, turn) in new[] { (598f, -11.6f, 2.8f, 270f), (586f, -6.4f, 12.2f, 320f), (573f, 5f, 11.4f, 60f), (562f, 10.6f, 4.4f, 80f), (550f, 3.4f, -7.2f, 150f), (535f, 11.6f, -20f, 170f) })
            Do(Kal, Word, null, from, from - 3.5f, u, v, turn, "calling the news");
        Do(Kal, Flies, HomeStorm.Floats, 500f, 476f, -22.2f, 12.6f, 300f, "digging").Carrying(Basket);
        Do(Famer, Flies, HomeStorm.Racks, 505f, 455f, -25f, 7.6f, 300f, Takes).Carrying(Bundle);
        Do(Viri, Flies, HomeStorm.StallGoods, 470f, 425f, 4f, 22f, 90f, "packing a basket").Carrying(Basket);
        Do(Zer, Flies, HomeStorm.Lamps, 498f, 388f, 1.7f, 26.5f, 200f, Takes).Carrying(Basket);
        Do(Loth, Flies, HomeStorm.FlaxHung, 492f, 457f, -4.8f, 31.6f, 90f, Takes).Carrying(Bundle);
        Do(Nel, Flies, HomeStorm.Mats, 290f, 250f, 3.2f, -3f, 330f, "digging").Carrying(Bundle);
        Do(Loth, Flies, HomeStorm.Hammocks, 420f, 395f, 25.4f, 9.4f, 100f, Takes).Carrying(Bundle);

        Do(Nel, Food, HomeStorm.Taro, 552f, 500f, 3.4f, -18.7f, 200f, "digging").Carrying(Basket);
        Do(Ratasen, Food, HomeStorm.Water, 556f, 530f, 2.2f, -14.2f, 250f, "filling a gourd").Carrying("a jar on the head, going");
        Do(Ratasen, Food, HomeStorm.Water, 470f, 440f, 2.2f, -14.2f, 250f, "filling a gourd").Carrying("a jar on the head, going");

        Do(Kas, Roofs, HomeStorm.Roof(0), 535f, 495f, 1.9f, -9.9f, 120f, Loads).Carrying(Log);
        Do(Kas, Roofs, HomeStorm.Roof(7), 455f, 415f, 9.8f, -22.8f, 115f, Loads).Carrying(Log);
        Do(Kas, Roofs, HomeStorm.Roof(HomeStorm.SailHouse), 375f, 335f, 5.6f, -4.8f, 250f, Loads).Carrying(Log);
        Do(Sukir, Roofs, HomeStorm.Roof(6), 455f, 420f, 21.7f, 36f, 90f, Loads).Carrying(Log);
        Do(Sukir, Roofs, HomeStorm.Roof(5), 390f, 350f, 16.6f, 23.2f, 40f, Loads).Carrying(Log);
        Do(Sukir, Roofs, HomeStorm.Roof(1), 310f, 270f, 4.6f, 12.4f, 60f, Loads).Carrying(Log);
        Do(Moralik, Roofs, HomeStorm.Roof(3), 330f, 290f, -20f, 5.8f, 220f, Loads).Carrying(Log);
        Do(Moralik, Roofs, HomeStorm.Roof(2), 250f, 210f, -12f, 3.9f, 235f, Loads).Carrying(Log);
        Do(Zenogok, Roofs, HomeStorm.Roof(8), 330f, 290f, 11.2f, 6.4f, 115f, Loads).Carrying(Log);
        Do(Loth, Roofs, HomeStorm.Roof(4), 325f, 285f, -5.8f, 12.4f, 310f, Loads).Carrying(Log);

        Do(Kemu, In, null, 540f, 536f, 15.4f, 31.4f, 200f, "listening");
        Do(Sugon, In, null, 520f, 516f, -18.4f, 6.8f, 100f, "listening");
        Do(Nel, In, null, 372f, 344f, 2.6f, -6.4f, 300f, "beckoning");
        Do(Vikir, In, null, 368f, 350f, -2.8f, -5.2f, 120f, "telling them no");
        Do(Viri, In, null, 390f, 352f, 9.6f, 3f, 60f, "beckoning");
        Do(Pono, In, null, 380f, 374f, 10.6f, 5.6f, 200f, "listening");
        Do(Potath, In, null, 368f, 364f, 16.6f, 8.6f, 200f, "listening");

        Do(Zer, Covers, HomeStorm.TreeLamps, HomeStorm.SailDownFrom, HomeStorm.SailDownBy, -7.4f, -9.2f, 200f, "paying out a rope").Carrying(Basket);
        Do(Neth, Covers, HomeStorm.Fire, 186f, 150f, 0.4f, -2f, 350f, "covering the fire");
        Do(Famer, Word, null, 136f, 116f, -6.3f, 1.5f, 90f, "striking the gong");
        Do(Kas, Word, HomeStorm.Sail + " down", HomeStorm.SailDownFrom, HomeStorm.SailDownBy, -5.6f, -9.6f, 230f, "hauling").Carrying(Bundle);

        Do(Rar, Shuts, HomeStorm.Shut(4), 150f, 112f, -7.4f, 12.6f, 180f, Shuttering);
        Do(Neth, Shuts, HomeStorm.Shut(7), 128f, 92f, 11.6f, -21f, 200f, Shuttering);
        Do(Loth, Shuts, HomeStorm.Shut(5), 140f, 96f, 17.4f, 23.4f, 30f, Shuttering);
        Do(Sano, Shuts, HomeStorm.Shut(3), 128f, 90f, -19.4f, 3.2f, 270f, Shuttering);
        Do(Zenogok, Shuts, HomeStorm.Shut(8), 118f, 78f, 10.9f, 2.6f, 80f, Shuttering);
        Do(Famer, Shuts, HomeStorm.Shut(2), 98f, 66f, -11.6f, 0.4f, 270f, Shuttering);
        Do(Nel, Shuts, HomeStorm.Shut(0), 96f, 48f, 2.9f, -8.3f, 150f, Shuttering);
        Do(Nek, Shuts, HomeStorm.Shut(1), 76f, HomeStorm.LastShutter, 4.6f, 11.9f, 60f, Shuttering);

        Do(Riramu, Waits, null, 590f, HomeStorm.GivesInAt, 5f, 9.7f, 20f, "hands in the lap").Sitting();
        Do(Niloth, Waits, null, 210f, 0f, 1.35f, 32.2f, 0f, "holding a lamp");

        Back(Riramu, null, 12f, 470f, 5f, 9.7f, 20f, "hands in the lap").Sitting();
        Back(Nek, HomeStorm.Shut(1), 24f, 50f, 4.6f, 11.9f, 60f, Shuttering);
        Back(Nel, HomeStorm.Shut(0), 20f, 48f, 2.9f, -8.3f, 150f, Shuttering);
        Back(Famer, HomeStorm.Shut(2), 34f, 58f, -11.6f, 0.4f, 270f, Shuttering);
        Back(Zenogok, HomeStorm.Shut(8), 28f, 56f, 10.9f, 2.6f, 80f, Shuttering);
        Back(Sano, HomeStorm.Shut(3), 26f, 54f, -19.4f, 3.2f, 270f, Shuttering);
        Back(Loth, HomeStorm.Shut(5), 30f, 60f, 17.4f, 23.4f, 30f, Shuttering);
        Back(Neth, HomeStorm.Shut(7), 30f, 54f, 11.6f, -21f, 200f, Shuttering);
        Back(Rar, HomeStorm.Shut(4), 22f, 46f, -7.4f, 12.6f, 180f, Shuttering);

        Back(Neth, HomeStorm.Fire, 96f, 126f, 0.4f, -2f, 350f, "covering the fire");
        Back(Nel, HomeStorm.Litter, 80f, 300f, 2.8f, 3.4f, 40f, "sweeping");
        Back(Kas, HomeStorm.Roof(0), 66f, 96f, 1.9f, -9.9f, 120f, Loads).Carrying(Log);
        Back(Kas, HomeStorm.Roof(7), 140f, 170f, 9.8f, -22.8f, 115f, Loads).Carrying(Log);
        Back(Kas, HomeStorm.Roof(HomeStorm.SailHouse), 215f, 245f, 5.6f, -4.8f, 250f, Loads).Carrying(Log);
        Back(Sukir, HomeStorm.Roof(5), 70f, 100f, 16.6f, 23.2f, 40f, Loads).Carrying(Log);
        Back(Sukir, HomeStorm.Roof(6), 140f, 165f, 21.7f, 36f, 90f, Loads).Carrying(Log);
        Back(Sukir, HomeStorm.Mast, 205f, 225f, 3.4f, 34.5f, 270f, "tying down");
        Back(Sukir, HomeStorm.Boat(HomeStorm.InYard), 260f, 290f, 12.4f, 44.4f, 90f, "bracing");
        Back(Loth, HomeStorm.Roof(1), 105f, 135f, 4.6f, 12.4f, 60f, Loads).Carrying(Log);
        Back(Loth, null, 170f, 235f, -5.8f, 12.4f, 310f, "tying down");
        Back(Loth, HomeStorm.FlaxHung, 315f, 345f, -4.8f, 31.6f, 90f, "hanging mats");
        Back(Rar, HomeStorm.Roof(4), 60f, 84f, -5.8f, 12.4f, 310f, Loads).Carrying(Log);
        Hauled(Rar, Niloth, HomeStorm.Young, 118f, true);
        Hauled(Rar, Niloth, HomeStorm.Indigo, 200f, true);
        Hauled(Rar, Niloth, HomeStorm.Saffron, 300f, true);
        Back(Moralik, HomeStorm.Roof(3), 50f, 80f, -20f, 5.8f, 220f, Loads).Carrying(Log);
        Back(Moralik, HomeStorm.Roof(2), 105f, 135f, -12f, 3.9f, 235f, Loads).Carrying(Log);
        Back(Zenogok, HomeStorm.Roof(8), 72f, 102f, 11.2f, 6.4f, 115f, Loads).Carrying(Log);
        Hauled(Moralik, Zenogok, HomeStorm.Small, 170f, true);
        Hauled(Moralik, Zenogok, HomeStorm.Outrigger, 230f, true);
        Hauled(Moralik, Zenogok, HomeStorm.Red, 310f, true);
        Back(Famer, HomeStorm.Racks, 110f, 160f, -25f, 7.6f, 300f, "hanging mats").Carrying(Bundle);
        Back(Kal, HomeStorm.Floats, 150f, 175f, -22.2f, 12.6f, 300f, "digging");
        Back(Sano, HomeStorm.Lane, 240f, 310f, -17.2f, 3.4f, 300f, "hanging mats");
        Back(Tarith, HomeStorm.FishRacks, 330f, 380f, -9f, 19.4f, 0f, "hanging fish");
        Back(Nek, HomeStorm.Walk, 250f, 330f, -1.3f, 15.6f, 0f, "hanging mats").Carrying(Bundle);
        Back(Zer, HomeStorm.TreeLamps, 200f, 300f, -4.4f, -10.4f, 240f, Takes);
        Back(Zer, HomeStorm.Lamps, 358f, 428f, 1.7f, 26.5f, 200f, Takes);
        Back(Ratasen, HomeStorm.Water, 180f, 215f, 2.2f, -14.2f, 250f, "filling a gourd").Carrying("a jar on the head, going");
        Back(Nel, HomeStorm.Taro, 350f, 400f, 3.4f, -18.7f, 200f, "digging").Carrying(Basket);
        Back(Vikir, HomeStorm.Mats, 320f, 340f, 3.2f, -3f, 330f, "digging");
        Back(Pogok, null, 90f, 200f, 5.6f, 7f, 40f, "cheering");
        Back(Kemu, null, 120f, 210f, 9.4f, 25f, 330f, "hands on the hips");
        Back(Loth, HomeStorm.Hammocks, 388f, 408f, 25.4f, 9.4f, 100f, Takes);
        Back(Viri, HomeStorm.StallGoods, 330f, 380f, 4f, 22f, 90f, "packing a basket");
        Back(Viri, HomeStorm.Washing, 430f, 480f, 14f, 10.5f, 180f, "hanging mats").Carrying(Bundle);
    }
}
