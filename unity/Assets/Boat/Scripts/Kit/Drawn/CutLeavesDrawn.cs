using System.Threading.Tasks;
using UnityEngine;

// The cut leaves' material and their sheet of pictures in Unity (#1709, -cut-leaves): one material for the pieces laid in the kit's meshes and one for the plants drawn many at a time from a buffer of their places (CUT_STOOD), both made when first asked for, the sheet painted on a worker as the game starts. Without the switch nobody asks, and there is neither.
public static class CutLeavesDrawn
{
    public const string Look = "CutLeaves/Cut leaves", StoodWord = "CUT_STOOD";
    static readonly int SheetId = Shader.PropertyToID("_CutSheet");
    static Material laid, stood;
    static Texture2D sheet;

    public static bool Is(string look) => look == CityLooks.CutSpray;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Paints()
    {
        if (CutLeaves.On) Task.Run(() => SprayPaint.Sheet);
    }

    static Texture2D Sheet
    {
        get
        {
            if (sheet != null) return sheet;
            sheet = new Texture2D(SprayPaint.Wide, SprayPaint.High, TextureFormat.RGBA32, SprayPaint.Mips, false) { name = "The cut leaves' sheet", hideFlags = HideFlags.DontSave, wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Trilinear, anisoLevel = 4 };
            for (int m = 0; m < SprayPaint.Mips; m++)
            {
                var from = SprayPaint.Sheet[m];
                var into = new Color32[from.Length];
                Parallel.For(0, from.Length, i => into[i] = from[i].gamma);
                sheet.SetPixels32(into, m);
            }
            sheet.Apply(false);
            sheet.Compress(true);
            return sheet;
        }
    }

    static Material Made(string name, bool stands)
    {
        var from = Resources.Load<Material>(Look);
        if (from == null) return null;
        var m = new Material(from) { name = name, hideFlags = HideFlags.DontSave };
        m.SetTexture(SheetId, Sheet);
        if (stands) m.EnableKeyword(StoodWord);
        return m;
    }

    public static Material Laid => laid != null ? laid : laid = Made("Cut leaves", false);

    public static Material Stood => stood != null ? stood : stood = Made("Cut leaves, standing", true);
}
