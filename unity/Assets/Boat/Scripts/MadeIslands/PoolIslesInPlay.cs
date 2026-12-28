using UnityEngine;

// The islands of pools put into the played world as the game loads (brief 419), only with -pool-isles: handed to the islands' plan before anything asks for an island, worked out on the workers when the first is asked for. Where they stand is logged when it is known.
public static class PoolIslesInPlay
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterAssembliesLoaded)]
    static void Begin()
    {
        if (!PoolSwitch.On) return;
        new PoolIslesHanded(IslandWorld.Current) { Told = Say }.HandIn();
    }

    static void Say(int world, PoolIslesHanded.Isle isle) => Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "POOLS world {0}: an island at {1:0} {2:0}, {3:0} km from home, its highest pool at {4:0} m, its landing toward {5:0}", world, isle.place.centre.x, isle.place.centre.y, World.Distance(isle.place.centre, World.HomeCentre) / 1000f, isle.Shape.head, isle.Shape.landingBearing));
}
