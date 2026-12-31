using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

// The list of shader forms made on the PC (ShadersMet, preloaded before the first scene) left out of a build for a machine that has a recording of its own (StreamingAssets/FirstMet, WarmAhead), and put back in the project as the build ends, whatever it ended with: on the Mac the list took 43 s before the first scene and held none of the forms that stop the game (#1771, unity/docs/first-visits.md). A development build has it never: it is the build that records (forms-tour.mjs), and what the list has made before the first scene would be in no recording. A machine with no recording keeps it, so the PC's build is as it was until the PC has recorded its own.
public sealed class ShadersMetLeftOut : System.IDisposable
{
    readonly SerializedObject settings;
    readonly Object[] were;

    public static string RecordingOf(BuildTarget target) => target == BuildTarget.StandaloneOSX ? "OSXPlayer-Metal" : "WindowsPlayer-Direct3D11";

    public static bool HasItsOwn(BuildTarget target)
    {
        string folder = Path.Combine(Application.streamingAssetsPath, WarmAhead.Folder, RecordingOf(target));
        return Directory.Exists(folder) && Directory.GetFiles(folder, "*.forms.txt").Length > 0;
    }

    public ShadersMetLeftOut(BuildTarget target, bool records)
    {
        settings = new SerializedObject(GraphicsSettings.GetGraphicsSettings());
        var list = settings.FindProperty("m_PreloadedShaders");
        were = new Object[list.arraySize];
        for (int i = 0; i < were.Length; i++) were[i] = list.GetArrayElementAtIndex(i).objectReferenceValue;
        bool left = records || HasItsOwn(target);
        if (left) Lay(new Object[0]);
        Debug.Log(records ? "ShadersMet left out: a development build records the forms, and one made before the first scene is heard by nobody" : left ? $"ShadersMet left out: {RecordingOf(target)} has its own recording" : $"ShadersMet preloaded: {RecordingOf(target)} has no recording of its own");
    }

    void Lay(Object[] shaders)
    {
        settings.Update();
        var list = settings.FindProperty("m_PreloadedShaders");
        list.arraySize = shaders.Length;
        for (int i = 0; i < shaders.Length; i++) list.GetArrayElementAtIndex(i).objectReferenceValue = shaders[i];
        settings.ApplyModifiedPropertiesWithoutUndo();
    }

    public void Dispose()
    {
        if (settings.FindProperty("m_PreloadedShaders").arraySize != were.Length)
        {
            Lay(were);
            AssetDatabase.SaveAssetIfDirty(settings.targetObject);
        }
        settings.Dispose();
    }
}
