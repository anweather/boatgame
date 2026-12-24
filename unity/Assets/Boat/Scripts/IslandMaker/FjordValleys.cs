using System;
using System.Collections.Generic;
using UnityEngine;

// Where the fjord island's side valleys lie (C168): one over the second inlet's head, one behind the hanging fall, three down to each inlet and those round the coast, each shortened until it stands clear of the kept ground, the inlets and the other valleys.
public static class FjordValleys
{
    internal static void Valleys(FjordIsland f)
    {
        OverTheSecondInlet(f);
        BehindTheHangingFall(f);
        DownToTheMainInlet(f);
        DownToTheSecondInlet(f);
        RoundTheCoast(f);
    }

    static void OverTheSecondInlet(FjordIsland f)
    {
        var headWay = (f.secondApex - f.SecondEnd).normalized;
        float tilt = (f.U(20) < 0.5f ? -1f : 1f) * (20f + 20f * f.U(21));
        var dir = Turned(headWay, tilt);
        var lip = f.secondApex + headWay * (FjordIsland.SecondHeadHalf * 0.92f);
        float len = 380f + 160f * f.U(22);
        Add(f, lip + dir * len, lip, 50f * (f.U(23) - 0.5f), 95f + 25f * f.U(24), 0f, 185f + 40f * f.U(25), 130f, f.secondApex + headWay * 20f, true, true);
    }

    static void BehindTheHangingFall(FjordIsland f)
    {
        var east = new Vector2(790f, FjordGround.HangingZ(790f));
        var eastHead = east;
        while (f.Inland(eastHead + new Vector2(10f, 0f)) > 300f && FjordIsland.ToLine(f.through, eastHead + new Vector2(10f, 0f)) > 1.6f * FjordIsland.ThroughHalf + 60f) eastHead += new Vector2(10f, 0f);
        eastHead.y += 60f * (f.U(26) - 0.5f);
        float eastFloor = FjordGround.LipHeight + FjordGround.LipRise * (east.x - 640f);
        Add(f, eastHead, east, 40f * (f.U(27) - 0.5f), 125f, eastFloor + 75f + 40f * f.U(28), eastFloor, 150f, east, false, true);
    }

    static void DownToTheMainInlet(FjordIsland f)
    {
        for (int k = 0; k < 3; k++)
        {
            float z = -650f + 280f * k + 80f * f.U(30 + k);
            var mouth = new Vector2(FjordGround.Along(FjordGround.Axis, z) + 265f, z);
            var way = IslandShape.Compass(115f - 25f * k + 15f * (f.U(33 + k) - 0.5f));
            Add(f, mouth + way * (330f + 170f * f.U(36 + k)), mouth, 60f * (f.U(39 + k) - 0.5f), 105f + 35f * f.U(42 + k), 0f, 210f + 60f * f.U(45 + k), 110f + 40f * f.U(48 + k), mouth - new Vector2(170f, 0f), true, false);
        }
    }

    static void DownToTheSecondInlet(FjordIsland f)
    {
        for (int k = 0; k < 3; k++)
        {
            float s = 280f + 170f * k + 60f * f.U(50 + k);
            var at = FjordSecondInlet.SecondAt(f, s);
            var ahead = (FjordSecondInlet.SecondAt(f, s + 5f) - FjordSecondInlet.SecondAt(f, s - 5f)).normalized;
            var west = new Vector2(-ahead.y, ahead.x);
            var mouth = at + west * (FjordIsland.SecondReach * 0.9f);
            var way = Turned(west, 40f * (f.U(53 + k) - 0.5f));
            Add(f, mouth + way * (320f + 160f * f.U(56 + k)), mouth, 60f * (f.U(59 + k) - 0.5f), 100f + 35f * f.U(62 + k), 0f, 200f + 60f * f.U(65 + k), 110f + 40f * f.U(68 + k), at + west * (FjordIsland.SecondReach * 0.3f), true, false);
        }
    }

