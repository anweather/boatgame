using System;
using System.Collections.Generic;
using UnityEngine;

// The order in which the open sea is filled (-sea-on-the-way), a sum of the seed and the shores: which ways a raft's crew takes (home to every shore in one hop, and each shore to its three nearest), and along each a line of places from one shore's waters to the other's, one about every OftenEvery metres on home's ways and OtherEvery on the rest, so that as one is passed the next is soon seen; the middle stays free for what lies half way (HalfWay). At each stands one of five orders of things the game has: seals on a rock beside the way; a gate, two rocks to go between or round; a row of rocks that shuts one side; a rock without seals is LeastLarge to MostLarge times theirs, for theirs hardly breaks the water; gulls over a shoal, up the wind and where the fish gather most; a mast, whose hatch somebody has emptied. The way home is not the way out: a crew sets out in the morning and comes home at dusk, so what can be heard, seals or a mast, stands at home's end, and most rocks elsewhere are bare; a row reaches down the wind and to the lee, open to who runs before it, a hook for who beats against it. Now and then the gate is one rock with an arch a raft sails through. By night a fisher lies at anchor with a lamp over a shoal of home's ways, and always at the second place out from home, for that is where a crew comes in the dark (FisherAtNight says when). Nothing lies in a shore's waters or on a ship's lane (free), nor by what another way has already laid. Nothing here is rolled, kept, sent or saved.
public enum LaidThing { Seals, Rock, Gulls, Mast, Arch, Fisher }

public enum LaidOrder { Seals, Gate, Row, Shoal, Mast }

public struct LaidShore
{
    public long key;
    public Vector2 at;
    public float half;
    public bool home;
}

public static class SeaOnTheWay
{
    public const float Hop = 8000f, OftenEvery = 1200f, OtherEvery = 1700f, Clear = 450f, OffTheMiddle = 320f, Apart = 450f, GateHalf = 40f, ArchOff = 34f, ArchOneIn = 5f, FisherOff = 190f, RowFrom = 40f, RowOut = 34f, RowDown = 36f, LeastLarge = 1.5f, MostLarge = 2.6f, RockHalf = 5.8f, Look = 50f;
    public const int Neighbours = 3, RowRocks = 3;
    const int Salt = 5690;

    public readonly struct Laid
    {
        public readonly int number;
        public readonly LaidThing what;
        public readonly LaidOrder order;
        public readonly Vector2 at;
        public readonly float turn, large;
        public readonly bool birds;

        public Laid(int number, LaidThing what, LaidOrder order, Vector2 at, float turn, bool birds, float large)
        {
            this.number = number;
            this.what = what;
            this.order = order;
            this.at = at;
            this.turn = turn;
            this.birds = birds;
            this.large = large;
        }
    }

    public readonly struct Way
    {
        public readonly LaidShore from, to;
        public readonly bool often;
        public readonly float length;

        public Way(LaidShore from, LaidShore to)
        {
            this.from = from;
            this.to = to;
            often = from.home || to.home;
            length = World.Distance(from.at, to.at);
        }
    }

    public sealed class Waters
    {
        public Func<Vector2, float> open;
        public Func<Vector2, bool> free;
        public Func<Vector2, float> fish;
        public Func<Vector2, Vector2> windFrom;
    }

    static readonly LaidOrder[] evening = { LaidOrder.Seals, LaidOrder.Mast, LaidOrder.Gate, LaidOrder.Row };
    static readonly LaidOrder[] others = { LaidOrder.Shoal, LaidOrder.Gate, LaidOrder.Seals, LaidOrder.Row };

    static readonly float[] shifts = { 0f, 300f, -300f, 600f, -600f, 900f, -900f };

    public static List<Way> Ways(IReadOnlyList<LaidShore> shores)
    {
        var ways = new List<Way>();
        var near = new List<(float far, int other)>[shores.Count];
        for (int i = 0; i < shores.Count; i++)
        {
            near[i] = new List<(float, int)>();
            for (int j = 0; j < shores.Count; j++)
                if (i != j && World.Distance(shores[i].at, shores[j].at) - shores[i].half - shores[j].half is var hop && hop <= Hop) near[i].Add((hop, j));
            near[i].Sort((a, b) => a.far != b.far ? a.far.CompareTo(b.far) : shores[a.other].key.CompareTo(shores[b.other].key));
        }
        bool Among(int i, int j) => near[i].FindIndex(n => n.other == j) is >= 0 and < Neighbours;
        for (int i = 0; i < shores.Count; i++)
            foreach (var (_, j) in near[i])
            {
                var (a, b) = (shores[i], shores[j]);
                bool first = a.home || !b.home && a.key < b.key;
                if (first && (a.home || Among(i, j) || Among(j, i))) ways.Add(new Way(a, b));
            }
        ways.Sort((a, b) => a.often != b.often ? (a.often ? -1 : 1) : a.length != b.length ? a.length.CompareTo(b.length) : a.from.key != b.from.key ? a.from.key.CompareTo(b.from.key) : a.to.key.CompareTo(b.to.key));
        return ways;
    }

