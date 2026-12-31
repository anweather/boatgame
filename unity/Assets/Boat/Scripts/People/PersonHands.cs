using UnityEngine;

// What a villager's hands do that is none of the moves: in the lap, on the knees, a cup to the mouth, plaiting, whittling, cord rolled on the thigh, a jar held on the head, a swing's ropes, a hole dug, a nut grated. Each is where the palm goes at a second of it, the way the fingers point and the palm faces and how far they are shut, all from the body it is laid on, so a child's hand comes to a child's knee.
public static class PersonHands
{
    static float Side(int s) => s == 0 ? -1f : 1f;

    public static (float lean, float head) Leans(PersonAct a) => a.hands switch
    {
        HandJob.Plait or HandJob.Whittle or HandJob.Cord => (0.14f, 0.34f),
        HandJob.Eat => (0.1f, 0.12f),
        HandJob.Dig or HandJob.Fill or HandJob.Toy => (0.1f, 0.3f),
        HandJob.Grate => (0.28f, 0.3f),
        HandJob.LeanBack => (-0.42f, 0.18f),
        HandJob.HugKnees => (0.14f, 0f),
        HandJob.Chin => (0.42f, -0.1f),
        HandJob.Cradle => (0f, 0.22f),
        HandJob.Hang or HandJob.Mat => (-0.06f, -0.3f),
        HandJob.Push => (0.16f, 0f),
        HandJob.Jar => (-0.04f, 0f),
        HandJob.Rub => (0.16f, 0.1f),
        HandJob.Weft => (0.06f, 0.12f),
        HandJob.Pot => (0.06f, 0.22f),
        HandJob.PotClose => (0.12f, 0.34f),
        HandJob.BlowsLow => (0.62f, 0.12f),
        HandJob.BowlUp => (0.02f, 0.05f),
        HandJob.Steady => (0.1f, -0.04f),
        HandJob.Rail => (0.3f, -0.12f),
        HandJob.RailHard => (0.2f, -0.05f),
        HandJob.OnTheRudder => (0.16f, 0f),
        HandJob.Swims => (0.05f, -0.62f),
        HandJob.HangsOn => (0.08f, -0.2f),
        HandJob.Hauled => (0.1f, -0.35f),
        HandJob.HaulsIn => (0.5f, -0.2f),
        HandJob.ByTheArms => (0.1f, 0f),
        HandJob.Swung => (0f, -0.2f),
        HandJob.Pulls => (0.1f, 0.2f),
        HandJob.Asleep => (0.3f, 0.75f),
        HandJob.LeansAsleep => (-0.42f, 0.7f),
        HandJob.Nods => (0.16f, 0.62f),
        HandJob.Bears => (0.36f, -0.24f),
        _ => (0f, 0f),
    };

    static Quaternion Turned(PersonPose p, int side, Vector3 fingers, Vector3 palm)
    {
        var f = p.frame;
        return PersonTurns.Whole(PersonTurns.Onto(fingers, palm) * PersonTurns.Undone(PersonTurns.Onto(f.points[side], f.faces[side])));
    }

    static void Shut(PersonPose p, int side, float shut)
    {
        var axis = Vector3.Cross(p.frame.points[side], p.frame.faces[side]).normalized;
        for (int b = PersonBones.FirstFinger; b < PersonBones.Count; b++)
        {
            if (PersonBones.SideOf(b) != side) continue;
            int row = (b - PersonBones.FirstFinger) / 2;
            p.turned[b] = row >= 12 ? PersonTurns.About(axis, shut * 0.35f) : PersonTurns.About(axis, shut * (row % 3 == 0 ? 1.15f : row % 3 == 1 ? 1.35f : 0.9f));
        }
    }

    public static void Put(PersonPose p, int side, Vector3 at, Vector3 fingers, Vector3 palm, float shut, float round = -1f, Vector3? elbow = null)
    {
        var turn = Turned(p, side, fingers, palm);
        var from = round >= 0f ? p.frame.bar[side] + p.frame.faces[side] * round : p.frame.palm[side];
        p.Arm(side, at - turn * from, elbow ?? new Vector3(Side(side) * 0.7f, -0.8f, -0.45f), turn);
        Shut(p, side, shut);
        p.SolveBelow(PersonBones.Hand(side));
    }

