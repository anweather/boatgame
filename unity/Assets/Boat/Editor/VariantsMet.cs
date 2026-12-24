using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.Rendering;

// The shader variants no player can meet are left out of a build before they are compiled: those that draw a single look of the sky or the sea, unless the build asks for them (SkyLooks and SeaLooks NeedSingleLooks, WindowsBuild.SingleLooks), and the land's impossible mixes (SandPatchPlan.EverDrawn, RunningSand.EverDrawn). In the Editor nothing is left out. What was kept is counted for the build's line in the log. The air's own looks (AirLooks) are on for every player, and at nought they draw the air of before, so a build holds each shader that asks for them once and not twice.
public class VariantsMet : IPreprocessShaders
{
    static readonly HashSet<string> SingleLooks = new(SkyLooks.NeedSingleLooks.Concat(SeaLooks.NeedSingleLooks));

    public static int Kept, LeftOut;

    public int callbackOrder => 0;

    public void OnProcessShader(Shader shader, ShaderSnippetData snippet, IList<ShaderCompilerData> variants)
    {
        bool ground = variants.Count > 0 && Asks(shader, snippet, variants[0], LooksCompiled.Ground);
        bool patched = variants.Count > 0 && Asks(shader, snippet, variants[0], SandPatchPlan.PatchKeyword);
        bool airAlwaysDrawn = variants.Count > 0 && !WindowsBuild.SingleLooks && Asks(shader, snippet, variants[0], AirLooks.Keyword);
        for (int i = variants.Count - 1; i >= 0; i--)
        {
            var on = variants[i].shaderKeywordSet.GetShaderKeywords().Select(k => k.name).ToArray();
            bool met = (WindowsBuild.SingleLooks || !on.Any(SingleLooks.Contains)) && (!airAlwaysDrawn || on.Contains(AirLooks.Keyword))
                && (!ground || RunningSand.EverDrawn(on.Contains(LooksCompiled.Runs), on.Contains(LooksCompiled.Ground)))
                && SandPatchPlan.EverDrawn(!patched || on.Contains(SandPatchPlan.PatchKeyword), on.Contains(SandPatchPlan.OverlayKeyword), on.Contains("LOD_FADE_CROSSFADE"), snippet.passType == PassType.ShadowCaster);
            if (met) continue;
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
