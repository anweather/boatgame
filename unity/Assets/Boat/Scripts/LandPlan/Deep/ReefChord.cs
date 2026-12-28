// The chord each family of the city under the sea hums (brief 336): three notes of one row of plain ratios over the town's ground, so that every family fits every other; which family lacks one, and when in the town's own hum, at the hour the lamps are fed, its place stands empty. The sound module's ReefSpeaks hums them; the rules of the third note ask them.
public static class ReefChord
{
    public const float Ground = 82.5f, TownSeconds = 82f, GapFrom = 34f, GapFilled = 41f;
    public const int Families = 10, Lacking = 3;

    static readonly float[] chords =
    {
        1f, 1.5f, 2.5f,
        1.25f, 2f, 3f,
        1.5f, 2f, 2.5f,
        1f, 1.6666667f, 2.5f,
        1.125f, 2f, 1.5f,
        2f, 2.5f, 3f,
        0.75f, 1.5f, 2.5f,
        0.8333333f, 2f, 2.5f,
        1f, 2.25f, 1.5f,
        1.6666667f, 2f, 3f,
    };

    public static float Of(int family, int note) => chords[(family % Families + Families) % Families * 3 + note];
}
