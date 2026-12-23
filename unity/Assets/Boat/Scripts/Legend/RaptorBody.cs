using System.Collections.Generic;
using UnityEngine;

// A raptor's body from numbers (K44): a bird that cannot fly, 3.3 m from its nose to the last feather of its tail, a grown man's chest high: a deep narrow breast, a neck that folds back on itself, a long bare snout with a hooked end, an eye that looks out to the side, arms folded like wings with their long feathers on them, a stiff tail that opens in a fan, drumsticks in feather down to a scaled shank, and one toe held off the ground with a hook on it.
public static class RaptorBody
{
    public const int Pelvis = 0, Chest = 1, Neck = 2, NeckBones = 5, Head = 7, Jaw = 8, Lids = 9, Tail = 10, TailBones = 7, Legs = 17, Wings = 25, Count = 31;
    public const float Hip = 1.02f, NeckBone = 0.145f, TailBone = 0.235f, ToeTall = 0.05f, LiesDown = 0.74f;
    public const int Coat = 8231;

    static readonly float[] neckRise = { 38f, 72f, 88f, 80f, 58f };
    static readonly float[] neckThick = { 0.135f, 0.112f, 0.094f, 0.083f, 0.076f, 0.07f };
    static readonly float[] tailThick = { 0.105f, 0.08f, 0.062f, 0.048f, 0.036f, 0.027f, 0.019f, 0.012f };

    public static float Side(int limb) => limb == 0 ? -1f : 1f;

    public static Vector3 HipOf(int leg) => new(Side(leg) * 0.12f, 1f, -0.02f);

    public static Vector3 KneeOf(int leg) => new(Side(leg) * 0.185f, 0.72f, 0.27f);

    public static Vector3 AnkleOf(int leg) => new(Side(leg) * 0.165f, 0.36f, -0.1f);

    public static Vector3 ToesOf(int leg) => new(Side(leg) * 0.165f, ToeTall, 0.06f);

    static Vector3 ShoulderOf(int arm) => new(Side(arm) * 0.135f, 1.03f, 0.6f);

    static Vector3 ElbowOf(int arm) => new(Side(arm) * 0.21f, 0.9f, 0.36f);

    static Vector3 WristOf(int arm) => new(Side(arm) * 0.2f, 0.87f, 0.64f);

    public static BeastBones Bones()
    {
        var b = new BeastBones(Count);
        b.rest[Pelvis] = BeastBones.Bone.Of(new Vector3(0f, 1.05f, -0.02f), Vector3.forward, Vector3.up);
        b.rest[Chest] = BeastBones.Bone.Of(new Vector3(0f, 1.05f, 0.42f), Vector3.forward, Vector3.up);
        var at = new Vector3(0f, 1.13f, 0.7f);
        for (int k = 0; k < NeckBones; k++)
        {
            float a = neckRise[k] * Mathf.Deg2Rad;
            var way = new Vector3(0f, Mathf.Sin(a), Mathf.Cos(a));
            b.rest[Neck + k] = BeastBones.Bone.Of(at, way, Vector3.up);
            at += way * NeckBone;
        }
        b.rest[Head] = BeastBones.Bone.Of(at, new Vector3(0f, -0.1f, 1f), Vector3.up);
        b.rest[Jaw] = BeastBones.Bone.Of(b.rest[Head].Put(new Vector3(0f, -0.05f, 0.02f)), b.rest[Head].z, Vector3.up);
        b.rest[Lids] = BeastBones.Bone.Of(b.rest[Head].Put(new Vector3(0f, 0.036f, 0.112f)), b.rest[Head].z, Vector3.up);
        at = new Vector3(0f, 1.08f, -0.34f);
        for (int k = 0; k < TailBones; k++)
        {
            b.rest[Tail + k] = BeastBones.Bone.Of(at, new Vector3(0f, 0.03f, -1f), Vector3.up);
            at += b.rest[Tail + k].z * TailBone;
        }
        for (int leg = 0; leg < 2; leg++)
        {
            Vector3 hip = HipOf(leg), knee = KneeOf(leg), ankle = AnkleOf(leg), toes = ToesOf(leg);
            int l = Legs + leg * 4;
            b.rest[l] = BeastBones.Bone.Of(hip, knee - hip, Vector3.forward);
            b.rest[l + 1] = BeastBones.Bone.Of(knee, ankle - knee, Vector3.forward);
            b.rest[l + 2] = BeastBones.Bone.Of(ankle, toes - ankle, Vector3.forward);
            b.rest[l + 3] = BeastBones.Bone.Of(new Vector3(toes.x, 0f, toes.z), Vector3.forward, Vector3.up);
            b.lowerLong[l + 1] = (ankle - knee).magnitude;
            b.lowerLong[l + 2] = (toes - ankle).magnitude;
        }
        for (int arm = 0; arm < 2; arm++)
        {
            Vector3 shoulder = ShoulderOf(arm), elbow = ElbowOf(arm), wrist = WristOf(arm);
            int a = Wings + arm * 3;
            b.rest[a] = BeastBones.Bone.Of(shoulder, elbow - shoulder, Vector3.up);
            b.rest[a + 1] = BeastBones.Bone.Of(elbow, wrist - elbow, Vector3.up);
            b.rest[a + 2] = BeastBones.Bone.Of(wrist, new Vector3(Side(arm) * 0.1f, -0.55f, 0.8f), Vector3.up);
        }
        return b;
    }

