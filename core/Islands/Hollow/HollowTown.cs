// The town in the hollow laid whole: its houses on their sites, its stairs, jetty, bridges and quays, the market's edge, the washing pans, the noon line in the floor with the year's days on it, its street lamps, the broken blocks of the old fall, the stones that drip from the roof, the mushroom hall, the Shout, and the green cove outside the water gate.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class HollowTown
{
    public static HollowSolid solid;

    static float Roof(Vector3 p)
    {
        var c = solid.At(p.x, p.z);
        float y = p.y + 1f;
        while (y < 140f && solid.Rock(c, p.x, y, p.z) < 0f) y += 0.4f;
        return y;
    }

    static float Ground(float x, float z, float from) => solid.Ground(x, z, from);

    static bool Free(float x, float z, float margin)
    {
        foreach (var s in HollowSites.All)
            if (s.kind != "hung" && s.Off(x, z) < margin) return false;
        foreach (var w in HollowPlan.Ways)
            if (HollowPlan.Off(w.at, x, z, out _) < w.wide * 0.5f + margin) return false;
        foreach (var (at, reach) in HollowPlan.Pads)
            if (Mathf.Sqrt((at.x - x) * (at.x - x) + (at.z - z) * (at.z - z)) < reach + margin) return false;
        if (z > 100f && x > -80f && x < 60f) return false;
        return !(x > -78f && x < -54f && z > -7f && z < 36f);
    }

    public static void Lay(HollowShapes s)
    {
        for (int i = 0; i < HollowSites.All.Length; i++) HollowHouse.Build(s, HollowSites.All[i], i, Roof);
        s.salt = 9001;
        Stairs(s);
        s.salt = 9002;
        Jetty(s);
        s.salt = 9003;
        Market(s);
        s.salt = 9004;
        Bridges(s);
        s.salt = 9005;
        NoonLine(s);
        s.salt = 9006;
        Lamps(s);
        s.salt = 9007;
        Quay(s);
        s.salt = 9008;
        Pans(s);
        s.salt = 9009;
        Halls(s);
        s.salt = 9010;
        Fall(s);
        s.salt = 9011;
        Stones(s);
        s.salt = 9012;
        Cove(s);
        s.salt = 9013;
        Overhead(s);
        s.salt = 9014;
        Yards(s);
        s.salt = 9015;
        LampHouse(s);
        s.salt = 9016;
        HungRow(s);
        s.salt = 9017;
        Windows(s);
        s.salt = 9018;
        Gutters(s);
        s.salt = 9019;
        Loosened(s);
    }

    static void Stairs(HollowShapes s)
    {
        foreach (var w in HollowPlan.Ways)
        {
            string look = w.name is "the long stair" or "the smith's way" ? "block" : "paving";
            for (int k = 0; k + 1 < w.at.Length; k++)
            {
                Vector3 a = w.at[k], b = w.at[k + 1];
                float flat = new Vector2(b.x - a.x, b.z - a.z).magnitude, rise = Mathf.Abs(b.y - a.y);
                if (rise / flat < 0.12f) continue;
                if (b.y < a.y) (a, b) = (b, a);
                HollowThings.Steps(s, a, b, w.wide * (w.name == "the long stair" ? 0.8f : 0.96f), look, w.name == "the school steps" ? 0.25f : 0.19f, true, 0.05f);
                if (w.name is not ("the year stair" or "the upper crooked stair" or "the crooked stair")) continue;
                var d = (b - a).normalized;
                var side = new Vector3(d.z, 0f, -d.x).normalized * (w.wide * 0.5f + 0.12f);
                foreach (float q in new[] { -1f, 1f })
                {
                    int n = Mathf.Max(2, Mathf.RoundToInt(flat / 1.5f));
                    for (int i = 0; i < n; i++)
                    {
                        var p = Vector3.Lerp(a, b, (i + 0.5f) / n) + side * q;
                        s.Stone(w.name == "the year stair" ? "white" : "rubble", p + Vector3.up * 0.18f, new Vector3(0.24f, 0.36f, flat / n * 0.54f), Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg, 0f, 0.09f, 3);
                    }
                }
            }
        }
        var stair = HollowPlan.Way("the long stair").at;
        for (int k = 0; k + 1 < stair.Length; k++)
        {
            Vector3 a = stair[k], b = stair[k + 1], d = (b - a).normalized;
            var out_ = new Vector3(d.z, 0f, -d.x).normalized;
            if (out_.x < 0f) out_ = -out_;
            HollowThings.Rail(s, a + out_ * 1.1f, b + out_ * 1.1f, 0.95f, true, 2.6f);
        }
        HollowThings.Rail(s, new Vector3(-104.6f, 30f, -60.6f), new Vector3(-104.4f, 30f, -56.4f), 0.95f, true, 2f);
        HollowThings.Rail(s, new Vector3(-104.4f, 30f, -56.4f), new Vector3(-107f, 30f, -53.9f), 0.95f, true, 2f);
        HollowThings.Bench(s, -106.2f, 30f, -61.2f, 1.7f, 60f, "grey plank", true);
        HollowThings.Unlit(s, -109.5f, 30f, -60.6f);
for (int i = 0; i < 4; i++) s.Stone("flow", new Vector3(-111.2f, 30.1f + i * 0.17f, -56.2f), new Vector3(0.24f - i * 0.045f, 0.1f, 0.2f - i * 0.035f), i * 50f, 0f, 0.15f, 3);
        HollowThings.Lamp(s, -106.7f, 30.6f, -61.3f, 0.8f, 0.11f);
    }

    static void Boards(HollowShapes s, Vector3 a, Vector3 b, float wide, bool posts, float sag = 0f)
    {
        var d = b - a;
        float long_ = d.magnitude, turn = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg;
        int n = Mathf.RoundToInt(long_ / 0.27f);
        Vector3 At(float t) => Vector3.Lerp(a, b, t) + Vector3.down * (sag * 4f * t * (1f - t));
        for (int i = 0; i < n; i++)
        {
            var p = At((i + 0.5f) / n);
            s.In(HollowFrame.Turned(p, turn + s.Any(-1.5f, 1.5f)), () => s.Box("grey plank", -wide * 0.5f - s.Any(0f, 0.06f), -0.05f, -0.128f, wide * 0.5f + s.Any(0f, 0.06f), 0f, 0.128f));
        }
        var side = new Vector3(d.z, 0f, -d.x).normalized;
        if (!posts)
        {
            foreach (float q in new[] { -1f, 1f })
                for (int i = 0; i < 12; i++)
                {
                    if (i is > 1 and < 10) s.Guard(At(i / 12f) + side * (q * wide * 0.5f), At((i + 1) / 12f) + side * (q * wide * 0.5f));
                    Vector3 p = At(i / 12f) + side * (q * wide * 0.5f), r = At((i + 1) / 12f) + side * (q * wide * 0.5f);
                    s.Pole("rope", p + Vector3.down * 0.07f, r + Vector3.down * 0.07f, 0.03f, 0.03f, 5);
                    s.Pole("rope", p + Vector3.up * 0.98f, r + Vector3.up * 0.98f, 0.022f, 0.022f, 5);
                    s.Pole("rope", p + Vector3.down * 0.07f, p + Vector3.up * 0.98f, 0.01f, 0.01f, 4);
                }
            return;
        }
        for (float at = 0.6f; at < long_; at += 2.6f)
            foreach (float q in new[] { -1f, 1f })
            {
                var p = Vector3.Lerp(a, b, at / long_) + side * (q * wide * 0.42f);
                s.Pole("dark plank", p + Vector3.down * 10f, p + Vector3.down * 0.04f, 0.11f, 0.1f, 6);
                if (q > 0f) s.Beam("dark plank", p + Vector3.down * 0.13f + side * 0.2f, p - side * (wide * 0.84f + 0.2f) + Vector3.down * 0.13f, 0.12f, 0.15f);
            }
    }

    static void Jetty(HollowShapes s)
    {
        Boards(s, new Vector3(-65.4f, 1.72f, 35.6f), new Vector3(-67.4f, 1.72f, -3f), 2.3f, true);
        foreach (var h in HollowSites.All)
        {
            if (h.kind != "on stilts") continue;
            float x = -65.4f - (35.6f - h.at.z) * 2f / 38.6f, side = h.at.x < x ? -1f : 1f;
            Boards(s, new Vector3(x + side * 1.05f, 1.71f, h.at.z), new Vector3(h.at.x + side * 0.1f, 1.71f, h.at.z), h.wide - 0.6f, true);
        }
        s.Box("block", -66.8f, 0.6f, 34.9f, -64.1f, 1.72f, 36.2f);
        for (int i = 0; i < 4; i++)
        {
            float z = 29f - i * 9.3f, x = -66.2f - i * 0.45f + (i % 2 == 0 ? 1.05f : -1.05f);
            if (i == 3) z = -2.4f;
            HollowThings.Post(s, x, 1.72f, z, 2.4f, 2.3f);
        }
        HollowThings.Boat(s, -64.4f, 0f, 24f, 8f, 4.6f, "rust");
        HollowThings.Moored(s, new Vector3(-65.1f, 0f, 25.8f), new Vector3(-64.6f, 0.4f, 25.9f), 0f);
        HollowThings.Boat(s, -69.2f, 0f, 14.8f, 186f, 4.2f, "undyed");
        HollowThings.Boat(s, -66f, 0f, -5.3f, 84f, 5f, null, true);
        HollowThings.Moored(s, new Vector3(-67.8f, 0f, -4.2f), new Vector3(-67.6f, 0.4f, -5.2f), 0f);
        HollowThings.Net(s, new Vector3(-66.3f, 3.4f, 33.5f), new Vector3(-66.6f, 3.4f, 29f), 1.2f);
        s.Pole("pole", new Vector3(-66.3f, 1.6f, 33.5f), new Vector3(-66.3f, 3.5f, 33.5f), 0.05f, 0.04f, 5);
        s.Stand("fishes", -66.6f, 1.72f, -2.2f, 150f);
        s.Stand("mends", -66.9f, 1.72f, 31f, 90f, 0.42f);
        HollowThings.Stool(s, -66.9f, 1.72f, 31f);
    }

    static void Market(HollowShapes s)
    {
        foreach (var (x, z, turn) in new[] { (-8.6f, 31.5f, 90f), (-6.6f, 14.5f, 60f), (4f, 9.6f, 10f), (13.4f, 8.8f, 0f), (20.4f, 10f, 340f) })
        {
            HollowThings.Bench(s, x, 3f, z, 2.1f, turn, "plank", true);
            s.Stand(x < 0f ? "talks" : "sits", x + 0.35f, 3f, z, turn, 0.44f);
        }
        foreach (var (x, z, turn) in new[] { (20.5f, 17.5f, 20f), (24.6f, 27.5f, -30f), (-5.4f, 27.6f, 60f), (1.6f, 15.8f, 10f) }) HollowThings.Rug(s, x, 3f, z, 2.2f, 1.5f, turn);
        foreach (var (x, z) in new[] { (21.4f, 18.6f), (25.8f, 26.4f), (-6.6f, 26.4f) })
        {
            HollowThings.Basket(s, x, 3f, z, 0.22f, "mushroom");
            HollowThings.Jar(s, x + 0.5f, 3f, z + 0.2f, 0.5f);
        }
        s.Turned("iron", new Vector3(20f, 3f, 20.6f), 18, (0.001f, 0.012f), (0.5f, 0.012f), (0.56f, 0.03f), (0.62f, 0.012f));
        for (int i = -3; i <= 3; i++) s.Box("char", 19.55f, 3.005f, 20.6f + i * 0.13f - 0.025f, 20.45f, 3.02f, 20.6f + i * 0.13f + 0.025f);
        float tx = -3.6f, tz = 9.4f;
        for (int i = 0; i < 12; i++)
        {
            float a = i * Mathf.PI / 6f;
            s.Stone("flow", new Vector3(tx + Mathf.Cos(a) * 1.25f, 3.2f, tz + Mathf.Sin(a) * 1.25f), new Vector3(0.36f, 0.34f, 0.3f), -a * 57.3f + 90f, 0f, 0.13f, 4);
        }
        s.Turned("pan water", new Vector3(tx, 3.36f, tz), 18, (1.16f, 0f), (0.6f, 0f), (0.001f, 0f));
        s.Drip("flow", new Vector3(tx, 3.1f, tz), 0.4f, 0.9f, false, 11);
        HollowThings.Jar(s, tx + 1.7f, 3f, tz + 0.5f, 0.6f, "clay");
        HollowThings.Jar(s, tx + 1.9f, 3f, tz - 0.1f, 0.5f, "pale clay");
        s.Stand("fills", tx + 1.75f, 3f, tz - 0.75f, 260f);
        foreach (var (x, z) in new[] { (-9.6f, 18.4f), (-7.6f, 34.4f), (10.6f, 36.4f), (30.6f, 31.2f), (29.4f, 14.6f), (16.6f, 7.2f), (4.6f, 6.6f) }) HollowThings.Post(s, x, 3f, z, 2.3f, 2.9f);
        HollowThings.Crate(s, 12.4f, 3f, 37.6f, 10f, 0.6f, "mushroom");
        HollowThings.Crate(s, 12.5f, 3f, 38.4f, -6f, 0.6f, "brown cap");
        HollowThings.Basket(s, 11.7f, 3f, 38.2f, 0.26f, "mushroom");
        for (int i = 0; i < 3; i++) HollowThings.Barrel(s, 22.3f, 3f, 37.2f + i * 0.66f, 0.29f, 0.8f, i == 1 ? "fish" : null);
        HollowThings.Washing(s, new Vector3(-9.6f, 5.85f, 18.4f), new Vector3(-7.6f, 5.85f, 34.4f), 0.5f, 0f);
    }

    static void Bridges(HollowShapes s)
    {
        HollowThings.Ladder(s, new Vector3(72.4f, 18f, 66.9f), new Vector3(69.9f, 30f, 71.05f), 0.55f, new Vector3(73f, 18f, 66f), new Vector3(69.6f, 30f, 71.95f));
        Boards(s, new Vector3(72f, 30.01f, 71.1f), new Vector3(78.4f, 31.21f, 66.95f), 1f, false, 0.25f);
        Boards(s, new Vector3(72.3f, 30.01f, 70.7f), new Vector3(78.6f, 28.61f, 81.4f), 1f, false, 0.35f);
        Boards(s, new Vector3(67.6f, 30.01f, 72.5f), new Vector3(62.4f, 31.61f, 83.6f), 1f, false, 0.35f);
        HollowThings.Floor(s, 74.6f, 18f, 66.8f, 1.6f);
        HollowThings.Post(s, 68.4f, 18f, 68.6f, 2f, 2.3f);
        s.Stand("stands", 72f, 18f, 65.8f, 200f);
    }

    static void NoonLine(HollowShapes s)
    {
        foreach (var (from, to, up) in new[] { (10.5f, 42.4f, 3f), (50.6f, 63.8f, 7f), (74.2f, 85.4f, 12f), (97.2f, 101.5f, 18f) }) s.Box("brass", 7.96f, up - 0.05f, from, 8.04f, up + 0.012f, to, 0.8f);
        foreach (float up in new[] { 3f, 7f, 12f, 18f })
            for (int day = -23; day <= 23; day++)
            {
                float z = HollowSun.DayMark(up, day);
                bool on = up == 3f ? z > 10.5f && z < 42f : up == 7f ? z > 51f && z < 63.5f : up == 12f ? z > 74.5f && z < 85f : z > 97.4f && z < 101.4f;
                if (!on) continue;
                bool great = day % 5 == 0;
                s.Turned("brass", new Vector3(8f, up, z), 10, (great ? 0.16f : 0.07f, 0f), (great ? 0.15f : 0.06f, 0.016f), (0.001f, 0.02f));
                if (great) s.Box("slate", 7.4f, up - 0.02f, z - 0.05f, 8.6f, up + 0.008f, z + 0.05f);
            }
        s.Stone("white", new Vector3(5.2f, 18.55f, 101.6f), new Vector3(0.45f, 0.75f, 0.25f), 12f, 0f, 0.14f, 5);
    }

    static void Lamps(HollowShapes s)
    {
        for (int i = 0; i < 6; i++)
        {
            float z = 12f + i * 11f, away = HollowPlan.WhiteAway - 5.5f, x = HollowPlan.Ledge.x + Mathf.Sqrt(away * away - (z - HollowPlan.Ledge.z) * (z - HollowPlan.Ledge.z));
            if (Free(x, z, 0.5f)) HollowThings.Floor(s, x, Ground(x, z, 30f), z, 7f);
        }
        foreach (var (px, pz, wide) in HollowPlan.Pillars)
            for (int i = 0; i < 5; i++)
            {
                float a = i * 1.2566f + px, x = px + Mathf.Cos(a) * (wide + 2.3f), z = pz + Mathf.Sin(a) * (wide + 2.3f);
                if (HollowPlan.Nearest(new Vector2(x, z), HollowPlan.Shore, out float side) * side < 1f || !Free(x, z, 0.35f) || HollowSolid.Within(x, z) < 5f) continue;
                float y = Ground(x, z, solid.At(x, z).floor + 3f);
                s.Stone("block", new Vector3(x, y + 0.12f, z), new Vector3(0.22f, 0.22f, 0.22f), s.Any(0f, 90f), 0f, 0.12f, 3);
                HollowThings.Lamp(s, x, y + 0.52f, z, 2.2f, 0.15f);
            }
        foreach (var w in HollowPlan.Ways)
        {
            if (w.name is "the lane nobody lights" or "the school steps" or "the rope stair" or "the way to the shout") continue;
            bool stair = w.name == "the long stair", small = w.name is "the crooked stair" or "the upper crooked stair" or "the high stair" or "the west stair" or "the keepers' row" or "the weavers' row" or "the highest row" or "the quiet walk" or "the smith's way";
            float every = stair ? 13f : small ? 8.5f : w.name == "the gate quay" ? 13f : 10.5f, at = stair ? 8f : 4f;
            int side = 1;
            for (int k = 0; k + 1 < w.at.Length; k++)
            {
                Vector3 a = w.at[k], b = w.at[k + 1], d = b - a;
                float long_ = d.magnitude;
                for (; at < long_; at += every)
                {
                    var p = Vector3.Lerp(a, b, at / long_);
                    var out_ = new Vector3(d.z, 0f, -d.x).normalized;
                    if (stair && out_.x < 0f) out_ = -out_;
                    if (stair) side = 1;
                    p += out_ * (side * (w.wide * 0.5f + (stair ? 0.05f : 0.3f)));
                    side = -side;
                    if (!stair && !Clear(p)) p -= out_ * (-side * (w.wide + 0.6f));
                    if (!stair && !Clear(p)) continue;
                    if (stair || small)
                    {
                        float y = Ground(p.x, p.z, w.at[k].y + 4f);
                        if (Mathf.Abs(y - p.y) > 1.6f) y = p.y;
                        s.Stone("block", new Vector3(p.x, y + 0.2f, p.z), new Vector3(0.2f, 0.3f, 0.2f), s.Any(0f, 90f), 0f, 0.12f, 3);
                        HollowThings.Lamp(s, p.x, y + 0.72f, p.z, stair ? 1.5f : 1.8f, 0.14f);
                    }
                    else
                    {
                        float turn = Mathf.Atan2(-out_.x * -side, -out_.z * -side) * Mathf.Rad2Deg - 90f;
                        s.In(HollowFrame.Turned(new Vector3(p.x, p.y, p.z), turn), () => HollowThings.Post(s, 0f, 0f, 0f, 2f, 2.7f));
                    }
                }
                at -= long_;
            }
        }
    }

    static bool Clear(Vector3 p)
    {
        foreach (var h in HollowSites.All)
            if (Mathf.Abs(h.at.y - p.y) < 3f && h.Off(p.x, p.z) < 0.45f) return false;
        foreach (var (x, z, wide) in HollowPlan.Pillars)
            if ((x - p.x) * (x - p.x) + (z - p.z) * (z - p.z) < (wide + 1.5f) * (wide + 1.5f)) return false;
        if (p.x > -10f && p.x < 31f && p.z > 11f && p.z < 35f && p.y < 4f) return false;
        foreach (var w in HollowPlan.Ways)
            if (HollowPlan.Off(w.at, p.x, p.z, out float up) < w.wide * 0.5f + 0.12f && Mathf.Abs(up - p.y) < 2f) return false;
        return true;
    }

    static void Quay(HollowShapes s)
    {
        var street = HollowPlan.Way("the first street").at;
        for (int k = 0; k + 1 < street.Length - 1; k++)
        {
            Vector3 a = street[k], b = street[k + 1], d = (b - a).normalized, out_ = new(d.z, 0f, -d.x);
            float long_ = (b - a).magnitude;
            for (float at = 2f; at < long_ - 1f; at += s.Any(3.2f, 5.5f))
            {
                var p = a + d * at + out_ * 2.75f;
                if (Mathf.Abs(p.x + 65.5f) < 3f) continue;
                float kind = s.Any(), turn = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg;
                s.In(HollowFrame.Turned(p, turn), () =>
                {
                    if (kind < 0.24f)
                    {
                        s.Stone("block", new Vector3(0f, 0.2f, 0f), new Vector3(0.2f, 0.36f, 0.2f), 0f, 0f, 0.1f, 4);
                        HollowThings.Boat(s, 2.6f, -1.6f, 0.5f, s.Any(-10f, 10f), s.Any(4f, 5.2f), HollowThings.Dye(s), s.Chance(0.35f));
                        HollowThings.Line(s, new Vector3(0f, 0.3f, 0f), new Vector3(2.3f, -1.15f, 1.9f), 0.2f);
                    }
                    else if (kind < 0.42f)
                    {
                        HollowThings.Rack(s, 0f, 0f, 0f, 90f, 2.2f, "fish");
                    }
                    else if (kind < 0.58f)
                    {
                        HollowThings.Bench(s, 0f, 0f, 0f, 1.8f, 90f, "plank", true);
                        s.Stand(s.Chance(0.5f) ? "sits" : "mends", 0f, 0f, 0.3f, 90f, 0.44f);
                    }
                    else if (kind < 0.76f)
                    {
                        for (int i = 0; i < 3; i++) HollowThings.Basket(s, s.Any(-0.2f, 0.2f), 0f, -0.6f + i * 0.55f, 0.24f, i == 1 ? "fish" : null);
                        HollowThings.Barrel(s, 0.1f, 0f, 1.1f);
                    }
                    else
                    {
                        s.Pole("pole", new Vector3(0f, -0.1f, -1.4f), new Vector3(0f, 2f, -1.4f), 0.04f, 0.035f, 5);
                        s.Pole("pole", new Vector3(0f, -0.1f, 1.4f), new Vector3(0f, 2f, 1.4f), 0.04f, 0.035f, 5);
                        HollowThings.Net(s, new Vector3(0f, 1.95f, -1.4f), new Vector3(0f, 1.95f, 1.4f), 1.3f);
                    }
                });
            }
        }
        foreach (var (x, z, turn, lamp) in new[] { (-14.6f, 14.8f, 80f, true), (-12.4f, 7.4f, 70f, false), (13f, -32f, 128f, true), (40f, -41.4f, 116f, false), (76f, -65.6f, 126f, true), (90.6f, -75.4f, 122f, false) })
        {
            HollowThings.Boat(s, x, 0f, z, turn, 4.8f, HollowThings.Dye(s), lamp);
            float a = turn * Mathf.Deg2Rad;
            HollowThings.Moored(s, new Vector3(x + Mathf.Cos(a) * 1.05f, 0f, z - Mathf.Sin(a) * 1.05f), new Vector3(x + Mathf.Sin(a) * 1.5f, 0.35f, z + Mathf.Cos(a) * 1.5f), 0f);
        }
        for (int i = 0; i < 5; i++) HollowThings.Crate(s, 86f + (i % 3) * 0.75f, 1.6f + (i / 3) * 0.5f, -57f, 6f * i, 0.65f, i % 2 == 0 ? "crystal" : null);
        for (int i = 0; i < 4; i++) HollowThings.Barrel(s, 83f + i * 0.68f, 1.6f, -55.4f, 0.3f, 0.85f);
        for (int i = 0; i < 5; i++) HollowThings.Sack(s, 88.4f + (i % 2) * 0.5f, 1.6f, -59f + i * 0.4f, 0.6f);
        s.Pole("pole", new Vector3(84.6f, 1f, -63f), new Vector3(84.6f, 5.6f, -63f), 0.12f, 0.1f, 8);
        s.Beam("pole", new Vector3(84f, 5.2f, -62.2f), new Vector3(86.4f, 6.3f, -65.8f), 0.13f, 0.14f);
        s.Pole("rope", new Vector3(86.3f, 6.2f, -65.6f), new Vector3(86.3f, 2.6f, -65.6f), 0.02f, 0.02f, 4);
        s.Stand("hauls", 84.2f, 1.6f, -60.6f, 160f);
        s.Stand("carries", 81f, 1.6f, -58f, 90f);
        var g = HollowFrame.Turned(new Vector3(119f, 0f, -93.6f), 137f);
        s.In(g, () =>
        {
            s.Beam("dark plank", new Vector3(-5.6f, 3.4f, 0f), new Vector3(5.8f, 3.4f, 0f), 0.24f, 0.26f);
            foreach (float x in new[] { -4.6f, 4.3f }) s.Pole("dark plank", new Vector3(x, -4f, 0f), new Vector3(x, 3.4f, 0f), 0.16f, 0.14f, 8);
            for (int i = 0; i < 7; i++) s.Box("dark plank", -4.4f + i * 0.09f, 0.1f, 0.2f + i * 0.42f, -4.34f + i * 0.09f, 2.9f, 0.58f + i * 0.42f);
            HollowThings.Hanging(s, 0f, 2.55f, 0f, 3.35f, 2.2f, 0.2f);
            var l = s.lamps[^1];
            (l.r, l.g, l.b) = (0.25f, 1f, 0.38f);
            s.Turned("green lamp", new Vector3(0f, 2.55f, 0f), 11, (0.17f, -0.19f), (0.215f, -0.03f), (0.19f, 0.13f), (0.13f, 0.2f));
        });
    }

    static void Pans(HollowShapes s)
    {
        foreach (var (x, y, z, r) in new[] { (-60.6f, 3f, 57.4f, 1.9f), (-57.2f, 3f, 58.6f, 1.4f), (-62.6f, 3f, 60.2f, 1.2f), (44.6f, 7f, 11.8f, 1.5f), (43.4f, 7f, 15.2f, 1f) })
        {
            int n = Mathf.RoundToInt(r * 9f);
            for (int i = 0; i < n; i++)
            {
                float a = i * Mathf.PI * 2f / n, b = r * (1f + 0.1f * Mathf.Sin(a * 3f + x));
                s.Stone("flow", new Vector3(x + Mathf.Cos(a) * b, y + 0.12f, z + Mathf.Sin(a) * b), new Vector3(0.42f, 0.24f, 0.24f), -a * 57.3f + 90f, 0f, 0.14f, 4);
            }
            s.Turned("pan water", new Vector3(x, y + 0.24f, z), 20, (r * 0.98f, 0f), (r * 0.5f, 0f), (0.001f, 0f));
        }
        foreach (var (a, b) in new[] { (new Vector3(-66f, 5.1f, 55.4f), new Vector3(-57f, 5.1f, 53.6f)), (new Vector3(-66f, 5.1f, 57f), new Vector3(-64.6f, 5.1f, 62f)) })
        {
            s.Pole("pole", new Vector3(a.x, 2.6f, a.z), a + Vector3.up * 0.1f, 0.045f, 0.04f, 5);
            s.Pole("pole", new Vector3(b.x, 2.6f, b.z), b + Vector3.up * 0.1f, 0.045f, 0.04f, 5);
            HollowThings.Washing(s, a, b, 0.25f);
        }
        s.Stand("washes", -60.4f, 3f, 55.2f, 0f);
        s.Stand("washes", -58.4f, 3f, 56.9f, 30f);
        s.Stand("talks", -56f, 3f, 56.6f, 300f);
        HollowThings.Basket(s, -61.6f, 3f, 54.8f, 0.28f);
        HollowThings.Floor(s, -59f, 3f, 60.8f, 1.8f);
        HollowThings.Post(s, -56.2f, 3f, 55f, 2.4f, 2.4f);
        for (int i = 0; i < 5; i++) s.Drip("flow", new Vector3(45.4f + Mathf.Sin(i * 1.3f) * 1.9f, 6.9f, 16.6f + i * 0.75f), 0.34f, 0.35f + 0.12f * (i % 3), false, 9);
        foreach (float x in new[] { 49.6f, 51.8f })
        {
            s.Pole("pole", new Vector3(x, 6.8f, 14.9f), new Vector3(x, 10f, 15.7f), 0.06f, 0.05f, 6);
            s.Pole("pole", new Vector3(x, 6.8f, 16.5f), new Vector3(x, 10f, 15.7f), 0.06f, 0.05f, 6);
        }
        s.Pole("pole", new Vector3(49.3f, 9.95f, 15.7f), new Vector3(52.1f, 9.95f, 15.7f), 0.055f, 0.055f, 6);
        foreach (float x in new[] { 50.45f, 50.95f }) s.Pole("rope", new Vector3(x, 9.95f, 15.7f), new Vector3(x, 7.5f, 15.5f), 0.014f, 0.014f, 4);
        s.Box("plank", 50.38f, 7.46f, 15.38f, 51.02f, 7.5f, 15.62f);
        s.Stand("plays", 45.5f, 7f, 14.2f, 200f);
        s.Stand("plays", 47.6f, 7f, 18.4f, 120f);
        HollowThings.Post(s, 48.6f, 7f, 13.4f, 2.4f, 2.3f);
    }

    static void Halls(HollowShapes s)
    {
        for (int r = 0; r < 4; r++)
            for (int k = 0; k < 4; k++)
            {
                float x = 153f + k * 6.6f, z = 4f + r * 5f;
                HollowThings.Beds(s, x, 7f, z, 0f, 4.4f);
            }
        foreach (var (x, z) in new[] { (156.2f, 6.6f), (169.4f, 11.6f), (156.2f, 16.6f), (176f, 6.6f) }) HollowThings.Floor(s, x, 7f, z, 1.1f);
        s.Stand("gathers", 159.6f, 7f, 6.4f, 0f);
        s.Stand("carries", 166f, 7f, 11.6f, 90f);
        HollowThings.Post(s, 149f, 7f, 7.2f, 2f, 2.2f);
        for (int i = 0; i < 11; i++)
        {
            float a = (i * 27f + 20f) * Mathf.Deg2Rad, r = 7.6f;
            float x = -119f + Mathf.Sin(a) * r, z = 98.4f + Mathf.Cos(a) * r * 0.85f;
            if (x > -112f && z < 98f) continue;
            HollowThings.Bench(s, x, 7f, z, 2f, a * 57.3f, "plank", true);
        }
        HollowThings.Floor(s, -119f, 7f, 98.4f, 2.6f);
        s.Stand("shouts", -117.4f, 7f, 97f, 300f);
        s.Stand("shouts", -121f, 7f, 99.4f, 40f);
        foreach (var (x, z) in new[] { (-101.6f, 87.2f), (-108.4f, 90.6f) })
            s.In(HollowFrame.Turned(new Vector3(x, 7f, z), 120f), () =>
            {
                s.Pole("pole", new Vector3(-2.7f, 2.7f, 0f), new Vector3(2.7f, 2.7f, 0f), 0.05f, 0.05f, 5);
                s.Hung("plum", new Vector3(-2.6f, 2.68f, 0f), new Vector3(-0.55f, 2.68f, 0f), 2.6f, 0.12f, 0f);
                s.Hung("plum", new Vector3(0.75f, 2.68f, 0.1f), new Vector3(2.6f, 2.68f, 0f), 2.6f, 0.12f, 0f);
            });
    }

    static void Fall(HollowShapes s)
    {
        int laid = 0;
        foreach (var (x, z, wide, high, deep, turn, lean) in new[] { (13f, -57f, 5.4f, 3.6f, 4.2f, 20f, 14f), (45f, -59f, 6.2f, 3.2f, 4.6f, 70f, -18f), (24f, -71f, 7f, 4.6f, 5f, 130f, 9f), (47f, -77f, 6f, 4.4f, 5.2f, 40f, 24f), (64f, -72f, 5.6f, 3.4f, 4f, 160f, -12f), (50f, -51f, 3.6f, 2.6f, 3f, 15f, 20f), (6f, -44f, 3.4f, 2.8f, 2.8f, 60f, -16f) })
            s.Stone("block", new Vector3(x, Ground(x, z, 40f) + high * 0.35f, z), new Vector3(wide, high, deep), turn, lean, 0.13f, 13);
        for (int i = 0; i < 900 && laid < 210; i++)
        {
            float a = s.Any(0f, 6.283f), r = 38f * Mathf.Sqrt(s.Any()), x = 34f + Mathf.Cos(a) * r * 1.35f, z = -61f + Mathf.Sin(a) * r;
            float big = s.Any(0.6f, 1.6f);
            if (s.Chance(0.25f)) big = s.Any(2f, 4.3f);
            if (!Free(x, z, big * 0.9f + 0.3f)) continue;
            if (HollowPlan.Nearest(new Vector2(x, z), HollowPlan.Shore, out float side) * side < -3f) continue;
            float y = Ground(x, z, 40f);
            s.Stone("block", new Vector3(x, y + big * 0.3f, z), new Vector3(big * s.Any(0.8f, 1.35f), big * s.Any(0.45f, 0.85f), big * s.Any(0.7f, 1.1f)), s.Any(0f, 180f), s.Any(-28f, 28f), 0.17f, big > 1.8f ? 9 : 4);
            laid++;
        }
        foreach (var (x, z) in new[] { (12f, -44f), (21f, -56f), (38f, -62f), (52f, -52f), (62f, -66f), (44f, -78f), (24f, -74f), (9f, -58f), (70f, -48f) })
            HollowThings.Floor(s, x, Ground(x, z, 40f), z, 3.2f);
        for (int i = 0; i < 6; i++)
        {
            float x = 41f + i * 1.6f, z = -44f - 1.4f * Mathf.Sin(i * 2f);
            s.Drip("crystal", new Vector3(x, Ground(x, z, 30f) - 0.2f, z), 0.24f, s.Any(0.6f, 1.6f), false, 6);
        }
        HollowThings.Floor(s, 45f, Ground(45f, -41.6f, 30f), -41.6f, 1.5f);
        s.Stand("cuts", 44f, Ground(44f, -42f, 30f), -42f, 180f);
    }

    static void Stones(HollowShapes s)
    {
        int laid = 0;
        for (int i = 0; i < 5200 && laid < 620; i++)
        {
            float x = s.Any(-146f, 146f), z = s.Any(-112f, 112f);
            var c = solid.At(x, z);
            if (c.wall < 5f || c.pillar > -1.5f) continue;
            float group = GorgeNoise.At(x / 13f, 4f, z / 13f, 77);
            if (group < -0.12f) continue;
            float roof = Roof(new Vector3(x, Mathf.Max(c.floor, 0f) + 6f, z));
            if (roof > 92f || (new Vector2(x - 70f, z - 74f)).magnitude < 19f) continue;
            float room = roof - Mathf.Max(c.floor, 0f), long_ = Mathf.Min(room * 0.42f, s.Any(1.2f, 5f) + 13f * Mathf.Pow(s.Any(), 3.2f) * (0.5f + group)), wide = 0.16f + long_ * s.Any(0.07f, 0.13f);
            s.Drip("flow", new Vector3(x, roof + 0.7f, z), wide, long_ + 0.7f, true, long_ > 5f ? 11 : 7);
            laid++;
            if (long_ < 3.4f || !Free(x, z, wide + 0.8f) || c.floor < -4f) continue;
            float up = Ground(x, z, c.floor + 4f), high = s.Any(0.5f, 1f) * long_ * 0.4f + (up < 0f ? -up * 0.8f : 0f);
            s.Drip("flow", new Vector3(x, up - 0.3f, z), wide * 1.25f, high + 0.3f, false, 9);
        }
    }

    static void Cove(HollowShapes s)
    {
        for (int i = 0; i < 420; i++)
        {
            float a = s.Any(0f, 6.283f), r = s.Any(15f, 24f), x = HollowPlan.Cove.x + Mathf.Cos(a) * r, z = HollowPlan.Cove.z + Mathf.Sin(a) * r;
            if (z > -150f && Mathf.Abs(x - 143f) < 9f) continue;
            float y = s.Any(3f, 30f);
            for (int k = 0; k < 60 && solid.Rock(new Vector3(x, y, z)) > 0f; k++)
            {
                x += (HollowPlan.Cove.x - x) * 0.03f;
                z += (HollowPlan.Cove.z - z) * 0.03f;
            }
            Bush(s, new Vector3(x, y, z), s.Any(0.7f, 1.9f));
        }
        for (int i = 0; i < 26; i++)
        {
            float x = s.Any(147f, 158f), z = s.Any(-166f, -152f), y = Ground(x, z, 9f);
            if (y > 0.7f && HollowPlan.Off(HollowPlan.Way("the gate quay").at, x, z, out _) > 1.8f) Bush(s, new Vector3(x, y + 0.1f, z), s.Any(0.35f, 0.7f));
        }
        HollowThings.Boat(s, 139f, 0f, -160f, 20f, 5f, "saffron");
        HollowThings.Bench(s, 153f, 1.2f, -159.4f, 1.8f, 215f, "grey plank", true);
        s.Stand("sits", 153f, 1.2f, -159.4f, 215f, 0.44f);
    }

    static void Bush(HollowShapes s, Vector3 at, float size)
    {
        byte l = HollowLook.Of("leaf");
        for (int i = 0; i < 64; i++)
        {
            var d = new Vector3(s.Any(-1f, 1f), s.Any(-0.5f, 1f), s.Any(-1f, 1f)).normalized * size * s.Any(0.4f, 1f);
            var u = new Vector3(s.Any(-1f, 1f), s.Any(-0.6f, 0.2f), s.Any(-1f, 1f)).normalized * size * 0.13f;
            var v = Vector3.Cross(u, d).normalized * size * 0.055f;
            byte t = (byte)s.Any(60f, 220f);
            var n = (d.normalized + Vector3.up * 0.4f).normalized;
            int k = s.to.Corner(at + d - u, n, Vector3.up, l, t);
            s.to.Corner(at + d + v, n, Vector3.up, l, t);
            s.to.Corner(at + d - v, n, Vector3.up, l, t);
            s.to.Corner(at + d + u, n, Vector3.up, l, t);
            s.to.Tri(k, k + 1, k + 2);
            s.to.Tri(k + 1, k + 3, k + 2);
        }
    }

    static void Overhead(HollowShapes s)
    {
        foreach (var (a, b, drop) in new[]
        {
            (new Vector3(-13f, 11.2f, 58.4f), new Vector3(-12.2f, 11.2f, 65.6f), 0f), (new Vector3(-44f, 11f, 66.8f), new Vector3(-45.6f, 11f, 72.4f), 0f), (new Vector3(-57f, 11.4f, 71.6f), new Vector3(-58.6f, 11.4f, 77.4f), 0f),
            (new Vector3(-73.4f, 6.4f, 41f), new Vector3(-75f, 5.2f, 35.6f), 0f), (new Vector3(-50.6f, 6.4f, 35.6f), new Vector3(-52f, 5f, 30.4f), 0f),
        }) HollowThings.Washing(s, a, b, 0.3f, 0.95f);
        foreach (var (x, z, from, y) in new[] { (-2f, 26f, 0f, 15f), (4f, 21f, 0f, 19f), (13f, 27f, 0f, 16f), (19f, 21f, 0f, 21f) })
        {
            float roof = Roof(new Vector3(x, 20f, z));
            s.Pole("rope", new Vector3(x, y, z), new Vector3(x, roof + 0.5f, z), 0.02f, 0.02f, 4);
            s.Turned("iron", new Vector3(x, y - 0.15f, z), 16, (0.95f, 0f), (1f, 0.04f), (0.95f, 0.08f), (0.91f, 0.04f), (0.95f, 0f));
            for (int i = 0; i < 5; i++)
            {
                float a = i * Mathf.PI * 0.4f;
                s.Pole("rope", new Vector3(x + Mathf.Cos(a) * 0.95f, y - 0.1f, z + Mathf.Sin(a) * 0.95f), new Vector3(x, y + 1.1f, z), 0.01f, 0.01f, 4);
                HollowThings.Lamp(s, x + Mathf.Cos(a) * 0.95f, y - 0.35f, z + Mathf.Sin(a) * 0.95f, 2.6f, 0.17f, false, false);
            }
        }
    }

    static void Yards(HollowShapes s)
    {
        foreach (var (x, y, z, turn, what) in new[]
        {
            (-20.6f, 3f, 49.2f, 160f, "mushroom"), (24f, 7f, 63f, 180f, "fish"), (-36.4f, 7f, 74.6f, 200f, "mushroom"), (-76f, 7f, 85f, 200f, "mushroom"), (64f, 12f, 66.6f, 210f, "mushroom"), (38f, 18f, 93.4f, 200f, "mushroom"),
        }) HollowThings.Rack(s, x, Ground(x, z, y + 3f), z, turn, 2.2f, what);
        foreach (var (x, y, z) in new[] { (-34.6f, 7f, 63.6f), (13f, 7f, 53.4f), (39f, 7f, 46.6f), (60f, 7f, 14.6f), (28.6f, 12f, 73f), (65.6f, 12f, 52.4f), (12.6f, 18f, 96.4f), (-1.4f, 12f, 79f) })
        {
            float g = Ground(x, z, y + 3f);
            HollowThings.Drip(s, x, g, z, s.Any(0f, 180f));
            HollowThings.Bench(s, x + 1.4f, g, z + 0.8f, 1.5f, s.Any(150f, 210f), "grey plank", s.Chance(0.5f));
            s.Stand(s.Pick("talks", "sits", "mends"), x + 1.4f, g, z + 0.8f, 180f, 0.44f);
        }
        for (int i = 0; i < 7; i++)
        {
            float x = 12.5f + (i % 4) * 1.9f, z = 103f + (i / 4) * 2f, g = Ground(x, z, 21f);
            s.Stone("flow", new Vector3(x, g + 0.35f, z), new Vector3(0.28f, 0.55f, 0.13f), s.Any(-8f, 8f), s.Any(-4f, 4f), 0.1f, 4);
            if (i % 3 == 0) HollowThings.Unlit(s, x + 0.35f, g, z - 0.4f);
        }
    }

    const float RingFar = 9.6f, RingX = 33f, RingZ = 45f;

    static void LampHouse(HollowShapes s)
    {
        const float From = 150f, Turns = 1530f, Foot = 7f, Rise = 34f;
        int n = 360;
        Vector3 At(float t, float r)
        {
            float a = (From + Turns * t) * Mathf.Deg2Rad;
            return new Vector3(RingX + Mathf.Cos(a) * r, Foot + Rise * t, RingZ + Mathf.Sin(a) * r);
        }
        for (int i = 0; i < n; i++)
        {
            float t = (i + 0.5f) / n, a = From + Turns * t;
            var p = At(t, RingFar);
            s.In(HollowFrame.Turned(p, -a), () =>
            {
                s.Box("grey plank", -0.95f, -0.1f, -0.42f, 0.95f, 0f, 0.42f);
                if (i % 2 == 0) s.Box(i % 48 < 24 ? "white" : "ochre", 0.9f, -0.16f, -0.44f, 0.96f, 0.5f, 1.28f, 1.2f, 0.12f);
                if (i % 6 != 0) return;
                s.Pole("pole", new Vector3(0.88f, -0.1f, 0f), new Vector3(0.88f, 1f, 0f), 0.04f, 0.035f, 5);
                if (i % 18 == 0) s.Beam("dark plank", new Vector3(0.5f, -0.2f, 0f), new Vector3(-2.6f, -2.2f, 0f), 0.16f, 0.2f);
                s.Beam("dark plank", new Vector3(0.8f, -0.18f, 0f), new Vector3(-3f, -0.18f, 0f), 0.14f, 0.16f);
                if (i % 24 == 0 && t < 0.98f) HollowThings.Hanging(s, 0.88f, 1.75f, 0f, 2.3f, 2.6f, 0.16f);
                if (i % 24 == 0 && t < 0.98f) s.Pole("pole", new Vector3(0.88f, 0.9f, 0f), new Vector3(0.88f, 2.35f, 0f), 0.035f, 0.03f, 5);
            });
            if (i % 6 == 0 && i + 6 < n)
            {
                Vector3 b = At(t, RingFar + 0.88f), c = At(t + 6f / n, RingFar + 0.88f);
                foreach (float up in new[] { 0.95f }) s.Pole("rope", b + Vector3.up * up, c + Vector3.up * up, 0.018f, 0.018f, 4);
                s.Guard(b, c);
            }
        }
        float top = Foot + Rise;
        for (int i = 0; i < 56; i++)
        {
            float a = i * 360f / 56f;
            s.In(HollowFrame.Turned(new Vector3(RingX + Mathf.Cos(a * Mathf.Deg2Rad) * 9.2f, top, RingZ + Mathf.Sin(a * Mathf.Deg2Rad) * 9.2f), -a), () =>
            {
                float ahead = Mathf.DeltaAngle(a, From + Turns);
                bool opens = ahead > 1f && ahead < 140f;
                s.Box("plank", -2.4f, -0.08f, -0.54f, opens ? -0.8f : 1.7f, 0.02f, 0.54f);
                if (i % 2 == 0 && !opens) s.Beam("dark plank", new Vector3(1.5f, -0.2f, 0f), new Vector3(-3.4f, -2.4f, 0f), 0.2f, 0.26f);
                if (i % 2 == 0) s.Pole("pole", new Vector3(1.6f, 0f, 0f), new Vector3(1.6f, 3.2f, 0f), 0.06f, 0.05f, 6);
                s.Box("white", 1.52f, 0f, -0.52f, 1.6f, 0.75f, 0.52f);
                if (i % 4 == 0) HollowThings.Lamp(s, 1.1f, 2.5f, 0f, 6.5f, 0.34f);
                if (i % 4 == 0) s.Pole("rope", new Vector3(1.1f, 3f, 0f), new Vector3(1.1f, 3.6f, 0f), 0.02f, 0.02f, 4);
                if (i % 7 == 3) HollowThings.Shelf(s, 1.45f, 0.9f, 0f, 0.9f, 270f, 2, "lamps");
                s.Box("dark plank", 1.4f, 3.15f, -0.56f, 1.72f, 3.3f, 0.56f);
                s.Beam("pole", new Vector3(1.6f, 3.3f, 0f), new Vector3(-2.6f, 4.6f, 0f), 0.08f, 0.1f);
            });
        }
        for (int i = 0; i < 28; i++)
        {
            float a = i * 360f / 28f, b = (i + 1) * 360f / 28f;
            Vector3 Round(float at, float r, float up) => new(RingX + Mathf.Cos(at * Mathf.Deg2Rad) * r, top + up, RingZ + Mathf.Sin(at * Mathf.Deg2Rad) * r);
            s.Lid(i % 2 == 0 ? "linen" : "saffron", Round(a, 10.9f, 3.3f), Round(b, 10.9f, 3.3f), Round(b, 6.6f, 4.7f), Round(a, 6.6f, 4.7f), 0.12f);
        }
        s.Stand("stands", RingX + 8.4f, top + 0.02f, RingZ + 2f, 90f);
        s.Stand("mends", RingX - 8.2f, top + 0.02f, RingZ + 3f, 270f);
    }

    static void HungRow(HollowShapes s)
    {
        HollowSite? was = null;
        foreach (var h in HollowSites.All)
        {
            if (!h.name.StartsWith("the hung row")) continue;
            if (was is { } o)
            {
                float q = h.at.x > o.at.x ? 1f : -1f;
                if (Mathf.Abs(h.at.x - o.at.x) > 5f && Mathf.Abs(h.at.y - o.at.y) < 4f)
                    Boards(s, new Vector3(o.at.x + q * (o.wide * 0.5f - 0.1f), o.at.y + 0.01f, o.at.z - 0.6f), new Vector3(h.at.x - q * (h.wide * 0.5f - 0.1f), h.at.y + 0.01f, h.at.z - 0.6f), 1f, false, 0.045f * Mathf.Abs(h.at.x - o.at.x));
                else
                    HollowThings.Ladder(s, new Vector3(o.at.x, o.at.y, o.at.z - 0.95f), new Vector3(o.at.x, h.at.y, h.at.z - 0.95f), 0.5f, new Vector3(o.at.x, o.at.y, o.at.z - 0.5f), new Vector3(o.at.x, h.at.y, h.at.z - 0.5f));
            }
            else Boards(s, new Vector3(59.1f, 31.61f, 82.55f), new Vector3(h.at.x + h.wide * 0.5f - 0.1f, h.at.y + 0.01f, h.at.z - 0.6f), 1f, false, 0.3f);
            if (h.name.EndsWith("4") || h.name.EndsWith("7")) HollowThings.Washing(s, h.at + new Vector3(-h.wide * 0.5f, 2.3f, -1f), h.at + new Vector3(h.wide * 0.5f, 2.3f, -1f), 0.2f);
            was = h;
        }
    }

    static void Windows(HollowShapes s)
    {
        foreach (var (px, pz, wide) in HollowPlan.Pillars)
        {
            if (HollowPlan.Nearest(new Vector2(px, pz), HollowPlan.Shore, out float side) * side < 6f || wide < 3f) continue;
            float foot = solid.At(px, pz).floor, high = Mathf.Min(62f, Roof(new Vector3(px + wide + 5f, foot + 8f, pz)) - 9f);
            int k = 0;
            for (float up = Mathf.Max(foot, 1f) + (px == RingX ? 39f : 5f); up < high; up += s.Any(1.5f, 2.6f), k++)
            {
                float a = k * 0.62f + px, c = Mathf.Cos(a), q = Mathf.Sin(a), r = wide + 9f;
                while (r > 1f && solid.Rock(new Vector3(px + c * r, up, pz + q * r)) < 0f) r -= 0.12f;
                s.In(HollowFrame.Turned(new Vector3(px + c * r, up, pz + q * r), 90f - a * Mathf.Rad2Deg), () =>
                {
                    string stone = s.Pick("rubble", "ochre", "rubble", "sooted");
                    foreach (float side in new[] { -1f, 1f }) s.Box(stone, side * 0.42f - 0.13f, -0.15f, -0.6f, side * 0.42f + 0.13f, 1.2f, 0.16f);
                    s.Box(stone, -0.58f, 1.08f, -0.6f, 0.58f, 1.32f, 0.2f);
                    s.Box("sooted", -0.31f, -0.1f, -0.7f, 0.31f, 1.1f, -0.36f);
                    s.Box("shade", -0.26f, 0.02f, -0.36f, 0.26f, 0.98f, -0.32f);
                    s.Box("dark plank", -0.62f, -0.14f, -0.3f, 0.62f, 0f, 0.42f);
                    s.Hung(HollowThings.Dye(s), new Vector3(-0.3f, 1.06f, -0.05f), new Vector3(k % 2 == 0 ? -0.04f : 0.02f, 1.06f, -0.05f), 0.95f, 0.03f, 0f);
                    HollowThings.Jar(s, 0.36f, 0f, 0.24f, s.Any(0.16f, 0.3f));
                    s.Light(0f, 0.6f, 0.3f, 0.8f, 0.2f);
                    if (k % 3 == 1) s.Hung(HollowThings.Dye(s), new Vector3(-0.5f, -0.05f, 0.5f), new Vector3(0.45f, -0.05f, 0.5f), 1.1f, 0.03f, 0f);
                });
            }
        }
    }

    public static readonly (string way, float side)[] Loosens = { ("the first street", 1f), ("white lane", -1f), ("the school lane", 1f) };

    public static void Loosened(HollowShapes s)
    {
        foreach (var (name, side) in Loosens)
        {
            var w = HollowPlan.Way(name);
            for (int k = 0; k + 1 < w.at.Length; k++)
            {
                Vector3 a = w.at[k], b = w.at[k + 1], d = b - a;
                float long_ = d.magnitude;
                if (Mathf.Abs(d.y) / long_ > 0.05f) continue;
                d /= long_;
                for (float along = s.Any(0.2f, 1.2f); along < long_; along += s.Any(0.35f, 1.9f))
                {
                    float off = w.wide * 0.5f + s.Any(0.02f, 0.62f), big = Mathf.Lerp(0.04f, 0.13f, Mathf.Pow(s.Any(), 1.7f)), turn = s.Any(0f, 360f), lean = s.Any(-9f, 9f);
                    var p = a + d * along + new Vector3(d.z, 0f, -d.x) * (side * off);
                    if (HollowSites.All.Any(h => h.kind != "hung" && h.Off(p.x, p.z) < 0.25f) || HollowPlan.Ways.Any(o => Mathf.Abs(o.at[0].y - a.y) < 1f && HollowPlan.Off(o.at, p.x, p.z, out _) < o.wide * 0.5f)) continue;
                    p.y = Ground(p.x, p.z, a.y + 1f);
                    if (Mathf.Abs(p.y - a.y) > 0.35f) continue;
                    s.to.small = true;
                    s.Stone(s.Pick("rubble", "block", "block"), p, new Vector3(big, big * s.Any(0.45f, 0.7f), big * s.Any(0.65f, 0.95f)), turn, lean, 0.3f, big > 0.08f ? 3 : 2);
                    s.to.small = false;
                }
            }
        }
    }

    static void Gutters(HollowShapes s)
    {
        foreach (var (name, side) in new[] { ("the first street", -1f), ("white lane", 1f), ("the school lane", -1f), ("the back lane", 1f), ("the rope walk", 1f), ("the keepers' row", -1f), ("the weavers' row", -1f) })
        {
            var w = HollowPlan.Way(name);
            for (int k = 0; k + 1 < w.at.Length; k++)
            {
                Vector3 a = w.at[k], b = w.at[k + 1], d = b - a;
                float long_ = d.magnitude;
                if (Mathf.Abs(d.y) / long_ > 0.05f) continue;
                d /= long_;
                var out_ = new Vector3(d.z, 0f, -d.x) * (side * (w.wide * 0.5f - 0.32f));
                s.In(HollowFrame.Turned(a + out_, Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg), () =>
                {
                    for (float z = 0f; z < long_; z += 0.8f)
                        foreach (float q in new[] { -1f, 1f }) s.Box("slate", q * 0.19f - 0.07f, -0.12f, z, q * 0.19f + 0.07f, 0.035f + s.Any(-0.012f, 0.012f), Mathf.Min(long_, z + 0.77f), 0.9f);
                    s.Box("pan water", -0.13f, -0.1f, 0f, 0.13f, 0.012f, long_, 3f);
                });
                for (float at = s.Any(2f, 5f); at < long_ - 1f; at += s.Any(5f, 9f))
                {
                    var p = a + d * at - out_ * s.Any(1.02f, 1.12f);
                    s.In(HollowFrame.Turned(p, 0f), () => HollowThings.Bowl(s, 0f, 0f, 0f, s.Any(0.13f, 0.2f), null, "pan water"));
                }
            }
        }
    }
}
