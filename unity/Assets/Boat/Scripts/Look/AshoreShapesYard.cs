using UnityEngine;

// The animals that live with people (#99, -village-animals): the four-legged ones (dog, cat, pig, sheep) from one builder whose two ends go down and up by themselves (AshorePose.fore and hind), because that is how a dog gets up, over a spine that bends and rolls into the ways they lie (Lays: like a sphinx, on a hip with the chin on a paw, flat on a side, curled); the hen, the cock, the duck and the flamingo as rows for the birds' builder with a comb and plumes; and the giant snail. Metres, z ahead, y up from the ground under it. Own is the dog's and the cat's tail, the cock's and the hen's open bill, the snail's horns drawn in.
public static partial class AshoreShapes
{
    sealed class Four
    {
        public float hip, half, chestWide, chestHigh, waistWide, waistHigh, rumpWide, rumpHigh, neck, neckThick, neckUp, leg, shank, paw, walks, runs, head;
        public bool kneels, tucks;
        public float stubby;
    }

    static readonly Four DogBody = new() { hip = 0.39f, half = 0.25f, chestWide = 0.1f, chestHigh = 0.138f, waistWide = 0.082f, waistHigh = 0.088f, rumpWide = 0.088f, rumpHigh = 0.1f, neck = 0.135f, neckThick = 0.069f, neckUp = 0.66f, leg = 0.053f, shank = 0.024f, paw = 0.036f, walks = 0.72f, runs = 1.35f, head = 0.215f };

    static readonly Four CatBody = new() { hip = 0.215f, half = 0.135f, chestWide = 0.046f, chestHigh = 0.058f, waistWide = 0.05f, waistHigh = 0.058f, rumpWide = 0.048f, rumpHigh = 0.06f, neck = 0.07f, neckThick = 0.034f, neckUp = 0.5f, leg = 0.03f, shank = 0.0135f, paw = 0.021f, walks = 0.4f, runs = 0.9f, head = 0.07f, tucks = true };

    static readonly Four PigBody = new() { hip = 0.33f, half = 0.27f, chestWide = 0.145f, chestHigh = 0.168f, waistWide = 0.165f, waistHigh = 0.19f, rumpWide = 0.14f, rumpHigh = 0.165f, neck = 0.1f, neckThick = 0.125f, neckUp = 0.02f, leg = 0.06f, shank = 0.027f, paw = 0.034f, walks = 0.5f, runs = 0.9f, head = 0.27f, stubby = 0.4f };

    static readonly Four SheepBody = new() { hip = 0.47f, half = 0.32f, chestWide = 0.19f, chestHigh = 0.235f, waistWide = 0.215f, waistHigh = 0.25f, rumpWide = 0.19f, rumpHigh = 0.23f, neck = 0.25f, neckThick = 0.105f, neckUp = 0.7f, leg = 0.052f, shank = 0.02f, paw = 0.024f, walks = 0.8f, runs = 1.5f, head = 0.22f, kneels = true };

    sealed class Lay
    {
        public float bend, yaw, rollFore, rollHind, tail, tailCurl;
        public Vector3 poll, face;
        public Vector3[] knees, feet;
    }

    public const int Sphinx = 0, OnAHip = 1, FlatOut = 2, Curled = 3, OnTheBack = 4;

    static readonly Lay[] Lays =
    {
        null,
        new()
        {
            bend = 0.95f, yaw = 0.1f, rollFore = 0.22f, rollHind = 1.12f, tail = 0.35f, tailCurl = 0.42f, poll = V(0.16f, 0.235f, 1.02f), face = V(0.42f, -0.1f, 0.12f),
            knees = new[] { V(-0.17f, 0.09f, 0.32f), V(0.27f, 0.09f, 0.36f), V(0.42f, 0.09f, -0.2f), V(0.36f, 0.27f, -0.3f) },
            feet = new[] { V(-0.02f, 0.06f, 0.96f), V(0.3f, 0.06f, 0.72f), V(0.74f, 0.06f, -0.12f), V(0.6f, 0.08f, -0.52f) },
        },
        new()
        {
            bend = 0.62f, yaw = 0f, rollFore = 1.3f, rollHind = 1.38f, tail = 0.35f, tailCurl = 0.3f, poll = V(0.1f, 0.17f, 0.98f), face = V(0.62f, -0.05f, 1.15f),
            knees = new[] { V(0.36f, 0.07f, 0.66f), V(0.42f, 0.17f, 0.42f), V(0.46f, 0.08f, -0.08f), V(0.5f, 0.22f, -0.26f) },
            feet = new[] { V(0.7f, 0.06f, 0.86f), V(0.68f, 0.1f, 0.2f), V(0.84f, 0.06f, -0.3f), V(0.72f, 0.1f, -0.62f) },
        },
        new()
        {
            bend = 2.75f, yaw = 0.1f, rollFore = 0.42f, rollHind = 0.75f, tail = 0.35f, tailCurl = 0.5f, poll = V(0.62f, 0.2f, 0.42f), face = V(2.55f, -0.12f, 0.3f),
            knees = new[] { V(0.05f, 0.1f, 0.2f), V(0.28f, 0.12f, 0.3f), V(0.3f, 0.12f, -0.1f), V(0.42f, 0.22f, -0.22f) },
            feet = new[] { V(0.34f, 0.05f, 0.1f), V(0.5f, 0.06f, 0.16f), V(0.52f, 0.05f, -0.06f), V(0.62f, 0.08f, -0.05f) },
        },
        new()
        {
            bend = 0.5f, yaw = 0f, rollFore = 2.45f, rollHind = 2.7f, tail = 0.2f, tailCurl = 0.2f, poll = V(0.2f, 0.17f, 1.02f), face = V(0.6f, 0.06f, 2.3f),
            knees = new[] { V(0.27f, 0.66f, 0.36f), V(-0.06f, 0.72f, 0.42f), V(0.44f, 0.52f, -0.36f), V(-0.3f, 0.6f, -0.34f) },
            feet = new[] { V(0.3f, 0.6f, 0.68f), V(0.02f, 0.68f, 0.74f), V(0.5f, 0.74f, -0.72f), V(-0.32f, 0.84f, -0.7f) },
        },
    };

