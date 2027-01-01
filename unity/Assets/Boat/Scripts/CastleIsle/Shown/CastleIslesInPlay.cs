using System.Threading.Tasks;
using UnityEngine;

// The island with the Japanese castle put into the played world as the game loads (#1823), only with -castle-isle: handed to the islands' plan before anything asks for an island. Where it stands is logged when it is known.
public static class CastleIslesInPlay
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSplashScreen)]
    static void Begin()
    {
        if (!CastleIsleSwitch.On) return;
        LowWork.Run(() => CastleIslesHanded.Whole);
        new CastleIslesHanded(IslandWorld.Current) { Told = Say }.HandIn();
    }

    static void Say(int world, CastleIslesHanded.Isle isle) => Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "CASTLE ISLE world {0}: at {1:0} {2:0}, {3:0} km from home", world, isle.place.centre.x, isle.place.centre.y, World.Distance(isle.place.centre, World.HomeCentre) / 1000f));
}
