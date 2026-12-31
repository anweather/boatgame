using System;
using System.Collections.Generic;
using UnityEngine;

// The way of a village's own canoe from where she lies on the beach to a ship's side or out of sight over the water (-somebody-comes; PassengerCanoe), found by the machine that decides: which of the village's canoes, who paddles her, down the sand past its houses, trees and dock to where she floats, and over water deep enough for her, straight or with one bend. Which canoe: the young fishers' at home, the salters' at the near village, each paddled by somebody grown of its own house who is up and is not the one somebody has come to see.
public static class CanoeFinds
{
    public const float Floats = 0.45f, Deep = 0.32f, SandStep = 0.5f, SandTo = 70f, WaterStep = 2f, FarOff = 900f, OffHerSide = 1.15f, ByTheDock = 2.6f, Wide = 0.55f, Ambles = 1.15f, NoSteeper = 0.75f, SandCosts = 2.5f, BendCosts = 20f;

    public static HomeShore Canoe(HomeVillagePlan plan, int shore)
    {
        int hut = shore == PassengerShores.Home ? HomeVillageData.FisherPair : NearVillage.Salters;
        return plan.shore.Find(s => s.kind == HomeShoreKind.Canoe && s.hut == hut && !s.upturned);
    }

    static List<int> Grown(int shore, int hut) => shore == PassengerShores.Home ? HomeCast.GrownOf(hut) : NearCast.GrownOf(hut);

    public static int Paddler(LiveVillage village, int shore, int hut, int meets, float t)
    {
        var grown = Grown(shore, hut);
        for (int k = grown.Count - 1; k >= 0; k--)
            if (grown[k] != meets && village.life.Now(village.life.people[grown[k]], t) is { seen: true, Abed: false }) return grown[k];
        return -1;
    }

    public sealed class Beach
    {
        public Func<Vector2, float> ground, free;
        public float sea;
        public Vector2 off, toSea;
        public (Vector2 from, Vector2 to)? dock;

        public bool ByTheDock(Vector2 p)
        {
            if (dock is not { } d) return false;
            var along = d.to - d.from;
            return (p - d.from - along * Mathf.Clamp01(Vector2.Dot(p - d.from, along) / along.sqrMagnitude)).magnitude < CanoeFinds.ByTheDock;
        }
    }

    public static Beach On(HomeVillagePlan plan, int shore, Vector2 off, Func<Vector2, float> ground, Func<Vector2, float> free, float sea)
    {
        var site = plan.site;
        return new Beach { ground = ground, free = free, sea = sea, off = off, toSea = site.toSea.normalized, dock = shore == PassengerShores.Home ? (site.dockFrom + off, site.dockFrom + off + site.toSea.normalized * (site.dockLength + OwnRaftPlan.DockEndOut)) : null };
    }

    static bool Wet(Beach on, Vector2 a, Vector2 b, float round)
    {
        float far = (b - a).magnitude;
        int steps = Mathf.Max(1, Mathf.CeilToInt(far / WaterStep));
        for (int k = 0; k <= steps; k++)
            if (Vector2.Lerp(a, b, (float)k / steps) is var p && (on.ground(p) > on.sea - Deep || on.ByTheDock(p) || on.free(p) < round)) return false;
        return true;
    }

    static Vector2 Turned(Vector2 v, float degrees)
    {
        float a = degrees * Mathf.Deg2Rad, c = Mathf.Cos(a), s = Mathf.Sin(a);
        return new Vector2(v.x * c - v.y * s, v.x * s + v.y * c);
    }

    static IEnumerable<Vector2> WhereSheFloats(Beach on, HomeShore canoe)
    {
        var from = canoe.at + on.off;
        for (int a = -80; a <= 80; a += 10)
        {
            var way = Turned(on.toSea, a);
            float was = on.ground(from);
            for (float d = SandStep; d < SandTo; d += SandStep)
            {
                var p = from + way * d;
                float high = on.ground(p);
                if (d > canoe.lng * 0.5f && (on.free(p) < Wide || on.ByTheDock(p)) || Mathf.Abs(high - was) > NoSteeper * SandStep) break;
                was = high;
                if (high > on.sea - Floats) continue;
                yield return p + way * (canoe.lng * 0.5f);
                break;
            }
        }
    }

