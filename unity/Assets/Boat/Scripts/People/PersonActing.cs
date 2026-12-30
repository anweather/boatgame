using UnityEngine;

// One of the acts (PersonActs) laid on a person's body at a second of it: the body put down as the act rests (a seat's height is the seat's, whoever sits on it, and the feet reach the ground), the move over it or the hands at their own work, each hand shut on what it holds, and the pose between two acts, feet kept on the ground, as somebody sits down or gets up. The same sums make a near body's pose each frame and the crowd's baked frames.
public sealed class PersonActing
{
    public const float Eases = 0.35f, SeatPad = 0.095f, FloorPad = 0.1f, SquatHigh = 0.3f, LyingHigh = 0.115f, SideHigh = 0.17f, ToesFall = 0.75f, KneelHigh = 0.29f, Bends = 0.9f, SeatHigh = 0.42f, ToeDeep = 0.05f;

    readonly PersonMoves moves;
    readonly PersonMove stand, hark;
    readonly MoveNow still = new(), now = new();
    readonly MovePlayer player = new();
    readonly Quaternion[] wholes = new Quaternion[PersonBones.Count], rested = new Quaternion[PersonBones.Count];

    public PersonActing(PersonMoves moves)
    {
        this.moves = moves;
        stand = moves["Stand"];
        hark = moves["Hark"];
        stand.At(0f, still);
    }

    public PersonMove MoveOf(PersonAct a) => a.move == null ? null : moves[a.move];

    public float SecondsOf(PersonAct a) => a.seconds > 0f ? a.seconds : MoveOf(a).seconds;

    public void Face(PersonAct a, float t, float[] into, out Vector2 gaze)
    {
        System.Array.Clear(into, 0, into.Length);
        gaze = Vector2.zero;
        if (MoveOf(a) is { } m)
        {
            m.At(a.once ? Mathf.Min(t, m.seconds) : t, now);
            float w = Shown(a, m, t);
            for (int i = 0; i < into.Length && i < now.face.Length; i++) into[i] = now.face[i] * w;
            gaze = now.gaze * w;
        }
        into[(int)a.look] = Mathf.Max(into[(int)a.look], a.much);
    }

    static float Shown(PersonAct a, PersonMove m, float t) => a.once ? PersonTurns.Soft(t / Eases) * PersonTurns.Soft((m.seconds + Eases - t) / Eases) : 1f;

    static float Side(int s) => s == 0 ? -1f : 1f;

    public PersonPose Lay(PersonPose p, PersonAct a, float t, float seat = SeatHigh)
    {
        float k = p.frame.share;
        var m = MoveOf(a);
        bool own = a.posture is Posture.Own or Posture.Go;
        if (own) m.At(a.once ? Mathf.Min(t, m.seconds) : t, now);
        else if (a.posture == Posture.Stand && a.hands == HandJob.None) hark.At(0f, now);
        else now.Take(still);
        p.FromWhole(now.whole, now.hips * p.frame.hip).Stoop();
        if (a.posture == Posture.Lying) return Asleep(p, a.hands != HandJob.None, t);
        if (own)
        {
            if (a.movesSeat >= 0f) Reseat(p, seat - a.movesSeat * k);
            Reach(p, m, t, false);
            Gait(p, a);
        }
        else
        {
            Down(p, a, seat, t);
            if (m != null) Over(p, a, m, t);
        }
        if (a.hands != HandJob.None && (m == null || own)) PersonHands.Lay(p, a, t);
        if (own && a.movesSeat < 0f) Grounded(p, a.grounds);
        return p;
    }

    PersonPose Asleep(PersonPose p, bool side, float t)
    {
        float k = p.frame.share, breath = 0.02f * Mathf.Sin(t * 0.785f);
        p.Turn(PersonBones.Chest, PersonTurns.About(Vector3.right, breath + (side ? 0.12f : 0f)));
        p.Turn(PersonBones.Head, PersonTurns.About(Vector3.right, side ? 0.2f : 0.12f));
        for (int s = 0; s < 2 && !side; s++) p.Turn(PersonBones.Foot(s), PersonTurns.About(Vector3.right, ToesFall));
        p.Solve();
        var down = PersonTurns.About(Vector3.right, -Mathf.PI * 0.5f);
        for (int b = 0; b < PersonBones.Count; b++) wholes[b] = (side ? PersonTurns.About(Vector3.forward, SideRoll(b)) * down : down) * p.whole[b];
        p.FromWhole(wholes, p.hips);
        var middle = p.at[PersonBones.Hips];
        p.hips += new Vector3(-middle.x, (side ? SideHigh : LyingHigh) * k - middle.y, -middle.z);
        p.Solve();
        if (side) Curls(p, k);
        return p;
    }

