using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using UnityEngine;

// What somebody has told the crew of shores it has not walked, and what lies half way to them (Tales, HalfWay), kept by the machine that keeps the world, sent whole to every other whenever it changes and written in the save as this same text, so that a friend, one who joins later and a loaded game all have the same words and the same thing in the same place. One telling a shore: From gives it, and Hears puts a new one in its place once the shore it told of has been walked. The things met stay where they lay with how far the crew has come with each: met, then opened, dived to or taken in tow, then done with. A newer version is refused, and a broken text gives an empty book and says so.
public sealed class ShoreTold
{
    public int number;
    public long from, to;
    public Vector2 at, toward;
    public string biome, sign;
    public bool lived, waits;
    public int thing = -1;
}

public sealed class ThingMet
{
    public const int Lies = 0, Met = 1, Used = 2, Done = 3;

    public int thing, stage, laid;
    public bool bare, arch, fisher, birds = true;
    public float large = 1f;
    public long from, to;
    public Vector2 at;
    public float turn;
    public string boat = "";
}

public sealed class ShoreAsked
{
    public const int Open = 0, Been = 1, Answered = 2;

    public int number, stage;
    public long to;
    public string wonder;
}

public sealed class KnownShores
{
    public const int Version = 2, WithNoQuestion = 1;
    public const string Head = "shores", None = "-";

    public enum ReadAs { Read, Empty, Newer, WillNotRead }

    readonly SortedDictionary<long, ShoreTold> told = new();
    readonly SortedDictionary<int, ThingMet> things = new();
    readonly SortedDictionary<int, ShoreAsked> asked = new();
    int next;

    public int Overheard { get; set; } = -1;

    public int Changes { get; private set; }

    public IEnumerable<ShoreTold> Told => told.Values;

    public IEnumerable<ThingMet> Things => things.Values;

    public ShoreTold From(long shore) => told.TryGetValue(shore, out var t) ? t : null;

    public static long OtherOf(long shore) => ~shore;

    public ShoreTold Other(long shore) => From(OtherOf(shore));

    public IEnumerable<ShoreAsked> Asked => asked.Values;

    public ShoreAsked AskedOf(int number) => asked.TryGetValue(number, out var a) ? a : null;

    public void Asks(ShoreTold t, string wonder)
    {
        if (wonder == null || asked.ContainsKey(t.number)) return;
        asked[t.number] = new ShoreAsked { number = t.number, to = t.to, wonder = wonder };
        Changes++;
    }

    public void Been(ICollection<long> walked)
    {
        foreach (var a in asked.Values)
        {
            if (a.stage != ShoreAsked.Open || !walked.Contains(a.to)) continue;
            a.stage = ShoreAsked.Been;
            Changes++;
        }
    }

    public void NoLongerTellsOf(long shore, ICollection<long> walked)
    {
        if (Other(shore) is not { } other || !walked.Contains(other.to)) return;
        if (other.thing >= 0 && things.TryGetValue(other.thing, out var unmet) && unmet.stage == ThingMet.Lies) things.Remove(other.thing);
        told.Remove(other.from);
        Changes++;
    }

    public ShoreAsked ToAnswer()
    {
        foreach (var a in asked.Values)
            if (a.stage == ShoreAsked.Been) return a;
        return null;
    }

    public void Answers(int number)
    {
        if (AskedOf(number) is not { stage: ShoreAsked.Been } a) return;
        a.stage = ShoreAsked.Answered;
        Changes++;
    }

    public ShoreTold Numbered(int number)
    {
        foreach (var t in told.Values)
            if (t.number == number) return t;
        return null;
    }

    public ThingMet Thing(int thing) => things.TryGetValue(thing, out var t) ? t : null;

    public ShoreTold Hears(ShoreTold t)
    {
        if (told.TryGetValue(t.from, out var was) && was.to != t.to && was.thing >= 0 && things.TryGetValue(was.thing, out var unmet) && unmet.stage == ThingMet.Lies) things.Remove(was.thing);
        t.number = was != null && was.to == t.to ? was.number : ++next;
        told[t.from] = t;
        Changes++;
        return t;
    }

    public ThingMet Lays(ShoreTold t, int thing, Vector2 at, float turn)
    {
        t.thing = thing;
        Changes++;
        return things[thing] = new ThingMet { thing = thing, from = t.from, to = t.to, at = at, turn = turn };
    }

    public bool Comes(ThingMet m, int stage)
    {
        if (stage <= m.stage) return false;
        m.stage = stage;
        Changes++;
        return true;
    }

    public void Changed() => Changes++;