    static void RoundTheCoast(FjordIsland f)
    {
        const int bearings = 16;
        for (int k = 0; k < bearings; k++)
        {
            float bearing = (k + 0.7f * (f.U(70 + k) - 0.5f)) * 360f / bearings;
            var way = IslandShape.Compass(bearing);
            float coast = f.CoastRadius(way);
            var shore = FjordIsland.SiteMiddle + way * coast;
            float w = f.StrandWidth(shore - way);
            float len = 380f + 260f * f.U(90 + k);
            float half = 80f + 55f * f.U(110 + k);
            bool cliff = w < 40f;
            var inner = FjordIsland.SiteMiddle + way * (coast - 45f);
            float atLip = f.Land(inner, 45f, f.Plateau(inner), out _, out _);
            int before = f.valleys.Count;
            foreach (float turn in new[] { 0f, 30f, -30f, 55f, -55f })
            {
                if (f.valleys.Count > before) break;
                var inward = Turned(-way, turn);
                if (cliff && f.U(130 + k) < 0.7f && atLip > 60f)
                    Add(f, inner + inward * len, inner, 70f * (f.U(150 + k) - 0.5f), half, 0f, 0.7f * atLip, 100f + 60f * f.U(170 + k), shore + way * 30f, true, false);
                else
                {
                    var mouth = FjordIsland.SiteMiddle + way * (coast + (cliff ? 40f : -0.55f * w));
                    Add(f, mouth + inward * len, mouth, 70f * (f.U(150 + k) - 0.5f), half, 0f, cliff ? -14f - 8f * f.U(190 + k) : 1.8f, 100f + 60f * f.U(170 + k), mouth, false, false);
                }
            }
        }
    }

    static Vector2 Turned(Vector2 v, float degrees)
    {
        float c = Mathf.Cos(degrees * Mathf.Deg2Rad), s = Mathf.Sin(degrees * Mathf.Deg2Rad);
        return new Vector2(v.x * c + v.y * s, -v.x * s + v.y * c);
    }

    static Vector2[] Line(Vector2 head, Vector2 mouth, float bow)
    {
        var way = (mouth - head).normalized;
        var side = new Vector2(way.y, -way.x);
        return new[] { head, Vector2.Lerp(head, mouth, 0.5f) + side * bow, mouth };
    }

    static void Add(FjordIsland f, Vector2 head, Vector2 mouth, float bow, float half, float headFloor, float mouthFloor, float cirque, Vector2 fallTo, bool falls, bool always)
    {
        const float Step = 30f;
        float shortest = mouthFloor < 0f ? 170f : 260f;
        var inward = (head - mouth).normalized;
        for (float len = Vector2.Distance(head, mouth); len >= shortest; len -= Step)
        {
            var line = Line(mouth + inward * len, mouth, bow * len / Vector2.Distance(head, mouth));
            float fell = f.Plateau(line[0]);
            float floor = headFloor > 0f ? headFloor : Mathf.Max(mouthFloor + 70f, fell - 70f - 50f * f.U(200 + f.valleys.Count));
            floor = Mathf.Min(floor, fell - 45f);
            if (always) floor = Mathf.Max(floor, mouthFloor + 50f);
            if (floor < mouthFloor + 30f) continue;
            var valley = new FjordValley(line, half, floor, mouthFloor, Mathf.Min(cirque, 0.35f * len), 230f, falls, fallTo, f.valleys.Count == 1 || f.U(210 + f.valleys.Count) < 0.3f);
            if (!always && !Clear(f, valley)) continue;
            f.valleys.Add(valley);
            return;
        }
    }

    static bool Clear(FjordIsland f, FjordValley v)
    {
        float length = v.length;
        for (float s = -v.half * 0.5f; s <= length; s += 15f)
        {
            var p = PointOn(v.line, s);
            bool end = s > length - Mathf.Max(0.28f * length, 2.3f * v.half);
            float room = v.HalfAt(Mathf.Max(0f, s)) * 0.85f;
            if (f.site.Outside(p) < FjordIsland.Blend + room) return false;
            if (f.Inland(p) < (end ? -60f : 120f)) return false;
            if (!end && FjordGround.Distance(FjordGround.Axis, p, out _, out _) < 330f + room) return false;
            if (!end && FjordGround.Distance(f.secondLine, p, out _, out _) < FjordIsland.SecondReach + room) return false;
            if (s > 0.6f * length && FjordIsland.ToLine(f.through, p) < FjordIsland.ThroughHalf + 0.3f * room) return false;
            if (f.valleys.Exists(o => FjordGround.Distance(o.line, p, out _, out _) < (room + o.half) * 1.05f)) return false;
        }
        return true;
    }

    static Vector2 PointOn(Vector2[] line, float s)
    {
        if (s <= 0f) return line[0] + (line[0] - line[1]).normalized * -s;
        float run = 0f;
        for (int k = 1; k < line.Length; k++)
        {
            float len = Vector2.Distance(line[k - 1], line[k]);
            if (run + len >= s) return Vector2.Lerp(line[k - 1], line[k], (s - run) / len);
            run += len;
        }
        return line[line.Length - 1];
    }
}
