using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using UnityEngine;

// Where those who sail along on the crew's raft are and what they do there (-somebody-comes; PassengerVoyage decides, every machine shows), as one short text, told to the others when it changes and written in the save. Each of the four: at home, asking by the raft, going aboard, aboard, in the water beside her, coming ashore, staying with whoever they wanted to see, or, on a shore told of, doing what they came for and then waiting by her; met by their own when they are home again, or on the way back to their day, when nobody lifted a hand, while another may already be asking. Of each besides: whether they have promised to be on the dock at first light, the hand that said yes to it, whether they were once left on a shore, and the day the village's canoe takes them home. The canoes that are out (PassengerCanoe). Of the voyage that is on: what the one aboard does and since when, what they point at, where they sit, which place aboard they last left for another and when, whether they have walked to the rail or back and since when, which boat it is, the shore somebody wants to see and why (PassengerWants), who is hauling them in, where they went from or fell in, the way they go between her and the land and the one from where they wait to where they do what they came for (ShoreWay), where they steer to, and the last lines said, each by its name and to whom, and whether the weaver has something with them from the shore and what they have brought home before, by its want and the day. A line said on a voyage is kept with the number of that voyage, so that none is said twice in one and the longest unsaid comes first in the next. A save opened in mid-voyage begins again with nobody in the water and nobody half way up a beach (BeginsAgain).
public enum PassengerIs { Home, Asks, Boards, Aboard, InTheWater, ComesAshore, Stays, Looks, WaitsByHer, GoesHome, IsMet, ByCanoe }

public enum PassengerDoes { Sits, Stands, HoldsOn, Sick, Cold, Sleeps, Points, AtTheRudder, Steers, LooksAlong, Trails, Sings, Naps }

public sealed class PassengerOne
{
    public PassengerIs at;
    public double since;
    public int shore, voyages, askedOn = -1, cameOn = -1, promised = -1, canoeOn = -1;
    public float takes;
    public bool steered, agreed, left, met;

    public bool Bundle => promised >= 0 && promised == askedOn && at is PassengerIs.Asks or PassengerIs.Boards;

    public bool Along => at is PassengerIs.Boards or PassengerIs.Aboard or PassengerIs.InTheWater;

    public bool OnTheirWay => at is not (PassengerIs.Home or PassengerIs.Stays or PassengerIs.GoesHome or PassengerIs.ByCanoe);
}

public struct PassengerSaid
{
    public int number, to;
    public string line;
    public double at;
}

public sealed class PassengerTold
{
    public const string Head = "along";
    public const int Version = 4, Everybody = -1, Kept = 4, Nobody = -1;

    public readonly PassengerOne[] all = { new(), new(), new(), new() };
    public readonly List<PassengerSaid> said = new();
    public readonly SortedDictionary<string, int> spoken = new(StringComparer.Ordinal);

    public PassengerDoes does;
    public double doesSince;
    public SeaSightKind sight;
    public Vector2 sightAt, from;
    public float sightHigh, steersFor;
    public bool atTheMast, atTheRail;
    public double walkedAt;
    public Vector2 seat, leftAt;
    public double leftSince = Never;
    public const double Never = -1e9;
    public bool holdsHer;
    public int voyage, next, hauledBy = Nobody;
    public double hauledSince;
    public Vector2 hauledTo, goalAt;
    public long goal;
    public float goalHalf;
    public string want = None, boat = "";
    public bool railed;
    public ShoreWay way, on;
    public bool brings;
    public readonly PassengerCanoe[] canoes = new PassengerCanoe[PassengerShores.Told];
    public readonly List<(string want, int day)> brought = new();
    public const int BroughtKept = 8;

    public string Brought
    {
        get
        {
            var sb = new StringBuilder();
            foreach (var (what, day) in brought) sb.Append(' ').Append(what).Append('@').Append(day);
            return sb.ToString();
        }
    }

    public void BringsHome(int day)
    {
        if (brings && Want is { good: null } or { good: PassengerWants.Flax }) brought.Add((want, day));
        if (brought.Count > BroughtKept) brought.RemoveAt(0);
        brings = false;
    }

    const string None = "-";

    public static int OwnShore(int who) => who == PassengerWords.Keo ? PassengerShores.Near : PassengerShores.Home;

    public static bool GoesToAShore(int who) => who is PassengerWords.Weaver or PassengerWords.Wright;

    public int OnAShore => Along >= 0 && GoesToAShore(Along) ? Along : all[PassengerWords.Wright].shore == PassengerShores.Told ? PassengerWords.Wright : PassengerWords.Weaver;

    public static int KinShore(int who) => GoesToAShore(who) ? PassengerShores.Told : 1 - OwnShore(who);

    public int Toward(int who) => all[who].shore == OwnShore(who) ? KinShore(who) : OwnShore(who);

    public PassengerWant Want => PassengerWants.Named(want);

    public int Along
    {
        get
        {
            for (int i = 0; i < all.Length; i++)
                if (all[i].Along) return i;
            return -1;
        }
    }

    public int OnTheirWay
    {
        get
        {
            for (int i = 0; i < all.Length; i++)
                if (all[i].OnTheirWay) return i;
            return -1;
        }
    }

