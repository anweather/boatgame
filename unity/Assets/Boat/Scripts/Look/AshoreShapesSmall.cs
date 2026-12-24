using UnityEngine;

// The rest of the animals ashore (#246): the fruit bat hung by its feet in its own wings or rowing through the dusk, the frog and its throat, the seal along the stones or upright in the water, and the firefly, a point that shines.
public static partial class AshoreShapes
{
    static void Bat(AshoreBody b, in AshorePose p, bool fine)
    {
        Color fur = C(0.1f, 0.055f, 0.028f), nape = Color.Lerp(C(0.36f, 0.17f, 0.05f), C(0.26f, 0.14f, 0.06f), p.tint), skin = C(0.045f, 0.03f, 0.026f), thin = C(0.09f, 0.05f, 0.038f);
        var root = b.frame;
        if (p.wings < 0.5f)
        {
            float swing = 0.09f * Mathf.Sin(p.beat * 0.9f), stretch = p.own;
            b.frame = root.At(V(0f, 0f, 0f), 0f, -Mathf.PI * 0.5f + swing);
            b.rings[0] = new AshoreBody.Ring(0f, 0f, 0.02f, 0.012f, 0.012f, skin, skin);
            b.rings[1] = new AshoreBody.Ring(0f, 0f, 0.07f, 0.042f + 0.05f * stretch, 0.036f, skin, thin);
            b.rings[2] = new AshoreBody.Ring(0f, 0f, 0.16f, 0.058f + 0.09f * stretch, 0.05f, skin, thin);
            b.rings[3] = new AshoreBody.Ring(0f, 0f, 0.225f, 0.044f + 0.04f * stretch, 0.042f, thin, nape);
            b.rings[4] = new AshoreBody.Ring(0f, 0f, 0.25f, 0.026f, 0.028f, nape, nape);
            b.Tube(5, fine ? 7 : 5);
            b.frame = b.frame.At(V(0f, 0f, 0.262f), p.look, 0.7f);
            FoxHead(b, nape, fur, fine);
            return;
        }
        float flap = Mathf.Clamp01(p.go), a = 0.06f + flap * 0.75f * Mathf.Sin(p.beat), c = a - 0.08f + flap * 0.6f * Mathf.Sin(p.beat - 1.1f), fold = flap * 0.28f * Mathf.Max(0f, -Mathf.Cos(p.beat));
        b.frame = root.At(V(0f, -0.05f * flap * Mathf.Sin(p.beat), 0f), 0f, p.climb + 0.08f, p.roll);
        var trunk = b.frame;
        b.rings[0] = new AshoreBody.Ring(0f, 0f, -0.12f, 0.018f, 0.018f, fur, fur);
        b.rings[1] = new AshoreBody.Ring(0f, 0f, -0.04f, 0.042f, 0.042f, fur, fur);
        b.rings[2] = new AshoreBody.Ring(0f, 0.004f, 0.05f, 0.05f, 0.05f, nape, fur);
        b.rings[3] = new AshoreBody.Ring(0f, 0.012f, 0.1f, 0.03f, 0.032f, nape, nape);
        b.Tube(4, fine ? 7 : 5);
        for (int s = -1; s <= 1; s += 2)
        {
            Vector3 On(float along, float out_, float z) => V(s * (0.035f + Mathf.Cos(a) * along + Mathf.Cos(c) * out_), 0.02f + Mathf.Sin(a) * along + Mathf.Sin(c) * out_, z);
            float o = 0.33f * (1f - fold);
            Vector3 shoulder = On(0f, 0f, 0.055f), wrist = On(0.2f, 0f, 0.125f), tip = On(0.2f, o, 0.045f), second = On(0.2f, o * 0.62f, -0.125f), third = On(0.2f, o * 0.05f, -0.165f), ankle = On(0.02f, 0f, -0.15f);
            var in1 = Vector3.Lerp(On(0.2f, o * 0.8f, -0.02f), wrist, 0.12f);
            var in2 = Vector3.Lerp(Vector3.Lerp(second, third, 0.5f), wrist, 0.24f);
            var in3 = Vector3.Lerp(Vector3.Lerp(third, ankle, 0.5f), shoulder, 0.24f);
            b.Kite(wrist, tip, in1, second, skin, thin);
            b.Kite(wrist, second, in2, third, skin, thin);
            b.Kite(wrist, third, in3, shoulder, skin, thin);
            b.Face(shoulder, in3, ankle, skin, thin, thin);
            if (!fine) continue;
            b.Limb(shoulder, Vector3.Lerp(shoulder, wrist, 0.5f), wrist, 0.011f, 0.008f, 0.007f, 3, fur, skin);
            b.Limb(wrist, Vector3.Lerp(wrist, tip, 0.5f), tip, 0.006f, 0.004f, 0.002f, 3, skin, skin);
        }
        b.frame = trunk.At(V(0f, 0.02f, 0.125f), p.look, -0.1f);
        FoxHead(b, nape, fur, fine);
    }

