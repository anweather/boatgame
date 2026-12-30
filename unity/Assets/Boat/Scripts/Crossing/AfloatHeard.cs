using System.Collections.Generic;
using UnityEngine;

// When the things that float or stand half way to a shore are heard (what one hears): an empty canoe knocks, its paddle and its thwart, as the swell lifts it, seldomer when it is drawn along and its line is taut; a cask rolls over in the water, and against a boat's side it bumps, dull, and the harder the rougher the sea; a drowned ship's mast groans over her, longer apart; the swell breaks on a rock in the open sea and a bird calls from it, by night too; seals breathe on their rock and moan now and then, and hold their breath as a boat comes near. By the clock and the thing's own seed (Uneven), each a little different from the last.
public static class AfloatHeard
{
    public const float CanoeEvery = 3.1f, TowedEvery = 9f, MastEvery = 9.5f, CaskEvery = 4.2f, RollsEvery = 7f, Alongside = 1.6f, SealBreathEvery = 6.5f, SealMoanEvery = 31f, SealsHushAt = 45f, LooksPast = 600f, SwellEvery = 8.5f, BirdEvery = 11f, RockTo = 950f;

    static HeardThing One(string name, Vector3 at, float loud, int seed, long n) => new() { name = name, at = at, loud = loud * (0.72f + 0.28f * Uneven.Of(seed, n, 1)), pitch = 0.92f + 0.16f * Uneven.Of(seed, n, 2) };

    public static float Lifts(float waveMetres) => Mathf.Lerp(0.55f, 1f, Mathf.Clamp01(waveMetres / 1.2f));

    public static void Canoe(int seed, Vector3 at, bool towed, float waves, double from, double to, List<HeardThing> heard)
    {
        if (Uneven.Between(seed, from, to, towed ? TowedEvery : CanoeEvery, 0.8f, out long n)) heard.Add(One(HeardHere.Canoe, at, Lifts(waves) * (n % 3 == 0 ? 0.6f : 1f), seed, n));
    }

    public static void Cask(int seed, Vector3 at, float fromABoatsSide, float waves, double from, double to, List<HeardThing> heard)
    {
        if (fromABoatsSide < Alongside)
        {
            if (Uneven.Between(seed, from, to, CaskEvery, 0.8f, out long n)) heard.Add(One(HeardHere.CaskBumps, at, Lifts(waves), seed, n));
        }
        else if (Uneven.Between(seed + 1, from, to, RollsEvery, 0.8f, out long n)) heard.Add(One(HeardHere.CaskRolls, at, Lifts(waves), seed, n));
    }

    public static void Mast(int seed, Vector3 top, float waves, double from, double to, List<HeardThing> heard)
    {
        if (Uneven.Between(seed, from, to, MastEvery, 0.7f, out long n)) heard.Add(One(HeardHere.Mast, top, Lifts(waves), seed, n));
    }

    public static void Rock(int seed, Vector3 at, float top, float waves, bool birds, double from, double to, List<HeardThing> heard)
    {
        if (Uneven.Between(seed + 11, from, to, SwellEvery, 0.35f, out long n)) heard.Add(One(HeardHere.RockSurf, at, Lifts(waves), seed + 11, n));
        if (birds && Uneven.Between(seed + 13, from, to, BirdEvery, 0.9f, out long b)) heard.Add(One(HeardHere.RockBird, at + Vector3.up * top, 1f, seed + 13, b));
    }

    public static void Seals(int seed, int count, System.Func<int, Vector3> where, float boatOff, double from, double to, List<HeardThing> heard)
    {
        if (boatOff < SealsHushAt) return;
        for (int k = 0; k < count; k++)
        {
            int own = seed * 31 + k;
            if (Uneven.Between(own, from, to, SealBreathEvery, 0.6f, out long n)) heard.Add(One(HeardHere.SealBreath, where(k), 1f, own, n));
            if (Uneven.Between(own + 977, from, to, SealMoanEvery, 0.9f, out long m)) heard.Add(One(HeardHere.SealMoan, where(k), 1f, own + 977, m));
        }
    }
}
