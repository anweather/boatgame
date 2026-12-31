using System.Collections.Generic;
using UnityEngine;

// How talk starts and ends with no button and no prompt (D50, as the owner answered on 2026-11-26, K32): a player opens talk by waving at a person within reach (an open hand raised toward them; the nearest waver, the lower number on a tie) and ends it by waving again, or by walking off; a look alone gets at most a nod. Talked to, a person greets them once a game day and nods after, then says what is on their mind (a warning first when the weather shows a danger, then their ask with its token held out, which stays out while they are talked to, then what they heard, then where they live); an empty hand held out toward a place asks the way to it (to the market when it points at nothing); a hand that closes on the held-out token takes the ask, and walking off with it not taken refuses it; the token given back with the ask done is thanked and paid from the town's chest into the player's purse, the thanks naming what the chest paid (#1364), a delivery's token sent on by its giver to where it pays and taken there by anyone, and a token already paid thanked without the pay. Unasked, a person calls out a warning or their ask to the nearest player within call, and now and then says why they are about as they pass a player. Every player within hearing hears the murmur; only the player spoken to reads the words (a reason said in passing, only when they pass close). In play (TalkSettings.handHolds, #1567) the hand kept up is the talk: lowered, it ends once the line is out, but for a token or a pay held out, which waits offerSeconds or until the player walks off; a child and somebody laden end it themselves after a line or two; a hand held out toward an island none of the town's places stands before asks the way over the sea. A crew that has never talked is met first (hails, chosen by TalkRound): the person raises their own open hand, says the one line that knows what the crew lacks for a canoe (CrewLacks), and leaves the talk open a while for a hand raised in answer; a crew that raises its hand before that hears the same line after the greeting. Nothing repeats to the same player within TalkSettings.repeatSeconds but the way, asked again; a reason's words are kept for each player across every person (TalkMemory).
public sealed class Hearer
{
    public int id;
    public Vector2 at, facing = Vector2.up;
    public float high;
    public bool handOut, waving, tookToken;
    public string givesToken;
    public Hoard purse;
    public int called = -1, holds;

    public Hearer As(Hearer h, bool meant)
    {
        (id, at, high, facing, waving, handOut) = (h.id, h.at, h.high, h.facing, h.waving && meant, h.handOut && meant);
        return this;
    }
}

public sealed class TalkSaid
{
    public TalkLine line;
    public int to = -1;
    public readonly List<int> heard = new(), words = new(), murmur = new();

    public List<MurmurBeat> Beats => Murmur.Said(line);

    public override string ToString() => $"{line.who.name} to {to}: {line}";
}

public enum TalkMood { Free, Child, Working, Laden, Asleep, Hurrying, Away }

public sealed class TalkMemory
{
    readonly Dictionary<(int hearer, string words), double> said = new();

    public bool Fresh(int hearer, string words, double now, TalkSettings s) => string.IsNullOrEmpty(words) || !said.TryGetValue((hearer, words), out var t) || now - t >= s.repeatSeconds;

    public void Note(int hearer, string words, double now)
    {
        if (!string.IsNullOrEmpty(words)) said[(hearer, words)] = now;
    }
}

public sealed class Talker
{
    public readonly Person who;
    public Vector2 at;
    public float high;
    public TalkSign sign = TalkSign.Fair;
    public Ask ask;
    public Journal journal;
    public Hoard chest;
    public TalkNews news;
    public StreetGraph graph;
    public string reason, whose;
    public ShoreTold shore;
    public int cloth;
    public TalkMemory memory = new();
    public TalkMood mood = TalkMood.Free;
    public bool mayCall = true, fromTheHand;
    public SpokenBook book;
    public SpokenWhen when;
    public CrewLacks lacks, how;
    public bool neverTalked;
    public int hails = -1;

