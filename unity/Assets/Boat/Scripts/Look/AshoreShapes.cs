using UnityEngine;

// The twelve animals' bodies from numbers (#246), each written into the one mesh in the pose it is in: few faces, a dark back over a pale belly, each told from its outline at 40 m. Fine is the body within a few steps, else a plainer one of the same outline. Metres, z ahead, y up from the ground under it. The four-legged and the crab here, the birds in AshoreShapesBirds, the rest in AshoreShapesSmall, those that live with people in AshoreShapesYard.
public static partial class AshoreShapes
{
    public const float FineTo = 22f;

    static Vector3 V(float x, float y, float z) => new(x, y, z);

    static Color C(float r, float g, float b) => new(r, g, b, 0f);

    static readonly Color Dark = C(0.012f, 0.011f, 0.01f), Horn = C(0.13f, 0.105f, 0.075f);

    public static float StrideOf(AshoreKind kind, bool running) => kind switch
    {
        AshoreKind.Goat => running ? 1.9f : 0.95f,
        AshoreKind.Deer => running ? 3.4f : 1.45f,
        AshoreKind.Rabbit => running ? 0.95f : 0.42f,
        AshoreKind.Goose => 0.46f,
        AshoreKind.Gull => 0.26f,
        AshoreKind.Puffin => 0.17f,
        AshoreKind.Lark => 0.09f,
        AshoreKind.Crab => 0.16f,
        AshoreKind.Seal => 0.75f,
        AshoreKind.Frog => 0.6f,
        AshoreKind.Dog => running ? 1.35f : 0.72f,
        AshoreKind.Cat => running ? 0.9f : 0.4f,
        AshoreKind.Pig => running ? 0.9f : 0.5f,
        AshoreKind.Sheep => running ? 1.5f : 0.8f,
        AshoreKind.Hen or AshoreKind.Cock => 0.22f,
        AshoreKind.Duck => 0.16f,
        AshoreKind.Flamingo => 0.7f,
        AshoreKind.Snail => 0.4f,
        AshoreKind.SeaLion => running ? 1.7f : 0.85f,
        _ => 1f,
    };

    public static void Put(AshoreBody b, in AshorePose p, Vector3 eye)
    {
        if (p.gone) return;
        float away = (p.at - eye).magnitude;
        bool fine = away < FineTo;
        var ahead = p.Ahead;
        var up = p.up.sqrMagnitude > 0.1f ? p.up.normalized : Vector3.up;
        var tilted = ahead - up * (Vector3.Dot(ahead, up) / Mathf.Max(up.y, 0.2f)) * (p.wings > 0.5f ? 0f : 1f);
        tilted.y = p.wings > 0.5f ? 0f : -(up.x * ahead.x + up.z * ahead.z) / Mathf.Max(up.y, 0.3f);
        var z = new Vector3(ahead.x, Mathf.Clamp(tilted.y, -0.9f, 0.9f), ahead.z).normalized;
        var x = new Vector3(ahead.z, 0f, -ahead.x);
        b.frame = new AshoreBody.Frame { at = p.at, x = x * p.size, y = Vector3.Cross(z, x) * p.size, z = z * p.size };
        switch (p.kind)
        {
            case AshoreKind.Goat: Goat(b, p, fine); break;
            case AshoreKind.Deer: Deer(b, p, fine); break;
            case AshoreKind.Rabbit: Rabbit(b, p, fine); break;
            case AshoreKind.Crab: Crab(b, p, fine); break;
            case AshoreKind.Gull: Bird(b, p, Gull, fine); break;
            case AshoreKind.Goose: Bird(b, p, Goose, fine); break;
            case AshoreKind.Puffin: Bird(b, p, Puffin, fine); break;
            case AshoreKind.Lark: Bird(b, p, Lark, fine); break;
            case AshoreKind.FruitBat: Bat(b, p, fine); break;
            case AshoreKind.Frog: Frog(b, p, fine); break;
            case AshoreKind.Firefly: Spark(b, p, away); break;
            case AshoreKind.Seal: Seal(b, p, fine); break;
            case AshoreKind.Dog: Dog(b, p, fine); break;
            case AshoreKind.Cat: Cat(b, p, fine); break;
            case AshoreKind.Pig: Pig(b, p, fine); break;
            case AshoreKind.Sheep: Sheep(b, p, fine); break;
            case AshoreKind.Hen: Bird(b, p, HenOf(p.tint), fine); break;
            case AshoreKind.Cock: Bird(b, p, Cock, fine); break;
            case AshoreKind.Duck: Bird(b, p, Duck, fine); break;
            case AshoreKind.Flamingo: Bird(b, p, Flamingo, fine); break;
            case AshoreKind.Snail: Snail(b, p, fine); break;
            case AshoreKind.SeaLion: SeaLion(b, p, fine); break;
        }
        b.frame = AshoreBody.Frame.Still;
    }