    public PassengerCanoe CanoeOf(int who)
    {
        foreach (var c in canoes)
            if (c != null && c.rider == who) return c;
        return null;
    }

    public bool AwayFromHome(int who) => all[who].at != PassengerIs.Home;

    public void Says(PassengerLine line, int to, double at)
    {
        said.Add(new PassengerSaid { number = ++next, to = to, line = line.name, at = at });
        if (said.Count > Kept) said.RemoveAt(0);
        spoken[line.name] = voyage;
    }

    public void BeginsAgain(double world)
    {
        said.Clear();
        for (int i = 0; i < all.Length; i++)
        {
            var one = all[i];
            one.at = one.at switch
            {
                PassengerIs.InTheWater => PassengerIs.Aboard,
                PassengerIs.ByCanoe => PassengerIs.Home,
                PassengerIs.Asks or PassengerIs.Boards => Rests(i),
                PassengerIs.ComesAshore or PassengerIs.Looks or PassengerIs.GoesHome or PassengerIs.IsMet => Rests(i),
                _ => one.at,
            };
            if (one.at == PassengerIs.Home) one.shore = OwnShore(i);
            one.since = world;
            one.takes = 0f;
        }
        System.Array.Clear(canoes, 0, canoes.Length);
        (does, doesSince, holdsHer, hauledBy, atTheRail, walkedAt) = (PassengerDoes.Sits, world, false, Nobody, false, 0.0);
        leftSince = Never;
    }

    public PassengerIs Rests(int who) => all[who].shore == OwnShore(who) ? PassengerIs.Home : all[who].shore == PassengerShores.Told ? PassengerIs.WaitsByHer : PassengerIs.Stays;

    static string N(double x) => x.ToString("0.###", CultureInfo.InvariantCulture);

    public string Text(bool whole = true)
    {
        var sb = new StringBuilder(Head).Append(' ').Append(Version).Append('\n');
        for (int i = 0; i < all.Length; i++)
        {
            var o = all[i];
            sb.Append("one ").Append(i).Append(' ').Append((int)o.at).Append(' ').Append(N(o.since)).Append(' ').Append(o.shore).Append(' ').Append(o.voyages).Append(' ').Append(o.askedOn).Append(' ').Append(o.cameOn).Append(' ').Append(N(o.takes)).Append(' ').Append(o.steered ? 1 : 0).Append(' ').Append(o.promised).Append(' ').Append(o.agreed ? 1 : 0).Append(' ').Append(o.left ? 1 : 0).Append(' ').Append(o.met ? 1 : 0).Append(' ').Append(o.canoeOn).Append('\n');
        }
        sb.Append("voyage ").Append(voyage).Append(' ').Append((int)does).Append(' ').Append(N(doesSince)).Append(' ').Append(N(seat.x)).Append(' ').Append(N(seat.y)).Append(' ').Append(N(steersFor)).Append(' ').Append(holdsHer ? 1 : 0).Append(' ').Append(N(from.x)).Append(' ').Append(N(from.y)).Append('\n');
        sb.Append("sight ").Append((int)sight).Append(' ').Append(N(sightAt.x)).Append(' ').Append(N(sightAt.y)).Append(' ').Append(N(sightHigh)).Append('\n');
        sb.Append("goal ").Append(goal.ToString(CultureInfo.InvariantCulture)).Append(' ').Append(N(goalAt.x)).Append(' ').Append(N(goalAt.y)).Append(' ').Append(N(goalHalf)).Append(' ').Append(want).Append('\n');
        way?.Write(sb, "way");
        on?.Write(sb, "on");
        if (hauledBy != Nobody) sb.Append("hauled ").Append(hauledBy).Append(' ').Append(N(hauledSince)).Append(' ').Append(N(hauledTo.x)).Append(' ').Append(N(hauledTo.y)).Append('\n');
        if (atTheMast) sb.Append("mast\n");
        if (leftSince > Never) sb.Append("moved ").Append(N(leftAt.x)).Append(' ').Append(N(leftAt.y)).Append(' ').Append(N(leftSince)).Append('\n');
        if (walkedAt > 0.0) sb.Append("rail ").Append(atTheRail ? 1 : 0).Append(' ').Append(N(walkedAt)).Append('\n');
        if (brings) sb.Append("brings\n");
        foreach (var c in canoes) c?.Write(sb);
        foreach (var (what, day) in brought) sb.Append("brought ").Append(what).Append(' ').Append(day).Append('\n');
        if (boat.Length > 0) sb.Append("boat ").Append(railed ? 1 : 0).Append(' ').Append(boat).Append('\n');
        foreach (var s in said) sb.Append("said ").Append(s.number).Append(' ').Append(s.line).Append(' ').Append(s.to).Append(' ').Append(N(s.at)).Append('\n');
        if (whole)
            foreach (var s in spoken) sb.Append("spoken ").Append(s.Key).Append(' ').Append(s.Value).Append('\n');
        return sb.ToString();
    }