    static readonly float[] AlongTrunk = { -1.3f, -1.04f, -0.55f, -0.05f, 0.42f, 0.82f, 1.14f };

    struct Bones
    {
        public AshoreBody.Frame rump, skull;
        public float settled, tail, tailCurl;
    }

    static Bones Ends(AshoreBody b, in AshorePose p, Four k, Color back, Color belly, Color leg, Color foot_, bool fine)
    {
        var root = b.frame;
        float fore = p.fore, hind = p.hind, run = Mathf.Clamp01(p.go - 1f), walk = Mathf.Clamp01(p.go), turn = p.stride * Mathf.PI * 2f;
        var lay = Lays[Mathf.Abs(p.lies)];
        float settled = lay != null ? Mathf.Clamp01(p.roll) : 0f, m = p.lies < 0 ? -1f : 1f, dozes = settled * Mathf.Clamp01(p.bow);
        float rollFore = lay != null ? lay.rollFore * settled : 0f, rollHind = lay != null ? lay.rollHind * settled : 0f, bend = lay != null ? lay.bend * settled * m : 0f, yaw = lay != null ? lay.yaw * settled * m : 0f;
        float bob = walk * (1f - run) * 0.02f * k.hip * Mathf.Cos(turn * 2f) + run * 0.1f * k.hip * Mathf.Max(0f, Mathf.Sin(turn));
        float downFore = Mathf.Lerp(k.chestHigh * 0.92f, k.chestWide * 0.98f, Mathf.Sin(rollFore)), downHind = Mathf.Lerp(k.rumpHigh * 0.95f, k.rumpWide, Mathf.Sin(rollHind));
        float foreY = Mathf.Lerp(k.hip, downFore, fore) + bob, hindY = Mathf.Lerp(k.hip * 1.02f, downHind, hind) + bob, length = k.half * 2f, rise = Mathf.Clamp(foreY - hindY, -length * 0.8f, length * 0.86f);
        float foreZ = k.half, hindZ = foreZ - Mathf.Sqrt(length * length - rise * rise), pitch = Mathf.Asin(rise / length), breathe = 1f + (p.hind > 0.5f ? 0.034f : 0.022f) * Mathf.Sin(p.beat * 1.6f);
        var middle = V(0f, (foreY + hindY) * 0.5f, (foreZ + hindZ) * 0.5f);
        float h = k.half, sits = hind * (1f - fore), arch = 0.3f * k.waistHigh * (1f - hind) + 0.3f * k.waistHigh * sits;
        AshoreBody.Frame Spine(float s)
        {
            float a = yaw + bend * s * 0.5f, roll = Mathf.Lerp(rollHind, rollFore, Mathf.Clamp01(s * 0.5f + 0.5f)) * m, half = Mathf.Abs(bend) > 0.02f ? 2f / bend : 0f;
            var flat = half != 0f ? V(half * (Mathf.Cos(yaw) - Mathf.Cos(a)), 0f, half * (Mathf.Sin(a) - Mathf.Sin(yaw))) : V(Mathf.Sin(yaw) * s, 0f, Mathf.Cos(yaw) * s);
            var at = middle + flat * (h * Mathf.Cos(pitch)) + V(0f, Mathf.Sin(pitch) * h * s, 0f);
            Vector3 side = V(Mathf.Cos(a), 0f, -Mathf.Sin(a)), ahead = V(Mathf.Sin(a) * Mathf.Cos(pitch), Mathf.Sin(pitch), Mathf.Cos(a) * Mathf.Cos(pitch)), above = Vector3.Cross(ahead, side);
            return new AshoreBody.Frame { at = at, z = ahead, x = side * Mathf.Cos(roll) + above * Mathf.Sin(roll), y = above * Mathf.Cos(roll) - side * Mathf.Sin(roll) };
        }
        void Ring(int r, float up, float wide, float high)
        {
            var f = Spine(AlongTrunk[r]);
            b.rings[r] = new AshoreBody.Ring(f.at + f.y * up, wide, high, back, belly) { side = f.x };
        }
        Ring(0, k.rumpHigh * 0.2f, k.rumpWide * 0.5f, k.rumpHigh * 0.5f);
        Ring(1, k.rumpHigh * 0.08f, k.rumpWide, k.rumpHigh);
        Ring(2, arch + k.rumpHigh * 0.06f, k.waistWide * 0.98f, k.waistHigh * 1.02f);
        Ring(3, arch * 0.8f, Mathf.Lerp(k.waistWide, k.chestWide, 0.3f) * breathe, Mathf.Lerp(k.waistHigh, k.chestHigh, 0.25f) * breathe);
        Ring(4, 0f, Mathf.Lerp(k.waistWide, k.chestWide, 0.92f) * breathe, Mathf.Lerp(k.waistHigh, k.chestHigh, 0.85f) * breathe);
        Ring(5, -k.chestHigh * 0.04f * (1f - fore), k.chestWide * breathe, k.chestHigh * breathe);
        Ring(6, k.chestHigh * 0.2f, k.chestWide * 0.6f, k.chestHigh * 0.54f);
        b.Tube(7, fine ? 8 : 5, true, true);

        AshoreBody.Frame foreAt = Spine(1f), hindAt = Spine(-1f), chest = Spine(1.06f);
        for (int f = 0; f < 4; f++)
        {
            bool front = f < 2;
            float side = f % 2 == 0 ? -1f : 1f, down = front ? fore : hind, phase = Mathf.Lerp(WalkPhase[f], RunPhase[f], run), planted = Mathf.Lerp(0.64f, 0.38f, run), stride = Mathf.Lerp(k.walks, k.runs, run);
            float u = Mathf.Repeat(p.stride - phase, 1f), put, lift = 0f;
            if (u < planted) put = stride * (planted * 0.5f - u);
            else
            {
                float t = (u - planted) / (1f - planted);
                put = stride * Mathf.Lerp(-planted * 0.5f, planted * 0.5f, t * t * (3f - 2f * t));
                lift = Mathf.Sin(t * Mathf.PI) * Mathf.Lerp(0.13f, 0.26f, run) * k.hip;
            }
            put = Mathf.Clamp(put * walk, -k.hip * 0.62f, k.hip * 0.62f);
            float wide = (front ? k.chestWide : k.rumpWide) * 0.68f, atZ = front ? foreZ - 0.06f * h : hindZ;
            var axle = front ? foreAt : hindAt;
            var hip = axle.at + Vector3.Lerp(V(side * wide, 0f, 0f), axle.x * (side * wide * 0.45f), settled) - Vector3.Lerp(Vector3.up, axle.y, settled) * (front ? k.chestHigh * 0.22f : k.rumpHigh * 0.1f);
            if (front) hip.z -= 0.06f * h;
            else hip += axle.z * (0.2f * k.hip * settled);
            var stands = V(side * wide * 0.9f, k.paw * 0.6f + lift * walk, atZ + put + (front ? -0.02f : -0.1f) * k.hip);
            var rests = front ? V(side * wide * 1.02f, k.paw * 0.7f, atZ + ((k.tucks ? 0.42f : 0.72f) + 0.05f * side) * k.hip) : V(side * (wide * 1.05f + 0.085f * k.hip), k.paw * 0.7f, atZ + Mathf.Lerp(0.3f, 0.2f, fore) * k.hip);
            var foot = Vector3.Lerp(stands, rests, down);
            foot.y += Mathf.Sin(down * Mathf.PI) * 0.05f * k.hip;
            float reach = k.hip * (front ? Mathf.Lerp(0.452f, 0.5f, down) : 0.5f);
            var knee = AshoreBody.Knee(hip, foot, reach, reach, front ? V(side * 0.12f, 0f, -1f) : V(side * 0.6f * down, (0.12f - 0.4f * fore) * down, 1f));
            if (!front) knee.y *= 1f - 0.45f * hind * fore;
            knee.y = Mathf.Max(knee.y, k.shank * 1.2f);
            if (front && k.kneels)
            {
                knee = Vector3.Lerp(knee, V(side * wide * 1.1f, k.shank * 1.5f, atZ + 0.36f * k.hip), down);
                foot = Vector3.Lerp(foot, V(side * wide * 0.75f, k.shank, atZ + 0.02f * k.hip), down);
            }
            if (settled > 0f)
            {
                int which = m > 0f ? f : f ^ 1;
                Vector3 There(Vector3 v) => V(v.x * m, v.y, v.z) * k.hip;
                knee = Vector3.Lerp(knee, Vector3.Lerp(There(lay.knees[which]), hip, k.stubby * 0.7f), settled);
                foot = Vector3.Lerp(foot, Vector3.Lerp(There(lay.feet[which]), V(hip.x, k.paw, hip.z), k.stubby), settled);
            }
            if (p.paw > 0f && f == (m > 0f ? 3 : 2))
            {
                float quick = Mathf.Sin(p.beat * 31f);
                if (settled > 0.5f) foot += V(0f, 0.09f * quick, 0.13f * quick) * (k.hip * p.paw);
                else
                {
                    var ear = chest.Put(V(m * k.chestWide * 1.15f, k.chestHigh * 0.55f, k.neck * 0.3f)) + V(0f, 0.05f * quick, 0.05f * quick) * k.hip;
                    knee = Vector3.Lerp(knee, Vector3.Lerp(hip, ear, 0.42f) + V(m * 0.3f, -0.05f, -0.02f) * k.hip, p.paw);
                    foot = Vector3.Lerp(foot, ear, p.paw);
                }
            }
            if (!fine)
            {
                b.Limb(hip, knee, foot, k.leg * 1.1f, k.leg * 0.55f, k.shank, 3, leg, foot_);
                continue;
            }
            var toe = foot - knee;
            toe.y = 0f;
            toe = Vector3.Lerp(V(0f, 0f, 1f), front || settled < 0.01f ? toe.normalized : V(m, 0f, 0.35f).normalized, front ? down : settled);
            var thigh = Vector3.Lerp(hip, knee, 0.5f);
            float folds = down * fore * (1f - settled);
            b.rings[0] = new AshoreBody.Ring(hip + axle.y * (Mathf.Lerp(0.05f, front ? 0f : -0.05f, down) * k.hip), k.leg * 0.8f, k.leg * (front ? 1.2f : Mathf.Lerp(1.75f, 1.05f, folds)), leg, leg);
            b.rings[1] = new AshoreBody.Ring(thigh, k.leg * (front ? 0.68f : Mathf.Lerp(0.74f, 0.95f, Mathf.Max(folds, settled))), k.leg * (front ? 0.8f : Mathf.Lerp(1.3f, 0.85f, folds)), leg, leg);
            b.rings[2] = new AshoreBody.Ring(knee, k.shank * 1.35f, k.shank * 1.6f, leg, leg);
            b.rings[3] = new AshoreBody.Ring(Vector3.Lerp(knee, foot, 0.72f), k.shank * 0.95f, k.shank, leg, leg);
            b.rings[4] = new AshoreBody.Ring(foot + toe * (k.paw * Mathf.Lerp(0.9f, front ? 1f : 2.2f, down)), k.paw * 0.95f, k.paw * 0.72f, foot_, foot_);
            b.Tube(5, 5, !front && down > 0.5f, true);
        }

        float graze = Mathf.Clamp01(p.bow), alert = Mathf.Clamp01(-p.bow);
        var from = chest.Put(V(0f, k.chestHigh * Mathf.Lerp(0.28f, 0.1f, graze), 0f));
        float needs = Mathf.Asin(Mathf.Clamp((from.y - k.neckThick * 0.72f) / k.neck, -0.3f, 0.92f)), heads = yaw + bend * 0.5f;
        float up = Mathf.Lerp(k.neckUp - 0.3f * run - 0.12f * walk + 0.3f * alert, -needs, graze) + walk * (1f - run) * 0.05f * Mathf.Sin(turn * 2f + 1f);
        float looks = heads + p.look * 0.5f;
        var way = V(Mathf.Sin(looks) * Mathf.Cos(up), Mathf.Sin(up), Mathf.Cos(looks) * Mathf.Cos(up));
        var poll = from + way * k.neck;
        float faceYaw = heads + p.look, faceUp = Mathf.Lerp(-0.12f + 0.16f * alert, Mathf.Lerp(-0.95f, -0.06f, fore), graze), faceRoll = 0f;
        if (dozes > 0f)
        {
            var rests = k.stubby > 0f ? V(from.x + Mathf.Sin(heads) * k.neck, k.chestWide * 0.8f, from.z + Mathf.Cos(heads) * k.neck) : V(lay.poll.x * m, lay.poll.y, lay.poll.z) * k.hip;
            poll = Vector3.Lerp(poll, rests, dozes);
            faceYaw = Mathf.Lerp(faceYaw, k.stubby > 0f ? heads : lay.face.x * m, dozes);
            faceUp = Mathf.Lerp(faceUp, lay.face.y, dozes);
            faceRoll = lay.face.z * m * dozes;
        }
        if (p.paw > 0f && settled < 0.5f)
        {
            faceYaw += 0.35f * m * p.paw;
            faceRoll += 0.55f * m * p.paw;
            faceUp += 0.2f * p.paw;
        }
        way = (poll - from).normalized;
        float half_ = (poll - from).magnitude;
        b.rings[0] = new AshoreBody.Ring(from - way * (k.neckThick * 1.5f), k.neckThick * 0.95f, k.neckThick * (k == PigBody ? 1f : 1.12f), back, belly);
        b.rings[1] = new AshoreBody.Ring(from + way * (half_ * 0.45f), k.neckThick * 0.84f, k.neckThick * 0.96f, back, belly);
        b.rings[2] = new AshoreBody.Ring(poll, k.neckThick * 0.7f, k.neckThick * 0.74f, back, belly);
        b.Tube(3, fine ? 7 : 5, false, k.stubby > 0f);
        return new Bones { rump = root.Of(Spine(-1.26f)), skull = root.At(poll, faceYaw, faceUp, -faceRoll), settled = settled, tail = lay != null ? lay.tail * m : 0f, tailCurl = lay != null ? lay.tailCurl * m : 0f };
    }

