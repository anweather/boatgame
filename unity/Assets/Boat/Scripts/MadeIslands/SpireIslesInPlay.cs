using UnityEngine;

// The islands of spires put into the played world as the game loads (brief 406), only with -spire-isles: handed to the islands' plan before anything asks for an island, worked out on the workers when the first is asked for. Where they stand is logged when it is known.
public static class SpireIslesInPlay
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterAssembliesLoaded)]
    static void Begin()
    {
        if (!SpireSwitch.On) return;
        var isles = new SpireIslesHanded(IslandWorld.Current) { Told = Say };
        isles.HandIn();
    }

    static void Say(int world, SpireIslesHanded.Isle isle) => Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "SPIRES world {0}: a {1} island at {2:0} {3:0}, {4:0} km from home, its highest {5:0} m, its landing toward {6:0}", world, isle.place.size, isle.place.centre.x, isle.place.centre.y, World.Distance(isle.place.centre, World.HomeCentre) / 1000f, isle.Shape.peak, isle.Shape.landingBearing));
}
