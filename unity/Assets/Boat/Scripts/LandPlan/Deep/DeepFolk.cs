// People as solids, until brief 317's are there (brief 316): the people of the reef, long hands and feet with skin between, a low crest, dusk eyes, a skin in their family's pattern, in sea silk and kelp; and two of ours for the bells of air. A pose is where the joints are; the solid is rods and eggs grown together.
using System.Collections.Generic;
using UnityEngine;
using static DeepSums;

public sealed class DeepFigure
{
    public string name;
    public bool ours;
    public float stout = 1f, tall = 1f;
    public Vector3 hips, chest, neck, head, look = Vector3.forward, up = Vector3.up;
    public readonly Vector3[] elbow = new Vector3[2], hand = new Vector3[2], knee = new Vector3[2], foot = new Vector3[2], toe = new Vector3[2];

    Vector3 Side => Vector3.Cross(Spine, Front).normalized;
    Vector3 Spine => (chest - hips).normalized;
    Vector3 Front => (look - Spine * Vector3.Dot(look, Spine) * 0.999f + new Vector3(0f, 0.001f, 0.002f)).normalized;

    public Vector3 Shoulder(int s) => chest + Side * (0.185f * (s == 0 ? -1f : 1f)) + Spine * 0.05f;

    public Vector3 Hip(int s) => hips + Side * (0.095f * (s == 0 ? -1f : 1f));

    static float Flat(Vector3 p, Vector3 a, Vector3 b, Vector3 n, float wide, float thick)
    {
        float t = Along(p, a, b);
        var o = p - a - (b - a) * t;
        float up = Vector3.Dot(o, n), across = Mathf.Sqrt(Mathf.Max(0f, o.sqrMagnitude - up * up)), w = Mathf.Lerp(wide * 0.35f, wide, t);
        return Mathf.Sqrt(up * up + Mathf.Max(0f, across - w) * Mathf.Max(0f, across - w)) - thick;
    }

    public float Off(Vector3 p)
    {
        float g = stout;
        var spine = Spine;
        var side = Side;
        var front = Vector3.Cross(side, spine);
        float body = Rod(p, hips, chest, 0.125f * g, 0.13f * (0.6f + 0.4f * g));
        body = Join(body, Rod(p, Shoulder(0), Shoulder(1), 0.062f, 0.062f), 0.12f);
        body = Join(body, Rod(p, Hip(0), Hip(1), 0.1f * g, 0.1f * g), 0.08f);
        if (g > 1.1f) body = Join(body, Egg(p, (hips + chest) * 0.5f + front * 0.05f, Vector3.one * 0.17f * g), 0.1f);
        body = Join(body, Rod(p, chest + spine * 0.1f, neck, 0.062f, 0.05f), 0.07f);
        for (int s = 0; s < 2; s++)
        {
            var sh = Shoulder(s);
            body = Join(body, Join(Rod(p, sh, elbow[s], 0.052f, 0.038f), Rod(p, elbow[s], hand[s], 0.04f, 0.024f), 0.02f), 0.05f);
            var hip = Hip(s);
            body = Join(body, Join(Rod(p, hip, knee[s], 0.082f * (0.7f + 0.3f * g), 0.05f), Rod(p, knee[s], foot[s], 0.054f, 0.032f), 0.03f), 0.05f);
            var arm = (hand[s] - elbow[s]).normalized;
            var palm = Vector3.Cross(arm, side).normalized;
            float hl = ours ? 0.15f : 0.24f, hw = ours ? 0.035f : 0.062f;
            float hands = Flat(p, hand[s], hand[s] + arm * hl * 0.78f, palm, hw, ours ? 0.013f : 0.008f);
            for (int f = -1; f <= 2; f++)
            {
                var spread = (arm + Vector3.Cross(palm, arm) * (f - 0.5f) * (ours ? 0.17f : 0.3f)).normalized;
                hands = Join(hands, Rod(p, hand[s] + arm * hl * 0.3f, hand[s] + spread * hl, 0.012f, 0.008f), 0.008f);
            }
            body = Join(body, hands, 0.02f);
            var sole = (toe[s] - foot[s]).normalized;
            var flat = Vector3.Cross(sole, side).normalized;
            float fl = ours ? 0.2f : 0.36f, fw = ours ? 0.04f : 0.085f;
            float feet = Flat(p, foot[s], foot[s] + sole * fl * 0.85f, flat, fw, ours ? 0.026f : 0.011f);
            for (int f = -1; f <= 1; f++) feet = Join(feet, Rod(p, foot[s] + sole * fl * 0.3f, foot[s] + (sole + side * f * (ours ? 0.12f : 0.22f)).normalized * fl, 0.016f, 0.01f), 0.012f);
            body = Join(body, feet, 0.03f);
        }
        body = Join(body, HeadOff(p), 0.035f);
        if (body < 0.1f) body -= Cloth(p) * (0.009f + 0.007f * Mottle(p, 0.07f, 32301));
        return body;
    }

