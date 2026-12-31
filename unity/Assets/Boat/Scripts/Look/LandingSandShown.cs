using System.Threading.Tasks;
using UnityEngine;

// Hands the ground's shader the picture of the sand one lands on (LandingSand): drawn once on workers, every size of it too, and given over when it is whole; until then a plain one that shows nothing.
public sealed class LandingSandShown
{
    static readonly int Id = Shader.PropertyToID("_LandingSand");
    static readonly Color32 Plain = new(128, 128, 128, 0);
    Task<byte[][]> drawing;
    Texture2DArray sand;

    public void Set()
    {
        if (sand != null) return;
        if (drawing == null)
        {
            Shader.SetGlobalTexture(Id, Bare());
            drawing = Task.Run(LandingSandKept.Levels);
        }
        if (!drawing.IsCompleted) return;
        sand = new Texture2DArray(LandingSand.Side, LandingSand.Side, LandingSand.Pictures, TextureFormat.RGBA32, LandingSand.Sizes, true)
        {
            name = "Landing sand", wrapMode = TextureWrapMode.Repeat, filterMode = FilterMode.Trilinear, anisoLevel = 8, hideFlags = HideFlags.HideAndDontSave
        };
        var levels = drawing.Result;
        for (int level = 0; level < levels.Length; level++)
            for (int picture = 0; picture < LandingSand.Pictures; picture++) sand.SetPixelData(levels[level], level, picture, picture * (levels[level].Length / LandingSand.Pictures));
        sand.Apply(false, true);
        drawing = null;
        Shader.SetGlobalTexture(Id, sand);
    }

    static Texture2DArray Bare()
    {
        var bare = new Texture2DArray(1, 1, LandingSand.Pictures, TextureFormat.RGBA32, false, true) { name = "Landing sand, not drawn yet", hideFlags = HideFlags.HideAndDontSave };
        for (int picture = 0; picture < LandingSand.Pictures; picture++) bare.SetPixels32(new[] { Plain }, picture);
        bare.Apply(false, true);
        return bare;
    }
}
