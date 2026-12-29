using System;
using UnityEngine;

// What each of the castle island's stuffs (CastleStuff) wears in the game (#1823): one of the material library's kept looks (KitLook), and the colour it is to come out in, drawn to a few steps so that all that is built on the island needs few materials. Water wears none: it is drawn as water.
public readonly struct CastleWear : IEquatable<CastleWear>
{
    public const float Steps = 7f;
    public readonly KitLook look;
    public readonly int red, green, blue;

    CastleWear(KitLook look, Color c)
    {
        this.look = look;
        (red, green, blue) = (Mathf.RoundToInt(Mathf.Clamp01(c.r) * Steps), Mathf.RoundToInt(Mathf.Clamp01(c.g) * Steps), Mathf.RoundToInt(Mathf.Clamp01(c.b) * Steps));
    }

    public int Key => (((int)look * 8 + red) * 8 + green) * 8 + blue;
    public Color Colour => new(red / Steps, green / Steps, blue / Steps, 1f);

    public static bool Wet(CastleStuff s) => s is CastleStuff.Water or CastleStuff.Fall;

    public static KitLook LookOf(CastleStuff s) => s switch
    {
        CastleStuff.Stone or CastleStuff.Rock or CastleStuff.Field or CastleStuff.Block or CastleStuff.Tile or CastleStuff.Edge or CastleStuff.Ridge or CastleStuff.Bronze => KitLook.Stone,
        CastleStuff.Plaster or CastleStuff.Paper or CastleStuff.Painted or CastleStuff.Cloth => KitLook.Cloth,
        CastleStuff.Boards => KitLook.FreshPlank,
        CastleStuff.Wood => KitLook.Adzed,
        CastleStuff.Lacquer or CastleStuff.Gold => KitLook.Sealed,
        CastleStuff.Mat => KitLook.Mat,
        CastleStuff.Thatch => KitLook.Thatch,
        CastleStuff.Rope => KitLook.Rope,
        CastleStuff.Earth or CastleStuff.Moss or CastleStuff.Bank => KitLook.Earth,
        _ => throw new ArgumentOutOfRangeException(nameof(s), s, "water wears no look"),
    };

    public static CastleWear Of(CastleStuff s, Color c)
    {
        float grey = (c.r + c.g + c.b) / 3f, keeps = s is CastleStuff.Lacquer or CastleStuff.Gold or CastleStuff.Cloth ? 1f : 0.7f;
        return new CastleWear(LookOf(s), new Color(Mathf.Lerp(grey, c.r, keeps), Mathf.Lerp(grey, c.g, keeps), Mathf.Lerp(grey, c.b, keeps), 1f));
    }

    public bool Equals(CastleWear o) => look == o.look && red == o.red && green == o.green && blue == o.blue;

    public override bool Equals(object o) => o is CastleWear w && Equals(w);

    public override int GetHashCode() => ((int)look * 11 + red) * 121 + green * 11 + blue;
}
