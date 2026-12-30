using System;
using System.Collections.Generic;
using UnityEngine;

// The other half of UnderCover (#595): nobody waits out a shower alone who can help it. Company is somebody within Beside; whoever has none goes over to somebody (Over), or two such go to a roof between them (Meet), as far as each has time before their day calls them on; and whoever walks by those who wait stops with them a while and runs on after (Passers), to where their day has them at that very second.
public sealed partial class UnderCover
{
    public const float Beside = 2.6f;

    static Vector2Int Square(Vector2 p) => new(Mathf.FloorToInt(p.x / Beside), Mathf.FloorToInt(p.y / Beside));

    static int[][] Neighbours(IReadOnlyList<(Vector2 at, Vector2 facing, int bay)> spots)
    {
        var by = new Dictionary<Vector2Int, List<int>>();
        for (int i = 0; i < spots.Count; i++)
        {
            if (!by.TryGetValue(Square(spots[i].at), out var l)) by[Square(spots[i].at)] = l = new List<int>();
            l.Add(i);
        }
        var all = new int[spots.Count][];
        for (int i = 0; i < all.Length; i++) all[i] = Round(spots, by, i);
        return all;
    }

    static int[] Round(IReadOnlyList<(Vector2 at, Vector2 facing, int bay)> spots, Dictionary<Vector2Int, List<int>> by, int i)
    {
        var mine = new List<int>();
        for (int k = 0; k < 9; k++)
        {
            if (!by.TryGetValue(Square(spots[i].at) + new Vector2Int(k % 3 - 1, k / 3 - 1), out var l)) continue;
            foreach (int o in l)
                if (o != i && (spots[o].at - spots[i].at).sqrMagnitude < Beside * Beside) mine.Add(o);
        }
        mine.Sort();
        return mine.ToArray();
    }

    int With(int spot, int but = -1)
    {
        int n = 0;
        foreach (int o in beside[spot])
            if (o != but && taken.Contains(o)) n++;
        return n;
    }

    const float NearAnother = 60f;

    void Meet(CityCrowd crowd, IReadOnlyList<(Vector2 at, Vector2 facing, int bay)> spots, List<(double leaves, Person who, CrowdFigure stood)> all, Dictionary<int, (int spot, float stays)> sent)
    {
        for (int i = 0; i < all.Count; i++)
        {
            var one = all[i];
            if (!sent.TryGetValue(one.who.index, out var own) || !Alone(own.spot)) continue;
            var others = new List<(float metres, int k)>();
            for (int k = 0; k < all.Count; k++)
                if (k != i && sent.TryGetValue(all[k].who.index, out var o) && Alone(o.spot) && (all[k].stood.at - one.stood.at).magnitude is var m && m < NearAnother) others.Add((m, k));
            others.Sort((x, y) => x.metres != y.metres ? x.metres.CompareTo(y.metres) : x.k.CompareTo(y.k));
            foreach (var (_, k) in others)
                if (Together(crowd, spots, one, all[k], sent)) break;
        }
    }

    bool Together(CityCrowd crowd, IReadOnlyList<(Vector2 at, Vector2 facing, int bay)> spots, (double leaves, Person who, CrowdFigure stood) a, (double leaves, Person who, CrowdFigure stood) b, Dictionary<int, (int spot, float stays)> sent)
    {
        float Budget((double leaves, Person who, CrowdFigure stood) p) => Mathf.Min(FarthestToCompany, (sent[p.who.index].stays - WorthItTogether) * PaceOf(p.who) * 0.5f);
        float first = Budget(a), second = Budget(b);
        var order = new List<(float metres, int a, int b)>();
        foreach (var (_, i) in Near(spots, a.stood.at, first))
        {
            if (With(i) > 0) continue;
            foreach (int j in beside[i])
                if (!taken.Contains(j) && (spots[j].at - b.stood.at).magnitude is var m && m <= second && With(j) == 0) order.Add(((spots[i].at - a.stood.at).magnitude + m, i, j));
        }
        order.Sort((x, y) => x.metres != y.metres ? x.metres.CompareTo(y.metres) : x.a != y.a ? x.a.CompareTo(y.a) : x.b.CompareTo(y.b));
        for (int n = 0; n < order.Count && n < Tries; n++)
        {
            if (WayOf(crowd, spots[order[n].a], a, sent[a.who.index].stays, first) is not { } wayA || WayOf(crowd, spots[order[n].b], b, sent[b.who.index].stays, second) is not { } wayB) continue;
            foreach (var (who, way, i) in new[] { (a.who.index, wayA, order[n].a), (b.who.index, wayB, order[n].b) })
            {
                var was = sent[who];
                taken.Remove(was.spot);
                ways[who] = way;
                taken.Add(i);
                sent[who] = (i, was.stays);
            }
            return true;
        }
        return false;
    }

