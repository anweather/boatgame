using UnityEngine;

// The blue thread round a player's left wrist (-hold-the-rope): a few turns laid on the forearm beside the hand's bone, as much of it as is tied so far, seen on one's own hand and on a friend's. Nobody wearing one, nothing is made.
public partial class RobotBody
{
    const float ThreadRound = 0.034f, ThreadThick = 0.009f, ThreadBack = 0.045f, ThreadRises = 0.008f;
    const int ThreadPoints = 42, ThreadATurn = 12;

    LineRenderer thread;
    float threadLaid = -1f;

    public void Thread(float much)
    {
        if (much <= 0f && thread == null || Mathf.Approximately(much, threadLaid)) return;
        if (hand[0] == null || lowerArm[0] == null) return;
        if (thread == null) thread = Spun();
        threadLaid = much;
        var arm = hand[0].position - lowerArm[0].position;
        Vector3 along = arm.normalized, side = Vector3.Cross(along, Mathf.Abs(along.y) > 0.9f ? Vector3.forward : Vector3.up).normalized, up = Vector3.Cross(along, side);
        int n = Mathf.Clamp(Mathf.RoundToInt(ThreadPoints * much), 0, ThreadPoints);
        thread.enabled = n > 1;
        thread.positionCount = n;
        for (int i = 0; i < n; i++)
        {
            float a = i * Mathf.PI * 2f / ThreadATurn;
            var at = hand[0].position - along * (ThreadBack - ThreadRises * i / ThreadATurn) + (side * Mathf.Cos(a) + up * Mathf.Sin(a)) * ThreadRound;
            thread.SetPosition(i, hand[0].InverseTransformPoint(at));
        }
    }

    LineRenderer Spun()
    {
        var line = new GameObject("The blue thread").AddComponent<LineRenderer>();
        line.transform.SetParent(hand[0], false);
        line.useWorldSpace = false;
        line.generateLightingData = true;
        line.sharedMaterial = MaterialFaces.Materials.Averaging(KitLook.Cloth, new Color(0.172f, 0.276f, 0.568f), 64, "The blue thread");
        line.widthMultiplier = ThreadThick;
        line.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        return line;
    }
}
