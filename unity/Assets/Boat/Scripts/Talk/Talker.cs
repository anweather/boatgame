using System.Collections.Generic;
using UnityEngine;

// How talk starts and ends with no button and no prompt (D50): a person speaks to whoever stands near and looks at them (the nearest such player, the lower number on a tie), greeting them once a game day and nodding after; while looked at, they say what is on their mind (a warning first when the weather shows a danger, then their ask with its token held out, which stays out while they are talked to, then what they heard, then where they live); an empty hand held out toward a place asks the way to it (to the market when it points at nothing); a hand that closes on the held-out token takes the ask, and walking off with it not taken refuses it; the token given back with the ask done is thanked and paid; walking away or looking away ends the talk with a leave-taking. Unasked, a person calls out a warning or their ask to a player within call. What is said is heard by every player within hearing. Nothing repeats to the same player within TalkSettings.repeatSeconds but the way, asked again.
public sealed class Hearer
{
    public int id;
    public Vector2 at, facing = Vector2.up;
    public bool handOut, tookToken;
    public string givesToken;
}

public sealed class TalkSaid
{
    public TalkLine line;
    public int to = -1;
    public readonly List<int> heard = new();

    public override string ToString() => $"{line.who.name} to {to}: {line}";
}

public sealed class Talker
{
    public readonly Person who;
    public Vector2 at;
    public TalkSign sign = TalkSign.Fair;
    public Ask ask;
    public Journal journal;
    public TalkNews news;
    public StreetGraph graph;

    public int talkingTo = -1;
    public double talkSince, offerUntil = double.NegativeInfinity;
    public bool tokenOut;
    readonly Dictionary<int, double> lookSince = new(), awaySince = new(), greetedDay = new();
    readonly Dictionary<(int hearer, TalkKind kind), double> last = new();
    double lastCall = double.NegativeInfinity, lastWarning = double.NegativeInfinity, lastAsk = double.NegativeInfinity;
    readonly HashSet<int> told = new(), handsOut = new();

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

    float Far(Hearer h) => (h.at - at).magnitude;

    bool Fresh(int hearer, TalkKind kind, double now, TalkSettings s) => !last.TryGetValue((hearer, kind), out var t) || now - t >= s.repeatSeconds;

    TalkSaid Say(TalkLine line, int to, double now, IList<Hearer> hearers, TalkSettings s)
    {
        var said = new TalkSaid { line = line, to = to };
        foreach (var h in hearers)
            if (Far(h) <= s.hearMetres) said.heard.Add(h.id);
        if (to >= 0) last[(to, line.kind)] = now;
        return said;
    }