    sealed class Beast
    {
        public float hip, half, chestWide, chestHigh, waistWide, waistHigh, rumpWide, rumpHigh, neck, neckThick, head, headThick, leg, shank, neckUp;
        public float walks, runs;
    }

    static readonly Beast GoatBody = new()
    {
        hip = 0.62f, half = 0.33f, chestWide = 0.135f, chestHigh = 0.2f, waistWide = 0.185f, waistHigh = 0.205f, rumpWide = 0.125f, rumpHigh = 0.17f, neck = 0.4f, neckThick = 0.083f,
        head = 0.285f, headThick = 0.077f, leg = 0.072f, shank = 0.027f, neckUp = 0.95f, walks = 0.95f, runs = 1.9f,
    };

    static readonly Beast DeerBody = new()
    {
        hip = 1.0f, half = 0.52f, chestWide = 0.17f, chestHigh = 0.27f, waistWide = 0.175f, waistHigh = 0.22f, rumpWide = 0.165f, rumpHigh = 0.22f, neck = 0.78f, neckThick = 0.1f,
        head = 0.34f, headThick = 0.082f, leg = 0.088f, shank = 0.024f, neckUp = 1.0f, walks = 1.45f, runs = 3.4f,
    };

    static readonly float[] WalkPhase = { 0f, 0.5f, 0.75f, 0.25f }, RunPhase = { 0f, 0.12f, 0.5f, 0.6f };