    Vector3 InHead(Vector3 p)
    {
        var f = look.normalized;
        var r = Vector3.Cross(up, f).normalized;
        var u = Vector3.Cross(f, r);
        var d = p - head;
        return new Vector3(Vector3.Dot(d, r), Vector3.Dot(d, u), Vector3.Dot(d, f));
    }

    float HeadOff(Vector3 w)
    {
        var p = InHead(w);
        float skull = Egg(p, new Vector3(0f, 0.02f, -0.015f), new Vector3(0.078f, 0.108f, 0.098f));
        skull = Join(skull, Egg(p, new Vector3(0f, -0.055f, 0.025f), new Vector3(0.054f, 0.06f, 0.066f)), 0.04f);
        var q = new Vector3(Mathf.Abs(p.x), p.y, p.z);
        if (ours)
        {
            skull = Join(skull, Egg(p, new Vector3(0f, -0.012f, 0.092f), new Vector3(0.013f, 0.024f, 0.02f)), 0.018f);
            skull = Join(skull, Egg(q, new Vector3(0.079f, -0.005f, -0.01f), new Vector3(0.012f, 0.028f, 0.018f)), 0.008f);
            float hair = Egg(p, new Vector3(0f, 0.032f, -0.03f), new Vector3(0.089f, 0.115f, 0.1f)) + 0.004f * Mottle(p, 0.02f, 32302);
            if (p.z < 0.055f - 0.35f * Mathf.Abs(p.y - 0.09f) && p.y > -0.07f) skull = Join(skull, hair, 0.01f);
        }
        else
        {
            skull = Join(skull, Egg(p, new Vector3(0f, -0.018f, 0.082f), new Vector3(0.016f, 0.022f, 0.014f)), 0.03f);
            float crest = Mathf.Max(Mathf.Abs(p.x) - 0.006f, new Vector2(p.y - 0.02f, p.z + 0.03f).magnitude - 0.148f - 0.012f * Mathf.Abs(Mathf.Repeat(Mathf.Atan2(p.y, p.z) * 5f, 1f) - 0.5f));
            crest = Mathf.Max(crest, -(p.y * 0.75f - p.z * 0.6f) + 0.035f);
            skull = Join(skull, crest, 0.012f);
            float fin = Mathf.Max(Egg(q, new Vector3(0.088f, 0f, -0.045f), new Vector3(0.035f, 0.05f, 0.05f)), Mathf.Abs(q.x - 0.082f + (q.z + 0.045f) * 0.55f) - 0.005f);
            skull = Join(skull, fin, 0.008f);
        }
        float wide = ours ? 0.0165f : 0.0245f;
        var eye = new Vector3(ours ? 0.031f : 0.038f, 0.012f, ours ? 0.078f : 0.071f);
        skull = Without(skull, Egg(q, eye + Vector3.forward * 0.008f, new Vector3(wide * 1.25f, wide * (ours ? 0.72f : 0.95f), 0.02f)), 0.006f);
        skull = Mathf.Min(skull, (q - eye).magnitude - wide * 0.92f);
        float smile = p.y + 0.066f - 5f * p.x * p.x;
        if (p.z > 0f && Mathf.Abs(p.x) < 0.028f) skull = Mathf.Max(skull, 0.0028f - Mathf.Sqrt(smile * smile + Mathf.Min(0f, skull + 0.006f) * Mathf.Min(0f, skull + 0.006f)));
        return skull;
    }