    static float SideRoll(int bone) => bone switch
    {
        PersonBones.Spine => 0.95f,
        PersonBones.Chest => 0.75f,
        _ => PersonBones.Groups[bone] switch { LimbGroup.Hips or LimbGroup.Legs => 1.15f, LimbGroup.Head => 0.8f, _ => 0.55f },
    };

    static void Curls(PersonPose p, float k)
    {
        Vector3 hip = p.at[PersonBones.Thigh(0)], over = p.at[PersonBones.Thigh(1)], under = p.at[PersonBones.UpperArm(0)], upper = p.at[PersonBones.UpperArm(1)];
        p.Leg(0, new Vector3(hip.x - 0.12f * k, 0.11f * k, hip.z + 0.6f * k), new Vector3(-1f, -0.08f, 0f));
        p.Leg(1, new Vector3(over.x - 0.16f * k, 0.13f * k, over.z + 0.7f * k), new Vector3(-1f, -0.35f, 0f));
        p.Arm(0, new Vector3(under.x - 0.16f * k, 0.075f * k, under.z - 0.06f * k), new Vector3(-0.3f, 0f, 1f));
        p.Arm(1, new Vector3(upper.x + 0.08f * k, 0.075f * k, upper.z + 0.42f * k), new Vector3(1f, -0.35f, 0f));
        p.Solve();
    }

    void Reach(PersonPose p, PersonMove m, float t, bool nearOnly)
    {
        player.Only(m, t);
        for (int s = 0; s < 2; s++) player.Reach(p, s == 0 && !(nearOnly && MeetsWorld(m, 0)), s == 1 && !(nearOnly && MeetsWorld(m, 1)));
    }

    static bool MeetsWorld(PersonMove m, int hand)
    {
        foreach (var x in m.meetings)
            if (x.hand == hand && x.on is MeetsAt.World or MeetsAt.Hip or MeetsAt.Knee) return true;
        return false;
    }

    void Over(PersonPose p, PersonAct a, PersonMove m, float t)
    {
        float w = Shown(a, m, t);
        PersonHands.Lay(p, a, t);
        if (w <= 0f) return;
        Rested(p);
        m.At(a.once ? Mathf.Min(t, m.seconds) : t, now);
        for (int b = 0; b < PersonBones.Count; b++)
        {
            var g = PersonBones.Groups[b];
            if (g is LimbGroup.Hips or LimbGroup.Legs || !m.Owns(g)) continue;
            p.turned[b] = g is LimbGroup.Trunk or LimbGroup.Head ? p.turned[b] * PersonTurns.Mix(Quaternion.identity, PersonTurns.Undone(still.turned[b]) * now.turned[b], w * Bends) : PersonTurns.Mix(p.turned[b], now.turned[b], w);
        }
        p.Solve();
        if (a.posture != Posture.Stand)
            for (int s = 0; s < 2; s++) KeepsLow(p, s);
        if (w > 0.99f) Reach(p, m, t, true);
    }

    void Rested(PersonPose p) => System.Array.Copy(p.turned, rested, rested.Length);

    void KeepsLow(PersonPose p, int side)
    {
        float k = p.frame.share, up = PersonTurns.Soft((p.at[PersonBones.Hand(side)].y - p.at[PersonBones.Thigh(side)].y + 0.02f * k) / (0.16f * k));
        if (up >= 1f) return;
        var arm = side == 0 ? LimbGroup.LeftArm : LimbGroup.RightArm;
        for (int b = 0; b < PersonBones.Count; b++)
            if (PersonBones.Groups[b] == arm) p.turned[b] = PersonTurns.Mix(rested[b], p.turned[b], up);
        p.Solve();
    }

    static void Reseat(PersonPose p, float up)
    {
        Vector3 left = p.at[PersonBones.Foot(0)], right = p.at[PersonBones.Foot(1)], leftKnee = Knee(p, 0), rightKnee = Knee(p, 1);
        Quaternion leftFoot = p.whole[PersonBones.Foot(0)], rightFoot = p.whole[PersonBones.Foot(1)];
        p.hips += Vector3.up * up;
        p.Solve();
        p.Leg(0, left, leftKnee, leftFoot);
        p.Leg(1, right, rightKnee, rightFoot);
    }

