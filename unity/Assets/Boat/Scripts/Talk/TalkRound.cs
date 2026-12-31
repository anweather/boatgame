using System.Collections.Generic;
using UnityEngine;

// The talks of a whole place, on the machine that decides (#1567): given where each of its people stands and how they are (TalkStand), and the players with their hands (Hearer), which one a raised hand is meant for (the nearest, and the nearer to the middle of the look: one within reach and look, never one talking to somebody else; a sleeper only when nobody else is meant), what they say (a Talker each), who calls out unasked (one at a time in the whole place, never over a talk), and what all that comes to as a few numbers (TalkSent) every machine makes the same words, murmur and turning from. A crew that has done its first job in the place is owed the shore they know of (Tells with nobody named), and the first grown one near enough says it with nobody asking. Whoever takes an ask from the board to go and see an island, or holds the chart up to it, is told what they wonder about it, or what they say to it, by the grown one nearest them in hail (SaysOfTheBoard), unless nobody is, soon. At the fire of an evening one tells another, unasked, the shore they all know of (KnownHere), once an evening and only when a player is near enough to overhear it, and the other answers. The first grown one with free hands within TalkSettings.firstMetres of a crew that has never talked raises their own hand to the nearest of them (MeetsFirst), once. A raised hand is a greeting and somebody always sees it (24 December): nobody near enough to talk, the nearest within TalkSettings.greetMetres hails back and the hand, still up, opens the talk once one is near; those who cannot stop, running from the rain or in somebody else's talk, look up and nod. A talk is broken off when its villager starts to run from the rain. When the village has left the crew a cloth on the board (VillageGift), whoever sits there nearest to one of them says why, once. What somebody asks from their own hand (asked, #1567) they say themselves, unless their hands cannot leave what they do; what then comes of it, a token taken or given back, a thing laid in their hand, their pay taken, a gift, is told here (Tells), and they say their line to it, and hold out their pay when all is done. When the world's clock has gone back, an earlier save opened in the same sitting, the talks still open end and all that was timed is forgotten, or nobody would call out or go on before the clock is where it was.
public sealed partial class TalkRound : IRemembersTime
{
    public const float StirsEvery = 20f;

    public readonly Folk folk;
    public readonly TalkSettings settings;
    public readonly Talker[] talkers;
    public TalkSign sign = TalkSign.Fair;
    public SpokenBook book;
    public CrewLacks lacks;
    public bool meetsFirst = true, saysHowTimePasses;
    public System.Func<float, SpokenPart> partAt;
    public System.Func<int, Ask> asked;
    readonly Queue<(int person, int to, TalkKind kind, int about)> told = new();
    readonly HowTimePasses passes;
    readonly SaidOfTheBoard aboutTheBoard;
    readonly HomeAgain homeAgain;
    readonly ShelfTalk ofTheWall;
    SpokenWhen when;
    TalkMemory memory = new();
    bool wentBack;
    readonly Dictionary<int, int> meant = new();
    readonly HashSet<int> up = new(), greeted = new();
    readonly Dictionary<(int to, TalkSign sign), double> warned = new();
    readonly Dictionary<int, double> stirred = new();
    readonly List<int> order = new();
    readonly List<float> aways = new();
    readonly List<Hearer> near = new(), ears = new();
    readonly List<TalkSaid> saidNow = new();
    double lastCall = double.NegativeInfinity;
    (int who, int to, double at) echo = (-1, -1, double.PositiveInfinity);
    ShoreTold shore, other;
    string whose;
    int cloth;

    public const float OverhearsFrom = 17.8f, OverhearsTo = 21.5f, OverhearsWithin = 8f, SitsBeside = 4.2f;

    public TalkRound(Folk folk, TalkSettings settings = null)
    {
        this.folk = folk;
        this.settings = settings ?? TalkSettings.InPlay;
        aboutTheBoard = new SaidOfTheBoard(folk, this.settings);
        passes = new HowTimePasses(folk, this.settings);
        homeAgain = new HomeAgain(folk, this.settings, aboutTheBoard);
        ofTheWall = new ShelfTalk(folk, this.settings, aboutTheBoard);
        talkers = new Talker[folk.people.Count];
        Fresh();
        WentBack.Tells(this);
    }

    void Fresh()
    {
        memory = new TalkMemory();
        for (int i = 0; i < talkers.Length; i++) talkers[i] = new Talker(folk.people[i], Vector2.zero) { memory = memory, graph = folk.routes?.graph };
    }

    public void ClockWentBack(double was, double now) => wentBack = true;

