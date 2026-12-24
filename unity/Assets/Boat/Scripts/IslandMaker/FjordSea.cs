using System;
using System.Collections.Generic;
using UnityEngine;

// The sea round the fjord island (C168): the shelf falling to its floor, the skerries and the sounds between them, the rocks at the inlets' mouths, the reef, and the room kept for a ship's lane.
public static class FjordSea
{
    public const float ShelfDrop = 0.06f, ShelfFloor = -42f;
    public const float ChannelDeep = 17.5f, ChannelHalf = 60f, ChannelOut = 300f;
    public const float SecondLaneClear = 60f;
    public const float SkerryOut = 650f, SkerryLeast = 0.3f, SkerryMost = 1.05f, SkerryTop = 2.6f, SkerrySteep = 30f, SkerryLaneClear = 120f, SkerryFade = 100f, SkerryEdge = 80f;
    public const float CliffShelf = 120f;
    public const float ReefOut = 420f, ReefHalf = 32f, ReefShoal = -0.7f, ReefLeast = 250f;

    public static float Shelf(this FjordIsland f, Vector2 q, float d)
    {
        float shelf = d > -34f ? 0.2f + d * 0.05f : -1.5f + (d + 34f) * ShelfDrop;
        float cliff = Mathf.Max(-3f + 0.5f * d, -21f + 0.06f * (d + 36f));
        float steep = (1f - FjordGround.Ease(Mathf.Clamp01(f.StrandWidth(q) / CliffShelf))) * FjordGround.Ease(Mathf.Clamp01((Vector2.Distance(q, f.secondMouth) - 250f) / 300f));
        shelf = Mathf.Lerp(shelf, Mathf.Min(shelf, cliff), steep);
        return Mathf.Max(shelf + 1.5f * TestGround.Noise(q.x / 160f, q.y / 160f, 1726) * Mathf.Clamp01(-d / 60f), ShelfFloor + 2f * TestGround.Noise(q.x / 90f, q.y / 90f, 1684));
    }

    public static float Sea(this FjordIsland f, Vector2 q, float d)
    {
        float shelf = f.Shelf(q, d);
        float room = f.LaneRoom(q);
        float r = f.Relief(q) * room * Mathf.Clamp01((f.Reach - SkerryEdge - Vector2.Distance(q, FjordIsland.SiteMiddle)) / SkerryEdge);
        float rise = SkerryLeast + (SkerryMost - SkerryLeast) * Mathf.Clamp01(-d / SkerryOut);
        float rock = SkerryTop + SkerrySteep * (r - rise) + 0.8f * TestGround.Noise(q.x / 9f, q.y / 9f, 1689);
        if (rock < 0f) rock *= 4f;
        float sea = FjordGround.SoftMax(shelf + 2f * r * (1f - Mathf.Clamp01(-d / SkerryOut)), rock, 2f);
        sea = Mathf.Max(sea, f.MouthRocks(q, d));
        float reef = f.Reef(q, d) * room;
        if (reef <= 0f) return sea;
        float top = ReefShoal + 0.5f * TestGround.Noise(q.x / 15f, q.y / 15f, 1773);
        float stacks = ReefShoal + 16f * (TestGround.Noise(q.x / 24f, q.y / 24f, 1774) + 0.4f * TestGround.Noise(q.x / 8f, q.y / 8f, 1775) - 0.62f);
        if (stacks > 0f) top = Mathf.Max(top, stacks);
        return Mathf.Max(sea, Mathf.Lerp(sea, top, reef));
    }

    public static float MouthRocks(this FjordIsland f, Vector2 q, float d)
    {
        if (f.secondLane == null || d > -15f) return -1e4f;
        float near = Mathf.Exp(-FjordIsland.Sq(Vector2.Distance(q, f.SecondAt(f.secondShore)) / 230f));
        if (near < 0.05f) return -1e4f;
        float clear = Mathf.Clamp01((FjordIsland.ToLine(f.secondLane, q) - SecondLaneClear - 45f) / 25f) * Mathf.Clamp01((-d - 15f) / 30f);
        if (clear <= 0f) return -1e4f;
        float rock = SkerryTop + 22f * (TestGround.Noise(q.x / 26f + 4.4f, q.y / 26f, 1694) + 0.45f * TestGround.Noise(q.x / 9f, q.y / 9f + 2.2f, 1695) - 1.3f + 0.7f * near * clear);
        return rock < 0f ? 4f * rock : rock;
    }

    public static float Reef(this FjordIsland f, Vector2 q, float d)
    {
        if (d > -ReefLeast + ReefHalf) return 0f;
        float shore = Vector2.Distance(q, FjordIsland.SiteMiddle) + d;
        float want = Mathf.Min(ReefOut + 110f * TestGround.Noise(q.x / 260f, q.y / 260f + f.strandNoise.x, 1776) + 40f * TestGround.Noise(q.x / 90f, q.y / 90f, 1778), f.Reach - SkerryEdge - 70f - shore);
        if (want < ReefLeast) return 0f;
        float band = 1f - Mathf.Clamp01((Mathf.Abs(-d - want) - 0.35f * ReefHalf) / (0.65f * ReefHalf));
        if (band <= 0f) return 0f;
        float broken = FjordGround.Ease(Mathf.Clamp01((TestGround.Noise(q.x / 110f + f.strandNoise.y, q.y / 110f, 1777) - 0.05f) / 0.3f));
        float flat = FjordGround.Ease(Mathf.Clamp01((f.StrandWidth(q) - 60f) / 120f));
        return FjordGround.Ease(band) * broken * flat;
    }

    public static float LaneRoom(this FjordIsland f, Vector2 q)
    {
        float ragged = 25f * TestGround.Noise(q.x / 140f, q.y / 140f, 1727);
        float main = FjordValley.Segment(f.mainLane[0], f.mainLane[1], q) - SkerryLaneClear + ragged;
        float second = FjordIsland.ToLine(f.secondLane, q) - SecondLaneClear - 30f + 0.4f * ragged;
        return FjordGround.Ease(Mathf.Clamp01(Mathf.Min(main, second) / SkerryFade));
    }

    public static float SeaSide(this FjordIsland f, Vector2 q, float d)
    {
        float sea = f.Sea(q, d);
        if (-d > ChannelOut) return sea;
        float across = FjordValley.Segment(f.mainMouth - f.mainOut * 150f, f.mainMouth + f.mainOut * ChannelOut, q);
        float channel = -ChannelDeep + Mathf.Max(0f, across - ChannelHalf) * 0.4f;
        return FjordIsland.SoftMin(sea, channel, 4f);
    }
}
