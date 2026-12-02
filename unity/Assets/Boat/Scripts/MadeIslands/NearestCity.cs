using System.Collections.Generic;
using UnityEngine;

// The nearest great city to home (K17, D34), for the weather's home lane (HomeLane): the islands laid out as play lays them (IslandLayout, round the home island, the wreck's cay and the forest island), the great cities granted as play grants them (WorldSites), and the one nearest the home island's middle.
public sealed class NearestCity : INearestCity
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Register() => HomeLane.FoundBy(new NearestCity());

#if UNITY_EDITOR
    [UnityEditor.InitializeOnLoadMethod]
    static void RegisterInTheEditor() => Register();
#endif

    public bool Find(int worldSeed, Vector2 home, out Vector2 city)
    {
        var avoid = new List<Vector3>();
        foreach (var p in new[] { IslandPlan.Home(worldSeed), IslandPlan.Wreck(worldSeed), IslandPlan.Forest(worldSeed) }) avoid.Add(new Vector3(p.centre.x, p.centre.y, p.half));
        var sites = WorldSites.Make(worldSeed, IslandLayout.All(worldSeed, avoid));
        city = home;
        float best = float.MaxValue;
        foreach (var key in sites.cityKeys)
        {
            var at = sites.CentreOf(key);
            float d = World.Distance(at, home);
            if (d >= best) continue;
            best = d;
            city = at;
        }
        return best < float.MaxValue;
    }
}