    float Cloth(Vector3 p)
    {
        float worn = 1f, spine = (chest - hips).magnitude, t = Vector3.Dot(p - hips, Spine), ragged = 0.006f * Mottle(p, 0.05f, 32303);
        float least = Mathf.Min(Rod(p, hips, chest, 0.13f * stout, 0.135f), Rod(p, Shoulder(0), Shoulder(1), 0.055f, 0.055f));
        for (int s = 0; s < 2; s++)
        {
            Vector3 sh = Shoulder(s), hip = Hip(s);
            float arm = (elbow[s] - sh).magnitude, thigh = (knee[s] - hip).magnitude;
            void Part(float off, float on)
            {
                if (off >= least) return;
                least = off;
                worn = on;
            }
            Part(Rod(p, sh, elbow[s], 0.05f, 0.04f), (arm * (ours ? 0.72f : 0.2f) - Vector3.Dot(p - sh, (elbow[s] - sh) / arm) + ragged) / 0.012f);
            Part(Mathf.Min(Rod(p, elbow[s], hand[s], 0.04f, 0.03f), (p - hand[s]).magnitude - 0.14f), 0f);
            Part(Rod(p, hip, knee[s], 0.085f * (0.7f + 0.3f * stout), 0.052f), (thigh * (ours ? 0.92f : 0.66f) - Vector3.Dot(p - hip, (knee[s] - hip) / thigh) + ragged) / 0.012f);
            Part(Mathf.Min(Rod(p, knee[s], foot[s], 0.054f, 0.035f), Rod(p, foot[s], toe[s], 0.05f, 0.1f)), 0f);
        }
        worn = Mathf.Min(worn, (spine + 0.085f - 0.09f * Mathf.Clamp01(Vector3.Dot(p - chest, look) / 0.1f) - t + ragged) / 0.012f);
        return Mathf.Clamp01(worn) * ((p - head).magnitude > 0.16f ? 1f : 0f);
    }

    public DeepStuff Stuff(Vector3 p, Vector3 n, int family, out Color c)
    {
        var h = InHead(p);
        var eye = new Vector3(ours ? 0.031f : 0.038f, 0.012f, ours ? 0.078f : 0.071f);
        var e = new Vector3(Mathf.Abs(h.x), h.y, h.z) - eye;
        float wide = ours ? 0.0165f : 0.0245f;
        if (e.magnitude < wide * 1.03f)
        {
            float off = Mathf.Sqrt((e.x + 0.002f) * (e.x + 0.002f) + e.y * e.y);
            c = ours ? off < wide * 0.55f ? new Color(0.09f, 0.06f, 0.04f) : new Color(0.86f, 0.83f, 0.78f) : off < wide * 0.6f ? new Color(0.02f, 0.02f, 0.03f) : new Color(0.75f, 0.55f, 0.16f);
            return DeepStuff.Shell;
        }
        if (ours && h.magnitude < 0.2f && Egg(h, new Vector3(0f, 0.032f, -0.03f), new Vector3(0.09f, 0.116f, 0.101f)) > -0.006f && h.z < 0.057f - 0.35f * Mathf.Abs(h.y - 0.09f) && h.y > -0.07f)
        {
            c = family == 0 ? new Color(0.13f, 0.09f, 0.07f) : new Color(0.34f, 0.2f, 0.11f);
            return DeepStuff.Silk;
        }
        if (Cloth(p) > 0.5f)
        {
            Color[] silks = { new(0.82f, 0.76f, 0.6f), new(0.28f, 0.5f, 0.5f), new(0.62f, 0.3f, 0.36f), new(0.46f, 0.42f, 0.2f), new(0.36f, 0.32f, 0.56f) };
            c = ours ? family == 0 ? new Color(0.78f, 0.7f, 0.52f) : new Color(0.44f, 0.54f, 0.56f) : silks[family % 5];
            float hem = Mathf.Abs(Vector3.Dot(p - hips, Spine) - 0.06f);
            if (hem < 0.02f || Cloth(p + Spine * 0.018f) < 0.5f) c = Color.Lerp(c, new Color(0.9f, 0.84f, 0.68f), 0.8f);
            return DeepStuff.Silk;
        }
        if (ours)
        {
            c = family == 0 ? new Color(0.62f, 0.43f, 0.31f) : new Color(0.8f, 0.6f, 0.47f);
            if (h.magnitude < 0.2f && h.z > 0.05f && Mathf.Abs(h.y + 0.066f) < 0.012f && Mathf.Abs(h.x) < 0.03f) c *= 0.72f;
            c.a = 1f;
            return DeepStuff.Skin;
        }
        (Color low, Color high)[] own = { (new(0.9f, 0.68f, 0.34f), new(0.3f, 0.38f, 0.5f)), (new(0.46f, 0.7f, 0.72f), new(0.96f, 0.84f, 0.52f)), (new(0.88f, 0.56f, 0.46f), new(0.97f, 0.92f, 0.82f)), (new(0.62f, 0.62f, 0.8f), new(0.95f, 0.72f, 0.46f)), (new(0.52f, 0.68f, 0.5f), new(0.93f, 0.9f, 0.6f)) };
        var (lo, hi) = own[family % 5];
        float along = (p - hips).magnitude, m = (family % 5) switch
        {
            0 => Mathf.Repeat(along * 9f + 0.35f * Mottle(p, 0.12f, 32310), 1f) < 0.26f ? 1f : 0f,
            1 => Eased(0.25f, 0.4f, Mottle(p, 0.045f, 32311)),
            2 => Eased(0.02f, 0.1f, 0.13f - Mathf.Abs(Mottle(p, 0.09f, 32312))),
            3 => Mathf.Repeat(p.y * 12f + 0.5f * Mottle(p, 0.1f, 32313), 1f) < 0.25f ? 1f : 0f,
            _ => Eased(0.1f, 0.3f, Mottle(p, 0.075f, 32314)),
        };
        if (h.magnitude < 0.16f && h.z > 0.03f) m *= 0.35f;
        c = Color.Lerp(lo, hi, m * 0.85f);
        float pale = h.magnitude < 0.2f ? Eased(-0.02f, -0.08f, h.y) * 0.5f : 0f;
        c = Color.Lerp(c, new Color(0.92f, 0.86f, 0.74f), pale);
        if (h.magnitude < 0.2f && h.z > 0.04f && Mathf.Abs(h.y + 0.066f - 5f * h.x * h.x) < 0.005f && Mathf.Abs(h.x) < 0.028f) c *= 0.5f;
        c.a = 1f;
        return DeepStuff.Skin;
    }
}

