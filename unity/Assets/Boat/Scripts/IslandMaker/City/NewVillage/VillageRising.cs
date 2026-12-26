using System;
using System.Collections.Generic;
using System.Globalization;

// What stands of the new village at a moment (S09, D2, D6: the village works while you sail): a plain sum of the clock and the deeds, never a roll and nothing ticked. The deeds (RisingDeeds) are who came ashore when, the timber the crew brought when, what was saved and which works had been paid for; they are all that is kept, as one line of text, so what is half built goes on from any moment. The work is done one thing at a time by the hands that are there: first the board and the stall, then a home for each household that has landed, those with old folk and children first, then the loom's shelter and the canoe shed, then what was left behind made anew, and last the works the crew had paid for. Each thing takes its timber (from the pile the crew brought, or cut by the same hands, which is slower) and then its raising, through its ground, its posts, its frame and its roof. A household sleeps under its sail until its home is whole. The first sail is cloth they had with them; the others are fetched off the ship by hands, the old one on her deck and then her three yards', and her yards stay bare until the homes under them are roofed (YardBare). Every number is a setting (RisingSettings), for the paper play (#1624) to change.
public enum RisingKind { Commons, Home, LoomShelter, CanoeShed, Remade, Work }

public enum RisingStage { NotBegun, Timber, Ground, Posts, Frame, Roof, Whole }

public sealed class RisingSettings
{
    public float daySeconds = 1200f, fireHours = 1.6f, sailHours = 0.75f, campDays = 1f;
    public float shipSailHours = 5f, shipSailsApart = 0.25f, broughtHours = 3.4f, stackHours = 2.6f, bentAgainHours = 1f, carriedBackHours = 1.4f, bendsHours = 0.4f;
    public float grownHands = 1f, oldHands = 0.5f, buildShare = 0.5f, cutDays = 2f;
    public int commonsTimber = 2, roundTimber = 2, longTimber = 3, loomTimber = 1, shedTimber = 2;
    public float commonsDays = 2f, roundDays = 4f, longDays = 5f, loomDays = 1.5f, shedDays = 3f, remadeDays = 2f, workDaysATimber = 1.5f;
    public float groundTo = 0.15f, postsTo = 0.4f, frameTo = 0.65f;
    public int[] workTimber = { 2, 4, 3, 8, 10, 20 };
    public int saved = RisingDeeds.All, worksThatCome = RisingDeeds.All;

    public static readonly RisingSettings Default = new();
}

public enum FireBy { Nobody, Embers, Sticks, Awaited }

public sealed class RisingDeeds
{
    public const int All = -1;
    const string First = "rising1";

    public readonly List<(double at, int huts)> ashore = new();
    public readonly List<(double at, int timber)> timber = new();
    public readonly List<(double at, int mast)> back = new();
    public int works, saved = All;
    public double fireAt = double.NaN;
    public FireBy fireBy;

    public RisingDeeds Lights(double at, FireBy by)
    {
        (fireAt, fireBy) = (at, by);
        return this;
    }

    public RisingDeeds Land(double at, int huts = All)
    {
        ashore.Add((at, huts));
        return this;
    }

    public RisingDeeds Bring(double at, int count)
    {
        timber.Add((at, count));
        return this;
    }

    public double BackAt(int mast)
    {
        foreach (var (at, which) in back)
            if (which == mast) return at;
        return double.PositiveInfinity;
    }

    public bool TakeBack(double at, int mast)
    {
        if (!double.IsInfinity(BackAt(mast))) return false;
        back.Add((at, mast));
        return true;
    }

    public bool Saved(SavedThing thing) => (saved & 1 << (int)thing) != 0;

    public double LandedAt(int hut)
    {
        double first = double.PositiveInfinity;
        foreach (var (at, huts) in ashore)
            if ((huts & 1 << hut) != 0) first = Math.Min(first, at);
        return first;
    }

    public double FirstLanding
    {
        get
        {
            double first = double.PositiveInfinity;
            foreach (var (at, huts) in ashore)
                if (huts != 0) first = Math.Min(first, at);
            return first;
        }
    }

    public string Text
    {
        get
        {
            var c = CultureInfo.InvariantCulture;
            string List(List<(double at, int n)> l) => string.Join(",", l.ConvertAll(x => x.at.ToString("R", c) + ":" + x.n.ToString(c)));
            string text = string.Join(";", First, works.ToString(c), saved.ToString(c), List(ashore), List(timber));
            if (fireBy != FireBy.Nobody) return text + ";" + List(back) + ";" + fireAt.ToString("R", c) + ":" + (int)fireBy;
            return back.Count == 0 ? text : text + ";" + List(back);
        }
    }

