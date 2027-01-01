using System.Collections.Generic;
using UnityEngine;

// Who of the village sits where in the ship that carries them (#1627, S07), by household, in the ship's own frame (ShipPlan): a place on her decks by day, one to sleep in by night with the children in a heap on the sail, and one below for heavy weather, each clear of the wheel, the stairs, the hatch, the ladders, the pin rails and what her own look lays on her decks, with a way left past them on every deck (CarryPlanTests hold it). And what each carries that they would not leave behind, what it and they weigh, and where it lies. Nothing here moves: PeopleCarried says who is aboard, AboardAlive how they live there. The old song's singers who live with them (Singers of them, after the twenty-four) go with the lore keeper's household and sit about the ring.
public enum DeckHours { Day, Night, Below }

public readonly struct DeckSeat
{
    public readonly Vector3 at;
    public readonly float turn, seat;
    public readonly Posture posture;
    public readonly string[] acts;

    public DeckSeat(float x, float deck, float z, float turn, Posture posture, float seat = 0f, params string[] acts)
    {
        at = new Vector3(x, deck, z);
        this.turn = turn;
        this.posture = posture;
        this.seat = seat;
        this.acts = acts;
    }

    public bool Lies => posture == Posture.Curled;
}

public readonly struct Saved
{
    public readonly PersonThing thing;
    public readonly float weighs;
    public readonly string going, what;

    public Saved(PersonThing thing, float weighs, string going, string what)
    {
        this.thing = thing;
        this.weighs = weighs;
        this.going = going;
        this.what = what;
    }

    public bool Any => thing != PersonThing.None;
}

public static class CarryPlan
{
    public const int People = HomeCast.Count, Singers = 5, Everybody = People + Singers;
    public const float GrownWeighs = 68f, OldWeighs = 58f, ChildWeighs = 26f, Seated = 0.36f, Lying = 0.14f, Stands = 0.95f;

    const float Main = ShipPlan.MainDeck, Low = ShipPlan.LowerDeck, Wheel = ShipPlan.WheelDeck, Fore = ShipPlan.ForeDeck;
    const float Sail = 0.05f;
    public static readonly Vector3 SailAt = new(0.12f, Main + 0.012f, 4.16f);
    const Posture St = Posture.Stand, Se = Posture.Seat, Fl = Posture.Floor, Up = Posture.KneesUp, Cu = Posture.Curled;

    public static readonly int[][] Households = Grouped();

    public static readonly int[] FireKeepers = { HomeCast.Ratasen, HomeCast.Nel, HomeCast.Kas, HomeCast.Nel };

    public static readonly int[] BowlGoes = { HomeCast.Ratasen, HomeCast.Nel, HomeCast.Kas, HomeCast.Pogok, HomeCast.Vikir, HomeCast.Riramu };

    public const int BringsTheFire = HomeCast.Nel, Sings = HomeCast.Riramu, ForgetsSomething = HomeCast.Kal, OldOne = HomeCast.Ratasen, GivesTheArm = HomeCast.Kas, SitsDownFirst = HomeCast.Ratasen;

    public static readonly (int giver, int old)[] Arms = { (HomeCast.Kas, HomeCast.Ratasen), (HomeCast.Zer, HomeCast.Neth) };

    public static readonly (int left, int right) PotBetween = (HomeCast.Moralik, HomeCast.Sano);

    static readonly string[] talk = { "hands in the lap", "talking", "hands on the knees", "nodding", "a hand to the ear", "chin in hand" }, watch = { "arms round the knees", "leaning back" }, craft = { "whittling", "hands on the knees", "whittling" }, rail = { "at the rail", "at the rail", "shading the eyes", "at the rail" }, looks = { "listening", "hands on the hips", "shading the eyes" };

