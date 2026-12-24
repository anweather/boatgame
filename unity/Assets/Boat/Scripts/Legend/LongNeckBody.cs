using System.Collections.Generic;
using UnityEngine;

// A long-neck's body from numbers (K44): 40 m from its nose to the end of its tail, its shoulders higher than its hips, a chest as deep as a house's storey on four pillars of legs, a neck that rises out of the chest rather than being set on it, a small blunt head with a high brow. Made at rest, walking height, with its bones; a calf is the same animal younger: a third as long, its head and feet too big for it, its neck short. The drawing's three distances are three makings of it.
public static class LongNeckBody
{
    public const int Pelvis = 0, Belly = 1, Chest = 2, Neck = 3, NeckBones = 12, Head = 15, Jaw = 16, Lids = 17, Tail = 18, TailBones = 10, Legs = 28, Count = 40;
    public const float HighestHead = 26f, BoneLong = 1.6f, FootTall = 0.95f, LiesDown = 3.2f, CalfSize = 0.34f, HeadLong = 2.1f;
    public const int Hide = 5711;

    public enum Level
    {
        Near,
        Middle,
        Far,
    }

    static readonly float[] neckRise = { 24f, 32f, 40f, 46f, 50f, 52f, 52f, 50f, 46f, 40f, 32f, 22f };
    static readonly float[] tailRise = { -16f, -18f, -16f, -12f, -8f, -4f, 0f, 4f, 7f, 9f };
    static readonly float[] neckThick = { 1.62f, 1.3f, 1.08f, 0.93f, 0.82f, 0.74f, 0.67f, 0.61f, 0.56f, 0.52f, 0.48f, 0.45f, 0.44f };
    static readonly float[] tailThick = { 1.32f, 1.05f, 0.84f, 0.66f, 0.51f, 0.38f, 0.28f, 0.2f, 0.14f, 0.1f, 0.06f };

    public static float NeckBone(bool calf) => BoneLong * (calf ? 0.62f : 1f);

    public static float TailRound(int k) => tailThick[k];

    public static float TailBone(bool calf) => 1.42f * (calf ? 0.78f : 1f);

    public static Vector3 HipOf(int leg) => new((leg % 2 == 0 ? -1f : 1f) * (leg < 2 ? 1.3f : 1.45f), leg < 2 ? 7f : 7.3f, leg < 2 ? -4f : 4.4f);

    public static Vector3 KneeOf(int leg) => new((leg % 2 == 0 ? -1f : 1f) * (leg < 2 ? 1.62f : 1.75f), leg < 2 ? 3.8f : 4.05f, leg < 2 ? -3.2f : 3.75f);

    public static Vector3 AnkleOf(int leg) => new((leg % 2 == 0 ? -1f : 1f) * 1.7f, FootTall, leg < 2 ? -4.05f : 4.7f);

