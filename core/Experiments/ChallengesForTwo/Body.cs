using UnityEngine;

// One of the two: where they are, how they move and what their hands are doing. Move, look, jump and two hands, and nothing else.
public struct Wish
{
    public float ahead, aside, turn, look;
    public bool jump, left, right;
}

public struct Solid
{
    public Vector3 least, most;
    public Color colour;
    public bool drawn;
}

public struct Puff
{
    public Vector3 at;
    public float since, wide;
    public Color colour;
}

public sealed class Body
{
    public const float Walks = 3.4f, Swims = 1.7f, Leap = 4.6f, Pull = 9.81f, Wide = 0.28f, StepUp = 0.38f, EyesAt = 1.58f, Afloat = -1.2f, TurnsBy = 3.4f;

    public Vector3 at, goes;
    public float yaw, pitch, stride, lies, pace = 1f, swings = 99f;
    public bool stands, swims, seated, left, right, leftNow, rightNow, leftTook, rightTook, leftSore, rightSore;
    public float landedAt;

    public Vector3 Ahead => new Vector3(Mathf.Sin(yaw), 0f, Mathf.Cos(yaw));
    public Vector3 Aside => new Vector3(Mathf.Cos(yaw), 0f, -Mathf.Sin(yaw));
    public Vector3 Sight => new Vector3(Mathf.Sin(yaw) * Mathf.Cos(pitch), Mathf.Sin(pitch), Mathf.Cos(yaw) * Mathf.Cos(pitch));
    public Vector3 Eyes => at + new Vector3(0f, lies > 0f ? 0.35f : seated ? 1.05f : EyesAt, 0f);
    public bool Able => lies <= 0f;
    public int Sign => (left && !leftTook ? 1 : 0) + (right && !rightTook ? 2 : 0);

    public Vector3 Hand(bool rightOne, bool raised)
    {
        Vector3 shoulder = at + Aside * (rightOne ? 0.27f : -0.27f) + new Vector3(0f, seated ? 0.85f : 1.3f, 0f);
        return raised ? shoulder + new Vector3(0f, 0.62f, 0f) + Aside * (rightOne ? 0.18f : -0.18f) + Ahead * 0.12f : shoulder + Ahead * 0.55f + new Vector3(0f, -0.2f + 0.4f * pitch, 0f);
    }

    public bool Reaches(Vector3 p, float far)
    {
        Vector3 d = p - (at + new Vector3(0f, 1.1f, 0f));
        if (d.magnitude > far) return false;
        d.y = 0f;
        float m = d.magnitude;
        return m < 0.5f || Vector3.Dot(d, Ahead) > 0.35f * m;
    }

    public void Falls(float seconds)
    {
        lies = Mathf.Max(lies, seconds);
        leftTook = rightTook = false;
    }

    public void Feels(Wish w)
    {
        leftNow = w.left && !left && Able;
        rightNow = w.right && !right && Able;
        left = w.left && Able;
        right = w.right && Able;
        yaw = Mathf.Repeat(yaw + Mathf.Clamp(w.turn, -swings * Challenge.Tick, swings * Challenge.Tick), Mathf.PI * 2f);
        pitch = Mathf.Clamp(pitch + w.look, -1.35f, 1.35f);
    }
}