    static BeastFlesh Flesh(BeastBones b, float thinnest)
    {
        var f = new BeastFlesh { thinnest = thinnest };
        f.Egg(new Vector3(0f, 1.03f, 0.36f), new Vector3(0.175f, 0.215f, 0.36f), Chest, 0.1f);
        f.Egg(new Vector3(0f, 0.99f, 0.6f), new Vector3(0.135f, 0.185f, 0.19f), Chest, 0.1f);
        f.Egg(new Vector3(0f, 1.06f, -0.04f), new Vector3(0.15f, 0.185f, 0.34f), Pelvis, 0.12f);
        f.Cone(new Vector3(0f, 1.1f, 0.5f), 0.15f, b.rest[Neck].at, neckThick[0], Chest, 0.12f, -1, Neck);
        for (int k = 0; k < NeckBones; k++)
        {
            var on = k + 1 < NeckBones ? b.rest[Neck + k + 1].at : b.rest[Head].at;
            f.Cone(b.rest[Neck + k].at, neckThick[k], on, neckThick[k + 1], Neck + k, 0.05f, k > 0 ? Neck + k - 1 : Chest, k + 1 < NeckBones ? Neck + k + 1 : Head);
        }
        f.Cone(new Vector3(0f, 1.07f, -0.1f), 0.15f, b.rest[Tail].at, tailThick[0], Pelvis, 0.1f, -1, Tail);
        for (int k = 0; k < TailBones; k++)
            f.Cone(b.rest[Tail + k].at, tailThick[k], b.rest[Tail + k].at + b.rest[Tail + k].z * TailBone, tailThick[k + 1], Tail + k, 0.03f, k > 0 ? Tail + k - 1 : Pelvis, k + 1 < TailBones ? Tail + k + 1 : -1);
        for (int leg = 0; leg < 2; leg++)
        {
            float side = Side(leg);
            Vector3 hip = HipOf(leg), knee = KneeOf(leg), ankle = AnkleOf(leg), toes = ToesOf(leg);
            int l = Legs + leg * 4;
            f.Egg(Vector3.Lerp(hip, knee, 0.42f) + new Vector3(side * 0.015f, 0f, -0.03f), new Vector3(0.115f, 0.225f, 0.2f), l, 0.08f);
            f.Cone(hip, 0.14f, knee, 0.09f, l, 0.06f, Pelvis, l + 1);
            f.Cone(knee, 0.092f, Vector3.Lerp(knee, ankle, 0.5f) + new Vector3(0f, 0.01f, -0.015f), 0.08f, l + 1, 0.04f, l);
            f.Cone(Vector3.Lerp(knee, ankle, 0.45f), 0.075f, ankle, 0.038f, l + 1, 0.04f, -1, l + 2);
            f.Cone(ankle, 0.039f, toes + new Vector3(0f, 0.012f, 0f), 0.034f, l + 2, 0.02f, l + 1, l + 3);
            foreach (var (x, z, r) in new[] { (0.012f, 0.215f, 0.021f), (0.085f, 0.165f, 0.019f), (0.02f, -0.085f, 0.014f) })
                f.Cone(new Vector3(toes.x, 0.034f, toes.z), 0.033f, new Vector3(toes.x + side * x, 0.018f, toes.z + z), r, l + 3, 0.02f, l + 2);
            f.Cone(new Vector3(toes.x - side * 0.02f, 0.045f, toes.z + 0.01f), 0.022f, new Vector3(toes.x - side * 0.048f, 0.105f, toes.z + 0.07f), 0.018f, l + 3, 0.015f);
        }
        for (int arm = 0; arm < 2; arm++)
        {
            Vector3 shoulder = ShoulderOf(arm), elbow = ElbowOf(arm), wrist = WristOf(arm);
            int a = Wings + arm * 3;
            f.Cone(shoulder, 0.07f, elbow, 0.046f, a, 0.05f, Chest, a + 1);
            f.Cone(elbow, 0.044f, wrist, 0.027f, a + 1, 0.02f, a, a + 2);
            for (int k = 0; k < 3; k++)
                f.Cone(wrist, 0.022f, wrist + b.rest[a + 2].Way(new Vector3((k - 1f) * 0.028f, 0.01f, k == 0 ? 0.075f : 0.12f)), 0.01f, a + 2, 0.012f);
        }
        Vector3 P(float x, float y, float z) => b.rest[Head].Put(new Vector3(x, y, z));
        f.Egg(P(0f, 0.026f, 0.035f), new Vector3(0.058f, 0.072f, 0.105f), Head, 0.03f);
        f.Cone(P(0f, 0.02f, 0.1f), 0.047f, P(0f, 0.004f, 0.2f), 0.031f, Head, 0.03f);
        f.Cone(P(0f, -0.012f, 0.1f), 0.044f, P(0f, -0.014f, 0.2f), 0.029f, Head, 0.03f);
        f.Cone(P(0f, 0.004f, 0.19f), 0.0285f, P(0f, -0.01f, 0.285f), 0.0195f, Head, 0.02f);
        f.Egg(P(0f, -0.022f, 0.292f), new Vector3(0.0135f, 0.024f, 0.017f), Head, 0.01f);
        foreach (float side in new[] { -1f, 1f })
        {
            f.Egg(P(side * 0.041f, 0.063f, 0.108f), new Vector3(0.013f, 0.0085f, 0.05f), Head, 0.012f);
            f.Egg(P(side * 0.04f, -0.018f, 0.045f), new Vector3(0.022f, 0.034f, 0.05f), Head, 0.02f);
            f.Hollow(P(side * 0.068f, 0.036f, 0.112f), new Vector3(0.024f, 0.027f, 0.031f), 0.012f);
            f.Hollow(P(side * 0.034f, 0.006f, 0.185f), new Vector3(0.0105f, 0.013f, 0.028f), 0.01f);
            f.Hollow(P(side * 0.02f, 0.003f, 0.272f), new Vector3(0.006f, 0.0045f, 0.011f), 0.005f);
        }
        return f;
    }