    public static BeastBones Bones(bool calf = false)
    {
        var b = new BeastBones(Count);
        b.rest[Pelvis] = BeastBones.Bone.Of(new Vector3(0f, 7.1f, -4f), Vector3.forward, Vector3.up);
        b.rest[Belly] = BeastBones.Bone.Of(new Vector3(0f, 7f, 0.4f), Vector3.forward, Vector3.up);
        b.rest[Chest] = BeastBones.Bone.Of(new Vector3(0f, 7.8f, 4.4f), Vector3.forward, Vector3.up);
        var at = new Vector3(0f, 8.5f, 5.9f);
        for (int k = 0; k < NeckBones; k++)
        {
            float a = neckRise[k] * (calf ? 0.9f : 1f) * Mathf.Deg2Rad;
            var way = new Vector3(0f, Mathf.Sin(a), Mathf.Cos(a));
            b.rest[Neck + k] = BeastBones.Bone.Of(at, way, Vector3.up);
            at += way * NeckBone(calf);
        }
        b.rest[Head] = BeastBones.Bone.Of(at, new Vector3(0f, -0.12f, 1f), Vector3.up);
        b.rest[Jaw] = BeastBones.Bone.Of(b.rest[Head].Put(new Vector3(0f, -0.26f, 0.16f)), b.rest[Head].z, Vector3.up);
        b.rest[Lids] = BeastBones.Bone.Of(b.rest[Head].Put(new Vector3(0f, 0.2f, 0.62f)), b.rest[Head].z, Vector3.up);
        at = new Vector3(0f, 7.2f, -5.6f);
        for (int k = 0; k < TailBones; k++)
        {
            float a = tailRise[k] * Mathf.Deg2Rad;
            var way = new Vector3(0f, Mathf.Sin(a), -Mathf.Cos(a));
            b.rest[Tail + k] = BeastBones.Bone.Of(at, way, Vector3.up);
            at += way * TailBone(calf);
        }
        for (int leg = 0; leg < 4; leg++)
        {
            Vector3 hip = HipOf(leg), knee = KneeOf(leg), ankle = AnkleOf(leg);
            var bend = leg < 2 ? Vector3.forward : Vector3.back;
            b.rest[Legs + leg * 3] = BeastBones.Bone.Of(hip, knee - hip, bend);
            b.rest[Legs + leg * 3 + 1] = BeastBones.Bone.Of(knee, ankle - knee, bend);
            b.rest[Legs + leg * 3 + 2] = BeastBones.Bone.Of(new Vector3(ankle.x, 0f, ankle.z), Vector3.forward, Vector3.up);
            b.lowerLong[Legs + leg * 3 + 1] = (ankle - knee).magnitude;
        }
        return b;
    }

