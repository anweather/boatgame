using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The short streets a fresh city with a great stair goes without (brief 644): a great stair can lie level only so often and still climb, so where a short street that only leads a terrace on to it, or a lane between two rows, would end against its steps, even with every landing laid that the stair has room for, that street is left out before anything is built on it, if the city is one piece without it; a street that leaves a square stays, for people go that way to market. One that ends against a wall and is the only way to a short terrace goes with that terrace. The landings are laid on trial, the worst street taken out, and the others get its room; then every line is put back as it was, for corners and landings are laid after.
public static class StreetsLeftOut
{
    public const float StepMost = 0.3f, Inside = 0.2f, Outside = 0.15f, Every = 0.25f, ShortMost = 40f, ElsewhereMost = 0.5f, BySquare = 2f, AWall = 1f, DeadEndMost = 45f;
    public const int Most = 24;

    public static int All(Levelled level)
    {
        if (level.OnBoards || LashedGround.Of(level.Recipe) || !StairLandings.HasAGreatStair(level)) return 0;
        int gone = 0;
        while (gone < Most)
        {
            var kept = level.ways.ConvertAll(w => w.line.Points.ToArray());
            MeetingHeights.WithLandings(level);
            var bad = level.ways.Select(w => (w, by: Step(level, w))).Where(b => b.by > StepMost).OrderByDescending(b => b.by).ToList();
            for (int k = 0; k < kept.Count; k++) Back(level.ways[k], kept[k]);
            var worst = bad.Find(b => WholeWithout(level, b.w)).w;
            var with = new List<FreshWay>();
            if (worst == null) (worst, with) = DeadEnd(level, bad.TakeWhile(b => b.by > AWall).Select(b => b.w));
            if (worst == null) return gone;
            level.ways.Remove(worst);
            level.ways.RemoveAll(w => with.Contains(w));
            gone++;
        }
        return gone;
    }

    static void Back(FreshWay w, Vector3[] line)
    {
        w.line.Clear();
        foreach (var p in line) w.line.Add(p);
    }

    static bool WholeWithout(Levelled level, FreshWay w)
    {
        int at = level.ways.IndexOf(w), before = StreetPieces.Of(level).Distinct().Count();
        level.ways.RemoveAt(at);
        bool whole = StreetPieces.Of(level).Distinct().Count() <= before;
        level.ways.Insert(at, w);
        return whole;
    }

    static (FreshWay, List<FreshWay>) DeadEnd(Levelled level, IEnumerable<FreshWay> bad)
    {
        foreach (var w in bad)
        {
            int at = level.ways.IndexOf(w);
            level.ways.RemoveAt(at);
            var piece = StreetPieces.Of(level);
            var apart = level.ways.Where((_, k) => piece[k] != piece[0]).ToList();
            level.ways.Insert(at, w);
            if (apart.Sum(Long) < DeadEndMost && !apart.Exists(o => o.main || o.outward)) return (w, apart);
        }
        return (null, null);
    }

    static float Step(Levelled level, FreshWay w)
    {
        if (w.kind != CityStreetKind.Lane && w.why != SideStreets.GoesOn || w.main || w.stair || Long(w) > ShortMost || FromASquare(level, w)) return 0f;
        float most = 0f;
        foreach (var o in level.ways)
            if (o != w && o.half >= w.half && Step(w, o) is var by && by > (o.half > StairLandings.Great && Climbs(o) ? StepMost : ElsewhereMost)) most = Mathf.Max(most, by);
        return most;
    }

    static bool FromASquare(Levelled level, FreshWay w) => level.CourtAt(w.Flat(0), BySquare) != null || level.CourtAt(w.Flat(w.line.Count - 1), BySquare) != null;

    static float Long(FreshWay w)
    {
        float all = 0f;
        for (int k = 1; k < w.line.Count; k++) all += (w.Flat(k) - w.Flat(k - 1)).magnitude;
        return all;
    }

    static bool Climbs(FreshWay w)
    {
        for (int k = 1; k < w.line.Count; k++)
            if (StairLandings.ClimbsBy(w, k)) return true;
        return false;
    }

    public static float Step(FreshWay w, FreshWay stair)
    {
        float most = 0f;
        for (int k = 1; k < w.line.Count; k++)
        {
            Vector2 a = w.Flat(k - 1), way = w.Flat(k) - a;
            float far = way.magnitude;
            var side = new Vector2(way.y, -way.x) / Mathf.Max(far, 0.01f) * (w.half * 0.6f);
            for (float t = 0f; t <= far; t += Every)
                foreach (float line in Lines) most = Mathf.Max(most, AtItsEdge(stair, a + way * (t / Mathf.Max(far, 0.01f)) + side * line, Mathf.Lerp(w.line[k - 1].y, w.line[k].y, t / Mathf.Max(far, 0.01f))));
        }
        return most;
    }

    static readonly float[] Lines = { -1f, 0f, 1f };

    static float AtItsEdge(FreshWay stair, Vector2 p, float y) => stair.Within(p, stair.half + Outside) && stair.Nearest(p, out float on) >= stair.half - Inside ? Mathf.Abs(on - y) : 0f;
}
