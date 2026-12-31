using System.Collections.Generic;
using UnityEngine;

// The last boat, as a plain rule with no chance in it (-last-boat; docs/work/reviews/the-last-boat): an old man lies outside the reef in the dark and sees nothing of the shore but lamps. One lamp tells him where home is and not where the gap is, so he holds his own light up and waits, and lets the stream carry him slowly along the reef and back, for a palm may stand before a second lamp from where he lies. Two, one behind and above the other, are a line: he paddles along the reef, his canoe turned that way, until they stand one over the other for him, and then comes in along it, for as long as they stand so; where a palm or a brow hides one of the two for some boat's lengths he holds his course (BehindATree), but a lamp taken away sends him back. Where that line leads onto the reef he hears it break, waves his light, backs out and will not take that line again; a line too far to the side for him he takes for no better; where it leads through the gap he is home, and past the reef he needs no lamp. Nobody need: at daybreak he sees the gap and comes in by himself. A lamp the village carries about to show him (shows) counts only while the crew has no pair of its own, and steadies him without bringing him in, for it does not stay. Stepped by the machine that keeps the world; what he does is said by LastBoatSaid, how it looks and sounds by LastBoatSigns.
public struct BoatLamp
{
    public Vector2 at;
    public float high;
    public bool shows;
}

public sealed class LastBoat
{
    public const float Tick = 0.25f, From = 19.6f, Latest = 22f, Daybreak = 5.4f, NoticesWithin = 90f, NearFor = 3f, FirstDay = 1f;
    public const float SeenTo = 450f, BehindBy = 6f, AboveBy = 0.08f, WidestApart = 40f, HasIt = 0.35f, Loses = 1.6f, Sure = 1.5f, Unsure = 2.5f, BehindATree = 12f, Glimpsed = 4f, Carried = 0.5f, CarriedAfter = 8f;
    public const float Sideways = 0.9f, Paddles = 1.3f, Backing = 0.9f, Drifts = 0.3f, DriftsTo = 12f, FarthestAside = 60f, BeginsAside = 34f, Moved = 1f;
    public const float Ahead = 12f, HearsItBreak = 9f, WavesFor = 4f, ShakesFor = 3f, AnotherLine = 2.5f, StepsOut = 5f, TurnsWithin = 4f;

    public LastBoatSaid said = new();
    public readonly LastBoatWater water;
    readonly List<bool> seen = new();
    float nearFor, sureFor, unsureFor, blindFor, oneFor;
    float refused = float.NaN;

    public LastBoat(LastBoatWater water) => this.water = water;

    public float Apart { get; private set; } = float.NaN;
    public bool HasAPair { get; private set; }
    public bool OnlyShown { get; private set; }
    public LeadingLine Pair { get; private set; }
    public int LampsSeen { get; private set; }
    public bool UnderWayByThem => said.does is BoatDoes.Comes or BoatDoes.Breaks or BoatDoes.Backs || said.does == BoatDoes.Seeks && HasAPair && !OnlyShown;

    public static bool Due(LastBoatSaid said, int day) => day >= FirstDay && (said.evening == LastEvening.Not || said.evening == LastEvening.Over && !said.helped && day > said.day + 1);

    public bool Step(double clock, int day, float hour, bool fair, double daybreak, bool crewNear, IReadOnlyList<BoatLamp> lamps)
    {
        switch (said.evening)
        {
            case LastEvening.Not:
            case LastEvening.Over:
                return Begins(clock, day, hour, fair, daybreak, crewNear);
            case LastEvening.In:
                if (clock - said.doing < StepsOut) return false;
                said.evening = LastEvening.Over;
                return true;
        }
        return Paddling(clock, lamps);
    }

    bool Begins(double clock, int day, float hour, bool fair, double daybreak, bool crewNear)
    {
        nearFor = Due(said, day) && fair && crewNear && hour >= From && hour <= Latest ? nearFor + Tick : 0f;
        if (nearFor < NearFor) return false;
        nearFor = sureFor = unsureFor = 0f;
        refused = float.NaN;
        float side = Seeded.Unit(day, Mathf.RoundToInt(water.reef * 10f), 576) < 0.5f ? -1f : 1f;
        var at = water.Place(water.outside, side * BeginsAside);
        said = new LastBoatSaid { evening = LastEvening.Out, does = BoatDoes.Lost, day = day, since = clock, until = daybreak, doing = clock, leg = clock, from = at, to = at };
        said.faces = said.facedAt = TurnOf(water.home.near - at);
        return true;
    }

    static float TurnOf(Vector2 way) => Mathf.Atan2(way.x, way.y);

    public void Waits(double seconds) => said.until += seconds;

    void Does(BoatDoes does, double clock)
    {
        if (said.does != does) (said.does, said.doing) = (does, clock);
    }

    void Goes(Vector2 to, float pace, double clock, float? faces = null)
    {
        float facing = said.Facing(clock);
        said.from = said.At(clock);
        (said.to, said.pace, said.leg, said.facedAt) = (to, pace, clock, facing);
        said.faces = faces ?? ((to - said.from).sqrMagnitude > 0.01f ? TurnOf(to - said.from) : facing);
    }

