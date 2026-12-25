// Leaving Play mode in the Editor puts a fresh islands' world back, as a script reload would, so the Editor's tests never see an islands' world a game played before them had changed (its options, the grounds handed to it).
public static class IslandsAfterPlay
{
#if UNITY_EDITOR
    [UnityEditor.InitializeOnLoadMethod]
    static void EndWithPlay() => UnityEditor.EditorApplication.playModeStateChanged += AfterPlay;

    public static void AfterPlay(UnityEditor.PlayModeStateChange change)
    {
        if (change == UnityEditor.PlayModeStateChange.EnteredEditMode) IslandWorld.Use(new IslandWorld());
    }
#endif
}