    static BeastFlesh Flesh(BeastBones b, float thinnest, bool calf)
    {
        var f = new BeastFlesh { thinnest = thinnest };
        float lean = calf ? 0.9f : 1f;
        f.Egg(new Vector3(0f, 6.55f, 0.9f), new Vector3(2.6f * lean, 2.85f * lean, 4.4f), Belly, 1f);
        f.Egg(new Vector3(0f, 5.55f, 0.2f), new Vector3(2.25f * lean, 2.2f * lean, 3.5f), Belly, 1.2f);
        f.Egg(new Vector3(0f, 7f, -3.7f), new Vector3(1.75f, 2.05f, 2.5f), Pelvis, 1.3f);
        f.Egg(new Vector3(0f, 7.4f, 3.9f), new Vector3(1.95f, 2.45f, 2.5f), Chest, 1.3f);
        f.Egg(new Vector3(0f, 5.9f, 4.7f), new Vector3(1.25f, 1.3f, 1.6f), Chest, 1.1f);
        f.Cone(new Vector3(0f, 8.7f, -4.4f), 0.55f, new Vector3(0f, 8.95f, 0.2f), 0.62f, Belly, 1f, Pelvis, Chest);
        f.Cone(new Vector3(0f, 8.95f, 0.2f), 0.62f, new Vector3(0f, 9.35f, 4.6f), 0.7f, Chest, 1f, Belly, Neck);
        f.Cone(new Vector3(0f, 8.1f, 3.6f), 2f, b.rest[Neck].at + new Vector3(0f, 0.15f, 0.4f), 1.62f, Chest, 1.4f, -1, Neck);
        for (int k = 0; k < NeckBones; k++)
        {
            var on = k + 1 < NeckBones ? b.rest[Neck + k + 1].at : b.rest[Head].at;
            f.Cone(b.rest[Neck + k].at, neckThick[k] * lean, on, neckThick[k + 1] * lean, Neck + k, 0.5f, k > 0 ? Neck + k - 1 : Chest, k + 1 < NeckBones ? Neck + k + 1 : Head);
            float sag = Mathf.Lerp(0.55f, 0.16f, k / 11f) * neckThick[k];
            f.Cone(b.rest[Neck + k].at - b.rest[Neck + k].y * sag, neckThick[k] * 0.8f * lean, on - b.rest[Neck + k].y * sag * 0.9f, neckThick[k + 1] * 0.78f * lean, Neck + k, 0.4f, k > 0 ? Neck + k - 1 : Chest, k + 1 < NeckBones ? Neck + k + 1 : Head);
        }
        f.Cone(new Vector3(0f, 7.2f, -4f), 1.55f, b.rest[Tail].at, tailThick[0], Pelvis, 1.2f, -1, Tail);
        for (int k = 0; k < TailBones; k++)
        {
            var on = b.rest[Tail + k].at + b.rest[Tail + k].z * TailBone(calf);
            f.Cone(b.rest[Tail + k].at, tailThick[k], on, tailThick[k + 1], Tail + k, 0.5f, k > 0 ? Tail + k - 1 : Pelvis, k + 1 < TailBones ? Tail + k + 1 : -1);
        }
        float stout = calf ? 1.16f : 1f;
        for (int leg = 0; leg < 4; leg++)
        {
            float side = leg % 2 == 0 ? -1f : 1f;
            Vector3 hip = HipOf(leg), knee = KneeOf(leg), ankle = AnkleOf(leg);
            int up = Legs + leg * 3, low = up + 1, foot = up + 2;
            bool hind = leg < 2;
            if (hind)
            {
                f.Egg(hip + new Vector3(side * 0.05f, -0.5f, 0.15f), new Vector3(1.05f, 1.95f, 1.6f), up, 1.2f);
                f.Cone(hip + new Vector3(0f, -0.9f, -0.35f), 1.05f, knee + new Vector3(0f, 0.2f, 0f), 0.9f * stout, up, 0.9f, Pelvis, low);
                f.Cone(new Vector3(side * 0.7f, 6.7f, -5.4f), 0.7f, knee + new Vector3(0f, 0.5f, -0.35f), 0.42f, up, 0.9f, Pelvis);
            }
            else
            {
                f.Egg(hip + new Vector3(side * 0.05f, 0.1f, -0.15f), new Vector3(0.85f, 1.8f, 1.35f), up, 1.2f);
                f.Cone(hip + new Vector3(0f, -0.8f, 0f), 0.92f, knee + new Vector3(0f, 0.15f, 0f), 0.8f * stout, up, 0.9f, Chest, low);
                f.Cone(hip + new Vector3(0f, -0.3f, -1f), 0.6f, knee + new Vector3(0f, 0.35f, -0.25f), 0.42f, up, 0.8f, Chest);
            }
            f.Egg(knee, new Vector3(0.82f, 0.86f, hind ? 0.92f : 0.84f) * stout, low, 0.45f);
            f.Cone(knee, 0.76f * stout, ankle + new Vector3(0f, 0.25f, 0f), (hind ? 0.62f : 0.57f) * stout, low, 0.5f, up, foot);
            f.Cone(ankle + new Vector3(0f, 0.15f, 0f), 0.6f * stout, new Vector3(ankle.x, 0.42f, ankle.z + 0.06f), (hind ? 0.76f : 0.68f) * stout, foot, 0.4f, low);
            f.Egg(new Vector3(ankle.x, 0.2f, ankle.z + 0.08f), new Vector3(0.88f, 0.4f, hind ? 1.02f : 0.86f) * stout, foot, 0.35f);
        }
        var h = b.rest[Head];
        float big = calf ? 1.35f : 1.12f;
        Vector3 P(float x, float y, float z) => h.Put(new Vector3(x, y, z) * big);
        f.Cone(P(0f, 0.02f, -0.15f), 0.42f * big, P(0f, 0.05f, 0.42f), 0.4f * big, Head, 0.3f, Neck + NeckBones - 1);
        f.Egg(P(0f, 0.2f, 0.42f), new Vector3(0.36f, 0.34f, 0.46f) * big, Head, 0.2f);
        f.Egg(P(0f, 0.34f, 0.72f), new Vector3(0.2f, 0.2f, 0.42f) * big, Head, 0.22f);
        f.Cone(P(0f, 0.0f, 0.75f), 0.27f * big, P(0f, -0.07f, 1.42f), 0.235f * big, Head, 0.2f);
        f.Egg(P(0f, -0.08f, 1.45f), new Vector3(0.34f, 0.18f, 0.24f) * big, Head, 0.14f);
        foreach (float side in new[] { -1f, 1f })
        {
            f.Egg(P(side * 0.27f, 0.3f, 0.6f), new Vector3(0.12f, 0.09f, 0.22f) * big, Head, 0.1f);
            f.Egg(P(side * 0.27f, -0.16f, 0.25f), new Vector3(0.14f, 0.26f, 0.26f) * big, Head, 0.16f);
            f.Hollow(P(side * 0.42f, 0.185f, 0.62f), new Vector3(0.12f, 0.13f, 0.15f) * big, 0.07f);
            f.Hollow(P(side * 0.17f, 0.5f, 0.98f), new Vector3(0.05f, 0.06f, 0.1f) * big, 0.05f);
        }
        return f;
    }