    static void FoxHead(AshoreBody b, Color nape, Color fur, bool fine)
    {
        b.rings[0] = new AshoreBody.Ring(0f, 0f, -0.018f, 0.02f, 0.02f, nape, nape);
        b.rings[1] = new AshoreBody.Ring(0f, 0.004f, 0.012f, 0.026f, 0.026f, fur, nape);
        b.rings[2] = new AshoreBody.Ring(0f, -0.004f, 0.04f, 0.013f, 0.013f, fur, fur);
        b.rings[3] = new AshoreBody.Ring(0f, -0.006f, 0.058f, 0.007f, 0.007f, Dark, Dark);
        b.Tube(4, fine ? 6 : 4);
        for (int s = -1; s <= 1; s += 2)
        {
            Ear(b, V(s * 0.016f, 0.02f, 0f), V(s * 0.4f, 1f, -0.1f).normalized, 0.034f, 0.02f, Dark, Dark);
            if (fine) b.Bead(V(s * 0.019f, 0.01f, 0.024f), 0.006f, C(0.25f, 0.1f, 0.02f));
        }
    }

    static void Frog(AshoreBody b, in AshorePose p, bool fine)
    {
        Color back = Color.Lerp(C(0.08f, 0.2f, 0.025f), C(0.16f, 0.13f, 0.045f), p.tint), belly = C(0.5f, 0.52f, 0.32f), throat = C(0.55f, 0.5f, 0.2f);
        float hop = Mathf.Repeat(p.stride, 1f), go = Mathf.Clamp01(p.go), air = 4f * hop * (1f - hop) * go;
        var root = b.frame;
        b.frame = root.At(V(0f, 0.021f + air * 0.13f, 0f), 0f, Mathf.Lerp(0.5f, 0.5f * Mathf.Cos(hop * Mathf.PI), go));
        b.rings[0] = new AshoreBody.Ring(0f, -0.006f, -0.036f, 0.011f, 0.007f, back, belly);
        b.rings[1] = new AshoreBody.Ring(0f, 0f, -0.012f, 0.025f, 0.018f, back, belly);
        b.rings[2] = new AshoreBody.Ring(0f, 0.002f, 0.016f, 0.025f, 0.018f, back, belly);
        b.rings[3] = new AshoreBody.Ring(0f, 0.001f, 0.038f, 0.013f, 0.008f, back, belly);
        b.Tube(4, fine ? 8 : 5);
        float full = p.own;
        if (full > 0.05f)
        {
            b.rings[0] = new AshoreBody.Ring(0f, -0.008f, 0.008f, 0.012f * full, 0.01f * full, throat, throat);
            b.rings[1] = new AshoreBody.Ring(0f, -0.012f * full, 0.03f, 0.025f * full, 0.022f * full, throat, throat * 1.2f);
            b.rings[2] = new AshoreBody.Ring(0f, -0.008f, 0.05f, 0.01f * full, 0.01f * full, throat, throat);
            b.Tube(3, fine ? 7 : 5);
        }
        for (int s = -1; s <= 1; s += 2)
        {
            b.Bead(V(s * 0.0145f, 0.018f, 0.021f), 0.0078f, C(0.3f, 0.2f, 0.03f));
            float kick = air;
            var hip = V(s * 0.016f, -0.002f, -0.026f);
            var knee = Vector3.Lerp(V(s * 0.041f, 0.006f, 0.008f), V(s * 0.03f, -0.004f, -0.055f), kick);
            var heel = Vector3.Lerp(V(s * 0.036f, -0.018f, -0.03f), V(s * 0.022f, -0.006f, -0.09f), kick);
            var toe = Vector3.Lerp(V(s * 0.052f, -0.022f, 0.006f), V(s * 0.026f, -0.012f, -0.125f), kick);
            b.Limb(hip, knee, heel, 0.011f, 0.008f, 0.0045f, fine ? 4 : 3, back, back);
            b.Face(heel, toe - V(0f, 0f, 0.008f), toe + V(s * 0.004f, 0f, 0.008f), back, belly, belly);
            var hand = V(s * 0.03f, -0.026f + 0.012f * kick, 0.034f);
            b.Limb(V(s * 0.019f, -0.004f, 0.018f), V(s * 0.033f, -0.008f, 0.016f), hand, 0.006f, 0.0045f, 0.003f, 3, back, belly);
        }
    }

