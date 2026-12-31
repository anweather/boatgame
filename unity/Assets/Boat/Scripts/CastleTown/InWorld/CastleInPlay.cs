using System.Globalization;
using System.Threading.Tasks;
using UnityEngine;

// The castle town put into the played world as the game loads (#1824), only with -castle-town: its recipe is read from the resources on the main thread and the island handed to the islands' plan before anything asks where an island lies; the town itself is planned on a worker when its island is first asked for. Where it stands is logged when it is known.
public static class CastleInPlay
{
    const string Kind = "castle";

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSplashScreen)]
    static void Begin()
    {
        if (!CastleSwitch.On) return;
        var recipe = Resources.Load<TextAsset>(CastleRecipe.Folder + "/" + Kind);
        if (recipe == null)
        {
            Debug.LogError($"CASTLE no recipe {Kind} in the resources: no castle town in this world");
            return;
        }
        var read = CastleRecipe.Of(recipe.text, Kind + ".json");
        var ahead = LowWork.Run(() => new CastlePlan(read));
        new CastleHanded(IslandWorld.Current, () => ahead.GetAwaiter().GetResult()) { Told = Say, Gates = read.town.gates.Length + 1 }.HandIn();
    }

    static void Say(CastleHanded.Isle isle) => Debug.Log(string.Format(CultureInfo.InvariantCulture, "CASTLE world {0}: the castle town at {1:0} {2:0}, {3:0} km from home", isle.world, isle.centre.x, isle.centre.y, World.Distance(isle.centre, World.HomeCentre) / 1000f));
}
