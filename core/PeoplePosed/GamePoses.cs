// The poses the game itself puts a player's body in, laid on the people with no Unity, by the same plain sums RobotBody uses (BodyPose, FingerSums, LowGrip) on the person's own bones, and the life laid over them (PersonLaying): standing, walking, running, rowing, hauling, at the helm, sitting, lying, swimming, holding a log. The standing and the going under them are our own moves' (Stand, Walk, Chase), for the game's motions are Unity's and not in the repository. Each is measured: the palms from what they hold, the soles from the ground, the elbows from the chest.
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using UnityEngine;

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
