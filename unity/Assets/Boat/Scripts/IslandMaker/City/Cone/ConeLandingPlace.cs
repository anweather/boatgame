// The smoking cone's landing quarter as a place in the one list (PlaceList): its plan, its ground, its kinds, its people by the hour and what glows in it.
public static class ConeLandingPlace
{
    public static readonly MadePlace[] Places =
    {
        new(ConeLanding.Key, ConeLanding.Settlement, ConeLanding.Drawn, new PlaceKit(ConeLandingData.Kinds, (h, _) => ConeLandingKit.Make(h), h => h.household.name, h => new[] { h.household.name }))
        {
            folk = ConeFolk.At,
            smokes = () => ConeLanding.Smokes,
            glows = new PlaceGlow[] { new(CityLooks.GlassBlue, 0.8f, 0.9f), new(CityLooks.GlassGreen, 0.6f, 0.9f), new(CityLooks.GlassAmber, 0.5f, 0.9f), new(CityLooks.GlassRuby, 0.7f, 0.9f), new(CityLooks.GlassClear, 0.3f, 0.9f) },
        },
    };
}
