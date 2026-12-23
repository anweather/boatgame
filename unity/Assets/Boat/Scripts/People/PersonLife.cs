using UnityEngine;

// What a body does with nobody asking (making/life.py's Life, number for number): it breathes and sways, its weight goes from foot to foot, it blinks, its eyes are never quite still, they jump to a thing at once and the head follows part of the way, and a loud word gives a small nod. Ways to look are in radians: x to the person's left, y up.
public sealed class PersonLife
{
    public const float EyeTurn = 0.55f, EyeUp = 0.42f, HeadShare = 0.62f, EyeJump = 0.045f, HeadRate = 5.5f, MostWay = 1.15f;

    readonly PersonPicks picks;
    readonly float[] phase = new float[12];
    readonly float still;
    float t, next, blink = -9f, jump, accent, brow;
    Vector2 off, eye, head;
    bool begun;

    public PersonMouth Mouth { get; }
    public Vector2 Gaze { get; private set; }
    public float BrowUp { get; private set; }
    public float Smile { get; private set; }
    public float HeadLook { get; private set; }
    public float HeadNod { get; private set; }
    public float HeadTilt { get; private set; }
    public float Side { get; private set; }
    public float Twist { get; private set; }
    public float Bend { get; private set; }
    public float SwayAcross { get; private set; }
    public float SwayRoll { get; private set; }
    public float LeftArm { get; private set; }
    public float RightArm { get; private set; }

    public PersonLife(int seed, float still = 1f)
    {
        picks = new PersonPicks(seed, 5);
        Mouth = new PersonMouth(seed);
        this.still = still;
        for (int i = 0; i < 12; i++) phase[i] = picks.Between(0f, 6.28f);
        next = picks.Between(0.4f, 2.2f);
        jump = picks.Between(0.2f, 1f);
    }

    public float Shut
    {
        get
        {
            float u = t - blink;
            return u < 0f ? 0f : u < 0.055f ? u / 0.055f : u < 0.085f ? 1f : Mathf.Max(0f, 1f - (u - 0.085f) / 0.13f);
        }
    }

    float Wave(int i, float beats) => Mathf.Sin(2f * Mathf.PI * beats * t + phase[i]);

    public void Step(float dt, Vector2 way, float loud, float headLeads = 1f)
    {
        t += dt;
        if (t > jump)
        {
            float x = picks.Bell(), y = picks.Bell();
            off = new Vector2(x * 0.055f, y * 0.032f);
            jump = t + picks.Between(0.45f, 1.7f);
        }
        var goal = new Vector2(Mathf.Clamp(way.x, -MostWay, MostWay), Mathf.Clamp(way.y, -MostWay, MostWay));
        if (!begun)
        {
            head = goal * (HeadShare * headLeads);
            eye = goal;
            begun = true;
        }
        float far = Mathf.Max(Mathf.Abs(goal.x - eye.x), Mathf.Abs(goal.y - eye.y));
        if (far > 0.3f && t - blink > 0.5f) blink = t;
        eye += (goal - eye) * Mathf.Min(1f, dt / EyeJump);
        head += (goal * (HeadShare * headLeads) - head) * (1f - Mathf.Exp(-dt * HeadRate * (0.55f + 0.45f * Mathf.Min(1f, far * 3f))));
        Gaze = eye + off * still - head;
        if (t > next)
        {
            blink = t;
            next = t + (picks.Unit() < 0.16f ? picks.Between(0.22f, 0.35f) : picks.Between(1.8f, 5.2f));
        }
        Mouth.Step(loud, dt);
        accent += (Mathf.Max(0f, loud - 0.72f) * 3f - accent) * PersonTurns.Toward(12f, dt);
        brow += ((Mouth.Slow > 0.2f ? 0.5f + 0.5f * Wave(6, 0.31f) : 0f) - brow) * PersonTurns.Toward(5f, dt);
        HeadLook = head.x + still * (0.03f * Wave(0, 0.13f) + 0.012f * Wave(1, 0.37f));
        HeadNod = -head.y + still * (0.018f * Wave(2, 0.17f) + 0.01f * Wave(3, 0.43f)) + 0.075f * accent;
        HeadTilt = still * (0.03f * Wave(4, 0.11f) + 0.012f * Wave(5, 0.29f));
        Side = still * (0.01f * Wave(7, 0.19f) + 0.005f * Wave(8, 0.41f));
        Twist = still * 0.012f * Wave(9, 0.15f);
        Bend = still * 0.008f * Wave(10, 0.22f);
        float lean = (float)System.Math.Tanh(2.2f * (Wave(2, 0.061f) + 0.5f * Wave(9, 0.103f)));
        SwayAcross = still * 0.016f * lean;
        SwayRoll = -still * 0.024f * lean;
        LeftArm = still * 0.03f * Wave(1, 0.23f);
        RightArm = still * 0.03f * Wave(3, 0.19f);
        BrowUp = Mathf.Max(0f, 0.1f * still * Wave(11, 0.21f)) + (Mouth.Slow > 0.12f ? 0.45f * brow * Mathf.Min(1f, accent + 0.35f) : 0f);
        Smile = 0.06f * still * (1f + Wave(6, 0.09f));
    }

    public static Quaternion HeadTurn(float look, float tilt, float nod) => PersonTurns.About(Vector3.down, look) * PersonTurns.About(Vector3.forward, tilt) * PersonTurns.About(Vector3.right, nod);

    public void Lay(PersonPose p, bool standsFree)
    {
        p.Turn(PersonBones.Neck, HeadTurn(HeadLook * 0.4f, HeadTilt * 0.4f, HeadNod * 0.4f));
        p.Turn(PersonBones.Head, HeadTurn(HeadLook * 0.6f, HeadTilt * 0.6f, HeadNod * 0.6f));
        if (!standsFree)
        {
            p.Solve();
            return;
        }
        var half = HeadTurn(Twist * 0.5f, Side * 0.5f, Bend * 0.5f);
        p.Turn(PersonBones.Chest, half);
        p.Turn(PersonBones.UpperChest, half);
        p.Turn(PersonBones.UpperArm(0), PersonTurns.About(Vector3.right, LeftArm));
        p.Turn(PersonBones.UpperArm(1), PersonTurns.About(Vector3.right, RightArm));
        p.Solve();
        if (p.hips.y / p.frame.hip <= -0.12f) return;
        Sway(p, SwayAcross, SwayRoll);
    }

    static void Sway(PersonPose p, float across, float roll)
    {
        Vector3 left = p.at[PersonBones.Foot(0)], right = p.at[PersonBones.Foot(1)], leftKnee = Knee(p, 0), rightKnee = Knee(p, 1);
        Quaternion leftFoot = p.whole[PersonBones.Foot(0)], rightFoot = p.whole[PersonBones.Foot(1)];
        p.hips += new Vector3(-across, -Mathf.Abs(across) * 0.25f, 0f) * p.frame.share;
        p.Turn(PersonBones.Hips, PersonTurns.About(Vector3.forward, roll));
        p.Turn(PersonBones.Spine, PersonTurns.About(Vector3.forward, -roll * 1.3f));
        p.Solve();
        p.Leg(0, left, leftKnee, leftFoot);
        p.Leg(1, right, rightKnee, rightFoot);
    }

    static Vector3 Knee(PersonPose p, int side) => p.Bend(PersonBones.Thigh(side), PersonBones.Shin(side), PersonBones.Foot(side)) + new Vector3(0f, 0f, 0.02f);
}