    public static bool TryRead(string text, out RisingDeeds deeds)
    {
        deeds = new RisingDeeds();
        if (string.IsNullOrEmpty(text)) return true;
        var c = CultureInfo.InvariantCulture;
        var parts = text.Split(';');
        var read = new RisingDeeds();
        bool List(string s, List<(double, int)> into)
        {
            if (s.Length == 0) return true;
            foreach (var one in s.Split(','))
            {
                int colon = one.IndexOf(':');
                if (colon < 0 || !double.TryParse(one.Substring(0, colon), NumberStyles.Float, c, out double at) || double.IsNaN(at) || double.IsInfinity(at) || !int.TryParse(one.Substring(colon + 1), NumberStyles.Integer, c, out int n)) return false;
                into.Add((at, n));
            }
            return true;
        }
        var fire = new List<(double at, int by)>();
        if (parts.Length is not (5 or 6 or 7) || parts.Length == 7 && (!List(parts[6], fire) || fire.Count != 1 || fire[0].by is < 1 or > (int)FireBy.Awaited) || parts.Length >= 6 && !List(parts[5], read.back) || parts[0] != First || !int.TryParse(parts[1], NumberStyles.Integer, c, out read.works) || !int.TryParse(parts[2], NumberStyles.Integer, c, out read.saved) || !List(parts[3], read.ashore) || !List(parts[4], read.timber)) return false;
        if (fire.Count == 1) read.Lights(fire[0].at, (FireBy)fire[0].by);
        deeds = read;
        return true;
    }
}

public sealed class RisingThing
{
    public RisingKind kind;
    public int which = -1, timber;
    public string name;
    public double begun = double.PositiveInfinity, raisedFrom = double.PositiveInfinity, done = double.PositiveInfinity;
    public float raiseDays, share;
    public RisingStage stage;

    public bool Whole => stage == RisingStage.Whole;

    public bool Begun => stage != RisingStage.NotBegun;
}

public sealed class VillageRising
{
    static readonly SavedThing[] madeAnew = { SavedThing.Nets, SavedThing.Loom, SavedThing.Canoes };

    public static readonly string[] WorkNames = { "the smokehouse", "the loom house", "the signal fire", "the longhouse", "the shipwright's shed", "the quay" };

    public readonly RisingSettings settings;
    public readonly RisingDeeds deeds;
    public readonly double now;
    public readonly List<RisingThing> things = new();
    public readonly List<(List<int> huts, double upAt)> sails = new();
    public readonly List<int> fromHer = new();
    public int pile;

    readonly IReadOnlyList<HomeHutPlace> huts;

    VillageRising(IReadOnlyList<HomeHutPlace> huts, RisingDeeds deeds, double now, RisingSettings settings)
    {
        this.huts = huts;
        this.deeds = deeds;
        this.now = now;
        this.settings = settings;
    }

    public static VillageRising At(double now, RisingDeeds deeds, RisingSettings settings = null, IReadOnlyList<HomeHutPlace> huts = null)
    {
        var r = new VillageRising(huts ?? HomeVillageData.Huts, deeds, now, settings ?? RisingSettings.Default);
        r.Wanted();
        r.Sails();
        r.Build();
        foreach (var t in r.things) t.stage = r.StageOf(t);
        return r;
    }

    static int People(HomeHutPlace h) => h.grown + h.old + h.children;

    public static List<int> Order(IReadOnlyList<HomeHutPlace> huts)
    {
        var homes = new List<int>();
        for (int i = 0; i < huts.Count; i++)
            if (People(huts[i]) > 0) homes.Add(i);
        homes.Sort((a, b) => huts[a].old != huts[b].old ? huts[b].old.CompareTo(huts[a].old) : huts[a].children != huts[b].children ? huts[b].children.CompareTo(huts[a].children) : a.CompareTo(b));
        return homes;
    }

    void Wanted()
    {
        var s = settings;
        void Add(RisingKind kind, int which, string name, int timber, float days) => things.Add(new RisingThing { kind = kind, which = which, name = name, timber = timber, raiseDays = days });
        Add(RisingKind.Commons, -1, "the board and the stall", s.commonsTimber, s.commonsDays);
        foreach (int i in Order(huts))
        {
            bool round = huts[i].form == HomeForm.Round;
            Add(RisingKind.Home, i, huts[i].name, round ? s.roundTimber : s.longTimber, round ? s.roundDays : s.longDays);
        }
        Add(RisingKind.LoomShelter, -1, "the loom's shelter", s.loomTimber, s.loomDays);
        for (int i = 0; i < huts.Count; i++)
            if (huts[i].form == HomeForm.Shed) Add(RisingKind.CanoeShed, i, huts[i].name, s.shedTimber, s.shedDays);
        foreach (var t in madeAnew)
            if (!deeds.Saved(t) || (s.saved & 1 << (int)t) == 0) Add(RisingKind.Remade, (int)t, NewCamp.Words(t) + ", made anew", 0, s.remadeDays);
        for (int w = 0; w < WorkNames.Length; w++)
            if ((deeds.works & s.worksThatCome & 1 << w) != 0) Add(RisingKind.Work, w, WorkNames[w], s.workTimber[w], s.workTimber[w] * s.workDaysATimber);
    }

