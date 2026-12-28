using System;
using System.Collections.Generic;
using UnityEngine;

// What one meets on the stair up the mountain itself, not beside it (PeakStair), each by the height it lies at: a goat that will not move; the last place from which the harbour's bell is heard; a step that has gone, with two planks over the hole; and the brow of rock under which the steps are dry for the first time. PeakStairWorks and PeakStairRock draw them, PeakStair cuts the hole, WayUpInPlay lets the goat and the bell be heard.
public static class PeakStairMet
{
    public const float GoatAt = 303f, BellAt = 585f, BrokenAt = 698f, DryAt = 1345f, Hole = 0.75f, HoleFrom = 0.4f, HoleTo = 2.6f, LampsEvery = 18f, LampsFrom = 9f;

    static readonly Lazy<(int leg, int k)> goat = new(() => First(GoatAt, 4f, 0.3f)), broken = new(() => First(BrokenAt, 1.15f, -1f)), dry = new(() => First(DryAt, 9f, 0.3f));

    public static (int leg, int k) Goat => goat.Value;
    public static (int leg, int k) Broken => broken.Value;
    public static (int leg, int k) Dry => dry.Value;

    public static PeakStair.Spot At((int leg, int k) p) => PeakStair.Legs[p.leg][p.k];

    static (int leg, int k) First(float high, float most, float least)
    {
        int leg = high < PeakSeats.LowHigh ? 0 : 1;
        var spots = PeakStair.Legs[leg];
        for (int k = Array.FindIndex(spots, s => s.at.y >= high); k < spots.Length - 6; k++)
        {
            float rise = spots[k + 4].at.y - spots[k].at.y;
            bool straight = Vector3.Dot(spots[k].along, spots[k + 5].along) > 0.92f;
            if (straight && rise < most && rise > least && spots[k].half <= PeakStair.Half && spots[k + 4].half <= PeakStair.Half) return (leg, k);
        }
        return (leg, spots.Length - 6);
    }

    static bool From(in PeakStair.Spot start, in PeakStair.Spot s, float from, float to) => Mathf.Abs(s.at.y - start.at.y) < 9f && s.gone > start.gone + from && s.gone < start.gone + to;

    public static bool Gone(in PeakStair.Spot s) => From(At(Broken), s, HoleFrom, HoleTo);

    public static bool Dried(in PeakStair.Spot s) => s.at.y >= At(Dry).at.y - 0.1f;

    public static IEnumerable<float> Lamps(float from, float to)
    {
        for (float high = LampsFrom; high < to; high += LampsEvery)
            if (high >= from) yield return high;
    }
}
