using System.Collections.Generic;
using UnityEngine;

// Where each of the home village's twenty-four is at each part of their day and what they may be seen doing there (#149), a row a place: who, which part of the day, the place in the village's own frame (u across, v to the sea), how high its floor is over the ground, the way they face (from the sea, degrees), how the body rests and how high the seat, the circle they talk in, how steadily they keep to the first of their acts, and the acts. The hours and the reasons are not here: they are the talk's own days (Folk, CityDay "home"); this says only where a part of such a day is spent and how it looks.
public enum HomeWhen { Morning, After, Noon, Shade, Play, PlayLate, Fire }

public sealed class HomePost
{
    public int who, firstActWith = -1;
    public HomeWhen when;
    public float u, v, up, turn, seat, steady;
    public Posture posture;
    public string circle, place;
    public string[] acts;
    public bool teller, quiet, stool, ring, chaser;

    public HomePost Up(float floor, float high = PersonActing.SeatHigh)
    {
        up = floor;
        seat = high;
        return this;
    }

    public HomePost On(float high, bool ownStool = false)
    {
        seat = high;
        stool = ownStool;
        return this;
    }

    public HomePost FirstActWith(int other)
    {
        firstActWith = other;
        return this;
    }

    public HomePost Quiet()
    {
        quiet = true;
        return this;
    }

    public HomePost Tells()
    {
        teller = true;
        return this;
    }

    public HomePost Ring(bool chases)
    {
        ring = true;
        chaser = chases;
        return this;
    }
}

public static class HomePosts
{
    public const float Log = 0.4f, Bench = 0.45f, Stool = 0.38f, RingRadius = 4.35f, SailFloor = HomeVillageKit.SailsFloor;

    const float DrawnFrom = 36f, DrawnLong = 16.5f;

    public static float AlongTheDock(HomeVillageSite site, float drawn)
    {
        float from = site.Local(site.dockFrom).y, along = drawn - DrawnFrom;
        return along >= DrawnLong ? from + site.dockLength + along - DrawnLong : from + along * site.dockLength / DrawnLong;
    }

    public const float DryShod = 0.45f, Inland = 0.25f, MostInland = 30f;

    public static Vector2 At(HomeVillagePlan plan, HomePost h)
    {
        if (h.place is "dock" or "dockhead") return plan.site.At(h.u, AlongTheDock(plan.site, h.v));
        if (h.up > 0f) return plan.site.At(h.u, h.v);
        var off = h.place switch { "shed" => MovedBy(plan, HomeVillageData.Shed), "wright" => MovedBy(plan, HomeVillageData.Boatwright), "elders" => HomeLived.Bench(plan) - HomeVillageWorks.OldBench, _ => Vector2.zero };
        return OnDryLand(plan, h.u + off.x, h.v + off.y);
    }

    public static Vector2 MovedBy(HomeVillagePlan plan, int hut)
    {
        var drawn = plan.layout.huts[hut];
        var off = plan.site.Local(plan.huts[hut].at) - new Vector2(drawn.u, drawn.v);
        return off.magnitude < 0.01f ? Vector2.zero : off;
    }

    static bool InAHouse(HomeVillagePlan plan, Vector2 p)
    {
        foreach (var h in plan.huts)
            if (h.Outside(p) < 0.6f) return true;
        return false;
    }

    public static Vector2 OnDryLand(HomeVillagePlan plan, float u, float v)
    {
        var drawn = plan.site.At(u, v);
        if (plan.Ground(drawn) >= DryShod) return drawn;
        for (float back = Inland; back < MostInland; back += Inland)
            if (plan.site.At(u, v - back) is var p && plan.Ground(p) >= DryShod && !InAHouse(plan, p)) return p;
        return drawn;
    }

    static readonly List<HomePost> all = new();

    public static IReadOnlyList<HomePost> All => all;

    public static HomePost Of(int who, HomeWhen when) => HomeVillageWorks.Traded && AtTheCounter.Find(p => p.who == who && p.when == when) is { } keeps ? keeps : all.Find(p => p.who == who && p.when == when);

    static readonly List<HomePost> AtTheCounter = new()
    {
        Keeps(HomeWhen.Morning, "hands on the hips", "shading the eyes", "listening"),
        Keeps(HomeWhen.After, "hands on the hips", "beckoning", "listening"),
    };

    static HomePost Keeps(HomeWhen when, params string[] acts) => new() { who = HomeCast.Viri, when = when, place = "stall", u = HomeVillageWorks.StallAt.x + 0.35f, v = HomeVillageWorks.StallAt.y - 0.2f, turn = 270f, posture = Posture.Stand, steady = 0.3f, acts = acts, seat = PersonActing.SeatHigh };

