using System;
using System.Collections.Generic;
using UnityEngine;

// The yard round the crew's ship while she is built (-ship-on-the-slip, #1655), in her own frame and inside a city's plot (16 m by 40 m): the two ways she will go down, on sleepers, their rollers; the keel blocks, split down below her keel once her cradle has her; the props under the turn of her bilge, each on its own foot; staging that follows her sides at two heights, with two ramps up to it, a gap in her side to go in by and a step up to her gangway once she is decked; the crane of two spars, which stands where that stage's work is; and at her bow, by the street, the steam box over its fire, the loft's floor with her frames' lines chalked on it in their true size, the timber sorted by what it will be (grown crooks for frames, baulks for beams, planks stacked open to the wind, her three masts), the tar kettle and the wright's bench. What lies there is less as she is more.
public static class SlipYard
{
    const string Board = CityLooks.ShipBoard, Oak = CityLooks.ShipOak, Pale = CityLooks.ShipOakPale, Dark = CityLooks.ShipOakDark, Beam = CityLooks.ShipBeam, Log = CityLooks.OldLog, Iron = CityLooks.Soot, Trodden = CityLooks.ShipTrodden;
    public const float G = -6.7f, Lower = -3.65f, Upper = -0.75f, Half = 7.95f, WaysAt = 1.5f, WayHigh = 0.24f, RollerThick = 0.16f;
    public const float StagingFrom = -12.4f, StagingTo = 10.6f, StagingWide = 1.15f, StagingOff = 0.75f, Bay = 3.2857f, LegsOut = 7.65f, LegsHigh = 21.9f;
    public const float RampOut = 6.35f, RampWide = 0.85f, LowRampFoot = 14.2f, LowRampTop = 9.1f, HighRampFoot = 8.3f, HighRampTop = 3f;
    public static readonly Vector3 Bench = new(2.4f, G, 18.6f), Kettle = new(4.9f, G, 13.6f), Loft = new(-3.9f, G, 18.6f), Steam = new(6.5f, G, 18.4f);
    public const float LoftWide = 7.6f, LoftLong = 6f, BenchHigh = 0.86f, SteamLong = 7f;

    public static float SideOf(float z) => ShipParts.Half(Mathf.Clamp(z, -13.4f, 13.2f)) + StagingOff;

    public static KitRecipe Laid(ShipDress d, SlipLie lie, bool launching = false)
    {
        var w = new ShipWright("the slip");
        Ways(w, lie);
        Blocks(w, d);
        if (!launching) for (int k = 0; k < SlipLaunch.Props; k++) Prop(w, d, k, 0f);
        if (d.stage == ShipStage.Keel && !d.unlaid) KeelProps(w);
        if (d.stage >= ShipStage.Ribs || d.done > 2) Staging(w, d, launching);
        Crane(w, d);
        LoftFloor(w);
        SteamBox(w);
        Timber(w, d);
        Fire(w);
        WrightsBench(w);
        if (!launching && d.stage == ShipStage.SailsAndName) Cradle(w);
        return w.r;
    }

    static void Ways(ShipWright w, SlipLie lie)
    {
        float end = lie.InHer(new Vector3(0f, lie.Ground(lie.FootAt), lie.FootAt)).z;
        var line = new List<float> { 15f, lie.bedEnds, end };
        foreach (float s in new[] { -1f, 1f })
            for (int i = 1; i < line.Count; i++)
                w.Timber(i == 1 ? Board : CityLooks.WetLog, new Vector3(s * WaysAt, lie.FrameGround(line[i]) + WayHigh * 0.5f, line[i]), new Vector3(s * WaysAt, lie.FrameGround(line[i - 1]) + WayHigh * 0.5f, line[i - 1]), 0.5f, WayHigh, Vector3.up);
        for (float z = 14.4f; z > end; z -= z > lie.bedEnds ? 1.6f : 3.2f)
        {
            float y = lie.FrameGround(z) + 0.02f;
            w.Timber(Log, new Vector3(-2.5f, y, z), new Vector3(2.5f, y, z), 0.26f, 0.12f, Vector3.up);
        }
    }

    public static IEnumerable<float> BlocksAt()
    {
        for (float z = -10.2f; z <= 10.9f; z += 1.8f) yield return z;
    }

    public static float KeelUnder(float z) => HullPlan.BottomAt(ShipPlan.Lines, z) - Mathf.Lerp(ShipPlan.KeelDepth, ShipParts.KeelEnds, Mathf.Pow(Mathf.Abs(z) / 11.2f, 2f));