    static AshoreBody.Frame FourLegs(AshoreBody b, in AshorePose p, Beast k, Color back, Color belly, Color leg, Color sock, bool fine)
    {
        int sides = fine ? 8 : 5;
        float run = Mathf.Clamp01(p.go - 1f), walk = Mathf.Clamp01(p.go), turn = p.stride * Mathf.PI * 2f, lie = p.rest, rears = k == GoatBody ? Mathf.Clamp01(p.climb) : 0f;
        float rock = run * 0.13f * Mathf.Sin(turn + 0.7f) + 0.1f * Mathf.Clamp01(p.bow) * (1f - walk), bob = walk * (1f - run) * 0.012f * Mathf.Cos(turn * 2f) + run * 0.09f * Mathf.Max(0f, Mathf.Sin(turn - 0.9f));
        float mid = k.hip + k.chestHigh * 0.35f + bob - lie * (k.hip - k.waistHigh * 0.52f);
        float h = k.half, stood = rears * 1.02f, hinge = mid;
        rock -= stood;
        mid += Mathf.Sin(stood) * h * 0.98f;
        float forward = (Mathf.Cos(stood) - 1f) * h * 0.98f;
        var root = b.frame;
        b.frame = root.At(V(0f, mid, forward), 0f, -rock);
        float breathe = 1f + 0.012f * Mathf.Sin(p.beat);
        b.rings[0] = new AshoreBody.Ring(0f, k.rumpHigh * 0.25f, -h * 1.3f, k.rumpWide * 0.5f, k.rumpHigh * 0.5f, back, belly);
        b.rings[1] = new AshoreBody.Ring(0f, k.rumpHigh * 0.14f, -h * 1.02f, k.rumpWide * 0.97f, k.rumpHigh * 0.98f, back, belly);
        b.rings[2] = new AshoreBody.Ring(0f, 0f, -h * 0.4f, k.waistWide * 0.96f * breathe, k.waistHigh * breathe, back, belly);
        b.rings[3] = new AshoreBody.Ring(0f, -k.waistHigh * 0.12f, h * 0.15f, k.waistWide * breathe, k.waistHigh * 1.1f * breathe, back, belly);
        b.rings[4] = new AshoreBody.Ring(0f, 0f, h * 0.72f, k.chestWide * 1.05f, k.chestHigh, back, belly);
        b.rings[5] = new AshoreBody.Ring(0f, k.chestHigh * 0.22f, h * 1.1f, k.chestWide * 0.62f, k.chestHigh * 0.66f, back, belly);
        b.Tube(6, sides);
        var trunk = b.frame;

        for (int f = 0; f < 4; f++)
        {
            bool fore = f < 2;
            float side = f % 2 == 0 ? -1f : 1f, phase = Mathf.Lerp(WalkPhase[f], RunPhase[f], run), down = Mathf.Lerp(0.64f, 0.36f, run), stride = Mathf.Lerp(k.walks, k.runs, run);
            float u = Mathf.Repeat(p.stride - phase, 1f), put, lift = 0f;
            if (u < down) put = stride * (down * 0.5f - u);
            else
            {
                float t = (u - down) / (1f - down);
                put = stride * Mathf.Lerp(-down * 0.5f, down * 0.5f, t * t * (3f - 2f * t));
                lift = Mathf.Sin(t * Mathf.PI) * Mathf.Lerp(0.11f, 0.26f, run) * k.hip;
            }
            put = Mathf.Clamp(put * walk, -k.hip * 0.62f, k.hip * 0.62f);
            float hipZ = fore ? h * 0.8f : -h * 0.98f, wide = (fore ? k.chestWide : k.rumpWide) * 0.66f;
            var hip = V(side * wide, mid + (fore ? -k.chestHigh * 0.3f : -k.rumpHigh * 0.12f) + rock * (fore ? -h : h), hipZ);
            if (rears > 0f) hip = fore ? Local(root, trunk.Put(V(side * wide, -k.chestHigh * 0.3f, h * 0.8f))) : V(side * wide, hinge - k.rumpHigh * 0.12f, hipZ);
            var stands = V(side * wide * 0.85f, lift * walk, hipZ + put + (fore ? 0.02f : -0.05f * k.hip));
            var folded = V(side * wide * (fore ? 0.75f : 1.7f), k.shank, hipZ + (fore ? 0.02f : 0.42f) * k.hip);
            var foot = Vector3.Lerp(stands, folded, lie);
            if (fore && rears > 0f) foot = Vector3.Lerp(foot, hip + V(0f, -0.4f + 0.05f * side * Mathf.Sin(p.beat * 1.1f), 0.52f + 0.07f * side) * k.hip, rears);
            float reach = k.hip * (k == GoatBody && !fore ? 0.6f : 0.56f);
            var knee = AshoreBody.Knee(hip, foot, reach, reach, V(side * 0.25f * lie, 0f, fore ? 1f : -1f));
            if (fore) knee = Vector3.Lerp(knee, V(side * wide * 1.1f, k.shank * 1.5f, hipZ + 0.33f * k.hip), lie);
            knee.y = Mathf.Max(knee.y, k.shank);
            b.frame = root;
            if (!fine)
            {
                b.Limb(hip, knee, foot, k.leg * 1.05f, k.leg * 0.42f, k.shank, 3, leg, sock);
                continue;
            }
            b.rings[0] = new AshoreBody.Ring(hip + V(0f, 0.05f * k.hip, 0f), k.leg * 0.8f, k.leg * (fore ? 1.1f : 1.5f), leg, leg);
            b.rings[1] = new AshoreBody.Ring(Vector3.Lerp(hip, knee, 0.55f), k.leg * 0.6f, k.leg * (fore ? 0.7f : 0.92f), leg, leg);
            b.rings[2] = new AshoreBody.Ring(knee, k.shank * 1.35f, k.shank * 1.6f, leg, leg);
            b.rings[3] = new AshoreBody.Ring(Vector3.Lerp(knee, foot, 0.85f), k.shank * 0.85f, k.shank * 0.9f, sock, sock);
            b.rings[4] = new AshoreBody.Ring(foot + V(0f, k.shank * 0.6f, k.shank * (0.4f - (fore ? 1.4f : 0f) * lie)), k.shank * 1.2f, k.shank * 1.4f, Dark, Dark);
            b.Tube(5, 5, false, true);
        }

        float graze = Mathf.Clamp01(p.bow), alert = Mathf.Clamp01(-p.bow);
        var from = V(0f, k.chestHigh * Mathf.Lerp(0.38f, 0.02f, graze), h * Mathf.Lerp(1.02f, 1.1f, graze));
        float needs = Mathf.Asin(Mathf.Clamp((mid + from.y - k.head * 0.9f) / k.neck, 0.1f, 0.8f));
        float pitch = Mathf.Lerp(Mathf.Lerp(k.neckUp - 0.25f * run - 0.25f * (1f - run) * walk * 0.6f, k.neckUp + 0.38f, alert), -needs, graze) - rock - 1.75f * rears;
        float reaches = k.neck * Mathf.Lerp(0.72f, 1.18f, graze);
        float nod = walk * (1f - run) * 0.05f * Mathf.Sin(turn * 2f + 1f);
        b.frame = trunk;
        var way = V(Mathf.Sin(p.look * 0.45f) * Mathf.Cos(pitch), Mathf.Sin(pitch + nod), Mathf.Cos(p.look * 0.45f) * Mathf.Cos(pitch));
        var poll = from + way * reaches;
        b.rings[0] = new AshoreBody.Ring(from - way * (k.neckThick * 0.9f) - V(0f, k.neckThick * 0.3f, 0f), k.neckThick * 1.2f, k.neckThick * 1.75f, back, belly);
        b.rings[1] = new AshoreBody.Ring(from + way * (reaches * 0.45f), k.neckThick * 0.78f, k.neckThick * 1.05f, back, belly);
        b.rings[2] = new AshoreBody.Ring(poll, k.neckThick * 0.6f, k.neckThick * 0.72f, back, belly);
        b.Tube(3, fine ? 7 : 5, false, false);
        float face = Mathf.Lerp(-0.42f + 0.3f * alert - 0.2f * run, -1.25f, graze) - 0.6f * rears;
        var skull = trunk.At(poll, p.look, face);
        b.frame = skull;
        return trunk;
    }

