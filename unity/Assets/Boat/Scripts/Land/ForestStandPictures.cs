using System.Collections.Generic;
using UnityEngine;

// The forest's far trees as pictures of its near ones (#1766, TreePictures), as an ordinary island's are: each standing kind that has a leafed shape changes tree by tree at a line of its own (TreeLevels.OwnLine), by its height and never past where the forest's trees were whole before; the picture is kept once it is taken, though the leaves' sheet be let go. Low growth, a fallen tree and low detail keep the plain shapes.
public sealed partial class ForestStand
{
    static readonly int LineId = Shader.PropertyToID("_StandInLine");

    readonly TreePictures.One[] pictures = new TreePictures.One[Kinds];
    readonly float[] lines = new float[Kinds];
    (float smallest, float tallest)[] sizes;
    int[] spans = new int[0];

    static bool Pictured(int k) => !ForestTrees.Low((ForestTrees.Kind)k) && (ForestTrees.Kind)k != ForestTrees.Kind.Windfall;

    void Picture(Camera cam, bool less)
    {
        sizes ??= Sizes();
        float zoom = Mathf.Tan(30f * Mathf.Deg2Rad) / Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad);
        for (int k = 0; k < Kinds; k++)
        {
            if (!Pictured(k)) continue;
            var had = pictures[k];
            if (less) pictures[k] = null;
            else if (leaves != null) pictures[k] = TreePictures.Of(meshes.leafed[k], leaves) ?? had;
            float line = Mathf.Min(TreeLevels.OwnFar(meshes.whole[k].bounds.max.y), Whole / (1f + TreeLevels.OwnSpread)) * zoom;
            if (pictures[k] != had || line != lines[k]) stale = true;
            lines[k] = line;
        }
    }

    (float, float)[] Sizes()
    {
        var all = new (float smallest, float tallest)[Kinds];
        for (int k = 0; k < Kinds; k++)
        {
            all[k] = (float.MaxValue, 0f);
            foreach (var p in patches)
                foreach (var m in p.kinds[k])
                {
                    float tall = m.GetColumn(1).magnitude;
                    all[k] = (Mathf.Min(all[k].smallest, tall), Mathf.Max(all[k].tallest, tall));
                }
        }
        return all;
    }

    (bool near, bool far) Spans(int i, int k)
    {
        float away = looked.Away[i];
        return (away < TreeLevels.OwnMost(lines[k], sizes[k].tallest), away > TreeLevels.OwnLeast(lines[k], sizes[k].smallest) - patches[i].bounds.size.magnitude);
    }

    void Span()
    {
        if (spans.Length != patches.Count) spans = new int[patches.Count];
        for (int i = 0; i < patches.Count; i++)
        {
            int now = 0;
            for (int k = 0; k < Kinds; k++)
            {
                if (pictures[k] == null) continue;
                var (near, far) = Spans(i, k);
                now |= ((near ? 1 : 0) | (far ? 2 : 0)) << (2 * k);
            }
            stale |= now != spans[i] && seen[i];
            spans[i] = now;
        }
    }

    bool GatherPictured(int i, int k, List<Matrix4x4> places)
    {
        if (pictures[k] == null) return false;
        if ((spans[i] >> (2 * k) & 1) != 0) near[k].AddRange(places);
        if ((spans[i] >> (2 * k) & 2) != 0) far[k].AddRange(places);
        return true;
    }

    bool DrawnPictured(int slot, RenderParams rp, int count)
    {
        int k = slot % Kinds;
        var picture = pictures[k];
        rp.matProps.SetVector(LineId, picture == null ? Vector4.zero : TreeLevels.OwnLine(lines[k], slot < Kinds));
        if (picture == null || slot < Kinds) return false;
        TreePictures.Dress(rp.matProps, picture);
        rp.material = TreePictures.Drawn;
        CutLeavesStood.Part("far trees", rp, TreePictures.Card, 0, count);
        return true;
    }
}