    public static float BlockTop(ShipDress d, float z) => d.stage == ShipStage.SailsAndName ? Mathf.Min(KeelUnder(z), KeelUnder(0f) - 0.12f) : KeelUnder(z);

    static void Blocks(ShipWright w, ShipDress d)
    {
        foreach (float z in BlocksAt())
        {
            float high = BlockTop(d, z) - G;
            int n = Mathf.Max(2, Mathf.RoundToInt(high / 0.26f));
            for (int k = 0; k < n; k++) w.Box(k % 2 == 0 ? Log : Dark, new Vector3(0f, G + high * (k + 0.5f) / n, z), new Vector3(1.25f - 0.6f * k / n, high / n - 0.01f, 0.36f), Quaternion.Euler(0f, 5f * (ShipWright.U(k + (int)(z * 9f), 61) - 0.5f), 0f));
        }
    }

    public static (Vector3 foot, Vector3 head) PropLine(int k)
    {
        float side = k % 2 == 0 ? -1f : 1f, z = Mathf.Lerp(-9.9f, 9.9f, k / 2 / (SlipLaunch.Props / 2 - 1f));
        float bottom = HullPlan.BottomAt(ShipPlan.Lines, z), y = bottom + (z > 8f ? 1.7f : z < -8f ? 1.5f : 1.05f);
        var head = ShipMadeHull.SideAt(z, y, side, 0.02f);
        return (new Vector3(side * (Mathf.Abs(head.x) + 1.15f), G, z), head);
    }

    public static bool PropStands(ShipDress d, int k)
    {
        if (d.unlaid) return false;
        if (d.stage >= ShipStage.Ribs) return true;
        float z = PropLine(k).head.z;
        for (int n = 0; n < SlipGrowth.FramesUp(d); n++) if (Mathf.Abs(SlipGrowth.Frames[n] - z) < 0.5f) return true;
        return false;
    }

    public static void Prop(ShipWright w, ShipDress d, int k, float fallen)
    {
        if (!PropStands(d, k)) return;
        var (foot, head) = PropLine(k);
        var stick = head - foot;
        float side = Mathf.Sign(foot.x), lean = Mathf.Atan2(-side * stick.x, stick.y) * Mathf.Rad2Deg;
        var turn = Quaternion.AngleAxis(-side * fallen * (lean + 87f), Vector3.forward);
        w.Spar(Log, foot + Vector3.up * 0.1f, foot + Vector3.up * 0.1f + turn * stick, 0.2f, 0.16f, 6);
        w.Box(Oak, foot + new Vector3(side * 0.05f, 0.06f, 0f), new Vector3(0.7f, 0.12f, 0.42f));
        if (fallen <= 0f) w.Box(Pale, foot + new Vector3(side * 0.22f, 0.17f, 0f), new Vector3(0.34f, 0.1f, 0.16f));
    }

    static void KeelProps(ShipWright w)
    {
        foreach (float t in new[] { 0.55f, 0.9f })
        {
            var at = ShipParts.StemLine(t);
            foreach (float s in new[] { -1f, 1f }) Stay(w, new Vector3(s * (2f + 1.6f * t), G, at.z - 0.8f - t), at + new Vector3(s * 0.15f, 0f, -0.1f));
        }
        foreach (float y in new[] { -2.4f, 0.1f })
            foreach (float s in new[] { -1f, 1f }) Stay(w, new Vector3(s * (3.6f + 0.35f * y), G, ShipPlan.Stern + 1.2f), new Vector3(s * 0.14f, y, ShipPlan.Stern - 0.1f));
        foreach (float z in new[] { -8f, -3f, 3f, 8f })
            foreach (float s in new[] { -1f, 1f }) Stay(w, new Vector3(s * 1.05f, G, z), new Vector3(s * 0.14f, KeelUnder(z) + 0.4f, z), 0.11f);
    }

    static void Stay(ShipWright w, Vector3 foot, Vector3 head, float thick = 0.17f)
    {
        w.Spar(Log, foot, head, thick, thick * 0.8f, 6);
        w.Box(Oak, foot + Vector3.up * 0.05f, new Vector3(0.4f, 0.1f, 0.34f));
    }

    public const int StruckForTheLaunch = 2;

    public static bool HasUpper(ShipDress d) => d.stage >= ShipStage.Ribs;