    static void Muzzle(AshoreBody b, Beast k, Color back, Color belly, Color nose, bool fine, float blunt)
    {
        float t = k.headThick, l = k.head;
        b.rings[0] = new AshoreBody.Ring(0f, 0f, -t * 0.7f, t * 0.62f, t * 0.72f, back, back);
        b.rings[1] = new AshoreBody.Ring(0f, t * 0.05f, l * 0.18f, t * 0.86f, t * 1.02f, back, belly);
        b.rings[2] = new AshoreBody.Ring(0f, -t * 0.12f, l * 0.55f, t * 0.56f, t * 0.72f, back, belly);
        b.rings[3] = new AshoreBody.Ring(0f, -t * 0.22f, l * 0.88f, t * 0.46f * blunt, t * 0.5f * blunt, nose, nose);
        b.Tube(4, fine ? 7 : 5);
        if (!fine) return;
        b.Bead(V(t * 0.72f, t * 0.36f, l * 0.24f), t * 0.17f, Dark);
        b.Bead(V(-t * 0.72f, t * 0.36f, l * 0.24f), t * 0.17f, Dark);
    }

    static void Ear(AshoreBody b, Vector3 root, Vector3 way, float length, float wide, Color outside, Color inside, float turned = 0f)
    {
        var side = Vector3.Cross(way, V(turned, 0.4f, 1f)).normalized * (wide * 0.5f);
        var mid = root + way * (length * 0.5f);
        b.Kite(root, mid - side, root + way * length, mid + side, inside, outside);
    }