    static void Gait(PersonPose p, PersonAct a)
    {
        if (a.stride == 1f && a.stoops == 0f && a.leans == 0f) return;
        float k = p.frame.share;
        Vector3 left = p.at[PersonBones.Foot(0)], right = p.at[PersonBones.Foot(1)], leftKnee = Knee(p, 0), rightKnee = Knee(p, 1);
        Quaternion leftFoot = p.whole[PersonBones.Foot(0)], rightFoot = p.whole[PersonBones.Foot(1)];
        float under = p.at[PersonBones.Hips].z;
        left.z = under + (left.z - under) * a.stride;
        right.z = under + (right.z - under) * a.stride;
        p.hips += Vector3.down * (a.stoops * k);
        p.Solve();
        if (a.leans != 0f) Lean(p, a.leans, -a.leans * 0.7f);
        p.Leg(0, left, leftKnee, PersonTurns.Mix(Quaternion.identity, leftFoot, a.stride));
        p.Leg(1, right, rightKnee, PersonTurns.Mix(Quaternion.identity, rightFoot, a.stride));
    }

    static void Grounded(PersonPose p, bool lets)
    {
        float lowest = lets ? float.PositiveInfinity : 0f;
        for (int s = 0; s < 2; s++)
        {
            int foot = PersonBones.Foot(s), toes = PersonBones.Toes(s);
            lowest = Mathf.Min(lowest, p.at[toes].y - p.frame.joints[toes].y - ToeDeep * p.frame.share * (1f - (p.whole[foot] * Vector3.up).y));
            lowest = Mathf.Min(lowest, (p.at[foot] + p.whole[foot] * new Vector3(0f, -p.frame.Ankle(s), -0.045f * p.frame.share)).y);
        }
        if (lowest > -0.004f && (!lets || lowest < 0.004f)) return;
        p.hips += Vector3.up * -lowest;
        p.Solve();
    }

    static Vector3 Knee(PersonPose p, int side) => p.Bend(PersonBones.Thigh(side), PersonBones.Shin(side), PersonBones.Foot(side)) + new Vector3(0f, 0f, 0.02f);

    static void Lean(PersonPose p, float forward, float head)
    {
        p.Turn(PersonBones.Spine, PersonTurns.About(Vector3.right, forward * 0.4f));
        p.Turn(PersonBones.Chest, PersonTurns.About(Vector3.right, forward * 0.3f));
        p.Turn(PersonBones.UpperChest, PersonTurns.About(Vector3.right, forward * 0.3f));
        p.Turn(PersonBones.Neck, PersonTurns.About(Vector3.right, head * 0.4f));
        p.Turn(PersonBones.Head, PersonTurns.About(Vector3.right, head * 0.6f));
        p.Solve();
    }

    static void HipsTo(PersonPose p, float high, float back)
    {
        var hip = (p.at[PersonBones.Thigh(0)] + p.at[PersonBones.Thigh(1)]) * 0.5f;
        p.hips += new Vector3(-hip.x, high - hip.y, back - hip.z);
        p.Solve();
    }

    static void Feet(PersonPose p, float wide, float ahead, float apart, Vector3 knee, float pitch = 0f, float up = 0f)
    {
        float k = p.frame.share;
        for (int s = 0; s < 2; s++)
        {
            float x = Side(s);
            p.Leg(s, new Vector3(x * wide * k, p.frame.Ankle(s) + up * k, (ahead + (s == 0 ? apart : -apart)) * k), new Vector3(x * knee.x, knee.y, knee.z), PersonTurns.About(Vector3.up, x * 0.25f) * PersonTurns.About(Vector3.right, pitch));
        }
    }

