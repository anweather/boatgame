// The sky's face on the sea above it (R19): the sea's level, where lightning strikes and the fog's wall stands. The game fills it before the first scene loads (Play/SeaFacesFilled); the sky names nothing above itself.
public static class SkyFaces
{
    public static ISkySea Sea { get; set; }

    public static float SeaLevel => Sea != null ? Sea.Level : 0f;
}

public interface ISkySea
{
    float Level { get; }
}
