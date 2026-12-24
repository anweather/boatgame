using System;
using UnityEngine;

// What the cave's shader asks of a corner of the ways' rock (WaysCorner): in look how white with dripstone, how wet, how open and how worn by hands it is; in work how small and how large the hollows the current left there are, how much mud lies on it, and how high it is over the river, all by the sums the two ways' own pages were made with.
public static class WaysStone
{
    public const float OverFrom = -1f, OverTo = 3f;

    static byte Byte(float v) => (byte)Mathf.RoundToInt(255f * Mathf.Clamp01(v));

    public static (Color32 look, Color32 work) At(HollowWays ways, Vector3 p, Vector3 way)
    {
        var rock = ways.rock;
        var worked = CaveLooks.At(rock, p, way);
        float small = worked.Small, large = worked.Large, over = OverTo, wet = Wet(rock, p), level = ways.run.Level(p.x, p.y, p.z);
        if (level > PassageRock.Dry && ways.run.At(p.x, p.y, p.z, out var here) && Mathf.Abs(here.off) < here.half + 24f)
        {
            over = p.y - level;
            float quick = Mathf.Clamp01(here.speed / 2.6f) * Mathf.Clamp01(2.4f - Mathf.Abs(here.off) / here.half);
            small = Mathf.Max(small * 0.3f, quick * Mathf.Clamp01((2.6f - over) / 1.2f));
            large = Mathf.Max(large * 0.4f, 0.7f * (1f - quick) * Mathf.Clamp01((3f - over) / 1.5f));
            wet = Mathf.Max(wet, Mathf.Clamp01((0.35f - over) / 0.3f));
        }
        return (new Color32(Byte(White(rock, p, way)), Byte(wet), Byte(Open(rock, p, way)), Byte(worked.Worn)), new Color32(Byte(small), Byte(large), Byte(worked.Mud), Byte((over - OverFrom) / (OverTo - OverFrom))));
    }

    static float Open(PassageRock rock, Vector3 p, Vector3 way)
    {
        float sum = 0f, whole = 0f;
        foreach (float far in new[] { 0.12f, 0.3f, 0.7f, 1.5f })
        {
            var q = p + way * far;
            float share = 1f / (1f + far);
            sum += share * Mathf.Clamp01(rock.Air(q.x, q.y, q.z) / far);
            whole += share;
        }
        return Mathf.Clamp01(sum / whole);
    }

    static float Wet(PassageRock rock, Vector3 p)
    {
        float wet = 0.35f + 0.65f * Mathf.Clamp01(GorgeNoise.At(p.x / 2.6f, p.y / 7f, p.z / 2.6f, 72) * 1.6f), water = rock.WaterAt(p.x, p.y + 0.1f, p.z);
        foreach (var h in rock.net.holds)
            if (!h.rope && !h.fromAbove && p.y > h.from.y - 1f && p.y < h.to.y + 1f && new Vector2(p.x - h.from.x, p.z - h.from.z).magnitude < 0.75f) wet = 1f;
        return water > PassageRock.Dry ? Mathf.Max(wet, Mathf.Clamp01(1.3f - (p.y - water) / 0.5f)) : wet;
    }

    static float White(PassageRock rock, Vector3 p, Vector3 way)
    {
        float most = 0f;
        foreach (var s in rock.net.stones)
        {
            if (s.kind == CaveStoneKind.Block || Mathf.Abs(p.x - s.at.x) > 5f || Mathf.Abs(p.z - s.at.z) > 5f) continue;
            float flat = new Vector2(p.x - s.at.x, p.z - s.at.z).magnitude, lo = s.kind == CaveStoneKind.Hanging ? s.at.y - s.half.y : s.at.y, hi = s.kind == CaveStoneKind.Hanging ? s.at.y : s.at.y + s.half.y;
            if (flat > s.half.x * 2f + 0.6f || p.y < lo - 0.6f || p.y > hi + 0.6f) continue;
            most = Mathf.Max(most, Mathf.Clamp01(1.25f - (flat - s.half.x) / (0.22f + s.half.x)));
        }
        if (p.x < 40f) return most;
        float runs = Mathf.Clamp01(GorgeNoise.At(p.x / 3.2f, p.y / 14f, p.z / 3.2f, 71) * 2.6f - 1.1f) * Mathf.Clamp01(1.2f - Mathf.Abs(way.y) * 1.4f);
        string place = rock.PlaceAt(p.x, p.y, p.z);
        if (place is "the still pool" or "the black glass") most = Mathf.Max(most, 0.35f + runs);
        if (place is "the race" or "the last water" or "the low roof" or BlackRiver.Loud) runs = 0f;
        return Mathf.Clamp01(Mathf.Max(most, runs * 0.85f));
    }
}