    static BeastFlesh JawFlesh(BeastBones b)
    {
        var f = new BeastFlesh();
        Vector3 P(float x, float y, float z) => b.rest[Head].Put(new Vector3(x, y, z));
        f.Cone(P(0f, -0.045f, 0.0f), 0.034f, P(0f, -0.05f, 0.13f), 0.024f, Jaw, 0.02f, Head);
        f.Cone(P(0f, -0.05f, 0.13f), 0.024f, P(0f, -0.047f, 0.272f), 0.0125f, Jaw, 0.02f);
        return f;
    }

    static readonly Color Russet = new(0.15f, 0.062f, 0.022f), Umber = new(0.052f, 0.03f, 0.017f), Cream = new(0.5f, 0.37f, 0.22f), Slate = new(0.05f, 0.075f, 0.09f), Shank = new(0.24f, 0.17f, 0.06f), Horn = new(0.02f, 0.018f, 0.016f), Gold = new(0.62f, 0.26f, 0.015f), Flush = new(0.36f, 0.05f, 0.02f), White = new(0.62f, 0.56f, 0.45f);

    static BeastMesh.HidePainter Painted(BeastBones b) => (Vector3 at, Vector3 normal, out Color colour, out Vector4 mark) =>
    {
        var h = b.rest[Head].Own(at);
        bool neck = at.y > 1.2f && at.z > 0.55f, leg = at.y < 0.86f && at.z < 0.45f, arm = !leg && Mathf.Abs(at.x) > 0.165f && at.y < 1f && at.z > 0.3f;
        float bare = Mathf.Max(BeastPaint.S(0.075f, 0.12f, h.z) * BeastPaint.S(-0.2f, -0.1f, h.y), leg ? BeastPaint.S(0.4f, 0.33f, at.y) : 0f), above = Mathf.Clamp(normal.y + (leg ? 0.35f : 0f), -1f, 1f);
        float warm = BeastPaint.Noise(Coat, at * 6f), dark = BeastPaint.S(-0.5f, 0.45f, above + 0.4f * (warm - 0.5f) + (neck ? 0.12f - 1.1f * normal.z : 0f));
        colour = Color.Lerp(Cream, Color.Lerp(Russet, Umber, BeastPaint.S(0.35f, 0.8f, warm + 0.3f * above)), dark);
        if (neck) colour = Color.Lerp(colour, Umber * 0.7f, BeastPaint.S(0.2f, -0.6f, normal.z) * 0.8f);
        var face = Color.Lerp(Slate, Horn, BeastPaint.S(0.21f, 0.28f, h.z));
        face = Color.Lerp(face, Flush, BeastPaint.S(0.036f, 0.012f, (new Vector3(0f, h.y, h.z) - new Vector3(0f, 0.036f, 0.112f)).magnitude - 0.012f) * BeastPaint.S(0.02f, 0.04f, Mathf.Abs(h.x)));
        colour = Color.Lerp(colour, leg ? Color.Lerp(Shank, Horn, BeastPaint.S(0.11f, 0.02f, at.y) * 0.6f) : face, bare);
        float bars = at.z < -0.3f ? BeastPaint.Bars(at.z, 0.2f, 0.42f, Coat + 3, at, 0.3f) : BeastPaint.Bars(at.z + at.y * 0.3f + (leg ? at.y * 0.4f : 0f), 0.15f, 0.36f, Coat + 5, at, 0.9f) - 1.2f * BeastPaint.S(0.2f, -0.4f, above);
        if (neck) bars = BeastPaint.Bars(at.y + 0.4f * at.z, 0.1f, 0.26f, Coat + 9, at, 1f) - 0.3f;
        if (bare > 0.5f) bars = -1f;
        float flecks = BeastPaint.Flecks(Coat + 7, at, 0.07f, 0.27f) - (dark < 0.5f ? 0.3f : 0f) - (bare > 0.4f ? 1f : 0f);
        mark = new Vector4(bars, flecks, bare > 0.5f ? 0.55f : 0f, bare > 0.5f || arm && at.y < 0.84f ? BeastPaint.Skin : BeastPaint.Coat);
    };