    static readonly Color[] GoatBack = { C(0.36f, 0.32f, 0.26f), C(0.13f, 0.075f, 0.038f), C(0.03f, 0.027f, 0.026f), C(0.21f, 0.14f, 0.08f) };
    static readonly Color[] GoatBelly = { C(0.42f, 0.39f, 0.33f), C(0.26f, 0.2f, 0.13f), C(0.14f, 0.12f, 0.1f), C(0.055f, 0.036f, 0.024f) };

    static void Goat(AshoreBody b, in AshorePose p, bool fine)
    {
        int coat = Mathf.Min(3, (int)(p.tint * 4f));
        Color back = GoatBack[coat], belly = GoatBelly[coat];
        var trunk = FourLegs(b, p, GoatBody, back, belly, coat == 3 ? belly : back, coat == 0 ? C(0.3f, 0.26f, 0.2f) : C(0.05f, 0.04f, 0.032f), fine);
        var k = GoatBody;
        Muzzle(b, k, coat == 1 ? C(0.3f, 0.25f, 0.18f) : back, belly, coat == 2 ? C(0.09f, 0.08f, 0.07f) : C(0.2f, 0.16f, 0.12f), fine, 1f);
        float long_ = Mathf.Lerp(0.22f, 0.38f, Mathf.Repeat(p.tint * 7.3f, 1f));
        for (int s = -1; s <= 1; s += 2)
        {
            for (int r = 0; r < 4; r++)
            {
                float t = r / 3f, a = t * 1.9f;
                b.rings[r] = new AshoreBody.Ring(V(s * (0.026f + 0.075f * t * long_ * 2f), 0.055f + Mathf.Sin(a) * long_ * 0.62f, 0.02f - (1f - Mathf.Cos(a)) * long_ * 0.62f), Mathf.Lerp(0.023f, 0.006f, t), Mathf.Lerp(0.032f, 0.007f, t), Horn, Horn * 0.7f);
            }
            b.Tube(4, fine ? 4 : 3);
            float flick = 0.25f * Mathf.Max(0f, Mathf.Sin(p.beat * 1.7f + s) - 0.8f) * 5f;
            Ear(b, V(s * 0.055f, 0.03f, 0f), V(s, 0.05f + flick, -0.25f).normalized, 0.135f, 0.055f, back, C(0.25f, 0.14f, 0.11f));
        }
        if (coat != 1 || fine) b.Kite(V(0f, -0.055f, 0.13f), V(-0.018f, -0.11f, 0.12f), V(0f, -0.19f, 0.1f), V(0.018f, -0.11f, 0.15f), belly * 0.8f, belly);
        b.frame = trunk;
        float wag = Mathf.Sin(p.beat * 5f) * 0.02f * Mathf.Max(0f, Mathf.Sin(p.beat * 0.6f));
        b.Kite(V(0f, 0.13f, -0.42f), V(-0.03f + wag, 0.19f, -0.47f), V(wag * 2f, 0.26f, -0.48f), V(0.03f + wag, 0.17f, -0.46f), back, belly);
    }

