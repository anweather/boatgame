using UnityEngine;

// The tilted islands put into the played world as the game loads (brief 441), only with -tilt-isles: handed to the islands' plan before anything asks for an island, worked out on the workers when the first is asked for. Where they stand is logged when it is known.
public static class TiltIslesInPlay
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSplashScreen)]
    static void Begin()
    {
        if (!TiltSwitch.On) return;
        var isles = new TiltIslesHanded(IslandWorld.Current) { Told = Say };
        isles.HandIn();
    }

    static void Say(int world, TiltIslesHanded.Isle isle) => Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "TILT world {0}: an island at {1:0} {2:0}, {3:0} km from home, its edge {4:0} m high, its landing toward {5:0}", world, isle.place.centre.x, isle.place.centre.y, World.Distance(isle.place.centre, World.HomeCentre) / 1000f, isle.Shape.lipHigh, isle.Shape.landingBearing));
}