    public int talkingTo = -1;
    public double talkSince, offerUntil = double.NegativeInfinity;
    public bool tokenOut;
    public int paid = -1;
    public bool HoldsOut => tokenOut || Pays;
    bool Pays => fromTheHand && ask != null && ask.state == AskState.Done;
    readonly Dictionary<int, double> lookSince = new(), greetedDay = new(), noddedAt = new();
    readonly Dictionary<(int hearer, TalkKind kind), double> last = new();
    double lastCall = double.NegativeInfinity, lastWarning = double.NegativeInfinity, lastAsk = double.NegativeInfinity, lastReason = double.NegativeInfinity;
    double heldAt, busyUntil = double.NegativeInfinity;
    int linesSaid, ownSaid;
    readonly HashSet<(int hearer, int number)> shoresTold = new(), clothsTold = new(), wondersPut = new();
    bool saidAll, hailed, owesFirst;
    readonly HashSet<int> told = new(), handsOut = new(), wavesHeld = new();

    public Talker(Person who, Vector2 at)
    {
        this.who = who;
        this.at = at;
    }

    public bool Looks(Hearer h, TalkSettings s)
    {
        var to = at - h.at;
        if (to.sqrMagnitude < 1e-6f) return true;
        return Vector2.Angle(h.facing, to) <= s.lookDegrees;
    }

    bool WavedAt(Hearer h, TalkSettings s) => (at - h.at).sqrMagnitude < 1e-6f || Vector2.Angle(h.facing, at - h.at) <= s.waveDegrees;

    float Far(Hearer h) => TalkSettings.Apart(h.at, h.high, at, high);

    public void Greeted(int to, double now, TalkSettings s)
    {
        greetedDay[to] = s.Day(now);
        noddedAt[to] = now;
    }

    Ask Given(Hearer h)
    {
        if (h.givesToken == null) return null;
        if (ask != null && h.givesToken == ask.id) return ask;
        return journal?.asks.Find(a => a.id == h.givesToken && a.state == AskState.Done && a.PaysAt == who.town.place);
    }

    TalkLine TokenBack(Ask given, Hearer h, double now, TalkSettings s)
    {
        if (given.state == AskState.Paid) return Speech.Thanks(who, now, s);
        if (given.state != AskState.Done) return Speech.No(who, now, s);
        if (given.PaysAt != who.town.place)
        {
            var there = who.town.neighbours.Find(n => n.place == given.PaysAt);
            return there != null ? Speech.WayFar(who, there, now, s) : Speech.Ask(who, given, now, s);
        }
        if (journal == null || h.purse == null || chest == null) return Speech.Done(who, given, now, s);
        paid = journal.Claim(given, who.town.place, h.purse, chest, out var reward);
        return Speech.Done(who, given, now, s, reward);
    }

    bool Fresh(int hearer, TalkKind kind, double now, TalkSettings s) => !last.TryGetValue((hearer, kind), out var t) || now - t >= s.repeatSeconds;

    TalkSaid Say(TalkLine line, int to, double now, IList<Hearer> hearers, TalkSettings s, bool wordsToo = true)
    {
        var said = new TalkSaid { line = line, to = to };
        bool spoken = !string.IsNullOrEmpty(line.words);
        for (int nth = 0; nth < hearers.Count; nth++)
        {
            var h = hearers[nth];
            if (Far(h) > s.hearMetres) continue;
            said.heard.Add(h.id);
            if (!spoken) continue;
            if (h.id == to && wordsToo) said.words.Add(h.id);
            else said.murmur.Add(h.id);
        }
        if (to >= 0) last[(to, line.kind)] = now;
        if (s.handHolds)
        {
            busyUntil = now + Murmur.Seconds(Murmur.Said(line)) + s.breathSeconds;
            linesSaid++;
        }
        if (spoken)
            foreach (int id in said.words) memory.Note(id, line.words, now);
        return said;
    }

    static bool Nearer(Hearer h, Hearer best, float far, float bestFar) => best == null || far < bestFar - 1e-4f || Mathf.Abs(far - bestFar) <= 1e-4f && h.id < best.id;

    public List<TalkSaid> Step(double now, IList<Hearer> hearers, TalkSettings s)
    {
        var said = new List<TalkSaid>();
        Step(now, hearers, s, said);
        return said;
    }

