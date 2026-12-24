using System.Collections.Generic;
using UnityEngine;

// The ship's patches as the cells of a texture round her (KitPatchCells), that the kit's shader reads her wet, burnt, burning and broken planks from (out of PatchesShown): which cells each patch owns, the nearest patch first and a sail's reaching farther, what each patch paints in them, the planks near a break splintered, and only what changed written.
public sealed class PatchCellsShown
{
    public const float CellSize = 0.25f;
    public const int SailReach = 3;
    public const float FlatWithin = 0.02f, AboveTheHold = 0.3f;
    public const byte There = 255, ThereAndOpens = 160, ThereAndBroken = 240, NearABreak = 248;
    public const int NearAlong = 5, NearAcross = 2;

    struct Change
    {
        public uint cell, value;
    }

    readonly Patches set;
    readonly int[] hull;
    readonly bool[] isHull, nearBreak;
    readonly PatchChanges looks;
    readonly List<int> looked = new();
    readonly RenderTexture tex;
    readonly Vector3 min, size;
    readonly Vector3Int n;
    bool[] opens;
    int[] ownedFrom, owned;
    uint[] shownAs;
    Change[] changes = new Change[0];
    ComputeBuffer changeBuffer;
    int breaksDrawn = -1, nearlyThrough;

    public int Breaks { get; private set; } = -1;
    public Vector3Int Count => n;
    public float SternZ => min.z;
    public float BowZ => min.z + size.z;

    public PatchCellsShown(Patches set, PatchChanges looks, int[] hull)
    {
        this.set = set;
        this.looks = looks;
        this.hull = hull;
        var lo = Vector3.one * float.MaxValue;
        var hi = Vector3.one * float.MinValue;
        for (int i = 0; i < set.Count; i++)
        {
            lo = Vector3.Min(lo, set.PlaceOf(i));
            hi = Vector3.Max(hi, set.PlaceOf(i));
        }
        min = lo - Vector3.one * (CellSize * 1.5f);
        n = new Vector3Int(Cells(hi.x - min.x), Cells(hi.y - min.y), Cells(hi.z - min.z));
        size = new Vector3(n.x, n.y, n.z) * CellSize;
        tex = KitPatchCells.Cells(n, "Ship patches");
        Own();
        isHull = new bool[set.Count];
        nearBreak = new bool[set.Count];
        foreach (int i in hull) isHull[i] = true;
    }

    static int Cells(float metres) => Mathf.CeilToInt(metres / CellSize) + 3;

    public void Release()
    {
        tex.Release();
        Object.Destroy(tex);
        changeBuffer?.Release();
    }

    public void Show(Transform ship)
    {
        var box = Matrix4x4.Scale(new Vector3(1f / size.x, 1f / size.y, 1f / size.z)) * Matrix4x4.Translate(-min) * ship.worldToLocalMatrix;
        KitPatches.Show(tex, box, GameClock.Time);
        KitPatches.Holes(n);
        LooksCompiled.Cut(nearlyThrough > 0);
    }

    public void Write(System.Action broken)
    {
        int count = 0;
        if (set.Breaks != breaksDrawn)
        {
            breaksDrawn = set.Breaks;
            if (NearBreaks()) broken();
            looks.MarkAll();
        }
        foreach (int i in looks.Take(looked))
        {
            var c32 = Of(i);
            uint v = (uint)(c32.r | (c32.g << 8) | (c32.b << 16) | (c32.a << 24));
            if (v == shownAs[i]) continue;
            nearlyThrough += (NearlyThrough(v) ? 1 : 0) - (NearlyThrough(shownAs[i]) ? 1 : 0);
            shownAs[i] = v;
            int cells = ownedFrom[i + 1] - ownedFrom[i];
            if (count + cells > changes.Length) System.Array.Resize(ref changes, Mathf.Max(1024, (count + cells) * 2));
            for (int k = ownedFrom[i]; k < ownedFrom[i + 1]; k++) changes[count++] = new Change { cell = (uint)owned[k], value = v };
        }
        if (count == 0) return;
        if (changeBuffer == null || changeBuffer.count < count)
        {
            changeBuffer?.Release();
            changeBuffer = new ComputeBuffer(Mathf.Max(count, changes.Length), 8);
        }
        changeBuffer.SetData(changes, 0, 0, count);
        KitPatchCells.Scatter(tex, n, changeBuffer, count);
    }

    public const int CutFrom = 220;

    static bool NearlyThrough(uint shown) => (shown >> 8 & 255) >= CutFrom;

    public bool OpensOnto(int i) => opens != null && opens[i];

