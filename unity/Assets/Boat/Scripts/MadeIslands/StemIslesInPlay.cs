using UnityEngine;

// The islands on a stem put into the played world as the game loads (brief 420), only with -stem-isles: handed to the islands' plan before anything asks for an island. Where they stand is logged when it is known.
public static class StemIslesInPlay
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSplashScreen)]
    static void Begin()
    {
        if (StemSwitch.On) new StemIslesHanded(IslandWorld.Current) { Told = Say }.HandIn();
    }

    static void Say(int world, StemIslesHanded.Isle isle) => Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "STEM world {0}: an island on a stem at {1:0} {2:0}, {3:0} km from home, seed {4}, {5:0} m high, its crack toward {6:0}", world, isle.place.centre.x, isle.place.centre.y, World.Distance(isle.place.centre, World.HomeCentre) / 1000f, isle.place.seed, isle.Shape.peak, isle.Shape.crackBearing));
}
