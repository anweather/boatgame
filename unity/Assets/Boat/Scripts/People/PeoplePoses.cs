using UnityEngine;

// How a figure of a city's people holds itself (C57, PeopleShapes draws it): where each joint stands, by what the person is doing and how far on in it, and the hand a thing hangs in
public static partial class PeopleShapes
{
    public const int WalkFrames = 6, WorkFrames = 2, PlayFrames = 6;
    public const float Stoop = 22f;

    public enum Frame
    {
        Walk,
        Carry,
        Stand,
        Work,
        Buy,
        Keep,
        SitBench,
        SitGround,
        Play,
        Sweep,
        Lean,
        Hold,
    }

    public static int StepsOf(Frame frame) => frame switch { Frame.Walk or Frame.Carry => WalkFrames, Frame.Play => PlayFrames, Frame.Work or Frame.Sweep => WorkFrames * 2, _ => 1 };

    const float Hip = 0.54f, HipSide = 0.055f, Thigh = 0.26f, Shin = 0.245f, Ankle = 0.035f, Shoulder = 0.835f, ShoulderSide = 0.11f, Upper = 0.17f, Fore = 0.15f, Neck = 0.87f, Head = 0.935f, HeadR = 0.065f;

    public struct Joints
    {
        public Vector3 hipL, hipR, kneeL, kneeR, ankleL, ankleR, toeL, toeR, shoulderL, shoulderR, elbowL, elbowR, wristL, wristR, neck, head, waist;
        public float lift;
    }

    static Vector3 Swing(float forward, float length) => new Vector3(0f, -Mathf.Cos(forward) * length, Mathf.Sin(forward) * length);

