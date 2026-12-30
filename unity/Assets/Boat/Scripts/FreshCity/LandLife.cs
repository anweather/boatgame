using System;
using System.Collections.Generic;
using UnityEngine;

// What grows and lives on one kind of ground before its city (#1807), as the table the living land is made by (LivingLand, LivingHerds), the planner asks (LivingAsked) and its people change (LivingChanged): which of six kinds of growth a place bears, the few great old things and the reason of each, what animals tread between, the bodies and caps that lay or stood there first, what is planted, cut and fenced afterwards, and the words for it. As it stands here it is the green downs'; each other ground says only where it differs, in a file of its own.
public class LandLife
{
    public delegate void OldBy(string why, Func<Vector2, float> reason);

    static readonly LandLife downs = new();

    static readonly Dictionary<string, LandLife> byBiome = new()
    {
        ["downs"] = downs,
        [PlantRules.ConeBiome] = new LifeOnLava(),
        ["mangrove"] = new LifeInMud(),
        [PlantRules.SaltBiome] = new LifeOnSalt(),
        ["whalefall"] = new LifeAmongBones(),
        ["birdmount"] = new LifeOfBirds(),
        [PlantRules.GiantBiome] = new LifeOnAHide(),
        ["fungus"] = new LifeUnderCaps(),
    };

    public static LandLife Of(string biome) => byBiome.TryGetValue(biome ?? "", out var life) ? life : downs;

    public static bool Known(string biome) => byBiome.ContainsKey(biome ?? "");

    public static IEnumerable<string> Biomes => byBiome.Keys;

    public virtual string OldName => "the old oak";

    public virtual string OldStreet => "Oak Street";

    public virtual string OldWhy => "from the market to the great oak, older than the city: ";

    public virtual string Beaten => ", where the herds had trodden it";

    public virtual string MeadowIs => "the meadow, open and deep already";

    public virtual string Spares => "the tallest of the wood the city was cut from, spared by those who cut it";

    public virtual string SoughtFor => "to the thickest of the oak wood, where wedges, rollers and firing for the lime are cut";

    public virtual FieldsWanted FieldsHigh => null;

    public virtual int OfAReason => LivingLand.TreesOfAReason;

    public virtual float OldApart => LivingLand.TreesApart;

    public virtual float SaltKills => LivingLand.SaltKills;

    public virtual float SteepestTrack => LivingHerds.SteepestTrack;

    public virtual float SquareRound => LivingAsked.SquareRound;

    public virtual bool Marshes => true;

    public virtual bool ReedFloods => true;

    public virtual float WalkToOld => LivingAsked.WalkToIt;

    public virtual float FlatEnough => LivingAsked.FlatEnough;

    public virtual float TrackNoWorse => LivingAsked.NoWorse;

    public virtual float TrackNoSteeper => LivingAsked.NoSteeper;

    public virtual float TrackFollowed => LivingAsked.Followed;

    public virtual bool OldByTheFields => false;

    public virtual string WorksBecause => null;

    public virtual Grows WorksBy => Grows.Nothing;

    public virtual float WorksWant => 0f;

    public virtual string KeepsBecause => null;

    public virtual Haunt KeepsClear => Haunt.Gulls;

    public virtual PeoplePlant KeepsMark => null;

    public virtual float KeepsRound => 0f;

    public virtual List<GreatCap> CapsFirst(LandRead read) => read.Recipe.land.caps > 0 ? GreatCap.Grown(read, read.Recipe.land.caps) : new();

    public virtual List<GreatWhale> WhalesFirst(LandField land, IslandShape shape, LandRecipe asked) => asked.whales > 0 ? GreatWhale.Stranded(land, shape, asked.whales) : new();

    public virtual void Readied(LivingLand l) { }

    public virtual bool Strand(LivingLand l, int c) => l.Land.v[c] < LivingLand.StrandHigh && l.toSea.v[c] < LivingLand.StrandWithin;