    public static void OnKnee(PersonPose p, int side, float along = 0.78f)
    {
        Vector3 hip = p.at[PersonBones.Thigh(side)], knee = p.at[PersonBones.Shin(side)], way = (knee - hip).normalized;
        var up = Vector3.ProjectOnPlane(Vector3.up, way).normalized;
        Put(p, side, Vector3.Lerp(hip, knee, along) + up * (0.078f * p.frame.share), way + new Vector3(-Side(side) * 0.25f, -0.15f, 0f), -up, 0.28f);
    }

    static void InLap(PersonPose p, int side, Vector3 lap)
    {
        float k = p.frame.share, x = Side(side);
        Put(p, side, lap + new Vector3(x * 0.035f * k, side == 0 ? 0f : 0.026f * k, 0f), new Vector3(-x, -0.12f, 0.35f), new Vector3(0f, -1f, -0.15f), 0.32f);
    }

    public static Vector3 LapOf(PersonPose p)
    {
        Vector3 hips = (p.at[PersonBones.Thigh(0)] + p.at[PersonBones.Thigh(1)]) * 0.5f, knees = (p.at[PersonBones.Shin(0)] + p.at[PersonBones.Shin(1)]) * 0.5f;
        var at = Vector3.Lerp(hips, knees, 0.52f);
        return new Vector3(at.x, Mathf.Max(at.y, hips.y) + 0.085f * p.frame.share, at.z);
    }

    static void Bent(PersonPose p, float forward)
    {
        p.Turn(PersonBones.Spine, PersonTurns.About(Vector3.right, forward * 0.5f));
        p.Turn(PersonBones.Chest, PersonTurns.About(Vector3.right, forward * 0.5f));
        p.Turn(PersonBones.Neck, PersonTurns.About(Vector3.right, -forward * 0.6f));
        p.Solve();
    }

    static float Bump(float t, float period, float from, float to, float ease)
    {
        float u = Mathf.Repeat(t, period);
        return PersonTurns.Soft((u - from) / ease) * PersonTurns.Soft((to - u) / ease);
    }

