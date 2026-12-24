using UnityEngine;

// The lamp swinging on its short rope (LampLight) as she rolls and pitches: a weight on a string, moved by where its hook goes and by nothing else, so its light and every shadow on deck swing with the swell and come to rest in still water. The hook's own speeding up is what sets it off; it is stepped in short equal steps, so that a long frame gives the same swing, and it never lies over by more than Most.
public struct LampSwing
{
    public const float Rope = 0.3f, Drag = 0.9f, Most = 34f, Step = 0.01f, TooLongAFrame = 0.25f, HardestPull = 6f;
    const float Falls = 9.81f;

    public Vector3 hangs, moves;
    Vector3 hookWas, hookMoved;
    float left;
    bool known;

    public static LampSwing Still => new() { hangs = Vector3.down };

    public Quaternion Turn => Quaternion.FromToRotation(Vector3.down, hangs);

    public void Move(Vector3 hook, float seconds)
    {
        if (seconds <= 0f) return;
        if (!known || seconds > TooLongAFrame)
        {
            this = Still;
            (hookWas, hookMoved, known) = (hook, Vector3.zero, true);
            return;
        }
        var speed = (hook - hookWas) / seconds;
        var pulled = Vector3.ClampMagnitude((speed - hookMoved) / seconds, HardestPull);
        (hookWas, hookMoved) = (hook, speed);
        for (left += seconds; left >= Step; left -= Step) Swing(pulled);
    }

    void Swing(Vector3 pulled)
    {
        var drawn = Vector3.down * Falls - pulled;
        moves += ((drawn - hangs * Vector3.Dot(drawn, hangs)) / Rope - moves * Drag) * Step;
        moves -= hangs * Vector3.Dot(moves, hangs);
        hangs = (hangs + moves * Step).normalized;
        float over = Vector3.Angle(Vector3.down, hangs);
        if (over <= Most) return;
        hangs = Vector3.Slerp(Vector3.down, hangs, Most / over).normalized;
        moves = Vector3.zero;
    }
}