    public void Step(double now, IList<Hearer> hearers, TalkSettings s, List<TalkSaid> out_)
    {
        Hearer waver = null, looker = null;
        bool talkerWaved = false;
        for (int nth = 0; nth < hearers.Count; nth++)
        {
            var h = hearers[nth];
            float far = Far(h);
            bool looking = far <= s.addressMetres && Looks(h, s);
            if (looking)
            {
                if (!lookSince.ContainsKey(h.id)) lookSince[h.id] = now;
            }
            else lookSince.Remove(h.id);
            bool waves = h.waving && !wavesHeld.Contains(h.id);
            if (h.waving) wavesHeld.Add(h.id);
            else wavesHeld.Remove(h.id);
            if (waves && far <= s.waveMetres && WavedAt(h, s))
            {
                if (h.id == talkingTo) talkerWaved = !s.handHolds;
                else if (Nearer(h, waver, far, waver != null ? Far(waver) : 0f)) waver = h;
            }
            if (looking && now - lookSince[h.id] >= s.lookSeconds && Nearer(h, looker, far, looker != null ? Far(looker) : 0f)) looker = h;
        }

        if (talkingTo >= 0)
        {
            var h = Find(hearers, talkingTo);
            bool gone = h == null || Far(h) > (hailed ? s.firstLeaveMetres : s.leaveMetres);
            if (s.handHolds && !gone)
            {
                if (h.waving || h.handOut || HoldsOut && now < offerUntil)
                {
                    heldAt = now;
                    hailed = false;
                }
                bool enough = mood == TalkMood.Child && linesSaid >= s.childLines || mood == TalkMood.Laden && linesSaid >= s.ladenLines || mood is TalkMood.Child or TalkMood.Laden && saidAll;
                talkerWaved = now >= busyUntil && (enough || (hailed ? now >= busyUntil + s.firstWaitsSeconds : now - heldAt >= s.lowerSeconds));
            }
            if (gone || talkerWaved)
            {
                if (tokenOut)
                {
                    tokenOut = false;
                    out_.Add(Say(Speech.Refused(who, now, s), talkingTo, now, hearers, s));
                }
                else if (h != null && (talkerWaved || Fresh(talkingTo, TalkKind.LeaveTaking, now, s))) out_.Add(Say(OwnWords.Hushed(who, book) ? Speech.Nod(who, now, s) : Speech.LeaveTaking(who, now, s), talkingTo, now, hearers, s));
                talkingTo = -1;
                if (talkerWaved) return;
            }
        }

        if (talkingTo < 0 && waver != null)
        {
            Opens(waver.id, now, s);
            if (s.handHolds) noddedAt[waver.id] = now;
            double day = s.Day(now);
            bool greeted = greetedDay.TryGetValue(waver.id, out var d) && d == day;
            greetedDay[waver.id] = day;
            out_.Add(Say(greeted || OwnWords.Hushed(who, book) ? Speech.Nod(who, now, s) : Speech.Greeting(who, now, s), waver.id, now, hearers, s));
            return;
        }

        if (talkingTo < 0 && hails >= 0 && Find(hearers, hails) is { } came)
        {
            Opens(came.id, now, s);
            hailed = true;
            noddedAt[came.id] = now;
            greetedDay[came.id] = s.Day(now);
            out_.Add(Say(FirstLine(now, s) ?? Speech.Greeting(who, now, s), came.id, now, hearers, s));
            return;
        }

        if (talkingTo >= 0)
        {
            var h = Find(hearers, talkingTo);
            if (tokenOut && h.tookToken)
            {
                tokenOut = false;
                if (journal != null && ask != null) journal.Take(ask, now);
                out_.Add(Say(Speech.Taken(who, now, s), h.id, now, hearers, s));
                return;
            }
            var given = Given(h);
            if (given != null)
            {
                out_.Add(Say(TokenBack(given, h, now, s), h.id, now, hearers, s));
                return;
            }
            bool asks = h.handOut && !handsOut.Contains(h.id);
            if (h.handOut) handsOut.Add(h.id);
            else handsOut.Remove(h.id);
            if (asks && s.handHolds && PointedFar(h, s) is { } far)
            {
                out_.Add(Say(Speech.WayFar(who, far, now, s), h.id, now, hearers, s));
                out_[^1].line.about = who.town.neighbours.IndexOf(far);
                return;
            }
            if (asks && graph != null)
            {
                var to = Pointed(h, s);
                out_.Add(Say(Speech.Way(who, graph, at, to, now, s), h.id, now, hearers, s));
                out_[^1].line.about = who.town.spots.IndexOf(to);
                return;
            }
            if (!hailed && now - talkSince >= s.followSeconds && now >= busyUntil)
            {
                var line = OnMind(h, now, s);
                saidAll = line == null;
                if (line != null)
                {
                    out_.Add(Say(line, h.id, now, hearers, s));
                    if (line.kind == TalkKind.Weather) lastWarning = now;
                    if (line.kind == TalkKind.Ask)
                    {
                        lastAsk = now;
                        tokenOut = true;
                        offerUntil = now + s.offerSeconds;
                    }
                    talkSince = now;
                }
            }
            return;
        }

        if (tokenOut && now > offerUntil) tokenOut = false;
        Hearer near = null;
        for (int nth = 0; nth < hearers.Count; nth++)
            if (hearers[nth] is var h && Far(h) <= s.callMetres && Nearer(h, near, Far(h), near != null ? Far(near) : 0f)) near = h;
        if (near != null && mayCall && now - lastCall >= s.callGapSeconds)
        {
            if (Speech.Danger(sign) && now - lastWarning >= s.warnAgainSeconds)
            {
                lastWarning = lastCall = now;
                out_.Add(Say(Speech.Weather(who, sign, now, s), near.id, now, hearers, s));
                return;
            }
            if (Offering && !tokenOut && now - lastAsk >= s.callAgainSeconds && Fresh(near.id, TalkKind.Ask, now, s))
            {
                lastAsk = lastCall = now;
                tokenOut = true;
                offerUntil = now + s.offerSeconds;
                out_.Add(Say(Speech.Ask(who, ask, now, s), near.id, now, hearers, s));
                return;
            }
        }
        if (looker != null && (!noddedAt.TryGetValue(looker.id, out var nodded) || now - nodded >= s.repeatSeconds))
        {
            noddedAt[looker.id] = now;
            out_.Add(Say(Speech.Nod(who, now, s), looker.id, now, hearers, s));
            return;
        }
        if (mayCall && !OwnWords.Hushed(who, book) && !string.IsNullOrEmpty(reason) && now - lastReason >= s.reasonEverySeconds)
        {
            Hearer passing = null;
            for (int nth = 0; nth < hearers.Count; nth++)
                if (hearers[nth] is var h && Far(h) <= s.passMetres && Nearer(h, passing, Far(h), passing != null ? Far(passing) : 0f)) passing = h;
            if (passing != null && memory.Fresh(passing.id, reason, now, s))
            {
                lastReason = now;
                out_.Add(Say(Speech.Reason(who, reason, now, s), passing.id, now, hearers, s, Far(passing) <= s.passWordsMetres));
            }
        }
    }

