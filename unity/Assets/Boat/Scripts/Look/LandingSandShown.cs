using System.Threading.Tasks;
using UnityEngine;

// Hands the ground's shader the pictures of the sand one lands on (LandingSand): drawn once on workers, every size of them too, four of them packed for a card that reads such blocks (LandingSandPacked) and the shingle and what lives in the sand whole, and given over when they are ready; until then plain ones that show nothing.
public sealed class LandingSandShown
{
    static readonly int Id = Shader.PropertyToID("_LandingSand"), WholeId = Shader.PropertyToID("_LandingWhole");
    static readonly Color32 Plain = new(128, 128, 128, 0);
    static bool Packs => SystemInfo.SupportsTextureFormat(TextureFormat.BC7);
    Task<byte[][]> drawing;
    Texture2DArray sand, kept;

    public void Set()
    {
        if (sand != null) return;
        bool packs = Packs;
        if (drawing == null)
        {
            Shader.SetGlobalTexture(Id, Bare(LandingSandPacked.Pictures));
            Shader.SetGlobalTexture(WholeId, Bare(LandingSandPacked.Kept));
            drawing = LowWork.Run(packs ? LandingSandPacked.Levels : (System.Func<byte[][]>)LandingSand.Levels);
        }
        if (!drawing.IsCompleted) return;
        var levels = drawing.Result;
        sand = Pictured("Landing sand", LandingSandPacked.Pictures, packs ? TextureFormat.BC7 : TextureFormat.RGBA32);
        kept = Pictured("Landing sand, whole", LandingSandPacked.Kept, TextureFormat.RGBA32);
        for (int level = 0; level < levels.Length; level++)
        {
            int each = packs ? LandingSandPacked.Bytes(level) : LandingSandPacked.Whole(level);
            for (int picture = 0; picture < LandingSandPacked.Pictures; picture++) sand.SetPixelData(levels[level], level, picture, picture * each);
            for (int picture = 0; picture < LandingSandPacked.Kept; picture++) kept.SetPixelData(levels[level], level, picture, LandingSandPacked.Pictures * each + picture * LandingSandPacked.Whole(level));
        }
        sand.Apply(false, true);
        kept.Apply(false, true);
        drawing = null;
        Shader.SetGlobalTexture(Id, sand);
        Shader.SetGlobalTexture(WholeId, kept);
    }

    static Texture2DArray Pictured(string name, int pictures, TextureFormat form) => new(LandingSand.Side, LandingSand.Side, pictures, form, LandingSand.Sizes, true)
    {
        name = name, wrapMode = TextureWrapMode.Repeat, filterMode = FilterMode.Trilinear, anisoLevel = 8, hideFlags = HideFlags.HideAndDontSave
    };

    static Texture2DArray Bare(int pictures)
    {
        var bare = new Texture2DArray(1, 1, pictures, TextureFormat.RGBA32, false, true) { name = "Landing sand, not drawn yet", hideFlags = HideFlags.HideAndDontSave };
        for (int picture = 0; picture < pictures; picture++) bare.SetPixels32(new[] { Plain }, picture);
        bare.Apply(false, true);
        return bare;
    }
}