    static void Deer(AshoreBody b, in AshorePose p, bool fine)
    {
        Color back = Color.Lerp(C(0.17f, 0.075f, 0.032f), C(0.12f, 0.062f, 0.034f), p.tint), belly = C(0.27f, 0.19f, 0.12f), rump = C(0.47f, 0.36f, 0.23f);
        bool stag = p.own > 0.5f;
        var trunk = FourLegs(b, p, DeerBody, back, belly, back, C(0.15f, 0.1f, 0.065f), fine);
        Muzzle(b, DeerBody, back, C(0.2f, 0.13f, 0.08f), C(0.05f, 0.035f, 0.03f), fine, 0.9f);
        for (int s = -1; s <= 1; s += 2)
        {
            float flick = Mathf.Max(0f, Mathf.Sin(p.beat * 1.3f + s * 1.1f) - 0.75f);
            Ear(b, V(s * 0.055f, 0.05f, -0.02f), V(s, 0.75f - flick, -0.3f).normalized, 0.22f, 0.095f, back, C(0.33f, 0.24f, 0.18f));
            if (!stag) continue;
            for (int r = 0; r < 5; r++)
            {
                float t = r / 4f;
                b.rings[r] = new AshoreBody.Ring(V(s * (0.035f + 0.34f * Mathf.Sin(t * 2.1f)), 0.07f + 0.78f * t, -0.06f - 0.3f * Mathf.Sin(t * 2.6f)), Mathf.Lerp(0.024f, 0.006f, t), Mathf.Lerp(0.024f, 0.006f, t), Horn, Horn * 0.8f);
            }
            b.Tube(5, fine ? 5 : 3);
            for (int r = 0; r < 4; r++)
            {
                float t = (r + 0.25f) / 4f;
                var on = V(s * (0.035f + 0.34f * Mathf.Sin(t * 2.1f)), 0.07f + 0.78f * t, -0.06f - 0.3f * Mathf.Sin(t * 2.6f));
                var tine = V(s * (r == 3 ? -0.05f : 0.07f), 0.11f + 0.03f * r, 0.21f - 0.045f * r);
                b.Limb(on, on + tine * 0.5f, on + tine, 0.017f, 0.012f, 0.004f, 3, Horn, Horn * 1.7f);
            }
        }
        b.frame = trunk;
        for (int s = -1; s <= 1; s += 2) b.Kite(V(0f, 0.2f, -0.665f), V(s * 0.115f, 0.13f, -0.61f), V(s * 0.075f, -0.09f, -0.645f), V(0f, -0.03f, -0.705f), rump, rump);
        b.Kite(V(0f, 0.21f, -0.66f), V(-0.026f, 0.13f, -0.715f), V(0f, 0.04f, -0.735f), V(0.026f, 0.13f, -0.715f), C(0.33f, 0.2f, 0.1f), rump);
    }

