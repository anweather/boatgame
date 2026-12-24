using UnityEngine;

// The birds among the animals ashore (#246): one builder and a row of numbers for each (its length, girth, how upright it stands, its neck, its bill, its wings and their colours), standing, walking, sitting, feeding or on the wing. In the air its place is its body's own middle; on the ground, the ground under it. Own is the goose's scolding, the puffin's fish, the gull's call.
public static partial class AshoreShapes
{
    sealed class Fowl
    {
        public float length, girth, tilt, leg, neck, neckThick, neckUp, head, bill, billDeep, half, chord, tail, sweep, stride;
        public float comb, plumes;
        public Color back, belly, crown, face, collar, bill1, bill2, legs, wing, tip;
    }

    static readonly Fowl Gull = new()
    {
        length = 0.42f, girth = 0.078f, tilt = 0.14f, leg = 0.1f, neck = 0.1f, neckThick = 0.042f, neckUp = 0.95f, head = 0.042f, bill = 0.056f, billDeep = 0.014f, half = 0.66f, chord = 0.15f, tail = 0.11f, sweep = 0.1f, stride = 0.26f,
        back = C(0.36f, 0.39f, 0.43f), belly = C(0.78f, 0.79f, 0.8f), crown = C(0.8f, 0.81f, 0.82f), face = C(0.8f, 0.81f, 0.82f), collar = C(0.8f, 0.81f, 0.82f), bill1 = C(0.75f, 0.45f, 0.03f), bill2 = C(0.6f, 0.12f, 0.02f),
        legs = C(0.55f, 0.26f, 0.2f), wing = C(0.36f, 0.39f, 0.43f), tip = C(0.03f, 0.03f, 0.035f),
    };

    static readonly Fowl Goose = new()
    {
        length = 0.62f, girth = 0.13f, tilt = 0.1f, leg = 0.17f, neck = 0.34f, neckThick = 0.045f, neckUp = 1.25f, head = 0.05f, bill = 0.062f, billDeep = 0.026f, half = 0.8f, chord = 0.24f, tail = 0.14f, sweep = 0.06f, stride = 0.46f,
        back = C(0.13f, 0.1f, 0.075f), belly = C(0.42f, 0.36f, 0.29f), crown = C(0.05f, 0.042f, 0.036f), face = C(0.4f, 0.29f, 0.16f), collar = C(0.26f, 0.2f, 0.14f), bill1 = C(0.65f, 0.25f, 0.06f), bill2 = C(0.65f, 0.25f, 0.06f),
        legs = C(0.6f, 0.23f, 0.06f), wing = C(0.15f, 0.12f, 0.095f), tip = C(0.04f, 0.034f, 0.03f),
    };

    static readonly Fowl Puffin = new()
    {
        length = 0.27f, girth = 0.072f, tilt = 1.0f, leg = 0.045f, neck = 0.055f, neckThick = 0.05f, neckUp = 1.35f, head = 0.046f, bill = 0.05f, billDeep = 0.036f, half = 0.29f, chord = 0.1f, tail = 0.04f, sweep = 0.04f, stride = 0.17f,
        back = C(0.018f, 0.018f, 0.022f), belly = C(0.78f, 0.78f, 0.76f), crown = C(0.018f, 0.018f, 0.022f), face = C(0.72f, 0.72f, 0.7f), collar = C(0.018f, 0.018f, 0.022f), bill1 = C(0.14f, 0.16f, 0.22f), bill2 = C(0.8f, 0.16f, 0.02f),
        legs = C(0.8f, 0.2f, 0.02f), wing = C(0.02f, 0.02f, 0.025f), tip = C(0.03f, 0.028f, 0.028f),
    };

    static readonly Fowl Lark = new()
    {
        length = 0.17f, girth = 0.034f, tilt = 0.42f, leg = 0.03f, neck = 0.028f, neckThick = 0.022f, neckUp = 0.9f, head = 0.021f, bill = 0.018f, billDeep = 0.006f, half = 0.17f, chord = 0.07f, tail = 0.055f, sweep = 0.03f, stride = 0.09f,
        back = C(0.19f, 0.13f, 0.075f), belly = C(0.52f, 0.44f, 0.31f), crown = C(0.14f, 0.095f, 0.055f), face = C(0.34f, 0.26f, 0.17f), collar = C(0.3f, 0.21f, 0.12f), bill1 = C(0.2f, 0.15f, 0.1f), bill2 = C(0.2f, 0.15f, 0.1f),
        legs = C(0.35f, 0.2f, 0.13f), wing = C(0.18f, 0.12f, 0.07f), tip = C(0.07f, 0.05f, 0.035f),
    };

