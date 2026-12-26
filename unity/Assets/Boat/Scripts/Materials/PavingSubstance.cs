using UnityEngine;

// Paving as a substance of the material library (#1769): one of the library's kinds of stone, laid one of its ways (PavingLaying). Where it lies, how old it is and how well kept is said place by place (PavingAt), and PavingLaid works out each stone of it. Light is the stone's colour as the shader takes it, as light. Cave is the city in the cave's.
public sealed class PavingSubstance
{
    public readonly SubstanceKind stone;
    public readonly PavingLaying laying;

    public PavingSubstance(SubstanceKind stone, PavingLaying laying)
    {
        if (stone.family != Substance.Stone) throw new System.ArgumentException($"{stone} is no stone to pave with");
        this.stone = stone;
        this.laying = laying;
    }

    public static readonly PavingSubstance Cave = new(SubstanceKind.CaveStone, PavingLaying.Sunk);

    public Color Light => Swatches.Of(stone).colour.linear;

    public static readonly Color Earth = new(0.2f, 0.172f, 0.137f), Green = new(0.06f, 0.088f, 0.02f);
}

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
