using UnityEngine;

// The ring with one gap put into the played world as the game loads (brief 440), only with -ring-isles: handed to the islands' plan before anything asks for an island, worked out on the workers when it is first asked for. Where it stands is logged when it is known.
public static class RingIslesInPlay
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSplashScreen)]
    static void Begin()
    {
        if (!RingSwitch.On) return;
        var isles = new RingIslesHanded(IslandWorld.Current) { Told = Say };
        isles.HandIn();
    }

    static void Say(int world, RingIslesHanded.Isle isle) => Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "RING world {0}: at {1:0} {2:0}, {3:0} km from home, {4:0} m high, its gap toward {5:0}, storms from {6:0}", world, isle.place.centre.x, isle.place.centre.y, World.Distance(isle.place.centre, World.HomeCentre) / 1000f, isle.Shape.peak, isle.Shape.gapBearing, isle.place.stormFrom));
}
