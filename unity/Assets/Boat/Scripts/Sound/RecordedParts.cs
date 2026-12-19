// The plans of the sounds made from real recordings behind -sound-3 (T181, D58): for each, its bank's name (a clip in Resources/SoundParts), its pieces (RecordedPieces.cs), how long its loop, how many layers, how long a span and its fades, its seed and its loudness; the recordings it was cut from are credited in Assets/Resources/SoundParts/CREDITS.md.
public static partial class RecordedParts
{
    public const string Folder = "SoundParts/";

    public static PartsPlan Sea => new("sea", SeaPieces, 47f, 2, 1.5f, 6f, 12f, 181, 0.12f);
    public static PartsPlan Surf => new("surf", SurfPieces, 53f, 1, 1.0f, 8f, 16f, 182, 0.12f);
    public static PartsPlan RainLight => new("rain-light", RainLightPieces, 41f, 2, 1.5f, 6f, 12f, 183, 0.08f);
    public static PartsPlan RainHeavy => new("rain-heavy", RainHeavyPieces, 43f, 2, 1.5f, 6f, 12f, 184, 0.15f);
    public static PartsPlan Stream => new("stream", StreamPieces, 37f, 1, 1.0f, 6f, 12f, 185, 0.1f);
    public static PartsPlan Falls => new("falls", FallsPieces, 39f, 2, 1.5f, 6f, 12f, 186, 0.12f);
    public static PartsPlan Wind => new("wind", WindPieces, 59f, 1, 2.0f, 8f, 16f, 187, 0.12f);
    public static PartsPlan Fire => new("fire", FirePieces, 43f, 1, 1.0f, 6f, 12f, 188, 0.1f);

    public static PartsPlan[] All => new[] { Sea, Surf, RainLight, RainHeavy, Stream, Falls, Wind, Fire };

    public const float Pitched = 0.25f;

    public static float Pitch(float made) => NewSounds.Recorded ? 1f + (made - 1f) * Pitched : made;
}
