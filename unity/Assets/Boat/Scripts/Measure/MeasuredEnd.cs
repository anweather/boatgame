using UnityEngine;

// A measurer that is done leaves the game: Play mode in the Editor, the game itself in a build.
public static class MeasuredEnd
{
    public static void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
