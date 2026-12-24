using UnityEngine;

// A raptor put into a pose (K44): from where its feet are, how low it has sunk, how far its neck is put out, which way its head is turned and cocked, how open its wings and its tail are, the bones of RaptorBody in the island's own places.
public sealed class RaptorPose
{
    public readonly BeastBones bones = RaptorBody.Bones();
    public readonly Vector3[] foot = new Vector3[2];
    public readonly float[] footTurn = new float[2], heel = new float[2], tailYaw = new float[RaptorBody.TailBones], tailPitch = new float[RaptorBody.TailBones];
    public BeastBones.Bone stands;
    public float size = 1f, sunk, pitch, roll, aside, stretched, neckYaw, headYaw, headPitch, headRoll, bob, jaw, lids, breath, wings, folded;

    static readonly float[] stood = { 38f, 72f, 88f, 80f, 58f }, reached = { 12f, 20f, 18f, 8f, 2f }, lain = { 20f, 60f, 105f, 95f, 40f };

    public void Pose()
    {
        var b = bones;
        float cr = Mathf.Cos(roll), sr = Mathf.Sin(roll);
        var t = BeastBones.Turn(pitch, 0f);
        var trunk = new BeastBones.Bone { at = b.rest[RaptorBody.Pelvis].at + new Vector3(aside, -sunk, 0f), z = t.z, x = t.x * cr + t.y * sr, y = t.y * cr - t.x * sr };
        b.posed[RaptorBody.Pelvis] = trunk;
        b.Carry(RaptorBody.Chest, RaptorBody.Pelvis, BeastBones.Turn(0.05f * folded, neckYaw * 0.12f));
        b.posed[RaptorBody.Chest] = b.posed[RaptorBody.Chest].Scaled(1f + 0.02f * breath + 0.1f * folded, 1f + 0.015f * breath, 1f);
        var on = b.Moved(RaptorBody.Chest, b.rest[RaptorBody.Neck].at);
        float turned = Mathf.Atan2(b.posed[RaptorBody.Chest].z.x, b.posed[RaptorBody.Chest].z.z);
        for (int k = 0; k < RaptorBody.NeckBones; k++)
        {
            float up = Mathf.Lerp(Mathf.Lerp(stood[k], reached[k], stretched), lain[k], folded) * Mathf.Deg2Rad;
            up += (k < 2 ? -bob : bob * 0.8f) + pitch * 0.4f;
            turned += neckYaw * 0.2f;
            b.posed[RaptorBody.Neck + k] = BeastBones.Bone.Of(on, new Vector3(Mathf.Sin(turned) * Mathf.Cos(up), Mathf.Sin(up), Mathf.Cos(turned) * Mathf.Cos(up)), Mathf.Abs(up) > 1.45f ? -new Vector3(Mathf.Sin(turned), 0f, Mathf.Cos(turned)) : Vector3.up);
            on += b.posed[RaptorBody.Neck + k].z * RaptorBody.NeckBone;
        }
        var h = BeastBones.Turn(headPitch, turned + headYaw);
        float ch = Mathf.Cos(headRoll), sh = Mathf.Sin(headRoll);
        b.posed[RaptorBody.Head] = new BeastBones.Bone { at = on, z = h.z, x = h.x * ch + h.y * sh, y = h.y * ch - h.x * sh };
        b.Carry(RaptorBody.Jaw, RaptorBody.Head, BeastBones.Turn(-0.5f * jaw, 0f));
        b.Carry(RaptorBody.Lids, RaptorBody.Head, BeastBones.Turn(-0.2f - 1.05f * lids, 0f));
        for (int k = 0; k < RaptorBody.TailBones; k++) b.Carry(RaptorBody.Tail + k, k == 0 ? RaptorBody.Pelvis : RaptorBody.Tail + k - 1, BeastBones.Turn(tailPitch[k], tailYaw[k]));
        for (int leg = 0; leg < 2; leg++) Leg(leg);
        for (int arm = 0; arm < 2; arm++)
        {
            float side = RaptorBody.Side(arm);
            int a = RaptorBody.Wings + arm * 3;
            b.Carry(a, RaptorBody.Chest, BeastBones.Turn(0.75f * wings, side * -1.1f * wings));
            b.Carry(a + 1, a, BeastBones.Turn(0.3f * wings, side * 0.75f * wings));
            b.Carry(a + 2, a + 1, BeastBones.Turn(0.35f * wings, side * 0.3f * wings));
        }
    }

    void Leg(int leg)
    {
        var b = bones;
        int l = RaptorBody.Legs + leg * 4;
        float side = RaptorBody.Side(leg), upper = (b.rest[l + 1].at - b.rest[l].at).magnitude, lower = b.lowerLong[l + 1], shank = b.lowerLong[l + 2];
        var hip = b.Moved(RaptorBody.Pelvis, b.rest[l].at);
        var way = new Vector3(Mathf.Sin(footTurn[leg]), 0f, Mathf.Cos(footTurn[leg]));
        float raised = heel[leg] * 0.12f;
        var toes = foot[leg] + Vector3.up * (RaptorBody.ToeTall + raised) + way * (heel[leg] * 0.05f);
        float lean = Mathf.Lerp(Mathf.Clamp((toes - hip).z * 1.1f, -0.5f, 0.5f) + 0.47f + heel[leg] * 0.75f, 1.35f, folded);
        var ankle = toes + (Vector3.up * Mathf.Cos(lean) - way * Mathf.Sin(lean)) * shank;
        var bend = way + Vector3.right * (side * 0.22f) + Vector3.up * 0.1f;
        var knee = BeastBones.Knee(hip, ankle, upper, lower, bend);
        b.Limb(l, l + 1, hip, knee, ankle, bend);
        b.posed[l + 2] = BeastBones.Bone.Of(ankle, toes - ankle, way);
        float tip = -heel[leg] * 0.95f, ct = Mathf.Cos(tip), st = Mathf.Sin(tip);
        var sole = BeastBones.Bone.Of(Vector3.zero, way, Vector3.up);
        var tilted = new BeastBones.Bone { x = sole.x, y = sole.y * ct - sole.z * st, z = sole.z * ct + sole.y * st };
        tilted.at = toes - tilted.y * RaptorBody.ToeTall;
        b.posed[l + 3] = tilted;
    }

    public void Write(Matrix4x4[] into, int from)
    {
        var s = stands.Scaled(size, size, size);
        for (int k = 0; k < RaptorBody.Count; k++) into[from + k] = bones.Matrix(k, s);
    }
}
