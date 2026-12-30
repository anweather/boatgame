using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using UnityEngine;

// Where those who sail along on the crew's raft are and what they do there (-somebody-comes; PassengerVoyage decides, every machine shows), as one short text, told to the others when it changes and written in the save. Each of the two: at home, asking by the raft, going aboard, aboard, in the water beside her, coming ashore, or staying with whoever they wanted to see. Of the voyage that is on: what the one aboard does and since when, what they point at, where they sit, where they went from or fell in, where they steer to, and the last lines said, each by its name and to whom. A line said on a voyage is kept with the number of that voyage, so that none is said twice in one and the longest unsaid comes first in the next. A save opened in mid-voyage begins again with nobody in the water and nobody half way up a beach (BeginsAgain).
public enum PassengerIs { Home, Asks, Boards, Aboard, InTheWater, ComesAshore, Stays }

public enum PassengerDoes { Sits, Stands, HoldsOn, Sick, Cold, Sleeps, Points, AtTheRudder, Steers }

public sealed class PassengerOne
{
    public PassengerIs at;
    public double since;
    public int shore, voyages, askedOn = -1, cameOn = -1;
    public float takes;
    public bool steered;

    public bool Along => at is PassengerIs.Boards or PassengerIs.Aboard or PassengerIs.InTheWater;

    public bool OnTheirWay => at is not (PassengerIs.Home or PassengerIs.Stays);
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
    public const int Version = 1, Everybody = -1, Kept = 4;

    public readonly PassengerOne[] all = { new(), new() };
    public readonly List<PassengerSaid> said = new();
    public readonly SortedDictionary<string, int> spoken = new(StringComparer.Ordinal);

    public PassengerDoes does;
    public double doesSince;
    public SeaSightKind sight;
    public Vector2 sightAt, from;
    public float sightHigh, steersFor;
    public Vector2 seat;
    public bool holdsHer;
    public int voyage, next;

    public static int OwnShore(int who) => who == PassengerWords.Keo ? PassengerShores.Near : PassengerShores.Home;

    public static int KinShore(int who) => 1 - OwnShore(who);

    public int Toward(int who) => 1 - all[who].shore;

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
                PassengerIs.Asks or PassengerIs.Boards => Rests(i),
                PassengerIs.ComesAshore => Rests(i),
                _ => one.at,
            };
            one.since = world;
        }
        (does, doesSince, holdsHer) = (PassengerDoes.Sits, world, false);
    }

    public PassengerIs Rests(int who) => all[who].shore == OwnShore(who) ? PassengerIs.Home : PassengerIs.Stays;

    static string N(double x) => x.ToString("0.###", CultureInfo.InvariantCulture);

    public string Text(bool whole = true)
    {
        var sb = new StringBuilder(Head).Append(' ').Append(Version).Append('\n');
        for (int i = 0; i < all.Length; i++)
        {
            var o = all[i];
            sb.Append("one ").Append(i).Append(' ').Append((int)o.at).Append(' ').Append(N(o.since)).Append(' ').Append(o.shore).Append(' ').Append(o.voyages).Append(' ').Append(o.askedOn).Append(' ').Append(o.cameOn).Append(' ').Append(N(o.takes)).Append(' ').Append(o.steered ? 1 : 0).Append('\n');
        }
        sb.Append("voyage ").Append(voyage).Append(' ').Append((int)does).Append(' ').Append(N(doesSince)).Append(' ').Append(N(seat.x)).Append(' ').Append(N(seat.y)).Append(' ').Append(N(steersFor)).Append(' ').Append(holdsHer ? 1 : 0).Append(' ').Append(N(from.x)).Append(' ').Append(N(from.y)).Append('\n');
        sb.Append("sight ").Append((int)sight).Append(' ').Append(N(sightAt.x)).Append(' ').Append(N(sightAt.y)).Append(' ').Append(N(sightHigh)).Append('\n');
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
            case "one" when w.Length == 10:
                var o = all[Among(w[1], all.Length)];
                (o.at, o.since, o.shore, o.voyages) = ((PassengerIs)Among(w[2], 7), D(w[3]), Among(w[4], 2), I(w[5]));
                (o.askedOn, o.cameOn, o.takes, o.steered) = (I(w[6]), I(w[7]), F(w[8]), w[9] == "1");
                return true;
            case "voyage" when w.Length == 10:
                (voyage, does, doesSince) = (I(w[1]), (PassengerDoes)Among(w[2], 9), D(w[3]));
                (seat, steersFor, holdsHer, from) = (new Vector2(F(w[4]), F(w[5])), F(w[6]), w[7] == "1", new Vector2(F(w[8]), F(w[9])));
                return true;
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
            default: return false;
        }
    }

    int I(string s)
    {
        if (int.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out int n)) return n;
        broken = true;
        return 0;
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
