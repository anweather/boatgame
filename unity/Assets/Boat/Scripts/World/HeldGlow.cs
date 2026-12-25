// The glow on the mast rare and sure (experiment #1343, off by default, -glow-held): the glow is one sign held while a storm's charge lasts, not one a lit spell of the clock, at Rate of lightning's odds a minute, so with the crew idle a strike usually follows; with the struck mast's sail furled only Furled of the odds is left, so taking sail in is worth doing.
public static class HeldGlow
{
    public const string Flag = "-glow-held";
    public static bool On = CommandLine.Has(Flag);

    public const float Rate = 0.244f, Furled = 0.2f;
}