    static void Staging(ShipWright w, ShipDress d, bool launching)
    {
        int bays = Mathf.RoundToInt((StagingTo - StagingFrom) / Bay);
        foreach (float s in new[] { -1f, 1f })
        {
            float X(float z, float t) => s * (SideOf(z) + StagingWide * t);
            for (int k = d.stage == ShipStage.SailsAndName ? StruckForTheLaunch : 0; k <= bays; k++)
            {
                float z = StagingFrom + Bay * k, high = HasUpper(d) ? Upper + 1.05f : Lower + 1f;
                foreach (float t in new[] { -0.06f, 1.06f }) w.Spar(Log, new Vector3(X(z, t), G, z), new Vector3(X(z, t), t > 0.5f ? high : (HasUpper(d) ? Upper : Lower) - 0.02f, z), 0.15f, 0.11f, 6);
                foreach (float y in HasUpper(d) ? new[] { Lower, Upper } : new[] { Lower })
                {
                    w.Spar(Log, new Vector3(X(z, -0.2f), y - 0.12f, z + 0.12f), new Vector3(X(z, 1.25f), y - 0.12f, z + 0.12f), 0.12f, 0.11f, 6);
                    foreach (float t in new[] { -0.06f, 1.06f }) w.Band(new Vector3(X(z, t), y - 0.12f, z + 0.03f), new Vector3(0f, 1f, 0.6f).normalized, 0.09f, 0.03f, k);
                }
                if (k == bays) continue;
                float b = z + Bay;
                foreach (float y in HasUpper(d) ? new[] { Lower, Upper } : new[] { Lower })
                {
                    for (int p = 0; p < 4; p++)
                    {
                        float t = 0.13f + 0.245f * p, lap = 0.12f * (p % 2);
                        w.Timber((p + k) % 3 == 0 ? Trodden : (p + k) % 3 == 1 ? Board : Pale, new Vector3(X(z, t), y - 0.03f, z - lap), new Vector3(X(b, t), y - 0.03f, b - lap - 0.02f), 0.26f, 0.055f, Vector3.up);
                    }
                    bool gap = s < 0f && (y < Upper - 1f ? k == 6 : k == 4);
                    if (!gap) w.Spar(Log, new Vector3(X(z, 1.1f), y + 0.98f, z), new Vector3(X(b, 1.1f), y + 0.98f, b), 0.07f, 0.06f, 5);
                }
                if (k % 2 == 0) w.Spar(Log, new Vector3(X(z, 1.12f), G + 0.1f, z), new Vector3(X(b, 1.12f), (HasUpper(d) ? Upper : Lower) - 0.2f, b), 0.1f, 0.09f, 5);
            }
        }
        Landing(w, Lower, LowRampTop, HighRampFoot);
        SlipShip.Ramp(w, new Vector3(-RampOut, Lower, LowRampTop), new Vector3(-RampOut, G, LowRampFoot), RampWide, 9);
        Banister(w, new Vector3(-RampOut, Lower, LowRampTop), new Vector3(-RampOut, G, LowRampFoot));
        if (!HasUpper(d)) return;
        SlipShip.Ramp(w, new Vector3(-RampOut, Upper, HighRampTop), new Vector3(-RampOut, Lower, HighRampFoot), RampWide, 12);
        Banister(w, new Vector3(-RampOut, Upper, HighRampTop), new Vector3(-RampOut, Lower, HighRampFoot));
        Landing(w, Upper, HighRampTop, HighRampTop - 0.95f);
        if (!launching) Brow(w, d);
    }

    static void Banister(ShipWright w, Vector3 top, Vector3 foot)
    {
        float x = -RampOut - RampWide * 0.5f - 0.05f;
        for (int k = 0; k < 3; k++)
        {
            var at = Vector3.Lerp(top, foot, 0.04f + 0.44f * k);
            w.Spar(Log, new Vector3(x, G, at.z), new Vector3(x, at.y + 1f, at.z), 0.11f, 0.09f, 6);
        }
        w.Spar(Log, new Vector3(x, top.y + 0.95f, top.z), new Vector3(x, Vector3.Lerp(top, foot, 0.94f).y + 0.95f, Mathf.Lerp(top.z, foot.z, 0.94f)), 0.07f, 0.06f, 5);
    }

