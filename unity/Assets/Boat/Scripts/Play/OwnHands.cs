using UnityEngine;

// One's own hands as one's own eyes see them (453: "the hands are too far down in the frame when I use the point gesture"). The body stands a hand's breadth and more behind the eyes, so that they never look into its neck, and an arm held out from there ends under the picture. In first person alone the arm is therefore brought forward, shoulder and all: a pointing arm lies along the look a little beside and under the middle, a raised hand comes up at the side, one held out aside goes to the picture's edge, and a hand on a carried thing gets to it. What everybody else sees, and what the arm means, stays FreeHands'. How a hand is turned in a gesture and which fingers are out is the same for all eyes.
public static class OwnHands
{
    public const float MostForward = 0.42f, EasesIn = 0.18f, CarriedLow = 0.34f, Straight = 1.04f, FingerMeets = 1.3f;

    public readonly struct Arm
    {
        public readonly Vector3 hand, shoulder;

        public Arm(Vector3 hand, Vector3 shoulder) => (this.hand, this.shoulder) = (hand, shoulder);
    }

    static float Side(int i) => i == 0 ? -1f : 1f;

    static Vector3 Aside(int i, float x, float y, float z) => new(Side(i) * x, y, z);

    public static Arm? Seen(FreePose pose, int i, Vector3 eyes, Quaternion look, float reach)
    {
        switch (pose)
        {
            case FreePose.Ahead:
            {
                var hand = eyes + look * Aside(i, 0.17f, -0.175f, 0.58f);
                return new Arm(hand, hand - look * Vector3.forward * (reach * Straight));
            }
            case FreePose.Above: return new Arm(eyes + look * Aside(i, 0.27f, -0.05f, 0.47f), eyes + look * Aside(i, 0.29f, -0.32f, 0.08f));
            case FreePose.Aside: return new Arm(eyes + look * Aside(i, 0.27f, -0.13f, 0.51f), eyes + look * Aside(i, 0.02f, -0.38f, 0.13f));
            default: return null;
        }
    }

    public static Vector3 Shoulder(Vector3 shoulder, Vector3 hand, float reach)
    {
        var way = hand - shoulder;
        float far = way.magnitude, short_ = far - reach;
        return short_ <= 0f ? shoulder : shoulder + way / far * Mathf.Min(short_, MostForward);
    }

    public static Vector3 Carried(Vector3 eyes, Quaternion body, int i, float dip) => eyes + body * Aside(i, 0.21f, -CarriedLow - dip, 0.5f);

    public static (Vector3 fingers, Vector3 palm) Turned(FreePose pose, int i, Quaternion body, Quaternion look, bool own) => pose switch
    {
        FreePose.Ahead => (look * (own ? Aside(i, -0.17f, 0.175f, FingerMeets) : Vector3.forward).normalized, look * Aside(i, -1f, -0.55f, 0f).normalized),
        FreePose.Above => (body * Aside(i, 0.08f, 1f, 0f).normalized, body * Vector3.forward),
        _ => (body * Aside(i, 1f, 0.6f, 0.1f).normalized, body * Aside(i, -0.1f, 0f, 1f).normalized),
    };

    public static bool Out(FreePose pose, int finger) => pose != FreePose.Ahead || finger == 1;

    public static float Eased(float share, bool held, bool broughtForward, float dt) => held && !broughtForward ? 0f : Mathf.MoveTowards(share, held ? 1f : 0f, dt / EasesIn);
}