    static void Rabbit(AshoreBody b, in AshorePose p, bool fine)
    {
        Color back = Color.Lerp(C(0.16f, 0.115f, 0.07f), C(0.11f, 0.088f, 0.066f), p.tint), belly = C(0.4f, 0.36f, 0.3f), nape = C(0.24f, 0.13f, 0.06f);
        float hop = Mathf.Repeat(p.stride, 1f), go = Mathf.Clamp01(p.go), run = Mathf.Clamp01(p.go - 1f), flat = p.rest, up = Mathf.Clamp01(-p.bow) * (1f - go) * (1f - flat);
        float air = 4f * hop * (1f - hop), arc = air * Mathf.Lerp(0.05f, 0.15f, run) * go, stretch = go * (0.5f - 0.5f * Mathf.Cos(hop * Mathf.PI * 2f)), pitch = go * Mathf.Cos(hop * Mathf.PI) * 0.32f + up * 1.02f;
        var root = b.frame;
        b.frame = root.At(V(0f, 0.088f + arc - 0.03f * flat + 0.055f * up, -0.02f), 0f, pitch);
        float l = Mathf.Lerp(1f, 1.32f, Mathf.Max(stretch, flat * 0.75f)), h = Mathf.Lerp(1.12f, 0.8f, Mathf.Max(stretch * 0.8f, flat));
        int sides = fine ? 8 : 5;
        b.rings[0] = new AshoreBody.Ring(0f, -0.005f, -0.155f * l, 0.036f, 0.045f, back, belly);
        b.rings[1] = new AshoreBody.Ring(0f, 0.018f * h, -0.1f * l, 0.075f, 0.092f * h, back, belly);
        b.rings[2] = new AshoreBody.Ring(0f, 0.016f * h, -0.02f * l, 0.074f, 0.09f * h, back, belly);
        b.rings[3] = new AshoreBody.Ring(0f, 0.004f, 0.075f * l, 0.054f, 0.066f * h, nape, belly);
        b.rings[4] = new AshoreBody.Ring(0f, 0.02f, 0.125f * l, 0.034f, 0.04f, nape, belly);
        b.Tube(5, sides);
        var trunk = b.frame;
        float show = Mathf.Max(run, go * 0.6f);
        b.Bead(V(0f, 0.045f + 0.05f * show, -0.175f * l), Mathf.Lerp(0.024f, 0.043f, show), C(0.72f, 0.7f, 0.66f));
        for (int s = -1; s <= 1; s += 2)
        {
            float kick = go * Mathf.Sin(hop * Mathf.PI * 2f + 0.6f);
            var haunch = V(s * 0.052f, -0.012f, -0.075f * l);
            var toe = V(s * 0.06f, -0.085f - 0.005f * (1f - go) + 0.03f * air * go, -0.02f - 0.13f * kick * (0.5f + run));
            toe.y = Mathf.Lerp(toe.y, -0.055f, flat);
            b.Limb(haunch, V(s * 0.068f, -0.045f, haunch.z + 0.055f - 0.05f * kick), toe, 0.052f, 0.026f, 0.013f, fine ? 5 : 3, back, belly);
            var paw = V(s * 0.026f, -0.088f + 0.05f * up, 0.105f * l + 0.07f * kick * go + 0.03f * flat);
            b.Limb(V(s * 0.034f, -0.015f, 0.075f * l), Vector3.Lerp(V(s * 0.034f, -0.015f, 0.075f * l), paw, 0.5f) + V(0f, 0f, -0.012f), paw, 0.022f, 0.014f, 0.01f, 3, back, belly);
        }
        float graze = Mathf.Clamp01(p.bow) * (1f - go), nibble = graze * 0.012f * Mathf.Sin(p.beat * 9f);
        b.frame = trunk.At(V(0f, Mathf.Lerp(0.052f, -0.022f, graze) - 0.025f * flat, 0.145f * l), p.look, Mathf.Lerp(-0.12f, -0.85f, graze) - pitch * 0.8f);
        b.rings[0] = new AshoreBody.Ring(0f, 0f, -0.035f, 0.024f, 0.028f, nape, nape);
        b.rings[1] = new AshoreBody.Ring(0f, 0.01f, 0.005f, 0.037f, 0.043f, back, belly);
        b.rings[2] = new AshoreBody.Ring(0f, 0f, 0.04f, 0.027f, 0.031f, back, belly);
        b.rings[3] = new AshoreBody.Ring(0f, -0.005f + nibble, 0.058f, 0.013f, 0.016f, belly, belly);
        b.Tube(4, fine ? 7 : 5);
        float back_ = Mathf.Max(flat, run * 0.9f);
        for (int s = -1; s <= 1; s += 2)
        {
            float twitch = 0.3f * Mathf.Max(0f, Mathf.Sin(p.beat * 1.9f + s * 1.4f) - 0.85f) * 6f;
            var way = Vector3.Lerp(V(s * 0.22f + s * twitch, 1f, -0.08f), V(s * 0.16f, 0.28f, -1f), back_).normalized;
            Ear(b, V(s * 0.018f, 0.04f, -0.012f), way, 0.115f, 0.046f, back, C(0.3f, 0.17f, 0.13f), s * 1.6f);
            if (fine) b.Bead(V(s * 0.034f, 0.019f, 0.016f), 0.0085f, Dark);
        }
    }

