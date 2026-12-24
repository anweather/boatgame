using System;
using System.Threading.Tasks;
using UnityEngine;

// The cut leaves' materials and their sheets of pictures in Unity (#1709, -cut-leaves): for each sheet one material for the pieces laid in the kit's meshes and one for the plants drawn many at a time from a buffer of their places (CUT_STOOD) and one for the palms (CUT_PALM), made when first asked for; the sheets painted and packed on workers as the game starts (BlockPacked), and what was painted let go once it is on the card. Without the switch nobody asks, and there is none of it. A stand's leaves wait for their sheet, not the frame.
public static class CutLeavesDrawn
{
    public const string Look = "CutLeaves/Cut leaves", StoodWord = "CUT_STOOD", PalmWord = "CUT_PALM";
    static readonly int SheetId = Shader.PropertyToID("_CutSheet"), AloneId = Shader.PropertyToID("_CutAloneFrom");
    static readonly Material[] laid = new Material[CutLeaves.Sheets], stood = new Material[CutLeaves.Sheets], palms = new Material[CutLeaves.Sheets];
    static readonly Texture2D[] sheets = new Texture2D[CutLeaves.Sheets];
    static readonly Task<byte[]>[] painted = new Task<byte[]>[CutLeaves.Sheets];

    public static int SheetOf(string look) => Array.IndexOf(CityLooks.CutSheets, look);

    public static bool Is(string look) => SheetOf(look) >= 0;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Paints()
    {
        CutLeaves.On = CutLeaves.Chosen(CutLeaves.On, Settings.DetailAsked(CommandLine.Given).detail);
        if (!CutLeaves.On) return;
        for (int k = 0; k < CutLeaves.Sheets; k++) Painted(k);
    }

    static Task<byte[]> Painted(int which) => painted[which] ??= LowWork.Run(() =>
    {
        var into = BlockPacked.Packed(SprayPaint.Sheet(which), SprayPaint.Wide, SprayPaint.High);
        SprayPaint.LetGo(which);
        return into;
    });

    static Texture2D Sheet(int which)
    {
        if (sheets[which] != null) return sheets[which];
        var sheet = sheets[which] = new Texture2D(SprayPaint.Wide, SprayPaint.High, TextureFormat.DXT5, SprayPaint.Mips, false) { name = "The cut leaves' sheet " + which, hideFlags = HideFlags.DontSave, wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Trilinear, anisoLevel = 4 };
        sheet.LoadRawTextureData(Painted(which).Result);
        sheet.Apply(false, true);
        painted[which] = null;
        return sheet;
    }

    static Material Made(Material[] kept, int which, string name, string word)
    {
        if (kept[which] != null) return kept[which];
        var from = Resources.Load<Material>(Look);
        if (from == null) return null;
        var m = new Material(from) { name = name + " " + which, hideFlags = HideFlags.DontSave };
        m.SetTexture(SheetId, Sheet(which));
        m.SetFloat(AloneId, CutLeaves.AloneOn(which));
        if (word != null) m.EnableKeyword(word);
        return kept[which] = m;
    }

    public static Material Laid(string look) => Made(laid, SheetOf(look), "Cut leaves", null);

    public static Material Stood(int sheet) => stood[sheet] == null && !Painted(sheet).IsCompleted ? null : Made(stood, sheet, "Cut leaves, standing", StoodWord);

    public static Material Palms(int sheet) => palms[sheet] == null && !Painted(sheet).IsCompleted ? null : Made(palms, sheet, "Cut leaves, palms", PalmWord);
}
