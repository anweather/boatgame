using System;
using System.Collections.Generic;
using UnityEngine;

// What each of the village's people does at what they have made in their new home (#1631, 206; NewHomeLife), a row a place: who, at which thing, in which of the day's four stretches of work (a bit each: early, late in the morning, after the noon, late), where in the thing's own frame, the way they face from its front, how they sit or stand, and what they may be seen doing. The first row that fits is theirs. Beside it who lights which home's lamp (Lighter) and the one at the landing, and where the maker of a thing stands while it is being made.
public static class NewHomePosts
{
    public sealed class Row
    {
        public LifeKind kind;
        public int who, blocks;
        public float x, z, turn, up, seat, steady;
        public Posture posture;
        public string[] acts;
        public bool stool;
    }

    public struct Spot
    {
        public string place;
        public Vector2 at;
        public float turn, up, seat, steady;
        public Posture posture;
        public string[] acts;
        public bool stool;
    }

    public const int LightsTheWay = HomeCast.Moralik;
    const int Early = 1, Late = 2, Noon = 4, Last = 8, Mornings = Early | Late, Days = Early | Late | Noon, All4 = 15;

    static readonly int[] lighters = { HomeCast.Kas, HomeCast.Nek, HomeCast.Famer, HomeCast.Sano, HomeCast.Niloth, HomeCast.Loth, -1, HomeCast.Zer, HomeCast.Viri };

    public static int Lighter(int hut) => lighters[hut];

    static Row R(LifeKind kind, int who, int blocks, float x, float z, float turn, Posture posture, float steady, params string[] acts) => new() { kind = kind, who = who, blocks = blocks, x = x, z = z, turn = turn, posture = posture, steady = steady, acts = acts, seat = PersonActing.SeatHigh };

    static Row Seat(LifeKind kind, int who, int blocks, float x, float z, float turn, float high, float steady, params string[] acts)
    {
        var r = R(kind, who, blocks, x, z, turn, Posture.Seat, steady, acts);
        r.seat = high;
        return r;
    }

    public static readonly Row[] All = Rows();

