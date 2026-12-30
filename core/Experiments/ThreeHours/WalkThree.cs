// What a crew does with its three hours (docs/work/reviews/three-hours), a part of the first hour's own program (Walk): each time it stands ashore with nothing in hand it is written down what could make it leave (Pull): what is asked, told, to be found out, seen from the boat, in the hand. A curious crew goes where it has not been before anything else and walks up to the view when it gets there; an easily bored one does nothing twice that brought it nothing, looks in at the landing only, and puts the game down when five minutes have shown it nothing new: that is written down too, and it goes on as if somebody had said "one more". How long each thing takes and when each has had enough is the program's guess.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public enum Temper { Curious, Bored }

public readonly record struct Pull(string kind, string what, bool isNew);

public readonly record struct Ashore(double played, float hour, List<Pull> pulls, string chose);

public sealed partial class Walk
{
    public const float SeenFrom = 5000f, UpToTheView = 240f, AtTheView = 40f, AtTheLanding = 90f, WithPeople = 120f, HadEnough = 300f, OnFrom = 8f;

    public Temper temper;
    public bool three;
    public readonly List<Ashore> ashore = new();
    public readonly List<double> putDown = new();
    readonly HashSet<long> sighted = new();
    readonly Dictionary<string, int> times = new(StringComparer.Ordinal);
    readonly HashSet<string> asked = new(StringComparer.Ordinal);
    int looked, idleFor;
    double lastNew;

    public void LivesThree(Temper temper)
    {
        this.temper = temper;
        lives = OneThing;
        atTheVillage = Gives;
        if (three) hears = HearsBoth;
        if (seaCounts || along) sails = SailsWithThem;
    }

    public PaceSettings Pace => pace;

    public int Lands => lands.Count;

    public int ShoresStoodOn => walked.Count - 2;

    int Times(string deed) => times.TryGetValue(deed, out int n) ? n : 0;

    void Counts(string deed) => times[deed] = Times(deed) + 1;

    public bool IsNew(Moment m) => m.kind switch
    {
        Kind.Again or Kind.Waits => false,
        Kind.Told => worthTelling.Contains(m.what),
        _ => m.what != "a new day" && !m.what.StartsWith("crossed") && !m.what.StartsWith("ashore: ") | m.kind == Kind.Sees && !m.what.Contains("on one's feet"),
    };

    double LastNew()
    {
        for (; looked < book.Count; looked++)
            if (IsNew(book[looked])) lastNew = book[looked].played;
        return lastNew;
    }

    int sailingsSeen;
    List<KnownIsles.Isle> roundHome;

    void SeesFromTheBoat()
    {
        for (; sailingsSeen < sailings.Count; sailingsSeen++)
            foreach (var m in sailings[sailingsSeen].way)
                foreach (var i in roundHome ??= isles.isles.Where(i => World.Distance(i.centre, home.centre) < 20000f).ToList())
                    if (!sighted.Contains(i.key) && !m.Dark() && KnownIsles.FromShore(i, m.at) < SeenFrom) sighted.Add(i.key);
    }

    string NameOf(Ask a) => a.archetype == "hand" ? $"{Wanted(a).what} for somebody" : Parcels.Is(a) ? "a parcel over the water" : asks.shore.OverTheWater(Wanted(a).what) ? $"{Wanted(a).what} from over the water" : $"{Wanted(a).what} for the board";

    List<Pull> Pulls()
    {
        var all = new List<Pull>();
        foreach (var a in asks.board.Where(a => a.state == AskState.Offered)) all.Add(new Pull("asked", NameOf(a), !asked.Contains(NameOf(a))));
        foreach (var a in asks.hands.all.Where(a => a.state == AskState.Offered && Wanted(a).what == Errands.TorchGood).Take(1)) all.Add(new Pull("asked", NameOf(a), !asked.Contains(NameOf(a))));
        foreach (var told in Known())
        {
            all.Add(new Pull("told", $"{KnownHere.SignOf(told).seen}, {Km(told):0.0} km{(lands.Contains(LandOf(told)) ? ", land they know" : "")}", !lands.Contains(LandOf(told))));
            if (three && KnownHere.Two.Question?.Invoke(told.number) is { } asks) all.Add(new Pull("to find out", asks, true));
        }
        foreach (var f in ToGive()) all.Add(new Pull("in the hand", $"{Finds.Of(f).what}{(known.Contains(f) ? ": it belongs to somebody across the water" : ", and nobody says whose")}", known.Contains(f)));
        foreach (var i in isles.isles.Where(i => sighted.Contains(i.key) && !walked.Contains(i.key)).OrderBy(i => World.Distance(i.centre, home.centre)).Take(3))
            if (World.Distance(i.centre, home.centre) < 14000f) all.Add(new Pull("seen", $"an island passed by: {ShoreSigns.LandOf(i.biome).seen}", true));
        if (!masted) all.Add(new Pull("asked", "the raft has no mast", true));
        return all;
    }

