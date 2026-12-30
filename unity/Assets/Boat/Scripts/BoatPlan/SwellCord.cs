using UnityEngine;

// The shell on its cord at the raft's rail (#129, behind -find-the-way; RailPegPlan.CordHook): broad and light, so the air holds it back and the quick jolts of the chop hardly stir it; it hangs where a plumb would, a breath late, while the deck tips under it in the long slow swing of the swell. Stepped by where its hook goes and by nothing else.
public struct SwellCord
{
    public const float Late = 0.7f, TooLongAFrame = 0.25f, HardestPull = 4f, Falls = 9.81f;

    public Vector3 hangs;
    Vector3 hookWas, hookMoved, pulled;
    bool known;

    public Quaternion Turn => known ? Quaternion.FromToRotation(Vector3.down, hangs) : Quaternion.identity;

    public void Move(Vector3 hook, float seconds)
    {
        if (seconds <= 0f) return;
        if (!known || seconds > TooLongAFrame)
        {
            (hangs, hookWas, hookMoved, pulled, known) = (Vector3.down, hook, Vector3.zero, Vector3.zero, true);
            return;
        }
        var speed = (hook - hookWas) / seconds;
        float share = 1f - Mathf.Exp(-seconds / Late);
        pulled = Vector3.Lerp(pulled, Vector3.ClampMagnitude((speed - hookMoved) / seconds, HardestPull), share);
        (hookWas, hookMoved) = (hook, speed);
        hangs = Vector3.Slerp(hangs, (Vector3.down * Falls - pulled).normalized, share);
    }
}
