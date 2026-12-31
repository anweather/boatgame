// The places of the building kit's looks in its small tables of colours (TintPlaces), taken from any thread before the colours are painted: its one palette, and a table for the looks drawn as one or lit alike.
public static class KitTints
{
    public const int PaletteSize = 256, Most = 256;
    public const float PaletteV = 0.5f / Tones.High;

    public static string InPalette(string look, bool asSeen) => asSeen ? look + ", as seen" : look;

    public static int PaletteAt(string look, bool asSeen = false) => TintPlaces.Table("the kit's palette", PaletteSize).Held(InPalette(look, asSeen));

    public static float PaletteU(string look, bool asSeen = false) => (PaletteAt(look, asSeen) + 0.5f) / Tones.Wide;

    public static TintPlaces Of(string shared) => TintPlaces.Table("even " + shared, Most);

    public static TintPlaces Of(KitTogether.Key k) => TintPlaces.Table("kit " + k.paint + " " + Told(k.lets) + " " + Told(k.porous) + " " + Told(k.shine) + (k.indoors ? " indoors" : ""), Most);

    static int Told(float share) => UnityEngine.Mathf.RoundToInt(share * 1e6f);
}