    void Forgets(double now, List<TalkSent> sent)
    {
        for (int i = 0; i < talkers.Length; i++)
            if (talkers[i].talkingTo >= 0) sent.Add(new TalkSent(i, talkers[i].talkingTo, TalkSent.Ends, TalkSent.AtOnce, false, now));
        Fresh();
        told.Clear();
        aboutTheBoard.Forget();
        passes.Forget();
        meant.Clear();
        up.Clear();
        greeted.Clear();
        warned.Clear();
        stirred.Clear();
        lastCall = double.NegativeInfinity;
        homeAgain.Forget();
        echo = (-1, -1, double.PositiveInfinity);
    }

    void Bound(int player) => passes.Bound(player, saysHowTimePasses ? book : null, when.evening);

    public void SaysOfTheBoard(int to, TalkKind kind, int place, double now) => aboutTheBoard.Waits(to, kind, place, now);

    public void Tells(int person, int to, TalkKind kind)
    {
        if (person >= 0 && person < talkers.Length) told.Enqueue((person, to, kind, -1));
        else if (kind == TalkKind.Shore) passes.owed.To(to, book, when.evening);
        else if (kind == TalkKind.First) Bound(to);
    }

    public void MeetsAStranger(int person, int to, double now)
    {
        var when = WhenAt(now);
        var line = book == null ? null : OwnWords.Stranger(folk.people[person], when, book);
        if (line != null) OwnWords.Said(folk.people[person], line, when, book);
        told.Enqueue((person, to, line != null ? TalkKind.Own : TalkKind.Greeting, line?.index ?? -1));
        talkers[person].Greeted(to, now, settings);
    }

    void TellsWhoIsOwed(double now, IReadOnlyList<TalkStand> stands, IReadOnlyList<Hearer> hearers, List<TalkSent> sent)
    {
        if (shore == null || now - lastCall < settings.callGapSeconds) return;
        for (int nth = 0; nth < hearers.Count; nth++)
        {
            var h = hearers[nth];
            if (!passes.owed.Waits(h.id, book)) continue;
            int says = aboutTheBoard.GrownNearest(h, stands, settings.firstMetres);
            if (says < 0) continue;
            passes.owed.Told(h.id, book);
            Bound(h.id);
            lastCall = now;
            sent.Add(new TalkSent(says, h.id, (int)TalkKind.Shore, ThreeHours.TaleOf(says, shore, other).number, true, now));
            return;
        }
    }

    void SayWhatWasDone(double now, IReadOnlyList<TalkStand> stands, IReadOnlyList<Hearer> hearers, List<TalkSent> sent)
    {
        while (told.Count > 0)
        {
            var (i, to, kind, about) = told.Dequeue();
            var t = talkers[i];
            if (kind is TalkKind.Taken or TalkKind.Refused) t.TokenGone();
            if (!Answers(stands[i].mood)) continue;
            bool near = false;
            for (int nth = 0; nth < hearers.Count; nth++) near |= hearers[nth].id == to && Apart(stands[i], hearers[nth]) <= settings.leaveMetres;
            if (!near) continue;
            t.ask = asked?.Invoke(i);
            if (t.ask is { state: AskState.Done })
            {
                bool opens = t.talkingTo < 0;
                t.HoldsPayTo(to, now, settings);
                if (opens) sent.Add(new TalkSent(i, to, TalkSent.Opens, -1, false, now));
            }
            var one = new TalkSent(i, to, (int)kind, about, true, now);
            sent.Add(one);
            if (one.Said(folk, stands[i].at, settings, asked) is { } line) t.Says(line, now, settings);
        }
    }

    public static bool Answers(TalkMood m) => m is TalkMood.Free or TalkMood.Child or TalkMood.Working or TalkMood.Laden;

    static bool Sees(TalkMood m) => Answers(m) || m == TalkMood.Hurrying;

    public int Greets(Hearer h, IReadOnlyList<TalkStand> stands)
    {
        int best = -1;
        float least = float.PositiveInfinity;
        for (int i = 0; i < stands.Count; i++)
        {
            var to = stands[i].at - h.at;
            float far = to.magnitude, off = far > 0.01f ? Vector2.Angle(h.facing, to) : 0f;
            if (!Sees(stands[i].mood) || float.IsInfinity(Apart(stands[i], h)) || far > settings.greetMetres || off > settings.waveDegrees) continue;
            float score = far / settings.greetMetres + off / settings.waveDegrees + (Stops(i, stands) ? 0f : 4f);
            if (score >= least - 1e-5f) continue;
            least = score;
            best = i;
        }
        return best;
    }

    bool Stops(int i, IReadOnlyList<TalkStand> stands) => Answers(stands[i].mood) && talkers[i].talkingTo < 0;