    static void Bird(AshoreBody b, in AshorePose p, Fowl k, bool fine)
    {
        float air = Mathf.Clamp01(p.wings), ground = 1f - air, sit = p.rest * ground, walk = Mathf.Clamp01(p.go) * ground, scold = k == Goose ? p.own * ground : 0f;
        var root = b.frame;
        float middle = ground * (Mathf.Lerp(k.leg + k.girth * 0.9f, k.girth * 0.82f, sit) + (k.tilt > 0.6f ? k.length * 0.2f * (1f - 0.6f * sit) : 0f));
        float waddle = walk * 0.11f * Mathf.Sin(p.stride * Mathf.PI * 2f), tilt = Mathf.Lerp(k.tilt * (1f - 0.75f * sit) - Mathf.Clamp01(p.bow) * 0.35f * (k.tilt > 0.6f ? 1.6f : 1f) - 0.12f * scold, p.climb, air);
        b.frame = root.At(V(0f, middle, 0f), 0f, tilt, waddle + p.roll * air);
        var trunk = b.frame;
        float l = k.length, g = k.girth, puff = 1f + 0.12f * sit;
        b.rings[0] = new AshoreBody.Ring(0f, g * 0.15f, -l * 0.5f, g * 0.2f, g * 0.14f, k.back, k.belly);
        b.rings[1] = new AshoreBody.Ring(0f, 0f, -l * 0.24f, g * 0.74f, g * 0.72f, k.back, k.belly);
        b.rings[2] = new AshoreBody.Ring(0f, -g * 0.08f, 0f, g * puff, g * puff, k.back, k.belly);
        b.rings[3] = new AshoreBody.Ring(0f, 0f, l * 0.2f, g * 0.86f, g * 0.9f, k.back, k.belly);
        b.rings[4] = new AshoreBody.Ring(0f, g * 0.25f, l * 0.34f, g * 0.48f, g * 0.52f, k.collar, k.belly);
        b.Tube(5, fine ? 8 : 5);
        float spread = Mathf.Lerp(0.35f, 1f, air);
        b.Kite(V(0f, g * 0.2f, -l * 0.42f), V(-k.tail * 0.42f * spread, g * 0.12f, -l * 0.5f - k.tail * 0.8f), V(0f, g * 0.15f, -l * 0.5f - k.tail), V(k.tail * 0.42f * spread, g * 0.12f, -l * 0.5f - k.tail * 0.8f), k == Gull ? k.belly : k.back, k == Gull ? k.belly : k.tip);
        if (k.plumes > 0f) Plumes(b, k, fine);

        for (int s = -1; s <= 1; s += 2)
        {
            if (air < 0.35f)
            {
                float lift = scold * 0.55f + (k == Gull ? 0f : 0.03f);
                var fold = V(s * g * 0.62f, g * 0.55f, l * 0.2f);
                var elbow = V(s * (g * 1.04f + lift * g * 2.2f), g * 0.22f + lift * g * 1.2f, l * 0.02f);
                var end = V(s * (g * 0.3f + lift * g * 1.5f), g * 0.42f + lift * g, -l * 0.5f - k.tail * 0.5f);
                b.Kite(fold, elbow, end, V(s * g * 0.22f, g * 0.98f, -l * 0.08f), k.wing, k.tip);
                b.Face(elbow, V(s * g * 0.9f, -g * 0.3f + lift * g * 1.6f, -l * 0.12f), end, k.wing, Color.Lerp(k.wing, k.belly, 0.25f), k.tip);
                continue;
            }
            float flap = Mathf.Clamp01(p.go), a = 0.1f + flap * 0.72f * Mathf.Sin(p.beat), c = -0.12f + flap * 0.85f * Mathf.Sin(p.beat - 0.9f) + a, open = (air - 0.35f) / 0.65f;
            float inner = k.half * 0.46f * open, outer = k.half * 0.54f * open, tuck = flap * 0.2f * Mathf.Max(0f, -Mathf.Cos(p.beat));
            var rootFront = V(s * g * 0.5f, g * 0.45f, l * 0.2f);
            var rootBack = V(s * g * 0.5f, g * 0.4f, l * 0.2f - k.chord);
            var wrist = rootFront + V(s * Mathf.Cos(a) * inner, Mathf.Sin(a) * inner, k.sweep * 0.55f);
            var wristBack = wrist + V(0f, -0.01f, -k.chord * 0.95f);
            var tip = wrist + V(s * Mathf.Cos(c) * outer * (1f - tuck), Mathf.Sin(c) * outer, -k.sweep * 1.3f - outer * tuck);
            b.Kite(rootFront, wrist, wristBack, rootBack, k.wing, k.wing);
            var third = Vector3.Lerp(wrist, tip, 0.62f);
            var thirdBack = Vector3.Lerp(wristBack, tip, 0.55f) + V(0f, 0f, -k.chord * 0.12f);
            b.Kite(wrist, third, thirdBack, wristBack, k.wing, Color.Lerp(k.wing, k.tip, k == Gull ? 0.15f : 0.6f));
            b.Face(third, tip, thirdBack, k.tip, k.tip, k.tip);
        }

        float feed = Mathf.Clamp01(p.bow) * ground, alert = Mathf.Clamp01(-p.bow) * ground;
        var from = V(0f, g * 0.38f, l * 0.31f);
        b.frame = root;
        var fromHere = Local(root, trunk.Put(from));
        float needs = Mathf.Asin(Mathf.Clamp((fromHere.y - k.head * 0.5f) / Mathf.Max(k.neck + k.bill * 0.6f, 0.01f), -0.2f, 0.97f));
        float up = Mathf.Lerp(Mathf.Lerp(Mathf.Lerp(k.neckUp * (1f - 0.15f * sit), Mathf.Min(k.neckUp + 0.3f, 1.5f), alert), -needs, feed), 0.02f + p.climb, air);
        up = Mathf.Lerp(up, 0.08f, scold);
        float long_ = k.neck * (1f + 0.18f * alert + 0.15f * scold) * (1f - 0.35f * sit * (k == Goose ? 0.8f : 0.5f));
        float bobs = walk * (k.comb > 0f ? 0.3f : 0.05f) * k.neck * Mathf.Sin(p.stride * Mathf.PI * 4f);
        var way = V(Mathf.Sin(p.look * 0.4f) * Mathf.Cos(up), Mathf.Sin(up), Mathf.Cos(p.look * 0.4f) * Mathf.Cos(up));
        var end2 = fromHere + way * long_ + V(0f, 0f, bobs);
        float curve = ground * (1f - scold) * (1f - feed) * 0.16f * k.neck;
        b.rings[0] = new AshoreBody.Ring(fromHere - way * (k.neckThick * 0.8f), k.neckThick * 1.5f, k.neckThick * 1.6f, k.collar, k.belly);
        b.rings[1] = new AshoreBody.Ring(fromHere + way * (long_ * 0.38f) + V(0f, 0f, curve), k.neckThick, k.neckThick * 1.05f, k.collar, k == Goose ? k.collar : k.belly);
        b.rings[2] = new AshoreBody.Ring(fromHere + way * (long_ * 0.75f) - V(0f, 0f, curve * 0.6f), k.neckThick * 0.82f, k.neckThick * 0.86f, k.crown, k == Goose ? k.collar : k.face);
        b.rings[3] = new AshoreBody.Ring(end2, k.head * 0.8f, k.head * 0.8f, k.crown, k.face);
        b.Tube(4, fine ? 7 : 5, false, false);
        float nose = Mathf.Lerp(Mathf.Lerp(-0.08f + 0.1f * alert, -1.15f, feed), p.climb, air) - 0.05f * scold;
        if (k == Gull) nose += p.own * 0.75f * ground;
        b.frame = root.At(end2, p.look, nose);
        float r = k.head;
        b.rings[0] = new AshoreBody.Ring(0f, r * 0.2f, -r * 0.95f, r * 0.55f, r * 0.55f, k.crown, k.crown);
        b.rings[1] = new AshoreBody.Ring(0f, r * 0.25f, -r * 0.1f, r * 0.95f, r * 1.02f, k.crown, k.face);
        b.rings[2] = new AshoreBody.Ring(0f, r * 0.12f, r * 0.75f, r * 0.55f, r * 0.72f, k.crown, k.face);
        b.Tube(3, fine ? 7 : 5);
        if (k == Puffin)
            for (int s = -1; s <= 1; s += 2)
                b.Kite(V(s * r * 0.55f, r * 0.2f, r * 0.9f), V(s * r * 0.99f, r * 0.85f, r * 0.15f), V(s * r * 0.8f, r * 0.3f, -r * 0.8f), V(s * r * 1.0f, -r * 0.35f, r * 0.1f), k.face, k.face * 0.8f);
        float gape = (k == Gull || k == Goose || k.comb > 0f ? p.own : 0f) * k.billDeep * 0.9f, d = k.billDeep;
        Vector3 base_ = V(0f, r * 0.1f, r * 1.05f), point = V(0f, r * 0.02f - d * 0.25f, r * 1.05f + k.bill);
        for (int s = -1; s <= 1; s += 2)
        {
            b.Face(base_ + V(0f, d, 0f), base_ + V(s * d * 0.45f, 0f, 0f), point + V(0f, gape, 0f), k.bill1, k.bill1, k.bill2);
            b.Face(base_ + V(s * d * 0.45f, 0f, 0f), base_ - V(0f, d, 0f), point - V(0f, gape, 0f), k.bill1, k.bill1, k.bill2);
            if (fine) b.Bead(V(s * r * 0.93f, r * 0.42f, r * 0.12f), r * 0.17f, Dark);
        }
        if (k.comb > 0f) Comb(b, k, r, fine);
        if (k == Lark) b.Kite(V(0f, r * 1.1f, r * 0.2f), V(-r * 0.3f, r * 1.3f, -r * 0.6f), V(0f, r * 1.9f, -r * 1.1f), V(r * 0.3f, r * 1.3f, -r * 0.6f), k.crown, k.back);
        if (k == Puffin && p.own > 0.5f)
            for (int s = -1; s <= 1; s += 2)
                for (int f = 0; f < 2; f++)
                {
                    float z = r * 1.15f + k.bill * (0.3f + 0.35f * f);
                    b.Kite(V(0f, -d * 0.2f, z), V(s * 0.03f, -0.008f, z + 0.007f), V(s * 0.062f, -0.03f, z), V(s * 0.03f, -0.022f, z - 0.007f), C(0.7f, 0.74f, 0.78f), C(0.3f, 0.36f, 0.42f));
                }

        b.frame = root;
        if (sit > 0.6f || air > 0.75f) return;
        for (int f = 0; f < 2; f++)
        {
            float s = f == 0 ? -1f : 1f, u = Mathf.Repeat(p.stride - f * 0.5f, 1f), put, lift = 0f;
            const float down = 0.62f;
            if (u < down) put = k.stride * (down * 0.5f - u);
            else
            {
                float t = (u - down) / (1f - down);
                put = k.stride * Mathf.Lerp(-down * 0.5f, down * 0.5f, t);
                lift = Mathf.Sin(t * Mathf.PI) * k.leg * 0.35f;
            }
            float hipY = middle - k.girth * 0.7f, across = s * g * 0.46f, at = k.tilt > 0.6f ? -k.length * 0.12f : -0.01f;
            var hip = V(across, Mathf.Max(hipY, k.leg * 0.7f), at);
            var foot = V(across * 0.9f, lift * walk + 0.004f, at + put * walk);
            var knee = Vector3.Lerp(hip, foot, 0.45f) - V(0f, 0f, k.leg * 0.16f);
            float thin = Mathf.Min(k.leg, 0.2f) * 0.055f + 0.002f, web = Mathf.Min(k.leg, 0.2f);
            b.Limb(hip, knee, foot, thin * 2f, thin * 1.1f, thin, fine ? 4 : 3, k.legs, k.legs);
            b.Face(foot, foot + V(-web * 0.2f - 0.006f, 0f, web * 0.32f + 0.012f), foot + V(web * 0.2f + 0.006f, 0f, web * 0.32f + 0.012f), k.legs, k.legs, k.legs);
        }
    }

    static Vector3 Local(in AshoreBody.Frame f, Vector3 world)
    {
        var d = world - f.at;
        return V(Vector3.Dot(d, f.x) / f.x.sqrMagnitude, Vector3.Dot(d, f.y) / f.y.sqrMagnitude, Vector3.Dot(d, f.z) / f.z.sqrMagnitude);
    }
}
