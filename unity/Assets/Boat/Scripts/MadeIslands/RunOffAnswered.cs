using System.Collections.Generic;
using UnityEngine;

// What the rain's run-off asks of an island (#1748, LandPlan/IRunOffSource), answered for every island: the gullies of its ground as planned, the beds of a made island's own rivers, the broken rock its thin falls run down where a planted isle has walls (#1770), and where its ground is drawn as sand.
public static class RunOffAnswered
{
    public static RunOffGround For(IslandPlan plan)
    {
        var rivers = HomesLand.Under(plan.made) is { } made ? made.shape.rivers.ConvertAll(r => r.plan) : null;
        var ground = Gullies.Of(plan.half, p => plan.Height(plan.centre + p), rivers, p => Sand(plan, p));
        if (plan.planted is { walls: true } && plan.Broken)
            foreach (var fall in ground.falls) OnTheRock(fall.at, p => plan.Standing(plan.centre + p));
        return ground;
    }

    public const float PointEvery = 3.5f;

    public static void OnTheRock(List<Vector3> at, System.Func<Vector2, float> top)
    {
        var was = at.ToArray();
        at.Clear();
        Vector3 On(Vector3 p) => new(p.x, Mathf.Max(top(new Vector2(p.x, p.z)), 0f), p.z);
        for (int k = 0; k < was.Length; k++)
        {
            int parts = k == 0 ? 1 : Mathf.Clamp(Mathf.CeilToInt(new Vector2(was[k].x - was[k - 1].x, was[k].z - was[k - 1].z).magnitude / PointEvery), 1, 6);
            for (int p = 1; p <= parts; p++) at.Add(On(k == 0 ? was[0] : Vector3.Lerp(was[k - 1], was[k], p / (float)parts)));
        }
    }

    static float Sand(IslandPlan plan, Vector2 local)
    {
        if (plan.made == null) return LandLook.SandOn(plan, local, plan.Height(plan.centre + local), 1f);
        plan.made.UnderAt(local, out float sand);
        return Mathf.Clamp01(0.5f + sand);
    }
}