    static void Tail(AshoreBody b, Vector3 root, float length, float thick, float up, float curl, float swing, Color high, Color low, bool fine)
    {
        var at = root;
        float a = up;
        for (int r = 0; r < 5; r++)
        {
            float t = r / 4f, wide = thick * Mathf.Lerp(1f, 0.45f, t);
            b.rings[r] = new AshoreBody.Ring(at, wide, wide, Color.Lerp(high, low, t), Color.Lerp(high, low, t));
            at += V(swing * t, Mathf.Sin(a), -Mathf.Cos(a)) * (length * 0.25f);
            a += curl;
        }
        b.Tube(5, fine ? 4 : 3, false, true);
    }

    static void TailLies(AshoreBody b, in AshoreBody.Frame root, in Bones o, float length, float thick, float rises, Color high, Color low, bool fine)
    {
        b.frame = root;
        var at = Local(root, o.rump.at);
        var behind = Local(root, root.at - o.rump.z);
        float a = Mathf.Atan2(behind.x, behind.z) - o.tail;
        for (int r = 0; r < 5; r++)
        {
            float t = r / 4f, wide = thick * Mathf.Lerp(1f, 0.5f, t);
            b.rings[r] = new AshoreBody.Ring(at, wide, wide, Color.Lerp(high, low, t), Color.Lerp(high, low, t));
            at += V(Mathf.Sin(a), 0f, Mathf.Cos(a)) * (length * 0.25f);
            at.y = Mathf.Lerp(Mathf.Lerp(at.y, wide, 0.7f), at.y + 0.5f * length * 0.25f, rises);
            a -= o.tailCurl;
        }
        b.Tube(5, fine ? 4 : 3, false, true);
    }