    static Row[] Rows()
    {
        const Posture St = Posture.Stand, Fl = Posture.Floor, Kn = Posture.KneesUp, Sq = Posture.Squat, Ow = Posture.Own;
        var swings = Seat(LifeKind.Swing, HomeCast.Pogok, Late | Last, 0f, 0f, 0f, NewLifeThings.SwingSeat, 1f, "on a swing");
        swings.up = NewLifeThings.SwingSeat - PersonActing.SeatHigh;
        swings.seat = PersonActing.SeatHigh;
        var famer = R(LifeKind.NetFrame, HomeCast.Famer, All4, -0.5f, 0.95f, 180f, Ow, 0.9f, "mending a net");
        famer.stool = true;
        famer.seat = 0.36f;
        return new[]
        {
            R(LifeKind.Garden, HomeCast.Nel, Early | Noon, -1.4f, 2.95f, 180f, Sq, 0.8f, "digging", "hands on the knees"),
            R(LifeKind.Garden, HomeCast.Nel, Late | Last, 1.6f, -2.95f, 0f, Sq, 0.8f, "digging", "rubbing the hands"),
            R(LifeKind.Garden, HomeCast.Kas, Early, 1.9f, 2.95f, 180f, Sq, 0.7f, "digging", "hands on the knees"),
            R(LifeKind.YoungPalms, HomeCast.Kas, Late, 0f, 0f, 0f, Sq, 0.7f, "digging", "hands on the knees"),
            R(LifeKind.YoungPalms, HomeCast.Kas, Noon, 1f, 0f, 0f, St, 0.5f, "shading the eyes", "hands on the hips"),
            R(LifeKind.Gourds, HomeCast.Vikir, Early | Noon, -0.6f, 1.75f, 180f, Sq, 0.8f, "filling a gourd", "hands on the knees"),
            R(LifeKind.Swing, HomeCast.Vikir, Late | Last, 0f, -1.35f, 0f, St, 1f, "pushing a swing"),
            swings,
            R(LifeKind.Swing, HomeCast.Kemu, Late, 2.2f, 0.9f, -110f, St, 0.6f, "clapping", "pointing up"),
            R(LifeKind.WashingLine, HomeCast.Sano, Early, -1.2f, 0.95f, 180f, St, 0.8f, "hanging mats", "hands on the hips"),
            R(LifeKind.FishRacks, HomeCast.Rar, Mornings, -1.1f, -1.75f, 0f, St, 0.75f, "hanging fish", "hands on the hips"),
            R(LifeKind.FishRacks, HomeCast.Niloth, Mornings, 1.1f, 1.75f, 180f, St, 0.6f, "hanging fish", "shading the eyes"),
            R(LifeKind.Canoe, HomeCast.Sukir, Days, 2.2f, 0.8f, -90f, Ow, 0.85f, "scraping a hull"),
            R(LifeKind.Canoe, HomeCast.Loth, Days, -2.2f, 1.4f, 90f, Ow, 0.7f, "hammering"),
            R(LifeKind.Canoe, HomeCast.Kemu, Early | Noon | Last, 2.5f, -2.6f, -60f, Sq, 0.7f, "playing with a canoe", "hands on the knees"),
            Seat(LifeKind.OldBench, HomeCast.Neth, All4, -0.42f, 0.02f, 0f, NewLifeThings.BenchSeat, 0.7f, "hands on the knees", "nodding", "whittling"),
            Seat(LifeKind.OldBench, HomeCast.Zer, All4, 0.42f, 0.02f, 0f, NewLifeThings.BenchSeat, 0.6f, "twisting cord", "nodding", "shading the eyes"),
            R(LifeKind.OldBench, HomeCast.Ratasen, Last, 1.9f, 0.5f, -10f, Fl, 0.4f, "hands in the lap", "nodding"),
            R(LifeKind.OldBench, HomeCast.Riramu, Last, -1.95f, 0.45f, 10f, Fl, 0.4f, "hands in the lap", "leaning back"),
            R(LifeKind.OldBench, HomeCast.Viri, Last, -1.1f, 1.35f, 5f, Kn, 0.3f, "arms round the knees", "leaning back"),
            R(LifeKind.Lookout, HomeCast.Kal, All4, 0.1f, 1.15f, 0f, St, 0.5f, "shading the eyes", "pointing the way", "listening"),
            R(LifeKind.Den, HomeCast.Pono, Mornings, 0.95f, 1.75f, 0f, Sq, 0.6f, "hands on the knees", "rubbing the hands"),
            R(LifeKind.Den, HomeCast.Potath, Mornings | Last, -0.35f, 1.7f, 10f, Fl, 0.6f, "hands in the lap", "clapping"),
            R(LifeKind.Shade, HomeCast.Riramu, Days, -0.8f, -0.2f, 40f, Fl, 0.7f, "plaiting a basket", "nodding"),
            R(LifeKind.Shade, HomeCast.Ratasen, Late | Noon, 0.9f, 0.1f, -60f, Fl, 0.5f, "eating", "hands in the lap", "nodding"),
            R(LifeKind.Cradle, HomeCast.Rar, Noon | Last, -0.2f, 1.25f, 180f, Fl, 0.7f, "whittling", "hands in the lap"),
            R(LifeKind.Cradle, HomeCast.Niloth, Noon | Last, 0.95f, 1.1f, 215f, Fl, 0.5f, "hands in the lap", "leaning back"),
            famer,
            R(LifeKind.NetFrame, HomeCast.Sano, Late | Noon, 0.9f, -0.85f, 0f, St, 0.7f, "hanging mats", "hands on the hips"),
            R(LifeKind.WhiteStones, HomeCast.Tarith, Early, 0f, 0f, 0f, Sq, 0.7f, "playing with a canoe", "hands on the knees"),
        };
    }

    public static Spot At(LifePlace p, Row r)
    {
        var at = p.points.Count > 0 ? Beside(p, r) : p.World(r.x, r.z);
        return new Spot { place = p.thing.name, at = at, turn = p.points.Count > 0 ? Mathf.Atan2(Nearest(p, at).x - at.x, Nearest(p, at).y - at.y) * Mathf.Rad2Deg : p.turn + r.turn, up = r.up, seat = r.seat, steady = r.steady, posture = r.posture, acts = r.acts, stool = r.stool };
    }

    static Vector2 Nearest(LifePlace p, Vector2 at)
    {
        var best = p.points[0];
        foreach (var q in p.points)
            if ((q - at).sqrMagnitude < (best - at).sqrMagnitude) best = q;
        return best;
    }

    static Vector2 Beside(LifePlace p, Row r) => p.points[(int)(r.x * 2f) % p.points.Count] + (p.at - p.points[(int)(r.x * 2f) % p.points.Count]).normalized * (p.thing.half.x + 0.75f);

    public static Spot Making(LifePlace p)
    {
        var first = p.points.Count > 0 ? p.points[0] : p.at;
        var at = p.points.Count > 0 ? first + (p.at - first).normalized * (p.thing.half.x + 0.75f) : p.World(0f, p.thing.half.y + 0.95f);
        return new Spot { place = p.thing.name, at = at, turn = Mathf.Atan2(first.x - at.x, first.y - at.y) * Mathf.Rad2Deg, seat = PersonActing.SeatHigh, steady = 0.8f, posture = p.thing.timber ? Posture.Own : Posture.Squat, acts = p.thing.timber ? new[] { "hammering" } : new[] { "digging", "hands on the knees" } };
    }
}