    void Opens(int to, double now, TalkSettings s)
    {
        talkingTo = to;
        talkSince = heldAt = now;
        if (Pays) offerUntil = now + s.offerSeconds;
        linesSaid = 0;
        ownSaid = 0;
        owesFirst = neverTalked;
        hailed = false;
        book?.Talked(OwnWords.KeyOf(who), when.evening);
        saidAll = false;
    }

    TalkLine FirstLine(double now, TalkSettings s)
    {
        if (!owesFirst) return null;
        owesFirst = false;
        return OwnWords.First(who, lacks) is { } line ? Speech.First(who, line.index, now, s) : null;
    }

    bool Offering => ask != null && ask.state == AskState.Offered;

    TalkLine OnMind(Hearer h, double now, TalkSettings s)
    {
        if (Speech.Danger(sign) && now - lastWarning >= s.warnAgainSeconds && Fresh(h.id, TalkKind.Weather, now, s)) return Speech.Weather(who, sign, now, s);
        if (FirstLine(now, s) is { } first) return first;
        if (Offering && !tokenOut && Fresh(h.id, TalkKind.Ask, now, s)) return Speech.Ask(who, ask, now, s);
        if (news != null && Fresh(h.id, TalkKind.Heard, now, s)) return Speech.Heard(who, news, now, s);
        if (!string.IsNullOrEmpty(whose) && memory.Fresh(h.id, whose, now, s)) return Speech.Whose(who, whose, now, s);
        if (cloth != KnownHere.NoCloth && clothsTold.Add((h.id, cloth))) return Speech.Cloth(who, cloth, now, s);
        if (shore != null && shoresTold.Add((h.id, shore.number))) return Speech.Shore(who, shore, now, s);
        if (shore != null && KnownHere.Two.Question?.Invoke(shore.number) != null && wondersPut.Add((h.id, shore.number))) return Speech.Wonders(who, shore.number, now, s);
        if (HowTimePasses(now, s) is { } passes) return passes;
        if (OwnLine(now, s) is { } own) return own;
        if (OwnWords.Hushed(who, book)) return null;
        if (s.saysWhereTheyLive && !told.Contains(h.id))
        {
            told.Add(h.id);
            return Speech.WhereILive(who, now, s);
        }
        return null;
    }

