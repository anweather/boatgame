using System.Collections.Generic;
using UnityEngine;

// The game filling the sea's, the sky's and the far view's faces (R19, as City/Game/CityFacesFilled fills the city's): once the game's assemblies load, after each face's reset and before any scene (R31), and in the Editor as it loads, the hulls (every Hull), the crew (Sailor.Mine, every Sailor, ThirdPersonView.Draws) and the islands (Islands.Instance's seed and surf beds) for the sea, the sea's level (SeaInScene) for the sky, and the islands' seed and the ring waves' added water (W27) for the far view, the sea's wind as the wind over the land (WindOverLand, I33), and home's hour for the world's warmth (Warmth.HomeHourNow, W22). Only this file crosses from those three to the game.
public static class SeaFacesFilled
{
    static readonly ISea theSea = SeaInScene.Handed;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterAssembliesLoaded)]
#if UNITY_EDITOR
    [UnityEditor.InitializeOnLoadMethod]
#endif
    public static void Fill()
    {
        var islands = new IslandsFace();
        SeaFaces.Fill(new HullsFace(), new CrewFace(), islands);
        SkyFaces.Fill(new SeaFace());
        FarFaces.Fill(islands);
        FarFaces.WeatherClock = () => Pace.WeatherNow;
        FarFaces.SeaHeight = () => theSea.InScene != null ? theSea.InScene.Waves.SignificantHeight : 0.6f;
        FarFaces.Surface = () => theSea.InScene;
        FarFaces.AddedWater = (places, n, height, flow) =>
        {
            if (SeaHeightSources.Count == 0) return false;
            System.Array.Clear(height, 0, n);
            SeaHeightSources.AddTo(places, n, GameClock.World, height, flow);
            return true;
        };
        WindOverLand.Toward = WindNow;
        Warmth.HomeHourNow = () => Pace.Settings.HourAt(GameClock.World, 0f);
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
        public bool ShowsNear(IslandPlan plan) => global::Islands.Instance != null && global::Islands.Instance.ShowsNear(plan);
    }

    sealed class SeaFace : ISkySea
    {
        public float Level => theSea.Level;
    }
}
