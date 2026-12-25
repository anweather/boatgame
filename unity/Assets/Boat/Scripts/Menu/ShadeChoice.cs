// Which shade a machine draws (#1647; ShadeByDetail draws it): low detail the least of it (Low); middle detail the light one, with no soft shade in corners and two rings of the sun's shadow for four, on every card, for nobody saw the difference in eight pictures at full size; whoever chose high the whole. -shade-light asks for the light one at high too.
public enum ShadeDrawn { Whole, Light, Low }

public static class ShadeChoice
{
    const int High = 2;

    public static ShadeDrawn For(int detail, bool lightAsked)
    {
        if (detail <= 0) return ShadeDrawn.Low;
        return lightAsked || detail < High ? ShadeDrawn.Light : ShadeDrawn.Whole;
    }
}