    static IEnumerable<Vector2> Bends(Beach on, Vector2 wet)
    {
        for (float out_ = 15f; out_ <= 135f; out_ += 15f)
            for (int a = -60; a <= 60; a += 15) yield return wet + Turned(on.toSea, a) * out_;
    }

    static List<Vector2> Best(Beach on, HomeShore canoe, IReadOnlyList<Vector2> ends)
    {
        var from = canoe.at + on.off;
        var floats = new List<Vector2>();
        foreach (var wet in WhereSheFloats(on, canoe))
            if (Wet(on, wet, wet, Wide)) floats.Add(wet);
        float Sand(Vector2 wet) => (wet - from).magnitude * SandCosts;
        List<Vector2> best = null;
        float least = float.PositiveInfinity;
        void Try(float cost, Vector2 last, Vector2 end, params Vector2[] way)
        {
            if (cost >= least || !Wet(on, last, end, Wide)) return;
            (least, best) = (cost, new List<Vector2>(way) { end });
        }
        foreach (var wet in floats)
            foreach (var end in ends) Try(Sand(wet) + (end - wet).magnitude, wet, end, from, wet);
        if (best != null) return best;
        foreach (var wet in floats)
            foreach (var bend in Bends(on, wet))
            {
                float so = Sand(wet) + (bend - wet).magnitude + BendCosts;
                if (so >= least || !Wet(on, wet, bend, Wide)) continue;
                foreach (var end in ends) Try(so + (end - bend).magnitude, bend, end, from, wet, bend);
            }
        return best;
    }

    static PassengerCanoe Made(List<Vector2> way, HomeShore canoe, int shore, int paddler, float walk, bool far, float side)
    {
        if (way == null) return null;
        var c = new PassengerCanoe { shore = shore, paddler = paddler, name = canoe.name, walk = walk, homeTurn = canoe.turn, length = canoe.lng, wet = 1, far = far, side = side };
        c.points.AddRange(way);
        return c;
    }

    public static PassengerCanoe ToTheShip(Beach on, HomeShore canoe, int shore, int paddler, float walk, ShipNow ship)
    {
        PassengerCanoe best = null;
        foreach (float side in new[] { -1f, 1f })
        {
            var at = ship.World(new Vector3(side * (PassengerSeats.ShipHalfWide + OffHerSide), 0f, ShipPlan.GangwayPort));
            var way = Best(OffHer(on, ship), canoe, new[] { new Vector2(at.x, at.z) });
            if (Made(way, canoe, shore, paddler, walk, false, side) is { } c && (best == null || c.Reaches < best.Reaches)) best = c;
        }
        return best;
    }

    static Beach OffHer(Beach on, ShipNow ship)
    {
        var ahead = ship.turn * Vector3.forward;
        var heading = new Vector2(ahead.x, ahead.z).normalized;
        var middle = new Vector2(ship.at.x, ship.at.z);
        return new Beach { ground = on.ground, sea = on.sea, off = on.off, toSea = on.toSea, dock = on.dock, free = p => Mathf.Min(on.free(p), PassengerWays.OffHerHull(p - middle, heading)) };
    }

    public static PassengerCanoe OverTheWater(Beach on, HomeShore canoe, int shore, int paddler, float walk)
    {
        var ends = new List<Vector2>();
        for (int a = -75; a <= 75; a += 15) ends.Add(canoe.at + on.off + Turned(on.toSea, a) * FarOff);
        return Made(Best(on, canoe, ends), canoe, shore, paddler, walk, true, 1f);
    }

    public static float Walk(LiveVillage village, int paddler, Vector2 canoe, float t) => PassengerAlive.Metres(village, village.life.Now(village.life.people[paddler], t).at, new Vector3(canoe.x, village.High(canoe), canoe.y)) / Ambles;
}