    public static PassengerTold Fresh()
    {
        var t = new PassengerTold();
        for (int i = 0; i < t.all.Length; i++) t.all[i].shore = OwnShore(i);
        return t;
    }

    public static bool TryRead(string text, out PassengerTold told)
    {
        told = Fresh();
        if (string.IsNullOrEmpty(text) || told.Reads(text.Split('\n'))) return true;
        told = Fresh();
        return false;
    }

    bool broken;

    bool Reads(string[] lines)
    {
        var head = lines[0].Split(' ');
        if (head.Length != 2 || head[0] != Head || I(head[1]) > Version) return false;
        for (int k = 1; k < lines.Length; k++)
            if (lines[k].Length > 0 && !ReadsOne(lines[k].Split(' '))) return false;
        return !broken;
    }

    bool ReadsOne(string[] w)
    {
        switch (w[0])
        {
            case "one" when w.Length is 10 or 13 or 14 or 15:
                var o = all[Among(w[1], all.Length)];
                (o.at, o.since, o.shore, o.voyages) = ((PassengerIs)Among(w[2], 12), D(w[3]), Among(w[4], PassengerShores.Many), I(w[5]));
                (o.askedOn, o.cameOn, o.takes, o.steered) = (I(w[6]), I(w[7]), F(w[8]), w[9] == "1");
                if (w.Length >= 13) (o.promised, o.agreed, o.left) = (I(w[10]), w[11] == "1", w[12] == "1");
                o.met = w.Length >= 14 && w[13] == "1";
                o.canoeOn = w.Length == 15 ? I(w[14]) : -1;
                return true;
            case "brings" when w.Length == 1:
                brings = true;
                return true;
            case "brought" when w.Length == 3:
                if (PassengerWants.Named(w[1]) != null) brought.Add((w[1], I(w[2])));
                return true;
            case "canoe":
                if (PassengerCanoe.Read(w, I, D) is not { } canoe) return false;
                canoes[canoe.shore] = canoe;
                return true;
            case "goal" when w.Length == 6:
                (goal, goalAt, goalHalf, want) = (L(w[1]), new Vector2(F(w[2]), F(w[3])), F(w[4]), PassengerWants.Named(w[5]) != null ? w[5] : None);
                return true;
            case "way":
                return (way = ShoreWay.Read(w, F)) != null;
            case "on":
                return (on = ShoreWay.Read(w, F)) != null;
            case "sight" when w.Length == 5:
                (sight, sightAt, sightHigh) = ((SeaSightKind)Among(w[1], SeaSight.Kinds), new Vector2(F(w[2]), F(w[3])), F(w[4]));
                return true;
            case "said" when w.Length == 5:
                if (PassengerWords.Named(w[2]) == null) return true;
                said.Add(new PassengerSaid { number = I(w[1]), line = w[2], to = I(w[3]), at = D(w[4]) });
                next = Mathf.Max(next, I(w[1]));
                return true;
            case "spoken" when w.Length == 3:
                spoken[w[1]] = I(w[2]);
                return true;
            default: return ReadsAboard(w);
        }
    }

    bool ReadsAboard(string[] w)
    {
        switch (w[0])
        {
            case "mast" when w.Length == 1:
                atTheMast = true;
                return true;
            case "moved" when w.Length == 4:
                (leftAt, leftSince) = (new Vector2(F(w[1]), F(w[2])), D(w[3]));
                return true;
            case "rail" when w.Length == 3:
                (atTheRail, walkedAt) = (w[1] == "1", D(w[2]));
                return true;
            case "hauled" when w.Length == 5:
                (hauledBy, hauledSince, hauledTo) = (I(w[1]), D(w[2]), new Vector2(F(w[3]), F(w[4])));
                return true;
            case "boat" when w.Length > 2:
                (railed, boat) = (w[1] == "1", w[2]);
                for (int k = 3; k < w.Length; k++) boat += " " + w[k];
                return true;
            case "voyage" when w.Length == 10:
                (voyage, does, doesSince) = (I(w[1]), (PassengerDoes)Among(w[2], 13), D(w[3]));
                (seat, steersFor, holdsHer, from) = (new Vector2(F(w[4]), F(w[5])), F(w[6]), w[7] == "1", new Vector2(F(w[8]), F(w[9])));
                return true;
            default: return false;
        }
    }

    int I(string s)
    {
        if (int.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out int n)) return n;
        broken = true;
        return 0;
    }

    long L(string s)
    {
        int from = s.Length > 0 && s[0] == '-' ? 1 : 0;
        broken |= s.Length == from || s.Length > from + 18;
        long n = 0L;
        for (int k = from; k < s.Length && !broken; k++)
        {
            broken |= s[k] < '0' || s[k] > '9';
            n = n * 10L + (s[k] - '0');
        }
        return broken ? 0L : from == 1 ? -n : n;
    }

    float F(string s) => (float)D(s);

    double D(string s)
    {
        if (double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out double d) && d > -1e15 && d < 1e15) return d;
        broken = true;
        return 0.0;
    }

    int Among(string s, int many)
    {
        int n = I(s);
        if (n >= 0 && n < many) return n;
        broken = true;
        return 0;
    }
}
