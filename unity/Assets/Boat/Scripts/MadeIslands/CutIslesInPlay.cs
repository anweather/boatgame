using UnityEngine;

// The islands cut in two put into the played world as the game loads (brief 421), only with -cut-isles: handed to the islands' plan before anything asks for an island, worked out on the workers when the first is asked for. Where they stand is logged when it is known.
public static class CutIslesInPlay
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSplashScreen)]
    static void Begin()
    {
        if (!CutSwitch.On) return;
        var isles = new CutIslesHanded(IslandWorld.Current) { Told = Say };
        isles.HandIn();
    }

    static void Say(int world, CutIslesHanded.Isle isle) => Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "CUT world {0}: an island at {1:0} {2:0}, {3:0} km from home, {4:0} m high, its cut toward {5:0}", world, isle.place.centre.x, isle.place.centre.y, World.Distance(isle.place.centre, World.HomeCentre) / 1000f, isle.Shape.peak, isle.Shape.bearing));
}