    static void Seal(AshoreBody b, in AshorePose p, bool fine)
    {
        Color back = Color.Lerp(C(0.12f, 0.125f, 0.13f), C(0.2f, 0.17f, 0.13f), p.tint), belly = C(0.42f, 0.4f, 0.35f), wet = back * 0.55f;
        float go = Mathf.Clamp01(p.go), wave = p.stride * Mathf.PI * 2f, lie = 1f - go, raise = Mathf.Clamp01(-p.bow), upright = p.own, curl = p.rest;
        var root = b.frame;
        if (upright > 0f) b.frame = root.At(V(0f, -0.5f * upright, 0f), 0f, 1.35f * upright);
        Color top = Color.Lerp(back, wet, Mathf.Max(upright, 0f));
        float roll = p.roll * lie;
        var trunk = b.frame = b.frame.At(V(0f, 0f, 0f), 0f, 0f, roll);
        float High(float z) => 0.05f * go * (1f + Mathf.Sin(wave + z * 3.2f)) + 0.24f * raise * Mathf.Clamp01((z - 0.35f) / 0.6f) + 0.2f * lie * curl * Mathf.Clamp01((-z - 0.5f) / 0.5f) + 0.16f * lie * curl * Mathf.Clamp01((z - 0.4f) / 0.5f);
        float breathe = 1f + 0.015f * Mathf.Sin(p.beat);
        void R(int i, float z, float wide, float high) => b.rings[i] = new AshoreBody.Ring(0f, high * 0.94f + High(z), z, wide * breathe, high * breathe, top, belly);
        R(0, -0.92f, 0.07f, 0.045f);
        R(1, -0.72f, 0.115f, 0.1f);
        R(2, -0.3f, 0.235f, 0.2f);
        R(3, 0.1f, 0.275f, 0.235f);
        R(4, 0.45f, 0.215f, 0.2f);
        R(5, 0.68f, 0.125f, 0.13f);
        R(6, 0.8f, 0.1f, 0.105f);
        b.Tube(7, fine ? 9 : 6);
        float neckY = 0.105f * 0.94f + High(0.8f);
        for (int s = -1; s <= 1; s += 2)
        {
            float slap = go * 0.1f * Mathf.Sin(wave), y = High(0.38f) + 0.1f;
            b.Kite(V(s * 0.19f, y, 0.42f), V(s * 0.3f, y * 0.5f, 0.42f + slap), V(s * 0.37f, 0.02f, 0.2f + slap), V(s * 0.2f, y * 0.55f, 0.22f), top, top * 0.7f);
            float tail = High(-0.95f) + 0.05f;
            b.Kite(V(s * 0.02f, tail, -0.88f), V(s * 0.13f, tail + 0.05f, -1.02f), V(s * 0.12f, tail + 0.02f, -1.2f), V(s * 0.02f, tail, -1.08f), top, top * 0.7f);
        }
        b.frame = trunk.At(V(0f, neckY + 0.015f, 0.84f), p.look, 0.16f + raise * 0.4f - upright * 1.25f);
        b.rings[0] = new AshoreBody.Ring(0f, 0f, -0.05f, 0.092f, 0.095f, top, belly);
        b.rings[1] = new AshoreBody.Ring(0f, 0.018f, 0.05f, 0.095f, 0.095f, top, belly);
        b.rings[2] = new AshoreBody.Ring(0f, -0.004f, 0.16f, 0.06f, 0.056f, top, belly);
        b.rings[3] = new AshoreBody.Ring(0f, -0.01f, 0.205f, 0.036f, 0.032f, Dark, belly);
        b.Tube(4, fine ? 8 : 5);
        for (int s = -1; s <= 1; s += 2) b.Bead(V(s * 0.062f, 0.045f, 0.115f), 0.0165f, Dark);
    }

    static void Spark(AshoreBody b, in AshorePose p, float away)
    {
        float lit = p.own, size = Mathf.Max(0.008f + 0.018f * lit, away * 0.0034f * lit);
        var c = Color.Lerp(C(0.03f, 0.03f, 0.02f), new Color(0.75f, 1f, 0.18f, 0f), lit);
        c.a = lit;
        b.Bead(Vector3.zero, size / Mathf.Max(p.size, 0.01f), c);
    }
}
