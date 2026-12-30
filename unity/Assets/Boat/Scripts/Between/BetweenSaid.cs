// The things between two players as they are sent and saved (-between-two): asks and tellings as plain numbers, which the network carries without knowing what they are, and a save's line of text. A moment is sent as two numbers, so it stays exact to a few thousandths of a second after days of play. A loose thing is saved by the world as it always was, never here. Whatever will not read is left alone.
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

public static class BetweenSaid
{
    public const int Format = 2, SavedAs = 1, AskWide = 25, ThingWide = 35, Head = 9, MarkAt = 17, PlaceAt = 25, TurnFrom = 31, Last = 16777215;
    public const float MarkBy = 0.02f, MovedBy = 0.02f, TurnedBy = 0.9999f;
    const double Whole = 1024.0;
    const float Never = -1f;

    public struct TellingHead
    {
        public int tells, load, heard, many, from, to, gone, rows, goneAt, rowsAt;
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

    static Quaternion Turn(float[] f, ref int i) => new(f[i++], f[i++], f[i++], f[i++]);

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
            f.AddRange(new float[] { a.number, (int)a.deed, a.thing, a.end, a.hand, a.seen, a.where, a.slot, a.on, (int)a.place, a.turn.x, a.turn.y, a.turn.z, a.turn.w });
            Put(f, a.moment);
            Put(f, a.from);
            Put(f, a.going);
            Put(f, a.local);
        }
        return f.ToArray();
    }

    public static bool Reads(float[] f, out int load, out List<HandAsk> asks)
    {
        (load, asks) = (0, new List<HandAsk>());
        if (!Sound(f) || f[2] < 0f || f.Length != 3 + (int)f[2] * AskWide) return false;
        load = (int)f[1];
        for (int i = 3; i < f.Length;)
            asks.Add(new HandAsk { number = (int)f[i++], deed = (HandDeed)(int)f[i++], thing = (int)f[i++], end = (int)f[i++], hand = (int)f[i++], seen = (int)f[i++], where = (int)f[i++], slot = (int)f[i++], on = (int)f[i++], place = (ThingPlace)(int)f[i++], turn = Turn(f, ref i), moment = Moment(f, ref i), from = Vector(f, ref i), going = Vector(f, ref i), local = Vector(f, ref i) });
        return true;
    }

    static int Flags(SharedThing x) => (x.flies ? 1 : 0) + (x.afloat ? 2 : 0) + (x.stays ? 4 : 0);

    static Vector3 Lies(SharedThing x, int end) => x.on > 0 ? x.local : x.flies ? end == 0 ? x.fromA : x.fromB : x.End(end);

    static void Put(float[] f, ref int i, Vector3 v) => (f[i++], f[i++], f[i++]) = (v.x, v.y, v.z);

    static void Put(float[] f, ref int i, double moment)
    {
        bool never = double.IsInfinity(moment);
        double whole = never ? Never : System.Math.Floor(moment / Whole);
        (f[i++], f[i++]) = ((float)whole, never ? moment > 0 ? 1f : 0f : (float)(moment - whole * Whole));
    }

    public static void Row(float[] f, SharedThing x)
    {
        int i = 0;
        (f[i++], f[i++]) = (x.id, x.kind.number);
        foreach (var g in x.grips)
        {
            (f[i++], f[i++], f[i++]) = (g.who, g.hand, g.turn);
            Put(f, ref i, g.since);
        }
        (f[i++], f[i++], f[i++], f[i++], f[i++], f[i++]) = (Flags(x), x.by, (int)x.place, x.slot, x.on, x.mark);
        Put(f, ref i, x.left);
        Put(f, ref i, x.sank);
        Put(f, ref i, x.going);
        Put(f, ref i, Lies(x, 0));
        Put(f, ref i, Lies(x, 1));
        (f[i++], f[i++], f[i++], f[i++]) = (x.turn.x, x.turn.y, x.turn.z, x.turn.w);
    }

    static readonly float[] now = new float[ThingWide];

    public static bool Differs(float[] row, SharedThing x)
    {
        lock (now)
        {
            Row(now, x);
            for (int i = 0; i < MarkAt; i++)
                if (row[i] != now[i]) return true;
            if (Mathf.Abs(row[MarkAt] - now[MarkAt]) > MarkBy || row[MarkAt] > 0f != now[MarkAt] > 0f) return true;
            for (int i = MarkAt + 1; i < PlaceAt; i++)
                if (row[i] != now[i]) return true;
            if (x.Held) return false;
            for (int i = PlaceAt; i < TurnFrom; i++)
                if (Mathf.Abs(row[i] - now[i]) > MovedBy) return true;
            float same = 0f;
            for (int i = TurnFrom; i < ThingWide; i++) same += row[i] * now[i];
            return Mathf.Abs(same) < TurnedBy;
        }
    }

    public static float[] Tells(in TellingHead head, IReadOnlyDictionary<int, int> heard, IReadOnlyList<int> gone, IReadOnlyList<SharedThing> says, IReadOnlyDictionary<int, float[]> rows)
    {
        var f = new float[Head + heard.Count * 2 + gone.Count + says.Count * ThingWide];
        int i = 0;
        foreach (float x in new float[] { Format, head.tells, head.load, heard.Count, head.many, head.from, head.to, gone.Count, says.Count }) f[i++] = x;
        foreach (var (who, number) in heard) (f[i++], f[i++]) = (who, number);
        foreach (int id in gone) f[i++] = id;
        foreach (var x in says)
        {
            rows[x.id].CopyTo(f, i);
            i += ThingWide;
        }
        return f;
    }

    public static bool Reads(float[] f, int me, int after, out TellingHead head)
    {
        head = default;
        if (!Sound(f) || f.Length < Head || f[3] < 0f || f[7] < 0f || f[8] < 0f || f.Length != Head + (int)f[3] * 2 + (int)f[7] + (int)f[8] * ThingWide) return false;
        (head.tells, head.load, head.many, head.from, head.to, head.gone, head.rows) = ((int)f[1], (int)f[2], (int)f[4], (int)f[5], (int)f[6], (int)f[7], (int)f[8]);
        if (head.tells <= after) return false;
        head.goneAt = Head + (int)f[3] * 2;
        head.rowsAt = head.goneAt + head.gone;
        for (int i = Head; i < head.goneAt; i += 2)
            if ((int)f[i] == me) head.heard = (int)f[i + 1];
        return true;
    }

    public static bool SaysGone(float[] f, in TellingHead head, int id)
    {
        if (id >= head.from && id <= head.to) return true;
        for (int g = 0; g < head.gone; g++)
            if ((int)f[head.goneAt + g] == id) return true;
        return false;
    }

    public static void Reads(float[] f, int i, SharedThing x)
    {
        i += 2;
        for (int e = 0; e < 2; e++) x.grips[e] = new ThingGrip { who = (int)f[i++], hand = (int)f[i++], turn = (int)f[i++], since = Moment(f, ref i) };
        int how = (int)f[i++];
        (x.flies, x.afloat, x.stays) = ((how & 1) != 0, (how & 2) != 0, (how & 4) != 0);
        (x.by, x.place, x.slot, x.on, x.mark) = ((int)f[i++], (ThingPlace)(int)f[i++], (int)f[i++], (int)f[i++], f[i++]);
        (x.left, x.sank) = (Moment(f, ref i), Moment(f, ref i));
        x.going = Vector(f, ref i);
        var (a, b) = (Vector(f, ref i), Vector(f, ref i));
        if (x.on > 0) x.local = a;
        else (x.a, x.b, x.fromA, x.fromB) = (a, b, a, b);
        x.turn = Turn(f, ref i);
        if (!x.flies) x.left = double.NegativeInfinity;
        (x.landed, x.marched) = (x.flies ? double.PositiveInfinity : double.NegativeInfinity, x.left);
    }

    static string Said(float x) => x.ToString("0.###", CultureInfo.InvariantCulture);

    public static string Saves(IReadOnlyList<SharedThing> things)
    {
        var said = new List<string>();
        foreach (var x in things)
        {
            if (x.kind.rolls) continue;
            bool atHome = !x.Held && !x.flies && x.stays == x.homeStays && x.a == x.homeA && x.b == x.homeB && x.mark == x.kind.fresh || x.Sunk;
            if (atHome) continue;
            said.Add(string.Join(" ", x.id.ToString(CultureInfo.InvariantCulture), x.stays ? "1" : "0", Said(x.mark), Said(x.a.x), Said(x.a.y), Said(x.a.z), Said(x.b.x), Said(x.b.y), Said(x.b.z)));
        }
        return said.Count == 0 ? "" : SavedAs + "|" + string.Join("|", said);
    }

    public static void Loads(string text, IReadOnlyList<SharedThing> things, double now)
    {
        var rows = (text ?? "").Split('|');
        if (rows[0] != SavedAs.ToString(CultureInfo.InvariantCulture)) return;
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
