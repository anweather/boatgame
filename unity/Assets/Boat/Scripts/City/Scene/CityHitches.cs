using System.Collections.Generic;
using UnityEngine;

// The frames of a great city's scene watched from ReadyAfter on: how many were over FrameLong, each over HitchOver kept with what it was doing and logged (CITY HITCH), and the slowest while arriving and since, with the parts of the game that cost most in it.
public sealed class CityHitches
{
    const float FrameLong = 16.6f, HitchOver = 33f;
    const int HitchesKept = 200;

    long[] costSince = new long[0];
    int lastCollections;
    float slowestArrivingMs, slowestSinceMs;

    public string SlowestArriving { get; private set; } = "";
    public string SlowestSince { get; private set; } = "";
    public int FramesOver { get; private set; }
    public readonly List<string> Hitches = new();

    public void Frame(string phase, bool arrived)
    {
        float ms = GameClock.FrameTookSeconds * 1000f;
        bool slowest = GameClock.Time >= CityScene.ReadyAfter && ms > (arrived ? slowestSinceMs : slowestArrivingMs);
        string parts = Cost.InAFrame(ref costSince, 3, 1.0, slowest || ms > HitchOver);
        int gc = System.GC.CollectionCount(0);
        int collected = gc - lastCollections;
        lastCollections = gc;
        if (GameClock.Time < CityScene.ReadyAfter) return;
        if (ms > FrameLong) FramesOver++;
        if (ms > HitchOver && Hitches.Count < HitchesKept)
        {
            Hitches.Add(string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0:0} ms at {1:0.0} s {2} ({3}){4}", ms, GameClock.Time, phase, parts, collected > 0 ? " gc " + collected : ""));
            Debug.Log("CITY HITCH " + Hitches[Hitches.Count - 1]);
        }
        if (!slowest) return;
        string said = string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0:0.0} ms {1} at {2:0.0} s ({3})", ms, phase, GameClock.Time, parts);
        if (!arrived)
        {
            slowestArrivingMs = ms;
            SlowestArriving = said;
        }
        else
        {
            slowestSinceMs = ms;
            SlowestSince = said;
        }
    }
}
