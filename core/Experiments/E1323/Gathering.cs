using System.Collections.Generic;
using UnityEngine;

// Experiment #1323's rule: how much an open-sea square gathers fish, from W15's currents (SeaCurrents): a band along each stream's edge, where its foam line is, and an eddy off each island's down-current point and off each channel's outflow; a thin floor elsewhere; a square within an island's waters (PlanWater.IslandWaters) as it is today.
public sealed class Gathering
{
    public const float EdgeWidth = 300f, LeeOff = 800f, LeeLong = 700f, LeeWide = 400f, LeastFlow = 0.2f;
    public const float OutflowLong = 600f, OutflowWide = 400f;

    public sealed class Patch
    {
        public Vector2 at, along;
        public float alongSpread, acrossSpread;
        public bool channel;

        public float Share(Vector2 p)
        {
            var d = p - at;
            float u = Vector2.Dot(d, along) / alongSpread, v = (d.x * along.y - d.y * along.x) / acrossSpread;
            return Mathf.Exp(-0.5f * (u * u + v * v));
        }
    }

    public readonly SeaCurrents currents;
    public readonly List<IslandPlan> islands;
    public readonly List<Patch> patches = new();
    public float floor = 0.25f, edge = 1f, lee = 1f, scale = 1f;

    public Gathering(SeaCurrents currents, List<IslandPlan> islands)
    {
        this.currents = currents;
        this.islands = islands;
        foreach (var p in islands)
        {
            var flow = Vector2.zero;
            for (int k = 0; k < 8; k++)
            {
                float a = k * Mathf.PI * 0.25f;
                flow += currents.At(p.centre + new Vector2(Mathf.Sin(a), Mathf.Cos(a)) * (p.half + 200f));
            }
            flow /= 8f;
            if (flow.magnitude < LeastFlow) continue;
            var way = flow.normalized;
            patches.Add(new Patch { at = p.centre + way * (p.half + LeeOff), along = way, alongSpread = LeeLong, acrossSpread = Mathf.Max(LeeWide, p.half * 0.6f) });
        }
        foreach (var c in currents.channels)
        {
            var along = (c.b - c.a).normalized;
            var middle = c.a + along * (c.ra + c.gap * 0.5f);
            patches.Add(new Patch { at = middle + c.way * (c.half * 1.25f), along = c.way, alongSpread = OutflowLong, acrossSpread = OutflowWide + c.gap * 0.4f, channel = true });
        }
    }

    public float FromFoam(Vector2 at)
    {
        var b = currents.belts;
        float f = b.Across(at) - b.Band(at);
        float fromMiddle = Mathf.Abs(f - 0.5f) * b.width;
        return Mathf.Abs(fromMiddle - (SeaCurrents.StreamHalf + SeaCurrents.StreamFade * 0.5f));
    }

    public bool Open(Vector2 at)
    {
        foreach (var p in islands)
            if ((p.centre - at).magnitude < p.half + PlanWater.IslandWaters) return false;
        return true;
    }

    public float EdgeShare(Vector2 at)
    {
        float d = FromFoam(at) / EdgeWidth;
        return Mathf.Exp(-0.5f * d * d);
    }

    public float LeeShare(Vector2 at)
    {
        float most = 0f;
        foreach (var p in patches) most = Mathf.Max(most, p.Share(at));
        return most;
    }

    public float Raw(Vector2 at) => floor + edge * EdgeShare(at) + lee * LeeShare(at);

    public float At(Vector2 at) => Open(at) ? scale * Raw(at) : 1f;
}
