using UnityEngine;

// What the hollow's rock is at a place (-hollow, and its web page): from nought to a half how white the flowstone lies on it, over that how trodden and paved it is, by the plan's ways, terraces and pillars.
public static class HollowStone
{
    public static float At(HollowSolid solid, Vector3 p, Vector3 n)
    {
        float noise = GorgeNoise.At(p.x / 13f, p.y / 13f, p.z / 13f, 91), fine = GorgeNoise.At(p.x / 4f, p.y / 9f, p.z / 4f, 92);
        var c = solid.At(p.x, p.z);
        float paved = Paved(c, p, n);
        if (paved > 0f) return 0.5f + 0.5f * paved;
        float flow = Mathf.Clamp01(0.5f + 0.8f * (noise + 0.25f * fine - 0.12f)) * (p.y > 34f ? 0.8f : 1f);
        flow = Mathf.Max(flow, Mathf.Clamp01((c.pillar + 6f) / 4f));
        if (p.x > 90f) flow = Mathf.Max(flow, HollowSolid.White(p.x, p.z) * Mathf.Clamp01((p.y - c.floor) / 3f) * Mathf.Clamp01((c.roof - 4f - p.y) / 7f));
        float terrace = Mathf.Clamp01((p.x + 106f) / 5f) * Mathf.Clamp01((c.floor + 4.2f - p.y) / 2f) * (p.y > 0.9f ? 1f : 0f) * Mathf.Clamp01(p.x > -2f ? (p.z + 34f - Mathf.Max(0f, 30f - p.x) * 0.6f) / 8f : 1f);
        return 0.5f * Mathf.Max(flow, terrace);
    }

    static float Paved(in HollowSolid.Column c, Vector3 p, Vector3 n)
    {
        float paved = 0f;
        if (n.y <= 0.5f) return 0f;
        if (p.y < c.floor + 0.5f && c.floor > 0.3f)
            foreach (var w in HollowPlan.Ways)
            {
                float d = HollowPlan.Off(w.at, p.x, p.z, out float up);
                if (Mathf.Abs(up - p.y) < 1f && w.name is not ("the long stair" or "the smith's way" or "the quiet walk" or "the way to the shout")) paved = Mathf.Max(paved, d < w.wide * 0.5f - 0.05f ? 0.55f + 0.45f * (1f - d / (w.wide * 0.5f)) : 0.55f * Mathf.Clamp01((w.wide * 0.5f + 0.55f - d) / 0.6f));
            }
        if (p.y < 3.4f && p.y > 2.6f)
            foreach (var (at, reach) in HollowPlan.Pads)
                if (at.y == 3f && at.x > 0f && at.x < 30f) paved = Mathf.Max(paved, Mathf.Clamp01((reach + 0.4f - Mathf.Sqrt((at.x - p.x) * (at.x - p.x) + (at.z - p.z) * (at.z - p.z))) / 0.8f));
        return paved;
    }
}
