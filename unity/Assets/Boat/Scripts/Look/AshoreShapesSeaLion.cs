using UnityEngine;

// The sea lion's body (#1782, -sea-lion): a backbone of eleven rings laid along the ground or raised off it by the fore flippers, a dog's head on a bull's neck with a jaw that opens, long fore flippers it stands and gallops on, and hind flippers that turn forward under it ashore and trail behind it asleep and in the sea. A pose's fore is how far it is reared, hind how much of it is in the sea, rest how deep it sleeps, own how wide its mouth is, heard how far its neck reaches ahead for a shove, paw a hind flipper scratching at its neck.
public static partial class AshoreShapes
{
    static readonly float[] LionAlong = { -0.42f, -0.24f, 0f, 0.28f, 0.56f, 0.84f, 1.06f, 1.26f, 1.44f, 1.6f, 1.72f };
    static readonly float[] LionWide = { 0.05f, 0.125f, 0.225f, 0.295f, 0.345f, 0.37f, 0.335f, 0.285f, 0.235f, 0.187f, 0.148f };
    static readonly float[] LionHigh = { 0.045f, 0.105f, 0.2f, 0.27f, 0.32f, 0.35f, 0.33f, 0.295f, 0.245f, 0.196f, 0.155f };
    static readonly float[] LionBends = { 0f, 0f, 0f, 0.12f, 0.42f, 0.98f, 1.38f, 1.52f, 1.5f, 1.36f, 1.12f };

    const int LionRings = 11;

    static void SeaLion(AshoreBody b, in AshorePose p, bool fine)
    {
        float go = Mathf.Clamp01(p.go), gallop = Mathf.Clamp01(p.go - 1f), wave = p.stride * Mathf.PI * 2f, sea = Mathf.Clamp01(p.hind), asleep = Mathf.Clamp01(p.rest) * (1f - go) * (1f - sea);
        float up = Mathf.Clamp01(Mathf.Max(p.fore, 0.55f * go)) * (1f - asleep), reach = Mathf.Clamp01(p.heard), breathe = 1f + (0.012f + 0.012f * asleep) * Mathf.Sin(p.beat), scratch = Mathf.Clamp01(p.paw) * (1f - go) * (1f - sea);
        float bound = gallop * (1f - sea);
        Color dry = Color.Lerp(C(0.088f, 0.053f, 0.03f), C(0.36f, 0.215f, 0.12f), p.tint), low = Color.Lerp(C(0.034f, 0.021f, 0.014f), C(0.2f, 0.115f, 0.06f), p.tint), black = C(0.017f, 0.014f, 0.0125f);
        float wet = Mathf.Max(sea, Mathf.Clamp01(p.climb));
        Color back = Color.Lerp(dry, dry * 0.36f, wet), belly = Color.Lerp(low, low * 0.36f, wet), brow = Color.Lerp(back, C(0.42f, 0.3f, 0.18f) * Mathf.Lerp(1f, 0.55f, wet), p.tint < 0.45f ? 0.55f : 0.1f), snout = Color.Lerp(back, C(0.25f, 0.17f, 0.1f), 0.3f * (1f - wet));
        var root = b.frame;
        float sunk = sea * Mathf.Lerp(0.5f, 0.98f, up), rump = bound * 0.13f * Mathf.Max(0f, Mathf.Sin(wave + 2.6f)) + 0.02f * go * Mathf.Sin(wave * 2f);
        b.frame = root.At(V(0f, -sunk, -0.62f), 0f, 0f, p.roll * (1f - go));
        var trunk = b.frame;
        var spine = b.points;
        float bend = up * (1f + 0.1f * bound * Mathf.Sin(wave)) * (1f - 0.42f * reach), y = LionHigh[2] * 0.93f + rump, z = 0f;
        spine[2] = V(0f, y, 0f);
        for (int i = 3; i < LionRings; i++)
        {
            float step = LionAlong[i] - LionAlong[i - 1], pitch = (LionBends[i] + LionBends[i - 1]) * 0.5f * bend;
            if (i > 7) pitch -= reach * 0.75f * up + 0.35f * go * (1f - p.fore);
            y += Mathf.Sin(pitch) * step;
            z += Mathf.Cos(pitch) * step * (1f + 0.1f * reach);
            float flat = LionHigh[i] * (0.92f - 0.1f * asleep);
            spine[i] = V(0f, Mathf.Max(Mathf.Lerp(flat, y, Mathf.Clamp01(up * 3f)), flat), z);
        }
        for (int i = 0; i < 2; i++) spine[i] = V(0f, LionHigh[i] * 0.95f + rump * 0.6f + (sea > 0f ? 0.1f * sea : 0f), LionAlong[i]);
        float turn = p.look * 0.5f;
        for (int i = 7; i < LionRings; i++)
        {
            float part = (i - 6) / 4f;
            spine[i].x += Mathf.Sin(turn) * 0.24f * part * part;
        }
        for (int i = 0; i < LionRings; i++)
        {
            float slack = 1f + 0.1f * asleep * Mathf.Clamp01(LionHigh[i] * 4f - 0.4f), fold = i is 7 or 9 ? 1f + 0.045f * up : 1f;
            var top = i > 8 ? Color.Lerp(back, brow, 0.25f * (i - 8)) : back;
            b.rings[i] = new AshoreBody.Ring(spine[i], LionWide[i] * slack * breathe * fold, LionHigh[i] * (2f - slack) * breathe * fold, top, i > 6 ? Color.Lerp(belly, snout, 0.3f) : belly);
        }
        b.Tube(LionRings, fine ? 12 : 7);
        LionFore(b, spine[6], spine[5], up, go, bound, wave, asleep, sea, back, black, fine);
        LionHind(b, up, go, bound, wave, asleep, sea, rump, scratch, spine[8], back, black, fine);
        var nape = spine[LionRings - 1];
        float nose = Mathf.Lerp(-0.05f, 0.12f, up) + 0.62f * Mathf.Clamp01(-p.bow) * Mathf.Max(up, sea) - 0.5f * Mathf.Clamp01(p.bow) - 0.12f * reach;
        b.frame = trunk.At(nape + V(0f, 0.02f * up, 0.015f), p.look, nose, p.roll * 0.25f * asleep);
        LionHead(b, p, asleep, brow, back, snout, fine);
    }

