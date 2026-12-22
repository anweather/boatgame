using UnityEngine;

// A body's limbs as plain sums (out of Arms, R47): an arm's and a leg's lengths, the two-bone reach from a shoulder or a hip to a hand or a foot bent toward a pole, where the shoulders, the neck, the head and the hips stand from the eyes, and a limb's bone laid from one joint to the next; Arms and RobotBody put their transforms where these say.
public static class ArmsAndLegs
{
    public const float UpperArm = 0.3f, Forearm = 0.29f, Thigh = 0.44f, Shin = 0.44f;

    public static Vector3 Elbow(Vector3 shoulder, Vector3 hand, Vector3 pole) => Joint(shoulder, hand, pole, UpperArm, Forearm);

    public static Vector3 Joint(Vector3 from, Vector3 end, Vector3 pole, float a, float b)
    {
        var to = end - from;
        float d = to.magnitude;
        if (d < 1e-4f) return from + pole.normalized * a;
        var dir = to / d;
        if (d >= a + b) return from + dir * d * (a / (a + b));
        float x = (a * a - b * b + d * d) / (2f * d);
        float h = Mathf.Sqrt(Mathf.Max(a * a - x * x, 0f));
        var bend = Vector3.ProjectOnPlane(pole, dir);
        if (bend.sqrMagnitude < 1e-6f) bend = Vector3.ProjectOnPlane(Vector3.down, dir);
        return from + dir * x + bend.normalized * h;
    }

    public static float Side(int i) => i == 0 ? -1f : 1f;

    public static Vector3 Shoulder(Vector3 eyes, Quaternion body, float s) => eyes + body * new Vector3(s * 0.2f, -0.24f, -0.04f);

    public static Vector3 ArmPole(Quaternion body, float s) => body * new Vector3(s * 0.6f, -1f, -0.3f);

    public static Vector3 Neck(Vector3 eyes, Quaternion body) => eyes + body * new Vector3(0f, -0.22f, -0.17f);

    public static Vector3 Head(Vector3 eyes, Quaternion body) => eyes + body * new Vector3(0f, -0.04f, -0.09f);

    public static Vector3 Hip(Vector3 hips, Vector3 across, float s) => hips + across * (s * 0.1f);

    public static Vector3 KneePole(Vector3 knees, Vector3 across, float s) => knees + across * (s * 0.15f);

    public static Vector3 BoneMiddle(Vector3 from, Vector3 to) => (from + to) * 0.5f;

    public static float BoneLength(Vector3 from, Vector3 to) => Mathf.Max((to - from).magnitude, 1e-3f);

    public static Quaternion BoneTurn(Vector3 from, Vector3 to, float length) => Quaternion.FromToRotation(Vector3.up, (to - from) / length);
}