    static readonly Color Yellow = C(0.35f, 0.165f, 0.05f), YellowPale = C(0.56f, 0.4f, 0.22f), Grizzled = C(0.6f, 0.48f, 0.33f), Sock = C(0.78f, 0.7f, 0.56f);

    static bool Asleep(in AshorePose p) => p.fore > 0.9f && p.bow > 0.75f;

    static AshoreBody.Frame Larger(in AshoreBody.Frame f, float much) => new() { at = f.at, x = f.x * much, y = f.y * much, z = f.z * much };

    static void Dog(AshoreBody b, in AshorePose p, bool fine)
    {
        var k = DogBody;
        var root = b.frame;
        var o = Ends(b, p, k, Yellow, Sock, Yellow, Sock, fine);
        b.frame = Larger(o.skull, 1.24f);
        b.rings[0] = new AshoreBody.Ring(0f, 0.002f, -0.05f, 0.044f, 0.044f, Yellow, Yellow);
        b.rings[1] = new AshoreBody.Ring(0f, 0.014f, 0.004f, 0.062f, 0.056f, Yellow, YellowPale);
        b.rings[2] = new AshoreBody.Ring(0f, 0.008f, 0.052f, 0.052f, 0.049f, Yellow, YellowPale);
        b.rings[3] = new AshoreBody.Ring(0f, -0.014f, 0.09f, 0.034f, 0.036f, Color.Lerp(Yellow, Grizzled, 0.35f), Sock);
        b.rings[4] = new AshoreBody.Ring(0f, -0.018f, 0.134f, 0.028f, 0.028f, Grizzled, Sock);
        b.Tube(5, fine ? 8 : 5);
        b.Bead(V(0f, -0.004f, 0.152f), 0.0165f, Dark);
        float prick = Mathf.Max(p.heard, Mathf.Clamp01(-p.bow)), flick = Mathf.Max(0f, Mathf.Sin(p.beat * 0.9f) - 0.93f) * 6f;
        for (int s = -1; s <= 1; s += 2)
        {
            bool asleep = Asleep(p);
            if (fine && !asleep) b.Bead(V(s * 0.0335f, 0.026f, 0.072f), 0.0088f, Dark);
            var foot = V(s * 0.04f, 0.036f, -0.012f);
            float stands = (s > 0 ? 0.8f + 0.2f * prick : 0.45f + 0.55f * prick) * (asleep ? 0.3f + 0.7f * p.heard : 1f) - flick * 0.15f;
            var tip = foot + Vector3.Lerp(V(s * 0.05f, -0.004f, -0.05f), V(s * 0.03f, 0.09f, -0.004f), stands);
            var mid = Vector3.Lerp(foot, tip, 0.55f) + V(s * 0.012f, 0.008f, 0f);
            var side = V(-0.55f * s, 0f, 1f).normalized * 0.031f;
            var dusk = C(0.2f, 0.09f, 0.03f);
            b.Kite(foot - side, mid - side * 0.7f, tip, mid + side * 0.7f, Yellow, dusk);
            b.Face(foot - side, mid + side * 0.7f, foot + side, Yellow, Yellow, Yellow);
        }
        if (p.hind > 0.5f) TailLies(b, root, o, 0.32f, 0.029f, Mathf.Clamp01(p.own) * (0.55f + 0.45f * Mathf.Sin(p.beat * 9f)), Yellow, Sock, fine);
        else
        {
            b.frame = o.rump;
            Tail(b, V(0f, 0.045f, 0f), 0.31f, 0.029f, Mathf.Lerp(0.55f, -0.7f, 0.35f * Mathf.Clamp01(p.go) * (1f - p.own)), 0.5f, p.own * Mathf.Sin(p.beat * 14f) * 0.55f, Yellow, Sock, fine);
        }
        b.frame = root;
    }

