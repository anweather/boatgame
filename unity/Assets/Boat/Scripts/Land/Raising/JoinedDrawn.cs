using System.Collections.Generic;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine;
using UnityEngine.Rendering;

// Many still pieces of one material drawn as a mesh a wide square (#1647, JoinedPieces): their corners handed over once, their triangles written again only in the squares where a piece came, went or was hidden, straight into the card's list where it takes that (TrisOnTheCard), so that no second copy stays in main memory. They throw no shade: what of them can, throws it by a shape of its own (LandShownStep). A wide square's corners go over HandedOver.SliceBytes at a time (Raise): none yet is one not whole.
public interface IJoinedDrawn
{
    void Show(int piece, bool shown);
    void Hand();
}

public sealed class JoinedDrawn<T> : IJoinedDrawn where T : struct
{
    const MeshUpdateFlags Quick = MeshUpdateFlags.DontValidateIndices | MeshUpdateFlags.DontNotifyMeshUsers | MeshUpdateFlags.DontRecalculateBounds;

    readonly JoinedPieces pieces;
    readonly VertexAttributeDescriptor[] layout;
    readonly List<T[]> corners = new();
    readonly List<Mesh> meshes = new();
    readonly List<MeshRenderer> drawn = new();
    readonly List<int> room = new();
    bool onTheCard;
    static int[] scratch = System.Array.Empty<int>();

    public JoinedDrawn(float square, VertexAttributeDescriptor[] layout)
    {
        pieces = new JoinedPieces(square);
        this.layout = layout;
    }

    public IReadOnlyList<MeshRenderer> Drawn => drawn;

    public int Add(Vector3 lo, Vector3 hi, T[] own, int[] tris)
    {
        corners.Add(own);
        return pieces.Add(lo, hi, own.Length, tris);
    }

    public IEnumerable<MeshRenderer> Raise(Transform under, string name, Material look)
    {
        onTheCard = TrisOnTheCard.Works;
        foreach (var group in pieces.Groups)
        {
            var mesh = new Mesh { name = name, hideFlags = HideFlags.DontSave };
            mesh.MarkDynamic();
            meshes.Add(mesh);
            room.Add(0);
            mesh.SetVertexBufferParams(group.Corners, layout);
            long handed = 0;
            foreach (int k in group.Pieces)
            {
                if (handed > 0 && handed + corners[k].Length * (long)UnsafeUtility.SizeOf<T>() > HandedOver.SliceBytes)
                {
                    yield return null;
                    handed = 0;
                }
                handed += corners[k].Length * (long)UnsafeUtility.SizeOf<T>();
                mesh.SetVertexBufferData(corners[k], 0, pieces.FirstOf(k), corners[k].Length, 0, Quick);
                corners[k] = null;
            }
            if (onTheCard) TrisOnTheCard.Roomed(mesh, group.Most);
            else MeshCopies.Rewritten(mesh);
            var part = RaisedIsland.Part(under, name, mesh, look);
            part.shadowCastingMode = ShadowCastingMode.Off;
            part.enabled = false;
            drawn.Add(part);
            group.stale = true;
            yield return part;
        }
    }

    public void Show(int piece, bool shown) => pieces.Show(piece, shown);

    public void Keep(int piece, uint[] only, int triangles) => pieces.Keep(piece, only, triangles);

    public void Hand()
    {
        for (int g = 0; g < meshes.Count; g++)
        {
            var group = pieces.Groups[g];
            if (!group.stale) continue;
            if (scratch.Length < group.Wanted) scratch = new int[Mathf.NextPowerOfTwo(group.Wanted)];
            int count = pieces.Write(group, scratch);
            drawn[g].enabled = count > 0;
            if (count == 0) continue;
            var bounds = new Bounds();
            bounds.SetMinMax(group.lo, group.hi);
            if (onTheCard)
            {
                TrisOnTheCard.Write(meshes[g], scratch, count, group.Corners, bounds);
                continue;
            }
            if (room[g] < count)
            {
                meshes[g].SetIndexBufferParams(room[g] = count + count / 4, IndexFormat.UInt32);
                meshes[g].subMeshCount = 1;
            }
            meshes[g].SetIndexBufferData(scratch, 0, 0, count, Quick);
            meshes[g].SetSubMesh(0, new SubMeshDescriptor(0, count, MeshTopology.Triangles) { bounds = bounds, vertexCount = group.Corners }, Quick);
            meshes[g].bounds = bounds;
        }
    }

    public void Drop()
    {
        foreach (var mesh in meshes) RaisedIsland.Destroy(mesh);
        meshes.Clear();
        drawn.Clear();
        room.Clear();
    }
}