    static BeastFlesh JawFlesh(BeastBones b, bool calf)
    {
        var f = new BeastFlesh();
        var h = b.rest[Head];
        float big = calf ? 1.35f : 1.12f;
        Vector3 P(float x, float y, float z) => h.Put(new Vector3(x, y, z) * big);
        f.Cone(P(0f, -0.24f, 0.05f), 0.22f * big, P(0f, -0.28f, 0.7f), 0.2f * big, Jaw, 0.2f, Head);
        f.Cone(P(0f, -0.28f, 0.7f), 0.2f * big, P(0f, -0.29f, 1.36f), 0.14f * big, Jaw, 0.15f);
        f.Egg(P(0f, -0.285f, 1.4f), new Vector3(0.29f, 0.11f, 0.2f) * big, Jaw, 0.1f);
        return f;
    }

    static readonly Color Ground = new(0.115f, 0.088f, 0.056f), Moss = new(0.082f, 0.088f, 0.044f), Buff = new(0.36f, 0.27f, 0.165f), Horn = new(0.2f, 0.165f, 0.12f), EyeAmber = new(0.32f, 0.13f, 0.02f);

    static float OffALeg(Vector3 at)
    {
        float best = 1e9f;
        for (int leg = 0; leg < 4; leg++)
        {
            Vector3 a = HipOf(leg), b = KneeOf(leg), c = AnkleOf(leg);
            c.y = 0f;
            foreach (var (from, to) in new[] { (a, b), (b, c) })
            {
                var ab = to - from;
                best = Mathf.Min(best, (from + ab * Mathf.Clamp01(Vector3.Dot(at - from, ab) / ab.sqrMagnitude) - at).magnitude);
            }
        }
        return best;
    }

