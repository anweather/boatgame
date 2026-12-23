using UnityEngine;

// A long-neck put into a pose (K44): from where its feet are, how far its chest and its hips have sunk, how its neck and its tail bend bone by bone, how it breathes, blinks and chews, the bones of LongNeckBody in the island's own places. Nothing here knows why it stands so (LongNeckActs does).
public sealed class LongNeckPose
{
    public readonly BeastBones bones;
    public readonly Vector3[] foot = new Vector3[4];
    public readonly float[] footTurn = new float[4], heel = new float[4], load = new float[4], neckPitch = new float[LongNeckBody.NeckBones], neckYaw = new float[LongNeckBody.NeckBones], tailPitch = new float[LongNeckBody.TailBones], tailYaw = new float[LongNeckBody.TailBones];
    public BeastBones.Bone stands;
    public float size = 1f, neck = 0.42f, chestDrop, hipDrop, chestRoll, hipRoll, chestAside, hipAside, folded, breath, jaw, lids, headPitch, headYaw, headRoll;
    readonly bool calf;

    static readonly float[] at = { -0.55f, 0.18f, 0.42f, 1.08f };
    static readonly float[,] rise = { { 2f, -31f, -26f, -14f }, { 26f, 40f, 24f, 4f }, { 25f, 46f, 46f, 26f }, { 56f, 80f, 80f, 50f } };

    public LongNeckPose(bool calf)
    {
        this.calf = calf;
        bones = LongNeckBody.Bones(calf);
    }

    public static float Rise(float neck, float t)
    {
        int k = neck < at[1] ? 0 : neck < at[2] ? 1 : 2;
        float u = Mathf.Clamp01((neck - at[k]) / (at[k + 1] - at[k])), x = Mathf.Clamp01(t) * 3f;
        int c = Mathf.Min(2, (int)x);
        float s = Mathf.SmoothStep(0f, 1f, x - c);
        return Mathf.Lerp(Mathf.Lerp(rise[k, c], rise[k, c + 1], s), Mathf.Lerp(rise[k + 1, c], rise[k + 1, c + 1], s), u) * Mathf.Deg2Rad;
    }

    static BeastBones.Bone Rolled(Vector3 at, float roll, float pitch, float yaw)
    {
        float cr = Mathf.Cos(roll), sr = Mathf.Sin(roll);
        var t = BeastBones.Turn(pitch, yaw);
        return new BeastBones.Bone { at = at, z = t.z, x = t.x * cr + t.y * sr, y = t.y * cr - t.x * sr };
    }

    public void Pose()
    {
        var b = bones;
        Vector3 hips = b.rest[LongNeckBody.Pelvis].at + new Vector3(hipAside, -hipDrop, 0f), chest = b.rest[LongNeckBody.Chest].at + new Vector3(chestAside, -chestDrop, 0f);
        Vector3 was = b.rest[LongNeckBody.Chest].at - b.rest[LongNeckBody.Pelvis].at, now = chest - hips;
        float pitch = Mathf.Atan2(now.y, now.z) - Mathf.Atan2(was.y, was.z), yaw = Mathf.Atan2(now.x, now.z);
        b.posed[LongNeckBody.Pelvis] = Rolled(hips, hipRoll, pitch, yaw);
        b.posed[LongNeckBody.Chest] = Rolled(chest, chestRoll, pitch, yaw).Scaled(1f + 0.012f * breath, 1f + 0.008f * breath, 1f);
        b.posed[LongNeckBody.Belly] = Rolled(Vector3.Lerp(hips, chest, 0.52f) + new Vector3(0f, b.rest[LongNeckBody.Belly].at.y - Mathf.Lerp(b.rest[0].at.y, b.rest[2].at.y, 0.52f), 0f), (hipRoll + chestRoll) * 0.5f, pitch, yaw).Scaled(1f + 0.028f * breath + 0.09f * folded, 1f + 0.012f * breath - 0.05f * folded, 1f);
        Neck(pitch, yaw);
        Tail(pitch, yaw);
        for (int leg = 0; leg < 4; leg++) Leg(leg);
    }