    void Sails()
    {
        double last = FirePlannedAt;
        var groups = new List<(List<int> huts, double from)>();
        foreach (var g in NewCamp.Shared(huts))
        {
            double from = double.PositiveInfinity;
            foreach (int i in g) from = Math.Min(from, deeds.LandedAt(i));
            groups.Add((g, from));
        }
        groups.Sort((a, b) => a.from != b.from ? a.from.CompareTo(b.from) : a.huts[0].CompareTo(b.huts[0]));
        int hers = 0;
        foreach (var (g, from) in groups)
        {
            bool first = from <= deeds.FirstLanding, off = first && sails.Count > 0;
            last = off ? deeds.FirstLanding + (settings.shipSailHours + settings.shipSailsApart * hers) * Hour : Math.Max(last, from) + settings.sailHours * Hour;
            fromHer.Add(off ? hers++ : -1);
            sails.Add((g, last));
        }
    }

    public double TakenAt(int hers) => deeds.FirstLanding + (settings.shipSailHours + settings.shipSailsApart * hers - settings.broughtHours) * Hour;

    public double ChestAt => deeds.FirstLanding + (settings.shipSailHours + settings.shipSailsApart * ShipSails) * Hour;

    public double StacksAt => deeds.FirstLanding + settings.stackHours * Hour;

    public bool Stacked(SavedThing thing) => now >= (thing == SavedThing.Chest ? ChestAt : StacksAt);

    public const int ShipSails = 4, Yards = 3;

    public bool YardBare(int mast)
    {
        int k = fromHer.IndexOf(ShipSails - Yards + mast);
        if (k < 0 || now < TakenAt(ShipSails - Yards + mast) || now >= BentAt(mast)) return false;
        double roofed = 0.0;
        foreach (int i in sails[k].huts)
            if (!double.IsInfinity(deeds.LandedAt(i))) roofed = Math.Max(roofed, Thing(RisingKind.Home, i).done);
        return now < roofed + settings.bentAgainHours * Hour;
    }

    public double OffAt(int mast) => deeds.BackAt(mast) + 0.1 * Hour;

    public double BentAt(int mast) => deeds.BackAt(mast) + (settings.carriedBackHours + settings.bendsHours) * Hour;

    public int MastOf(int sail) => sail >= 0 && fromHer[sail] >= ShipSails - Yards ? fromHer[sail] - (ShipSails - Yards) : -1;

    public int SailOf(int mast) => fromHer.IndexOf(ShipSails - Yards + mast);

    public bool Gone(int sail) => MastOf(sail) is >= 0 and var mast && now >= OffAt(mast);

    public bool CanGoBack(int mast) => SailOf(mast) is >= 0 and var sail && double.IsInfinity(deeds.BackAt(mast)) && SailUp(sail);

    public bool UnderLeaves(int sail)
    {
        if (!Gone(sail)) return false;
        foreach (int i in sails[sail].huts)
            if (Landed(i) && !Housed(i)) return true;
        return false;
    }

    public int BareYards
    {
        get
        {
            int bare = 0;
            for (int m = 0; m < Yards; m++) bare |= YardBare(m) ? 1 << m : 0;
            return bare;
        }
    }

    double Hour => settings.daySeconds / 24.0;

    public double FirePlannedAt => deeds.FirstLanding + settings.fireHours * Hour;

    public double FireLitAt => deeds.fireBy == FireBy.Nobody ? FirePlannedAt : deeds.fireAt;

    public FireTold Fire => !FireLit ? default : FirstFire.At(deeds.fireBy == FireBy.Nobody ? float.PositiveInfinity : (float)(now - FireLitAt), deeds.fireBy != FireBy.Sticks);

    public double FireWholeAt => FireLitAt + (deeds.fireBy == FireBy.Nobody ? 0f : FirstFire.WholeAfter(deeds.fireBy != FireBy.Sticks));

    public bool FireLit => now >= FireLitAt;

    public double DaysSinceLanding => (now - deeds.FirstLanding) / settings.daySeconds;

    double HandsAt(double at)
    {
        double sum = 0.0;
        for (int i = 0; i < huts.Count; i++)
            if (deeds.LandedAt(i) <= at) sum += huts[i].grown * settings.grownHands + huts[i].old * settings.oldHands;
        return sum * settings.buildShare;
    }