    static void LionHead(AshoreBody b, in AshorePose p, float asleep, Color brow, Color back, Color snout, bool fine)
    {
        float open = Mathf.Clamp01(p.own);
        bool bull = p.tint < 0.45f;
        var head = b.frame;
        b.rings[0] = new AshoreBody.Ring(0f, 0f, -0.09f, 0.132f, 0.138f, back, back);
        b.rings[1] = new AshoreBody.Ring(0f, bull ? 0.035f : 0.018f, 0.015f, 0.125f, bull ? 0.15f : 0.128f, brow, back);
        b.rings[2] = new AshoreBody.Ring(0f, bull ? 0.027f : 0.015f, 0.105f, 0.104f, bull ? 0.112f : 0.1f, brow, snout);
        b.rings[3] = new AshoreBody.Ring(0f, 0.004f, 0.18f, 0.073f, 0.066f, snout, snout);
        b.rings[4] = new AshoreBody.Ring(0f, 0f, 0.245f, 0.064f, 0.052f, snout, snout);
        b.rings[5] = new AshoreBody.Ring(0f, 0.004f, 0.285f, 0.043f, 0.037f, snout, snout);
        b.Tube(6, fine ? 8 : 5);
        b.rings[0] = new AshoreBody.Ring(0f, 0.022f, 0.276f, 0.026f, 0.019f, Dark, Dark);
        b.rings[1] = new AshoreBody.Ring(0f, 0.02f, 0.306f, 0.019f, 0.013f, Dark, Dark);
        b.Tube(2, fine ? 6 : 4);
        b.frame = head.At(V(0f, -0.045f, 0.09f), 0f, -0.62f * open - 0.02f);
        Color inside = C(0.2f, 0.035f, 0.03f);
        b.rings[0] = new AshoreBody.Ring(0f, -0.008f, -0.05f, 0.075f, 0.04f, Color.Lerp(back, inside, open), snout);
        b.rings[1] = new AshoreBody.Ring(0f, -0.004f, 0.07f, 0.05f, 0.027f, Color.Lerp(snout, inside, open), snout);
        b.rings[2] = new AshoreBody.Ring(0f, 0f, 0.155f, 0.032f, 0.018f, Color.Lerp(snout, inside, open), snout);
        b.Tube(3, fine ? 6 : 4);
        if (fine && open > 0.15f)
            for (int s = -1; s <= 1; s += 2) b.Face(V(s * 0.03f, 0.008f, 0.13f), V(s * 0.018f, 0.008f, 0.142f), V(s * 0.025f, 0.05f, 0.138f), C(0.6f, 0.54f, 0.4f), C(0.6f, 0.54f, 0.4f), C(0.7f, 0.66f, 0.55f));
        b.frame = head;
        for (int s = -1; s <= 1; s += 2)
        {
            if (asleep < 0.6f) b.Bead(V(s * 0.087f, 0.05f, 0.118f), 0.0235f, C(0.012f, 0.008f, 0.006f));
            else if (fine) b.Face(V(s * 0.1f, 0.052f, 0.09f), V(s * 0.099f, 0.042f, 0.118f), V(s * 0.085f, 0.05f, 0.146f), Dark, Dark, Dark);
            Ear(b, V(s * 0.12f, 0.035f, 0.002f), V(s * 0.75f, -0.12f, -0.75f).normalized, 0.055f, 0.022f, back * 0.6f, back * 0.6f);
            if (!fine) continue;
            Color hair = C(0.42f, 0.36f, 0.26f);
            for (int k = 0; k < 4; k++)
            {
                var from = V(s * 0.055f, -0.008f - 0.008f * k, 0.232f + 0.008f * (k % 2));
                var to = from + V(s * (0.13f + 0.012f * k), -0.035f - 0.03f * k, -0.035f + 0.014f * k);
                b.Face(from, from + V(0f, 0.0042f, 0f), to, hair, hair, hair);
            }
        }
    }