    public static readonly DeckSeat[] Day = Placed((HomeCast.Nel, new(-0.54f, Main, 3.27f, 35f, Fl, 0f, talk)), (HomeCast.Kas, new(-0.95f, Main, 3.97f, 85f, Fl, 0f, "twisting cord", "talking", "twisting cord")), (HomeCast.Ratasen, new(0.16f, Main, 3.11f, -10f, Fl, 0f, talk)),
        (HomeCast.Pogok, new(-0.54f, Main, 4.83f, 145f, Fl, 0f, "hands on the knees", "clapping", "leaning back")), (HomeCast.Vikir, new(0.54f, Main, 4.83f, -145f, Fl, 0f, "chin in hand", "hands in the lap", "rubbing the hands")), (HomeCast.Riramu, new(0.95f, Main, 3.97f, -95f, Fl, 0f, "talking", "pointing up", "hands in the lap", "nodding")),
        (HomeCast.Nek, new(-1f, Wheel, -9.78f, 0f, St, 0f, "weaving at the loom")), (HomeCast.Famer, new(-2.95f, Main, -0.42f, 90f, Posture.Own, 0.42f, "mending a net")),
        (HomeCast.Neth, new(-2.95f, Main, -3.05f, 90f, Se, 0.445f, "hands on the knees", "chin in hand", "nodding")), (HomeCast.Zer, new(-2.95f, Main, -2.5f, 90f, Se, 0.445f, "plaiting a basket", "talking", "plaiting a basket")),
        (HomeCast.Moralik, new(1.55f, Fore, 10.1f, 90f, St, 0f, rail)), (HomeCast.Sano, new(-1f, Wheel, -13.42f, 0f, Se, 0.5f, talk)), (HomeCast.Tarith, new(0.4f, Wheel, -13.42f, 0f, Se, 0.5f, "hands on the knees", "chin in hand")), (HomeCast.Sugon, new(-0.42f, Wheel, -13.42f, 0f, Se, 0.5f, "hands in the lap", "rubbing the hands")), (HomeCast.Kal, new(0.95f, Wheel, -8.95f, 0f, St, 0f, rail)),
        (HomeCast.Rar, new(1.15f, Low, -6.55f, 170f, St, 0f, "stirring a pot")), (HomeCast.Niloth, new(-1.62f, Fore, 9.75f, -90f, St, 0f, rail)),
        (HomeCast.Sukir, new(1.75f, Main, 0.75f, -90f, Fl, 0f, craft)), (HomeCast.Loth, new(1.75f, Main, 1.5f, -110f, Fl, 0f, "talking", "hands on the knees", "nodding")), (HomeCast.Kemu, new(1.2f, Main, 0.2f, 20f, Fl, 0f, "playing with a canoe")),
        (HomeCast.Zenogok, new(0.5f, Fore, 9.75f, -110f, Fl, 0f, "whittling", "nodding", "talking")), (HomeCast.Viri, new(-0.4f, Fore, 9.2f, 50f, Fl, 0f, talk)), (HomeCast.Pono, new(-0.15f, Fore, 10.2f, 160f, Fl, 0f, "hands on the knees", "clapping")), (HomeCast.Potath, new(0.3f, Fore, 9.05f, -10f, Fl, 0f, "hands in the lap", "rubbing the hands")));