    static readonly Color Smoke = C(0.085f, 0.075f, 0.066f), SmokePale = C(0.23f, 0.2f, 0.17f), White = C(0.72f, 0.68f, 0.6f), Cream = C(0.6f, 0.52f, 0.42f);

    static void Cat(AshoreBody b, in AshorePose p, bool fine)
    {
        var k = CatBody;
        var root = b.frame;
        var o = Ends(b, p, k, Cream, White, Cream, White, fine);
        b.frame = Larger(o.skull, 1.12f);
        b.rings[0] = new AshoreBody.Ring(0f, 0f, -0.032f, 0.026f, 0.026f, Smoke, SmokePale);
        b.rings[1] = new AshoreBody.Ring(0f, 0.008f, 0.004f, 0.041f, 0.035f, Smoke, SmokePale);
        b.rings[2] = new AshoreBody.Ring(0f, 0.002f, 0.034f, 0.031f, 0.026f, Smoke, White);
        b.rings[3] = new AshoreBody.Ring(0f, -0.006f, 0.05f, 0.016f, 0.0135f, White, White);
        b.Tube(4, fine ? 8 : 5);
        for (int s = -1; s <= 1; s += 2)
        {
            var foot = V(s * 0.025f, 0.03f, 0f);
            b.Face(foot + V(-s * 0.017f, 0.002f, 0.004f), foot + V(s * 0.011f, 0.036f, -0.004f), foot + V(s * 0.016f, -0.008f, -0.008f), SmokePale, Smoke, Smoke);
            if (fine && !Asleep(p)) b.Bead(V(s * 0.0175f, 0.011f, 0.0405f), 0.0068f, C(0.36f, 0.34f, 0.04f));
        }
        if (Mathf.Max(p.hind, p.fore) > 0.5f) TailLies(b, root, o, 0.27f, 0.0125f, 0f, Smoke, Smoke, fine);
        else
        {
            b.frame = o.rump;
            Tail(b, V(0f, 0.025f, 0f), 0.27f, 0.0125f, 0.7f, 0.28f, 0.12f * Mathf.Sin(p.beat * 1.3f), Smoke, Smoke, fine);
        }
        b.frame = root;
    }