    public static Joints Pose(Frame frame, float phase, bool stooped)
    {
        var j = new Joints();
        float t = phase * Mathf.PI * 2f, hipY = Hip;
        float legL = 0f, legR = 0f, kneeL = 0.05f, kneeR = 0.05f, armL = 0.05f, armR = 0.05f, elbowL = 0.15f, elbowR = 0.15f, lean = 0f, spread = 0f;
        bool together = false;
        switch (frame)
        {
            case Frame.Walk:
            case Frame.Carry:
            case Frame.Play:
                float big = frame == Frame.Play ? 0.6f : 0.42f;
                legL = big * Mathf.Sin(t);
                legR = -legL;
                kneeL = 0.1f + 0.55f * Mathf.Max(0f, Mathf.Sin(t + 1.6f)) * (frame == Frame.Play ? 1.4f : 1f);
                kneeR = 0.1f + 0.55f * Mathf.Max(0f, Mathf.Sin(t + 1.6f + Mathf.PI)) * (frame == Frame.Play ? 1.4f : 1f);
                armL = -0.6f * legL;
                armR = -armL;
                hipY = Hip - 0.012f + 0.012f * Mathf.Abs(Mathf.Cos(t));
                if (frame == Frame.Carry)
                {
                    armR = 0.35f;
                    elbowR = 1.3f;
                }
                if (frame == Frame.Play)
                {
                    armL = 2.4f + 0.3f * Mathf.Sin(t);
                    armR = 2.4f - 0.3f * Mathf.Sin(t);
                    elbowL = elbowR = 0.3f;
                    lean = 0.12f;
                }
                break;
            case Frame.Stand:
                spread = 0.02f;
                break;
            case Frame.Work:
                spread = 0.05f;
                lean = 0.25f;
                armL = armR = 0.9f + 0.45f * Mathf.Sin(t);
                elbowL = elbowR = 0.5f - 0.3f * Mathf.Sin(t);
                kneeL = kneeR = 0.2f;
                hipY = Hip - 0.015f;
                break;
            case Frame.Sweep:
                spread = 0.04f;
                lean = 0.18f;
                armR = 0.3f + 0.14f * Mathf.Sin(t);
                elbowR = 1.4f;
                armL = 0.6f + 0.14f * Mathf.Sin(t);
                elbowL = 0.3f;
                kneeL = kneeR = 0.15f;
                hipY = Hip - 0.01f;
                together = true;
                break;
            case Frame.Lean:
                spread = 0.03f;
                armL = armR = 0.35f;
                elbowL = elbowR = 1.35f;
                together = true;
                break;
            case Frame.Hold:
                spread = 0.02f;
                armL = armR = 0.25f;
                elbowL = elbowR = 1.15f;
                break;
            case Frame.Buy:
                armR = 0.9f;
                elbowR = 0.3f;
                break;
            case Frame.Keep:
                armL = armR = 0.75f;
                elbowL = elbowR = 0.6f;
                lean = 0.08f;
                break;
            case Frame.SitBench:
                hipY = 0.27f;
                legL = legR = Mathf.PI * 0.5f;
                kneeL = kneeR = Mathf.PI * 0.5f;
                armL = armR = 0.45f;
                elbowL = elbowR = 0.6f;
                break;
            case Frame.SitGround:
                hipY = 0.07f;
                legL = legR = 2.0f;
                kneeL = kneeR = 1.4f;
                armL = armR = 0.7f;
                elbowL = elbowR = 0.5f;
                lean = 0.1f;
                break;
        }
        j.waist = new Vector3(0f, hipY, 0f);
        j.hipL = new Vector3(-HipSide - spread, hipY, 0f);
        j.hipR = new Vector3(HipSide + spread, hipY, 0f);
        j.kneeL = j.hipL + Swing(legL, Thigh);
        j.kneeR = j.hipR + Swing(legR, Thigh);
        j.ankleL = j.kneeL + Swing(legL - kneeL, Shin);
        j.ankleR = j.kneeR + Swing(legR - kneeR, Shin);
        j.toeL = j.ankleL + new Vector3(0f, -Ankle * 0.5f, 0.07f);
        j.toeR = j.ankleR + new Vector3(0f, -Ankle * 0.5f, 0.07f);
        float bend = (stooped ? Stoop * Mathf.Deg2Rad : 0f) + lean;
        var tilt = Quaternion.AngleAxis(bend * Mathf.Rad2Deg, Vector3.right);
        Vector3 Up(Vector3 p) => j.waist + tilt * (p - j.waist);
        j.shoulderL = Up(new Vector3(-ShoulderSide, Shoulder, 0f));
        j.shoulderR = Up(new Vector3(ShoulderSide, Shoulder, 0f));
        j.neck = Up(new Vector3(0f, Neck, 0f));
        j.head = Up(new Vector3(0f, Head, stooped ? 0.02f : 0f));
        Quaternion Toward(float side, float upper, float elbow) => !together ? tilt : tilt * Quaternion.AngleAxis(side * Mathf.Rad2Deg * Mathf.Asin(Mathf.Min(0.95f, ShoulderSide / (Mathf.Sin(upper) * Upper + Mathf.Sin(upper + elbow) * Fore))), Vector3.up);
        Quaternion left = Toward(1f, armL, elbowL), right = Toward(-1f, armR, elbowR);
        j.elbowL = j.shoulderL + left * Swing(armL, Upper);
        j.elbowR = j.shoulderR + right * Swing(armR, Upper);
        j.wristL = j.elbowL + left * Swing(armL + elbowL, Fore);
        j.wristR = j.elbowR + right * Swing(armR + elbowR, Fore);
        float lowest = Mathf.Min(j.toeL.y, j.toeR.y, j.ankleL.y - Ankle, j.ankleR.y - Ankle);
        j.lift = frame == Frame.SitBench || frame == Frame.SitGround ? 0f : -lowest;
        return j;
    }

    public static Vector3 HandOf(Frame frame, float phase, bool stooped)
    {
        var j = Pose(frame, phase, stooped);
        return j.wristR + Vector3.up * j.lift;
    }
}