    static void LionFore(AshoreBody b, Vector3 shoulder, Vector3 chest, float up, float go, float bound, float wave, float asleep, float sea, Color back, Color black, bool fine)
    {
        for (int s = -1; s <= 1; s += 2)
        {
            float step = Mathf.Lerp(wave + (s < 0 ? 0f : Mathf.PI), wave + (s < 0 ? 0f : 0.35f), bound), swing = go * Mathf.Cos(step) * Mathf.Lerp(0.2f, 0.34f, bound), lift = go * Mathf.Max(0f, -Mathf.Sin(step)) * Mathf.Lerp(0.13f, 0.2f, bound);
            var from = Vector3.Lerp(V(s * 0.27f, shoulder.y * 0.72f, shoulder.z - 0.1f), V(s * 0.25f, Mathf.Lerp(chest.y, shoulder.y, 0.3f) - 0.1f, Mathf.Lerp(chest.z, shoulder.z, 0.4f)), up);
            Vector3 flatWrist = V(s * 0.47f, 0.055f, shoulder.z - 0.34f), flatTip = V(s * 0.5f, 0.03f, shoulder.z - 0.78f);
            Vector3 stoodWrist = V(s * 0.4f, 0.05f + lift, from.z + 0.12f + swing), stoodTip = V(s * 0.66f, 0.022f + lift * 0.45f, from.z - 0.12f + swing);
            Vector3 swumWrist = from + V(s * 0.3f, -0.2f, -0.12f), swumTip = from + V(s * 0.6f, -0.32f + 0.1f * Mathf.Sin(wave), -0.42f);
            var wrist = Vector3.Lerp(Vector3.Lerp(flatWrist, stoodWrist, Mathf.Clamp01(up * 1.6f)), swumWrist, sea);
            var tip = Vector3.Lerp(Vector3.Lerp(flatTip, stoodTip, Mathf.Clamp01(up * 1.6f)), swumTip, sea);
            var side = V(0f, 0f, 1f);
            LionBlade(b, from, wrist, tip, side, 0.15f, 0.105f, 0.05f, back, black, fine);
        }
    }