    void Openings()
    {
        opens = new bool[set.Count];
        foreach (var skin in set.Skins)
        {
            var part = BoatPatches.RoleOf(skin).part;
            bool open = part == BoatPatches.Part.Sail;
            if (part == BoatPatches.Part.Other && skin.Count > 0)
            {
                float low = float.MaxValue, high = float.MinValue;
                for (int i = skin.first; i < skin.first + skin.Count; i++)
                {
                    float y = set.PlaceOf(i).y;
                    low = Mathf.Min(low, y);
                    high = Mathf.Max(high, y);
                }
                open = high - low < FlatWithin && low > ShipPlan.LowerDeck + AboveTheHold;
            }
            for (int i = skin.first; i < skin.first + skin.Count; i++) opens[i] = open;
        }
    }

    void Own()
    {
        Openings();
        var owner = new int[n.x * n.y * n.z];
        for (int c = 0; c < owner.Length; c++) owner[c] = -1;
        var lists = new List<int>[set.Count];
        for (int i = 0; i < set.Count; i++) lists[i] = new List<int>();
        for (int i = 0; i < set.Count; i++) Claim(owner, lists[i], i, Cell(set.PlaceOf(i)));
        for (int i = 0; i < set.Count; i++) ClaimRound(owner, lists[i], i);
        ownedFrom = new int[set.Count + 1];
        int total = 0;
        for (int i = 0; i < set.Count; i++)
        {
            ownedFrom[i] = total;
            total += lists[i].Count;
        }
        ownedFrom[set.Count] = total;
        owned = new int[total];
        for (int i = 0; i < set.Count; i++) lists[i].CopyTo(owned, ownedFrom[i]);
        shownAs = new uint[set.Count];
    }

    void ClaimRound(int[] owner, List<int> mine, int i)
    {
        var g = Cell(set.PlaceOf(i));
        int r = BoatPatches.RoleOf(set.SkinOf(i)).part == BoatPatches.Part.Sail ? SailReach : 1;
        for (int dz = -r; dz <= r; dz++)
            for (int dy = -r; dy <= r; dy++)
                for (int dx = -r; dx <= r; dx++) Claim(owner, mine, i, new Vector3Int(g.x + dx, g.y + dy, g.z + dz));
    }

    void Claim(int[] owner, List<int> mine, int i, Vector3Int at)
    {
        if (at.x < 0 || at.y < 0 || at.z < 0 || at.x >= n.x || at.y >= n.y || at.z >= n.z) return;
        int c = (at.z * n.y + at.y) * n.x + at.x;
        if (owner[c] >= 0) return;
        owner[c] = i;
        mine.Add(c);
    }

    Vector3Int Cell(Vector3 local) => new(Mathf.FloorToInt((local.x - min.x) / CellSize), Mathf.FloorToInt((local.y - min.y) / CellSize), Mathf.FloorToInt((local.z - min.z) / CellSize));

    Color32 Of(int i)
    {
        byte wet = set.WetnessOf(i) switch { Wetness.Soaked => 255, Wetness.Damp => 128, _ => 0 };
        byte burnt = (byte)(set.Open(i) ? 255 : set.Caught(i) ? 128 + Mathf.RoundToInt(set.BurntShare(i) * 110f) : set.Scorched(i) ? 110 : set.Glows(i) ? 60 : 0);
        byte burning = (byte)(set.Burning(i) ? 255 : set.Glows(i) ? 90 : 0);
        return new Color32(wet, burnt, burning, MarkOf(OpensOnto(i) || set.Broken(i) && RowGone(i), isHull[i] && set.Broken(i), nearBreak[i], set.Caught(i) || set.Scorched(i) || set.Glows(i)));
    }

    public static byte MarkOf(bool opens, bool brokenHull, bool nearABreak, bool fireMarked) => opens ? ThereAndOpens : brokenHull ? ThereAndBroken : nearABreak && !fireMarked ? NearABreak : There;

    bool NearBreaks()
    {
        int breaks = 0;
        foreach (int i in hull) if (set.Broken(i)) breaks++;
        if (breaks == Breaks) return false;
        Breaks = breaks;
        System.Array.Clear(nearBreak, 0, nearBreak.Length);
        foreach (int i in hull)
        {
            if (!set.Broken(i)) continue;
            var skin = set.SkinOf(i);
            var (col, row) = set.SpotOf(i);
            for (int dr = -NearAcross; dr <= NearAcross; dr++)
                for (int dc = -NearAlong; dc <= NearAlong; dc++)
                {
                    int j = skin.At(col + dc, row + dr);
                    if (j >= 0) nearBreak[j] = true;
                }
        }
        return true;
    }

    bool RowGone(int i)
    {
        var skin = set.SkinOf(i);
        int row = set.SpotOf(i).row;
        for (int c = 0; c < skin.cols; c++)
        {
            int j = skin.At(c, row);
            if (j >= 0 && !set.Broken(j)) return false;
        }
        return true;
    }
}
