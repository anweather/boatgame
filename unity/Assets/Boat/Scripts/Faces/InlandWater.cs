using UnityEngine;

// Fresh water that stands or runs on land and is nobody's sea, river step or pool (702): whoever shows it says here how high it stands at a place and how it bears whoever swims there, and the player's feet ask. Nothing is asked while nobody shows any.
public static class InlandWater
{
    public delegate bool Stands(Vector3 at, out float level, out Vector3 flow);

    static Stands stands;

    public static void ShownBy(Stands by) => stands = by;

    public static void ShownNoMore(Stands by)
    {
        if (stands == by) stands = null;
    }

    public static bool At(Vector3 at, out float level, out Vector3 flow)
    {
        (level, flow) = (-1000f, Vector3.zero);
        return stands != null && stands(at, out level, out flow);
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    public static void Reset() => stands = null;
}
