using System;
using System.Threading.Tasks;
using UnityEngine;

// The cut leaves' materials and their sheets of pictures in Unity (#1709, -cut-leaves): for each sheet one material for the pieces laid in the kit's meshes and one for the plants drawn many at a time from a buffer of their places (CUT_STOOD), made when first asked for; the sheets painted on workers as the game starts, and what was painted let go once it is on the card. Without the switch nobody asks, and there is none of it.
public static class CutLeavesDrawn
{
    public const string Look = "CutLeaves/Cut leaves", StoodWord = "CUT_STOOD";
    static readonly int SheetId = Shader.PropertyToID("_CutSheet"), AloneId = Shader.PropertyToID("_CutAloneFrom");
    static readonly Material[] laid = new Material[CutLeaves.Sheets], stood = new Material[CutLeaves.Sheets];
    static readonly Texture2D[] sheets = new Texture2D[CutLeaves.Sheets];
    static readonly Task<Color32[][]>[] painted = new Task<Color32[][]>[CutLeaves.Sheets];

    public static int SheetOf(string look) => Array.IndexOf(CityLooks.CutSheets, look);

    public static bool Is(string look) => SheetOf(look) >= 0;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Paints()
    {
        CutLeaves.On = CutLeaves.Chosen(CutLeaves.On, Settings.DetailAsked(CommandLine.Given).detail);
        if (!CutLeaves.On) return;
        for (int k = 0; k < CutLeaves.Sheets; k++) Painted(k);
    }

    static Task<Color32[][]> Painted(int which) => painted[which] ??= Task.Run(() =>
    {
        var into = Array.ConvertAll(SprayPaint.Sheet(which), from =>
        {
            var small = new Color32[from.Length];
            Parallel.For(0, SprayPaint.High, row =>
            {
                int wide = from.Length / SprayPaint.High;
                for (int i = row * wide; i < (row + 1) * wide; i++) small[i] = from[i].gamma;
                if (row == SprayPaint.High - 1)
                    for (int i = SprayPaint.High * wide; i < from.Length; i++) small[i] = from[i].gamma;
            });
            return small;
        });
        SprayPaint.LetGo(which);
        return into;
    });

    static Texture2D Sheet(int which)
    {
        if (sheets[which] != null) return sheets[which];
        var from = Painted(which).Result;
        var sheet = sheets[which] = new Texture2D(SprayPaint.Wide, SprayPaint.High, TextureFormat.RGBA32, SprayPaint.Mips, false) { name = "The cut leaves' sheet " + which, hideFlags = HideFlags.DontSave, wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Trilinear, anisoLevel = 4 };
        for (int m = 0; m < SprayPaint.Mips; m++) sheet.SetPixels32(from[m], m);
        sheet.Apply(false);
        sheet.Compress(true);
        sheet.Apply(false, true);
        painted[which] = null;
        return sheet;
    }

    static Material Made(Material[] kept, int which, string name, bool stands)
    {
        if (kept[which] != null) return kept[which];
        var from = Resources.Load<Material>(Look);
        if (from == null) return null;
        var m = new Material(from) { name = name + " " + which, hideFlags = HideFlags.DontSave };
        m.SetTexture(SheetId, Sheet(which));
        m.SetFloat(AloneId, CutLeaves.AloneOn(which));
        if (stands) m.EnableKeyword(StoodWord);
        return kept[which] = m;
    }

    public static Material Laid(string look) => Made(laid, SheetOf(look), "Cut leaves", false);

    public static Material Stood(int sheet) => Made(stood, sheet, "Cut leaves, standing", true);
}
