using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.Rendering;

// The shader variants no player can meet are left out of a build before they are compiled: those that draw a single look of the sky or the sea, unless the build asks for them (SkyLooks and SeaLooks NeedSingleLooks, WindowsBuild.SingleLooks), and the land's impossible mixes (SandPatchPlan.EverDrawn). In the Editor nothing is left out. What was kept is counted for the build's line in the log. The air's own looks (AirLooks) are on for every player, and at nought they draw the air of before, so a build holds each shader that asks for them once and not twice. Last go the forms the game never draws (FormsNeverMet). Its version goes up with any rule: Unity keeps what was left out until the shader or this number changes.
[BuildCallbackVersion(2)]
public class VariantsMet : IPreprocessShaders
{
    static readonly HashSet<string> SingleLooks = new(SkyLooks.NeedSingleLooks.Concat(SeaLooks.NeedSingleLooks));

    public static int Kept, LeftOut;

    public int callbackOrder => 0;

    public void OnProcessShader(Shader shader, ShaderSnippetData snippet, IList<ShaderCompilerData> variants)
    {
        bool airAlwaysDrawn = variants.Count > 0 && !WindowsBuild.SingleLooks && Asks(shader, snippet, variants[0], AirLooks.Keyword);
        for (int i = variants.Count - 1; i >= 0; i--)
        {
            var on = variants[i].shaderKeywordSet.GetShaderKeywords().Select(k => k.name).ToArray();
            bool met = (SkyLooks.MixedInThisBuild || !on.Contains(SkyLooks.Mixed)) && (WindowsBuild.SingleLooks || !on.Any(SingleLooks.Contains)) && (!airAlwaysDrawn || on.Contains(AirLooks.Keyword))
                && SandPatchPlan.EverDrawn(on.Contains(SandPatchPlan.PatchKeyword), on.Contains(SandPatchPlan.OverlayKeyword), on.Contains("LOD_FADE_CROSSFADE"), snippet.passType == PassType.ShadowCaster);
            if (met) continue;
            variants.RemoveAt(i);
            LeftOut++;
        }
        NeverDrawn(variants);
        Kept += variants.Count;
    }

    static void NeverDrawn(IList<ShaderCompilerData> variants)
    {
        var against = FormsNeverMet.Against(variants.Select(v => v.shaderKeywordSet.GetShaderKeywords().Select(k => k.name).ToArray()).ToArray());
        for (int i = variants.Count - 1; i >= 0; i--)
        {
            if (against[i] == null) continue;
            variants.RemoveAt(i);
            LeftOut++;
        }
    }

    static bool Asks(Shader shader, ShaderSnippetData snippet, ShaderCompilerData variant, string word)
    {
        var keyword = shader.keywordSpace.FindKeyword(word);
        return keyword.isValid && ShaderUtil.PassHasKeyword(shader, snippet.pass, keyword, snippet.shaderType, variant.shaderCompilerPlatform);
    }
}