    IEnumerable<ShoreTold> Known() => new[] { shores.From(HomeIsle.key), three ? shores.Other(HomeIsle.key) : null }.Where(t => t != null && !walked.Contains(t.to) && heardOf.Contains(t.number));

    string LandOf(ShoreTold t) => ShoreSigns.LandOf(isles.Of(t.to).biome).seen;

    ShoreTold Told() => Known().OrderBy(t => lands.Contains(LandOf(t))).ThenBy(Km).FirstOrDefault();

    bool ItIsTheVillage() => Told() is { } t && isles.Of(t.to).byHand;

    bool AsksWhatThereIs()
    {
        if (Known().Any() || askedRound >= 3 + 3 * sailings.Count || Nearest(60f) < 0) return false;
        askedRound++;
        return Talks(60f, 35.0);
    }

    int askedRound;

    static float Km(ShoreTold t) => World.Distance(t.at, t.toward) / 1000f;

    void Writes(List<Pull> pulls, string chose) => ashore.Add(new Ashore(played, SkyHour, pulls, chose));

    HashSet<string> givenOnTheWay;

    void HearsBoth(KnownIsles.Isle isle)
    {
        bool two = isle == HomeIsle;
        if (two) TellsTwo();
        shores.Been(walked);
        if (two) shores.NoLongerTellsOf(isle.key, walked);
        givenOnTheWay = shores.Given();
        var next = new ShoresHeard { isles = isles, isle = isle.key, seed = seed, walked = walked, known = shores.From(isle.key), second = two ? shores.Other(isle.key) : null, given = givenOnTheWay, asked = shores.Asked.ToList(), boat = AskBoat.Raft, reachKm = SomebodyTold, hour = SkyHour, whales = true, anotherLand = true, two = two };
        if (next.Tells || next.TellsTwo) ShoresHeard.Into(shores, next.Next());
    }

    void TellsTwo()
    {
        KnownHere.Two.Other = p => World.Distance(p, home.centre) < 900f ? shores.Other(HomeIsle.key) : null;
        KnownHere.Two.ToAnswer = _ => shores.ToAnswer()?.number ?? 0;
        KnownHere.Two.Answers = shores.Answers;
        KnownHere.Two.Question = n => WhyThere.Of(shores.AskedOf(n)?.wonder)?.question;
        KnownHere.Two.Answer = n => WhyThere.Of(shores.AskedOf(n)?.wonder)?.answer;
        KnownHere.Two.Found = Finds.AtHome;
        asks.shore.TaleWaits = () => shores.From(HomeIsle.key) is { } t && !walked.Contains(t.to) && Km(t) < ThreeHours.HopKm;
    }

    readonly HashSet<Find> known = new();

    IEnumerable<Find> ToGive() => carried.Where(f => Finds.Of(f).to != null);

    void Holds()
    {
        holds = three ? (int)ToGive().FirstOrDefault(f => !known.Contains(f)) : 0;
        foreach (var f in ToGive())
            if (spoken.Has(ThreeHours.KnewIt((int)f))) known.Add(f);
    }

    void Gives()
    {
        foreach (var f in ToGive().Where(known.Contains).ToList())
        {
            carried.Remove(f);
            Passes(40.0);
            Notes(Kind.Friend, $"{Finds.Of(f).what}, given to {Finds.Of(f).to}: \"{Finds.Of(f).says}\" It stands by the door from now on");
        }
    }

    bool TakesItThere()
    {
        if (waits && Dark || !ToGive().Any(known.Contains) || IslandPlan.NearIsle(seed) is not { } near) return false;
        Meets(Kind.Does, $"off to whoever {Finds.Of(ToGive().First(known.Contains)).what} belongs to");
        var isle = isles.Of(Chart.KeyOf(near.centre));
        var landing = places.Find(p => p.key == AskPlaces.Near).at;
        Goes(home.DockHead);
        Passes(CastsOff);
        Crosses(home.DockHead, landing, isle, "the other island comes up");
        if (Over) return true;
        walked.Add(isle.key);
        where = "the near village";
        Passes(60.0);
        Gives();
        if (sleeps && Dark) LiesDown();
        Passes(CastsOff);
        Crosses(landing, home.DockHead, HomeIsle, "home comes up");
        if (Over) return true;
        ashoreAtHome = true;
        where = "home";
        at = home.DockHead;
        return true;
    }

