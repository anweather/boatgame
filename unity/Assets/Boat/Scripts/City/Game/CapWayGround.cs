using System;
using System.Collections.Generic;
using UnityEngine;

// The ground the caps' people step aside on (#149, TownWayGround): its lanes, streets and stairs as the plan has them, its floor the town's own or, where the body that walks the drawn town stands higher (a brook's stones), that.
public static class CapWayGround
{
    public static WayGround Made(Func<float, float, float, float> stands = null)
    {
        var ground = TestGrounds.Use(CapLanding.Key);
        var plan = TestGroundVillages.Plan(CapLanding.Key);
        var lines = new List<(Vector2[] line, float half)>();
        foreach (var w in CapLanding.Plan.ways) lines.Add((w.line, w.half));
        return TownWayGround.Of(plan, ground.Height, lines, TownWayGround.Over(CapLanding.HeightAt, stands), ground.Water);
    }
}
