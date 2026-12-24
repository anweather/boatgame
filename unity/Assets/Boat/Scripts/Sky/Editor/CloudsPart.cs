// The clouds' scene part (R02): the clouds' own render pass (CloudFeature) and the storm's grade (StormGradeFeature, B159) and our tone curve (ToneCurveFeature, #1113) on each URP renderer, once, and the camera's picture of the solid things and their depth at full size, which the sea shows through the water (Sea.shader; at half size a thing's edge under water is ragged).
using UnityEditor;
using UnityEngine;

public class CloudsPart : ScenePart
{
    public override int Order => 1400;

    public override void Lay(SceneBuild scene)
    {
        foreach (var path in new[] { "Assets/Settings/PC_RPAsset.asset", "Assets/Settings/Mobile_RPAsset.asset" })
        {
            var asset = AssetDatabase.LoadAssetAtPath<UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset>(path);
            if (asset == null) continue;
            asset.supportsCameraOpaqueTexture = true;
            asset.supportsCameraDepthTexture = true;
            var so = new SerializedObject(asset);
            var down = so.FindProperty("m_OpaqueDownsampling");
            if (down != null)
            {
                down.intValue = 0;
                so.ApplyModifiedPropertiesWithoutUndo();
            }
            EditorUtility.SetDirty(asset);
        }
        foreach (var path in new[] { "Assets/Settings/PC_Renderer.asset", "Assets/Settings/Mobile_Renderer.asset" })
        {
            var data = AssetDatabase.LoadAssetAtPath<UnityEngine.Rendering.Universal.UniversalRendererData>(path);
            if (data == null) continue;
            if (!data.rendererFeatures.Exists(f => f is StormGradeFeature))
            {
                var grade = ScriptableObject.CreateInstance<StormGradeFeature>();
                grade.name = "Storm grade";
                grade.shader = Shader.Find("Hidden/Boat/Storm Grade");
                AssetDatabase.AddObjectToAsset(grade, data);
                data.rendererFeatures.Add(grade);
                data.SetDirty();
                EditorUtility.SetDirty(data);
            }
            if (!data.rendererFeatures.Exists(f => f is ToneCurveFeature))
            {
                var curve = ScriptableObject.CreateInstance<ToneCurveFeature>();
                curve.name = "Tone curve";
                curve.shader = Shader.Find("Hidden/Boat/Tone Curve");
                AssetDatabase.AddObjectToAsset(curve, data);
                data.rendererFeatures.Add(curve);
                data.SetDirty();
                EditorUtility.SetDirty(data);
            }
            var before = Shader.Find("Hidden/Boat/Clouds Before");
            if (data.rendererFeatures.Find(f => f is CloudFeature) is CloudFeature laid)
            {
                if (laid.beforeLand == before) continue;
                laid.beforeLand = before;
                EditorUtility.SetDirty(laid);
                continue;
            }
            var feature = ScriptableObject.CreateInstance<CloudFeature>();
            feature.name = "Clouds";
            feature.shader = Shader.Find("Hidden/Boat/Cloud Pass");
            feature.beforeLand = before;
            AssetDatabase.AddObjectToAsset(feature, data);
            data.rendererFeatures.Add(feature);
            data.SetDirty();
            EditorUtility.SetDirty(data);
        }
        AssetDatabase.SaveAssets();
    }
}
