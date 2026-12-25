using System;
using System.Collections.Generic;
using UnityEngine;

// A village's free-standing walls laid stone by stone (C145): a dry-stone wall two faces of small flat stones in rough courses that follow the ground, battered in from a wide foot of bigger stones set proud, through stones across it now and then, and a cope along its top in runs (stones on edge tall and short in turn, runs leaned one way then the other, now and then flat caps, a stone gone here and there), every stone laid (weathered and lichened as drawn); a hedge bank two lower faces battered harder, its top a turf hump grown over with grass and ferns. Stones and tufts for the ground's scatter; the dark hearting and the turf the kit draws (QuarterPieces).
public static class FieldWalls
{
    public const float High = 1.02f, FootHalf = 0.34f, TopHalf = 0.21f, CourseLow = 0.09f, CourseHigh = 0.19f, StoneShort = 0.2f, StoneLong = 0.58f, CopeLow = 0.2f, CopeHigh = 0.32f, FootProud = 0.07f, ThroughEvery = 1.1f, CopeMissing = 0.015f;
    public const float BankHigh = 0.72f, BankFootHalf = 0.66f, BankTopHalf = 0.42f, TurfHigh = 0.42f;

    public static bool Laid(VillageBound kind) => kind is VillageBound.DryStone or VillageBound.HedgeBank;

    public static float Top(VillageBound kind) => kind == VillageBound.HedgeBank ? BankHigh : High;

    public static float Half(VillageBound kind, float up)
    {
        bool bank = kind == VillageBound.HedgeBank;
        float top = Top(kind);
        return Mathf.Lerp(bank ? BankFootHalf : FootHalf, bank ? BankTopHalf : TopHalf, Mathf.Clamp01(up / top));
    }

    public static float Foot(Func<float, float, float> height, Vector2 at, Vector2 across, float half)
    {
        var l = at - across * half;
        var r = at + across * half;
        return Mathf.Min(height(at.x, at.y), Mathf.Min(height(l.x, l.y), height(r.x, r.y)));
    }

    public static TestGroundScatter Scatter(IEnumerable<(Vector2[] line, VillageBound kind)> bounds, Func<float, float, float> height)
    {
        var s = new TestGroundScatter();
        int salt = 0;
        foreach (var (line, kind) in bounds)
        {
            if (!Laid(kind)) continue;
            for (int i = 1; i < line.Length; i++) Piece(s, line[i - 1], line[i], kind, height, ++salt);
        }
        return s;
    }

    static float H(int a, int b, int c) => TestGround.Hash(a, b, c);

    static float U(int a, int b, int c) => 0.5f + 0.5f * TestGround.Hash(a, b, c);

    static void Piece(TestGroundScatter s, Vector2 a, Vector2 b, VillageBound kind, Func<float, float, float> height, int salt)
    {
        float length = Vector2.Distance(a, b);
        if (length < 0.3f) return;
        var dir = (b - a) / length;
        var across = new Vector2(-dir.y, dir.x);
        float yaw = Mathf.Atan2(-dir.y, dir.x) * Mathf.Rad2Deg;
        bool bank = kind == VillageBound.HedgeBank;
        float top = Top(kind);
        float footHalf = Half(kind, 0f);
        Func<float, float> ground = along => Foot(height, a + dir * Mathf.Clamp(along, 0f, length), across, footHalf);
        float wallTone = 0.3f * H(salt, 1, 3301);
        Courses(s, a, kind, salt, length, dir, across, yaw, top, ground, wallTone);
        if (bank) Bank(s, a, dir, across, length, top, ground, salt);
        else
        {
            Throughs(s, a, kind, salt, length, dir, across, yaw, top, ground);
            Cope(s, at => a + dir * at, dir, length, yaw, top, ground, salt);
        }
    }