public static class DeepFolk
{
    static DeepFigure Of(string name, Vector3 chest, Vector3 head, Vector3 look, params Vector3[] limbs)
    {
        var f = new DeepFigure { name = name, hips = Vector3.zero, chest = chest, head = head, look = look.normalized };
        f.neck = Vector3.Lerp(chest, head, 0.62f);
        for (int s = 0; s < 2; s++)
        {
            f.elbow[s] = limbs[s * 5];
            f.hand[s] = limbs[s * 5 + 1];
            f.knee[s] = limbs[s * 5 + 2];
            f.foot[s] = limbs[s * 5 + 3];
            f.toe[s] = limbs[s * 5 + 4];
        }
        return f;
    }

    public static List<DeepFigure> Poses()
    {
        var hangs = Of("hangs", new(0f, 0.36f, 0.03f), new(0f, 0.68f, 0.07f), new(0.1f, 0f, 1f),
            new(-0.31f, 0.16f, 0.06f), new(-0.3f, -0.02f, 0.27f), new(-0.13f, -0.38f, 0.16f), new(-0.17f, -0.76f, -0.05f), new(-0.2f, -1f, 0.02f),
            new(0.32f, 0.16f, 0.08f), new(0.4f, 0.12f, 0.34f), new(0.12f, -0.42f, 0.05f), new(0.16f, -0.8f, -0.17f), new(0.18f, -1.05f, -0.2f));
        var swims = Of("swims", new(0f, 0.05f, 0.37f), new(0f, 0.14f, 0.68f), new(0f, 0.05f, 1f),
            new(-0.36f, 0.02f, 0.62f), new(-0.4f, 0.03f, 0.9f), new(-0.12f, -0.03f, -0.43f), new(-0.16f, 0.09f, -0.83f), new(-0.18f, 0.1f, -1.2f),
            new(0.36f, -0.03f, 0.27f), new(0.44f, -0.1f, 0.01f), new(0.12f, -0.12f, -0.41f), new(0.16f, -0.18f, -0.82f), new(0.18f, -0.24f, -1.15f));
        swims.up = Vector3.up;
        var trades = Of("trades", new(0f, 0.36f, 0.05f), new(0.02f, 0.67f, 0.12f), new(-0.1f, -0.25f, 1f),
            new(-0.31f, 0.17f, 0.17f), new(-0.2f, 0.12f, 0.43f), new(-0.15f, -0.3f, 0.3f), new(-0.17f, -0.62f, 0.05f), new(-0.2f, -0.9f, 0f),
            new(0.32f, 0.2f, 0.19f), new(0.24f, 0.24f, 0.46f), new(0.14f, -0.36f, 0.2f), new(0.17f, -0.71f, 0f), new(0.2f, -0.98f, -0.04f));
        var sits = Of("sits", new(0f, 0.35f, 0.01f), new(0f, 0.67f, 0.06f), new(0.2f, 0f, 1f),
            new(-0.3f, 0.14f, 0.08f), new(-0.17f, 0.06f, 0.33f), new(-0.14f, 0.02f, 0.43f), new(-0.16f, -0.4f, 0.41f), new(-0.17f, -0.46f, 0.7f),
            new(0.3f, 0.13f, 0.07f), new(0.19f, 0.05f, 0.34f), new(0.13f, 0.02f, 0.43f), new(0.15f, -0.4f, 0.46f), new(0.18f, -0.46f, 0.75f));
        var sleeps = Of("sleeps", new(0.33f, 0.07f, 0.04f), new(0.63f, 0.13f, 0.08f), new(0.2f, 0.5f, 0.85f),
            new(0.35f, 0.02f, 0.31f), new(0.6f, 0.02f, 0.33f), new(-0.3f, 0.12f, 0.25f), new(-0.62f, 0.03f, 0.02f), new(-0.9f, 0.05f, 0.06f),
            new(0.22f, 0.17f, 0.27f), new(0.03f, 0.1f, 0.36f), new(-0.36f, 0.05f, 0.13f), new(-0.72f, 0f, 0.0f), new(-1f, 0.02f, 0.02f));
        sleeps.up = new Vector3(0.9f, 0.2f, 0.1f);
        var carries = Of("carries", new(0f, 0.36f, 0.04f), new(0f, 0.67f, 0.05f), new(0f, 0.15f, 1f),
            new(-0.33f, 0.5f, 0.12f), new(-0.2f, 0.82f, 0.12f), new(-0.13f, -0.36f, 0.22f), new(-0.16f, -0.72f, -0.03f), new(-0.18f, -0.98f, 0f),
            new(0.33f, 0.5f, 0.12f), new(0.2f, 0.82f, 0.12f), new(0.12f, -0.42f, -0.02f), new(0.15f, -0.76f, -0.25f), new(0.17f, -1f, -0.35f));
        var greets = Of("greets", new(0f, 0.36f, 0.02f), new(0.03f, 0.67f, 0.07f), new(0.05f, 0.05f, 1f),
            new(-0.36f, 0.55f, 0.1f), new(-0.46f, 0.84f, 0.18f), new(-0.13f, -0.4f, 0.1f), new(-0.16f, -0.76f, -0.13f), new(-0.2f, -1f, -0.18f),
            new(0.36f, 0.3f, 0.12f), new(0.3f, 0.2f, 0.4f), new(0.13f, -0.36f, 0.22f), new(0.17f, -0.74f, 0.06f), new(0.2f, -1f, 0.1f));
        var old = Of("floats old", new(0f, 0.34f, 0.08f), new(0f, 0.62f, 0.2f), new(0f, -0.1f, 1f),
            new(-0.32f, 0.12f, 0.12f), new(-0.13f, 0f, 0.3f), new(-0.17f, -0.22f, 0.36f), new(-0.12f, -0.56f, 0.2f), new(-0.13f, -0.8f, 0.3f),
            new(0.32f, 0.12f, 0.12f), new(0.13f, 0.02f, 0.32f), new(0.17f, -0.22f, 0.36f), new(0.12f, -0.58f, 0.18f), new(0.14f, -0.82f, 0.27f));
        old.stout = 1.35f;
        var guest = Of("guest sits", new(0f, 0.36f, 0.05f), new(0f, 0.69f, 0.1f), new(0.15f, 0.05f, 1f),
            new(-0.27f, 0.1f, 0.13f), new(-0.14f, 0.05f, 0.36f), new(-0.13f, 0.02f, 0.42f), new(-0.13f, -0.42f, 0.4f), new(-0.13f, -0.46f, 0.6f),
            new(0.28f, 0.12f, 0.12f), new(0.2f, 0.06f, 0.37f), new(0.13f, 0.02f, 0.42f), new(0.14f, -0.42f, 0.44f), new(0.15f, -0.46f, 0.64f));
        guest.ours = true;
        var tells = Of("guest tells", new(0f, 0.36f, 0.07f), new(0.02f, 0.69f, 0.13f), new(-0.2f, 0f, 1f),
            new(-0.3f, 0.2f, 0.2f), new(-0.22f, 0.36f, 0.42f), new(-0.13f, 0.02f, 0.42f), new(-0.15f, -0.42f, 0.35f), new(-0.15f, -0.46f, 0.56f),
            new(0.3f, 0.18f, 0.2f), new(0.25f, 0.3f, 0.45f), new(0.13f, 0.02f, 0.42f), new(0.13f, -0.42f, 0.45f), new(0.13f, -0.46f, 0.65f));
        tells.ours = true;
        tells.stout = 1.12f;
        return new List<DeepFigure> { hangs, swims, trades, sits, sleeps, carries, greets, old, guest, tells };
    }
}
