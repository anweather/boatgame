// How much of a frame a great city's laying takes (#1818): most of it while the city is what is waited for, which is a save loaded at the city, its screen dark, and the city's own scene until the city stands, where one sees it come; what a sailed frame can spare otherwise.
public static class LayingPace
{
    public const float SparedMs = 2f, AwaitedMs = 33f, DarkMs = 50f;
    public const int CollidersSpared = 8;

    public static bool Awaited(bool dark, bool inTheWorld, bool laid) => dark || !inTheWorld && !laid;

    public static float Ms(bool dark, bool inTheWorld, bool laid) => dark ? DarkMs : Awaited(dark, inTheWorld, laid) ? AwaitedMs : SparedMs;

    public static int Colliders(bool dark, bool inTheWorld, bool laid) => Awaited(dark, inTheWorld, laid) ? int.MaxValue : CollidersSpared;
}