    public const float TowedWithin = 60f;

    public static bool TowedOutOfSight(ThingMet m, Vector2 boat) => m.stage < ThingMet.Done && m.boat.Length > 0 && World.Distance(m.at, boat) > TowedWithin;

    public HashSet<string> Given()
    {
        var all = new HashSet<string>();
        foreach (var t in things.Values) all.Add(HalfWay.Things[t.thing]);
        return all;
    }

    static string N(double n) => n.ToString("0.##", CultureInfo.InvariantCulture);

    public string Text()
    {
        var sb = new StringBuilder(Head).Append(' ').Append(asked.Count > 0 ? Version : WithNoQuestion).Append('\n');
        if (Overheard >= 0) sb.Append("overheard ").Append(Overheard).Append('\n');
        foreach (var t in told.Values)
            sb.Append("told ").Append(t.number).Append(' ').Append(t.from).Append(' ').Append(t.to).Append(' ').Append(N(t.at.x)).Append(' ').Append(N(t.at.y)).Append(' ').Append(N(t.toward.x)).Append(' ').Append(N(t.toward.y))
                .Append(' ').Append(t.thing).Append(' ').Append(t.lived ? 1 : 0).Append(' ').Append(t.waits ? 1 : 0).Append(' ').Append(string.IsNullOrEmpty(t.biome) ? None : t.biome).Append(' ').Append(t.sign).Append('\n');
        foreach (var m in things.Values)
            sb.Append("thing ").Append(m.thing).Append(' ').Append(m.stage).Append(' ').Append(m.from).Append(' ').Append(m.to).Append(' ').Append(N(m.at.x)).Append(' ').Append(N(m.at.y)).Append(' ').Append(N(m.turn)).Append(' ').Append(m.boat).Append('\n');
        foreach (var a in asked.Values) sb.Append("asked ").Append(a.number).Append(' ').Append(a.stage).Append(' ').Append(a.to).Append(' ').Append(a.wonder).Append('\n');
        return sb.ToString();
    }

    void Clear()
    {
        told.Clear();
        things.Clear();
        asked.Clear();
        next = 0;
        Overheard = -1;
        Changes++;
    }

    public ReadAs Take(string text)
    {
        Clear();
        if (string.IsNullOrEmpty(text)) return ReadAs.Empty;
        static int I(string s) => int.Parse(s, CultureInfo.InvariantCulture);
        static long L(string s) => long.Parse(s, CultureInfo.InvariantCulture);
        static float F(string s)
        {
            float f = float.Parse(s, CultureInfo.InvariantCulture);
            return float.IsNaN(f) || float.IsInfinity(f) ? throw new FormatException(s) : f;
        }
        try
        {
            var lines = text.Split('\n');
            var head = lines[0].Split(' ');
            if (head.Length != 2 || head[0] != Head) return ReadAs.WillNotRead;
            if (I(head[1]) > Version) return ReadAs.Newer;
            for (int k = 1; k < lines.Length; k++)
            {
                if (lines[k].Length == 0) continue;
                var w = lines[k].Split(' ');
                switch (w[0])
                {
                    case "overheard": Overheard = I(w[1]); break;
                    case "told":
                        var t = new ShoreTold { number = I(w[1]), from = L(w[2]), to = L(w[3]), at = new Vector2(F(w[4]), F(w[5])), toward = new Vector2(F(w[6]), F(w[7])), thing = I(w[8]), lived = w[9] == "1", waits = w[10] == "1", biome = w[11] == None ? "" : w[11], sign = string.Join(" ", w, 12, w.Length - 12) };
                        told[t.from] = t;
                        next = Math.Max(next, t.number);
                        break;
                    case "thing":
                        var m = new ThingMet { thing = I(w[1]), stage = I(w[2]), from = L(w[3]), to = L(w[4]), at = new Vector2(F(w[5]), F(w[6])), turn = F(w[7]), boat = string.Join(" ", w, 8, w.Length - 8) };
                        if (m.thing < 0 || m.thing >= HalfWay.Things.Length) throw new FormatException(lines[k]);
                        things[m.thing] = m;
                        break;
                    case "asked":
                        var a = new ShoreAsked { number = I(w[1]), stage = I(w[2]), to = L(w[3]), wonder = string.Join(" ", w, 4, w.Length - 4) };
                        asked[a.number] = a;
                        next = Math.Max(next, a.number);
                        break;
                    default: throw new FormatException(w[0]);
                }
            }
        }
        catch (Exception)
        {
            Clear();
            return ReadAs.WillNotRead;
        }
        return ReadAs.Read;
    }
}
