using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

// The other islands' leaf sheets in Unity (#1709, -cut-leaves): a sheet is painted and packed on a worker when an island that uses it is first drawn, is handed to the graphics card in one copy when it is ready, and is let go when a nearer island wants its place (LeafSheetsHeld: two at most). Until then, and at the menu's low detail, there is no material and the island's plants are drawn by their plain shapes. Without the switch nobody asks, and there is none of it.
public static class IslandLeavesDrawn
{
    static readonly int SheetId = Shader.PropertyToID("_CutSheet"), AloneId = Shader.PropertyToID("_CutAloneFrom");
    static readonly LeafSheetsHeld held = new();
    static readonly Dictionary<LeafSheet, Task<byte[]>> painting = new();
    static readonly Dictionary<LeafSheet, Material> ready = new();
    static readonly List<(Material material, int frame)> past = new();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Begins()
    {
        painting.Clear();
        ready.Clear();
        past.Clear();
    }

    public static Material For(LeafSheet sheet, float metres)
    {
        if (!CutLeaves.On || Settings.Detail == 0 || !held.Wants(sheet, metres, GameClock.Now, out var gone)) return null;
        if (gone is { } farther) LetGo(farther);
        if (past.Count > 0) Destroyed();
        if (ready.TryGetValue(sheet, out var known) && known != null) return known;
        if (!painting.TryGetValue(sheet, out var painted)) painting[sheet] = painted = LowWork.Run(() => BlockPacked.Packed(IslandSprayPaint.Sheet(sheet), IslandSprayPaint.Wide, IslandSprayPaint.High));
        if (!painted.IsCompleted) return null;
        painting.Remove(sheet);
        return ready[sheet] = Made(sheet, painted.Result);
    }

    static Material Made(LeafSheet sheet, byte[] packed)
    {
        var from = Resources.Load<Material>(CutLeavesDrawn.Look);
        if (from == null) return null;
        var picture = new Texture2D(IslandSprayPaint.Wide, IslandSprayPaint.High, TextureFormat.DXT5, IslandSprayPaint.Mips, false) { name = "Leaves, " + sheet, hideFlags = HideFlags.DontSave, wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Trilinear, anisoLevel = 4 };
        picture.LoadRawTextureData(packed);
        picture.Apply(false, true);
        var m = new Material(from) { name = "Leaves, " + sheet, hideFlags = HideFlags.DontSave };
        m.SetTexture(SheetId, picture);
        m.SetFloat(AloneId, IslandLeaves.AloneFrom);
        m.EnableKeyword(CutLeavesDrawn.StoodWord);
        return m;
    }

    static void LetGo(LeafSheet sheet)
    {
        painting.Remove(sheet);
        if (ready.Remove(sheet, out var m) && m != null) past.Add((m, GameClock.Frame));
    }

    static void Destroyed() => past.RemoveAll(p =>
    {
        if (GameClock.Frame <= p.frame + 1) return false;
        Object.Destroy(p.material.GetTexture(SheetId));
        Object.Destroy(p.material);
        return true;
    });
}
