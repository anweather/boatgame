using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The game's raft taken down the black river by the pages' pilot (WaysFloated), a line every ten seconds: `hollow-ways-float` from the cove to the lake, `--idle` with nobody's hands, `--from <arm> <along>` from a place on it, `--sums` against the rock's own sums in place of the game's shapes (quicker).
[PlaceTool("hollow-ways-float")]
public static class WaysFloatTool
{
    public static int Run(string[] args)
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;
        var ways = new HollowWays();
        ICaveRock shape = ways.rock;
        if (!args.Contains("--sums"))
        {
            var city = WaysTryTool.City();
            CityOpened.Open(ways, city);
            shape = WaysWalked.Shape(ways, new WaysMade(ways, River).pieces, city);
        }
        int from = Array.IndexOf(args, "--from");
        var at = BlackRiver.Begin;
        float yaw = 1.5f;
        if (from > 0) (at, yaw) = On(ways.run, args[from + 1], float.Parse(args[from + 2]));
        var raft = new WaysFloated(ways, shape, at, yaw);
        if (from > 0) raft.asks.mast = 0f;
        var pilot = new RiverPilot(raft.crew, BlackRiver.RightWay);
        bool idle = args.Contains("--idle");
        float next = 0f;
        while (raft.time < 900f && !pilot.ends && At(raft).x < 333f && At(raft).y > -4f)
        {
            raft.Step((c, dt) => idle ? new BodyAsks { yaw = c.yaw } : pilot.Asks(dt), 1f / 40f);
            if (raft.time < next) continue;
            next += 10f;
            var p = At(raft);
            ways.run.At(p.x, p.y, p.z, out var here);
            Console.WriteLine($"{raft.time,5:0} s  {ways.run.arms[here.passage].name,-18} {here.along,5:0.0} m  at {p.x:0.0} {p.y:0.00} {p.z:0.0} level {here.level:0.00} heel {raft.boat.Heel:0} fast {raft.boat.body.velocity.magnitude:0.00} touched {raft.touched:0.0} s, hardest {raft.hardest:0.00}, mast {raft.asks.mast:0.0}{(raft.asks.mastBroken ? " broken" : "")} {raft.crew.does} high {raft.crew.high:0.00}{(raft.pinned ? " pinned" : "")}");
        }
        Console.WriteLine($"{raft.time:0} s, at {At(raft)}, {(pilot.ends || At(raft).x > 326f ? "through" : "not through")}");
        return 0;
    }

    static Vector3 At(WaysFloated raft) => raft.At;

    public static bool River(Vector3 p) => p.z < -15f || p.x > 300f;

    public static (Vector3 at, float yaw) On(RiverRun run, string arm, float along)
    {
        var points = run.arms[run.ArmNamed(arm)].points;
        for (int i = 1; ; i++)
        {
            var way = points[i].at - points[i - 1].at;
            float m = new Vector2(way.x, way.z).magnitude;
            if (along > m && i < points.Length - 1) { along -= m; continue; }
            return (Vector3.Lerp(points[i - 1].at, points[i].at, along / m) + Vector3.up * points[i].deep, Mathf.Atan2(way.x, way.z));
        }
    }
}