    static void Landing(ShipWright w, float y, float a, float b)
    {
        float outer = RampOut + RampWide * 0.5f + 0.05f, wide = Mathf.Abs(a - b);
        for (int k = 0; k < 3; k++)
        {
            float z = Mathf.Lerp(a, b, (k + 0.5f) / 3f);
            w.Timber(k == 1 ? Trodden : Board, new Vector3(-outer, y - 0.03f, z), new Vector3(-(SideOf(z) + StagingWide * 0.85f), y - 0.025f, z), wide / 3f - 0.02f, 0.055f, Vector3.up);
        }
        foreach (float z in new[] { a - 0.08f * Mathf.Sign(a - b), b + 0.08f * Mathf.Sign(a - b) })
            foreach (float x in new[] { outer - 0.08f, RampOut - RampWide * 0.5f - 0.1f })
                w.Spar(Log, new Vector3(-x, G, z), new Vector3(-x, y - 0.06f, z), 0.13f, 0.11f, 6);
    }

    public static readonly (float x0, float x1, float up)[] BrowSteps = { (3.9f, 4.35f, 0.3f), (3.42f, 3.9f, 0.58f) };

    static void Brow(ShipWright w, ShipDress d)
    {
        float z = SlipGrowth.WayInAt;
        if (d.Built(ShipStage.DeckAndMasts))
        {
            foreach (var (x0, x1, up) in BrowSteps) w.Box(Trodden, new Vector3(-(x0 + x1) * 0.5f, Upper + up - 0.03f, z), new Vector3(x1 - x0 - 0.02f, 0.06f, 0.9f));
            foreach (float s in new[] { -0.42f, 0.42f }) w.Timber(Beam, new Vector3(-4.5f, Upper + 0.02f, z + s), new Vector3(-3.45f, Upper + 0.5f, z + s), 0.07f, 0.16f, Vector3.up);
            return;
        }
        for (int k = 0; k < 3; k++) w.Timber(k == 1 ? Trodden : Board, new Vector3(-4.75f, Upper + 0.01f, z + 0.38f * (k - 1)), new Vector3(-3.4f, Upper + 0.01f, z + 0.38f * (k - 1)), 0.36f, 0.05f, Vector3.up);
    }

    public static float CraneAt(ShipDress d) => d.stage switch
    {
        ShipStage.DeckAndMasts => d.done < 4 ? LegsAmidships : LegsAtTheBow,
        ShipStage.SailsAndName => LegsAtTheBow,
        _ => LegsAmidships,
    };

    public const float LegsAmidships = 4.6f, LegsAtTheBow = 14.5f;

    static float Leans(ShipDress d) => d.stage switch
    {
        ShipStage.Keel => d.unlaid ? 0f : d.done == 0 ? 6f : -1.4f,
        ShipStage.Ribs => -1.4f,
        ShipStage.Planks => -5.4f,
        ShipStage.DeckAndMasts when d.done < 4 => ShipPlan.Masts[d.done < 1 ? 2 : d.done < 2 ? 0 : 1].z - LegsAmidships,
        _ => 1.5f,
    };

    public static Vector3 CraneTop(ShipDress d) => new(0f, G + LegsHigh, CraneAt(d) + Leans(d));

