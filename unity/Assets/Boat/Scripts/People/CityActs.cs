using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Who somebody of a great city is and what they are seen doing (#562): from their age and trade the outfit of their city that is theirs (Outfit), with the thing its trade is known by; from how the city's day has them stand, sit, work, buy or walk (CityStance, the crowd's own words) an act with something in the hands, another every Turn seconds but for work, which is one thing at one place (WorkStands) or, with no room for it, another act (NoRoom), the same on every machine since it goes by the world's clock and the person. The table (kits) is a row an outfit: how its thing is carried and stood with, and what it works at.
public enum CityStance { Walking, Carrying, Standing, AtWork, Sitting, Playing, Buying, Keeping, Crafting }

public static class CityActs
{
    public const float Turn = 11f;
    public const string Lamp = "lamp", Cup = "cup";
    const int Salt = 5621;
    const float Others = 0.25f;

    readonly struct Kit
    {
        public readonly string[] trades;
        public readonly PersonAct[] carries, stands, works;

        public Kit(string trades, PersonAct[] carries, PersonAct[] stands, PersonAct[] works) => (this.trades, this.carries, this.stands, this.works) = (trades.Split('|'), carries, stands, works);
    }

    static PersonAct A(string name) => PersonActs.Of(name);
    static PersonAct[] L(params PersonAct[] all) => all;
    static PersonAct On(TownHold held, PersonThing thing) => ActsInTown.On(held, thing);

    static readonly PersonAct
        walks = A("walking"), basket = A("carrying a basket"), listens = A("listening, standing"), talks = A("talking, standing"), hips = A("hands on the hips, standing"), nods = A("nodding, standing"), shades = A("shading the eyes, standing"), cup = A("a cup in the hand, standing"), points = A("pointing the way, standing"), skies = A("pointing up, standing"), waves = A("greeting, standing"), fills = A("filling a gourd, on the heels"), mends = A("mending a net"), runs = A("chasing"), sleeps = A("asleep on the back, lying"), stirs = A("stirring a pot"), hauls = A("hauling"), picks = A("picking fruit, standing"), swings = A("on a swing, on a seat"),
        hammers = A("hammering"), sweeps = A("sweeping"), scrapes = A("scraping a hull"), pays = A("paying out a rope, standing"), packs = A("packing a basket, standing"), digs = A("digging, on the heels"), hangs = A("hanging fish, standing"), offers = A("holding it out, standing"), beckons = A("beckoning, standing"), eats = A("eating, standing"),
        raking = On(TownHold.Raking, PersonThing.HayRake), before = On(TownHold.BeforeStanding, PersonThing.TownBasket), tray = On(TownHold.BeforeStanding, PersonThing.Tray), lampStands = On(TownHold.HandStanding, PersonThing.HandLamp), lampGoes = On(TownHold.Hand, PersonThing.HandLamp), staffStands = On(TownHold.Standing, PersonThing.Staff), staffGoes = On(TownHold.Walking, PersonThing.Staff);

    static Kit Tool(string trades, PersonThing thing, bool shoulder, params PersonAct[] works) => new(trades, L(On(shoulder ? TownHold.Shoulder : TownHold.Walking, thing)), L(On(TownHold.Standing, thing)), works);

    static Kit Head(string trades, params PersonAct[] works) => new(trades, L(On(TownHold.Head, PersonThing.None)), L(On(TownHold.HeadStanding, PersonThing.None)), works);

    static Kit Hand(string trades, PersonThing thing, params PersonAct[] works) => new(trades, L(On(TownHold.Hand, thing)), L(On(TownHold.HandStanding, thing)), works);

    static Kit Before(string trades, PersonThing thing, params PersonAct[] works) => new(trades, L(On(TownHold.Before, thing)), L(On(TownHold.BeforeStanding, thing)), works);

    static readonly Dictionary<string, Kit> kits = new()
    {
        ["salt-raker"] = Tool("pan-raker|pan-keeper|crust-cutter", PersonThing.Rake, true, raking),
        ["salt-weigher"] = Before("weigher|seller|glassmaker", PersonThing.Tray, packs, talks),
        ["salt-block-carrier"] = Head("salter|boatwright", hammers, pays),
        ["salt-salt-carrier"] = Hand("fisher|date grower", PersonThing.Pail, digs, pays),
        ["salt-dyer"] = Before("dyer|cook", PersonThing.TownBasket, packs, sweeps),
        ["salt-water-carrier"] = Head("", packs),
        ["bone-listener"] = Hand("rib-hall keeper|counter", PersonThing.HandLamp, listens, points),
        ["bone-try-boiler"] = Hand("try-boiler|tryer", PersonThing.Pail, sweeps, pays),
        ["bone-kelp-layer"] = Before("kelp grower|netter", PersonThing.Bale, hangs, pays),
        ["bone-rib-setter"] = Hand("rib-stander|comb carver", PersonThing.Tool, hammers, scrapes),
        ["bone-baleen-seller"] = Before("trader|baleen weaver", PersonThing.Tray, packs, offers),
        ["bone-oil-carrier"] = Hand("", PersonThing.Pail, pays, sweeps),
        ["rookery-climber"] = Hand("rope-reader|egger", PersonThing.Coil, pays),
        ["rookery-down-sorter"] = Before("down-sorter|egg-seller", PersonThing.TownBasket, packs),
        ["rookery-egg-taker"] = Before("cook|netter", PersonThing.TownBasket, packs, digs),
        ["rookery-lift-keeper"] = Hand("lift-keeper|boat-lowerer", PersonThing.Coil, pays),
        ["rookery-guano-digger"] = Hand("guano digger|turf-cutter|net-knotter", PersonThing.Pail, digs, sweeps),
        ["hulks-lasher"] = Hand("lasher|netter", PersonThing.Coil, pays),
        ["hulks-net-seller"] = Before("swapper|sailcloth patcher|galley cook", PersonThing.TownBasket, packs, offers),
        ["hulks-breaker"] = new("wreck-picker|hull-warper", L(On(TownHold.Shoulder, PersonThing.Plank)), L(On(TownHold.HandStanding, PersonThing.Tool)), L(hammers, scrapes)),
        ["hulks-fire-watch"] = Hand("tar-watch", PersonThing.HandLamp, shades, listens),
        ["hulks-tar-boiler"] = Hand("deck gardener", PersonThing.Pail, sweeps, scrapes),
        ["hulks-pumper"] = Hand("pump hand", PersonThing.Pail, pays),
        ["chalk-shepherd"] = Tool("shepherd|horse-scourer", PersonThing.Crook, false, shades, points),
        ["chalk-framer"] = Hand("framer|shipwright", PersonThing.Tool, hammers, scrapes),
        ["chalk-wool-seller"] = Before("stallholder|wool grader|weaver", PersonThing.Bale, packs, offers),
        ["chalk-fleece-carrier"] = Head("tanner", pays, packs),
        ["chalk-farmer"] = Tool("grower|miller|baker|fisher", PersonThing.Rake, true, raking, sweeps),
        ["chalk-knapper"] = Hand("knapper", PersonThing.Tool, hammers),
        ["cone-fire-keeper"] = Hand("fire-keeper|keeper", PersonThing.HandLamp, points, listens),
        ["cone-smith"] = Hand("hull-binder", PersonThing.Tool, hammers),
        ["cone-stone-carrier"] = Before("pumice cutter", PersonThing.TownBasket, pays, digs),
        ["cone-knapper"] = Hand("knapper|glass-spinner|stall-keeper", PersonThing.Tool, hammers, offers),
        ["cone-goat-leader"] = Tool("net-keeper", PersonThing.Crook, false, pays, shades),
        ["cone-sulphur-gatherer"] = Before("ash gardener|cook", PersonThing.TownBasket, digs, sweeps),
        ["giant-eye-watcher"] = Hand("eye-watcher", PersonThing.HandLamp, shades, points),
        ["giant-girth-keeper"] = Hand("girth-keeper|rope maker", PersonThing.Coil, pays),
        ["giant-scale-gatherer"] = Before("scale-gatherer", PersonThing.TownBasket, digs, packs),
        ["giant-scale-smith"] = Before("stall-folder|curer", PersonThing.Tray, hammers, offers),
        ["giant-weed-carrier"] = Head("weed grower|goatherd", hangs, digs),
        ["giant-pearl-picker"] = Before("pearl-picker", PersonThing.TownBasket, digs),
        ["stilt-canoe-builder"] = Tool("canoe-builder|canoe-seller", PersonThing.Paddle, true, scrapes, hammers),
        ["stilt-crab-seller"] = Head("crab-picker|cook|smoker", packs, offers),
        ["stilt-pot-hauler"] = Hand("pot hauler|pot-setter|netter", PersonThing.Coil, pays),
        ["stilt-hive-climber"] = Hand("hive climber", PersonThing.Pail, shades, packs),
        ["stilt-leaf-cape"] = Tool("mark keeper|bark-beater", PersonThing.Paddle, false, pays, points),
        ["stilt-stilt-driver"] = Tool("stilt driver|log-keeper", PersonThing.Staff, true, hammers, pays),
        ["cap-ring-keeper"] = Tool("ring keeper", PersonThing.LampStaff, false, shades, points),
        ["cap-dyer"] = Before("dyer|stall-keeper", PersonThing.TownBasket, packs, offers),
        ["cap-gatherer"] = Before("snail herder|moss scraper|pool-netter", PersonThing.TownBasket, digs, scrapes),
        ["cap-bridge-walker"] = Hand("bridge-binder", PersonThing.Coil, pays, hammers),
        ["cap-lantern-maker"] = Tool("glow-keeper", PersonThing.LampStaff, false, hangs, packs),
        ["cap-mill-hand"] = Head("spore miller|spore farmer|cook", sweeps, packs),
        ["peak-cloud-watcher"] = Tool("cloud watcher", PersonThing.Staff, false, shades, points),
        ["peak-carrier"] = Tool("carrier", PersonThing.Staff, false, packs, pays),
        ["peak-kite-maker"] = Hand("kite maker", PersonThing.Coil, pays),
        ["peak-net-keeper"] = Hand("net keeper", PersonThing.Coil, pays, hangs),
        ["peak-goat-keeper"] = Tool("goat keeper", PersonThing.Crook, false, shades, digs),
        ["peak-brake-hand"] = Hand("brake hand", PersonThing.Pail, pays, hammers),
        ["hollow-keeper-of-the-Light"] = Hand("keeper of the Light", PersonThing.HandLamp, points, listens),
        ["hollow-cress-grower"] = Before("cress grower", PersonThing.TownBasket, digs, packs),
        ["hollow-mushroom-grower"] = Before("mushroom grower", PersonThing.TownBasket, digs, packs),
        ["hollow-lake-hand"] = Tool("lake hand", PersonThing.Paddle, true, pays, hangs),
        ["hollow-crystal-cutter"] = Hand("crystal cutter", PersonThing.Tool, hammers),
        ["hollow-smith"] = Hand("smith", PersonThing.Tool, hammers),
        ["fjord-line-fisher"] = Hand("fisher", PersonThing.Pail, hangs, pays),
        ["fjord-boatbuilder"] = Hand("boatbuilder|joiner|smith", PersonThing.Tool, hammers, scrapes),
        ["fjord-dairy-keeper"] = Hand("dairy keeper|cook", PersonThing.Pail, packs, sweeps),
        ["fjord-net-maker"] = Hand("net maker", PersonThing.Coil, pays, packs),
        ["fjord-hay-cutter"] = Tool("hay cutter", PersonThing.Rake, true, raking),
        ["fjord-wharf-hand"] = Before("wharf hand", PersonThing.Bale, pays, packs),
        ["home-boatwright"] = Hand("shipwright|boatwright|loftsman|sawyer|caulker", PersonThing.Tool, hammers, scrapes),
        ["home-weaver"] = Before("weaver", PersonThing.TownBasket, packs, sweeps),
        ["home-fisher"] = Tool("fisher|rigger", PersonThing.Paddle, true, pays, hangs),
        ["home-grower"] = Head("grower", digs, packs),
        ["home-reef-fisher"] = Hand("reef fisher", PersonThing.Pail, digs, pays),
    };

    static readonly PersonAct[] plays = L(A("hopping"), A("cheering, standing"), A("clapping, standing"), A("skipping a stone"), A("hopping")), childStands = L(talks, points, shades, listens, A("clapping, standing"));
    static readonly PersonAct[] onASeat = L(A("hands in the lap, on a seat"), A("talking, on a seat"), A("a cup in the hand, on a seat"), A("eating, on a seat"), A("nodding, on a seat"), A("hands on the knees, on a seat"), A("chin in hand, on a seat"));
    static readonly PersonAct[] onTheGround = L(A("hands in the lap, on the ground"), A("talking, on the ground"), A("eating, on the ground"), A("arms round the knees, knees up"), A("nodding, on the ground"));
    static readonly PersonAct[] crafts = L(A("twisting cord, on the ground"), A("plaiting a basket, on the ground"), A("whittling, on the ground"));
    static readonly PersonAct[] buys = L(offers, talks, before, nods, points, before), keeps = L(packs, talks, offers, tray, beckons, hips);
    static readonly PersonAct[] overhead = ActsInRain.Overs.Select(t => ActsInRain.On(RainDeed.RunsUnder, t)).ToArray();
    static readonly PersonAct[] waits = L(ActsInRain.On(RainDeed.Folded), ActsInRain.On(RainDeed.SkyUp), ActsInRain.On(RainDeed.PalmOut), talks, ActsInRain.On(RainDeed.Folded), listens, hips, ActsInRain.On(RainDeed.SkyUp));
    static readonly PersonAct runsBare = ActsInRain.On(RainDeed.Runs);
    static readonly PersonAct hoodHeld = ActsInRain.On(RainDeed.HoodHeld);
    static readonly PersonAct[] idles = L(talks, hips, talks, cup, nods, eats, talks), underRain = L(listens, talks, skies, nods, hips);

    public static IReadOnlyList<PersonAct> All { get; } = kits.Values.SelectMany(k => k.carries.Concat(k.stands).Concat(k.works)).Concat(plays).Concat(childStands).Concat(onASeat).Concat(onTheGround).Concat(crafts).Concat(buys).Concat(keeps).Concat(idles).Concat(underRain).Append(walks).Append(basket).Append(lampStands).Append(lampGoes).Append(staffStands).Append(staffGoes).Concat(ActsInRain.Rows().Select(a => A(a.name))).Distinct().ToArray();

    public static IReadOnlyList<PersonAct> InTowns { get; } = L(waves, fills, mends, runs, sleeps, stirs, hauls, picks, swings, digs, hangs, pays, offers, basket).Concat(L(On(TownHold.Shoulder, PersonThing.Plank))).Concat(ActsAtSupper.Rows().Select(a => A(a.name))).Where(a => !All.Contains(a)).ToArray();

    static Kit? KitOf(string build) => kits.TryGetValue(build, out var k) ? k : null;

    static float U(int who, int k) => Seeded.Unit(who, k, Salt);

    public static int LookOf(int who, bool poor)
    {
        const int better = CityWardrobe.Better, worn = CityWardrobe.Looks - better;
        return poor ? better + (int)(U(who, 1) * worn) % worn : (int)(U(who, 1) * better) % better;
    }

    public static (int build, int look) Outfit(CityWardrobe w, int who, PersonAge age, string trade, bool poor = false)
    {
        var may = Wearable(w, who, age, trade);
        return (may[(int)(U(who, 2) * may.Count) % may.Count], LookOf(who, poor));
    }

    public static List<int> Wearable(CityWardrobe w, int who, PersonAge age, string trade)
    {
        var may = new List<int>();
        if (U(who, 7) < Others) trade = null;
        for (int i = 0; i < w.builds.Count; i++)
        {
            var b = w.builds[i];
            if (b.age != age) continue;
            if (age != PersonAge.Grown || trade != null && KitOf(b.name) is { } kit && System.Array.IndexOf(kit.trades, trade) >= 0) may.Add(i);
        }
        if (may.Count == 0)
            for (int i = 0; i < w.builds.Count; i++)
                if (w.builds[i].age == PersonAge.Grown) may.Add(i);
        return may;
    }

    public static bool HasHat(CityWardrobe.Build b, PersonAct act) => !b.loaded || act.hands == HandJob.Jar;

    static PersonAct AtWork(Kit kit, int who, bool cramped)
    {
        var act = Pick(kit.works, who, 0, 2);
        return cramped && WorkStands.Of(act) != WorkStand.None ? NoRoom(kit, who) : act;
    }

    static PersonAct NoRoom(Kit kit, int who) => U(who, 8) < 0.5f && kit.works.FirstOrDefault(a => WorkStands.Of(a) == WorkStand.None) is { } other ? other : Pick(kit.stands, who, 0, 12);

    static PersonAct Pick(PersonAct[] of, int who, int turn, int salt) => of[(int)(Seeded.Unit(who, turn, Salt + salt) * of.Length) % of.Length];

    public static PersonAct Act(string build, int who, PersonAge age, CityStance stance, bool bench, string thing, double world, FolkWeather weather = default, bool cramped = false)
    {
        int turn = TurnOf(who, world);
        bool lamp = thing == Lamp, child = age == PersonAge.Child, old = age == PersonAge.Old;
        var kit = KitOf(build);
        switch (stance)
        {
            case CityStance.Walking when !old && weather.Wet && !lamp && weather.GoesUnder(who): return overhead[(int)(U(who, 9) * overhead.Length) % overhead.Length];
            case CityStance.Walking when !old && !child && weather.Wet && weather.HoldsTheHood(who): return hoodHeld;
            case CityStance.Walking: return old && U(who, 3) < 0.6f ? staffGoes : walks;
            case CityStance.Carrying: return lamp ? lampGoes : child || kit is not { } c ? old ? staffGoes : basket : U(who, 4) < 0.75f ? Pick(c.carries, who, 0, 1) : basket;
            case CityStance.AtWork: return kit is { } w ? AtWork(w, who, cramped) : old ? staffStands : sweeps;
            case CityStance.Sitting: return Pick(bench ? onASeat : onTheGround, who, turn, 3);
            case CityStance.Playing: return Pick(plays, who, turn, 4);
            case CityStance.Buying: return Pick(child ? childStands : buys, who, turn, 5);
            case CityStance.Keeping: return Pick(keeps, who, turn, 6);
            case CityStance.Crafting: return Pick(crafts, who, 0, 7);
            default:
                if (lamp) return lampStands;
                if (thing == Cup) return cup;
                if (child) return Pick(childStands, who, turn, 8);
                float u = U(who, 5);
                if (weather.Wet && u >= 0.5f) return Pick(underRain, who, turn, 11);
                if (old) return u < 0.55f ? staffStands : Pick(idles, who, turn, 9);
                return kit is { } s && u < 0.5f ? Pick(s.stands, who, 0, 10) : Pick(idles, who, turn, 9);
        }
    }

    public static PersonAct Waiting(int who, PersonAge age, double world) => Pick(waits, who, TurnOf(who, world), 13);

    public static PersonAct Dashing(int who, PersonAge age, bool wears) => age == PersonAge.Old ? hoodHeld : !wears && U(who, 10) < 0.55f ? overhead[(int)(U(who, 9) * overhead.Length) % overhead.Length] : runsBare;

    public static int TurnOf(int who, double world) => (int)System.Math.Floor(world / Turn + U(who, 6));

    public static float Since(int who, double world)
    {
        double turns = world / Turn + U(who, 6);
        return (float)((turns - System.Math.Floor(turns)) * Turn);
    }
}