    void Stops(double clock, Vector2? looksAt = null)
    {
        var at = said.At(clock);
        Goes(at, 0f, clock, looksAt is { } l ? TurnOf(l - at) : null);
    }

    void Looks(Vector2 at, IReadOnlyList<BoatLamp> lamps)
    {
        seen.Clear();
        LampsSeen = 0;
        for (int i = 0; i < lamps.Count; i++)
        {
            bool sees = (lamps[i].at - at).magnitude < SeenTo && water.Sees(at, lamps[i].at, lamps[i].high);
            seen.Add(sees);
            if (sees) LampsSeen++;
        }
        bool own = Pairs(at, lamps, false);
        OnlyShown = !own && Pairs(at, lamps, true);
        HasAPair = own || OnlyShown;
        if (!HasAPair) Apart = float.NaN;
    }

    static float Up(Vector2 eye, BoatLamp lamp) => Mathf.Atan2(lamp.high - LastBoatWater.Eye, (lamp.at - eye).magnitude) * Mathf.Rad2Deg;

    bool Pairs(Vector2 eye, IReadOnlyList<BoatLamp> lamps, bool shown)
    {
        float least = WidestApart;
        bool found = false;
        for (int i = 0; i < lamps.Count; i++)
            for (int k = 0; k < lamps.Count; k++)
            {
                if (i == k || !seen[i] || !seen[k] || !shown && (lamps[i].shows || lamps[k].shows)) continue;
                if ((lamps[k].at - eye).magnitude - (lamps[i].at - eye).magnitude < BehindBy || Up(eye, lamps[k]) - Up(eye, lamps[i]) < AboveBy) continue;
                var line = new LeadingLine(lamps[i].at, lamps[k].at);
                float apart = line.Apart(eye);
                if (Mathf.Abs(apart) >= least) continue;
                (least, found, Pair, Apart) = (Mathf.Abs(apart), true, line, apart);
            }
        return found;
    }

    Vector2? NearestSeen(Vector2 at, IReadOnlyList<BoatLamp> lamps)
    {
        Vector2? best = null;
        for (int i = 0; i < lamps.Count; i++)
            if (seen[i] && (best == null || (lamps[i].at - at).magnitude < (best.Value - at).magnitude)) best = lamps[i].at;
        return best;
    }

    bool Paddling(double clock, IReadOnlyList<BoatLamp> lamps)
    {
        var at = said.At(clock);
        if (said.does == BoatDoes.Ashore || said.does == BoatDoes.Inside) return ComesHome(clock, at);
        if (clock >= said.until) return ByDaylight(clock, at);
        Looks(at, lamps);
        switch (said.does)
        {
            case BoatDoes.Comes:
                return AlongTheLine(clock, at, lamps);
            case BoatDoes.Breaks:
                if (clock - said.doing < WavesFor) return false;
                BacksOut(clock, at);
                return true;
            case BoatDoes.Backs:
                if (!said.Arrived(clock)) return false;
                Stops(clock, water.home.near);
                Does(HasAPair && !OnlyShown && Refused ? BoatDoes.Refuses : BoatDoes.One, clock);
                return true;
            default:
                return Waiting(clock, at, lamps);
        }
    }

    float AtTheReef => water.Aside(LastBoatWater.OnRow(Pair, water, water.reef));

    bool Refused => !float.IsNaN(refused) && Mathf.Abs(AtTheReef - refused) < AnotherLine;

    bool Waiting(double clock, Vector2 at, IReadOnlyList<BoatLamp> lamps)
    {
        if (!HasAPair)
        {
            sureFor = 0f;
            oneFor += Tick;
            blindFor = LampsSeen == 0 ? blindFor + Tick : 0f;
            if (blindFor > 0f) return blindFor >= Unsure && Drifting(clock, at);
            return (oneFor >= (said.does == BoatDoes.Seeks ? Glimpsed : Sure) || said.does == BoatDoes.Lost) && Holding(clock, at, lamps);
        }
        blindFor = oneFor = 0f;
        var row = LastBoatWater.OnRow(Pair, water, water.outside);
        bool tooFar = Mathf.Abs(water.Aside(row)) > FarthestAside;
        if (said.does == BoatDoes.Refuses && (clock - said.doing < ShakesFor || tooFar && water.Aside(row) * water.Aside(at) > (FarthestAside - 1f) * (FarthestAside - 1f))) return false;
        if (Refused && !OnlyShown)
        {
            if (said.does == BoatDoes.Refuses) return false;
            Stops(clock, Pair.near);
            Does(BoatDoes.Refuses, clock);
            return true;
        }
        bool has = Mathf.Abs(Apart) < HasIt;
        sureFor = has && !OnlyShown ? sureFor + Tick : 0f;
        if (sureFor >= Sure)
        {
            sureFor = unsureFor = 0f;
            Does(BoatDoes.Comes, clock);
            said.tries++;
            return OnAlongIt(clock, at);
        }
        var to = water.Place(water.outside, Mathf.Clamp(water.Aside(row), -FarthestAside, FarthestAside));
        bool settled = said.does == BoatDoes.Seeks && (to - said.to).magnitude < (has ? 0.05f : Moved);
        if (settled && !has && said.Arrived(clock) && tooFar && !OnlyShown)
        {
            refused = AtTheReef;
            Stops(clock, Pair.near);
            Does(BoatDoes.Refuses, clock);
            return true;
        }
        if (settled) return false;
        Goes(to, Sideways, clock, (to - at).magnitude > TurnsWithin ? null : TurnOf(Pair.near - to));
        Does(BoatDoes.Seeks, clock);
        return true;
    }