    public int Meant(Hearer h, IReadOnlyList<TalkStand> stands)
    {
        int best = -1;
        float least = float.PositiveInfinity;
        for (int i = 0; i < stands.Count; i++)
        {
            var s = stands[i];
            if (!Answers(s.mood) && s.mood != TalkMood.Asleep || talkers[i].talkingTo >= 0 && talkers[i].talkingTo != h.id) continue;
            var to = s.at - h.at;
            float far = to.magnitude, off = far > 0.01f ? Vector2.Angle(h.facing, to) : 0f;
            if (far > settings.waveMetres || float.IsInfinity(Apart(s, h)) || off > settings.waveDegrees) continue;
            float score = far / settings.waveMetres + off / settings.lookDegrees + (s.mood == TalkMood.Asleep ? 4f : 0f);
            if (score >= least - 1e-5f) continue;
            least = score;
            best = i;
        }
        return best;
    }

    public List<TalkSent> Step(double now, IReadOnlyList<TalkStand> stands, IReadOnlyList<Hearer> hearers)
    {
        var sent = new List<TalkSent>();
        if (wentBack) Forgets(now, sent);
        wentBack = false;
        when = WhenAt(now);
        if (sign == TalkSign.Storm) book?.Done(CrewWatched.At(folk.town.cast, SpokenBook.StormHere), when.evening);
        for (int nth = 0; nth < hearers.Count; nth++)
        {
            var h = hearers[nth];
            if (!h.waving)
            {
                up.Remove(h.id);
                greeted.Remove(h.id);
            }
            bool raised = h.waving && !up.Contains(h.id);
            bool talks = meant.TryGetValue(h.id, out int whom) && talkers[whom].talkingTo == h.id;
            if (raised && talks) up.Add(h.id);
            if (raised && !talks)
            {
                meant[h.id] = whom = h.called >= 0 && h.called < stands.Count && Answers(stands[h.called].mood) && talkers[h.called].talkingTo < 0 ? h.called : Meant(h, stands);
                if (whom >= 0) up.Add(h.id);
                if (whom < 0) WavesBack(h, now, stands, sent);
                else if (stands[whom].mood == TalkMood.Asleep)
                {
                    meant.Remove(h.id);
                    if (!stirred.TryGetValue(whom, out var last) || now - last >= StirsEvery)
                    {
                        stirred[whom] = now;
                        sent.Add(new TalkSent(whom, h.id, TalkSent.Stirs, -1, false, now));
                    }
                }
            }
        }
        shore = KnownHere.From?.Invoke(World.Of(folk.town.centre));
        other = shore != null && KnownHere.Two.Other?.Invoke(World.Of(folk.town.centre)) is { } second && second.to != shore.to ? second : null;
        whose = KnownHere.Own(World.Of(folk.town.centre));
        cloth = KnownHere.ClothFor(World.Of(folk.town.centre));
        SayWhatWasDone(now, stands, hearers, sent);
        bool never = meetsFirst && NeverTalked;
        foreach (var t in talkers)
        {
            t.neverTalked = never;
            t.hails = -1;
        }
        if (never) MeetsFirst(stands, hearers);
        bool anyTalk = false;
        order.Clear();
        aways.Clear();
        for (int i = 0; i < talkers.Length; i++)
        {
            anyTalk |= talkers[i].talkingTo >= 0;
            float here = stands[i].Nearest(hearers);
            if (here <= settings.callMetres + settings.passMetres || talkers[i].talkingTo >= 0) InTurn(i, here);
        }
        foreach (int i in order) One(i, now, stands[i], hearers, ref anyTalk, sent);
        if (!anyTalk && aboutTheBoard.Says(now, stands, hearers, sent) is { } spoken) lastCall = now + Murmur.Seconds(Murmur.Said(spoken));
        if (!anyTalk) TellsWhoIsOwed(now, stands, hearers, sent);
        if (!anyTalk && saysHowTimePasses && !NeverTalked && now - lastCall >= settings.callGapSeconds && passes.Says(now, hearers, aboutTheBoard, stands, settings.callMetres, talkers, book, when, sent)) lastCall = now;
        if (!anyTalk && !homeAgain.Says(now, stands, hearers, book, when, ref lastCall, sent) && !(echo.who < 0 && ofTheWall.Says(now, stands, hearers, when, ref lastCall, sent)) && !SaysWhy(now, stands, hearers, sent)) ByTheFire(now, stands, hearers, sent);
        return sent;
    }

    void InTurn(int who, float away)
    {
        int at = aways.Count;
        while (at > 0 && aways[at - 1] > away) at--;
        order.Insert(at, who);
        aways.Insert(at, away);
    }

    void WavesBack(Hearer h, double now, IReadOnlyList<TalkStand> stands, List<TalkSent> sent)
    {
        meant.Remove(h.id);
        if (greeted.Contains(h.id)) return;
        int who = Greets(h, stands);
        if (who < 0) return;
        greeted.Add(h.id);
        sent.Add(new TalkSent(who, h.id, (int)(Stops(who, stands) ? TalkKind.Greeting : TalkKind.Nod), -1, false, now));
    }