    public virtual Grows Best(LivingLand l, int c)
    {
        var read = l.read;
        float slope = read.slope.v[c];
        if (slope > LivingLand.BareSlope || l.soil.v[c] < LivingLand.ThinSoil && slope > LivingLand.ThinSlope) return Grows.Bare;
        bool byStream = read.toStream.v[c] < LivingLand.ReedTo && read.overStream.v[c] < LivingLand.ReedOver;
        if (slope < LivingLand.ReedSlope && l.wet.v[c] > LivingLand.ReedWet && (byStream || l.wet.v[c] > LivingLand.ReedPool) && l.salt.v[c] < 0.75f) return Grows.Reed;
        float wood = l.WoodWorth(c) - l.herds.v[c] * LivingLand.HerdsKeep;
        if (wood > LivingLand.WoodFrom) return Grows.Wood;
        return wood > LivingLand.ScrubFrom && l.herds.v[c] < 0.55f ? Grows.Scrub : Grows.Meadow;
    }

    public virtual bool Bears(LivingLand l, int c, Vector2 p) => l.Land.v[c] >= 2.5f && l.read.Dry(p) && l.read.slope.v[c] <= 0.24f && l.soil.v[c] >= 0.45f && l.salt.v[c] <= 0.45f && l.grows[c] is not (Grows.Reed or Grows.Bare or Grows.Strand or Grows.Bed) && l.read.toStream[p] >= 6f;

    public virtual void Oldest(LivingLand l, OldBy of)
    {
        var read = l.read;
        List<Vector2> heads = new(read.springs), meets = Meets(l);
        of("where two streams meet, on ground the floods feed and never take", p => LivingLand.Near(meets, p, 14f, 48f));
        of("by a spring, wet in the driest summer", p => LivingLand.Near(heads, p, 8f, 40f));
        of("in the lee of the hill, on the deepest soil", p => read.shelter[p] > 0.45f && read.toStream[p] > 24f ? read.shelter[p] : 0f);
        of("alone in the meadow: the herds lie in its shade and dung its roots", p => l.At(p) == Grows.Meadow && l.Round(p, 28f, Grows.Meadow) > 0.9f ? l.herds[p] : 0f);
        of("on the bank over the stream, its roots in the water and its foot dry", p => read.toStream[p] is > 7f and < 22f && read.overStream[p] is > 1.4f and < 5f ? 0.8f : 0f);
        of("the last of the first wood, on ground the water never touched", p => l.At(p) == Grows.Wood && l.Round(p, 24f, Grows.Wood) > 0.85f ? Untouched(l, p) : 0f);
    }

    protected static float Untouched(LivingLand l, Vector2 p) => 1f - Mathf.Clamp01(Mathf.Abs(l.Land[p] - l.read.land.hills[p]) / 2f);

    protected static List<Vector2> Meets(LivingLand l)
    {
        var meets = new List<Vector2>();
        foreach (var s in l.read.land.streams.all)
            if (s.into >= 0) meets.Add(l.read.land.Station(s, s.many - 1));
        return meets;
    }

    public virtual GreatTree Great(Vector2 at, float size, string why) => Oak(at, size, why);

    static GreatTree Oak(Vector2 at, float size, string why) => new() { at = at, size = size, crown = 5.4f * size, stem = 0.45f * size, why = why };

    protected static HauntRow Row(Haunt haunt, int most, float apart, float reach, string why, Func<int, float> worth) => new() { haunt = haunt, most = most, apart = apart, reach = reach, why = why, worth = worth };

    public virtual HauntRow Drinks(LivingLand l) => Row(Haunt.Drink, LivingHerds.MostDrinks, LivingHerds.DrinksApart, 6f, "a low bank with open ground beside it", c =>
    {
        var read = l.read;
        if (read.toStream.v[c] is < 1f or > 7f || read.overStream.v[c] > LivingHerds.DrinkOver || read.slope.v[c] > LivingHerds.DrinkSlope || l.Land.v[c] < 1.2f) return 0f;
        return 1f + l.soil.v[c] * 0.5f - read.slope.v[c] * 4f - l.salt.v[c];
    });

    public virtual IEnumerable<HauntRow> Haunts(LivingLand l, HauntShares s)
    {
        yield return Grazes(l, s, "level deep grass within a walk of water");
        yield return LiesUp(l, s, "the wood's edge out of the wind, where they see who comes", 0.24f);
        yield return LicksSalt(l, "a low shore out of the wind, where they lick the salt");
        yield return Burrows(l, "a dry bank in the sun, soil deep enough to dig");
        yield return Row(Haunt.Geese, LivingHerds.MostGeese, LivingHerds.GeeseApart, 14f, "short grass beside the reeds", c => l.grows[c] == Grows.Meadow && s.reed.v[c] > 0.12f ? s.reed.v[c] * 3f + s.meadow.v[c] : 0f);
        yield return Nests(l, "bare chalk over the sea, where nothing climbs");
    }

