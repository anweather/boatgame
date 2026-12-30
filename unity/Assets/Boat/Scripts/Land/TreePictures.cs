using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// The pictures a far tree is drawn by (#1766, Boat/Tree Picture): a kind's own near shape drawn once by the card, from twelve sides at four heights of the eye, into three sheets, the first time one of it is far off, one kind a frame; until its picture is there the kind's old far shape stands in. -no-tree-pictures keeps the old far shapes.
public static class TreePictures
{
    public const string Look = "CutLeaves/Tree picture", OffFlag = "-no-tree-pictures";
    public const int Sides = 12, Heights = 4, Dots = 128, FewDots = 64, Samples = 4, Mips = 5, WaitingAtMost = 6;
    public const float Finer = 0f, Shaped = 1f, Margin = 1.04f, CrownShade = 0.36f, GroundShade = 0.5f, SmallTo = 6.5f;

    public static readonly bool Off = CommandLine.Has(OffFlag);

    public const string WholeFlag = "-tree-cards-whole";
    static readonly bool Whole = CommandLine.Has(WholeFlag);
    static readonly int WholeId = Shader.PropertyToID("_TreeWhole");

    static readonly int ColourId = Shader.PropertyToID("_TreeColour"), ShapeId = Shader.PropertyToID("_TreeShape"), OpenId = Shader.PropertyToID("_TreeOpen"), MiddleId = Shader.PropertyToID("_TreeMiddle"), SizeId = Shader.PropertyToID("_TreeSize"), ShapedId = Shader.PropertyToID("_TreeShaped"), TonesId = Shader.PropertyToID("_TreeTones"), OutlineId = Shader.PropertyToID("_TreeOutline"),
        ViewId = Shader.PropertyToID("_TakenView"), SheetId = Shader.PropertyToID("_CutSheet"), AloneId = Shader.PropertyToID("_CutAloneFrom");

    public sealed class One
    {
        public Sheeted colour, shape, open;
        public Vector4 middle, size;
        public Vector4[] outline;

        public bool Here => colour.Here && shape.Here && open.Here;

        public long Bytes => colour.Bytes + shape.Bytes + open.Bytes;
    }

    static readonly Dictionary<Mesh, One> taken = new();
    static readonly Kept kept = new();

    sealed class Kept
    {
        public Material material;
        public Mesh card;
        public int takenAt = -1;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Begins()
    {
        taken.Clear();
        kept.takenAt = -1;
        Shades(1f);
    }

    public static void Shades(float from, float? crown = null) => FarTreeShade.Set(Off ? 0f : crown ?? CrownShade, Off ? 0f : GroundShade, from);

    public static Material Drawn => kept.material != null ? kept.material : kept.material = Resources.Load<Material>(Look);

    public static Mesh Card
    {
        get
        {
            if (kept.card != null) return kept.card;
            var card = kept.card = new Mesh { name = "A far tree's card", hideFlags = HideFlags.DontSave };
            var corners = new Vector3[2 * TreeOutline.Levels];
            var tris = new List<int>();
            for (int k = 0; k < TreeOutline.Levels; k++)
            {
                (corners[2 * k], corners[2 * k + 1]) = (new Vector3(-1f, k, 0f), new Vector3(1f, k, 0f));
                if (k > 0) tris.AddRange(new[] { 2 * k - 2, 2 * k, 2 * k + 1, 2 * k - 2, 2 * k + 1, 2 * k - 1 });
            }
            card.SetVertices(corners);
            card.SetTriangles(tris, 0);
            return card;
        }
    }

    public static int Taken => taken.Count;

    public static long Bytes
    {
        get
        {
            long sum = 0;
            foreach (var one in taken.Values) sum += one.Bytes;
            return sum;
        }
    }

    public static One Of(Mesh near, Material leaves)
    {
        if (Off || near == null || Drawn == null) return null;
        if (taken.TryGetValue(near, out var known) && known.Here) return known;
        if (kept.takenAt == GameClock.Frame || Sheeted.Waiting > WaitingAtMost) return null;
        kept.takenAt = GameClock.Frame;
        return taken[near] = Take(near, leaves);
    }

