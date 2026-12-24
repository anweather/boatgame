using System;
using System.Collections.Generic;

// What stands on the city's slip at a moment of the world's clock (-ship-on-the-slip, #1655), from when each piece was paid alone, by the yard's own days for each (ShipPieces, as Shipyard.DoneAt counts them), so every machine and a loaded save say the same: nothing before her keel is done, then how many pieces stand, how far the next has risen, and when the last work on her was done.
public readonly struct SlipDays
{
    public readonly int standing;
    public readonly float rising;
    public readonly bool building;
    public readonly double lastWork;

    static readonly double[] seconds = Array.ConvertAll(ShipPieces.Of(ShipPrice.Default), p => p.seconds);

    public SlipDays(IReadOnlyList<double> paidAt, double now)
    {
        double at = 0.0;
        standing = 0;
        rising = 0f;
        building = false;
        for (int k = 0; k < paidAt.Count && k < seconds.Length; k++)
        {
            double from = Math.Max(at, paidAt[k]);
            at = from + seconds[k];
            if (now >= at) standing = k + 1;
            else if (!building)
            {
                building = true;
                rising = (float)Math.Clamp((now - from) / seconds[k], 0.0, 1.0);
            }
        }
        lastWork = at;
    }

    public bool Unlaid => standing == 0;

    public bool Whole => standing >= seconds.Length;
}