    static readonly Color Bristle = C(0.085f, 0.045f, 0.03f), BristlePale = C(0.36f, 0.22f, 0.17f), Snout = C(0.5f, 0.27f, 0.22f);

    static void Pig(AshoreBody b, in AshorePose p, bool fine)
    {
        var k = PigBody;
        var root = b.frame;
        var o = Ends(b, p, k, Bristle, BristlePale, Bristle, Snout, fine);
        b.frame = o.skull;
        float sniffs = 0.006f * Mathf.Sin(p.beat * 11f) * p.own;
        b.rings[0] = new AshoreBody.Ring(0f, 0f, -0.06f, 0.105f, 0.112f, Bristle, BristlePale);
        b.rings[1] = new AshoreBody.Ring(0f, 0.005f, 0.03f, 0.092f, 0.098f, Bristle, BristlePale);
        b.rings[2] = new AshoreBody.Ring(0f, -0.022f, 0.115f, 0.056f, 0.062f, Bristle, BristlePale);
        b.rings[3] = new AshoreBody.Ring(0f, -0.032f + sniffs, 0.2f, 0.04f, 0.042f, BristlePale, BristlePale);
        b.rings[4] = new AshoreBody.Ring(0f, -0.028f + sniffs, 0.215f, 0.045f, 0.042f, Snout, Snout);
        b.Tube(5, fine ? 8 : 5);
        for (int s = -1; s <= 1; s += 2)
        {
            if (fine)
            {
                b.Bead(V(s * 0.0145f, -0.026f + sniffs, 0.224f), 0.0075f, Dark);
                if (!Asleep(p)) b.Bead(V(s * 0.066f, 0.04f, 0.075f), 0.0088f, C(0.1f, 0.06f, 0.03f));
            }
            float flap = 0.12f * Mathf.Sin(p.stride * Mathf.PI * 4f) * Mathf.Clamp01(p.go);
            Ear(b, V(s * 0.062f, 0.075f, 0f), V(s * 0.55f, 0.42f + flap, 0.62f).normalized, 0.13f, 0.095f, Bristle, Snout * 0.7f, s * 0.8f);
        }
        b.frame = o.rump;
        Tail(b, V(0f, 0.07f, 0f), 0.15f, 0.0105f, -0.9f, 0.9f, 0.4f * Mathf.Sin(p.beat * 3f) * p.own, Bristle, BristlePale, fine);
        b.frame = root;
    }

    static void Sheep(AshoreBody b, in AshorePose p, bool fine)
    {
        var k = SheepBody;
        var root = b.frame;
        Color wool = Color.Lerp(C(0.56f, 0.51f, 0.41f), C(0.44f, 0.38f, 0.29f), p.tint), under = wool * 0.75f, face = C(0.035f, 0.03f, 0.028f);
        var o = Ends(b, p, k, wool, under, face, face, fine);
        b.frame = o.skull;
        b.rings[0] = new AshoreBody.Ring(0f, 0.012f, -0.045f, 0.078f, 0.085f, wool, wool);
        b.rings[1] = new AshoreBody.Ring(0f, 0.012f, 0.012f, 0.064f, 0.072f, wool, face);
        b.rings[2] = new AshoreBody.Ring(0f, -0.008f, 0.075f, 0.047f, 0.054f, face, face);
        b.rings[3] = new AshoreBody.Ring(0f, -0.022f, 0.155f, 0.032f, 0.034f, face, face);
        b.Tube(4, fine ? 7 : 5);
        for (int s = -1; s <= 1; s += 2)
        {
            Ear(b, V(s * 0.052f, 0.022f, 0.012f), V(s, -0.12f, -0.12f).normalized, 0.1f, 0.045f, face, C(0.18f, 0.1f, 0.085f));
            if (fine && !Asleep(p)) b.Bead(V(s * 0.045f, 0.014f, 0.06f), 0.0088f, C(0.3f, 0.2f, 0.06f));
        }
        b.frame = o.rump;
        b.Kite(V(0f, 0.15f, 0f), V(-0.04f, 0.05f, -0.05f), V(0f, -0.13f, -0.05f), V(0.04f, 0.05f, -0.05f), wool, under);
        b.frame = root;
    }