    public static BeastMesh Make(LongNeckBody.Level level)
    {
        var b = Bones();
        var m = new BeastMesh();
        bool near = level == LongNeckBody.Level.Near, far = level == LongNeckBody.Level.Far;
        float cell = near ? 0.031f : far ? 0.055f : 0.036f, fine = near ? 0.0145f : far ? 0.028f : 0.018f;
        var flesh = Flesh(b, near ? 0.011f : far ? 0.03f : 0.019f);
        var paint = Painted(b);
        var cut = Vector3.Lerp(b.rest[Neck + 4].at, b.rest[Head].at, 0.5f);
        float Over(Vector3 p) => Vector3.Dot(p - cut, b.rest[Neck + 4].z);
        var all = Vector3.one * 10f;
        bool Foot(Vector3 p, float over) => p.y < 0.3f + over;
        m.Skin(flesh, Count, cell, 0.03f, p => (Over(p) < cell * 0.6f || p.z < 0.6f) && !Foot(p, -cell * 0.6f), paint, -all, all);
        m.Skin(flesh, Count, fine, 0.012f, p => Over(p) > -cell * 0.7f && p.z > 0.6f, paint, b.rest[Head].at - Vector3.one * 0.2f, b.rest[Head].at + Vector3.one * 0.45f);
        m.Skin(flesh, Count, near ? 0.016f : fine, 0.01f, p => Foot(p, cell * 0.6f), paint, new Vector3(-0.4f, -0.1f, -0.4f), new Vector3(0.4f, 0.36f, 0.5f));
        m.Skin(JawFlesh(b), Count, fine, 0.012f, _ => true, paint, -all, all);
        if (!far) Eyes(m, b, near);
        Hooks(m, b, near ? 6 : 3);
        Feathers(m, b, near ? 1 : far ? 3 : 2, paint);
        return m;
    }