    public static readonly DeckSeat[] Night = Placed((HomeCast.Ratasen, new(0.2f, Main, 3.05f, 180f, Up, 0f, "asleep on the knees")), (HomeCast.Nel, new(-0.28f, Main, 3.08f, 176f, Up, 0f, "asleep on the knees")), (HomeCast.Kas, new(-0.76f, Main, 3.05f, 172f, Up, 0f, "asleep on the knees")),
        Asleep(HomeCast.Pogok, -0.3f, Main + Sail, 3.6f, 262f), Asleep(HomeCast.Vikir, -0.16f, Main + Sail, 3.95f, 281f), Asleep(HomeCast.Kal, -0.3f, Main + Sail, 4.38f, 256f), Asleep(HomeCast.Pono, -0.14f, Main + Sail, 4.72f, 284f),
        Asleep(HomeCast.Tarith, 0.92f, Main + Sail, 3.62f, 280f), Asleep(HomeCast.Sugon, 0.74f, Main + Sail, 3.96f, 258f), Asleep(HomeCast.Kemu, 0.96f, Main + Sail, 4.3f, 287f), Asleep(HomeCast.Potath, 0.78f, Main + Sail, 4.68f, 262f),
        Asleep(HomeCast.Loth, 1.5f, Main, 0.95f, 0f), Asleep(HomeCast.Sukir, 1.92f, Main, 0.98f, 0f), Asleep(HomeCast.Sano, -2.2f, Main, -2.75f, 0f), Asleep(HomeCast.Moralik, -1.25f, Main, -9.7f, 0f),
        Asleep(HomeCast.Zenogok, 0.55f, Fore, 9.42f, 0f), Asleep(HomeCast.Viri, 0.12f, Fore, 9.38f, 0f), Asleep(HomeCast.Rar, -0.32f, Fore, 9.42f, 0f),
        (HomeCast.Niloth, new(-1.62f, Fore, 9.75f, -90f, St, 0f, "at the rail", "listening", "at the rail")), Asleep(HomeCast.Nek, -1.55f, Wheel, -10.35f, 0f),
        (HomeCast.Neth, new(-0.82f, Main, -11.75f, 90f, Se, 0.445f, "nodding off")), (HomeCast.Zer, new(-0.82f, Main, -11.15f, 90f, Se, 0.445f, "nodding off")), (HomeCast.Riramu, new(0.82f, Main, -11.75f, -90f, Se, 0.445f, "nodding off")), (HomeCast.Famer, new(0.82f, Main, -11.15f, -90f, Se, 0.445f, "nodding off")));

    public static readonly DeckSeat[] Below = Placed(Sits(HomeCast.Ratasen, 1, 3.2f), Sits(HomeCast.Nel, 1, 3.72f), Sits(HomeCast.Kas, 1, 4.24f), Sits(HomeCast.Pogok, -1, 3.2f), Sits(HomeCast.Vikir, -1, 4.24f), (HomeCast.Nek, new(-1.25f, Main, -9.7f, 90f, Up, 0f, watch)),
        Sits(HomeCast.Moralik, -1, -1.05f), Sits(HomeCast.Sano, -1, -1.6f), Sits(HomeCast.Sugon, -1, -2.12f), Sits(HomeCast.Tarith, -1, -3.95f), Sits(HomeCast.Kal, 1, -3.95f),
        Sits(HomeCast.Rar, 1, 0.35f), Sits(HomeCast.Niloth, -1, 0.35f), Sits(HomeCast.Zenogok, 1, -5.95f), Sits(HomeCast.Viri, 1, -5.42f), Sits(HomeCast.Pono, -1, -5.95f), Sits(HomeCast.Potath, -1, -5.42f),
        Sits(HomeCast.Sukir, 1, 6.05f), Sits(HomeCast.Loth, -1, 6.05f), Sits(HomeCast.Kemu, -1, 6.6f),
        (HomeCast.Neth, new(-0.82f, Main, -11.75f, 90f, Se, 0.445f, "hands on the knees", "nodding")), (HomeCast.Zer, new(-0.82f, Main, -11.15f, 90f, Se, 0.445f, "hands in the lap", "talking")), (HomeCast.Riramu, new(0.82f, Main, -11.75f, -90f, Se, 0.445f, "hands in the lap", "talking")), (HomeCast.Famer, new(0.82f, Main, -11.15f, -90f, Se, 0.445f, "chin in hand", "hands on the knees")));

