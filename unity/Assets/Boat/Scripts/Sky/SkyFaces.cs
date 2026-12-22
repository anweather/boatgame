using UnityEngine;

// The sky's face on the sea above it (R19): the sea's level, where lightning strikes and the fog's wall stands, and how far the eye sees through the ice wall's mist (MistSee, R38: the ice's own sums, handed in from above the sea; nothing hidden while unfilled). The game fills it once its assemblies load, before any scene (Play/SeaFacesFilled); each play session begins unfilled (R31), and the sea read unfilled throws. The sky names nothing above itself.
public static class SkyFaces
{
    static ISkySea sea;

    public static bool Filled => sea != null;

    public static void Fill(ISkySea sea) => SkyFaces.sea = sea ?? throw new System.ArgumentNullException(nameof(sea));

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    public static void Reset()
    {
        sea = null;
        MistSee = null;
    }

    public static ISkySea Sea => sea ?? throw new System.InvalidOperationException("SkyFaces.Sea is read before the game filled it (Play/SeaFacesFilled.Fill); a test that reset the faces fills them again");

    public static float SeaLevel => Sea.Level;

    public static System.Func<int, Vector2, double, float> MistSee { get; set; }

    public static float SeeThroughMist(int seed, Vector2 at, double world) => MistSee?.Invoke(seed, at, world) ?? float.PositiveInfinity;
}

public interface ISkySea
{
    float Level { get; }
}