    static void Crane(ShipWright w, ShipDress d)
    {
        float z = CraneAt(d), aft = z > 11f ? 4.6f : -15.6f;
        var top = CraneTop(d);
        foreach (float s in new[] { -1f, 1f })
        {
            var foot = new Vector3(s * LegsOut, G + 0.12f, z);
            var head = top + new Vector3(-s * 0.4f, 0.7f, 0f);
            w.Spar(Log, new[] { foot, Vector3.Lerp(foot, head, 0.35f), Vector3.Lerp(foot, head, 0.7f), head }, t => 0.21f - 0.09f * t, 9);
            w.Box(Oak, new Vector3(s * LegsOut, G + 0.08f, z), new Vector3(0.56f, 0.16f, 0.9f));
            w.Spar(Oak, new Vector3(s * LegsOut, G + 0.14f, z - 0.42f), new Vector3(s * LegsOut, G + 0.42f, z - 0.42f), 0.1f, 0.09f, 6);
            foreach (float t in new[] { 0.33f, 0.36f, 0.68f }) w.Band(Vector3.Lerp(foot, head, t), (head - foot).normalized, 0.21f - 0.09f * t, 0.045f, 1);
            w.Rope(top, new Vector3(s * 7.6f, G + 0.3f, 22.6f), 0.5f, 0.055f, 6);
            w.Rope(top, new Vector3(s * 7.6f, G + 0.3f, aft), 0.5f, 0.055f, 6);
            foreach (float at in new[] { 22.6f, aft }) w.Spar(Oak, new Vector3(s * 7.6f, G - 0.2f, at), new Vector3(s * 7.7f, G + 0.65f, at + 0.2f * Mathf.Sign(at)), 0.15f, 0.13f, 6);
        }
        for (int k = 0; k < 6; k++) w.Band(top + Vector3.up * (0.1f * k - 0.3f), Vector3.up, 0.27f, 0.05f, k);
        var hung = Hung(d, top);
        var block = top - Vector3.up * 0.8f;
        foreach (float x in new[] { -0.08f, 0f, 0.08f }) w.Rope(block + Vector3.right * x, hung + new Vector3(x, 0.25f, 0f), 0f, 0.03f);
        w.Box(Beam, block, new Vector3(0.34f, 0.5f, 0.24f));
        w.Box(Beam, hung + Vector3.up * 0.2f, new Vector3(0.32f, 0.46f, 0.22f));
        w.Rope(block, new Vector3(LegsOut - 0.35f, G + 1.2f, z), 0f, 0.035f, 1);
        for (int k = 0; k < 4; k++) w.Band(new Vector3(LegsOut - 0.05f, G + 1.1f + 0.07f * k, z), Vector3.up, 0.23f, 0.045f, k);
        Load(w, d, hung);
    }

    static Vector3 Hung(ShipDress d, Vector3 top)
    {
        float y = d.stage switch
        {
            ShipStage.Keel => d.unlaid ? 1f : d.done == 0 ? ShipParts.StemLine(1f).y + 1.4f : 2.9f,
            ShipStage.Ribs => 3.4f,
            ShipStage.Planks => 4.2f,
            ShipStage.DeckAndMasts => d.done >= 7 ? 4.35f : 7.5f,
            _ => 7.5f,
        };
        return new Vector3(top.x, y, d.stage == ShipStage.Keel && d.done == 0 && !d.unlaid ? ShipParts.StemLine(1f).z : top.z);
    }

    static void Load(ShipWright w, ShipDress d, Vector3 hung)
    {
        if (d.unlaid) return;
        if (d.stage == ShipStage.Keel)
        {
            if (d.done == 0)
            {
                var end = ShipParts.StemLine(0.96f);
                foreach (float s in new[] { -1f, 1f }) w.Rope(hung, end + new Vector3(s * 0.18f, 0f, 0f), 0f, 0.045f);
                w.Band(end, Vector3.up, 0.24f, 0.05f, 1);
            }
            return;
        }
        if (d.stage == ShipStage.DeckAndMasts && d.done >= 7)
        {
            var body = new Vector3(0f, 0.92f, 14.3f) + SlipShip.GooseHangs;
            var neck = new Vector3(0f, 1.78f, 15.75f) + SlipShip.GooseHangs;
            foreach (var p in new[] { body, neck })
            {
                w.Rope(hung, p, 0f, 0.045f);
                w.Band(p, new Vector3(0f, 0.6f, 0.8f), p == body ? 0.52f : 0.24f, 0.04f, 2);
            }
            return;
        }
        if (d.stage == ShipStage.Planks)
        {
            w.Rope(hung, hung - Vector3.up * 0.9f + Vector3.right * 1.4f, 0f, 0.035f);
            w.Rope(hung, hung - Vector3.up * 0.9f + Vector3.left * 1.4f, 0f, 0.035f);
            w.Timber(Oak, hung + new Vector3(-2.7f, -1f, 0f), hung + new Vector3(2.7f, -1f, 0f), 0.2f, 0.2f, Vector3.up);
        }
    }