    string[] keys;

    public bool NeverTalked => book != null && !EverTalked();

    bool EverTalked() => book.TalkedWithAnyGrownOf(folk, keys ??= folk.people.ConvertAll(OwnWords.KeyOf).ToArray());

    void MeetsFirst(IReadOnlyList<TalkStand> stands, IReadOnlyList<Hearer> hearers)
    {
        int who = -1;
        Hearer to = null;
        float least = settings.firstMetres;
        for (int nth = 0; nth < hearers.Count; nth++)
        {
            var h = hearers[nth];
            if (h.waving || meant.TryGetValue(h.id, out int whom) && talkers[whom].talkingTo == h.id) return;
            for (int i = 0; i < stands.Count; i++)
            {
                float far = Apart(stands[i], h);
                if (stands[i].mood != TalkMood.Free || talkers[i].who.age == AgeBand.Child || far > least || to != null && far > least - 1e-4f) continue;
                least = far;
                who = i;
                to = h;
            }
        }
        if (to == null) return;
        talkers[who].hails = to.id;
        meant[to.id] = who;
    }

    public static bool Sits(TalkStand s) => s.byFire && Answers(s.mood);

    public SpokenWhen WhenAt(double now)
    {
        var place = World.Of(folk.town.centre);
        float hour = settings.HourAt(now, place);
        var when = SpokenWhen.At(settings.Day(now, place), hour, sign, book, folk.town.cast);
        if (partAt != null) when.part = partAt(hour);
        return when;
    }

    static float Apart(TalkStand s, Hearer h) => TalkSettings.Apart(s.at, s.high, h.at, h.high);

    void One(int i, double now, TalkStand stand, IReadOnlyList<Hearer> hearers, ref bool anyTalk, List<TalkSent> sent)
    {
        var t = talkers[i];
        t.at = stand.at;
        t.high = stand.high;
        t.mood = stand.mood;
        int was = t.talkingTo;
        if (!Answers(stand.mood))
        {
            if (was < 0) return;
            t.Broken();
            sent.Add(new TalkSent(i, was, TalkSent.Ends, TalkSent.AtOnce, false, now));
            return;
        }
        near.Clear();
        for (int nth = 0; nth < hearers.Count; nth++)
        {
            var h = hearers[nth];
            bool mine = meant.TryGetValue(h.id, out int whom) && whom == i;
            if (ears.Count == nth) ears.Add(new Hearer());
            near.Add(ears[nth].As(h, mine));
        }
        t.reason = stand.reason;
        t.shore = stand.mood == TalkMood.Child ? null : ThreeHours.TaleOf(i, shore, other);
        t.cloth = stand.mood == TalkMood.Child ? KnownHere.NoCloth : cloth;
        t.whose = stand.mood == TalkMood.Child ? null : whose;
        t.fromTheHand = asked != null;
        t.ask = stand.handsBusy && !t.HoldsOut ? null : asked?.Invoke(i);
        t.book = book;
        t.when = when;
        t.lacks = lacks;
        t.how = saysHowTimePasses && t.talkingTo >= 0 && stand.mood != TalkMood.Child && !NeverTalked ? passes.For(t.talkingTo, now, book) : CrewLacks.Nothing;
        t.sign = Unwarned(near, now) ? sign : Speech.Danger(sign) ? TalkSign.Fair : sign;
        t.mayCall = was < 0 && !anyTalk && stand.mood != TalkMood.Child && now - lastCall >= settings.callGapSeconds;
        saidNow.Clear();
        t.Step(now, near, settings, saidNow);
        foreach (var said in saidNow)
        {
            var kind = said.line.kind;
            if (was < 0 && t.talkingTo >= 0) sent.Add(new TalkSent(i, t.talkingTo, TalkSent.Opens, -1, false, now));
            else if (t.talkingTo < 0 && was < 0 && kind != TalkKind.Nod) lastCall = now;
            if (kind == TalkKind.Weather) warned[(said.to, sign)] = now;
            if (kind == TalkKind.Shore) Bound(said.to);
            int about = kind switch { TalkKind.Weather => (int)t.sign, TalkKind.Reason => stand.part, _ => said.line.about };
            sent.Add(TalkSent.Line(said, about, now));
            anyTalk |= t.talkingTo >= 0;
        }
        if (was >= 0 && t.talkingTo < 0) sent.Add(new TalkSent(i, was, TalkSent.Ends, -1, false, now));
    }

    bool Unwarned(List<Hearer> all, double now)
    {
        if (!Speech.Danger(sign)) return true;
        foreach (var h in all)
            if (!warned.TryGetValue((h.id, sign), out var last) || now - last >= settings.warnAgainSeconds) return true;
        return false;
    }
}
