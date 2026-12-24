using UnityEngine;

// The sky's face on the sea above it (R19): the sea's level, where lightning strikes and the fog's wall stands, and how far the eye sees through the ice wall's mist (MistSee, R38: the ice's own sums, handed in from above the sea; nothing hidden while unfilled). The game fills it once its assemblies load, before any scene (Play/SeaFacesFilled); each play session begins unfilled (R31), and the sea read unfilled throws. Its face on the world's plan (Plan, R40, filled by Play/PlanFacesFilled): the weather's steady drift for a seed, the way from the starting island to the village and the calm lane's two ends (LaneEnds), read unfilled it throws too. The sky names nothing above itself.
public static class SkyFaces
{
    static ISkySea sea;
    static ISkyPlan plan;

    public static bool Filled => sea != null;

    public static void Fill(ISkySea sea) => SkyFaces.sea = sea ?? throw new System.ArgumentNullException(nameof(sea));

    public static bool PlanFilled => plan != null;

    public static void FillPlan(ISkyPlan plan) => SkyFaces.plan = plan ?? throw new System.ArgumentNullException(nameof(plan));

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    public static void Reset()
    {
        sea = null;
        plan = null;
        MistSee = null;
    }

    public static ISkySea Sea => sea ?? throw new System.InvalidOperationException("SkyFaces.Sea is read before the game filled it (Play/SeaFacesFilled.Fill); a test that reset the faces fills them again");

    public static ISkyPlan Plan => plan ?? throw new System.InvalidOperationException("SkyFaces.Plan is read before the game filled it (Play/PlanFacesFilled.Fill); a test that reset the faces fills them again");

    public static float SeaLevel => Sea.Level;

    public static System.Func<int, Vector2, double, float> MistSee { get; set; }

    public static float SeeThroughMist(int seed, Vector2 at, double world) => MistSee?.Invoke(seed, at, world) ?? float.PositiveInfinity;
}

public interface ISkySea
{
    float Level { get; }
}

public interface ISkyPlan
{
    Vector2 Steering(int seed);
    Vector2 ToTheVillage(int seed);
    LaneEnds Lane(int seed);
}

public readonly struct LaneEnds
{
    public readonly Vector2 home, city;
    public readonly bool any;

    public LaneEnds(Vector2 home, Vector2 city, bool any)
    {
        this.home = home;
        this.city = any ? World.Near(city, home) : home;
        this.any = any;
    }

    LaneEnds(bool any, Vector2 home, Vector2 city)
    {
        this.home = home;
        this.city = city;
        this.any = any;
    }

    public static LaneEnds AsFound(Vector2 home, Vector2 city, bool any) => new(any, home, city);

    public float Km => any ? (city - home).magnitude / 1000f : 0f;

    public Vector2 Middle => 0.5f * (home + city);

    public Vector2 Way => any && (city - home).sqrMagnitude > 1f ? (city - home).normalized : Vector2.up;

    public Vector2 Across => new Vector2(-Way.y, Way.x);

    public LaneEnds Beyond(float metres) => any ? new LaneEnds(home + Way * Mathf.Min(metres, (city - home).magnitude), city, true) : this;

    public Vector2 Nearest(Vector2 at)
    {
        at = World.Near(at, home);
        var line = city - home;
        float t = line.sqrMagnitude > 1f ? Mathf.Clamp01(Vector2.Dot(at - home, line) / line.sqrMagnitude) : 0f;
        return home + line * t;
    }

    public float Off(Vector2 at) => any ? (World.Near(at, home) - Nearest(at)).magnitude : float.PositiveInfinity;
}