    static void Courses(TestGroundScatter s, Vector2 a, VillageBound kind, int salt, float length, Vector2 dir, Vector2 across, float yaw, float top, Func<float, float> ground, float wallTone)
    {
        foreach (int side in new[] { -1, 1 })
        {
            float y = 0f;
            int row = 0;
            while (y < top - 0.04f)
            {
                float course = Mathf.Lerp(CourseLow, CourseHigh, U(row, salt * 2 + side, 3303));
                bool footCourse = row == 0;
                if (footCourse) course *= 1.35f;
                course = Mathf.Min(course, top - y);
                float sAt = -StoneLong * U(row, salt * 2 + side, 3305);
                int k = 0;
                while (sAt < length)
                {
                    int id = row * 173 + k;
                    float u = U(id, salt * 2 + side, 3307);
                    float size = Mathf.Lerp(StoneShort, StoneLong, u * u) * (footCourse ? 1.3f : 1f);
                    float from = Mathf.Max(sAt, -0.05f), to = Mathf.Min(sAt + size, length + 0.05f);
                    sAt += size;
                    k++;
                    if (to - from < 0.08f) continue;
                    float at = (from + to) * 0.5f;
                    float high = course * (0.82f + 0.18f * U(id, salt, 3309));
                    float mid = ground(at) + y + high * 0.5f + 0.025f * H(id, salt * 2 + side, 3311) - (footCourse ? 0.12f : 0f);
                    float half = Half(kind, y + high * 0.5f);
                    float depth = (footCourse ? 0.36f : 0.22f) + 0.1f * U(id, salt, 3313);
                    float proud = (footCourse ? FootProud : 0f) + 0.018f * H(id, salt, 3315);
                    var p = a + dir * at + across * (side * (half + proud - depth * 0.5f));
                    float tone = Mathf.Clamp01(U(id, salt * 2 + side, 3317) * 0.8f + wallTone);
                    s.stones.Add(Slab(p, mid, (to - from) * 0.97f, high, depth, yaw + 4f * H(id, salt, 3319), tone, id));
                    if (!footCourse && H(id, salt * 2 + side, 3321) > 0.45f)
                    {
                        float pin = 0.05f + 0.04f * U(id, salt, 3323);
                        var q = a + dir * Mathf.Min(to, length) + across * (side * (half - 0.06f));
                        s.stones.Add(Slab(q, mid - ground(at) + ground(Mathf.Min(to, length)) + high * 0.3f * H(id, salt, 3325), pin * 1.7f, pin, 0.14f, yaw + 25f * H(id, salt, 3327), 1f - tone, id + 7));
                    }
                }
                y += course * 0.96f;
                row++;
            }
        }
    }

    static void Throughs(TestGroundScatter s, Vector2 a, VillageBound kind, int salt, float length, Vector2 dir, Vector2 across, float yaw, float top, Func<float, float> ground)
    {
        float through = 0.4f * U(salt, 2, 3329) * ThroughEvery;
        for (int n = 0; through < length; n++, through += ThroughEvery * (0.75f + 0.5f * U(n, salt, 3331)))
        {
            float up = top * 0.55f;
            float half = Half(kind, up);
            float size = 0.16f + 0.1f * U(n, salt, 3333);
            s.stones.Add(Slab(a + dir * through + across * (0.02f * H(n, salt, 3335)), ground(through) + up, size, 0.1f, half * 2f + 0.14f, yaw + 3f * H(n, salt, 3337), U(n, salt, 3339), n));
        }
    }