    public TalkLine HowTimePasses(double now, TalkSettings s)
    {
        if (how == CrewLacks.Nothing || OwnWords.First(who, how) is not { } line) return null;
        book.DoneFirst(FirstHour.DeedOf(how), when.evening);
        how = CrewLacks.Nothing;
        return Speech.First(who, line.index, now, s);
    }

    TalkLine OwnLine(double now, TalkSettings s)
    {
        if (book == null || ownSaid >= s.ownLines) return null;
        var line = OwnWords.Pick(who, when, book);
        if (line == null) return null;
        ownSaid++;
        OwnWords.Said(who, line, when, book);
        return Speech.Own(who, line.index, now, s);
    }

    public TalkNeighbour PointedFar(Hearer h, TalkSettings s)
    {
        foreach (var sp in who.town.spots)
            if (sp.kind != TalkSpotKind.Quarter && (sp.at - h.at).magnitude >= s.pointBeyondMetres && Vector2.Angle(h.facing, sp.at - h.at) < s.pointDegrees) return null;
        TalkNeighbour best = null;
        float angle = s.farPointDegrees;
        foreach (var n in who.town.neighbours)
        {
            float a = Vector2.Angle(h.facing, n.offset);
            if (n.Km > s.farMostKm || a >= angle) continue;
            angle = a;
            best = n;
        }
        return best;
    }

    public void HoldsPayTo(int hearer, double now, TalkSettings s)
    {
        if (talkingTo >= 0 && talkingTo != hearer) return;
        if (talkingTo < 0)
        {
            linesSaid = ownSaid = 0;
            saidAll = false;
            talkSince = now;
        }
        talkingTo = hearer;
        heldAt = now;
        offerUntil = now + s.offerSeconds;
    }

    public void TokenGone()
    {
        tokenOut = false;
        saidAll = false;
    }

    public void Says(TalkLine line, double now, TalkSettings s)
    {
        if (talkingTo < 0) return;
        busyUntil = now + Murmur.Seconds(Murmur.Said(line)) + s.breathSeconds;
        heldAt = System.Math.Max(heldAt, now);
    }

    public void Broken()
    {
        hailed = false;
        talkingTo = -1;
        tokenOut = false;
    }

    public TalkSpot Pointed(Hearer h, TalkSettings s)
    {
        TalkSpot best = null;
        float angle = s.pointDegrees;
        foreach (var sp in who.town.spots)
        {
            if (sp.kind == TalkSpotKind.Quarter) continue;
            var to = sp.at - h.at;
            if (to.magnitude < s.pointBeyondMetres) continue;
            float a = Vector2.Angle(h.facing, to);
            if (a < angle)
            {
                angle = a;
                best = sp;
            }
        }
        return best ?? who.town.Spot(TalkSpotKind.Market) ?? who.town.Spot(TalkSpotKind.Great) ?? (who.town.spots.Count > 0 ? who.town.spots[0] : null);
    }

    static Hearer Find(IList<Hearer> hearers, int id)
    {
        for (int nth = 0; nth < hearers.Count; nth++)
            if (hearers[nth].id == id) return hearers[nth];
        return null;
    }
}