    static void LoftFloor(ShipWright w)
    {
        const float y = G + 0.14f;
        for (int k = 0; k < 20; k++)
        {
            float z = Loft.z - LoftLong * 0.5f + 0.15f + 0.3f * k;
            w.Timber(CityLooks.Smoked, new Vector3(Loft.x - LoftWide * 0.5f, y - 0.03f, z), new Vector3(Loft.x + LoftWide * 0.5f, y - 0.03f, z), 0.292f, 0.06f, Vector3.up);
        }
        foreach (float x in new[] { -3.4f, 0f, 3.4f }) w.Timber(Dark, new Vector3(Loft.x + x, G + 0.04f, Loft.z - 3f), new Vector3(Loft.x + x, G + 0.04f, Loft.z + 3f), 0.2f, 0.08f, Vector3.up);
        float low = HullPlan.BottomAt(ShipPlan.Lines, 0f), foot = Loft.z + LoftLong * 0.5f - 0.35f;
        void Chalk(Vector2 a, Vector2 b, float thick = 0.045f)
        {
            Vector3 P(Vector2 p) => new(Loft.x + p.x, y + 0.02f, foot - (p.y - low));
            Vector3 p0 = P(a), p1 = P(b), across = Vector3.Cross(Vector3.up, (p1 - p0).normalized) * thick * 0.5f;
            w.Flat(CityLooks.ShipCream, p0 - across, p1 - across, p1 + across, p0 + across, Vector3.up);
        }
        Chalk(new Vector2(0f, low - 0.15f), new Vector2(0f, 0.6f));
        foreach (float h in new[] { low, low + 1.2f, low + 2.4f, low + 3.6f }) Chalk(new Vector2(-3.6f, h), new Vector2(3.6f, h), 0.018f);
        for (int k = 0; k < 7; k++)
            foreach (float side in new[] { -1f, 1f })
            {
                float z = side * (1.2f + 1.9f * k) + (k == 0 ? 0f : side * 0.3f);
                Vector2 last = default;
                for (int i = 0; i <= 8; i++)
                {
                    var p = ShipMadeHull.Skin(z, i / 8f, side);
                    var q = new Vector2(p.x, Mathf.Min(p.y, 0.7f));
                    if (i > 0 && (q - last).sqrMagnitude > 1e-4f) Chalk(last, q);
                    last = q;
                }
            }
        w.Timber(Pale, new Vector3(Loft.x - 2.9f, y + 0.05f, Loft.z + 0.4f), new Vector3(Loft.x - 0.9f, y + 0.05f, Loft.z - 2.2f), 0.09f, 0.03f, Vector3.up);
        w.Cask(new Vector3(Loft.x + 3.2f, y, Loft.z - 2.5f), 0.34f, 0.16f, false, 0f, Pale, CityLooks.ShipCream);
    }

    static void SteamBox(ShipWright w)
    {
        float z0 = Steam.z - SteamLong * 0.5f, z1 = z0 + SteamLong, y = G + 1.15f;
        for (int k = 0; k < 4; k++)
            foreach (float s in new[] { -1f, 1f }) w.Spar(Log, new Vector3(Steam.x + s * 0.5f, G, z0 + 0.5f + 1.7f * k), new Vector3(Steam.x + s * 0.26f, y - 0.3f, z0 + 0.5f + 1.7f * k), 0.13f, 0.11f, 6);
        w.Box(Oak, new Vector3(Steam.x, y, (z0 + z1) * 0.5f), new Vector3(0.66f, 0.56f, SteamLong));
        foreach (float s in new[] { -1f, 1f }) foreach (float h in new[] { -0.15f, 0.12f }) w.Timber(Pale, new Vector3(Steam.x + s * 0.335f, y + h, z0), new Vector3(Steam.x + s * 0.335f, y + h, z1), 0.02f, 0.2f, Vector3.up);
        for (int k = 0; k < 6; k++) w.Box(Beam, new Vector3(Steam.x, y, z0 + 0.35f + 1.25f * k), new Vector3(0.76f, 0.66f, 0.09f));
        w.Box(CityLooks.OldSail, new Vector3(Steam.x, y, z0 - 0.02f), new Vector3(0.6f, 0.5f, 0.05f));
        foreach (float x in new[] { -0.15f, 0.12f }) w.Timber(Pale, new Vector3(Steam.x + x, y - 0.05f, z0 + 0.4f), new Vector3(Steam.x + x, y - 0.09f, z0 - 0.9f), 0.22f, 0.07f, Vector3.up);
        var fire = new Vector3(Steam.x, G, z1 + 0.5f);
        Hearth(w, fire, 0.55f);
        ShipMadeThings.Kettle(w, fire + Vector3.up * 0.42f, 0.42f, CityLooks.Copper);
        w.Spar(CityLooks.Copper, new[] { fire + Vector3.up * 0.95f, fire + Vector3.up * 1.12f, new Vector3(Steam.x, y + 0.1f, z1 - 0.05f) }, _ => 0.07f, 8);
    }

