// A substance's kinds (the material library, M01; the user, 2026-12-03: oak one, pine another, alike in their properties): each changes only what makes it itself, as a ratio over its family's swatch (tint), and over its bark (bark, a living trunk's or a log's layer over the wood); a change to the family moves every kind. The numbers: oak and ash land the downs' tones (Natures) on the wood's plank, the palm's bark the palm trunk's colour (IslandsPart), flint, chalk and sarsen their stones (Natures, the chalk city's), wool the chalk city's, the cave stone the paving of the city in the cave (#1769); pine and flax are the family's own until their numbers are chosen; skin's dark is the city's people's darker skin (M04).
public sealed class SubstanceKind
{
    public readonly Substance family;
    public readonly string name;
    public readonly TintRatio tint, bark;

    SubstanceKind(Substance family, string name, TintRatio tint, TintRatio bark)
    {
        this.family = family;
        this.name = name;
        this.tint = tint;
        this.bark = bark;
    }

    SubstanceKind(Substance family, string name, TintRatio tint) : this(family, name, tint, TintRatio.Same) { }

    public static readonly SubstanceKind Oak = new(Substance.Wood, "oak", new TintRatio(0.92, 0.80952384, 0.62500002));
    public static readonly SubstanceKind Ash = new(Substance.Wood, "ash", new TintRatio(1.44, 1.5, 1.5));
    public static readonly SubstanceKind Pine = new(Substance.Wood, "pine", TintRatio.Same);
    public static readonly SubstanceKind Palm = new(Substance.Wood, "palm", TintRatio.Same, new TintRatio(1.11904765, 1.2121212, 1.2916667));
    public static readonly SubstanceKind Flint = new(Substance.Stone, "flint", new TintRatio(0.65789475, 0.64864863, 0.7428571));
    public static readonly SubstanceKind Chalk = new(Substance.Stone, "chalk", new TintRatio(2.4473685, 2.4864865, 2.4857143));
    public static readonly SubstanceKind Sarsen = new(Substance.Stone, "sarsen", new TintRatio(1.631579, 1.6216217, 1.5714286));
    public static readonly SubstanceKind CaveStone = new(Substance.Stone, "cave stone", new TintRatio(1.77, 1.7567568, 1.742));
    public static readonly SubstanceKind Lava = new(Substance.Stone, "lava", new TintRatio(0.74, 0.66, 0.65));
    public static readonly SubstanceKind Basalt = new(Substance.Stone, "basalt", new TintRatio(0.86, 0.88, 0.95));
    public static readonly SubstanceKind BladeBone = new(Substance.Stone, "shoulder blade", new TintRatio(2.02, 1.98, 1.76));
    public static readonly SubstanceKind SaltCrust = new(Substance.Stone, "salt crust", new TintRatio(2.24, 2.19, 2.22));
    public static readonly SubstanceKind Flax = new(Substance.Cloth, "flax", TintRatio.Same);
    public static readonly SubstanceKind Wool = new(Substance.Cloth, "wool", new TintRatio(0.94623655, 0.9770115, 1.027027));
    public static readonly SubstanceKind DarkSkin = new(Substance.Skin, "dark", new TintRatio(0.65454547, 0.63157894, 0.6153846));

    public static readonly SubstanceKind ForageFish = new(Substance.Fish, "forage fish", new TintRatio(0.95, 1, 1.05));
    public static readonly SubstanceKind ReefFish = new(Substance.Fish, "reef fish", new TintRatio(1.1, 0.85, 0.6));
    public static readonly SubstanceKind HunterFish = new(Substance.Fish, "hunter fish", TintRatio.Same);
    public static readonly SubstanceKind BottomFish = new(Substance.Fish, "bottom fish", new TintRatio(0.7, 0.62, 0.5));
    public static readonly SubstanceKind RoamerFish = new(Substance.Fish, "roamer fish", new TintRatio(0.8, 0.88, 1.05));
    public static readonly SubstanceKind NightFish = new(Substance.Fish, "night fish", new TintRatio(0.6, 0.4, 0.38));

    public static readonly SubstanceKind[] Fish = { ForageFish, ReefFish, HunterFish, BottomFish, RoamerFish, NightFish };

    public static readonly SubstanceKind[] All = { Oak, Ash, Pine, Palm, Flint, Chalk, Sarsen, CaveStone, Lava, Basalt, BladeBone, SaltCrust, Flax, Wool, DarkSkin, ForageFish, ReefFish, HunterFish, BottomFish, RoamerFish, NightFish };

    public static SubstanceKind Named(string name)
    {
        foreach (var k in All)
            if (k.name == name) return k;
        return null;
    }

    public override string ToString() => $"{family} {name}";
}
