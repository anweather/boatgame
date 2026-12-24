using System;
using System.Collections.Generic;
using UnityEngine;

// What lies on the fjord island's ground (C168): water, ice-smoothed rock, scree, wood or grass by its height, its slope, its hollows and how it faces the sea; and what a foot finds there.
public static class FjordCovers
{
    public const float Breaks = 1.2f;

    public static bool OnTheDelta(this FjordIsland f, Vector2 q, float h) => h > 0.15f && FjordValley.Segment(f.secondApex, f.SecondEnd, q) < 2.6f;

    public static FjordCover CoverOf(this FjordIsland f, Vector2 s, float h, float slope, float hollow)
    {
        if (f.site.Outside(s) <= 0f) return FjordGround.Cover(s.x, s.y);
        if (h < FjordGround.Water) return FjordCover.Water;
        foreach (var v in f.valleys)
            if (v.Water(s, h)) return FjordCover.Water;
        if (f.OnTheDelta(s, h)) return FjordCover.Water;
        FjordForm form;
        if (h < 1.2f && slope < 0.3f) form = FjordForm.Flat;
        else if (h < 14f && slope < 0.2f && (hollow > 0.05f || f.Relief(s) < 0.08f)) form = FjordForm.Plain;
        else form = FjordForm.Rock;
        if (h < 8f && slope < 0.6f) return f.Shore(s, h, form, hollow);
        return FjordGround.Look(s.x, s.y, h, slope, hollow, form);
    }

    public static bool Breaking(this FjordIsland f, Vector2 q, float h)
    {
        if (h >= 0f || h < -Breaks) return false;
        float d = f.Inland(q);
        if (d > -15f) return false;
        if (f.Reef(q, d) > 0.2f) return true;
        return f.Exposure(q) > -0.2f && f.Shelter(q) < 0.3f && f.LaneRoom(q) > 0.5f;
    }

    public static float Exposure(this FjordIsland f, Vector2 q) => Vector2.Dot((q - FjordIsland.SiteMiddle).normalized, f.weather);

    public static float Shelter(this FjordIsland f, Vector2 q)
    {
        float inlet = 0f;
        float d = FjordValley.Nearest(f.secondLine, q, out float along, out _);
        if (along > FjordIsland.SecondOut + 120f) inlet = Mathf.Clamp01(1.4f - d / (1.2f * FjordIsland.SecondHeadHalf));
        inlet = Mathf.Max(inlet, Mathf.Clamp01(1.5f - FjordIsland.ToLine(f.through, q) / (1.6f * FjordIsland.ThroughHalf)) * Mathf.Clamp01((f.Inland(q) + 60f) / 120f));
        foreach (var v in f.valleys)
            if (v.mouthFloor < 0f && v.Near(q)) inlet = Mathf.Max(inlet, Mathf.Clamp01(1.5f - FjordIsland.ToLine(v.line, q) / (1.4f * v.half)));
        float cove = Mathf.Clamp01((f.Cove(q) - 12f) / 40f) * Mathf.Clamp01(0.6f - f.Exposure(q));
        return Mathf.Max(inlet, cove);
    }

    public static FjordCover Shore(this FjordIsland f, Vector2 q, float h, FjordForm form, float hollow)
    {
        float n = TestGround.Noise(q.x / 11f, q.y / 11f, 701) + 0.4f * TestGround.Noise(q.x / 3.5f, q.y / 3.5f, 702);
        float exposed = f.Exposure(q) + 0.25f * n;
        if (Vector2.Distance(q, f.secondApex) < FjordIsland.DeltaReach * 1.35f) return h < 0.45f ? FjordCover.Mud : h < 0.8f ? FjordCover.Sand : form == FjordForm.Rock ? FjordCover.Rock : n > 0.3f ? FjordCover.Moss : FjordCover.Grass;
        float shelter = f.Shelter(q);
        if (form != FjordForm.Rock && h < 1.6f)
        {
            if (shelter > 0.55f) return h < 0.5f && shelter > 0.85f ? FjordCover.Mud : FjordCover.Sand;
            if (shelter > 0.3f || exposed < -0.45f) return FjordCover.Shingle;
            return FjordCover.Rock;
        }
        if (exposed > 0.15f && h < 3f + 5f * exposed) return FjordCover.Rock;
        if (form == FjordForm.Rock) return exposed > -0.2f || n > 0.2f ? FjordCover.Rock : FjordCover.Heather;
        if (hollow > 0.05f) return n > 0.3f ? FjordCover.Moss : FjordCover.Grass;
        return n > 0.1f ? FjordCover.Heather : n > -0.35f ? FjordCover.Grass : FjordCover.Rock;
    }

    public static FjordCover Cover(this FjordIsland f, Vector2 island)
    {
        var s = f.site.ToSite(island);
        if (f.site.Outside(s) <= 0f) return FjordGround.Cover(s.x, s.y);
        float h = f.Height(island);
        const float e = 1f;
        float hx = f.Height(island + new Vector2(e, 0f)) - f.Height(island - new Vector2(e, 0f));
        float hz = f.Height(island + new Vector2(0f, e)) - f.Height(island - new Vector2(0f, e));
        float slope = Mathf.Sqrt(hx * hx + hz * hz) / (2f * e);
        const float r = 6f;
        float hollow = (f.Height(island + new Vector2(r, 0f)) + f.Height(island - new Vector2(r, 0f)) + f.Height(island + new Vector2(0f, r)) + f.Height(island - new Vector2(0f, r))) * 0.25f - h;
        return f.CoverOf(s, h, slope, hollow);
    }

    public static IslandGround GroundAt(this FjordIsland f, Vector2 island)
    {
        var cover = f.Cover(island);
        float h = f.Height(island);
        switch (cover)
        {
            case FjordCover.Water: return h < -3f ? IslandGround.Deep : h < 0f ? IslandGround.Shallows : IslandGround.River;
            case FjordCover.Mud:
            case FjordCover.Sand:
            case FjordCover.Shingle: return IslandGround.Beach;
            case FjordCover.Grass:
            case FjordCover.Moss: return h < 60f ? IslandGround.Low : IslandGround.Mid;
            case FjordCover.Heather: return h < 200f ? IslandGround.Mid : IslandGround.High;
            case FjordCover.Snow: return IslandGround.High;
            default:
                float hx = f.Height(island + new Vector2(1f, 0f)) - f.Height(island - new Vector2(1f, 0f));
                float hz = f.Height(island + new Vector2(0f, 1f)) - f.Height(island - new Vector2(0f, 1f));
                return Mathf.Sqrt(hx * hx + hz * hz) * 0.5f > 0.9f ? IslandGround.Cliff : IslandGround.High;
        }
    }
}
