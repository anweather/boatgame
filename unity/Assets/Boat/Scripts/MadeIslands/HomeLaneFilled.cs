using UnityEngine;

// The game filling the home lane's face (R35, as Play/SeaFacesFilled fills the sea's): as the game and the Editor load, the nearest great city (NearestCity) is handed to the islands' plan's HomeLane. Only this file hands it over; NearestCity knows nothing of who asks.
public static class HomeLaneFilled
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
#if UNITY_EDITOR
    [UnityEditor.InitializeOnLoadMethod]
#endif
    public static void Fill() => HomeLane.FoundBy(new NearestCity());
}
