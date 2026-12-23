using System;
using System.Collections.Generic;
using UnityEngine;

// A town's hands (TownHands) written into its kept file and read again (TownKept): each list with its count, every place to the centimetre, every word once.
public static class TownHandsKept
{
    static int Hundredths(float v) => Mathf.RoundToInt(v * 100f);

    sealed class Writing
    {
        readonly TownPacked to;
        readonly Dictionary<string, int> words = new();

        public Writing(TownPacked to) => this.to = to;

        public void Say(int v) => to.Say(v);

        public void Say(float v) => to.Say(Hundredths(v));

        public void Say(bool v) => to.Say(v ? 1 : 0);

        public void Say(Vector3 v)
        {
            Say(v.x);
            Say(v.y);
            Say(v.z);
        }

        public void Say(string s)
        {
            s ??= "";
            if (words.TryGetValue(s, out int at))
            {
                to.Say(at);
                return;
            }
            to.Say(words.Count);
            words[s] = words.Count;
            to.Say(s.Length);
            foreach (char c in s) to.Say(c);
        }
    }

    sealed class Reading
    {
        readonly TownPacked.Read from;
        readonly List<string> words = new();

        public Reading(TownPacked.Read from) => this.from = from;

        public int Int() => from.Int();

        public float Float() => from.Int() * 0.01f;

        public bool Bool() => from.Int() == 1;

        public Vector3 V() => new(Float(), Float(), Float());

        public string Word()
        {
            int at = from.Int();
            if (at < words.Count) return words[at];
            var s = new char[from.Int()];
            for (int i = 0; i < s.Length; i++) s[i] = (char)from.Int();
            words.Add(new string(s));
            return words[^1];
        }

        public string Why() => Word() is { Length: > 0 } s ? s : null;
    }

    static void Each<T>(Writing w, List<T> all, Action<T> say)
    {
        w.Say(all.Count);
        foreach (var x in all) say(x);
    }

    static void Each<T>(Reading r, List<T> into, Func<T> read)
    {
        int n = r.Int();
        into.Capacity = n;
        for (int i = 0; i < n; i++) into.Add(read());
    }

    public static void Write(TownPacked to, TownHands h)
    {
        var w = new Writing(to);
        w.Say(h.doorways);
        Each(w, h.ladders, l =>
        {
            w.Say(l.who);
            foreach (var v in new[] { l.foot, l.head, l.faces, l.before, l.past }) w.Say(v);
            w.Say(l.wide);
            w.Say(l.water);
            w.Say(l.stopped);
        });
        Each(w, h.doors, d =>
        {
            w.Say(d.who);
            w.Say(d.by);
            w.Say((int)d.kind);
            w.Say(d.hinge);
            foreach (float v in new[] { d.wide, d.high, d.near, d.far, d.shut, d.turns }) w.Say(v);
            w.Say(d.doorway);
            w.Say(d.stopped);
        });
        Each(w, h.seats, s =>
        {
            w.Say(s.who);
            w.Say(s.piece);
            w.Say(s.at);
            w.Say(s.facing);
            w.Say((int)s.pose);
            w.Say(s.takes);
            w.Say(s.stopped);
        });
        Each(w, h.sounds, s =>
        {
            w.Say(s.who);
            w.Say(s.what);
            w.Say((int)s.means);
            w.Say(s.at);
            w.Say(s.size);
            w.Say(s.stopped);
        });
        Each(w, h.goods, g =>
        {
            w.Say(g.who);
            w.Say(g.good);
            w.Say(g.at);
            w.Say(g.size);
            w.Say(g.turn);
            w.Say(g.lit);
            w.Say(g.sold);
            w.Say(g.stopped);
        });
    }

    public static TownHands Read(TownPacked.Read from)
    {
        var r = new Reading(from);
        var h = new TownHands { doorways = r.Int() };
        Each(r, h.ladders, () => new TownLadder { who = r.Word(), foot = r.V(), head = r.V(), faces = r.V(), before = r.V(), past = r.V(), wide = r.Float(), water = r.Bool(), stopped = r.Why() });
        Each(r, h.doors, () => new TownDoor { who = r.Word(), by = r.Word(), kind = (TownDoorKind)r.Int(), hinge = r.V(), wide = r.Float(), high = r.Float(), near = r.Float(), far = r.Float(), shut = r.Float(), turns = r.Float(), doorway = r.Int(), stopped = r.Why() });
        Each(r, h.seats, () => new TownSeat { who = r.Word(), piece = r.Word(), at = r.V(), facing = r.Float(), pose = (RestPose)r.Int(), takes = r.Int(), stopped = r.Why() });
        Each(r, h.sounds, () => new TownSounder { who = r.Word(), what = r.Word(), means = (TownMeans)r.Int(), at = r.V(), size = r.V(), stopped = r.Why() });
        Each(r, h.goods, () => new TownGood { who = r.Word(), good = r.Word(), at = r.V(), size = r.V(), turn = r.Float(), lit = r.Bool(), sold = r.Bool(), stopped = r.Why() });
        return h;
    }
}
