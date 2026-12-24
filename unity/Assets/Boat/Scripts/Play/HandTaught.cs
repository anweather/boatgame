using UnityEngine;

// Whether a player still has to be shown that a mouse button is a hand and stays pressed (behind -hand-shown): the ring on a thing to carry holds a mouse with one button down until they have carried one thing a few steps. A press let go at once teaches nothing, so it does not count. Plain sums, asked by the ring and by the page of the first ten minutes.
public sealed class HandTaught
{
    public const string Flag = "-hand-shown";
    public const float CarriedFar = 2f;

    public bool Knows { get; private set; }
    bool carrying;
    float gone;
    Vector3 last;

    public void Step(bool carries, Vector3 at)
    {
        if (Knows) return;
        if (!carries) gone = 0f;
        else if (carrying) gone += (at - last).magnitude;
        carrying = carries;
        last = at;
        Knows = gone >= CarriedFar;
    }
}