    void Neck(float pitch, float yaw)
    {
        var b = bones;
        var on = b.Moved(LongNeckBody.Chest, b.rest[LongNeckBody.Neck].at);
        float turned = yaw, last = 0f;
        for (int k = 0; k < LongNeckBody.NeckBones; k++)
        {
            float t = k / (LongNeckBody.NeckBones - 1f);
            turned += neckYaw[k];
            last = Rise(neck, t) * (calf ? 0.9f : 1f) + neckPitch[k] + pitch * (1f - t);
            float floor = 0.5f + 0.7f * (1f - t), low = Mathf.Asin(Mathf.Clamp((floor - on.y) / LongNeckBody.NeckBone(calf), -1f, 1f));
            if (folded > 0f) last = Mathf.Max(last, Mathf.Lerp(-1.5f, low, folded));
            b.posed[LongNeckBody.Neck + k] = Rolled(on, chestRoll * (1f - t), last, turned);
            on += b.posed[LongNeckBody.Neck + k].z * LongNeckBody.NeckBone(calf);
        }
        b.posed[LongNeckBody.Head] = Rolled(on, headRoll, headPitch, turned + headYaw);
        b.Carry(LongNeckBody.Jaw, LongNeckBody.Head, BeastBones.Turn(-0.34f * jaw, 0f));
        b.Carry(LongNeckBody.Lids, LongNeckBody.Head, BeastBones.Turn(-0.25f - 1.05f * lids, 0f));
    }

    void Tail(float pitch, float yaw)
    {
        var b = bones;
        var on = b.Moved(LongNeckBody.Pelvis, b.rest[LongNeckBody.Tail].at);
        float turned = yaw;
        for (int k = 0; k < LongNeckBody.TailBones; k++)
        {
            int bone = LongNeckBody.Tail + k;
            var way = b.rest[bone].z;
            turned += tailYaw[k];
            float up = Mathf.Asin(Mathf.Clamp(way.y, -1f, 1f)) * (1f - 0.55f * folded) + tailPitch[k] - pitch * (1f - k / 10f);
            float cu = Mathf.Cos(up), length = LongNeckBody.TailBone(calf);
            var to = new Vector3(-Mathf.Sin(turned) * cu, Mathf.Sin(up), -Mathf.Cos(turned) * cu);
            float floor = 0.12f + LongNeckBody.TailRound(k + 1);
            if ((on + to * length).y < floor) to = new Vector3(to.x, Mathf.Clamp((floor - on.y) / length, -0.9f, 0.9f), to.z).normalized;
            b.posed[bone] = BeastBones.Bone.Of(on, to, Vector3.up);
            on += to * length;
        }
    }

    void Leg(int leg)
    {
        var b = bones;
        bool hind = leg < 2;
        int up = LongNeckBody.Legs + leg * 3, low = up + 1, pad = up + 2, trunk = hind ? LongNeckBody.Pelvis : LongNeckBody.Chest;
        float side = leg % 2 == 0 ? -1f : 1f, upper = (b.rest[low].at - b.rest[up].at).magnitude, lower = b.lowerLong[low];
        var hip = b.Moved(trunk, b.rest[up].at);
        var way = new Vector3(Mathf.Sin(footTurn[leg]), 0f, Mathf.Cos(footTurn[leg]));
        var f = foot[leg];
        var ankle = f + Vector3.up * (LongNeckBody.FootTall * (1f - 0.2f * folded) + heel[leg] * 0.5f) + way * (heel[leg] * 0.42f);
        var bend = (hind ? way : -way) + Vector3.right * (side * (0.12f + 0.3f * folded));
        var knee = BeastBones.Knee(hip, ankle, upper, lower, bend);
        b.Limb(up, low, hip, knee, ankle, bend);
        float spread = load[leg] * (1f - heel[leg]);
        var sole = BeastBones.Bone.Of(ankle - Vector3.up * LongNeckBody.FootTall, way, Vector3.up);
        float roll = -heel[leg] * 0.85f, cr = Mathf.Cos(roll), sr = Mathf.Sin(roll);
        var tilted = new BeastBones.Bone { x = sole.x, y = sole.y * cr - sole.z * sr, z = sole.z * cr + sole.y * sr };
        tilted.at = ankle - tilted.y * LongNeckBody.FootTall;
        b.posed[pad] = tilted.Scaled(1f + 0.1f * spread, 1f - 0.07f * spread, 1f + 0.08f * spread);
    }

    public Vector3 Mouth => stands.Put(bones.posed[LongNeckBody.Head].Put(new Vector3(0f, -0.2f, 1.5f) * (calf ? 1.35f : 1.12f)) * size);

    public void Write(Matrix4x4[] into, int from)
    {
        var s = stands.Scaled(size, size, size);
        for (int k = 0; k < LongNeckBody.Count; k++) into[from + k] = bones.Matrix(k, s);
    }
}
