// The substances things are made of (the material library, M01; GLOSSARY: substance; people's hair since M04): each a family, with what every kind of it shares (whether it floats, whether fire chars it or only soots it, what can be made of it); its look is its swatch (Swatches).
public enum Substance { Wood, Straw, Reed, Rope, Cloth, Stone, Shell, Earth, Resin, Leaf, Opening, Skin, Bone, Hair, Fish }

[System.Flags]
public enum MadeInto { Nothing = 0, Oar = 1, Plank = 2, Pole = 4, Beam = 8, Wall = 16, Roof = 32, Sail = 64, Line = 128 }

public readonly struct SubstanceFamily
{
    public readonly Substance substance;
    public readonly bool floats, chars;
    public readonly MadeInto makes;

    public SubstanceFamily(Substance substance, bool floats, bool chars, MadeInto makes)
    {
        this.substance = substance;
        this.floats = floats;
        this.chars = chars;
        this.makes = makes;
    }

    public static SubstanceFamily Of(Substance s) => s switch
    {
        Substance.Wood => new SubstanceFamily(s, true, true, MadeInto.Oar | MadeInto.Plank | MadeInto.Pole | MadeInto.Beam | MadeInto.Wall),
        Substance.Straw => new SubstanceFamily(s, true, true, MadeInto.Roof),
        Substance.Reed => new SubstanceFamily(s, true, true, MadeInto.Wall | MadeInto.Roof),
        Substance.Rope => new SubstanceFamily(s, true, true, MadeInto.Line),
        Substance.Cloth => new SubstanceFamily(s, true, true, MadeInto.Sail | MadeInto.Wall),
        Substance.Stone => new SubstanceFamily(s, false, false, MadeInto.Wall),
        Substance.Shell => new SubstanceFamily(s, false, false, MadeInto.Nothing),
        Substance.Earth => new SubstanceFamily(s, false, false, MadeInto.Wall),
        Substance.Resin => new SubstanceFamily(s, true, true, MadeInto.Nothing),
        Substance.Leaf => new SubstanceFamily(s, true, true, MadeInto.Line),
        Substance.Bone => new SubstanceFamily(s, false, false, MadeInto.Wall),
        Substance.Fish => new SubstanceFamily(s, false, true, MadeInto.Nothing),
        _ => new SubstanceFamily(s, false, false, MadeInto.Nothing),
    };
}
