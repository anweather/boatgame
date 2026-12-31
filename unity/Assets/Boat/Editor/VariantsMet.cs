using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.Rendering;

// The shader variants no player can meet are left out of a build before they are compiled: which, says FormsBuilt, from what the build was asked for (WindowsBuild) and the rules of FormsNeverMet. In the Editor nothing is left out. What was kept is counted for the build's line in the log. Its version goes up with any rule: Unity keeps what was left out until the shader or this number changes.
[BuildCallbackVersion(6)]
public class VariantsMet : IPreprocessShaders
{
    public static int Kept, LeftOut;

    public int callbackOrder => 0;

    static FormsBuilt Build => new() { singleLooks = WindowsBuild.SingleLooks, mountain = WindowsBuild.Mountain, lowHaze = WindowsBuild.LowHaze, mixed = SkyLooks.MixedInThisBuild, forPlay = WindowsBuild.Played };

    public void OnProcessShader(Shader shader, ShaderSnippetData snippet, IList<ShaderCompilerData> variants)
    {
        bool patched = variants.Count > 0 && Asks(shader, snippet, variants[0], SandPatchPlan.PatchKeyword);
        var kept = Build.Kept(shader.name, variants.Select(v => v.shaderKeywordSet.GetShaderKeywords().Select(k => k.name).ToArray()).ToArray(), on => SandPatchPlan.EverDrawn(!patched || on.Contains(SandPatchPlan.PatchKeyword), on.Contains(SandPatchPlan.OverlayKeyword), on.Contains("LOD_FADE_CROSSFADE"), snippet.passType == PassType.ShadowCaster));
        for (int i = variants.Count - 1; i >= 0; i--)
        {
            if (kept[i]) continue;
            variants.RemoveAt(i);
            LeftOut++;
        }
        Kept += variants.Count;
    }

    static bool Asks(Shader shader, ShaderSnippetData snippet, ShaderCompilerData variant, string word)
    {
        var keyword = shader.keywordSpace.FindKeyword(word);
        return keyword.isValid && ShaderUtil.PassHasKeyword(shader, snippet.pass, keyword, snippet.shaderType, variant.shaderCompilerPlatform);
    }
}