    public List<TalkSaid> Step(double now, IList<Hearer> hearers, TalkSettings s)
    {
        var out_ = new List<TalkSaid>();
        Hearer best = null;
        foreach (var h in hearers)
        {
            bool looking = Far(h) <= s.addressMetres && (Looks(h, s) || h.handOut && h.id == talkingTo);
            if (looking)
            {
                if (!lookSince.ContainsKey(h.id)) lookSince[h.id] = now;
                awaySince.Remove(h.id);
            }
            else
            {
                lookSince.Remove(h.id);
                if (!awaySince.ContainsKey(h.id)) awaySince[h.id] = now;
            }
            if (looking && now - lookSince[h.id] >= s.lookSeconds && (best == null || Far(h) < Far(best) - 1e-4f || Mathf.Abs(Far(h) - Far(best)) <= 1e-4f && h.id < best.id)) best = h;
        }

        if (talkingTo >= 0)
        {
            var h = Find(hearers, talkingTo);
            bool gone = h == null || Far(h) > s.leaveMetres || awaySince.TryGetValue(talkingTo, out var away) && now - away >= s.awaySeconds;
            if (gone)
            {
                if (tokenOut)
                {
                    tokenOut = false;
                    out_.Add(Say(Speech.Refused(who, now, s), talkingTo, now, hearers, s));
                }
                else if (h != null && Fresh(talkingTo, TalkKind.LeaveTaking, now, s)) out_.Add(Say(Speech.LeaveTaking(who, now, s), talkingTo, now, hearers, s));
                talkingTo = -1;
            }
        }

        if (talkingTo < 0 && best != null)
        {
            talkingTo = best.id;
            talkSince = now;
            double day = s.Day(now);
            bool greeted = greetedDay.TryGetValue(best.id, out var d) && d == day;
            greetedDay[best.id] = day;
            out_.Add(Say(greeted ? Speech.Nod(who, now, s) : Speech.Greeting(who, now, s), best.id, now, hearers, s));
            return out_;
        }

        if (talkingTo >= 0)
        {
            var h = Find(hearers, talkingTo);
            if (tokenOut && h.tookToken)
            {
                tokenOut = false;
                if (journal != null && ask != null) journal.Take(ask, now);
                out_.Add(Say(Speech.Taken(who, now, s), h.id, now, hearers, s));
                return out_;
            }
            if (h.givesToken != null && ask != null && h.givesToken == ask.id)
            {
                out_.Add(Say(ask.state == AskState.Done || ask.state == AskState.Paid ? Speech.Done(who, ask, now, s) : Speech.No(who, now, s), h.id, now, hearers, s));
                return out_;
            }
            bool asks = h.handOut && !handsOut.Contains(h.id);
            if (h.handOut) handsOut.Add(h.id);
            else handsOut.Remove(h.id);
            if (asks && graph != null)
            {
                out_.Add(Say(Speech.Way(who, graph, at, Pointed(h, s), now, s), h.id, now, hearers, s));
                return out_;
            }
            if (now - talkSince >= s.followSeconds)
            {
                var line = OnMind(h, now, s);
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
            return out_;
        }

        if (tokenOut && now > offerUntil) tokenOut = false;
        Hearer near = null;
        foreach (var h in hearers)
            if (Far(h) <= s.callMetres && (near == null || Far(h) < Far(near) || Far(h) == Far(near) && h.id < near.id)) near = h;
        if (near == null || now - lastCall < s.callGapSeconds) return out_;
        if (Speech.Danger(sign) && now - lastWarning >= s.warnAgainSeconds)
        {
            lastWarning = lastCall = now;
            out_.Add(Say(Speech.Weather(who, sign, now, s), near.id, now, hearers, s));
        }
        else if (Offering && !tokenOut && now - lastAsk >= s.callAgainSeconds && Fresh(near.id, TalkKind.Ask, now, s))
        {
            lastAsk = lastCall = now;
            tokenOut = true;
            offerUntil = now + s.offerSeconds;
            out_.Add(Say(Speech.Ask(who, ask, now, s), near.id, now, hearers, s));
        }
        return out_;
    }

    bool Offering => ask != null && ask.state == AskState.Offered;

    TalkLine OnMind(Hearer h, double now, TalkSettings s)
    {
        if (Speech.Danger(sign) && now - lastWarning >= s.warnAgainSeconds && Fresh(h.id, TalkKind.Weather, now, s)) return Speech.Weather(who, sign, now, s);
        if (Offering && !tokenOut && Fresh(h.id, TalkKind.Ask, now, s)) return Speech.Ask(who, ask, now, s);
        if (news != null && Fresh(h.id, TalkKind.Heard, now, s)) return Speech.Heard(who, news, now, s);
        if (!told.Contains(h.id))
        {
            told.Add(h.id);
            return Speech.WhereILive(who, now, s);
        }
        return null;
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
        return best ?? who.town.Spot(TalkSpotKind.Market) ?? (who.town.spots.Count > 0 ? who.town.spots[0] : null);
    }

    static Hearer Find(IList<Hearer> hearers, int id)
    {
        foreach (var h in hearers)
            if (h.id == id) return h;
        return null;
    }
}
