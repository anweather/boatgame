// Which forms of a shader's pass a build compiles, of those Unity would (VariantsMet hands them over, a stage of a pass at a time): what the build was asked for (a single look, the clouds before a mountain, the low haze, a play build's own), the land's impossible mixes (SandPatchPlan.EverDrawn), and last the forms the game never draws (FormsNeverMet). Plain, so that core/Tests/FormsAskedTests.cs asks the very same.
using System.Collections.Generic;
using System.Linq;

public struct FormsBuilt
{
    static readonly HashSet<string> OneLook = new(SkyLooks.NeedSingleLooks.Concat(SeaLooks.NeedSingleLooks));

    public bool singleLooks, mountain, lowHaze, mixed, forPlay;

    public bool Asked(string shader, string[] on, bool patched, bool casting) =>
        LowHaze.Built(on.Contains(LowHaze.Keyword), lowHaze) && CloudsBeforeLand.Built(shader, on.Contains(CloudsBeforeLand.Keyword), mountain) && (mixed || !on.Contains(SkyLooks.Mixed)) && (singleLooks || !on.Any(OneLook.Contains))
        && SandPatchPlan.EverDrawn(!patched || on.Contains(SandPatchPlan.PatchKeyword), on.Contains(SandPatchPlan.OverlayKeyword), on.Contains("LOD_FADE_CROSSFADE"), casting);

    public bool[] Kept(string shader, IReadOnlyList<string[]> forms, bool patched, bool casting)
    {
        var how = this;
        var asked = forms.Select(f => how.Asked(shader, f, patched, casting)).ToArray();
        var left = forms.Where((_, i) => asked[i]).ToArray();
        var against = FormsNeverMet.Against(left, shader, forPlay);
        int next = 0;
        return asked.Select(a => a && against[next++] == null).ToArray();
    }
}
