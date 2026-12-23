// The poses the game itself puts a player's body in, laid on the people with no Unity, by the same plain sums RobotBody uses (BodyPose, FingerSums, LowGrip) on the person's own bones, and the life laid over them (PersonLaying): standing, walking, running, rowing, hauling, at the helm, sitting, lying, swimming, holding a log. The standing and the going under them are our own moves' (Stand, Walk, Chase), for the game's motions are Unity's and not in the repository. Each is measured: the palms from what they hold, the soles from the ground, the elbows from the chest.
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using UnityEngine;

public sealed class GamePose
{
    public readonly PersonPose pose;
    public readonly BodyKnown known = new();
    public readonly List<(Vector3 a, Vector3 b, float round)> bars = new();
    readonly FingerSums.Hand[] hands = new FingerSums.Hand[2];
    readonly (Vector3 at, float round)?[] held = new (Vector3, float)?[2];
    public Quaternion tipped = Quaternion.identity;
    public bool free, afloat;

    public GamePose(PersonFrame frame)
    {
        pose = new PersonPose(frame);
        for (int s = 0; s < 2; s++)
        {
            var at = new Vector3[FingerSums.Fingers, FingerSums.Joints + 1];
            for (int f = 0; f < FingerSums.Fingers; f++)
            {
                for (int j = 0; j < FingerSums.Joints; j++) at[f, j] = frame.joints[Finger(s, f, j)] - frame.joints[PersonBones.Hand(s)];
                at[f, FingerSums.Joints] = FingerSums.Tip(at[f, 1], at[f, 2]);
            }
            hands[s] = new FingerSums.Hand(at, s);
        }
    }

    static readonly string[] fingers = { "Thumb", "Index", "Middle", "Ring", "Little" }, parts = { "Proximal", "Intermediate", "Distal" };

    static int Finger(int side, int f, int j) => PersonBones.Of((side == 0 ? "Left" : "Right") + fingers[f] + parts[j]);

    public GamePose From(PersonMove move, float t)
    {
        var now = new MoveNow();
        move.At(t, now);
        pose.FromWhole(now.whole, now.hips * pose.frame.hip).Stoop();
        return this;
    }

    public void Stands(in LowGrip.Stance s)
    {
        pose.hips += s.hips - (pose.at[PersonBones.Thigh(0)] + pose.at[PersonBones.Thigh(1)]) * 0.5f;
        pose.turned[PersonBones.Hips] = Quaternion.identity;
        pose.turned[PersonBones.Spine] = Quaternion.AngleAxis(s.lean, Vector3.right);
        pose.turned[PersonBones.Chest] = pose.turned[PersonBones.UpperChest] = Quaternion.identity;
        pose.turned[PersonBones.Neck] = pose.turned[PersonBones.Head] = Quaternion.AngleAxis(-s.headUp * 0.5f, Vector3.right);
        pose.Solve();
        for (int i = 0; i < 2; i++) pose.Leg(i, s.Ankle(i), s.Knee(i), Quaternion.AngleAxis(s.Foot(i), Vector3.right));
    }

    public void Holds(int side, Vector3 at, Vector3 along, float round, bool draws = true, float half = 0.5f)
    {
        float s = side == 0 ? -1f : 1f;
        var shut = FingerSums.Close(hands[side], round);
        var bend = Vector3.down + Vector3.right * (0.6f * s) + Vector3.back * 0.3f;
        var toward = (Vector3.down * 0.6f + Vector3.forward * 0.45f - Vector3.right * (s * 0.3f)).normalized;
        var forearm = at - Vector3.Lerp(pose.at[PersonBones.UpperArm(side)], at + bend * 0.3f, 0.5f);
        var turn = Quaternion.identity;
        for (int k = 0; k < 3; k++)
        {
            turn = FingerSums.OnBar(hands[side], forearm.normalized, along.normalized, toward);
            pose.Limb(PersonBones.UpperArm(side), PersonBones.LowerArm(side), PersonBones.Hand(side), at - turn * shut.centre, bend, turn);
            forearm = pose.at[PersonBones.Hand(side)] - pose.at[PersonBones.LowerArm(side)];
        }
        pose.Arm(side, at - turn * shut.centre, bend, turn);
        for (int f = 0; f < FingerSums.Fingers; f++)
            for (int j = 0; j < FingerSums.Joints; j++) pose.turned[Finger(side, f, j)] = PersonTurns.Undone(j == 0 ? Quaternion.identity : shut.turns[f, j - 1]) * shut.turns[f, j];
        pose.Solve();
        held[side] = (at, round);
        if (side == 0) known.leftFree = false;
        else known.rightFree = false;
        if (draws) bars.Add((at - along.normalized * half, at + along.normalized * half, round));
    }

