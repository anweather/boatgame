using UnityEngine;

// Which mouse button is which hand, shown until it is known (Marks, HelmHud): the ring on a thing a hand can take holds a small mouse with that hand's button down, or that hand's trigger on a gamepad. With both hands empty it is the left one; with one hand full it is the other. A hand is learnt once it has held a thing while its player went Far metres, and its button is never shown again in that save (Bits, SaveGame.handsLearnt); once either is learnt nothing is shown to empty hands. A leap (a skip, a load) is no way gone.
public enum HandShown { None, Left, Right }

public sealed class HandsLearnt
{
    public const float Far = 3f, Leap = 2f;

    public static HandsLearnt Mine { get; private set; } = new();

    readonly bool[] learnt = new bool[2];
    readonly float[] gone = new float[2];
    Vector3? was;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Reset() => Mine = new HandsLearnt();

    public int Bits => (learnt[0] ? 1 : 0) | (learnt[1] ? 2 : 0);

    public void Take(int bits)
    {
        for (int h = 0; h < 2; h++)
        {
            learnt[h] = (bits >> h & 1) != 0;
            gone[h] = 0f;
        }
        was = null;
    }

    public void Step(bool left, bool right, Vector3 at)
    {
        var way = was is { } before ? at - before : Vector3.zero;
        was = at;
        way.y = 0f;
        float far = way.magnitude;
        if (far > Leap) far = 0f;
        for (int h = 0; h < 2; h++)
        {
            gone[h] = (h == 0 ? left : right) ? gone[h] + far : 0f;
            if (gone[h] >= Far) learnt[h] = true;
        }
    }

    public HandShown Shown(bool canTake, bool leftFull, bool rightFull)
    {
        if (!canTake || leftFull && rightFull) return HandShown.None;
        if (leftFull) return learnt[1] ? HandShown.None : HandShown.Right;
        if (rightFull) return learnt[0] ? HandShown.None : HandShown.Left;
        return learnt[0] || learnt[1] ? HandShown.None : HandShown.Left;
    }
}