    protected static HauntRow Grazes(LivingLand l, HauntShares s, string why) => Row(Haunt.Graze, LivingHerds.MostGraze, LivingHerds.GrazeApart, LivingHerds.GrazeReach, why, c => l.grows[c] == Grows.Meadow && s.meadow.v[c] > 0.6f && l.read.slope.v[c] < 0.16f && s.fromWater.v[c] < LivingHerds.Walks ? l.herds.v[c] + s.meadow.v[c] + l.soil.v[c] * 0.4f - l.salt.v[c] * 0.6f : 0f);

    protected static HauntRow LiesUp(LivingLand l, HauntShares s, string why, float steepest) => Row(Haunt.Lie, LivingHerds.MostLie, LivingHerds.LieApart, 9f, why, c => l.grows[c] == Grows.Wood && s.wood.v[c] is > 0.4f and < 0.75f && s.fromWater.v[c] < LivingHerds.Walks && l.read.slope.v[c] < steepest ? 0.6f + l.read.shelter.v[c] + l.sun.v[c] * 0.4f : 0f);

    protected static HauntRow LicksSalt(LivingLand l, string why) => Row(Haunt.Salt, LivingHerds.MostSalt, LivingHerds.SaltApart, 8f, why, c => l.grows[c] is Grows.Strand or Grows.Bed && l.toSea.v[c] is > 6f and < 16f && l.read.slope.v[c] < 0.16f ? 1f + l.beasts.Quiet(l.Land.At(c)) * LivingHerds.SaltLee - l.read.slope.v[c] * 3f : 0f);

    protected static HauntRow Burrows(LivingLand l, string why) => Row(Haunt.Warren, LivingHerds.MostWarrens, LivingHerds.WarrenApart, 12f, why, c => l.grows[c] is Grows.Meadow or Grows.Scrub && l.read.slope.v[c] is > 0.13f and < 0.34f && l.wet.v[c] < 0.4f && l.soil.v[c] > 0.3f ? l.sun.v[c] * 1.4f + l.soil.v[c] - l.salt.v[c] * 0.5f : 0f);

    protected static HauntRow Nests(LivingLand l, string why) => Row(Haunt.Gulls, LivingHerds.MostGulls, LivingHerds.GullsApart, 12f, why, c => l.grows[c] == Grows.Bare && l.toSea.v[c] < 40f && l.Land.v[c] > 7f && l.read.slope.v[c] > 0.6f ? 1f + Mathf.Min(1f, l.Land.v[c] / 30f) : 0f);

    public virtual float Soil(Grows grows) => grows switch { Grows.Meadow => 1f, Grows.Scrub => 0.7f, Grows.Wood => LivingAsked.WoodToClear, _ => 0f };

    public virtual float SoilAt(LivingLand l, int c) => Soil(l.grows[c]);

    public virtual float Through(Grows grows) => grows switch { Grows.Wood => LivingAsked.ThroughAWood, Grows.Scrub => LivingAsked.ThroughScrub, _ => 1f };

    public virtual PeoplePlant RoundTheOld => null;

    public virtual PeoplePlant Stump => new() { kind = IslandPlant.ShelfStump, shapes = 2, small = 0.32f, large = 0.5f, stem = 0.3f, sunk = LivingChanged.StumpSunk };

    public virtual PeoplePlant Hedge => new() { kind = IslandPlant.Hawthorn, shapes = 2, small = LivingChanged.HedgeSize * 0.85f, large = LivingChanged.HedgeSize * 1.2f, stem = 0.08f, sunk = LivingChanged.HedgeSunk };

    public virtual PeoplePlant Orchard => new() { kind = IslandPlant.Oak, shapes = 3, small = LivingChanged.OrchardSize * 0.78f, large = LivingChanged.OrchardSize * 1.15f, stem = 0.2f, sunk = 0.1f, crown = 5.6f, high = 0.9f, apart = LivingChanged.TreeApart, rows = LivingChanged.RowApart };
}

public sealed class PeoplePlant
{
    public IslandPlant kind;
    public int shapes = 1;
    public float small = 1f, large = 1f, stem, sunk, crown, high = 1f, apart = 6f, rows = 7f;
}

public sealed class FieldsWanted
{
    public float over = float.MinValue, under = 40f, slope = 0.13f, walk = 1500f, lee;
}