    public LowGrip.Build Build
    {
        get
        {
            var f = pose.frame;
            int thigh = PersonBones.Thigh(0), shin = PersonBones.Shin(0), foot = PersonBones.Foot(0);
            return new LowGrip.Build(f.joints[thigh].y, f.Apart(thigh, shin), f.Apart(shin, foot), f.Ankle(0), f.EyeHeight, f.EyeAt.z - f.joints[thigh].z);
        }
    }

    public string Measured()
    {
        var inv = CultureInfo.InvariantCulture;
        float palm = 0f, sole = float.PositiveInfinity, elbow = float.PositiveInfinity;
        for (int s = 0; s < 2; s++)
        {
            if (held[s] is { } h)
            {
                var shut = FingerSums.Close(hands[s], h.round);
                palm = Mathf.Max(palm, (pose.at[PersonBones.Hand(s)] + pose.whole[PersonBones.Hand(s)] * shut.centre - h.at).magnitude);
            }
            sole = Mathf.Min(sole, pose.at[PersonBones.Foot(s)].y - pose.frame.Ankle(s));
            var axis = (pose.at[PersonBones.Neck] - pose.at[PersonBones.Hips]).normalized;
            var off = pose.at[PersonBones.LowerArm(s)] - pose.at[PersonBones.Hips];
            float along = Vector3.Dot(off, axis);
            if (along > 0f) elbow = Mathf.Min(elbow, (off - axis * along).magnitude);
        }
        return string.Format(inv, "{0:0.0} {1:0.0} {2:0.0}", held[0] == null && held[1] == null ? -1f : palm * 100f, afloat ? 0f : sole * 100f, float.IsInfinity(elbow) ? 99f : elbow * 100f);
    }
}

public static class GamePoses
{
    public static readonly string[] Names = { "standing", "walking", "running", "holding a log", "sitting", "at the helm", "hauling the sheet", "rowing the raft", "swimming", "lying" };

    static float ShoulderHigh(PersonPose p) => (p.at[PersonBones.UpperArm(0)].y + p.at[PersonBones.UpperArm(1)].y) * 0.5f;

    static Vector3 Stepped(GamePose g, int side, Vector3 at)
    {
        var shoulder = g.pose.at[PersonBones.UpperArm(side)];
        return at - Grips.Step(shoulder, at, g.pose.frame.ArmLength(side) * 0.95f);
    }

    static void Down(GamePose g, float grip, float swayed)
    {
        float lower = 0f, arm = g.pose.frame.ArmLength(0);
        for (int i = 0; i < 12; i++)
        {
            g.Stands(swayed == 0f ? LowGrip.OneKnee(g.Build, 1f - lower, 1) : LowGrip.Rower(g.Build, 1f - lower, swayed));
            lower = Mathf.Max(lower, LowGrip.Lower(ShoulderHigh(g.pose) + lower, grip, arm));
        }
    }

