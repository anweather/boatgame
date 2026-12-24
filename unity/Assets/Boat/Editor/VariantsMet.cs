using System.Collections.Generic;
using System.Linq;
using UnityEditor.Build;
using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.Rendering;

// The shader variants no player meets are left out of a build before they are compiled: the sky's single looks (SkyLooks.EditorsOwn: a build draws the game's own looks, none, or any mix, SkyLooks.Held) and the land's impossible mixes (SandPatchPlan.EverDrawn). In the Editor nothing is left out. What was kept and left out is counted for the build's line in the log (WindowsBuild).
public class VariantsMet : IPreprocessShaders
{
    static readonly HashSet<string> EditorsOwn = new(SkyLooks.EditorsOwn);

    public static int Kept, LeftOut;

    public int callbackOrder => 0;

    public void OnProcessShader(Shader shader, ShaderSnippetData snippet, IList<ShaderCompilerData> variants)
    {
        for (int i = variants.Count - 1; i >= 0; i--)
        {
            var on = variants[i].shaderKeywordSet.GetShaderKeywords().Select(k => k.name).ToArray();
            if (!on.Any(EditorsOwn.Contains) && SandPatchPlan.EverDrawn(on.Contains(SandPatchPlan.PatchKeyword), on.Contains(SandPatchPlan.OverlayKeyword), on.Contains("LOD_FADE_CROSSFADE"), snippet.passType == PassType.ShadowCaster)) continue;
            variants.RemoveAt(i);
            LeftOut++;
        }
        Kept += variants.Count;
    }
}