    void OneThing()
    {
        if (three && asks.shore.TaleWaits == null) HearsOf(HomeIsle);
        Holds();
        SeesFromTheBoat();
        LaysTheHands();
        Goes(board);
        if (Meets(Kind.Sees, "the board with its tokens")) Passes(Reads);
        if (Hens()) return;
        if (sleeps && Dark)
        {
            Writes(Pulls(), "lies down");
            InTheEvening(home.DockHead);
            Goes(fire);
            LiesDown();
            return;
        }
        if (Mends()) return;
        var pulls = Pulls();
        double was = played;
        foreach (var (name, does) in Chooses())
        {
            if (!does()) continue;
            Writes(pulls, name);
            idleFor = 0;
            return;
        }
        if (played - LastNew() > HadEnough && temper == Temper.Bored && (putDown.Count == 0 || putDown[^1] < lastNew))
        {
            putDown.Add(played);
            Notes(Kind.Waits, "an easily bored crew would put it down here");
        }
        Writes(pulls, "nothing: walks about");
        if (idleFor++ % 2 == 0 && Nearest(60f) >= 0) Talks(60f, 35.0);
        else Strolls(idleFor);
        if (played - was < 5.0) Passes(20.0);
    }

    IEnumerable<(string name, Func<bool> does)> Chooses()
    {
        bool curious = temper == Temper.Curious;
        yield return ("a job at home, new", () => Once("nuts", 1, ShoreJob) || Once("torch", 1, HandJob));
        yield return ("buys", Shops);
        yield return ("asks somebody what there is", AsksWhatThereIs);
        yield return ("over the water for the board, to the village told of", () => ItIsTheVillage() && Once("trip", 9, TripThree));
        yield return ("to whoever the found thing belongs to", TakesItThere);
        if (curious) yield return ("the told shore", ToldThree);
        yield return ("over the water for the board, new", () => Once("trip", curious ? 2 : 1, TripThree));
        if (!curious) yield return ("the told shore", ToldThree);
        yield return ("fishes, new", () => Once("fish", 1, Fishing));
        yield return ("over the water again", () => Once("trip", curious ? 5 : 3, TripThree));
        yield return ("a job at home, again", () => Once("nuts", curious ? 3 : 2, ShoreJob) || Once("torch", curious ? 3 : 2, HandJob));
    }

    bool Once(string what, int most, Func<bool> does)
    {
        if (Times(what) >= most) return false;
        foreach (var a in asks.board.Where(a => a.state == AskState.Offered)) offered.Add(NameOf(a));
        if (!does()) return false;
        Counts(what);
        foreach (string name in offered)
            if (name.Contains(what switch { "nuts" => AskPlaces.CoconutGood, "fish" => AskPlaces.FishGood, "torch" => Errands.TorchGood, _ => "over the water" })) asked.Add(name);
        offered.Clear();
        return true;
    }

    readonly HashSet<string> offered = new();

    bool TripThree() => Trip();

    bool ToldThree()
    {
        if (waits && Dark || Told() is not { } told || temper == Temper.Bored && lands.Contains(LandOf(told))) return false;
        var isle = isles.Of(told.to);
        Meets(Kind.Does, $"off to a shore somebody knows: {KnownHere.SignOf(told).seen}, {Km(told):0.0} km");
        Goes(home.DockHead);
        Passes(CastsOff);
        Crosses(home.DockHead, isle.centre, isle, "the shore they were told of comes up");
        if (Over) return true;
        StandsOn(isle);
        if (sleeps && Dark) LiesDown();
        Passes(CastsOff);
        Crosses(isle.centre, home.DockHead, HomeIsle, "home comes up");
        if (Over) return true;
        ashoreAtHome = true;
        where = "home";
        at = home.DockHead;
        return true;
    }

    readonly HashSet<string> lands = new();
    static readonly Dictionary<int, Dictionary<int, TrailFinds.Dealt>> dealt = new();
    public readonly List<Find> carried = new();

    void StandsOn(KnownIsles.Isle isle)
    {
        walked.Add(isle.key);
        HearsOf(HomeIsle);
        HearsOf(isle);
        where = "a shore somebody knows";
        string land = ShoreSigns.LandOf(isle.biome).seen;
        if (lands.Add(land)) Meets(Kind.Sees, $"ashore: {land}");
        else Notes(Kind.Again, $"ashore: {land}, as before");
        Passes(AtTheLanding);
        if (isle.placed == null) return;
        bool lived = isles.Lived(isle);
        if (lived)
        {
            Meets(Kind.Sees, "somebody's home there, and they wave");
            Passes(WithPeople);
        }
        if (!dealt.TryGetValue(seed, out var all)) dealt[seed] = all = TrailFinds.Deal(seed, sea.placed, sea.sites);
        if (all.TryGetValue(isle.placed.key, out var left) && (lived || TrailFinds.Holds(isle.placed, sea.sites)))
        {
            var find = lived ? left.homes : left.isle;
            Notes(Kind.Given, $"by the landing: {Finds.Of(find).what}");
            carried.Add(find);
        }
        if (temper == Temper.Curious && TrailFinds.Holds(isle.placed, sea.sites))
        {
            Passes(UpToTheView);
            Notes(Kind.Sees, $"the view from the top of {land}");
            Passes(AtTheView);
        }
    }
}

public static class DarkMoments
{
    public static bool Dark(this Passage.Moment m) => m.hour is < 5.5f or > 18.8f;
}
