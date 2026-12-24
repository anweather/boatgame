// What water, mud and hands did to the rock at a place of the way in: which way the current went and how fast (its hollows small where it was tight, large where it was slow), how high the last flood left its mud, and where three hundred years of shoulders and hands have polished it.
using UnityEngine;

public struct CaveLooks
{
    public Vector3 Flow;
    public float Small, Large, Mud, Worn;

    public static CaveLooks At(PassageRock rock, Vector3 p, Vector3 way)
    {
        var look = new CaveLooks { Flow = new Vector3(0.7f, 0f, 0.7f) };
        var q = p + way * 0.12f;
        int step = rock.StepAt(q.x, q.y, q.z);
        float roof = Flood(p.x, p.z), mud = Mathf.Clamp01((roof - p.y + 0.06f * GorgeNoise.At(p.x / 0.7f, 1f, p.z / 0.7f, 91)) / 0.09f);
        if (step >= 0)
        {
            rock.Along(step, p.x, p.z, out var on, out var along);
            var passage = rock.PassageOf(step);
            var here = rock.PointOf(step);
            var flat = new Vector3(along.x, 0f, along.z);
            if (flat.magnitude > 0.2f) look.Flow = flat.normalized;
            float open = passage.kind == PassageKind.Shaft ? here.wide * here.wide : here.wide * Mathf.Min(here.high, 2.5f), up = p.y - on.y, side = 1f - Mathf.Abs(way.y);
            float worked = passage.kind == PassageKind.Shaft ? 0.25f : 1f;
            look.Small = worked * Mathf.Clamp01((3.1f - open) / 0.9f);
            look.Large = worked * Mathf.Clamp01((open - 2.6f) / 0.9f) * Mathf.Clamp01((7f - here.wide) / 2f);
            if (passage.right && passage.kind != PassageKind.Shaft && here.wide < 2.3f)
            {
                float tight = Mathf.Clamp01((2.1f - here.wide) / 1f), hip = Mathf.Clamp01(1f - Mathf.Abs(up - 0.95f) / 0.38f), patch = Mathf.Clamp01(0.75f + GorgeNoise.At(p.x / 1.7f, 3f, p.z / 1.7f, 92));
                look.Worn = side * hip * patch * tight;
                float off = Vector3.Distance(new Vector3(p.x, 0f, p.z), new Vector3(on.x, 0f, on.z));
                look.Worn = Mathf.Max(look.Worn, Mathf.Clamp01(way.y) * Mathf.Clamp01(1f - off / 0.3f) * 0.7f);
            }
            if (passage.rill > 0f || roof < p.y) mud = Mathf.Max(mud, Mathf.Clamp01((on.y + 0.1f - p.y) / 0.08f) * Mathf.Clamp01(way.y * 2f) * Mathf.Clamp01(GorgeNoise.At(p.x / 1.3f, 5f, p.z / 1.3f, 93) * 2f + 0.5f));
        }
        else look.Large = 0.35f;
        foreach (var h in rock.net.holds)
        {
            float y = Mathf.Clamp(p.y, h.from.y - 1f, h.to.y + 0.5f), t = (y - h.from.y) / (h.to.y - h.from.y);
            var by = Vector3.LerpUnclamped(h.from, h.to, t);
            look.Worn = Mathf.Max(look.Worn, 0.8f * Mathf.Clamp01(1.3f - Vector3.Distance(p, by) / 0.42f) * Mathf.Clamp01(0.6f + GorgeNoise.At(p.x / 0.3f, p.y / 0.16f, p.z / 0.3f, 94) * 1.4f));
        }
        look.Mud = mud * (1f - 0.7f * look.Worn);
        return look;
    }

    static float Flood(float x, float z)
    {
        if (x < 60f) return -99f;
        if (x < 136f) return x > 112.5f ? 9.42f : -99f;
        if (x < 255f && z < 87f) return 2.05f;
        if (x > 232f && x < 260f && z > 140f) return 0.75f;
        return -99f;
    }
}