    static void LionHind(AshoreBody b, float up, float go, float bound, float wave, float asleep, float sea, float rump, float scratch, Vector3 neck, Color back, Color black, bool fine)
    {
        for (int s = -1; s <= 1; s += 2)
        {
            float under = Mathf.Clamp01(up * 2f) * (1f - sea), step = Mathf.Lerp(wave + (s < 0 ? Mathf.PI : 0f), wave + 2.6f, bound), swing = go * 0.14f * Mathf.Cos(step), lift = go * Mathf.Max(0f, -Mathf.Sin(step)) * 0.09f;
            Vector3 from = V(s * 0.1f, 0.12f + rump, Mathf.Lerp(-0.34f, -0.16f, under));
            Vector3 ankle = Vector3.Lerp(V(s * 0.13f, 0.05f, -0.56f), V(s * 0.27f, 0.045f + lift, -0.12f + swing), under), toes = Vector3.Lerp(V(s * 0.24f, 0.028f, -0.86f), V(s * 0.42f, 0.02f + lift, 0.14f + swing), under);
            if (sea > 0f)
            {
                ankle = Vector3.Lerp(ankle, V(s * 0.08f, 0.1f, -0.6f), sea);
                toes = Vector3.Lerp(toes, V(s * 0.16f, 0.1f + 0.06f * Mathf.Sin(wave), -0.9f), sea);
            }
            if (scratch > 0f && s > 0)
            {
                float rub = 0.05f * Mathf.Sin(wave * 6f);
                from = Vector3.Lerp(from, V(0.17f, 0.26f, 0f), scratch);
                ankle = Vector3.Lerp(ankle, V(0.6f, 0.52f, 0.5f), scratch);
                toes = Vector3.Lerp(toes, V(0.3f, Mathf.Max(neck.y, 0.45f) + 0.24f + rub, neck.z - 0.02f + rub), scratch);
            }
            LionBlade(b, from, ankle, toes, Vector3.Lerp(V(0f, 0f, 1f), V(1f, 0f, 0f), 1f - under * 0.6f), 0.1f, 0.07f, 0.095f, back, black, fine);
        }
    }

    static void LionBlade(AshoreBody b, Vector3 from, Vector3 wrist, Vector3 tip, Vector3 side, float broad, float narrow, float end, Color back, Color black, bool fine)
    {
        var dark = Color.Lerp(back, black, 0.65f);
        var across = Vector3.Cross(tip - wrist, V(0f, 1f, 0f));
        across = across.sqrMagnitude > 1e-6f ? across.normalized : side;
        b.rings[0] = new AshoreBody.Ring(from, broad, 0.085f, back, back) { side = side };
        b.rings[1] = new AshoreBody.Ring(Vector3.Lerp(from, wrist, 0.62f), broad * 0.8f, 0.055f, dark, dark) { side = side };
        b.rings[2] = new AshoreBody.Ring(wrist, narrow, 0.034f, black, black) { side = (side + across).sqrMagnitude > 0.3f ? (side * 0.4f + across * (Vector3.Dot(side, across) < 0f ? -1f : 1f)).normalized : side };
        b.rings[3] = new AshoreBody.Ring(Vector3.Lerp(wrist, tip, 0.6f), Mathf.Lerp(narrow, end, 0.5f), 0.018f, black, black) { side = across };
        b.rings[4] = new AshoreBody.Ring(tip, end, 0.009f, black, black) { side = across };
        b.Tube(5, fine ? 6 : 4);
    }
}
