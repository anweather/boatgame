using System.Threading.Tasks;
using UnityEngine;

// The island with the dam put into the played world as the game loads (702), only with -dam-isle: handed to the islands' plan before anything asks for an island. Where it stands is logged when it is known.
public static class DamIslesInPlay
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSplashScreen)]
    static void Begin()
    {
        if (!DamSwitch.On) return;
        Task.Run(() => DamIslesHanded.Whole);
        new DamIslesHanded(IslandWorld.Current) { Told = Say }.HandIn();
    }

    static void Say(int world, DamIslesHanded.Isle isle) => Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "DAM ISLE world {0}: at {1:0} {2:0}, {3:0} km from home", world, isle.centre.x, isle.centre.y, World.Distance(isle.centre, World.HomeCentre) / 1000f));
}
