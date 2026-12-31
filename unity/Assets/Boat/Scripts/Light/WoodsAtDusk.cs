using System;

// Whether all that grows darkens with the sky once the sun is low (-woods-at-dusk, off): trees, bushes, flowers and grass then take at dusk and by night the share of the sky's light they take in the shade at noon, with none of the glow of before; the sums are LeafLight's (Shown, Dusked), numbers the shaders read already.
public static class WoodsAtDusk
{
    public const string Flag = "-woods-at-dusk";

    public static readonly bool On = Asked(CommandLine.Given);

    public static bool Asked(string[] args) => Array.IndexOf(args, Flag) >= 0;
}
