using System;
using UnityEngine;

// What stands on the city's slip at a moment of the world's clock (-ship-on-the-slip, #1655), from her story alone (ShipStory.PaidAt) by the yard's own days for each piece (ShipPieces, as Shipyard.DoneAt counts them), so every machine and a loaded save say the same: nothing before her keel is done, then the pieces that stand, how much of the next is up, and how grey she has gone when nobody has paid since. Ready is when she may be launched: whole, not launched, and the yard at work.
public readonly struct SlipDays
{
    public readonly int standing, done;
    public readonly bool building;
    public readonly double lastWork;
    public readonly int greyed;

    static readonly double[] seconds = Array.ConvertAll(ShipPieces.Of(ShipPrice.Default), p => p.seconds);

    public SlipDays(ShipStory story, double now)
    {
        double at = 0.0, rising = 0.0;
        standing = 0;
        building = false;
        for (int k = 0; k < story.PaidAt.Count && k < seconds.Length; k++)
        {
            double from = Math.Max(at, story.PaidAt[k]);
            at = from + seconds[k];
            if (now >= at) standing = k + 1;
            else if (!building)
            {
                building = true;
                rising = Math.Clamp((now - from) / seconds[k], 0.0, 1.0);
            }
        }
        lastWork = at;
        done = building ? SlipGrowth.DoneAt((float)rising) : 0;
        greyed = building || standing == 0 ? 0 : SlipGrowth.Greyed(now - lastWork, standing >= seconds.Length);
    }

    public bool Unlaid => standing == 0;

    public bool Whole => standing >= seconds.Length;

    public ShipStage Stage => (ShipStage)Mathf.Clamp(standing - 1, 0, seconds.Length - 1);

    public static bool AtWork(float hour) => hour >= SlipFolk.From && hour < SlipFolk.WrightTo - 1f;

    public bool Ready(ShipStory story, float hour) => Whole && !story.Launched && AtWork(hour);

    public static ShipDress Dress(ShipStory story, SlipSeen seen, bool unlaid, int greyed) => new()
    {
        onSlip = true, played = true, age = ShipAge.New, name = story.Name, keepsakes = Array.Empty<string>(), sailsSet = false, oarsDrawn = false,
        stage = seen.stage, done = seen.done, more = seen.more, unlaid = unlaid, greyed = greyed,
    };
}