    static void Hearth(ShipWright w, Vector3 at, float round)
    {
        for (int k = 0; k < 9; k++) ShipMadeThings.Lump(w, at + new Vector3(round * Mathf.Cos(k * 0.7f), 0.08f, round * Mathf.Sin(k * 0.7f)), 0.16f, CityLooks.Slate, 6);
        for (int k = 0; k < 5; k++) ShipMadeThings.Lump(w, at + new Vector3(0.45f * round * Mathf.Cos(k * 1.3f), 0.12f, 0.45f * round * Mathf.Sin(k * 1.3f)), 0.1f, CityLooks.Ember, 5);
        w.r.Glow(SolidShape.Dome, CityLooks.Ember, at + Vector3.up * 0.2f, Vector3.one * round * 1.4f, Quaternion.identity);
    }

    static void Fire(ShipWright w)
    {
        Hearth(w, Kettle, 0.5f);
        ShipMadeThings.Kettle(w, Kettle + Vector3.up * 0.38f, 0.42f, Iron);
        w.Cask(Kettle + new Vector3(0.95f, 0f, 0.35f), 0.85f, 0.3f, false, 0f, Oak, Iron);
        w.Cask(Kettle + new Vector3(1.5f, 0f, -0.9f), 0.85f, 0.3f, true, 70f, Oak);
        w.Spar(CityLooks.Pole, Kettle + new Vector3(-0.35f, 0.4f, 0f), Kettle + new Vector3(-0.95f, 1.25f, 0.2f), 0.05f, 0.04f, 5);
    }

    static float Left(ShipDress d) => ((int)d.stage * SlipGrowth.Steps + d.done) / (4f * SlipGrowth.Steps);

    static void Timber(ShipWright w, ShipDress d)
    {
        float left = Left(d);
        int crooks = Mathf.RoundToInt(9f * Mathf.Clamp01(1f - left * 3.4f));
        for (int k = 0; k < crooks; k++)
        {
            float z = 7f + 0.5f * (k % 3) + 0.2f * (k / 3), y = G + 0.13f + 0.24f * (k / 3);
            var path = new List<Vector3>();
            for (int i = 0; i <= 5; i++)
            {
                float a = 0.26f * i;
                path.Add(new Vector3(5.95f + 1.7f * Mathf.Sin(a), y, z + 2.1f * (1f - Mathf.Cos(a))));
            }
            w.Bent(k % 2 == 0 ? Log : Oak, path, _ => 0.24f, _ => 0.22f, Vector3.up);
        }
        int planks = Mathf.CeilToInt(7f * Mathf.Clamp01((0.78f - left) * 2.6f));
        for (int r = 0; r < planks; r++)
        {
            for (int k = 0; k < 4; k++) w.Timber((k + r) % 3 == 0 ? Oak : Pale, new Vector3(6.15f + 0.37f * k, G + 0.2f + 0.15f * r, -3.2f + 0.2f * ShipWright.U(r * 5 + k, 63)), new Vector3(6.15f + 0.37f * k, G + 0.2f + 0.15f * r, 3.6f - 0.3f * ShipWright.U(r * 5 + k, 64)), 0.33f, 0.08f, Vector3.up);
            foreach (float z in new[] { -2.6f, 0.2f, 3f }) w.Box(Log, new Vector3(6.71f, G + 0.125f + 0.15f * r, z), new Vector3(1.55f, 0.06f, 0.08f));
        }
        int baulks = Mathf.CeilToInt(6f * Mathf.Clamp01((0.7f - left) * 2.2f));
        for (int k = 0; k < baulks; k++) w.Timber(k % 2 == 0 ? Oak : Dark, new Vector3(6.2f + 0.46f * (k % 3) + 0.2f * (k / 3), G + 0.21f + 0.42f * (k / 3), -11.6f), new Vector3(6.2f + 0.46f * (k % 3) + 0.2f * (k / 3), G + 0.21f + 0.42f * (k / 3), -5.6f), 0.42f, 0.4f, Vector3.up);
        if (d.stage == ShipStage.Planks && d.done >= 4 || d.stage == ShipStage.DeckAndMasts) Masts(w, d);
        if (d.stage == ShipStage.Keel)
        {
            for (int k = 0; k < 9; k++) w.Flat(Pale, new Vector3(-1.2f + 0.4f * k, G + 0.03f, -13f + 2.7f * k), new Vector3(-0.8f + 0.4f * k, G + 0.03f, -12.9f + 2.7f * k), new Vector3(-0.9f + 0.4f * k, G + 0.03f, -12.6f + 2.7f * k), new Vector3(-1.3f + 0.4f * k, G + 0.03f, -12.7f + 2.7f * k), Vector3.up, k);
        }
    }

