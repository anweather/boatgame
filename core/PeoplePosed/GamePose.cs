// One pose the game puts a player's body in, laid on a person's own bones with no Unity by the sums RobotBody uses (BodyPose, FingerSums, LowGrip): a move's moment, a kneel, a hand closed on a bar, and how far the palm is from what it holds. The poses themselves are GamePoses.cs; the player's tests kneel at the raft's holds with it (Tests.Player/HoldsOfTheRaftTests.cs).
using System.Collections.Generic;
using System.Globalization;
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

    public float PalmAdds(int side, float round) => FingerSums.Adds(hands[side], FingerSums.Close(hands[side], round));

    public float PalmOff(int side) => held[side] is { } h ? (pose.at[PersonBones.Hand(side)] + pose.whole[PersonBones.Hand(side)] * FingerSums.Close(hands[side], h.round).centre - h.at).magnitude : 0f;

    public string Measured()
    {
        var inv = CultureInfo.InvariantCulture;
        float palm = 0f, sole = float.PositiveInfinity, elbow = float.PositiveInfinity;
        for (int s = 0; s < 2; s++)
        {
            palm = Mathf.Max(palm, PalmOff(s));
            sole = Mathf.Min(sole, pose.at[PersonBones.Foot(s)].y - pose.frame.Ankle(s));
            var axis = (pose.at[PersonBones.Neck] - pose.at[PersonBones.Hips]).normalized;
            var off = pose.at[PersonBones.LowerArm(s)] - pose.at[PersonBones.Hips];
            float along = Vector3.Dot(off, axis);
            if (along > 0f) elbow = Mathf.Min(elbow, (off - axis * along).magnitude);
        }
        return string.Format(inv, "{0:0.0} {1:0.0} {2:0.0}", held[0] == null && held[1] == null ? -1f : palm * 100f, afloat ? 0f : sole * 100f, float.IsInfinity(elbow) ? 99f : elbow * 100f);
    }
}
