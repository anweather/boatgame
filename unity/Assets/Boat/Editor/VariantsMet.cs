using System.Collections.Generic;
using System.Linq;
using UnityEditor.Build;
using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.Rendering;

// The shader variants no player can meet are left out of a build before they are compiled: those that draw a single look of the sky or the sea, unless the build asks for them (SkyLooks and SeaLooks NeedSingleLooks, WindowsBuild.SingleLooks), and the land's impossible mixes (SandPatchPlan.EverDrawn). In the Editor nothing is left out. What was kept is counted for the build's line in the log.
public class VariantsMet : IPreprocessShaders
{
    static readonly HashSet<string> SingleLooks = new(SkyLooks.NeedSingleLooks.Concat(SeaLooks.NeedSingleLooks));

    public static int Kept, LeftOut;

    public int callbackOrder => 0;

    public void OnProcessShader(Shader shader, ShaderSnippetData snippet, IList<ShaderCompilerData> variants)
    {
        for (int i = variants.Count - 1; i >= 0; i--)
        {
            var on = variants[i].shaderKeywordSet.GetShaderKeywords().Select(k => k.name).ToArray();
            bool met = CloudsBeforeLand.Built(shader.name, on.Contains(CloudsBeforeLand.Keyword)) && (WindowsBuild.SingleLooks || !on.Any(SingleLooks.Contains))
                && SandPatchPlan.EverDrawn(on.Contains(SandPatchPlan.PatchKeyword), on.Contains(SandPatchPlan.OverlayKeyword), on.Contains("LOD_FADE_CROSSFADE"), snippet.passType == PassType.ShadowCaster);
            if (met) continue;
            variants.RemoveAt(i);
            LeftOut++;
        }
        Kept += variants.Count;
    }
}