    public static GamePose Of(string name, PersonFrame f, PersonMoves moves)
    {
        var g = new GamePose(f).From(moves["Stand"], 0f);
        float k = f.share;
        Vector3 right = Vector3.right, up = Vector3.up, ahead = Vector3.forward;
        switch (name)
        {
            case "standing": g.free = true; break;
            case "walking": g.From(moves["Walk"], 0.3f); break;
            case "running": g.From(moves["Chase"], 0.12f); break;
            case "holding a log":
                float high = f.joints[PersonBones.UpperArm(0)].y - 0.36f * k;
                g.Holds(0, new Vector3(-0.2f, high, 0.32f * k), right, 0.06f, false);
                g.Holds(1, new Vector3(0.2f, high, 0.32f * k), right, 0.06f, false);
                g.bars.Add((new Vector3(-0.75f, high, 0.32f * k), new Vector3(0.75f, high, 0.32f * k), 0.06f));
                break;
            case "sitting":
                float seat = PlayerFigures.Seat(f.name);
                g.pose.hips += up * (seat - g.pose.at[PersonBones.Hips].y);
                g.pose.Solve();
                for (int i = 0; i < 2; i++)
                {
                    float s = i == 0 ? -1f : 1f;
                    g.pose.Leg(i, BodyPose.SeatFoot(g.pose.at[PersonBones.Hips], ahead, right, s, seat, f.Ankle(i)), BodyPose.SeatKnee(right, s, ahead));
                }
                for (int i = 0; i < 2; i++)
                {
                    var knee = g.pose.at[PersonBones.Shin(i)];
                    var shin = (g.pose.at[PersonBones.Foot(i)] - knee).normalized;
                    g.Holds(i, knee + shin * 0.05f, shin, 0.062f, false);
                }
                g.known.leftFree = g.known.rightFree = true;
                g.known.seated = true;
                break;
            case "at the helm":
                Down(g, 0.32f, 0f);
                g.Holds(1, Stepped(g, 1, new Vector3(0.26f, 0.32f, 0.22f)), new Vector3(-0.15f, 0.05f, 1f), 0.022f, true, 0.45f);
                g.known.Is(BodyTell.SomeoneSpeaks, 1f, new Vector3(-2f, 1.2f, 2.5f));
                break;
            case "hauling the sheet":
                Down(g, 0.34f, 0f);
                var line = new Vector3(-0.25f, 0.45f, 1f);
                var eased = Stepped(g, 0, new Vector3(0.12f, 0.5f, 0.42f));
                g.Holds(0, eased, line, 0.012f, true, 0.5f);
                g.Holds(1, eased - line.normalized * 0.2f, line, 0.012f, false);
                g.known.Is(BodyTell.Hauling, 1f);
                break;
            case "rowing the raft":
                Down(g, 0.42f, 0.14f);
                g.Holds(0, Stepped(g, 0, new Vector3(-0.17f, 0.42f, 0.42f)), new Vector3(1f, 0.12f, 0.1f), 0.024f, true, 0.6f);
                g.Holds(1, Stepped(g, 1, new Vector3(0.17f, 0.42f, 0.42f)), new Vector3(1f, -0.12f, -0.1f), 0.024f, true, 0.6f);
                g.known.Is(BodyTell.Hauling, 0.8f);
                break;
            case "swimming":
                g.afloat = true;
                g.pose.hips += up * BodyPose.HipsLift(1f);
                g.pose.turned[PersonBones.Hips] = Quaternion.AngleAxis(BodyPose.HipsLean(1f, 0f), right);
                g.pose.turned[PersonBones.Neck] = g.pose.turned[PersonBones.Head] = Quaternion.AngleAxis(-24f, right);
                g.pose.Solve();
                var spine = g.pose.whole[PersonBones.UpperChest] * up;
                var front = Vector3.Cross(right, spine);
                for (int i = 0; i < 2; i++)
                {
                    var side = right * (i == 0 ? -1f : 1f);
                    g.pose.Arm(i, BodyPose.SwimArmTo(g.pose.at[PersonBones.UpperArm(i)], spine, side, front, 0.12f, 1f), BodyPose.SwimElbow(side, spine, front));
                    g.pose.Leg(i, BodyPose.SwimLegTo(g.pose.at[PersonBones.Thigh(i)], -spine, side, front, f.LegLength(i), 0.12f, 1f), BodyPose.SwimKnee(-spine, side, front));
                }
                g.known.leftFree = g.known.rightFree = false;
                break;
            case "lying":
                g.tipped = Quaternion.AngleAxis(-90f, right);
                g.known.leftFree = g.known.rightFree = false;
                break;
        }
        return g;
    }

    public static PersonLaying Laid(GamePose g, PersonMoves moves, float seconds)
    {
        var laying = new PersonLaying(g.pose.frame, moves, 5);
        var wholes = (Quaternion[])g.pose.whole.Clone();
        var hips = g.pose.hips;
        for (float t = 0f; t < seconds; t += 1f / 60f) laying.Lay(wholes, hips, g.known, g.free, Vector2.zero, 0f, 1f / 60f);
        g.pose.FromWhole(laying.Pose.whole, laying.Pose.hips);
        return laying;
    }

    public static void Write(Dictionary<string, PersonFrame> frames, PersonMoves moves, string to)
    {
        using var w = new BinaryWriter(File.Create(to));
        var told = new StringBuilder();
        var inv = CultureInfo.InvariantCulture;
        string V(Vector3 v) => string.Format(inv, "{0:0.####} {1:0.####} {2:0.####}", v.x, v.y, v.z);
        foreach (var f in frames.Values)
        {
            if (f.child) continue;
            foreach (var name in Names)
            {
                var g = Of(name, f, moves);
                var laying = Laid(g, moves, 1.5f);
                if (name == "lying") laying.Face[(int)FaceShape.Blink] = 1f;
                Program.Write(w, g.pose, laying.Face);
                told.Append("pose ").Append(f.name).Append(' ').Append(name.Replace(' ', '_')).Append(' ').Append(string.Format(inv, "{0:0.####} {1:0.####}", g.tipped.x, g.tipped.w)).Append(' ').Append(g.Measured()).Append('\n');
                foreach (var (a, b, round) in g.bars) told.Append("bar ").Append(V(a)).Append(' ').Append(V(b)).Append(' ').Append(round.ToString("0.###", inv)).Append('\n');
            }
        }
        File.WriteAllText(to + ".txt", told.ToString());
    }
}
