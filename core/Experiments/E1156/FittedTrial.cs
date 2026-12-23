// The trial's third tail (E1156): FishFlick's push, turn and strength as they are, but the beat's rate set so a beat carries the fish the 0.7 of its length real fish swim on, and the bend set so the body lies along the curve it is swimming (length over twice the turn's radius).
using UnityEngine;

public struct FittedTrial
{
    public const float Stride = 0.7f, Slowest = 1.5f, Fastest = 25f, BendMost = 0.6f;

    public FishFlick flick;
    public float bend;

    public float Step(Vector3 was, Vector3 now, float cruise, float length, float dt)
    {
        flick.Step(was, now, cruise, dt);
        float speed = Mathf.Max(now.magnitude, 0.05f);
        bend = Mathf.Clamp(Along(flick.turn, speed, length), -BendMost, BendMost);
        return Mathf.Clamp(2f * Mathf.PI * speed / (Stride * length), Slowest, Fastest);
    }

    public static float Along(float turn, float speed, float length) => turn * length / (2f * Mathf.Max(speed, 0.05f));
}