    public static void Dress(MaterialPropertyBlock block, One one, float tones = 1f)
    {
        block.SetTexture(ColourId, one.colour.Now);
        block.SetTexture(ShapeId, one.shape.Now);
        block.SetTexture(OpenId, one.open.Now);
        block.SetVector(MiddleId, one.middle);
        block.SetVector(SizeId, one.size);
        block.SetVectorArray(OutlineId, one.outline);
        block.SetFloat(ShapedId, Shaped);
        block.SetFloat(TonesId, tones);
        block.SetFloat(WholeId, Whole ? 1f : 0f);
    }

    static Vector4[] Outlined(Vector3[] corners, float middle, float wide, float high)
    {
        var levels = Whole ? TreeOutline.Uncut : TreeOutline.Of(corners, middle, wide, high);
        var packed = new Vector4[levels.Length / 2];
        for (int k = 0; k < packed.Length; k++) packed[k] = new Vector4(levels[2 * k].x, levels[2 * k].y, levels[2 * k + 1].x, levels[2 * k + 1].y);
        return packed;
    }

    static RenderTexture Sheet(string name, int dots, bool colour, bool kept, bool one = false) => new(Sides * dots / (kept && !colour ? 2 : 1), Heights * dots / (kept && !colour ? 2 : 1), 0, one ? RenderTextureFormat.R8 : RenderTextureFormat.ARGB32, colour ? RenderTextureReadWrite.sRGB : RenderTextureReadWrite.Linear)
    {
        name = name, hideFlags = HideFlags.DontSave, antiAliasing = kept ? 1 : Samples, useMipMap = kept, autoGenerateMips = false, wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Trilinear,
    };

    static One Take(Mesh near, Material leaves)
    {
        var box = near.bounds;
        float wide = 0f;
        var corners = near.vertices;
        foreach (var v in corners) wide = Mathf.Max(wide, new Vector2(v.x, v.z).magnitude);
        wide *= Margin;
        float high = box.extents.y * Margin;
        int dots = box.size.y < SmallTo ? FewDots : Dots;
        var one = new One
        {
            colour = new Sheeted(Sheet(near.name + ", its picture", dots, true, true), true), shape = new Sheeted(Sheet(near.name + ", its picture's shape", dots, false, true), true), open = new Sheeted(Sheet(near.name + ", its picture's sky", dots, false, true, true), false),
            middle = new Vector4(0f, box.center.y, 0f, Finer), size = new Vector4(wide, high, Mathf.Sqrt(wide * wide + high * high), dots),
            outline = Outlined(corners, box.center.y, wide, high),
        };
        var colour = Sheet("A tree's picture, taken", dots, true, false);
        var shape = Sheet("A tree's shape, taken", dots, false, false);
        var open = Sheet("A tree's sky, taken", dots, false, false, true);
        var deep = new RenderTexture(Sides * dots, Heights * dots, 32, RenderTextureFormat.Depth) { antiAliasing = Samples, hideFlags = HideFlags.DontSave };
        colour.Create();
        shape.Create();
        open.Create();
        deep.Create();
        var cmd = new CommandBuffer { name = "A tree's picture" };
        cmd.SetRenderTarget(new RenderTargetIdentifier[] { colour, shape, open }, deep);
        cmd.ClearRenderTarget(true, true, Color.clear);
        int pass = Drawn.FindPass("Taken");
        var block = new MaterialPropertyBlock();
        block.SetVector(MiddleId, one.middle);
        block.SetVector(SizeId, one.size);
        if (leaves != null)
        {
            block.SetTexture(SheetId, leaves.GetTexture(SheetId));
            block.SetFloat(AloneId, leaves.GetFloat(AloneId));
        }
        for (int view = 0; view < Sides * Heights; view++)
            for (int part = 0; part < near.subMeshCount; part++)
            {
                if (near.GetIndexCount(part) == 0 || part == 1 && leaves == null) continue;
                block.SetVector(ViewId, new Vector4(view % Sides, view / Sides, part, 0f));
                cmd.DrawMesh(near, Matrix4x4.identity, Drawn, part, pass, block);
            }
        one.colour.From(cmd, colour);
        one.shape.From(cmd, shape);
        one.open.From(cmd, open);
        Graphics.ExecuteCommandBuffer(cmd);
        cmd.Release();
        one.colour.Pack();
        one.shape.Pack();
        one.open.Pack();
        foreach (var t in new[] { colour, shape, open, deep })
        {
            t.Release();
            if (Application.isPlaying) Object.Destroy(t);
            else Object.DestroyImmediate(t);
        }
        return one;
    }
}
