// The world's radius in the drawing as a dial of the pace (B175, R15): its setting, kept with the storms' settings, which the pace hands to the far view's WorldShapes.Km whenever its settings change.
public static class WorldRadius
{
    public static readonly WeatherSetting Km = new("worldRadiusKm", WorldShapes.NewGameKm, 0f, WorldShapes.MostKm, "the world's radius in the drawing, in km: how fast the sea falls away and how far the horizon is (0 flat); the boats and the waves stay flat", "world {0:#,0.#' km';;'flat'}", steps: WorldShapes.Steps);
}
