using System;
using System.Collections.Generic;
using UnityEngine;

// What the sea does to the raft (#1656, behind -raft-made), as plain rules with nothing left to chance (D2): how low she lies by what she carries, how wet her logs are, the weed and barnacles that grow by the days she is afloat and die when she lies ashore, the fish that come to live in her shade, how her mat wears; and what a sea over her deck takes: never a thing that is lashed, and never a loose one that has not slid first.
public static class RaftSea
{
    public const float BareDraws = 0.09f, KgAMetre = 9111f, Deep = 0.4f;
    public const float WeedFrom = 2f, WeedOver = 14f, WeedLongest = 0.34f, BarnaclesFrom = 6f, BarnaclesOver = 20f, DiesOver = 2f;
    public const int FishMost = 9;
    public const float FishFrom = 1f, FishDays = 3f, FishDeep = 4f, FishCalm = 0.15f;
    public const float MatWears = 15f;
    public const float Slides = 0.06f, Takes = 0.16f, SlideFar = 0.25f;

    public static float Waterline(float carriedKg) => -Deep + BareDraws + carriedKg / KgAMetre;

    public static float WetTo(float waterline, float seaOverDeck) => Mathf.Min(0f, waterline + 0.05f + Mathf.Max(0f, seaOverDeck) * 1.5f);

    public static float Weed(float days) => days <= WeedFrom ? 0f : WeedLongest * (1f - Mathf.Exp(-(days - WeedFrom) / WeedOver));

    public static float Barnacles(float days) => days <= BarnaclesFrom ? 0f : 1f - Mathf.Exp(-(days - BarnaclesFrom) / BarnaclesOver);

    public static float DaysAshore(float daysAfloat, float ashore) => daysAfloat * Mathf.Clamp01(1f - ashore / DiesOver);

    public static int FishBeneath(float days, float depth, float seaOverDeck) =>
        depth < FishDeep || seaOverDeck > FishCalm || days < FishFrom ? 0 : Mathf.Min(FishMost, 1 + Mathf.FloorToInt((days - FishFrom) / FishDays));

    public static float MatWorn(float days) => Mathf.Clamp01(days / MatWears);

    public enum Swept { Stays, Slid, Gone }

    public sealed class Loose
    {
        public string name;
        public float foot;
        public bool lashed;
        public bool slid;
        public bool gone;
        public Vector3 at;
    }

    public static Swept Sea(Loose thing, float seaOverDeck, float toLee)
    {
        if (thing.lashed || thing.gone) return thing.gone ? Swept.Gone : Swept.Stays;
        float over = seaOverDeck - thing.foot;
        if (over < Slides) return Swept.Stays;
        if (!thing.slid)
        {
            thing.slid = true;
            thing.at += Vector3.right * (Math.Sign(toLee) * SlideFar);
            return Swept.Slid;
        }
        if (over < Takes) return Swept.Stays;
        thing.gone = true;
        return Swept.Gone;
    }

    public static List<string> Signs(float seaOverDeck)
    {
        var signs = new List<string>();
        if (seaOverDeck > -0.12f) signs.Add("her logs turn dark to their crowns and water runs between them");
        if (seaOverDeck > 0f) signs.Add("each sea wets the mat");
        if (seaOverDeck > Slides) signs.Add("what is loose slides a hand's breadth and knocks");
        if (seaOverDeck > Takes) signs.Add("the next sea takes what slid");
        return signs;
    }
}