    public static void Cope(TestGroundScatter s, Func<float, Vector2> line, Vector2 dir, float length, float yaw, float top, Func<float, float> ground, int salt)
    {
        float c = 0.02f, left = 0f, lean = 0f;
        int mode = 0, run = 0;
        for (int n = 0; c < length - 0.04f; n++)
        {
            if (left <= 0f)
            {
                float pick = U(run, salt, 3353);
                mode = pick < 0.55f ? 0 : pick < 0.92f ? 1 : 2;
                left = 0.7f + 2.4f * U(run, salt, 3355);
                lean = (run % 2 == 0 ? 1f : -1f) * (14f + 16f * U(run, salt, 3357));
                run++;
            }
            if (U(n, salt, 3359) < CopeMissing)
            {
                c += 0.12f + 0.1f * U(n, salt, 3361);
                left -= 0.2f;
                continue;
            }
            float thick, high, tilt, deep = TopHalf * 2f + 0.02f + 0.07f * U(n, salt, 3347);
            if (mode == 0)
            {
                thick = 0.06f + 0.07f * U(n, salt, 3341);
                high = n % 2 == 0 ? CopeHigh * (0.92f + 0.22f * U(n, salt, 3343)) : CopeLow * (0.7f + 0.35f * U(n, salt, 3343));
                tilt = 7f * H(n, salt, 3345);
            }
            else if (mode == 1)
            {
                thick = 0.05f + 0.06f * U(n, salt, 3341);
                high = Mathf.Lerp(CopeLow, CopeHigh, U(n, salt, 3343)) * 0.85f;
                tilt = lean + 7f * H(n, salt, 3345);
            }
            else
            {
                thick = 0.22f + 0.2f * U(n, salt, 3341);
                high = 0.05f + 0.04f * U(n, salt, 3343);
                tilt = 4f * H(n, salt, 3345);
                deep += 0.08f;
            }
            float r = Mathf.Abs(tilt) * Mathf.Deg2Rad;
            float span = thick * Mathf.Cos(r) + high * Mathf.Sin(r);
            float rise = high * Mathf.Cos(r) + thick * Mathf.Sin(r);
            float at = c + span * 0.5f;
            var p = line(Mathf.Min(at, length)) + new Vector2(-dir.y, dir.x) * (0.03f * H(n, salt, 3363));
            s.stones.Add(new TestStone(new Vector3(p.x, ground(Mathf.Min(at, length)) + top + rise * 0.5f - 0.05f + high * 0.35f, p.y), thick, high / thick, yaw + 5f * H(n, salt, 3349), CopeTone(n, salt), TestGroundScatter.Shapes + (n + 3) % TestGroundScatter.Slabs, deep, tilt, true));
            float step = span * (mode == 1 ? 0.85f : 1f) + (mode == 2 ? 0.015f : 0.004f + 0.012f * U(n, salt, 3365));
            c += step;
            left -= step;
        }
    }

    static readonly int[] CopeColumns = { 2, 5, 7, 0 };

    static float CopeTone(int n, int salt) => (CopeColumns[(int)(U(n, salt * 3, 3351) * 3.999f)] + 0.5f) / 8f;

    static void Bank(TestGroundScatter s, Vector2 a, Vector2 dir, Vector2 across, float length, float top, Func<float, float> ground, int salt)
    {
        int n = 0;
        for (float d = 0.15f; d < length; d += 0.3f, n++)
            for (int j = -1; j <= 1; j++)
            {
                float u = U(n * 3 + j, salt, 3361), v = U(n * 3 + j, salt, 3363);
                if (u < 0.35f) continue;
                var p = a + dir * (d + 0.25f * H(n * 3 + j, salt, 3365)) + across * (j * BankTopHalf * 0.6f + 0.1f * H(n, j, 3367));
                float y = ground(d) + top + TurfHigh * (j == 0 ? 0.92f : 0.6f);
                var kind = v < 0.22f ? TestTuftKind.Fern : TestTuftKind.Tussock;
                s.tufts.Add(new TestTuft(new Vector3(p.x, y, p.y), 0.35f + 0.35f * v, 0.3f + 0.45f * u + (kind == TestTuftKind.Fern ? 0.15f : 0f), 360f * u, 0.25f + 0.6f * v, kind));
            }
    }

    static TestStone Slab(Vector2 p, float mid, float length, float high, float deep, float turn, float tone, int id) =>
        new(new Vector3(p.x, mid + high * 0.35f, p.y), length, high / length, turn, tone, TestGroundScatter.Shapes + Mathf.Abs(id) % TestGroundScatter.Slabs, deep, 0f, true);
}
