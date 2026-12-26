using UnityEngine;

// The body's hands as gestures and as its own eyes see them (453; the sums are OwnHands' and FingerSums'): a hand held up or out turned the way the gesture means, the finger of a pointing one out and the others shut, on every machine; and on one's own body in first person the shoulder brought forward so that the arm stands in the picture, and each hand going to what it takes and back again rather than being there at once.
public partial class RobotBody
{
    struct Gesture
    {
        public bool on;
        public FreePose pose;
        public float curl;
        public Vector3 fingers, palm;
    }

    readonly Gesture[] gestures = new Gesture[2], gesturesAsked = new Gesture[2];
    readonly Vector3?[] reachesFrom = new Vector3?[2], reachesAsked = new Vector3?[2];
    readonly Vector3[] shoulderLay = new Vector3[2], lastTo = new Vector3[2], lastShift = new Vector3[2];
    readonly float[] there = new float[2];
    readonly bool[] broughtForward = new bool[2];

    public void Gestures(int i, FreePose pose, Quaternion body, Quaternion look, bool own)
    {
        if (pose == FreePose.None) return;
        var (fingers, palm) = OwnHands.Turned(pose, i, body, look, own);
        gesturesAsked[i] = new Gesture { on = true, pose = pose, fingers = fingers, palm = palm };
    }

    readonly float[] scooped = new float[2];

    public Vector3 DigsAt(int i, Vector3 sand, Quaternion body, bool shut)
    {
        if (!AsPerson) return sand;
        scooped[i] = SandHandLaid.Closing(scooped[i], shut, GameClock.Step);
        var laid = SandHandLaid.On(i, sand, body, scooped[i]);
        gesturesAsked[i] = new Gesture { on = true, fingers = laid.fingers, palm = laid.palm, curl = laid.curl };
        return laid.wrist;
    }

    public void ReachesFrom(int i, Vector3 shoulder) => reachesAsked[i] = shoulder;

    void GesturesSettled()
    {
        for (int i = 0; i < 2; i++)
        {
            (gestures[i], gesturesAsked[i]) = (hands[i].HasValue ? gesturesAsked[i] : default, default);
            (reachesFrom[i], reachesAsked[i]) = (hands[i].HasValue ? reachesAsked[i] : null, null);
        }
    }

    void ShouldersBack()
    {
        for (int i = 0; i < 2; i++)
        {
            if (broughtForward[i] && upperArm[i] != null) upperArm[i].localPosition = shoulderLay[i];
            broughtForward[i] = false;
        }
    }

    Vector3? Eased(int i)
    {
        if (ownHead == null || HeadShown) return hands[i];
        there[i] = OwnHands.Eased(there[i], hands[i].HasValue, reachesFrom[i].HasValue, GameClock.Step);
        var back = Quaternion.Inverse(posedFacing);
        if (hands[i].HasValue)
        {
            lastTo[i] = back * (hands[i].Value - posedEyes);
            lastShift[i] = reachesFrom[i].HasValue && upperArm[i] != null ? back * (reachesFrom[i].Value - upperArm[i].position) : Vector3.zero;
        }
        if (there[i] <= 0f || upperArm[i] == null || hand[i] == null) return hands[i];
        float share = Mathf.SmoothStep(0f, 1f, there[i]);
        var from = hand[i].position;
        (shoulderLay[i], broughtForward[i]) = (upperArm[i].localPosition, true);
        upperArm[i].position += posedFacing * lastShift[i] * share;
        return share >= 1f ? hands[i] : Vector3.Lerp(from, posedEyes + posedFacing * lastTo[i], share);
    }

    void LaysGesture(int i)
    {
        if (!gestures[i].on || handShape[i] == null) return;
        hand[i].rotation = FingerSums.Turned(handShape[i], gestures[i].fingers, gestures[i].palm);
    }

    void FingersOfGesture(int i, float share)
    {
        bool scoops = gestures[i].pose == FreePose.None;
        shutNow[i] = ShutOn(i, scoops ? SandHandLaid.Scoop : FistRound, false);
        for (int f = 0; f < FingerSums.Fingers; f++)
            for (int j = 0; j < FingerSums.Joints; j++)
            {
                var out_ = FingerSums.Straight(handShape[i], f, j);
                var turn = scoops ? Quaternion.Slerp(out_, shutNow[i].turns[f, j], gestures[i].curl) : OwnHands.Out(gestures[i].pose, f) ? out_ : shutNow[i].turns[f, j];
                fingerBones[i][f, j].rotation = Quaternion.Slerp(fingerBones[i][f, j].rotation, hand[i].rotation * turn * fingersOpen[i][f, j], share);
            }
    }

    const float FistRound = 0.012f;
}
