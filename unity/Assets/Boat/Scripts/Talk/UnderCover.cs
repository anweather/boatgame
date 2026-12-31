using System;
using System.Collections.Generic;
using UnityEngine;

// What a shower does to a town's day (#578), over the crowd's own day and never instead of it: at the first drops whoever stands about, sits, plays or buys runs, each at their own moment, to the nearest dry place still free (RainCover's bays, given as spots), first to where somebody already stands, whoever is still alone over to another who is (Over), or two such to a roof between them (Meet), waits there with the face to the rain, and goes back when it stops, or in good time to be where their day has them next, so that the day itself never knows; most of those who come by somebody who waits stop with them for a while (Passers), and run on after to where their day has them by then. Worked out once a shower (Settle, on a worker) from places, people and the day alone, so every machine that saw the rain begin has the same; asked for each frame (Now) without a sum.
public enum RainStage { None, Runs, Waits, Rises }

public sealed partial class UnderCover
{
    public const float Farthest = 48f, Runs = 2.7f, RunsOld = 1.5f, FirstLeaves = 0.6f, LastLeaves = 9f, Longest = 210f, WorthIt = 14f, Company = 60f, Lingers = 7f;
    const float FarthestToCompany = 48f, WorthItTogether = 8f;
    const int Tries = 40, Rounds = 2;
    const int Salt = 5790;

    public readonly struct Way
    {
        public readonly double leaves, back;
        public readonly float pace;
        public readonly List<Vector2> path;
        public readonly float[] along;
        public readonly Vector2 facing;
        public readonly bool open;
        public readonly List<Vector2> onward;
        public readonly float[] onwardAlong;

        public Way(double leaves, double back, float pace, List<Vector2> path, Vector2 facing, bool open = false, List<Vector2> onward = null)
        {
            (this.leaves, this.back, this.pace, this.path, this.facing, this.open, this.onward) = (leaves, back, pace, path, facing, open, onward);
            along = TownRoutes.Along(path);
            onwardAlong = onward == null ? null : TownRoutes.Along(onward);
        }

        public float Metres => along[along.Length - 1];
        public double Arrives => leaves + Metres / pace;
    }

    readonly Dictionary<int, Way> ways = new();
    public readonly double from;

    public int Count => ways.Count;
    public int idle, soonGone, noneNear, noWay, risen, passers, joined;
    public IReadOnlyDictionary<int, Way> Ways => ways;

    UnderCover(double from) => this.from = from;

    static bool Idle(CrowdPose p) => p is CrowdPose.Standing or CrowdPose.Sitting or CrowdPose.Buying or CrowdPose.Playing;

    readonly Dictionary<Vector2Int, List<int>> cells = new();
    int[][] beside;
    readonly HashSet<int> taken = new();
    readonly Dictionary<int, int> about = new();
    const float Draws = 9f, About = 30f;
    const int DrawsMost = 3, MostTogether = 3;
    static Vector2Int Cell(Vector2 p) => new(Mathf.FloorToInt(p.x / Farthest), Mathf.FloorToInt(p.y / Farthest));

    public static UnderCover Settle(CityCrowd crowd, IReadOnlyList<(Vector2 at, Vector2 facing, int bay)> spots, double from, Func<Person, double, CrowdFigure> at)
    {
        var u = new UnderCover(from) { beside = Neighbours(spots) };
        for (int i = 0; i < spots.Count; i++)
        {
            if (!crowd.ComesTo(spots[i].at)) continue;
            if (!u.cells.TryGetValue(Cell(spots[i].at), out var l)) u.cells[Cell(spots[i].at)] = l = new List<int>();
            l.Add(i);
        }
        var all = new List<(double leaves, Person who, CrowdFigure stood)>();
        foreach (var p in crowd.folk.people)
        {
            double leaves = from + Mathf.Lerp(FirstLeaves, LastLeaves, Mathf.Pow(Seeded.Unit(p.index, 1, Salt), 1.5f));
            var f = at(p, leaves);
            if (f.Shown && Idle(f.pose) && f.thing != TownCalls.CarriedLamp) all.Add((leaves, p, f));
        }
        all.Sort((x, y) => x.leaves != y.leaves ? x.leaves.CompareTo(y.leaves) : x.who.index.CompareTo(y.who.index));
        foreach (var (_, _, stood) in all) u.Counts(spots, stood.at);
        var sent = new Dictionary<int, (int spot, float stays)>();
        foreach (var (leaves, who, stood) in all)
        {
            float stays = Stays(who, leaves, stood.at, at);
            if (u.Send(crowd, spots, leaves, who, stood, stays) is { } spot) sent[who.index] = (spot, stays);
        }
        u.Passers(crowd, spots, from, at);
        for (int round = 0; round < Rounds; round++)
            foreach (var (leaves, who, stood) in all)
                if (sent.TryGetValue(who.index, out var own) && u.Alone(own.spot) && u.Over(crowd, spots, leaves, who, stood, own.stays, own.spot) is { } better) sent[who.index] = (better, own.stays);
        u.Meet(crowd, spots, all, sent);
        return u;
    }

