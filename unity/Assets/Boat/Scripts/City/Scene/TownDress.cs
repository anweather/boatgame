using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The people of a town kept in a file in their own clothes (-city-clothes, #566): which city's wardrobe a place wears (Of, by the start of its key), and each of its people (PlacePerson) as the city's own folk are asked for (FolkAsked): the outfit nearest in colour to the cloth the place gives them, or the very one the place says (MadePlace.wears: the city in the cave); at the act their pose says, their feet or their seat where the place put them, turned as it turned them and by nobody else. Who is spoken with talks, and holds out a hand when asked to. No two of one cut stand side by side (Cuts).
public static class TownDress
{
    const float Seat = 0.43f, Treads = 1.32f;

    static readonly (string starts, string city)[] wears =
    {
        ("cap-", "cap"), ("stilt-", "stilt"), ("hulk-", "hulks"), ("giant-", "giant"), ("rookery-", "rookery"), ("cone-", "cone"), ("chalk-", "chalk"), ("salt-", "salt"), ("bone-", "bone"), ("peak-", "peak"), ("hollow", "hollow"),
        ("fjord-", "fjord"), ("coastal-", "fjord"), ("field-", "chalk"), ("forest-", "fjord"), ("mountain-", "peak"), ("tundra-", "fjord"), ("valley-", "home"),
    };

    static readonly PersonAct talks = PersonActs.Of("talking, standing"), offers = PersonActs.Of("holding it out, standing"), waves = PersonActs.Of("greeting, standing"), packs = PersonActs.Of("packing a basket, standing"), picks = PersonActs.Of("picking fruit, standing"), hammers = PersonActs.Of("hammering"), digs = PersonActs.Of("digging, on the heels"),
        fills = PersonActs.Of("filling a gourd, on the heels"), mends = PersonActs.Of("mending a net"), sleeps = PersonActs.Of("asleep on the back, lying"), basket = PersonActs.Of("carrying a basket"), swings = PersonActs.Of("on a swing, on a seat"), runs = PersonActs.Of("chasing");

    public static string Of(string place) => wears.FirstOrDefault(w => place.StartsWith(w.starts, StringComparison.Ordinal)).city;

    public static bool On(MadePlace place) => CityWardrobe.On && Of(place.key) != null;

    public static PersonAct Act(PlacePerson p, string own, bool walks)
    {
        if (own != null && !walks) return PersonActs.Of(own);
        bool odd = Seeded.Unit(p.number, 5667) < 0.5f;
        return p.pose switch
        {
            PlacePose.Work => p.number % 4 == 0 ? hammers : packs,
            PlacePose.Reach => picks,
            PlacePose.Wave => waves,
            PlacePose.Squat => odd ? digs : fills,
            PlacePose.Give or PlacePose.HandOut or PlacePose.BothOut => offers,
            PlacePose.Mend => mends,
            PlacePose.Sleep => sleeps,
            PlacePose.Swing => swings,
            PlacePose.Run => runs,
            PlacePose.Carry when walks => basket,
            PlacePose.Sack => ActsInTown.On(TownHold.Before, PersonThing.Bale),
            _ => null,
        };
    }

    static CityStance Stance(PlacePose pose, bool walks) => pose switch
    {
        PlacePose.Carry or PlacePose.Sack => CityStance.Carrying,
        PlacePose.Sit or PlacePose.Floor => CityStance.Sitting,
        PlacePose.Play => CityStance.Playing,
        _ => walks ? CityStance.Walking : CityStance.Standing,
    };

    public static FolkAsked Asked(PlacePerson p, MadePlace place, bool walks, int who) => Asked(p, place.wears, walks, who);

    public static FolkAsked Asked(PlacePerson p, Func<PlacePerson, (string outfit, string act)> wears, bool walks, int who)
    {
        var (outfit, act) = wears != null ? wears(p) : default;
        bool seated = act != null && !walks ? PersonActs.Of(act).Seated : p.pose is PlacePose.Sit or PlacePose.Swing or PlacePose.Mend, standsWith = !walks && p.pose is PlacePose.Carry or PlacePose.Sack or PlacePose.Pole;
        bool supper = act != null && ActsAtSupper.Is(PersonActs.Of(act)) || act == EatsOnABench;
        float down = seated && !supper ? Seat : p.pose == PlacePose.Swim ? Treads * p.tall / PlacePerson.Grown : 0f, a = p.turn * Mathf.Deg2Rad;
        return new FolkAsked
        {
            who = who, at = p.at + Vector3.down * down, heading = new Vector2(Mathf.Sin(a), Mathf.Cos(a)), tall = p.tall, age = p.Young ? PersonAge.Child : p.old ? PersonAge.Old : PersonAge.Grown, pace = walks ? 1f : 0f, keeps = true, bench = seated, seat = seated ? Seat : null,
            stance = standsWith ? CityStance.Standing : Stance(p.pose, walks), act = act == null && standsWith && p.pose != PlacePose.Pole ? ActsInTown.On(TownHold.BeforeStanding, PersonThing.TownBasket) : Act(p, act, walks), roofed = p.pose == PlacePose.Sleep, wears = Tone(p.cloth), outfit = outfit,
        };
    }

    const string EatsOnABench = "eating, on a seat";

    public static FolkAsked At(FolkAsked one, in TownMoment m, TownPerson p, double world, float hour)
    {
        switch (m.stage)
        {
            case TownStage.There:
                one.act = ActsAtSupper.Now(one.act, one.who, world, hour);
                one.roofed |= p.dry;
                return one;
            case TownStage.Waits:
                (one.act, one.under, one.stance, one.pace, one.seat, one.bench, one.keeps) = (null, true, CityStance.Standing, 0f, null, false, false);
                return one;
            case TownStage.Rises when m.pace <= 0f:
                (one.act, one.stance, one.pace, one.seat, one.bench) = (null, CityStance.Standing, 0f, null, false);
                return one;
            default:
                (one.act, one.dashes, one.stance, one.pace, one.gone, one.seat, one.bench, one.keeps) = (null, m.stage == TownStage.Runs, CityStance.Walking, m.pace, m.gone, null, false, false);
                return one;
        }
    }

    static Color32? Tone(Color? cloth) => cloth is { } c ? (Color32)c : null;

    public static float Tall(bool child, int number) => child ? Mathf.Lerp(0.98f, 1.25f, Seeded.Unit(number, 5669)) : Mathf.Lerp(1.58f, 1.8f, Seeded.Unit(number, 5669));

    public static PersonAct Spoken(bool givesAHand) => givesAHand ? offers : talks;

    public static Dictionary<int, FolkCut> Cuts(CityWardrobe w, IEnumerable<IReadOnlyList<FolkAsked>> hours) => FolkCut.Handed(w, hours);

    public static int Who(PlacePerson p, bool walks) => p.number * 2 + (walks ? 1 : 0);
}
