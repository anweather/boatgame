using System.Collections.Generic;
using UnityEngine;

// The game filling the sea's, the sky's, the far view's and the ice's faces (R19, as City/Game/CityFacesFilled fills the city's): once the game's assemblies load, after each face's reset and before any scene (R31), and in the Editor as it loads, the hulls (every Hull), the crew (Sailor.Mine, every Sailor, ThirdPersonView.Draws) and the islands (Islands.Instance's seed and surf beds) for the sea, the sea's level (SeaInScene) and the ice wall's mist (IceWall.See, R38) for the sky, the islands' seed for the far view, the weather's clock, the sea's height and surface and the ring waves' added water (W27) and where each boat this machine runs lies in the world (HullsRunHere, #1380: afloat, not stowed, not asleep) for the ice (IceFaces, R38), the sea's wind as the wind over the land (WindOverLand, I33), and home's hour for the world's warmth (Warmth.HomeHourNow, W22); the islands' plan, the weather's drift and the home lane by PlanFacesFilled (R40). Only this file and PlanFacesFilled cross from those four to the game.
public static class SeaFacesFilled
{
    static readonly ISea theSea = SeaInScene.Handed;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterAssembliesLoaded)]
#if UNITY_EDITOR
    [UnityEditor.InitializeOnLoadMethod]
#endif
    public static void Fill()
    {
        PlanFacesFilled.Fill();
        var islands = new IslandsFace();
        SeaFaces.Fill(new HullsFace(), new CrewFace(), islands);
        SkyFaces.Fill(new SeaFace());
        FarFaces.Fill(islands);
        FarFaces.StormAt = place => SkyInScene.Handed.Here ? SkyInScene.Handed.WeatherAt(place).storm : 0f;
        FarFaces.HourAt = place => SkyInScene.Handed.Here ? SkyInScene.Handed.HourAt(GameClock.World, place) : 12f;
        SkyFaces.MistSee = IceWall.See;
        IceFaces.WeatherClock = () => Pace.WeatherNow;
        IceFaces.SeaHeight = () => theSea.InScene != null ? theSea.InScene.Waves.SignificantHeight : 0.6f;
        IceFaces.Surface = () => theSea.InScene;
        IceFaces.AddedWater = (places, n, height, flow) =>
        {
            if (SeaHeightSources.Count == 0) return false;
            System.Array.Clear(height, 0, n);
            SeaHeightSources.AddTo(places, n, GameClock.World, height, flow);
            return true;
        };
        IceFaces.HullsRunHere = HullsRunHere;
        WindOverLand.Toward = WindNow;
        Warmth.HomeHourNow = () => Pace.Settings.HourAt(GameClock.World, 0f);
    }

    static void HullsRunHere(List<Vector2> into)
    {
        foreach (var b in Every<Boat>.All)
        {
            if (b.remote || b.Stowed || b.Body == null || b.Body.isKinematic) continue;
            var p = World.Of(b.Body.position);
            into.Add(new Vector2(p.x, p.z));
        }
    }

    static Vector2 WindNow()
    {
        if (!theSea.Here) return Vector2.zero;
        var wind = theSea.Weather.Wind;
        return new Vector2(wind.x, wind.z);
    }

    sealed class HullsFace : ISeaHulls
    {
        public IReadOnlyList<ISeaHull> All => Every<Hull>.All;
    }

    sealed class CrewFace : ISeaCrew
    {
        public ISwimmer Mine => Sailor.Mine;
        public IReadOnlyList<ISwimmer> All => Every<Sailor>.All;
        public bool DrawsFromBehind(Camera camera) => ThirdPersonView.Draws(camera);
    }

    sealed class IslandsFace : ISeaIslands, IFarIslands
    {
        public bool Here => global::Islands.Instance != null;
        public int Seed => global::Islands.Instance.seed;
        public SurfBed BedAt(Vector2 at) => global::Islands.Instance.BedAt(at);
        public bool ShowsNear(IslandSeen plan) => global::Islands.Instance != null && global::Islands.Instance.ShowsNear((IslandPlan)plan.plan);
    }

    sealed class SeaFace : ISkySea
    {
        public float Level => theSea.Level;
    }
}