    static UnderCover.Way? WayOf(CityCrowd crowd, (Vector2 at, Vector2 facing, int bay) spot, (double leaves, Person who, CrowdFigure stood) p, float stays, float most)
    {
        var path = crowd.WayTo(p.stood.at, spot.at);
        if (path == null) return null;
        float metres = TownRoutes.Along(path)[path.Count - 1], pace = PaceOf(p.who);
        return metres > most ? null : new UnderCover.Way(p.leaves, p.leaves + Mathf.Min(stays, Longest) - metres / pace, pace, path, spot.facing);
    }

    const float PassersFrom = 18f, PassesWithin = 60f, LeastWait = 9f, UsualWait = 45f, LongestAway = 150f, PassersShare = 0.7f, AStep = 5f;

    void Passers(CityCrowd crowd, IReadOnlyList<(Vector2 at, Vector2 facing, int bay)> spots, double from, Func<Person, double, CrowdFigure> at)
    {
        var goes = new List<(double leaves, Person who, CrowdFigure at)>();
        foreach (var p in crowd.folk.people)
        {
            if (ways.ContainsKey(p.index) || Seeded.Unit(p.index, 4, Salt) > PassersShare) continue;
            double leaves = from + Mathf.Lerp(FirstLeaves, LastLeaves, Seeded.Unit(p.index, 1, Salt));
            var f = at(p, leaves);
            if (f.Shown && Walks(f) && f.thing != TownCalls.CarriedLamp) goes.Add((leaves, p, f));
        }
        goes.Sort((x, y) => x.leaves != y.leaves ? x.leaves.CompareTo(y.leaves) : x.who.index.CompareTo(y.who.index));
        passers = goes.Count;
        foreach (var (leaves, who, stood) in goes)
        {
            var walker = stood;
            for (float t = 0f; t <= PassesWithin && Walks(walker) && walker.Shown; t += AStep, walker = at(who, leaves + t))
                if (Joins(crowd, spots, leaves + t, who, walker, at)) break;
        }
    }

    static bool Walks(CrowdFigure f) => f.pose is CrowdPose.Walking or CrowdPose.Carrying && f.pace > 0.05f;

    bool Joins(CityCrowd crowd, IReadOnlyList<(Vector2 at, Vector2 facing, int bay)> spots, double leaves, Person who, CrowdFigure stood, Func<Person, double, CrowdFigure> at)
    {
        float pace = PaceOf(who);
        int tries = 0;
        foreach (var (_, i) in Near(spots, stood.at, PassersFrom))
        {
            if (With(i) is < 1 or >= MostTogether) continue;
            if (++tries > Tries / 4) return false;
            var path = crowd.WayTo(stood.at, spots[i].at);
            if (path == null || TownRoutes.Along(path) is not { } along || along[along.Length - 1] > PassersFrom * 1.5f || Onward(crowd, spots[i].at, leaves + along[along.Length - 1] / pace, pace, who, leaves, at) is not { } on) continue;
            ways[who.index] = new UnderCover.Way(leaves, on.departs, pace, path, spots[i].facing, false, on.path);
            taken.Add(i);
            joined++;
            return true;
        }
        return false;
    }

    static (double departs, List<Vector2> path)? Onward(CityCrowd crowd, Vector2 spot, double arrives, float pace, Person who, double leaves, Func<Person, double, CrowdFigure> at)
    {
        (double departs, List<Vector2> path)? best = null;
        for (float t = AStep; t <= LongestAway; t += AStep)
        {
            var f = at(who, leaves + t);
            if (!f.Shown || !Walks(f)) break;
            if ((f.at - spot).magnitude / pace > leaves + t - arrives - LeastWait) continue;
            var path = crowd.WayTo(spot, f.at);
            if (path == null) continue;
            double departs = leaves + t - TownRoutes.Along(path)[path.Count - 1] / pace;
            if (departs - arrives < LeastWait) continue;
            best = (departs, path);
            if (departs - arrives >= UsualWait) break;
        }
        return best;
    }

    bool Alone(int spot) => With(spot) == 0;

    static float PaceOf(Person who) => who.age == AgeBand.Old ? RunsOld : Runs * Mathf.Lerp(0.88f, 1.12f, Seeded.Unit(who.index, 2, Salt));

    int? Over(CityCrowd crowd, IReadOnlyList<(Vector2 at, Vector2 facing, int bay)> spots, double leaves, Person who, CrowdFigure stood, float stays, int own)
    {
        float pace = PaceOf(who), farthest = Mathf.Min(FarthestToCompany, (stays - WorthItTogether) * pace * 0.5f);
        int tries = 0;
        foreach (var (_, i) in Near(spots, stood.at, farthest))
        {
            if (With(i, own) is < 1 or >= MostTogether) continue;
            if (++tries > Tries) break;
            var path = crowd.WayTo(stood.at, spots[i].at);
            float metres = path == null ? float.PositiveInfinity : TownRoutes.Along(path)[path.Count - 1];
            if (metres > Mathf.Min(FarthestToCompany * 1.3f, (stays - WorthItTogether) * pace * 0.5f)) continue;
            ways[who.index] = new UnderCover.Way(leaves, leaves + Mathf.Min(stays, Longest) - metres / pace, pace, path, spots[i].facing);
            taken.Remove(own);
            taken.Add(i);
            return i;
        }
        return null;
    }
}
