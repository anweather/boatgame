using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

// How the home village's people come up and down the stone faces of its terraces: by the steps laid where a way crosses one (HomeVillageSolids.Flights), or round its end. A walk that would go straight over a face where no steps are is led round over a grid of the ground about the terraces, made once a village and only when somebody would; every other walk is left as it was.
public sealed class HomeTerraces
{
    public const float AFace = 0.7f, BesideTheSteps = 0.3f, About = 10f, Every = 0.8f, OffAHouse = 0.3f, StepUp = 0.24f, Steepest = 0.8f;

    static readonly ConditionalWeakTable<HomeVillagePlan, HomeTerraces> known = new();

    readonly HomeVillagePlan plan;
    readonly List<(int wall, float from, float to)> steps;
    YardGround ground;

    HomeTerraces(HomeVillagePlan plan)
    {
        this.plan = plan;
        steps = HomeVillageSolids.Flights(plan);
    }

    public static HomeTerraces Of(HomeVillagePlan plan) => known.GetValue(plan, p => new HomeTerraces(p));

    public static IReadOnlyList<Vector2> Round(HomeVillagePlan plan, IReadOnlyList<Vector2> way) => plan.works == null || plan.works.walls.Count == 0 ? way : Of(plan).Round(way);

    IReadOnlyList<Vector2> Round(IReadOnlyList<Vector2> way)
    {
        List<Vector2> led = null;
        for (int i = 1; i < way.Count; i++)
        {
            var round = OverAFace(way[i - 1], way[i]) ? Ground.Way(way[i - 1], way[i]) : null;
            if (round != null && led == null)
            {
                led = new List<Vector2>();
                for (int k = 0; k < i; k++) led.Add(way[k]);
            }
            if (round != null) led.AddRange(round.GetRange(1, round.Count - 1));
            else led?.Add(way[i]);
        }
        return led ?? way;
    }

    public bool OverAFace(Vector2 a, Vector2 b)
    {
        int parts = Mathf.Max(1, Mathf.CeilToInt((b - a).magnitude / Every));
        for (int k = 0; k < parts; k++)
        {
            Vector2 p = Vector2.Lerp(a, b, k / (float)parts), q = Vector2.Lerp(a, b, (k + 1) / (float)parts);
            if (Mathf.Abs(plan.Ground(q) - plan.Ground(p)) < AFace) continue;
            var past = (q - p).normalized * GroundWorks.WallThick;
            if (plan.pads.Exists(d => d.pad.Outside(p) < GroundWorks.WallThick || d.pad.Outside(q) < GroundWorks.WallThick) && !steps.Exists(f => OnTheSteps(f, p - past, q + past))) return true;
        }
        return false;
    }

    bool OnTheSteps((int wall, float from, float to) f, Vector2 a, Vector2 b)
    {
        for (int k = 0; k <= 12; k++)
            if (Along(f, Vector2.Lerp(a, b, k / 12f), out float out_) && Mathf.Abs(out_) < GroundWorks.WallThick) return true;
        return false;
    }

    bool Along((int wall, float from, float to) f, Vector2 p, out float out_)
    {
        var w = plan.works.walls[f.wall];
        float along = Vector2.Dot(p - w.from, (w.to - w.from).normalized);
        out_ = Vector2.Dot(p - w.from, w.outward);
        return along > f.from - BesideTheSteps && along < f.to + BesideTheSteps;
    }

    YardGround Ground
    {
        get
        {
            lock (steps)
            {
                if (ground != null) return ground;
                Vector2 lo = plan.pads[0].pad.centre, hi = lo;
                foreach (var p in plan.pads)
                {
                    var half = Vector2.one * (Mathf.Max(p.pad.wide, p.pad.deep) * 0.71f + About);
                    (lo, hi) = (Vector2.Min(lo, p.pad.centre - half), Vector2.Max(hi, p.pad.centre + half));
                }
                return ground = new YardGround(lo, hi, High, p => plan.Ground(p) < HomeVillage.DryFoot * 0.5f || plan.huts.Exists(h => h.form != HomeForm.Shed && h.Outside(p) < OffAHouse && HomeWay.Segment(p, h.Door, h.DoorOut) > OffAHouse)) { ledge = StepUp, climbs = Steepest };
            }
        }
    }

    float High(Vector2 p)
    {
        float high = plan.Ground(p);
        const float from = GroundWorks.WallBack - 0.6f, to = GroundWorks.WallThick + WorkedGround.PastTheFace + HomeVillageSolids.FlightRun;
        foreach (var f in steps)
        {
            if (!Along(f, p, out float out_) || out_ < from || out_ > to) continue;
            var w = plan.works.walls[f.wall];
            high = Mathf.Lerp(w.top, plan.Ground(p + w.outward * (to - out_)), Mathf.InverseLerp(from, to, out_));
        }
        return high;
    }
}