    void Down(PersonPose p, PersonAct a, float seat, float t)
    {
        float k = p.frame.share, breath = 0.012f * Mathf.Sin(t * 1.4f);
        var (lean, head) = PersonHands.Leans(a);
        switch (a.posture)
        {
            case Posture.Stand:
                if (a.hands != HandJob.None) Lean(p, lean + breath, head);
                break;
            case Posture.Seat:
                HipsTo(p, seat + SeatPad * k, 0f);
                Lean(p, 0.1f + lean + breath, head - 0.06f);
                Feet(p, 0.15f, 0.42f, 0.03f, new Vector3(0.16f, 0.5f, 1f), 0f, Mathf.Max(0f, seat / k + SeatPad - p.frame.LegLength(0) / k * 0.52f - p.frame.Ankle(0) / k));
                break;
            case Posture.Floor:
                HipsTo(p, FloorPad * k, 0f);
                Lean(p, 0.12f + lean + breath, head - 0.08f);
                for (int s = 0; s < 2; s++)
                {
                    float x = Side(s);
                    p.Leg(s, new Vector3(-x * 0.12f * k, 0.1f * k, (s == 0 ? 0.33f : 0.22f) * k), new Vector3(x, 0.32f, 0.45f), PersonTurns.About(Vector3.up, -x * 0.95f) * PersonTurns.About(Vector3.forward, -x * 0.75f) * PersonTurns.About(Vector3.right, 0.35f));
                }
                break;
            case Posture.KneesUp:
                HipsTo(p, FloorPad * k, 0f);
                Lean(p, 0.16f + lean + breath, head - 0.1f);
                Feet(p, 0.09f, 0.4f, 0.01f, new Vector3(0.05f, 1f, 0.6f));
                break;
            case Posture.Squat:
                HipsTo(p, SquatHigh * k, -0.1f * k);
                Lean(p, 0.5f + lean + breath, head - 0.3f);
                Feet(p, 0.15f, 0.04f, 0.03f, new Vector3(0.3f, 0.5f, 1f), 0.16f, 0.015f);
                break;
            case Posture.Kneel:
                HipsTo(p, KneelHigh * k, -0.12f * k);
                Lean(p, 0.18f + lean + breath, head - 0.1f);
                for (int s = 0; s < 2; s++) p.Leg(s, new Vector3(Side(s) * 0.1f * k, 0.075f * k, -0.24f * k), new Vector3(Side(s) * 0.12f, -0.35f, 1f), PersonTurns.About(Vector3.right, 2.72f));
                break;
            case Posture.Curled:
                HipsTo(p, 0f, 0f);
                Lean(p, 0.55f + 0.6f * breath, head + 0.25f);
                for (int s = 0; s < 2; s++) p.Leg(s, new Vector3(Side(s) * 0.085f * k, (s == 0 ? -0.36f : -0.3f) * k, (s == 0 ? 0.1f : 0.02f) * k), new Vector3(0f, 0.35f, 1f), PersonTurns.About(Vector3.right, 0.9f));
                break;
            case Posture.Back:
                HipsTo(p, 0f, 0f);
                Lean(p, 0.2f + breath, head - 0.05f);
                for (int s = 0; s < 2; s++) p.Leg(s, new Vector3(Side(s) * 0.27f * k, -0.4f * k, 0.24f * k), new Vector3(Side(s) * 0.6f, 0.4f, 1f), PersonTurns.About(Vector3.right, 0.5f));
                break;
        }
    }

    public void Between(PersonPose into, PersonPose from, float u)
    {
        if (u >= 1f) return;
        Vector3 a0 = from.at[PersonBones.Foot(0)], a1 = from.at[PersonBones.Foot(1)], b0 = into.at[PersonBones.Foot(0)], b1 = into.at[PersonBones.Foot(1)];
        Vector3 k0 = Vector3.Lerp(Knee(from, 0), Knee(into, 0), u), k1 = Vector3.Lerp(Knee(from, 1), Knee(into, 1), u);
        for (int b = 0; b < PersonBones.Count; b++) wholes[b] = PersonTurns.Mix(from.whole[b], into.whole[b], MovePlayer.Share(PersonBones.Groups[b], u));
        float hips = MovePlayer.Share(LimbGroup.Hips, u), lift = Mathf.Sin(Mathf.PI * Mathf.Clamp01(u)) * 0.05f * into.frame.share;
        into.FromWhole(wholes, Vector3.Lerp(from.hips, into.hips, hips));
        for (int s = 0; s < 2; s++)
        {
            Vector3 a = s == 0 ? a0 : a1, b = s == 0 ? b0 : b1;
            float v = PersonTurns.Soft(s == 0 ? u * 1.6f : u * 1.6f - 0.6f);
            bool moves = (a - b).sqrMagnitude > 0.0004f;
            into.Leg(s, Vector3.Lerp(a, b, v) + Vector3.up * (moves ? lift * Mathf.Sin(Mathf.PI * v) : 0f), s == 0 ? k0 : k1, into.whole[PersonBones.Foot(s)]);
        }
    }
}