    static Fowl HenRow(Color back, Color belly, Color hackle, Color tip) => new()
    {
        length = 0.31f, girth = 0.088f, tilt = 0.16f, leg = 0.105f, neck = 0.115f, neckThick = 0.032f, neckUp = 1.12f, head = 0.027f, bill = 0.021f, billDeep = 0.0085f, half = 0.3f, chord = 0.15f, tail = 0.1f, sweep = 0.02f, stride = 0.22f, comb = 0.45f, plumes = 0.45f,
        back = back, belly = belly, crown = hackle, face = hackle, collar = hackle, bill1 = C(0.5f, 0.34f, 0.12f), bill2 = C(0.55f, 0.4f, 0.2f), legs = C(0.52f, 0.36f, 0.1f), wing = back, tip = tip,
    };

    static readonly Fowl[] Hens =
    {
        HenRow(C(0.24f, 0.09f, 0.03f), C(0.34f, 0.17f, 0.07f), C(0.33f, 0.14f, 0.04f), C(0.05f, 0.03f, 0.02f)),
        HenRow(C(0.055f, 0.048f, 0.045f), C(0.1f, 0.085f, 0.075f), C(0.2f, 0.12f, 0.05f), C(0.02f, 0.02f, 0.02f)),
        HenRow(C(0.5f, 0.42f, 0.28f), C(0.6f, 0.53f, 0.4f), C(0.55f, 0.42f, 0.22f), C(0.16f, 0.1f, 0.05f)),
        HenRow(C(0.3f, 0.27f, 0.23f), C(0.42f, 0.39f, 0.34f), C(0.42f, 0.36f, 0.27f), C(0.08f, 0.07f, 0.06f)),
    };

    static Fowl HenOf(float tint) => Hens[Mathf.Clamp((int)(tint * Hens.Length), 0, Hens.Length - 1)];

    static readonly Fowl Cock = new()
    {
        length = 0.36f, girth = 0.094f, tilt = 0.3f, leg = 0.15f, neck = 0.165f, neckThick = 0.037f, neckUp = 1.22f, head = 0.03f, bill = 0.024f, billDeep = 0.0095f, half = 0.36f, chord = 0.17f, tail = 0.12f, sweep = 0.02f, stride = 0.26f, comb = 1f, plumes = 1f,
        back = C(0.28f, 0.07f, 0.02f), belly = C(0.03f, 0.028f, 0.027f), crown = C(0.55f, 0.24f, 0.04f), face = C(0.55f, 0.24f, 0.04f), collar = C(0.55f, 0.24f, 0.04f), bill1 = C(0.5f, 0.34f, 0.12f), bill2 = C(0.55f, 0.4f, 0.2f), legs = C(0.56f, 0.38f, 0.08f),
        wing = C(0.2f, 0.05f, 0.018f), tip = C(0.012f, 0.035f, 0.03f),
    };

    static readonly Fowl Duck = new()
    {
        length = 0.38f, girth = 0.092f, tilt = 0.12f, leg = 0.06f, neck = 0.14f, neckThick = 0.034f, neckUp = 1.2f, head = 0.036f, bill = 0.052f, billDeep = 0.011f, half = 0.42f, chord = 0.16f, tail = 0.07f, sweep = 0.05f, stride = 0.16f,
        back = C(0.52f, 0.48f, 0.4f), belly = C(0.68f, 0.65f, 0.57f), crown = C(0.6f, 0.56f, 0.48f), face = C(0.66f, 0.62f, 0.54f), collar = C(0.62f, 0.58f, 0.5f), bill1 = C(0.62f, 0.36f, 0.05f), bill2 = C(0.66f, 0.4f, 0.08f), legs = C(0.66f, 0.28f, 0.04f),
        wing = C(0.5f, 0.45f, 0.36f), tip = C(0.24f, 0.2f, 0.15f),
    };

    static readonly Fowl Flamingo = new()
    {
        length = 0.5f, girth = 0.12f, tilt = 0.12f, leg = 0.62f, neck = 0.52f, neckThick = 0.028f, neckUp = 1.25f, head = 0.036f, bill = 0.085f, billDeep = 0.02f, half = 0.72f, chord = 0.22f, tail = 0.09f, sweep = 0.06f, stride = 0.7f,
        back = C(0.66f, 0.3f, 0.26f), belly = C(0.7f, 0.42f, 0.37f), crown = C(0.7f, 0.36f, 0.31f), face = C(0.7f, 0.36f, 0.31f), collar = C(0.7f, 0.36f, 0.31f), bill1 = C(0.6f, 0.4f, 0.32f), bill2 = C(0.03f, 0.025f, 0.025f), legs = C(0.66f, 0.22f, 0.2f),
        wing = C(0.62f, 0.2f, 0.17f), tip = C(0.04f, 0.03f, 0.03f),
    };

    static readonly Color CombRed = C(0.5f, 0.022f, 0.016f);

    static void Comb(AshoreBody b, Fowl k, float r, bool fine)
    {
        float c = k.comb;
        int points = c > 0.8f ? 4 : 3;
        for (int i = 0; i < points; i++)
        {
            float z = r * Mathf.Lerp(0.75f, -0.75f, i / (points - 1f)), high = r * (0.55f + 0.95f * c * Mathf.Sin(Mathf.PI * (0.25f + 0.55f * i / (points - 1f))));
            b.Face(V(0f, r * 0.95f, z + r * 0.42f), V(0f, r * 0.95f + high, z - r * 0.18f), V(0f, r * 0.95f, z - r * 0.42f), CombRed, CombRed, CombRed);
        }
        if (!fine) return;
        for (int s = -1; s <= 1; s += 2) b.Kite(V(s * r * 0.22f, -r * 0.3f, r * 0.85f), V(s * r * 0.5f, -r * (0.6f + 0.5f * c), r * 0.98f), V(s * r * 0.3f, -r * (0.8f + 1.1f * c), r * 0.75f), V(s * r * 0.14f, -r * (0.6f + 0.5f * c), r * 0.6f), CombRed, CombRed);
    }