    public static float MastLies(int lying) => 5.8f + 0.62f * lying;

    static void Masts(ShipWright w, ShipDress d)
    {
        int lying = 0;
        foreach (int index in new[] { 0, 1, 2 })
        {
            float x = MastLies(lying++);
            if (d.stage == ShipStage.DeckAndMasts && SlipGrowth.Up(d, index)) continue;
            var m = ShipPlan.Masts[index];
            float long_ = m.yards[1].high + 0.4f - m.Foot, z0 = -13.6f + 0.5f * index, y = G + 0.62f;
            w.Spar(CityLooks.Pole, new[] { new Vector3(x, y, z0), new Vector3(x, y, z0 + long_ * 0.5f), new Vector3(x, y, z0 + long_) }, t => m.diameter * (0.5f - 0.09f * t), 12);
            for (float a = 0.25f; a < 0.95f; a += 0.17f) w.Band(new Vector3(x, y, z0 + long_ * a), Vector3.forward, m.diameter * 0.47f, 0.035f, 1);
        }
        if (d.stage == ShipStage.DeckAndMasts && SlipGrowth.MastsUp(d) >= 3) return;
        foreach (float z in new[] { -12.4f, -6.2f, 0f })
        {
            w.Box(Oak, new Vector3(6.42f, G + 0.21f, z), new Vector3(1.9f, 0.2f, 0.26f));
            foreach (float x in new[] { 5.6f, 7.2f }) w.Box(Log, new Vector3(x, G + 0.06f, z), new Vector3(0.3f, 0.12f, 0.8f));
        }
    }

    static void WrightsBench(ShipWright w)
    {
        float y = Bench.y + BenchHigh;
        for (int k = 0; k < 2; k++) w.Timber(k == 0 ? Trodden : Board, new Vector3(Bench.x - 1.1f, y - 0.05f, Bench.z - 0.19f + 0.38f * k), new Vector3(Bench.x + 1.1f, y - 0.05f, Bench.z - 0.19f + 0.38f * k), 0.37f, 0.1f, Vector3.up);
        foreach (float x in new[] { -0.9f, 0.9f }) foreach (float z in new[] { -0.25f, 0.25f }) w.Spar(Beam, new Vector3(Bench.x + x * 1.08f, G, Bench.z + z * 1.25f), new Vector3(Bench.x + x, y - 0.09f, Bench.z + z), 0.1f, 0.09f, 6);
        w.Box(Beam, new Vector3(Bench.x, G + 0.25f, Bench.z), new Vector3(1.8f, 0.06f, 0.1f));
    }

    public static void Cradle(ShipWright w)
    {
        foreach (float s in new[] { -1f, 1f })
        {
            w.Timber(Beam, new Vector3(s * WaysAt, G + WayHigh + RollerThick + 0.11f, -10.4f), new Vector3(s * WaysAt, G + WayHigh + RollerThick + 0.11f, 10.4f), 0.34f, 0.22f, Vector3.up);
            foreach (float z in CradleAt())
            {
                float x = s * WaysAt, under = Under(z, WaysAt), foot = G + WayHigh + RollerThick + 0.2f;
                if (under - foot < 0.05f) continue;
                w.Timber(Oak, new Vector3(x, foot, z), new Vector3(x, under + 0.05f, z), 0.26f, 0.3f, Vector3.forward);
            }
        }
        foreach (float z in new[] { -7.9f, 7.9f }) w.Rope(new Vector3(-WaysAt, G + 0.75f, z), new Vector3(WaysAt, G + 0.75f, z), 0f, 0.07f);
    }

    static IEnumerable<float> CradleAt()
    {
        for (int k = 0; k < 9; k++) yield return -9.6f + 2.4f * k;
    }

    public static float Under(float z, float x)
    {
        for (float g = 0f; g <= 1f; g += 0.01f)
        {
            var p = ShipMadeHull.Skin(z, g, 1f);
            if (p.x >= x) return p.y;
        }
        return ShipParts.Sheer(z);
    }

    public static void Roller(ShipWright w, Vector3 at, float turned)
    {
        w.Spar(turned > 0f ? CityLooks.WetLog : Log, at - Vector3.right * 2.1f, at + Vector3.right * 2.1f, RollerThick, RollerThick, 8);
    }
}