    void Build()
    {
        double at = deeds.FirstLanding + settings.campDays * settings.daySeconds;
        if (double.IsInfinity(at)) return;
        var moments = new List<double>();
        foreach (var a in deeds.ashore) moments.Add(a.at);
        foreach (var t in deeds.timber) moments.Add(t.at);
        moments.Sort();
        var brought = new List<(double at, int timber)>(deeds.timber);
        brought.Sort((a, b) => a.at.CompareTo(b.at));
        int nextLoad = 0;
        RisingThing on = null;
        double toCut = 0.0, toRaise = 0.0;
        while (at < now)
        {
            for (; nextLoad < brought.Count && brought[nextLoad].at <= at; nextLoad++) pile += Math.Max(0, brought[nextLoad].timber);
            if (on == null)
            {
                on = things.Find(t => double.IsInfinity(t.done) && (t.kind != RisingKind.Home || deeds.LandedAt(t.which) <= at));
                if (on != null)
                {
                    on.begun = at;
                    toCut = on.timber;
                    toRaise = on.raiseDays;
                }
            }
            if (on != null && toCut > 0.0 && pile > 0)
            {
                int took = Math.Min(pile, (int)Math.Ceiling(toCut));
                pile -= took;
                toCut = Math.Max(0.0, toCut - took);
            }
            double until = now;
            foreach (double m in moments)
                if (m > at && m < until) until = m;
            double rate = HandsAt(at) / settings.daySeconds;
            if (on == null || rate <= 0.0)
            {
                at = until;
                continue;
            }
            if (toCut > 0.0)
            {
                double cutBy = at + toCut * settings.cutDays / rate;
                if (cutBy > until)
                {
                    toCut -= (until - at) * rate / settings.cutDays;
                    at = until;
                    continue;
                }
                at = cutBy;
                toCut = 0.0;
                continue;
            }
            if (double.IsInfinity(on.raisedFrom)) on.raisedFrom = at;
            double raisedBy = at + toRaise / rate;
            if (raisedBy > until)
            {
                toRaise -= (until - at) * rate;
                on.share = (float)(1.0 - toRaise / on.raiseDays);
                at = until;
                continue;
            }
            at = on.done = raisedBy;
            on.share = 1f;
            on = null;
        }
        for (; nextLoad < brought.Count && brought[nextLoad].at <= now; nextLoad++) pile += Math.Max(0, brought[nextLoad].timber);
    }

    RisingStage StageOf(RisingThing t)
    {
        if (double.IsInfinity(t.begun)) return RisingStage.NotBegun;
        if (!double.IsInfinity(t.done)) return RisingStage.Whole;
        if (double.IsInfinity(t.raisedFrom)) return RisingStage.Timber;
        return t.share < settings.groundTo ? RisingStage.Ground : t.share < settings.postsTo ? RisingStage.Posts : t.share < settings.frameTo ? RisingStage.Frame : RisingStage.Roof;
    }

    public RisingThing Thing(RisingKind kind, int which = -1) => things.Find(t => t.kind == kind && t.which == which);

    public RisingStage Home(int hut) => (Thing(RisingKind.Home, hut) ?? Thing(RisingKind.CanoeShed, hut))?.stage ?? RisingStage.NotBegun;

    public bool Landed(int hut) => People(huts[hut]) > 0 && deeds.LandedAt(hut) <= now;

    public bool Housed(int hut) => Landed(hut) && Home(hut) == RisingStage.Whole;

    public const int SailSteps = 5;
    public const double RaisesFor = 12.0;

    public int SailStep(int sail)
    {
        if (SailUp(sail)) return SailSteps;
        if (Gone(sail)) return 0;
        double left = sails[sail].upAt - now;
        return left <= 0.0 || left > RaisesFor ? 0 : 1 + (int)((RaisesFor - left) / RaisesFor * (SailSteps - 1.001));
    }

    public bool SailUp(int sail)
    {
        if (now < sails[sail].upAt || Gone(sail)) return false;
        foreach (int i in sails[sail].huts)
            if (Landed(i) && !Housed(i)) return true;
        return false;
    }

    public int Under(int hut) => sails.FindIndex(s => s.huts.Contains(hut));

    public int PeopleAshore => Count(Landed);

    public int PeopleHoused => Count(Housed);

    int Count(Func<int, bool> which)
    {
        int n = 0;
        for (int i = 0; i < huts.Count; i++)
            if (which(i)) n += People(huts[i]);
        return n;
    }

    public bool EveryoneHoused => PeopleAshore > 0 && PeopleHoused == PeopleAshore;

    public bool SmokeOverTheVillage => PeopleHoused > 0;

    public bool SmokeOverTheCamp => FireLit && !EveryoneHoused;
}