    static void Eyes(BeastMesh m, BeastBones b, bool near)
    {
        foreach (float side in new[] { -1f, 1f })
        {
            var at = b.rest[Head].Put(new Vector3(side * 0.043f, 0.036f, 0.112f));
            int around = near ? 14 : 8, rings = near ? 7 : 4;
            var skin = new Vector4(-1f, -1f, 0.6f, BeastPaint.Skin);
            m.Ball(at, 0.0215f, b.rest[Head].Way(new Vector3(side, 0.05f, 0.18f).normalized), 1.9f, rings, around, Gold, new Vector4(0f, 0f, 0f, BeastPaint.Eye), Head);
            m.Ball(at, 0.0238f, b.rest[Head].Way(new Vector3(side * 0.3f, 1f, -0.05f).normalized), 1.2f, rings, around, Slate, skin, Lids);
            m.Ball(at, 0.0234f, b.rest[Head].Way(new Vector3(side * 0.3f, -1f, 0f).normalized), 1.05f, rings, around, Slate, skin, Head);
        }
    }

    static void Hooks(BeastMesh m, BeastBones b, int sides)
    {
        var mark = new Vector4(-1f, -1f, 0f, BeastPaint.Horn);
        for (int leg = 0; leg < 2; leg++)
        {
            float side = Side(leg);
            var toes = ToesOf(leg);
            int bone = Legs + leg * 4 + 3;
            foreach (var (x, z) in new[] { (0.012f, 0.215f), (0.085f, 0.165f) })
                m.Claw(new Vector3(toes.x + side * x, 0.02f, toes.z + z), new Vector3(toes.x + side * x * 1.15f, 0.004f, toes.z + z + 0.055f), Vector3.up * 0.012f, 0.013f, sides, Horn, mark, bone);
            m.Claw(new Vector3(toes.x - side * 0.048f, 0.105f, toes.z + 0.066f), new Vector3(toes.x - side * 0.056f, 0.045f, toes.z + 0.155f), new Vector3(0f, 0.035f, 0.022f), 0.0165f, sides, Horn, mark, bone);
        }
        for (int arm = 0; arm < 2; arm++)
        {
            var hand = b.rest[Wings + arm * 3 + 2];
            for (int k = 0; k < 3; k++)
            {
                var tip = new Vector3((k - 1f) * 0.028f, 0.01f, k == 0 ? 0.075f : 0.12f);
                m.Claw(hand.Put(tip), hand.Put(tip + new Vector3(0f, -0.035f, 0.032f)), hand.Way(new Vector3(0f, 0.006f, 0.014f)), 0.0095f, sides, Horn, mark, Wings + arm * 3 + 2);
            }
        }
    }

    static Color Under(BeastMesh.HidePainter paint, Vector3 at, Vector3 normal)
    {
        paint(at, normal, out var colour, out var mark);
        return mark.x > 0f ? Color.Lerp(colour, Umber * 0.4f, 0.8f) : colour * 1.15f;
    }

