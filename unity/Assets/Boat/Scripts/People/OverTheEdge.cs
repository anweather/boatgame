using UnityEngine;

// Somebody who goes over the edge of a town with nothing under it (-town, the city above the clouds): once their feet are under the height the town says nobody comes back from (under), the grey closes over their eyes while they still fall, then they are set where the town says, once, and it lifts again. Nothing is taken from them and nothing hurts. The walking page does the same by the same seconds (page/main.js, falls).
public sealed class OverTheEdge
{
    public const float DarkFrom = 0.7f, DarkIn = 1.5f, SetBackAt = 2.7f, LiftsFrom = 2.9f, LiftsIn = 1.6f, Over = LiftsFrom + LiftsIn;

    readonly float under;
    float gone = -1f;

    public OverTheEdge(float under) => this.under = under;

    public bool Falls => gone >= 0f;

    public float Dark => !Falls ? 0f : gone < SetBackAt ? Mathf.Clamp01((gone - DarkFrom) / DarkIn) : Mathf.Clamp01(1f - (gone - LiftsFrom) / LiftsIn);

    public bool Step(float feet, float dt) => Step(feet < under, dt);

    public bool Step(bool lost, float dt)
    {
        if (!Falls && !lost) return false;
        float was = Falls ? gone : 0f;
        gone = was + dt;
        bool setsBack = was < SetBackAt && gone >= SetBackAt;
        if (setsBack) gone = SetBackAt;
        if (gone >= Over) gone = -1f;
        return setsBack;
    }
}
