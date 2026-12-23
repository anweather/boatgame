using System.Collections.Generic;
using UnityEngine;

// What a body cannot walk through of the new village, and what it stands on (#1631), as boxes in the plan's own metres, for each thing that stands (NewHomeStands) as far as it is raised: a home's stones or its deck with a slope up to it, its posts one by one as they are dug in, and its walls when it is whole, open at the door; the logs, the stacks, the seats, the canoes and what holds up the roofs. A sail, a net, a rope, a plant and the hopping stones stop nobody.
public static class NewHomeSolids
{
    public const float PostWide = 0.2f, PostHigh = 1.75f, WallThick = 0.16f, FloorFrom = 0.6f;

    public static List<NearSolids.Box> Of(HomeVillagePlan plan, Stood s, KitRecipe recipe, int step)
    {
        var all = new List<NearSolids.Box>();
        if (!s.solid) return all;
        if (s.home) Home(all, plan, plan.huts[s.hut], recipe, step);
        else Stops(all, s, recipe);
        return all;
    }

    static void Home(List<NearSolids.Box> all, HomeVillagePlan plan, HomeHut h, KitRecipe recipe, int step)
    {
        float share = RisingHome.ShareOf(step);
        var told = RisingSettings.Default;
        bool whole = step >= RisingHome.Steps, stilts = h.raise == HomeRaise.Stilts;
        if (h.form != HomeForm.Shed && (stilts ? share >= Mathf.Lerp(told.groundTo, told.postsTo, RisingHome.StiltsBy) : share >= told.groundTo * FloorFrom))
        {
            if (stilts)
            {
                const float past = 0.42f;
                all.Add(NearSolids.Decking(h.name + ", deck", h.at, h.floor, h.groundLow, h.wide + 2f * past, h.deep + 2f * past, h.doorTo));
                NearSolids.Ramp(all, h.name + ", steps", h.at + h.Front * (h.deep * 0.5f + past - 0.05f), h.floor, h.stepFoot + h.Front * 0.5f, plan.Ground, 1.2f);
            }
            else
            {
                float high = h.floor - h.groundLow + 0.2f;
                for (int k = 0; k < 4; k++) all.Add(new NearSolids.Box(h.name + ", floor", new Vector3(h.at.x, h.floor - high * 0.5f, h.at.y), new Vector3(h.wide * 0.98f, high, h.wide * 0.41f), Quaternion.Euler(0f, h.doorTo + 45f * k, 0f)));
                NearSolids.Threshold(all, h.name + ", doorstep", h.Door, h.Front, h.floor, plan.Ground, 1.1f);
            }
        }
        if (whole && h.Round) NearSolids.Ring(all, h);
        else if (whole && h.form != HomeForm.Shed) Walls(all, h);
        else
            foreach (var p in recipe.near)
                if (p.shape == SolidShape.Round && p.size.y > 1.4f && p.size.x < 0.3f && Mathf.Abs((p.turn * Vector3.up).y) > 0.97f) Post(all, h.name + ", post", new Vector3(h.at.x, h.floor, h.at.y), Quaternion.Euler(0f, h.doorTo, 0f), p.at);
    }

    static void Post(List<NearSolids.Box> all, string name, Vector3 corner, Quaternion turn, Vector3 at) => all.Add(new NearSolids.Box(name, corner + turn * new Vector3(at.x, PostHigh * 0.5f, at.z), new Vector3(PostWide, PostHigh, PostWide), turn));

    static void Walls(List<NearSolids.Box> all, HomeHut h)
    {
        float w = h.wide * 0.5f, d = h.deep * 0.5f, door = HomeVillageKit.DoorWide * 0.5f + 0.04f;
        var turn = Quaternion.Euler(0f, h.doorTo, 0f);
        void Wall(float x0, float z0, float x1, float z1) => all.Add(new NearSolids.Box(h.name + ", wall", new Vector3(h.at.x, h.floor + PostHigh * 0.5f, h.at.y) + turn * new Vector3((x0 + x1) * 0.5f, 0f, (z0 + z1) * 0.5f), new Vector3(Mathf.Max(WallThick, x1 - x0), PostHigh, Mathf.Max(WallThick, z1 - z0)), turn));
        Wall(-w, -d, w, -d);
        Wall(-w, -d, -w, d);
        Wall(w, -d, w, d);
        Wall(-w, d, -door, d);
        Wall(door, d, w, d);
    }

    static void Stops(List<NearSolids.Box> all, Stood s, KitRecipe recipe)
    {
        bool roofed = recipe.near.Exists(p => p.at.y > 1.6f);
        if (roofed)
        {
            foreach (var p in recipe.near)
                if (p.shape == SolidShape.Round && p.size.y > 1.4f && p.size.x < 0.3f && Mathf.Abs((p.turn * Vector3.up).y) > 0.9f) Post(all, s.name + ", post", s.corner, s.Turn, p.at);
            return;
        }
        if (recipe.near.Count == 0) return;
        Vector3 lo = Vector3.one * float.MaxValue, hi = -lo;
        foreach (var p in recipe.near)
        {
            p.Bounds(out var a, out var b);
            lo = Vector3.Min(lo, a);
            hi = Vector3.Max(hi, b);
        }
        foreach (var g in recipe.grown)
            foreach (var v in g.vertices)
            {
                lo = Vector3.Min(lo, v);
                hi = Vector3.Max(hi, v);
            }
        lo.y = Mathf.Max(lo.y, -0.1f);
        hi.y = Mathf.Min(hi.y, 1.1f);
        all.Add(new NearSolids.Box(s.name, s.corner + s.Turn * ((lo + hi) * 0.5f), Vector3.Max(hi - lo, Vector3.one * 0.1f), s.Turn));
    }
}
