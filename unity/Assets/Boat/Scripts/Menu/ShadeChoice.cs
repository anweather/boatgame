// Which shade a machine draws (#1647; ShadeByDetail draws it): low detail the least of it (Low); a weak graphics card (CloudsChoice) at middle detail the light one, with no soft shade in corners and two rings of the sun's shadow for four; every other machine, and whoever chose high, the whole. A detail given on the command line, as the tools that take pictures give it, is drawn whole whatever the card; -shade-light asks for the light one anywhere.
public enum ShadeDrawn { Whole, Light, Low }

public static class ShadeChoice
{
    public static ShadeDrawn For(int detail, bool detailGiven, bool weakCard, bool lightAsked) =>
        detail <= 0 ? ShadeDrawn.Low
        : lightAsked || detail == 1 && !detailGiven && weakCard ? ShadeDrawn.Light
        : ShadeDrawn.Whole;
}
