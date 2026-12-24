// Somebody down in the bell or out under its rim: one breath, how good it was by the air it was drawn from, what a load does to it and to one's pace, the ears when the bell goes down too fast, and the swoon at the end of it. Nobody dies: who swoons wakes on deck.
using UnityEngine;

public sealed class BellDiver
{
    public const float Breath = 24f, DrawsIn = 3f, LoadCosts = 1.1f, Swims = 1.25f, LoadSlows = 9f, SwoonsIn = 14f, ComesTo = 5f, EarsEase = 0.42f, EarsHurt = 1.4f, EarsRing = 3.6f;

    public float breath = 1f, waking = 1f, ears, ringing;

    public static float Pace(float load) => Swims / (1f + LoadSlows * load);

    public bool Swooned => breath <= 0f || waking <= 0f;

    public float Hurts => Mathf.Clamp01((ears - EarsHurt) / (EarsRing - EarsHurt));

    public void Woken()
    {
        breath = 1f;
        waking = 1f;
        ears = 0f;
        ringing = 0f;
    }

    public void Step(float dt, bool inAir, float foul, float load, float sinking)
    {
        if (inAir)
        {
            float good = Mathf.Clamp01(1.15f - foul);
            breath = breath > good ? Mathf.MoveTowards(breath, good, dt / Breath) : Mathf.MoveTowards(breath, good, dt / DrawsIn);
            waking = Mathf.Clamp01(waking + (foul >= BellAir.SwoonsAt ? -dt / SwoonsIn : dt / ComesTo));
        }
        else breath = Mathf.Max(0f, breath - dt / Breath * (1f + LoadCosts * Mathf.Clamp01(load * 4f)));
        ears = Mathf.Max(0f, ears + (Mathf.Max(0f, sinking) - EarsEase) * dt);
        ringing = ears >= EarsRing ? 1f : Mathf.Max(0f, ringing - dt / 20f);
    }
}