    public static readonly Saved[] Saves = Held((HomeCast.Nel, new(PersonThing.FirePot, 4f, "carrying the fire", "the fire in a pot")), (HomeCast.Pogok, new(PersonThing.Bundle, 5f, "carrying a bundle", "the sleeping mats")), (HomeCast.Vikir, new(PersonThing.Gourd, 2f, "a gourd held close", "seed nuts in a gourd")),
        (HomeCast.Nek, new(PersonThing.Comb, 1f, "a comb held close", "the loom's comb")), (HomeCast.Riramu, new(PersonThing.Bundle, 4f, "carrying a bundle", "her daughter's cloth")), (HomeCast.Famer, new(PersonThing.NetRoll, 9f, "carrying a net", "the net he was mending")),
        (HomeCast.Sano, new(PersonThing.CookPot, 12f, "the pot between two, right hand", "the cooking pot, between two")), (HomeCast.Tarith, new(PersonThing.FullBasket, 6f, "carrying a basket", "a basket of roots")), (HomeCast.Kal, new(PersonThing.Toy, 0.5f, "a toy held close", "the canoe he went back for")),
        (HomeCast.Rar, new(PersonThing.BirdBasket, 2f, "carrying a bird", "a hen in a basket")), (HomeCast.Niloth, new(PersonThing.NetRoll, 12f, "carrying a net", "the long net")),
        (HomeCast.Sukir, new(PersonThing.FullBasket, 14f, "carrying a basket", "adzes and line, under the leaves")), (HomeCast.Loth, new(PersonThing.Bundle, 6f, "carrying a bundle", "sailcloth")), (HomeCast.Zenogok, new(PersonThing.NetRoll, 8f, "carrying a net", "the reef net")), (HomeCast.Viri, new(PersonThing.FullBasket, 10f, "carrying a basket", "salt and dried fish")), (HomeCast.Potath, new(PersonThing.Bundle, 3f, "carrying a bundle", "a bundle as big as he is")));

    static readonly string[] sitting = { "arms round the knees", "leaning back", "arms round the knees" };

    static readonly DeckSeat[] GuestsDay = GuestsAt(sitting, Main, (2.1f, 4.4f), (-2.1f, 4.4f), (2.1f, 3.3f), (2.1f, -1.75f), (2.1f, -0.9f));
    static readonly DeckSeat[] GuestsNight = GuestsAt(new[] { "asleep on the knees" }, Main, (2.1f, 4.4f), (-2.1f, 4.4f), (2.1f, 3.3f), (2.1f, -1.75f), (2.1f, -0.9f));
    static readonly DeckSeat[] GuestsBelow = GuestsAt(watch, Low, (2.1f, 2.3f), (2.1f, -1.5f), (-2.45f, -2.95f), (2.1f, -2.2f), (-2.8f, 1.8f));

    static DeckSeat[] GuestsAt(string[] acts, float deck, params (float x, float z)[] at) => System.Array.ConvertAll(at, p => new DeckSeat(p.x, deck, p.z, p.x > 0f ? -90f : 90f, Up, 0f, acts));

    static readonly Dictionary<int, Vector3> Stowed = new()
    {
        [HomeCast.Pogok] = new(-1.15f, Main + 0.14f, 5.0f), [HomeCast.Vikir] = new(0.98f, Main + 0.09f, 4.62f), [HomeCast.Nek] = new(-2.08f, Wheel + 0.02f, -9.55f), [HomeCast.Riramu] = new(1.22f, Main + 0.14f, 4.42f), [HomeCast.Famer] = new(-2.95f, Main + 0.12f, -1.05f),
        [HomeCast.Sano] = new(2.55f, Main + 0.34f, 2f), [HomeCast.Tarith] = new(1.02f, Wheel + 0.13f, -13.45f), [HomeCast.Rar] = new(-0.9f, Main + 0.13f, 7.72f), [HomeCast.Niloth] = new(-1.85f, Fore + 0.12f, 9.1f),
        [HomeCast.Sukir] = new(2.3f, Main + 0.13f, 0.02f), [HomeCast.Loth] = new(2.32f, Main + 0.14f, 1.62f), [HomeCast.Zenogok] = new(0.95f, Fore + 0.12f, 10.6f), [HomeCast.Viri] = new(-0.85f, Fore + 0.13f, 9.02f), [HomeCast.Potath] = new(0.72f, Fore + 0.14f, 8.95f), [HomeCast.Kal] = new(1.25f, Wheel + 0.1f, -9.05f),
    };