    static BeastMesh.HidePainter Painted(BeastBones b, bool calf)
    {
        var line = new List<Vector3>();
        for (int k = TailBones - 1; k >= 0; k--) line.Add(b.rest[Tail + k].at);
        line.Add(b.rest[Belly].at);
        for (int k = 0; k < NeckBones; k++) line.Add(b.rest[Neck + k].at);
        line.Add(b.rest[Head].at);
        line.Add(b.rest[Head].Put(new Vector3(0f, 0f, 1.6f)));
        float neckFrom = 0f, sum = 0f;
        for (int k = 1; k < line.Count; k++)
        {
            sum += (line[k] - line[k - 1]).magnitude;
            if (k == TailBones + 1) neckFrom = sum;
        }
        return (Vector3 at, Vector3 normal, out Color colour, out Vector4 mark) =>
        {
            float best = 1e9f, along = 0f, gone = 0f;
            var up = Vector3.up;
            for (int k = 1; k < line.Count; k++)
            {
                var ab = line[k] - line[k - 1];
                float l = ab.magnitude, t = Mathf.Clamp01(Vector3.Dot(at - line[k - 1], ab) / (l * l)), d = (at - line[k - 1] - ab * t).magnitude;
                if (d < best)
                {
                    best = d;
                    along = gone + l * t;
                    var way = ab / l;
                    up = (Vector3.up - way * way.y).normalized;
                }
                gone += l;
            }
            bool leg = at.y < 4.8f && OffALeg(at) < 1.12f;
            float above = leg ? 0.35f + 0.3f * BeastPaint.S(1f, 4.6f, at.y) + 0.22f * normal.x * Mathf.Sign(at.x) : Vector3.Dot(normal, up);
            float mossy = BeastPaint.Noise(Hide + 1, at * 0.7f), dark = BeastPaint.S(-0.55f, 0.35f, above + 0.35f * (mossy - 0.5f));
            colour = Color.Lerp(Buff, Color.Lerp(Ground, Moss, BeastPaint.S(0.35f, 0.75f, mossy + 0.35f * above)), dark);
            float down = leg ? BeastPaint.S(2.6f, 0.4f, at.y) : 0f, neck = along - neckFrom, nose = BeastPaint.S(sum - 1.2f, sum, along);
            colour = Color.Lerp(colour, Ground * 0.62f, Mathf.Max(down * 0.75f, nose * 0.55f));
            float wander = BeastPaint.Noise(Hide + 21, at * 0.35f);
            float bars = leg ? BeastPaint.Bars(at.y, 1.1f, 0.24f, Hide + 7, at, 1.6f) - 0.25f - Mathf.Max(0f, at.y - 3f)
                : neck > 0f ? BeastPaint.Bars(neck, 2.7f, 0.3f, Hide + 9, at, 1.5f) - 0.7f * BeastPaint.S(0f, -0.8f, above)
                : BeastPaint.Bars(along + at.y * 0.4f, 3.1f, 0.24f, Hide + 11, at, 2f) - 1.6f * BeastPaint.S(0.75f, -0.2f, above) + 0.5f * (wander - 0.5f);
            float flecks = calf ? BeastPaint.Flecks(Hide + 13, new Vector3(at.x, at.y * 1.7f, at.z * 0.6f), 0.9f, 0.44f) : BeastPaint.Flecks(Hide + 15, at, 0.62f, 0.34f) - 0.5f * BeastPaint.S(0.35f, -0.45f, above);
            if (leg) flecks -= 0.2f;
            float fold = 0.35f;
            for (int k = 0; k < 4; k++)
            {
                fold = Mathf.Max(fold, 1f - (at - KneeOf(k)).magnitude / 1.3f);
                fold = Mathf.Max(fold, 0.9f - (at - AnkleOf(k)).magnitude / 0.9f);
                fold = Mathf.Max(fold, 1.1f - (at - HipOf(k) - new Vector3(0f, -1.4f, 0f)).magnitude / 2.6f);
            }
            if (neck > 0f) fold = Mathf.Max(fold, 0.45f + 0.55f * BeastPaint.S(0.1f, -0.7f, above));
            mark = new Vector4(bars, flecks, Mathf.Clamp01(fold), BeastPaint.Skin);
        };
    }