    public static void Lay(PersonPose p, PersonAct a, float t)
    {
        float k = p.frame.share, turn = t / Mathf.Max(0.1f, a.seconds) * 2f * Mathf.PI;
        Vector3 belly = p.MarkAt(BodyMark.Belly, 1), chest = p.MarkAt(BodyMark.Chest, 1), mouth = p.MarkAt(BodyMark.Mouth, 1), lap = LapOf(p);
        bool stands = a.posture is Posture.Stand or Posture.Go;
        Vector3 V(float x, float y, float z) => new Vector3(x, y, z) * k;
        void Rest(int side)
        {
            if (!stands) OnKnee(p, side);
            else Put(p, side, belly + V(Side(side) * 0.05f, 0.03f, 0.09f), new Vector3(-Side(side), 0.1f, 0.2f), Vector3.back, 0.3f);
        }
        switch (a.hands)
        {
            case HandJob.Lap:
                InLap(p, 0, lap);
                InLap(p, 1, lap);
                break;
            case HandJob.Knees:
                OnKnee(p, 0, a.posture == Posture.Squat ? 0.9f : 0.74f);
                OnKnee(p, 1, a.posture == Posture.Squat ? 0.96f : 0.8f);
                break;
            case HandJob.Hips:
                for (int s = 0; s < 2; s++) Put(p, s, p.at[PersonBones.Thigh(s)] + V(Side(s) * 0.075f, 0.13f, 0.045f), new Vector3(-Side(s) * 0.55f, -0.35f, 0.6f), new Vector3(-Side(s), 0f, -0.35f), 0.3f, -1f, new Vector3(Side(s), 0f, -0.5f));
                break;
            case HandJob.Drink:
            {
                float u = Bump(t, a.seconds, 1.1f, 3.4f, 0.7f);
                var low = (stands ? belly + V(0.13f, 0.1f, 0.17f) : lap + V(0.12f, 0.1f, 0.05f));
                var tipped = PersonTurns.About(Vector3.right, -0.75f * u);
                Rest(0);
                Put(p, 1, Vector3.Lerp(low, mouth + V(0.012f, -0.045f, 0.055f), u), tipped * new Vector3(-0.55f, 0f, 0.8f), new Vector3(-0.8f, 0f, -0.55f), 0.5f, 0.044f * k);
                if (u > 0f) p.Turn(PersonBones.Head, PersonTurns.About(Vector3.right, -0.22f * u));
                break;
            }
            case HandJob.Cup:
            {
                var at = stands ? belly + V(0.12f, 0.12f, 0.17f) : lap + V(0.1f, 0.1f, 0.06f);
                if (stands) Put(p, 0, p.at[PersonBones.Thigh(0)] + V(-0.075f, 0.13f, 0.045f), new Vector3(0.55f, -0.35f, 0.6f), new Vector3(1f, 0f, -0.35f), 0.3f, -1f, new Vector3(-1f, 0f, -0.5f));
                else OnKnee(p, 0);
                Put(p, 1, at + V(0f, 0.01f * Mathf.Sin(turn), 0f), new Vector3(-0.55f, 0f, 0.8f), new Vector3(-0.8f, 0f, -0.55f), 0.5f, 0.044f * k);
                break;
            }
            case HandJob.Offer:
            {
                Rest(0);
                Put(p, 1, (stands ? chest + V(0.1f, -0.13f, 0.34f) : lap + V(0.12f, 0.2f, 0.3f)) + V(0f, 0.006f * Mathf.Sin(turn), 0f), new Vector3(-0.2f, -0.3f, 1f), new Vector3(0f, 1f, 0.36f), 0.14f);
                break;
            }
            case HandJob.Eat:
            {
                float u = Bump(t, a.seconds, 0.5f, 2.2f, 0.55f);
                var plate = (stands ? belly + V(-0.03f, 0.08f, 0.2f) : lap + V(-0.03f, 0.07f, 0.03f));
                Put(p, 0, plate, new Vector3(0.75f, 0f, 0.6f), Vector3.up, 0.16f);
                Put(p, 1, Vector3.Lerp(plate + V(0.05f, 0.075f, 0.02f), mouth + V(0.03f, -0.04f, 0.045f), u), Vector3.Lerp(new Vector3(-0.6f, -0.6f, 0.4f), new Vector3(-0.75f, 0.55f, -0.25f), u), new Vector3(-0.2f, -0.5f, -0.8f), 0.6f);
                break;
            }
            case HandJob.Plait:
                for (int s = 0; s < 2; s++)
                {
                    float w = turn + s * Mathf.PI;
                    Put(p, s, lap + V(Side(s) * (0.075f + 0.02f * Mathf.Cos(w)), 0.115f + 0.03f * Mathf.Sin(w), 0.02f + 0.02f * Mathf.Cos(w * 2f)), new Vector3(-Side(s) * 0.5f, -0.3f, 0.8f), new Vector3(-Side(s), -0.35f, 0f), 0.5f);
                }
                break;
            case HandJob.Whittle:
            {
                float u = 0.5f - 0.5f * Mathf.Cos(turn);
                Put(p, 0, lap + V(-0.06f, 0.075f, 0f), new Vector3(0.8f, -0.1f, 0.5f), new Vector3(0.1f, -1f, 0.1f), 1f, 0.012f * k);
                Put(p, 1, lap + V(0.05f + 0.03f * u, 0.12f, 0.02f + 0.13f * u), new Vector3(-0.6f, -0.1f, 0.75f), new Vector3(-0.3f, -0.9f, 0.1f), 1f, 0.012f * k);
                break;
            }
            case HandJob.Cord:
            {
                float u = 0.5f - 0.5f * Mathf.Cos(turn);
                OnKnee(p, 1, 0.42f + 0.32f * u);
                Put(p, 0, lap + V(-0.07f, 0.16f, 0.06f), new Vector3(0.7f, 0.1f, 0.6f), new Vector3(0.4f, -0.6f, -0.3f), 0.95f, 0.006f * k);
                break;
            }
            case HandJob.Rub:
                for (int s = 0; s < 2; s++) Put(p, s, lap + V(Side(s) * 0.018f, 0.13f, 0.06f + Side(s) * 0.022f * Mathf.Sin(turn * 4f)), new Vector3(-Side(s) * 0.12f, 0.35f, 0.9f), new Vector3(-Side(s), 0f, 0f), 0.12f);
                break;
            case HandJob.HugKnees:
            {
                var shins = (p.at[PersonBones.Shin(0)] + p.at[PersonBones.Shin(1)]) * 0.5f * 0.62f + (p.at[PersonBones.Foot(0)] + p.at[PersonBones.Foot(1)]) * 0.5f * 0.38f;
                for (int s = 0; s < 2; s++) Put(p, s, shins + V(Side(s) * 0.035f, s * 0.03f, 0.085f), new Vector3(-Side(s), -0.1f, 0.1f), Vector3.back, 0.4f, -1f, new Vector3(Side(s), -0.35f, 0f));
                break;
            }
            case HandJob.LeanBack:
                for (int s = 0; s < 2; s++) Put(p, s, new Vector3(p.at[PersonBones.Thigh(s)].x + Side(s) * 0.17f * k, 0.026f * k, p.at[PersonBones.Hips].z - 0.24f * k), new Vector3(Side(s) * 0.5f, 0f, -0.8f), Vector3.down, 0.05f, -1f, new Vector3(Side(s) * 0.5f, 0.3f, -1f));
                break;
            case HandJob.Chin:
            {
                OnKnee(p, 0);
                var elbow = Vector3.Lerp(p.at[PersonBones.Thigh(1)], p.at[PersonBones.Shin(1)], 0.8f);
                Put(p, 1, mouth + V(0.03f, -0.062f, 0.012f), new Vector3(-0.35f, 0.75f, -0.2f), new Vector3(-0.3f, 0.35f, -0.85f), 0.75f, -1f, elbow - p.at[PersonBones.UpperArm(1)] + V(0f, -0.2f, 0f));
                break;
            }
            case HandJob.Cradle:
                Put(p, 0, lap + V(-0.02f, 0.1f, 0.16f), new Vector3(1f, 0f, 0.1f), Vector3.back, 0.3f, -1f, new Vector3(-1f, -0.4f, 0f));
                Put(p, 1, lap + V(0.03f, 0.16f, 0.15f), new Vector3(-1f, 0f, 0.1f), Vector3.back, 0.3f, -1f, new Vector3(1f, -0.4f, 0f));
                break;
            case HandJob.Lamp:
                Put(p, 1, p.EyesAt + V(0.2f, 0.07f, 0.3f), new Vector3(-0.25f, 0.55f, 0.8f), new Vector3(-0.75f, 0f, -0.35f), 1.1f, 0.012f * k, new Vector3(0.8f, -0.7f, 0f));
                break;
            case HandJob.Jar:
            {
                var crown = p.MarkAt(BodyMark.Crown, 1);
                Put(p, 1, crown + V(0.155f, 0.13f, 0.01f), new Vector3(-0.25f, 0.95f, 0.1f), new Vector3(-1f, -0.2f, 0f), 0.22f, -1f, new Vector3(1f, 0.1f, 0.15f));
                if (a.posture == Posture.Stand) Put(p, 0, p.at[PersonBones.Thigh(0)] + V(-0.075f, 0.13f, 0.045f), new Vector3(0.55f, -0.35f, 0.6f), new Vector3(1f, 0f, -0.35f), 0.3f, -1f, new Vector3(-1f, 0f, -0.5f));
                break;
            }
            case HandJob.Ropes:
                for (int s = 0; s < 2; s++) Put(p, s, new Vector3(p.at[PersonBones.Hips].x + Side(s) * 0.235f * k, chest.y + 0.1f * k, p.at[PersonBones.Hips].z + 0.05f * k), new Vector3(0.1f * Side(s), 0f, 1f), new Vector3(Side(s), 0f, 0f), 1.1f, 0.012f * k);
                break;
            case HandJob.Push:
            {
                if (a.posture == Posture.Go)
                {
                    Bent(p, 0.5f);
                    chest = p.MarkAt(BodyMark.Chest, 1);
                }
                float u = 0.5f + 0.5f * Mathf.Sin(turn);
                for (int s = 0; s < 2; s++) Put(p, s, chest + V(Side(s) * 0.13f, -0.04f, 0.2f + 0.22f * u), new Vector3(0f, 0.9f, 0.25f), Vector3.forward, 0.12f);
                break;
            }
            case HandJob.Strike:
            {
                float u = Mathf.Repeat(t, a.seconds) / a.seconds, drawn = u < 0.6f ? PersonTurns.Soft(u / 0.6f) : u < 0.72f ? 1f - PersonTurns.Soft((u - 0.6f) / 0.12f) : 0f;
                p.Turn(PersonBones.Chest, PersonTurns.About(Vector3.up, 0.75f * drawn - 0.2f));
                p.Turn(PersonBones.Head, PersonTurns.About(Vector3.up, 0.2f - 0.6f * drawn));
                p.Solve();
                Put(p, 0, belly + V(-0.16f, 0.02f, 0.14f), new Vector3(0.6f, 0f, 0.8f), new Vector3(0.3f, 0f, -1f), 0.4f);
                Put(p, 1, Vector3.Lerp(chest + V(0.08f, 0.04f, 0.4f), chest + V(0.42f, 0.3f, -0.08f), drawn), Vector3.Lerp(new Vector3(-0.9f, 0.1f, 0.3f), new Vector3(-0.3f, 0.6f, 0.7f), drawn), new Vector3(-0.3f, -0.9f, 0.2f), 1f, 0.015f * k);
                break;
            }
            case HandJob.Tow:
                Bent(p, 0.42f);
                chest = p.MarkAt(BodyMark.Chest, 1);
                for (int s = 0; s < 2; s++) Put(p, s, chest + V(Side(s) * 0.06f, 0.06f + 0.05f * s, 0.13f), new Vector3(-Side(s) * 0.6f, 0.5f, 0.3f), new Vector3(0f, -0.3f, -1f), 1f, 0.016f * k);
                break;
            case HandJob.Climb:
                for (int s = 0; s < 2; s++) Put(p, s, chest + V(Side(s) * 0.14f, 0.2f + 0.2f * Mathf.Sin(turn + s * Mathf.PI), 0.3f), new Vector3(-Side(s) * 0.2f, 0.7f, 0.6f), new Vector3(0f, -0.2f, 1f), 1f, 0.02f * k);
                break;
            case HandJob.Pay:
                for (int s = 0; s < 2; s++) Put(p, s, chest + V(Side(s) * 0.05f, -0.05f + 0.22f * Mathf.Sin(turn + s * Mathf.PI), 0.3f), new Vector3(-Side(s) * 0.7f, 0.2f, 0.6f), new Vector3(-Side(s) * 0.4f, -0.8f, 0f), 1f, 0.01f * k);
                break;
            case HandJob.Lantern:
                Put(p, 0, p.at[PersonBones.Thigh(0)] + V(-0.09f, 0.02f, 0.03f), new Vector3(0f, -1f, 0.15f), new Vector3(1f, 0f, -0.1f), 0.25f);
                Put(p, 1, chest + V(0.24f, 0.16f + 0.01f * Mathf.Sin(turn), 0.32f), new Vector3(-0.2f, 0.3f, 0.9f), new Vector3(-0.6f, -0.7f, 0f), 1f, 0.012f * k);
                break;
            case HandJob.Hang:
            case HandJob.Mat:
            {
                float w = 0.02f * Mathf.Sin(turn), wide = a.hands == HandJob.Mat ? 0.24f : 0.1f;
                for (int s = 0; s < 2; s++) Put(p, s, chest + V(Side(s) * wide + w, 0.34f + Side(s) * w, 0.33f), new Vector3(-Side(s) * 0.2f, 0.85f, 0.5f), new Vector3(-Side(s) * 0.7f, -0.2f, 0.5f), 0.6f);
                break;
            }
            case HandJob.Weft:
            {
                float u = Mathf.Sin(turn), beat = Mathf.Max(0f, Mathf.Cos(turn * 2f)) * 0.04f;
                Put(p, 0, chest + V(-0.2f + 0.05f * u, -0.16f, 0.3f), new Vector3(0.35f, 0.25f, 0.9f), new Vector3(0.4f, -0.8f, 0.2f), 0.45f);
                Put(p, 1, chest + V(0.06f + 0.17f * u, -0.12f - beat, 0.3f), new Vector3(-0.45f, 0.2f, 0.85f), new Vector3(-0.5f, -0.8f, 0f), 0.95f, 0.007f * k);
                break;
            }
            case HandJob.Dig:
            {
                float u = 0.5f + 0.5f * Mathf.Sin(turn);
                OnKnee(p, 0, 0.95f);
                Put(p, 1, new Vector3(0.05f * k, (0.2f + 0.06f * u) * k, (0.4f - 0.05f * u) * k), new Vector3(-0.35f, -0.1f, 0.9f), new Vector3(-0.7f, -0.6f, 0f), 1.1f, 0.013f * k);
                break;
            }
            case HandJob.Fill:
            {
                float u = 0.02f * Mathf.Sin(turn);
                for (int s = 0; s < 2; s++) Put(p, s, new Vector3(Side(s) * 0.095f * k, (0.22f + u) * k, 0.42f * k), new Vector3(-Side(s) * 0.3f, -0.15f, 0.9f), new Vector3(-Side(s), 0.15f, 0f), 0.35f);
                break;
            }
            case HandJob.Grate:
            {
                float u = Mathf.Sin(turn), low = a.posture == Posture.Kneel ? 0.2f * k : lap.y + 0.07f * k, ahead = a.posture == Posture.Kneel ? 0.36f * k : lap.z + 0.02f * k;
                for (int s = 0; s < 2; s++) Put(p, s, new Vector3(Side(s) * 0.05f * k, low + (s == 1 ? 0.02f : 0f) * k, ahead + 0.055f * k * u), new Vector3(-Side(s) * 0.4f, -0.3f, 0.85f), new Vector3(-Side(s) * 0.7f, -0.6f, 0f), 0.5f);
                break;
            }
            case HandJob.Toy:
            {
                float reach = a.posture == Posture.Floor ? 0.46f : 0.4f;
                OnKnee(p, 0, 0.9f);
                Put(p, 1, new Vector3((0.02f + 0.1f * Mathf.Sin(turn)) * k, (0.12f + 0.015f * Mathf.Sin(turn * 3f)) * k, reach * k), new Vector3(-0.5f, -0.4f, 0.7f), new Vector3(-0.4f, -0.9f, 0f), 0.6f);
                break;
            }
            default:
                if (HandsAtArms.Lays(a.hands)) HandsAtArms.Lay(p, a, t);
                else if (HandsInTown.Lays(a.hands)) HandsInTown.Lay(p, a, t);
                else if (HandsInRain.Lays(a.hands)) HandsInRain.Lay(p, a, t);
                else if (HandsAtSupper.Lays(a.hands)) HandsAtSupper.Lay(p, a, t);
                else if (PaddlingHands.Lays(a.hands)) PaddlingHands.Lay(p, a, t);
                else HandsAboard.Lay(p, a, t);
                break;
        }
        p.Solve();
    }
}
