// The things between two players as they are sent and saved (-between-two): asks and tellings as plain numbers, which the network carries without knowing what they are, and a save's line of text. A moment is sent as two numbers, so it stays exact to a few thousandths of a second after days of play. Whatever will not read is left alone.
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

public static class BetweenSaid
{
    public const int Format = 1, AskWide = 14, ThingWide = 25, Head = 5;
    const double Whole = 1024.0;
    const float Never = -1f;

    public struct TellingHead
    {
        public int tells, load, heard;
    }

    static void Put(List<float> to, Vector3 v)
    {
        to.Add(v.x);
        to.Add(v.y);
        to.Add(v.z);
    }

    static void Put(List<float> to, double moment)
    {
        bool never = double.IsInfinity(moment);
        double whole = never ? Never : System.Math.Floor(moment / Whole);
        to.Add((float)whole);
        to.Add(never ? moment > 0 ? 1f : 0f : (float)(moment - whole * Whole));
    }

    static Vector3 Vector(float[] f, ref int i) => new(f[i++], f[i++], f[i++]);

    static double Moment(float[] f, ref int i)
    {
        float whole = f[i++], rest = f[i++];
        return whole < 0f ? rest > 0f ? double.PositiveInfinity : double.NegativeInfinity : whole * Whole + rest;
    }

    static bool Sound(float[] f)
    {
        if (f == null || f.Length < 3 || f[0] != Format) return false;
        foreach (float x in f)
            if (float.IsNaN(x) || float.IsInfinity(x)) return false;
        return true;
    }

    public static float[] Asks(int load, IReadOnlyList<HandAsk> asks)
    {
        var f = new List<float> { Format, load, asks.Count };
        foreach (var a in asks)
        {
            f.AddRange(new float[] { a.number, (int)a.deed, a.thing, a.end, a.hand, a.seen });
            Put(f, a.moment);
            Put(f, a.from);
            Put(f, a.going);
        }
        return f.ToArray();
    }

    public static bool Reads(float[] f, out int load, out List<HandAsk> asks)
    {
        (load, asks) = (0, new List<HandAsk>());
        if (!Sound(f) || f[2] < 0f || f.Length != 3 + (int)f[2] * AskWide) return false;
        load = (int)f[1];
        for (int i = 3; i < f.Length;)
            asks.Add(new HandAsk { number = (int)f[i++], deed = (HandDeed)(int)f[i++], thing = (int)f[i++], end = (int)f[i++], hand = (int)f[i++], seen = (int)f[i++], moment = Moment(f, ref i), from = Vector(f, ref i), going = Vector(f, ref i) });
        return true;
    }

    public static float[] Tells(int tells, int load, IReadOnlyDictionary<int, int> heard, IReadOnlyList<SharedThing> things)
    {
        var f = new List<float> { Format, tells, load, heard.Count, things.Count };
        foreach (var (who, number) in heard)
        {
            f.Add(who);
            f.Add(number);
        }
        foreach (var x in things)
        {
            foreach (var g in x.grips)
            {
                f.AddRange(new float[] { g.who, g.hand, g.turn });
                Put(f, g.since);
            }
            f.Add((x.flies ? 1 : 0) + (x.afloat ? 2 : 0) + (x.stays ? 4 : 0));
            f.Add(x.mark);
            Put(f, x.flies ? x.fromA : x.a);
            Put(f, x.flies ? x.fromB : x.b);
            Put(f, x.going);
            Put(f, x.left);
            Put(f, x.sank);
        }
        return f.ToArray();
    }

    public static bool Reads(float[] f, int me, List<SharedThing> things, int after, out TellingHead head)
    {
        head = default;
        if (!Sound(f) || f.Length < Head || f[3] < 0f || f[4] != things.Count || f.Length != Head + (int)f[3] * 2 + things.Count * ThingWide) return false;
        (head.tells, head.load) = ((int)f[1], (int)f[2]);
        if (head.tells <= after) return false;
        int i = Head;
        for (int n = 0; n < (int)f[3]; n++, i += 2)
            if ((int)f[i] == me) head.heard = (int)f[i + 1];
        foreach (var x in things)
        {
            for (int e = 0; e < 2; e++) x.grips[e] = new ThingGrip { who = (int)f[i++], hand = (int)f[i++], turn = (int)f[i++], since = Moment(f, ref i) };
            int how = (int)f[i++];
            (x.flies, x.afloat, x.stays) = ((how & 1) != 0, (how & 2) != 0, (how & 4) != 0);
            x.mark = f[i++];
            (x.a, x.b, x.going) = (Vector(f, ref i), Vector(f, ref i), Vector(f, ref i));
            (x.fromA, x.fromB) = (x.a, x.b);
            (x.left, x.sank) = (Moment(f, ref i), Moment(f, ref i));
            if (!x.flies) x.left = double.NegativeInfinity;
            (x.landed, x.marched) = (x.flies ? double.PositiveInfinity : double.NegativeInfinity, x.left);
        }
        return true;
    }

    static string Said(float x) => x.ToString("0.###", CultureInfo.InvariantCulture);

    public static string Saves(IReadOnlyList<SharedThing> things)
    {
        var said = new List<string>();
        foreach (var x in things)
        {
            bool atHome = !x.Held && !x.flies && x.stays == x.homeStays && x.a == x.homeA && x.b == x.homeB || x.Sunk;
            if (atHome) continue;
            said.Add(string.Join(" ", x.id.ToString(CultureInfo.InvariantCulture), x.stays ? "1" : "0", Said(x.mark), Said(x.a.x), Said(x.a.y), Said(x.a.z), Said(x.b.x), Said(x.b.y), Said(x.b.z)));
        }
        return said.Count == 0 ? "" : Format + "|" + string.Join("|", said);
    }

    public static void Loads(string text, IReadOnlyList<SharedThing> things, double now)
    {
        var rows = (text ?? "").Split('|');
        if (rows[0] != Format.ToString(CultureInfo.InvariantCulture)) return;
        for (int r = 1; r < rows.Length; r++)
        {
            var w = rows[r].Split(' ');
            var f = new float[w.Length];
            bool reads = w.Length == 9;
            for (int i = 0; i < w.Length; i++) reads &= float.TryParse(w[i], NumberStyles.Float, CultureInfo.InvariantCulture, out f[i]) && !float.IsNaN(f[i]) && !float.IsInfinity(f[i]);
            if (!reads || HandsOnThings.Find(things, (int)f[0]) is not { } x) continue;
            x.mark = f[2];
            var (a, b) = (new Vector3(f[3], f[4], f[5]), new Vector3(f[6], f[7], f[8]));
            if (f[1] == 1f) (x.a, x.b, x.stays) = (a, b, true);
            else
            {
                x.stays = false;
                x.Flies(a, b, Vector3.zero, now);
            }
        }
    }
}