    public static BeastMesh Make(Level level, bool calf = false)
    {
        var b = Bones(calf);
        var m = new BeastMesh();
        float cell = level == Level.Near ? 0.27f : level == Level.Middle ? 0.4f : 0.62f, fine = level == Level.Near ? 0.09f : level == Level.Middle ? 0.16f : 0.3f;
        if (calf) (cell, fine) = (cell * 1.45f, fine * 1.35f);
        var flesh = Flesh(b, level == Level.Near ? 0.12f : level == Level.Middle ? 0.21f : 0.34f, calf);
        var paint = Painted(b, calf);
        var h = b.rest[Neck + NeckBones - 1];
        var cut = Vector3.Lerp(h.at, b.rest[Head].at, 0.45f);
        float Over(Vector3 p) => Vector3.Dot(p - cut, h.z);
        bool Face(Vector3 p) => (p - b.rest[Head].at).magnitude < 4f;
        var all = Vector3.one * 100f;
        m.Skin(flesh, Count, cell, 0.32f, p => !Face(p) || Over(p) < cell * 0.6f, paint, -all, all);
        var lowest = b.rest[Head].at - Vector3.one * 2.4f;
        m.Skin(flesh, Count, fine, 0.12f, p => Over(p) > -cell * 0.8f && p.z > 6f, paint, lowest, b.rest[Head].at + Vector3.one * 2.9f);
        m.Skin(JawFlesh(b, calf), Count, fine, 0.12f, _ => true, paint, -all, all);
        float big = calf ? 1.35f : 1.12f;
        if (level != Level.Far)
            foreach (float side in new[] { -1f, 1f })
            {
                var at = b.rest[Head].Put(new Vector3(side * 0.285f, 0.185f, 0.62f) * big);
                int around = level == Level.Near ? 14 : 8, rings = level == Level.Near ? 7 : 4;
                var out_ = b.rest[Head].Way(new Vector3(side, 0.05f, 0.18f).normalized);
                m.Ball(at, 0.105f * big, out_, 1.9f, rings, around, EyeAmber, new Vector4(0f, 0f, 0f, BeastPaint.Eye), Head);
                m.Ball(at, 0.116f * big, b.rest[Head].Way(new Vector3(side * 0.28f, 1f, -0.05f).normalized), 1.25f, rings, around, Ground * 0.8f, new Vector4(-1f, -1f, 1f, BeastPaint.Skin), Lids);
                m.Ball(at, 0.113f * big, b.rest[Head].Way(new Vector3(side * 0.28f, -1f, 0f).normalized), 1.12f, rings, around, Ground, new Vector4(-1f, -1f, 1f, BeastPaint.Skin), Head);
            }
        Nails(m, level, calf);
        return m;
    }

    static void Nails(BeastMesh m, Level level, bool calf)
    {
        if (level == Level.Far) return;
        int sides = level == Level.Near ? 7 : 4;
        float stout = calf ? 1.16f : 1f;
        var mark = new Vector4(-1f, -1f, 0f, BeastPaint.Horn);
        for (int leg = 0; leg < 4; leg++)
        {
            float side = leg % 2 == 0 ? -1f : 1f;
            var foot = new Vector3(AnkleOf(leg).x, 0f, AnkleOf(leg).z);
            if (leg < 2)
                for (int k = 0; k < 3; k++)
                {
                    float x = (-side * 0.42f + side * k * 0.4f) * stout, z = (0.92f - 0.12f * k) * stout;
                    m.Claw(foot + new Vector3(x, 0.24f, z - 0.22f), foot + new Vector3(x + side * 0.12f, 0.05f, z + 0.34f - 0.06f * k), Vector3.up * 0.06f, 0.17f * stout, sides, Horn, mark, Legs + leg * 3 + 2);
                }
            else m.Claw(foot + new Vector3(-side * 0.55f, 0.3f, 0.2f) * stout, foot + new Vector3(-side * 0.72f, 0.08f, 0.62f) * stout, Vector3.up * 0.05f, 0.15f, sides, Horn, mark, Legs + leg * 3 + 2);
        }
        for (int k = 0; k < 26 && level == Level.Near; k++)
        {
            var bones = k < 12 ? Neck + k : Tail + (k - 12) * TailBones / 14;
            var on = Bones(calf).rest[bones];
            float thick = k < 12 ? neckThick[k] : tailThick[(k - 12) * TailBones / 14], tall = Mathf.Min(0.26f, thick * 0.6f) * (calf ? 0.6f : 1f);
            float part = k < 12 ? 0.4f : (k - 12) * TailBones % 14 / 14f;
            var root = on.Put(new Vector3(0f, thick * 0.92f, NeckBone(calf) * part));
            m.Claw(root, root + on.y * tall - on.z * (k < 12 ? 0.14f : -0.14f), Vector3.zero, Mathf.Min(0.09f, thick * 0.2f), 5, Horn * 0.7f, mark, bones);
        }
    }
}
