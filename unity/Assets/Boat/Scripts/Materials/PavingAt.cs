using UnityEngine;

// What paving is at a place: how many metres inside its edge (under nought beyond it), how far that edge is from the middle of the way there, its age and its upkeep from nought to one, and how damp and shaded it lies.
public readonly struct PavingAt
{
    public readonly float edge, half, age, upkeep, damp;

    public PavingAt(float edge, float half, float age, float upkeep, float damp = 0f)
    {
        this.edge = edge;
        this.half = half;
        this.age = Mathf.Clamp01(age);
        this.upkeep = Mathf.Clamp01(upkeep);
        this.damp = Mathf.Clamp01(damp);
    }

    public float Trodden
    {
        get
        {
            float t = Mathf.Clamp01(edge / Mathf.Max(half, 0.01f));
            return t * t * (3f - 2f * t);
        }
    }
}