    public static List<Laid> Lay(int seed, IReadOnlyList<LaidShore> shores, Waters waters)
    {
        var all = new List<Laid>();
        var places = new SeaSquares<Vector2>(Apart);
        var ways = Ways(shores);
        for (int w = 0; w < ways.Count; w++) Along(seed, ways[w], w, waters, places, all);
        return all;
    }

    public static int Places(float open, bool often) => Mathf.Max(2, 1 + Mathf.RoundToInt(open / (often ? OftenEvery : OtherEvery)));

    static void Along(int seed, Way way, int rank, Waters waters, SeaSquares<Vector2> places, List<Laid> all)
    {
        Vector2 a = way.from.at, along = World.Offset(a, way.to.at) / way.length;
        float first = -1f, last = -1f;
        for (float s = 0f; s <= way.length; s += Look)
        {
            if (waters.open(World.Wrap(a + along * s)) < Clear) continue;
            if (first < 0f) first = s;
            last = s;
        }
        if (first < 0f || last - first < Apart) return;
        int many = Places(last - first, way.often);
        float each = (last - first) / (many - 1), middle = way.length * 0.5f;
        for (int k = 0; k < many; k++)
        {
            float s = Mathf.Clamp(first + each * (k + 0.2f * (Seeded.Unit(seed, rank, k, Salt) - 0.5f)), first, last);
            if (Mathf.Abs(s - middle) < OffTheMiddle) s = middle + (s < middle ? -OffTheMiddle : OffTheMiddle);
            if (Free(a, along, s, first, last, waters, places) is not { } at) continue;
            places.Add(at, at);
            bool heard = way.often && k == 0;
            var order = heard ? evening[rank % evening.Length] : others[(k + rank) % others.Length];
            bool arched = !heard && order == LaidOrder.Gate && Seeded.Unit(seed, rank * 64 + k, Salt + 3) * ArchOneIn < 1f;
            Stand(order, heard ? LaidThing.Seals : LaidThing.Rock, arched, way.often && (k == 1 || order == LaidOrder.Shoal), seed, rank * 64 + k, at, along, waters, all);
        }
    }

    static Vector2? Free(Vector2 a, Vector2 along, float s, float first, float last, Waters waters, SeaSquares<Vector2> places)
    {
        foreach (float aside in shifts)
        {
            var there = World.Wrap(a + along * Mathf.Clamp(s + aside, first, last));
            if (waters.open(there) >= Clear && waters.free(there)) return places.Any(there, Apart) ? null : there;
        }
        return null;
    }

    static void Stand(LaidOrder order, LaidThing first, bool arched, bool fished, int seed, int place, Vector2 at, Vector2 along, Waters waters, List<Laid> all)
    {
        float own = Seeded.Unit(seed, place, Salt + 1);
        Vector2 across = new(along.y, -along.x), wind = waters.windFrom(at);
        float over = Vector2.Dot(wind, across);
        if (Mathf.Abs(over) < 0.1f) over = own - 0.5f;
        var windward = across * (over < 0f ? -1f : 1f);
        var up = along * (Vector2.Dot(wind, along) < 0f ? -1f : 1f);
        float square = Mathf.Atan2(along.x, along.y) * Mathf.Rad2Deg;

        void Put(LaidThing what, Vector2 off, float turn, bool birds)
        {
            var there = World.Wrap(at + off);
            if (waters.free(there)) all.Add(new Laid(all.Count + 1, what, order, there, Mathf.Repeat(turn, 360f), birds, what == LaidThing.Rock ? Mathf.Lerp(LeastLarge, MostLarge, Seeded.Unit(seed, place, all.Count, Salt + 2)) : 1f));
        }

        switch (order)
        {
            case LaidOrder.Seals:
                Put(LaidThing.Seals, -windward * (60f + 45f * own), 360f * own, true);
                break;
            case LaidOrder.Mast:
                Put(LaidThing.Mast, windward * (60f + 50f * own), 360f * own, true);
                break;
            case LaidOrder.Gate when arched:
                Put(LaidThing.Arch, -windward * ArchOff, square, true);
                break;
            case LaidOrder.Gate:
                Put(first, -windward * GateHalf, square + 40f * own, true);
                Put(LaidThing.Rock, windward * (GateHalf + 14f * own), square - 30f * own, false);
                break;
            case LaidOrder.Row:
                for (int k = 0; k < RowRocks; k++) Put(k == 0 ? first : LaidThing.Rock, -windward * (RowFrom + RowOut * k) - up * (RowDown * k), square + 50f * own + 37f * k, k == 0);
                break;
            case LaidOrder.Shoal:
                var best = windward * 150f;
                float most = float.NegativeInfinity;
                for (int k = 0; k < 4; k++)
                {
                    var off = windward * (120f + 70f * k) + along * (90f * (own - 0.5f));
                    float fish = waters.fish(World.Wrap(at + off)) - (all.Exists(l => l.what == LaidThing.Gulls && World.Distance(l.at, World.Wrap(at + off)) < Apart) ? 10f : 0f);
                    if (fish > most + 0.02f) (most, best) = (fish, off);
                }
                if (most > -5f) Put(LaidThing.Gulls, best, 0f, true);
                break;
        }
        if (fished) Put(LaidThing.Fisher, windward * FisherOff + along * (60f * (own - 0.5f)), Mathf.Atan2(wind.x, wind.y) * Mathf.Rad2Deg, false);
    }
}
