using System.Threading.Tasks;
using UnityEngine;

// Hands the high thin cloud drawn as a sheet (CirrusSheet, -cirrus-sheet) its tile, drawn once on a worker (CirrusSmoke), and turns its compiled form on only once the tile is there: until then the combed threads show.
public sealed class CirrusSheetShown
{
    static readonly int SmokeId = Shader.PropertyToID("_CirrusSmoke");
    const string Name = "Cirrus smoke";
    Task<byte[]> drawing;
    Texture2D smoke;

    public void Set(string looks)
    {
        if (!CirrusSheet.On) return;
        if (smoke == null) Draw();
        bool shows = smoke != null && CirrusSheet.Drawn(looks);
        if (shows == Shader.IsKeywordEnabled(CirrusSheet.Keyword)) return;
        if (shows) Shader.EnableKeyword(CirrusSheet.Keyword);
        else Shader.DisableKeyword(CirrusSheet.Keyword);
    }

    void Draw()
    {
        if (Shader.GetGlobalTexture(SmokeId) is Texture2D before && before.name == Name) smoke = before;
        if (smoke != null) return;
        drawing ??= Task.Run(CirrusSmoke.Texture);
        if (!drawing.IsCompleted) return;
        smoke = new Texture2D(CirrusSmoke.Side, CirrusSmoke.Side, TextureFormat.RGBA32, true, true)
        {
            name = Name, wrapMode = TextureWrapMode.Repeat, filterMode = FilterMode.Trilinear, anisoLevel = 8, hideFlags = HideFlags.HideAndDontSave
        };
        smoke.SetPixelData(drawing.Result, 0);
        smoke.Apply(true, true);
        drawing = null;
        Shader.SetGlobalTexture(SmokeId, smoke);
    }
}