    static HomePost Add(int who, HomeWhen when, string place, string circle, float u, float v, float turn, Posture posture, float steady, params string[] acts)
    {
        var p = new HomePost { who = who, when = when, place = place, circle = circle, u = u, v = v, turn = turn, posture = posture, steady = steady, acts = acts, seat = PersonActing.SeatHigh };
        all.Add(p);
        return p;
    }

    static HomePosts()
    {
        const HomeWhen Mo = HomeWhen.Morning, Af = HomeWhen.After, No = HomeWhen.Noon, Sh = HomeWhen.Shade, Pl = HomeWhen.Play, La = HomeWhen.PlayLate, Fi = HomeWhen.Fire;
        const Posture St = Posture.Stand, Se = Posture.Seat, Fl = Posture.Floor, Kn = Posture.KneesUp, Sq = Posture.Squat;

        Add(HomeCast.Nel, Mo, "taro", null, 3.4f, -18.7f, 200f, Sq, 0.75f, "digging", "hands on the knees", "rubbing the hands");
        Add(HomeCast.Nel, Af, "taro", null, 4.9f, -18.6f, 215f, Sq, 0.75f, "digging", "hands on the knees", "rubbing the hands");
        Add(HomeCast.Nel, No, "fire", "fire", 0.7f, -1.9f, 340f, Sq, 0.7f, "turning fish", "hands on the knees", "rubbing the hands");
        Add(HomeCast.Nel, Fi, "fire", "fire", 0.7f, -1.9f, 340f, Sq, 0.6f, "turning fish", "hands on the knees", "rubbing the hands");
        Add(HomeCast.Kas, Mo, "trees", null, -14.1f, -18.2f, 180f, St, 0.6f, "picking fruit", "shading the eyes", "hands on the hips");
        Add(HomeCast.Kas, Af, "trees", null, -14.1f, -18.2f, 180f, St, 0.6f, "picking fruit", "shading the eyes", "hands on the hips");
        Add(HomeCast.Kas, No, "fire", "fire", 2.21f, 1.47f, 225f, Se, 0.4f, "eating", "drinking", "hands on the knees", "elbows on the knees").On(Log);
        Add(HomeCast.Kas, Fi, "fire", "fire", 2.21f, 1.47f, 225f, Se, 0f, "drinking", "eating", "elbows on the knees", "clapping", "whittling").On(Log);
        Add(HomeCast.Ratasen, Mo, "spring", "spring", 2.2f, -14.2f, 250f, Sq, 0.7f, "filling a gourd", "hands on the knees", "rubbing the hands");
        Add(HomeCast.Ratasen, Sh, "sails", "sails", 3.2f, -5.4f, 250f, Fl, 0.3f, "eating", "hands in the lap", "nodding", "a hand to the ear").Up(SailFloor);
        Add(HomeCast.Ratasen, No, "sails", "sails", 3.2f, -5.4f, 250f, Fl, 0.3f, "eating", "hands in the lap", "nodding").Up(SailFloor);
        Add(HomeCast.Ratasen, Fi, "fire", "fire", 1.47f, -2.21f, 315f, Se, 0f, "hands in the lap", "nodding", "a hand to the ear", "twisting cord", "eating").On(Log);
        Add(HomeCast.Pogok, Pl, "green", "green", -13.14f, -12.34f, 90f, Se, 1f, "on a swing").Up(0f, 0.72f);
        Add(HomeCast.Pogok, La, "fire", null, 0f, 0.6f, 0f, St, 0f, "clapping").Ring(true);
        Add(HomeCast.Pogok, No, "fire", "fire", 2.35f, -0.35f, 280f, Fl, 0.4f, "eating", "hands in the lap", "leaning back", "chin in hand");
        Add(HomeCast.Pogok, Fi, "fire", "fire", 2.35f, -0.35f, 280f, Kn, 0f, "arms round the knees", "leaning back");
        Add(HomeCast.Vikir, Pl, "green", "green", -14f, -12.34f, 90f, St, 1f, "pushing a swing");
        Add(HomeCast.Vikir, La, "fire", null, 0f, 0.6f, 0f, St, 0f, "hopping").Ring(false);
        Add(HomeCast.Vikir, No, "fire", "fire", 2.1f, 0.4f, 260f, Fl, 0f, "eating", "leaning back", "clapping", "hands on the knees");
        Add(HomeCast.Vikir, Fi, "fire", "fire", 2.1f, 0.4f, 260f, Fl, 0f, "eating", "leaning back", "clapping", "chin in hand", "playing with a canoe");
        Add(HomeCast.Nek, Mo, "sails", "sails", 0.1f, -6.02f, 180f, St, 0.85f, "weaving at the loom", "hands on the hips").Up(SailFloor);
        Add(HomeCast.Nek, Af, "sails", "sails", 0.1f, -6.02f, 180f, St, 0.85f, "weaving at the loom", "hands on the hips").Up(SailFloor);
        Add(HomeCast.Nek, No, "sails", "sails", 0.9f, -4.75f, 200f, Fl, 0.2f, "drinking", "eating", "hands in the lap", "leaning back").Up(SailFloor);
        Add(HomeCast.Nek, Fi, "fire", "fire", -1.47f, 2.21f, 135f, Se, 0f, "plaiting a basket", "hands in the lap", "drinking", "clapping").On(Log);
        Add(HomeCast.Riramu, Mo, "sails", "sails", 2.1f, -5.2f, 250f, Fl, 0.7f, "plaiting a basket", "hands in the lap", "nodding").Up(SailFloor);
        Add(HomeCast.Riramu, Sh, "sails", "sails", 2.1f, -5.2f, 250f, Fl, 0.6f, "plaiting a basket", "hands in the lap", "nodding").Up(SailFloor);
        Add(HomeCast.Riramu, No, "sails", "sails", 2.1f, -5.2f, 250f, Fl, 0.6f, "plaiting a basket", "hands in the lap", "nodding").Up(SailFloor);
        Add(HomeCast.Riramu, Fi, "fire", "fire", -2.21f, 1.47f, 135f, Se, 0f, "nodding", "hands in the lap", "a hand to the ear", "hushing", "dozing").On(Log);
        Add(HomeCast.Famer, Mo, "netstool", null, -11.6f, -0.1f, 60f, Se, 0.85f, "mending a net", "hands on the knees").On(Stool);
        Add(HomeCast.Famer, No, "netstool", null, -11.6f, -0.1f, 60f, Se, 0.5f, "mending a net", "dozing", "eating").On(Stool);
        Add(HomeCast.Famer, Fi, "fire", "fire", 1.47f, 2.21f, 225f, Se, 0f, "elbows on the knees", "hands on the knees", "drinking", "nodding").On(Log).Tells();

        Add(HomeCast.Moralik, Mo, "lane", "lane", -16.4f, 11.6f, 320f, St, 0.75f, "hanging fish", "hands on the hips");
        Add(HomeCast.Moralik, Af, "lane", "lane", -17.1f, 7.9f, 265f, Fl, 0.5f, "twisting cord", "hands on the knees", "drinking");
        Add(HomeCast.Moralik, No, "lane", "lane", -17.1f, 7.9f, 265f, Fl, 0.3f, "eating", "drinking", "leaning back");
        Add(HomeCast.Moralik, Fi, "fire", "fire", -2.21f, -1.47f, 45f, Se, 0f, "twisting cord", "elbows on the knees", "eating", "hands on the knees").On(Log);
        Add(HomeCast.Sano, Mo, "lane", "lane", -17.2f, 4.4f, 300f, Se, 0.8f, "mending a net", "hands on the knees").On(Stool, true);
        Add(HomeCast.Sano, Af, "lane", "lane", -17.2f, 4.4f, 300f, Se, 0.8f, "mending a net", "hands on the knees").On(Stool, true);
        Add(HomeCast.Sano, No, "lane", "lane", -17.2f, 4.4f, 300f, Se, 0.2f, "eating", "hands in the lap", "drinking").On(Stool, true);
        Add(HomeCast.Sano, Fi, "fire", "fire", -1.47f, -2.21f, 45f, Se, 0f, "chin in hand", "hands in the lap", "drinking", "clapping", "nodding").On(Log);
        Add(HomeCast.Tarith, Pl, "beach", "beach", -27.6f, 13.6f, 330f, St, 0.6f, "skipping a stone", "hopping", "cheering", "clapping");
        Add(HomeCast.Tarith, La, "beach", "beach", -27.6f, 13.6f, 330f, St, 0.6f, "skipping a stone", "hopping", "cheering", "clapping");
        Add(HomeCast.Tarith, No, "lane", "lane", -17f, 6.2f, 280f, Fl, 0.3f, "eating", "leaning back", "chin in hand");
        Add(HomeCast.Tarith, Fi, "fire", null, 0f, 0.6f, 0f, St, 0f, "hopping").Ring(false);
        Add(HomeCast.Kal, Pl, "dockhead", "dockhead", 0.6f, 53.2f, 20f, St, 0.4f, "hailing", "shading the eyes", "hopping", "pointing the way");
        Add(HomeCast.Kal, La, "beach", "beach", -26.2f, 14.6f, 330f, St, 0.4f, "shading the eyes", "skipping a stone", "clapping", "hopping");
        Add(HomeCast.Kal, No, "lane", "lane", -18.9f, 7.2f, 100f, Sq, 0.6f, "playing with a canoe", "hands on the knees");
        Add(HomeCast.Kal, Fi, "fire", "fire", -2.4f, -0.3f, 85f, Fl, 0f, "eating", "clapping", "leaning back", "pointing up", "chin in hand");
        Add(HomeCast.Sugon, Pl, "lane", "lane", -18.9f, 7.2f, 100f, Sq, 0.75f, "playing with a canoe", "hands on the knees");
        Add(HomeCast.Sugon, La, "lane", "lane", -18.9f, 7.2f, 100f, Sq, 0.75f, "playing with a canoe", "hands on the knees");
        Add(HomeCast.Sugon, No, "lane", "lane", -17.4f, 5.5f, 290f, Kn, 0.2f, "arms round the knees", "leaning back");
        Add(HomeCast.Sugon, Fi, "fire", "fire", -2.1f, 0.35f, 98f, Kn, 0f, "arms round the knees", "leaning back").Quiet();

        Add(HomeCast.Rar, Mo, "dock", "dock", 0.6f, 47.6f, 200f, St, 0.4f, "hands on the hips", "listening", "pointing the way");
        Add(HomeCast.Rar, Af, "netheap", null, -7.2f, 11.4f, 150f, Fl, 0.6f, "twisting cord", "hands on the knees", "drinking");
        Add(HomeCast.Rar, No, "fire", "fire", -2.21f, -1.47f, 45f, Se, 0.3f, "eating", "drinking", "elbows on the knees").On(Log);
        Add(HomeCast.Rar, Fi, "fire", "young", -3.9f, 4.5f, 230f, St, 0f, "eating", "listening", "hands on the hips");
        Add(HomeCast.Niloth, Mo, "dock", "dock", -0.6f, 46.6f, 40f, St, 0.4f, "shading the eyes", "hands on the hips", "listening");
        Add(HomeCast.Niloth, Af, "lane", "lane", -17.6f, 9.9f, 250f, St, 0.7f, "hanging mats", "hands on the hips");
        Add(HomeCast.Niloth, No, "fire", "fire", -1.47f, -2.21f, 45f, Se, 0.2f, "drinking", "eating", "hands in the lap", "chin in hand").On(Log);
        Add(HomeCast.Niloth, Fi, "fire", "young", -4.65f, 3.85f, 50f, St, 0f, "a cup in the hand", "listening", "drinking");
        Add(HomeCast.Sukir, Mo, "shed", "shed", 22.8f, 33.6f, 60f, St, 0.85f, "scraping a hull", "hands on the hips");
        Add(HomeCast.Sukir, Af, "yard", "yard", 12.7f, 45.2f, 90f, St, 0.8f, "scraping a hull", "hands on the hips");
        Add(HomeCast.Sukir, No, "wright", "wright", 16.4f, 23.4f, 200f, Se, 0.2f, "eating", "whittling", "drinking").On(Stool, true);
        Add(HomeCast.Sukir, Fi, "fire", "wrights", 3.55f, 5.05f, 105f, St, 0f, "a cup in the hand", "listening", "hands on the hips");
        Add(HomeCast.Loth, Mo, "yard", "yard", 15.4f, 45.6f, 270f, St, 0.6f, "hands on the hips", "shading the eyes", "listening");
        Add(HomeCast.Loth, Af, "yard", "yard", 15.4f, 45.6f, 270f, St, 0.6f, "hands on the hips", "pointing the way", "listening");
        Add(HomeCast.Loth, No, "wright", "wright", 15.6f, 22.4f, 60f, Fl, 0.2f, "eating", "drinking", "hands in the lap");
        Add(HomeCast.Loth, Fi, "fire", "wrights", 4.4f, 4.75f, 290f, St, 0f, "drinking", "hands on the hips", "listening");
        Add(HomeCast.Kemu, Pl, "pool", null, 15.4f, 33.4f, 30f, Sq, 0.75f, "playing with a canoe", "hands on the knees");
        Add(HomeCast.Kemu, La, "pool", null, 15.4f, 33.4f, 30f, Sq, 0.75f, "playing with a canoe", "hands on the knees");
        Add(HomeCast.Kemu, No, "wright", "wright", 16.9f, 22.2f, 300f, Fl, 0.2f, "eating", "leaning back", "chin in hand");
        Add(HomeCast.Kemu, Fi, "fire", null, 0f, 0.6f, 0f, St, 0f, "clapping").Ring(true);
        Add(HomeCast.Neth, Mo, "elders", "elders", 14.6f, -20f, 335f, Se, 0.6f, "twisting cord", "elbows on the knees", "shading the eyes").On(Log);
        Add(HomeCast.Neth, Sh, "sails", "sails", -2.4f, -5f, 120f, Fl, 0.5f, "whittling", "hands on the knees", "drinking").Up(SailFloor);
        Add(HomeCast.Neth, No, "elders", "elders", 14.6f, -20f, 335f, Se, 0.6f, "eating", "dozing", "hands on the knees").On(Log);
        Add(HomeCast.Neth, Fi, "fire", "fire", 5.2f, 0.4f, 270f, Se, 0f, "dozing", "hands on the knees", "nodding", "drinking").On(Bench);
        Add(HomeCast.Zer, Mo, "elders", "elders", 15.5f, -20f, 335f, Se, 0.7f, "grating a nut", "hands in the lap", "nodding").On(Log);
        Add(HomeCast.Zer, Sh, "sails", "sails", -3.1f, -5.9f, 100f, Fl, 0.4f, "twisting cord", "hands in the lap", "a hand to the ear").Up(SailFloor);
        Add(HomeCast.Zer, No, "elders", "elders", 15.5f, -20f, 335f, Se, 0.4f, "grating a nut", "hands in the lap", "eating").On(Log);
        Add(HomeCast.Zer, Fi, "fire", "fire", 5.2f, -0.4f, 270f, Se, 0f, "hands in the lap", "nodding", "eating", "clapping", "chin in hand").On(Bench);
        Add(HomeCast.Zenogok, Mo, "reefyard", "reefyard", 10.4f, 9.4f, 130f, Sq, 0.7f, "turning fish", "rubbing the hands", "hands on the knees");
        Add(HomeCast.Zenogok, Af, "reefyard", "reefyard", 10.4f, 9.4f, 130f, Sq, 0.7f, "turning fish", "rubbing the hands", "hands on the knees");
        Add(HomeCast.Zenogok, No, "reefyard", "reefyard", 10.4f, 9.4f, 130f, Sq, 0.5f, "turning fish", "rubbing the hands", "hands on the knees");
        Add(HomeCast.Zenogok, Fi, "fire", "fire", -0.3f, 2.9f, 175f, Fl, 0f, "whittling", "hands on the knees", "leaning back", "drinking");
        Add(HomeCast.Viri, Mo, "stall", null, 4.9f, 21.2f, 270f, St, 0.3f, "hands on the hips", "shading the eyes", "listening");
        Add(HomeCast.Viri, Af, "stall", null, 4.9f, 21.2f, 270f, St, 0.3f, "hands on the hips", "beckoning", "listening");
        Add(HomeCast.Viri, No, "reefyard", "reefyard", 9f, 10.6f, 110f, Fl, 0.2f, "eating", "leaning back", "drinking");
        Add(HomeCast.Viri, Fi, "fire", "fire", 0.62f, 2.8f, 190f, Fl, 0.8f, "holding a child", "nodding", "leaning back", "drinking").Quiet().FirstActWith(HomeCast.Potath);
        Add(HomeCast.Pono, Pl, "reefyard", "reefyard", 10.6f, 5.6f, 200f, Sq, 0.7f, "playing with a canoe", "hands on the knees");
        Add(HomeCast.Pono, La, "reefyard", "reefyard", 10.6f, 5.6f, 200f, Sq, 0.7f, "playing with a canoe", "hands on the knees");
        Add(HomeCast.Pono, No, "reefyard", "reefyard", 9.6f, 9f, 80f, Fl, 0.2f, "eating", "chin in hand", "leaning back");
        Add(HomeCast.Pono, Fi, "fire", "fire", -0.75f, 2f, 160f, Fl, 0f, "chin in hand", "clapping", "eating", "leaning back", "pointing up");
        Add(HomeCast.Potath, Pl, "den", null, 17.6f, 7.4f, 120f, St, 0.6f, "hanging mats", "hands on the hips", "clapping");
        Add(HomeCast.Potath, La, "den", null, 17.6f, 7.4f, 120f, St, 0.6f, "hanging mats", "hands on the hips", "clapping");
        Add(HomeCast.Potath, No, "reefyard", "reefyard", 10.6f, 11f, 200f, Fl, 0.2f, "eating", "hands in the lap", "leaning back");
        Add(HomeCast.Potath, Fi, "fire", "fire", 0.56f, 2.44f, 190f, Fl, 0.7f, "hands in the lap", "leaning back").Quiet();
    }
}
