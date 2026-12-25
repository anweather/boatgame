using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The light of a building's rooms said from what its recipe already holds, for a kit that says its rooms (KitRecipe.rooms) and its glows but no storeys: a storey a floor, its box the rooms' with a body's width given back to the walls and as high as the next floor or the block's top, daylight in at its doors and at each glow of the look a kit marks its openings with (taken out of the glows), and of the glows inside it the greatest flame its fire, the greatest plain lamp its lamp, a glow in a coloured pane's look a window, and the rest its small lights.
public static class KitRoomed
{
    const float ToTheWall = KitRecipe.Body + 0.15f, DoorUp = 1.1f, Slack = 0.6f, LeastHigh = 2.4f, Pane = 0.15f;

    public static void Light(KitRecipe r, string daylight = null, params string[] panes)
    {
        if (r.storeys.Count > 0 || r.rooms.Count == 0) return;
        float top = r.block.Count == 0 ? float.NaN : r.block.Max(b => b.at.y + b.size.y * 0.5f);
        var floors = r.rooms.Where(q => q.walled).GroupBy(q => Mathf.RoundToInt(q.lo.y * 5f)).OrderBy(g => g.Key).ToList();
        for (int i = 0; i < floors.Count; i++)
        {
            var lo = floors[i].Select(q => q.lo).Aggregate(Vector3.Min) - new Vector3(ToTheWall, 0f, ToTheWall);
            var hi = floors[i].Select(q => q.hi).Aggregate(Vector3.Max) + new Vector3(ToTheWall, 0f, ToTheWall);
            hi.y = i + 1 < floors.Count ? floors[i + 1].First().lo.y - 0.05f : float.IsNaN(top) ? hi.y : Mathf.Max(top, lo.y + LeastHigh);
            var s = new KitStorey { lo = lo, hi = hi, faces = true };
            foreach (var d in r.doors.Where(d => Mathf.Abs(d.at.y - lo.y) < 0.6f)) s.doors.Add(d.at + Vector3.up * DoorUp);
            r.storeys.Add(s);
        }
        Burn(r, daylight, panes);
    }

    public static void Burn(KitRecipe r, string daylight = null, params string[] panes)
    {
        var burning = new List<KitSolid>();
        foreach (var g in r.glows.Where(g => g.look != CityLooks.SmokeHole).OrderByDescending(g => g.size.x).ToList())
        {
            var s = r.storeys.Find(q => q.Holds(g.at)) ?? r.storeys.Find(q => q.Holds(g.at, Slack));
            if (s == null) continue;
            if (g.look == daylight)
            {
                if (s.doors.All(d => Vector3.Distance(d, g.at) > 1.5f)) s.Open((g.at, Mathf.Min(1f, g.size.x)));
                burning.Add(g);
            }
            else if (g.shape == SolidShape.Box && Mathf.Min(g.size.x, g.size.z) < Pane) s.Open((g.at, Mathf.Min(1f, Mathf.Max(g.size.x, g.size.z))));
            else if (panes.Contains(g.look)) s.windows.Add((g.at, g.size.x, g.look));
            else if (g.look.StartsWith(CityLooks.HomeFlameHigh) && s.fire == null) s.fire = g.at;
            else if (g.look == CityLooks.Glow && s.lamp == null) s.lamp = g.at;
            else s.small.Add((g.at, Mathf.Min(1f, g.size.x), g.look));
        }
        foreach (var g in burning) r.glows.Remove(g);
    }
}
