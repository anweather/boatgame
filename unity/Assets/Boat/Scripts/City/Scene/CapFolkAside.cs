using System;
using UnityEngine;

// Where the caps' walkers are drawn (CapFolkShown): the clock's own place (CapStroll) unless somebody hands in another, as the people who make way do (City/Game/CapTownMakeWay, behind -people-make-way).
public static class CapFolkAside
{
    static readonly Func<CapStroll, float, (Vector3 at, float turn, float step)> clock = (s, seconds) => s.At(seconds);

    public static Func<CapStroll, float, (Vector3 at, float turn, float step)> Of { get; private set; } = clock;

    public static void Hand(Func<CapStroll, float, (Vector3 at, float turn, float step)> other) => Of = other ?? clock;
}
