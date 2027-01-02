// The home village under the game's own feet without the game (FeetOverSolids): the solids the game lays there, HomeVillageSolids' boxes and the shapes that stop one, the round huts' walls as Village lays them.
using System.Linq;
using UnityEngine;

public sealed class HomeFeet : FeetOverSolids
{
    public readonly HomeVillagePlan plan;

    public HomeFeet(HomeVillagePlan plan, HomeVillageShapes shapes, bool asItWas = false, bool felt = false) : base(plan.Ground, asItWas, felt)
    {
        this.plan = plan;
        foreach (var b in HomeVillageSolids.Of(plan)) Box(b);
        foreach (var h in plan.huts.Where(h => h.Round && !h.kept))
        {
            float top = h.floor - HutPlan.FloorUp, low = h.raise == HomeRaise.Platform ? top - 0.4f : h.groundLow - 0.15f;
            if (top - low >= 0.05f) Disc("hut footing", new Vector3(h.at.x, top + 0.02f, h.at.y), h.Radius + 0.25f, top - low + 0.02f);
        }
        foreach (var h in plan.huts.Where(h => h.Round)) Hut(new HutPlan.Hut(new Vector3(h.at.x, h.floor - HutPlan.FloorUp, h.at.y), h.Radius, h.wall, h.peak - h.eaves, h.eaves, h.doorTo));
        foreach (var mesh in new[] { shapes.stops, shapes.waitsAndStops })
            foreach (var k in asItWas ? mesh.skins : HomeVillageSolids.Stopping(mesh)) Shaped(k.look, k.vertices, k.triangles);
    }

    void Hut(HutPlan.Hut h)
    {
        int n = HutPlan.Panels(h.r);
        float step = 360f / n, half = step * 0.5f * Mathf.Deg2Rad, chord = 2f * h.r * Mathf.Sin(half), inset = h.r * Mathf.Cos(half);
        for (int k = 0; k < n; k++)
        {
            var turn = Quaternion.Euler(0f, h.doorTo + k * step, 0f);
            var middle = h.middle + turn * Vector3.forward * inset;
            if (k > 0) Box(new PlaceSolids.Box("hut wall", middle + Vector3.up * (h.wall * 0.5f), new Vector3(chord + 0.06f, h.wall, HutPlan.WallSolid), turn));
            else
            {
                const float rise = HutPlan.FloorUp + 0.02f, run = 0.9f;
                Box(new PlaceSolids.Box("hut threshold", middle + turn * new Vector3(0f, rise * 0.5f - 0.04f, run * 0.5f - 0.12f), new Vector3(run + 0.1f, 0.04f, chord - 0.1f), turn * Quaternion.Euler(0f, 90f, Mathf.Atan2(rise, run) * Mathf.Rad2Deg)));
            }
            if (k % 2 == 0 || k == n - 1) Box(new PlaceSolids.Box("hut post", h.middle + Quaternion.Euler(0f, h.doorTo + k * step + step * 0.5f, 0f) * Vector3.forward * (h.r + 0.1f) + Vector3.up * (h.wall * 0.5f), new Vector3(0.1f, h.wall, 0.1f), turn));
        }
        Disc("hut floor", h.middle + Vector3.up * HutPlan.FloorUp, h.r - 0.02f, HutPlan.FloorUp);
    }

    void Disc(string what, Vector3 top, float round, float deep)
    {
        for (int k = 0; k < 6; k++) Box(new PlaceSolids.Box(what, top + Vector3.down * (deep * 0.5f), new Vector3(round * 2f * Mathf.Cos(Mathf.PI / 12f), deep, round * 2f * Mathf.Sin(Mathf.PI / 12f)), Quaternion.Euler(0f, 30f * k, 0f)));
    }
}