    static (int, DeckSeat) Asleep(int who, float x, float deck, float z, float head) => (who, new(x, deck, z, head, Cu, 0f, "asleep"));

    static (int, DeckSeat) Sits(int who, int side, float z) => (who, new(side * 1.62f, Low, z, side > 0 ? -90f : 90f, Up, 0f, watch));

    static DeckSeat[] Placed(params (int who, DeckSeat seat)[] all)
    {
        var seats = new DeckSeat[People];
        foreach (var (who, seat) in all) seats[who] = seat;
        return seats;
    }

    static Saved[] Held(params (int who, Saved what)[] all)
    {
        var saves = new Saved[Everybody];
        foreach (var (who, what) in all) saves[who] = what;
        return saves;
    }

    static int[][] Grouped()
    {
        var by = new SortedDictionary<int, List<int>>();
        for (int i = 0; i < People; i++)
        {
            if (!by.TryGetValue(HomeCast.All[i].hut, out var l)) by[HomeCast.All[i].hut] = l = new List<int>();
            l.Add(i);
        }
        var all = new List<int[]>();
        foreach (var l in by.Values) all.Add(l.ToArray());
        return all.ToArray();
    }

    public static bool Guest(int who) => who >= People;

    public static int HouseholdOf(int who)
    {
        if (Guest(who)) return HouseholdOf(Sings);
        for (int k = 0; k < Households.Length; k++)
            if (System.Array.IndexOf(Households[k], who) >= 0) return k;
        return -1;
    }

    public static DeckSeat SeatOf(int who, DeckHours g) => Guest(who) ? (g switch { DeckHours.Night => GuestsNight, DeckHours.Below => GuestsBelow, _ => GuestsDay })[who - People] : (g switch { DeckHours.Night => Night, DeckHours.Below => Below, _ => Day })[who];

    public static AgeBand AgeOf(int who) => who is HomeCast.Ratasen or HomeCast.Riramu or HomeCast.Famer or HomeCast.Neth or HomeCast.Zer ? AgeBand.Old : who is HomeCast.Pogok or HomeCast.Vikir or HomeCast.Tarith or HomeCast.Kal or HomeCast.Sugon or HomeCast.Kemu or HomeCast.Pono or HomeCast.Potath ? AgeBand.Child : AgeBand.Grown;

    public static float Weighs(int who) => AgeOf(who) switch { AgeBand.Old => OldWeighs, AgeBand.Child => ChildWeighs, _ => GrownWeighs };

    public static bool LiesStowed(int who, out Vector3 at) => Stowed.TryGetValue(who, out at);

    public static (float mass, Vector3 at) Load(int who, DeckHours g)
    {
        var s = SeatOf(who, g);
        return (Weighs(who), s.at + Vector3.up * (s.Lies ? Lying : s.posture == Posture.Stand ? Stands : Seated));
    }

    public static IEnumerable<(float mass, Vector3 at)> Loads(System.Func<int, bool> aboard, DeckHours g, int singers = 0)
    {
        for (int k = 0; k < singers && aboard(Sings); k++) yield return Load(People + k, g);
        for (int i = 0; i < People; i++)
        {
            if (!aboard(i)) continue;
            yield return Load(i, g);
            if (Saves[i].Any) yield return (Saves[i].weighs, LiesStowed(i, out var lies) ? lies : SeatOf(i, g).at + Vector3.up * Seated);
        }
    }

    public static (float mass, Vector3 middle) Sum(System.Func<int, bool> aboard, DeckHours g)
    {
        float mass = 0f;
        var moment = Vector3.zero;
        foreach (var (m, at) in Loads(aboard, g))
        {
            mass += m;
            moment += at * m;
        }
        return (mass, mass > 0f ? moment / mass : Vector3.zero);
    }
}