    static void Crab(AshoreBody b, in AshorePose p, bool fine)
    {
        Color shell = Color.Lerp(C(0.36f, 0.07f, 0.025f), C(0.2f, 0.045f, 0.06f), p.tint), under = C(0.5f, 0.36f, 0.22f), claw = C(0.62f, 0.27f, 0.1f);
        float low = p.rest, high = Mathf.Lerp(0.05f, 0.022f, low) + 0.004f * Mathf.Sin(p.stride * Mathf.PI * 4f) * Mathf.Clamp01(p.go), raised = Mathf.Clamp01(p.own);
        var root = b.frame;
        b.frame = root.At(V(0f, high, 0f), 0f, raised * 0.35f, 0f);
        int sides = fine ? 8 : 6;
        b.rings[0] = new AshoreBody.Ring(0f, 0f, -0.045f, 0.035f, 0.013f, shell, under);
        b.rings[1] = new AshoreBody.Ring(0f, 0.007f, -0.018f, 0.064f, 0.026f, shell, under);
        b.rings[2] = new AshoreBody.Ring(0f, 0.008f, 0.02f, 0.072f, 0.027f, shell * 0.85f, under);
        b.rings[3] = new AshoreBody.Ring(0f, 0.003f, 0.044f, 0.05f, 0.015f, shell, under);
        b.Tube(4, sides);
        for (int s = -1; s <= 1; s += 2)
        {
            if (fine) b.Limb(V(s * 0.02f, 0.02f, 0.04f), V(s * 0.022f, 0.038f, 0.045f), V(s * 0.023f, 0.052f, 0.046f), 0.0035f, 0.0035f, 0.0035f, 3, under, under);
            b.Bead(V(s * 0.023f, 0.055f, 0.046f), 0.0075f, Dark);
            bool big = s > 0;
            float size = big ? 1f : 0.55f, lift = raised * (big ? 0.085f : 0.06f) + (big ? Mathf.Max(0f, Mathf.Sin(p.beat * 2f)) * 0.03f * (1f - Mathf.Clamp01(p.go)) * (1f - low) : 0f);
            var elbow = V(s * 0.085f, 0.004f + lift * 0.4f, 0.055f);
            var hand = V(s * Mathf.Lerp(0.045f, 0.07f, raised), -0.004f + lift, 0.09f);
            b.Limb(V(s * 0.05f, 0f, 0.035f), elbow, hand, 0.012f * size, 0.012f * size, 0.014f * size, fine ? 4 : 3, shell, claw);
            var grip = V(-s * 0.35f, 0.25f + raised * 0.8f, 1f).normalized;
            float gape = 0.012f + 0.016f * raised * Mathf.Max(0.3f, Mathf.Sin(p.beat * 5f));
            b.rings[0] = new AshoreBody.Ring(hand, 0.013f * size, 0.017f * size, claw, claw);
            b.rings[1] = new AshoreBody.Ring(hand + grip * (0.022f * size), 0.017f * size, 0.027f * size, claw, claw);
            b.rings[2] = new AshoreBody.Ring(hand + grip * (0.062f * size) + V(0f, gape * size, 0f), 0.005f, 0.006f, C(0.75f, 0.6f, 0.45f), claw);
            b.Tube(3, fine ? 5 : 4);
            b.Kite(hand + grip * (0.015f * size) - V(0f, 0.012f * size, 0f), hand + grip * (0.04f * size) - V(0.006f, gape * size, 0f), hand + grip * (0.066f * size) - V(0f, gape * 0.4f * size, 0f), hand + grip * (0.035f * size) + V(0.006f, 0f, 0f), claw, C(0.75f, 0.6f, 0.45f));
            b.frame = root;
            for (int l = 0; l < 4; l++)
            {
                float around = Mathf.Lerp(0.65f, -0.85f, l / 3f), step = p.stride * Mathf.PI * 2f + l * Mathf.PI + (s > 0 ? 0f : 0.6f), go = Mathf.Clamp01(p.go);
                var out_ = V(s * Mathf.Cos(around), 0f, Mathf.Sin(around));
                var hip = V(s * 0.05f, high, 0.03f - l * 0.021f);
                var foot = hip + out_ * 0.105f + V(Mathf.Cos(step) * 0.024f * go, 0f, 0f);
                foot.y = Mathf.Max(0f, Mathf.Sin(step)) * 0.02f * go;
                var knee = Vector3.Lerp(hip, foot, 0.5f) + V(0f, Mathf.Lerp(0.038f, 0.02f, low), 0f);
                knee.y = Mathf.Max(knee.y, high + 0.012f);
                if (fine) b.Limb(hip, knee, foot, 0.009f, 0.0075f, 0.003f, 3, shell, under);
                else
                {
                    b.Face(hip, knee, knee + V(0f, -0.012f, 0f), shell, shell, shell);
                    b.Face(knee + V(0f, 0f, 0.006f), foot, knee - V(0f, 0f, 0.006f), shell, under, shell);
                }
            }
            b.frame = root.At(V(0f, high, 0f), 0f, raised * 0.35f, 0f);
        }
    }
}