    static void Plumes(AshoreBody b, Fowl k, bool fine)
    {
        float g = k.girth, l = k.length, c = k.plumes;
        int n = c > 0.8f ? fine ? 4 : 2 : 1;
        for (int i = 0; i < n; i++)
            for (int s = -1; s <= 1; s += 2)
            {
                float t = n == 1 ? 0.4f : i / (n - 1f), up = g * Mathf.Lerp(1.4f, 2.7f, t) * (0.55f + 0.75f * c), out_ = l * Mathf.Lerp(0.62f, 0.34f, t) * (0.5f + 0.8f * c), x = s * g * (0.1f + 0.12f * i);
                var root = V(s * g * 0.12f, g * 0.45f, -l * 0.36f);
                var top = V(x, g * 0.4f + up, -l * 0.4f - out_ * 0.55f);
                var end = V(x * 1.5f, g * 0.4f + up * Mathf.Lerp(0.9f, 0.55f, c), -l * 0.42f - out_ * 1.15f);
                b.Kite(root, root + (top - root) * 0.62f + V(0f, 0.03f * c, 0.02f), top, V(x, g * 0.5f + up * 0.45f, -l * 0.42f - out_ * 0.5f), k.tip, k.tip);
                if (c > 0.8f) b.Face(top, end, V(x, g * 0.5f + up * 0.45f, -l * 0.42f - out_ * 0.5f), k.tip, k.tip, k.tip);
            }
    }

    static void Snail(AshoreBody b, in AshorePose p, bool fine)
    {
        Color flesh = C(0.36f, 0.3f, 0.25f), foot = C(0.46f, 0.4f, 0.33f), pale = C(0.58f, 0.44f, 0.27f), dark = C(0.2f, 0.09f, 0.055f);
        float drawn = Mathf.Clamp01(p.own), go = Mathf.Clamp01(p.go), long_ = 1f - 0.45f * drawn;
        int sides = fine ? 8 : 5;
        for (int r = 0; r < 7; r++)
        {
            float t = r / 6f, z = Mathf.Lerp(-0.82f, 0.62f, t) * long_, ripple = 0.018f * go * Mathf.Sin(p.stride * Mathf.PI * 2f - t * 9f), thick = 0.155f * Mathf.Sin(Mathf.PI * Mathf.Clamp(0.08f + t * 0.72f, 0f, 1f)) + 0.02f;
            b.rings[r] = new AshoreBody.Ring(0f, thick * 0.55f + ripple, z, thick * 1.15f, thick * 0.62f, flesh, foot);
        }
        b.Tube(7, sides);
        float raised = 0.3f * (1f - 0.8f * drawn) * (1f - 0.5f * Mathf.Clamp01(p.bow));
        var head = V(0.12f * p.look, 0.12f + raised, (0.86f + 0.1f * go) * long_);
        b.Limb(V(0f, 0.1f, 0.5f * long_), V(0f, 0.14f + raised * 0.45f, 0.72f * long_), head, 0.13f, 0.105f, 0.075f, sides, flesh, flesh);
        for (int s = -1; s <= 1; s += 2)
        {
            float wave = 0.03f * Mathf.Sin(p.beat * 0.8f + s), horn = 0.26f * (1f - 0.9f * drawn);
            var tip = head + V(s * 0.09f + wave, horn, 0.1f);
            b.Limb(head + V(s * 0.03f, 0.03f, 0f), Vector3.Lerp(head, tip, 0.5f) + V(s * 0.012f, 0.02f, 0f), tip, 0.024f, 0.018f, 0.014f, fine ? 5 : 3, flesh, flesh);
            b.Bead(tip, 0.026f, Dark);
            if (fine) b.Limb(head + V(s * 0.04f, -0.03f, 0.04f), head + V(s * 0.06f, -0.05f, 0.09f), head + V(s * 0.07f, -0.05f, 0.13f * (1f - 0.7f * drawn)), 0.014f, 0.01f, 0.008f, 3, flesh, flesh);
        }
        var root = b.frame;
        b.frame = root.At(V(0f, 0.43f, -0.13f), 0.1f + 0.02f * Mathf.Sin(p.stride * Mathf.PI * 2f) * go, 0.12f, 0.07f);
        int pieces = 3, each = fine ? 10 : 7;
        const float whorls = 2.35f;
        for (int i = 0; i < pieces; i++)
        {
            for (int r = 0; r < each; r++)
            {
                float t = Mathf.Lerp(i, i + 1f, r / (each - 1f)) / pieces;
                t = 1f - Mathf.Pow(1f - t, 1.35f);
                float a = -0.9f + t * whorls * Mathf.PI * 2f, big = Mathf.Pow(1f - t, 0.95f), out_ = 0.265f * big + 0.012f, tube = 0.17f * big + 0.02f;
                bool band = r % 2 == 1;
                b.rings[r] = new AshoreBody.Ring(0.13f * (1f - big), -Mathf.Sin(a) * out_, Mathf.Cos(a) * out_, tube, tube * 1.05f, band ? dark : pale, band ? dark * 0.8f : pale * 0.8f);
            }
            b.Tube(each, fine ? 7 : 5, i == 0 || i == pieces - 1);
        }
        b.frame = root;
    }
}
