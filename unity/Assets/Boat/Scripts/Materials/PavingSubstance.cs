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
}