    void Counts(IReadOnlyList<(Vector2 at, Vector2 facing, int bay)> spots, Vector2 stood)
    {
        var bays = new HashSet<int>();
        foreach (var (_, i) in Near(spots, stood, About)) bays.Add(spots[i].bay);
        foreach (int b in bays) about[b] = (about.TryGetValue(b, out int n) ? n : 0) + 1;
    }

    float Pull(int spot, int bay) => With(spot) is var with && with > 0 ? with < MostTogether ? Company : 0f : about.TryGetValue(bay, out int n) ? Draws * Mathf.Min(DrawsMost, n - 1) : 0f;

    List<(float cost, int spot)> Near(IReadOnlyList<(Vector2 at, Vector2 facing, int bay)> spots, Vector2 stood, float farthest)
    {
        var near = new List<(float cost, int spot)>();
        for (int k = 0; k < 9; k++)
        {
            if (!cells.TryGetValue(Cell(stood) + new Vector2Int(k % 3 - 1, k / 3 - 1), out var l)) continue;
            foreach (int i in l)
            {
                float m = (spots[i].at - stood).magnitude;
                if (!taken.Contains(i) && m <= farthest) near.Add((m - Pull(i, spots[i].bay), i));
            }
        }
        near.Sort((x, y) => x.cost != y.cost ? x.cost.CompareTo(y.cost) : x.spot.CompareTo(y.spot));
        return near;
    }

    int? Send(CityCrowd crowd, IReadOnlyList<(Vector2 at, Vector2 facing, int bay)> spots, double leaves, Person who, CrowdFigure stood, float stays)
    {
        float pace = PaceOf(who), farthest = Mathf.Min(Farthest, (stays - WorthIt) * pace * 0.5f);
        var near = Near(spots, stood.at, farthest);
        idle++;
        for (int n = 0; n < near.Count && n < Tries; n++)
        {
            int i = near[n].spot;
            var path = crowd.WayTo(stood.at, spots[i].at);
            float metres = path == null ? float.PositiveInfinity : TownRoutes.Along(path)[path.Count - 1];
            if (metres > Mathf.Min(Farthest * 1.6f, (stays - WorthIt) * pace * 0.5f)) continue;
            ways[who.index] = new Way(leaves, leaves + Mathf.Min(stays, Longest) - metres / pace, pace, path, spots[i].facing);
            taken.Add(i);
            return i;
        }
        if (farthest <= 0f) soonGone++;
        else if (near.Count == 0) noneNear++;
        else noWay++;
        if (stood.pose == CrowdPose.Sitting) Rise(crowd, leaves, who, stood, stays);
        return null;
    }

    const float Keeps = 1.6f, StepsOff = 0.62f, Gets = 0.8f;

    void Rise(CityCrowd crowd, double leaves, Person who, CrowdFigure stood, float stays)
    {
        var ahead = stood.heading.sqrMagnitude > 1e-6f ? stood.heading.normalized : Vector2.up;
        foreach (var way in new[] { ahead, new Vector2(ahead.y, -ahead.x), new Vector2(-ahead.y, ahead.x), -ahead })
        {
            var to = stood.at + way * StepsOff;
            if (!crowd.Free(to)) continue;
            ways[who.index] = new Way(leaves, leaves + stays - StepsOff / Gets, Gets, new List<Vector2> { stood.at, to }, way, true);
            risen++;
            return;
        }
    }