    bool Holding(double clock, Vector2 at, IReadOnlyList<BoatLamp> lamps)
    {
        if (said.does == BoatDoes.One)
        {
            if (clock - said.doing < CarriedAfter || said.pace > 0f && !said.Arrived(clock)) return false;
            Goes(water.Place(water.outside, water.Aside(at) > 0f ? -BeginsAside : BeginsAside), Carried, clock, said.Facing(clock));
            return true;
        }
        Stops(clock, NearestSeen(at, lamps));
        Does(BoatDoes.One, clock);
        return true;
    }

    bool Drifting(double clock, Vector2 at)
    {
        if (said.does == BoatDoes.Lost && said.pace > 0f && !said.Arrived(clock)) return false;
        float aside = water.Aside(at);
        Goes(water.Place(water.outside, aside > BeginsAside ? aside - DriftsTo : aside + DriftsTo), Drifts, clock);
        Does(BoatDoes.Lost, clock);
        return true;
    }

    static bool Stands(Vector2 at, IReadOnlyList<BoatLamp> lamps)
    {
        for (int i = 0; i < lamps.Count; i++)
            if (!lamps[i].shows && (lamps[i].at - at).magnitude < HasIt) return true;
        return false;
    }

    bool AlongTheLine(double clock, Vector2 at, IReadOnlyList<BoatLamp> lamps)
    {
        if (water.Inside(at)) return IsInside(clock, true);
        bool unseen = !HasAPair || OnlyShown, lost = unseen || Mathf.Abs(Apart) > Loses, hidden = unseen && LampsSeen > 0 && Stands(Pair.near, lamps) && Stands(Pair.far, lamps);
        unsureFor = lost ? unsureFor + Tick : 0f;
        if (unsureFor >= (hidden ? BehindATree : Unsure))
        {
            unsureFor = 0f;
            BacksOut(clock, at);
            return true;
        }
        if (hidden) return said.Arrived(clock) && OnAlongIt(clock, at);
        if (lost) return false;
        bool strays = Mathf.Abs(Apart) > HasIt && clock - said.leg > 1.0;
        return (strays || said.Arrived(clock)) && OnAlongIt(clock, at);
    }

    bool OnAlongIt(double clock, Vector2 at)
    {
        var way = (Pair.At(Vector2.Dot(at - Pair.near, Pair.Seaward) - Ahead) - at).normalized;
        if (water.Shoal(at, way, HearsItBreak))
        {
            refused = AtTheReef;
            Stops(clock, Pair.near);
            Does(BoatDoes.Breaks, clock);
            return true;
        }
        float on = Ahead;
        while (on > 1f && water.Shoal(at, way, on)) on -= 1f;
        Goes(at + way * on, Paddles, clock);
        return true;
    }

    void BacksOut(double clock, Vector2 at)
    {
        float aside = Mathf.Clamp(water.Aside(at), -FarthestAside, FarthestAside);
        var to = water.Place(water.outside, aside);
        Goes(to, Backing, clock, TurnOf(at - to));
        Does(BoatDoes.Backs, clock);
    }

    bool IsInside(double clock, bool helped)
    {
        said.helped = helped;
        Goes(water.landing, Paddles, clock);
        Does(BoatDoes.Inside, clock);
        return true;
    }

    bool ByDaylight(double clock, Vector2 at)
    {
        if (water.Inside(at)) return IsInside(clock, false);
        bool onTheWay = Mathf.Abs(water.Aside(at)) < 1f;
        if (onTheWay)
        {
            var to = water.Place(water.reef - LastBoatWater.InsideBy - 1f, 0f);
            if ((said.to - to).magnitude < 0.1f && said.does == BoatDoes.Comes) return false;
            Goes(to, Paddles, clock);
            Does(BoatDoes.Comes, clock);
            return true;
        }
        var row = water.Place(water.outside, 0f);
        if (said.does == BoatDoes.Seeks && (said.to - row).magnitude < 0.1f) return false;
        Goes(row, Paddles, clock);
        Does(BoatDoes.Seeks, clock);
        return true;
    }

    bool ComesHome(double clock, Vector2 at)
    {
        if (said.does == BoatDoes.Inside)
        {
            if (!said.Arrived(clock)) return false;
            Stops(clock);
            Does(BoatDoes.Ashore, clock);
            said.evening = LastEvening.In;
            return true;
        }
        return false;
    }
}