    static void Feathers(BeastMesh m, BeastBones b, int every, BeastMesh.HidePainter paint)
    {
        float U(int k, int salt) => Seeded.Unit(Coat, k, salt);
        float wider = every == 1 ? 1f : every * 0.8f;
        var vane = new Vector4(0f, 0f, 0f, BeastPaint.Vane);
        for (int arm = 0; arm < 2; arm++)
        {
            float side = Side(arm);
            Vector3 elbow = ElbowOf(arm), wrist = WristOf(arm);
            for (int k = 0; k < 15; k += every)
            {
                float t = k / 14f;
                var root = t < 0.75f ? Vector3.Lerp(elbow, wrist, t / 0.75f) : wrist + b.rest[Wings + arm * 3 + 2].z * ((t - 0.75f) * 0.32f);
                int bone = t < 0.75f ? Wings + arm * 3 + 1 : Wings + arm * 3 + 2;
                var way = new Vector3(side * (0.1f + 0.1f * t), -0.42f - 0.5f * t, -1f + 0.45f * t).normalized;
                float length = Mathf.Lerp(0.27f, 0.4f, Mathf.Sin(t * 2.4f)) * (0.94f + 0.12f * U(k, 1));
                var mark = vane;
                mark.x = U(k, 2) * 0.3f;
                m.Feather(root + new Vector3(side * (0.012f + 0.0015f * k), 0f, 0f), root + way * length, new Vector3(side, 0.25f, 0f).normalized, 0.036f * wider, Umber, Color.Lerp(Russet, Umber, 0.3f), mark, bone, bone);
                if (k % 2 == 0) m.Feather(root + new Vector3(side * 0.024f, 0.015f, 0f), root + way * (length * 0.45f) + new Vector3(side * 0.03f, 0f, 0f), new Vector3(side, 0.3f, 0f).normalized, 0.034f * wider, Russet, Russet * 1.2f, mark, bone, bone);
            }
        }
        for (int k = 0; k < 22; k += every)
        {
            float t = k / 21f, on = Mathf.Lerp(0.36f, 1.62f, t);
            int bone = Tail + Mathf.Min(TailBones - 1, (int)(on / TailBone));
            var root = new Vector3(0f, 1.085f + on * 0.03f, -0.34f - on);
            foreach (float side in new[] { -1f, 1f })
            {
                var way = new Vector3(side * Mathf.Lerp(0.85f, 0.32f, t), 0.02f, -1f).normalized;
                var mark = vane;
                mark.x = t * 2.2f;
                m.Feather(root, root + way * Mathf.Lerp(0.16f, 0.42f, Mathf.Sqrt(t)), Vector3.up, Mathf.Lerp(0.024f, 0.044f, t) * wider, Umber, t > 0.75f ? White : Russet, mark, bone, Mathf.Min(Tail + TailBones - 1, bone + 1));
            }
        }
        for (int k = 0; k < 9; k += every)
        {
            float t = k / 8f;
            var root = b.rest[Head].Put(new Vector3((U(k, 5) - 0.5f) * 0.03f, 0.085f - 0.015f * t, 0.07f - 0.11f * t));
            m.Feather(root, root + b.rest[Head].Way(new Vector3((U(k, 6) - 0.5f) * 0.5f, 0.42f - 0.2f * t, -1f).normalized) * (0.1f + 0.05f * t), b.rest[Head].Way(Vector3.up), 0.011f * wider, Umber, k % 3 == 1 ? White : Flush, new Vector4(1f, 0f, 0f, BeastPaint.Vane), Head, Head);
        }
        if (every > 1) return;
        for (int k = 0; k < 420; k++)
        {
            float t = U(k, 11), round = (U(k, 12) - 0.5f) * 2f;
            int part = k % 3;
            Vector3 root, out_;
            int bone;
            if (part == 0)
            {
                int n = Mathf.Min(NeckBones - 1, (int)(t * NeckBones));
                var f = b.rest[Neck + n];
                out_ = f.Way(new Vector3(Mathf.Sin(round * 2.6f), Mathf.Cos(round * 2.6f), 0f));
                root = f.at + f.z * (t * NeckBones - n) * NeckBone + out_ * (neckThick[n] * 0.95f);
                bone = Neck + n;
            }
            else if (part == 1)
            {
                int leg = k % 2;
                Vector3 hip = HipOf(leg), knee = KneeOf(leg);
                out_ = new Vector3(Side(leg), 0f, -round * 0.8f).normalized;
                root = Vector3.Lerp(hip, knee, 0.15f + 0.7f * t) + out_ * 0.092f + new Vector3(0f, 0f, -0.03f);
                bone = Legs + leg * 4;
            }
            else
            {
                out_ = new Vector3(Mathf.Sin(round * 1.9f), Mathf.Cos(round * 1.9f), 0f);
                root = new Vector3(out_.x * 0.155f, 1.045f + out_.y * 0.19f, Mathf.Lerp(-0.25f, 0.5f, t));
                bone = t < 0.45f ? Pelvis : Chest;
            }
            var way = (new Vector3(0f, -0.32f - 0.2f * U(k, 13), -1f) + out_ * (0.16f - Vector3.Dot(new Vector3(0f, -0.42f, -1f), out_))).normalized;
            if (part == 0) way = (-b.rest[bone].z + out_ * 0.16f + new Vector3((U(k, 13) - 0.5f) * 0.4f, 0f, 0f)).normalized;
            m.Feather(root, root + way * Mathf.Lerp(0.05f, 0.085f, U(k, 14)), out_, 0.019f, Under(paint, root, out_), Under(paint, root + way * 0.05f, out_), new Vector4(-1f, -1f, 0f, BeastPaint.Coat), bone, bone);
        }
    }
}