    public static List<(Vector2 at, Vector2 facing)> Kept(CityCrowd crowd, IEnumerable<CrowdFigure> out_)
    {
        var keepers = new List<Vector2>();
        foreach (var f in out_)
            if (f.Shown && f.pose == CrowdPose.Keeping) keepers.Add(f.at);
        return Stalls(crowd).FindAll(s => keepers.Exists(k => (k - s.at).magnitude < Keeps));
    }

    public static List<(Vector2 at, Vector2 facing)> Stalls(CityCrowd crowd)
    {
        var all = new List<(Vector2 at, Vector2 facing)>();
        if (crowd.town.ground != null)
            foreach (var s in crowd.town.ground.stalls) all.Add((s.at, s.facing));
        return all;
    }

    static float Stays(Person who, double from, Vector2 stand, Func<Person, double, CrowdFigure> at)
    {
        const float step = 5f;
        for (float t = step; t <= Longest; t += step)
        {
            var f = at(who, from + t);
            if (!f.Shown || !Idle(f.pose) || (f.at - stand).sqrMagnitude > 0.09f) return t - step;
        }
        return Longest;
    }

    public RainStage Now(ref CrowdFigure f, double world, double until)
    {
        if (world < from || !ways.TryGetValue(f.who.index, out var way) || world < way.leaves) return RainStage.None;
        if (way.onward != null) return Passes(ref f, way, world);
        double back = Math.Min(way.back, Math.Max(until + Lingers * (0.2 + Seeded.Unit(f.who.index, 3, Salt)), Math.Min(way.Arrives, until + 1e6)));
        float gone = (float)Math.Min((world - way.leaves) * way.pace, way.Metres), returned = (float)((world - back) * way.pace);
        if (returned >= way.Metres) return RainStage.None;
        bool goes = gone < way.Metres || returned > 0f;
        var (a, b) = On(ref f, way.path, way.along, returned > 0f ? way.Metres - returned : gone);
        if (goes)
        {
            (f.pose, f.pace, f.heading) = (CrowdPose.Walking, way.pace, (returned > 0f ? a - b : b - a).normalized);
            return way.open ? RainStage.Rises : RainStage.Runs;
        }
        (f.pose, f.pace, f.heading) = (CrowdPose.Standing, 0f, way.facing);
        return way.open ? RainStage.Rises : RainStage.Waits;
    }

    static (Vector2 a, Vector2 b) On(ref CrowdFigure f, List<Vector2> path, float[] along, float m)
    {
        int k = 1;
        while (k < along.Length - 1 && along[k] < m) k++;
        Vector2 a = path[k - 1], b = path[k];
        f.at = Vector2.Lerp(a, b, Mathf.Clamp01((m - along[k - 1]) / Mathf.Max(1e-4f, along[k] - along[k - 1])));
        f.thing = null;
        return (a, b);
    }

    static RainStage Passes(ref CrowdFigure f, in Way way, double world)
    {
        bool on = world >= way.back;
        float m = (float)((world - (on ? way.back : way.leaves)) * way.pace), most = on ? way.onwardAlong[way.onwardAlong.Length - 1] : way.Metres;
        if (on && m >= most) return RainStage.None;
        var (a, b) = On(ref f, on ? way.onward : way.path, on ? way.onwardAlong : way.along, m);
        bool goes = m < most;
        (f.pose, f.pace, f.heading) = goes ? (CrowdPose.Walking, way.pace, (b - a).normalized) : (CrowdPose.Standing, 0f, way.facing);
        return goes ? RainStage.Runs : RainStage.Waits;
    }
}

public sealed class RainSpell
{
    public const float Begins = 0.05f, Ends = 0.025f;

    public double from = double.NaN, until = double.PositiveInfinity;

    public bool Rains => !double.IsNaN(from) && double.IsPositiveInfinity(until);

    public bool Look(double world, float rain, bool first)
    {
        if (world < from) (from, until) = (double.NaN, double.PositiveInfinity);
        if (!Rains && rain >= Begins)
        {
            (from, until) = (first ? world - 60.0 : world, double.PositiveInfinity);
            return true;
        }
        if (Rains && rain < Ends) until = world;
        return false;
    }
}
