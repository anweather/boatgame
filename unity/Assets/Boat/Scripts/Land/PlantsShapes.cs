using System.Collections.Generic;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Rendering;

// The plants' shapes in one mesh, so that one call can draw many of them (PlantsTogetherShown): each is put after the last as it is first asked for, its corners as its own mesh holds them.
public static class PlantsShapes
{
    public struct Lies
    {
        public int start, indices, corner;
    }

    sealed class Kept
    {
        public Mesh mesh;
        public byte[] corners = new byte[0];
        public ushort[] order = new ushort[0];
        public int stride, cornerCount, orderCount;
        public VertexAttributeDescriptor[] layout;
        public bool changed;
    }

    static readonly Kept kept = new();
    static readonly Dictionary<Mesh, Lies[]> lies = new();

    const int LeastCorners = 32768;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Begins()
    {
        lies.Clear();
        (kept.mesh, kept.layout, kept.cornerCount, kept.orderCount) = (null, null, 0, 0);
    }

    public static Lies[] Of(Mesh mesh)
    {
        if (lies.TryGetValue(mesh, out var known)) return known;
        return lies[mesh] = Fits(mesh) ? Put(mesh) : null;
    }

    static bool Fits(Mesh mesh)
    {
        if (!mesh.isReadable || mesh.vertexBufferCount != 1 || mesh.indexFormat != IndexFormat.UInt16) return false;
        var layout = mesh.GetVertexAttributes();
        if (kept.layout == null)
        {
            kept.layout = layout;
            kept.stride = mesh.GetVertexBufferStride(0);
            return true;
        }
        if (layout.Length != kept.layout.Length) return false;
        for (int k = 0; k < layout.Length; k++)
            if (!layout[k].Equals(kept.layout[k])) return false;
        return true;
    }

    static Lies[] Put(Mesh mesh)
    {
        using var data = Mesh.AcquireReadOnlyMeshData(mesh);
        var corners = data[0].GetVertexData<byte>(0);
        var order = data[0].GetIndexData<ushort>();
        Grow(ref kept.corners, kept.cornerCount * kept.stride + corners.Length, LeastCorners * kept.stride);
        Grow(ref kept.order, kept.orderCount + order.Length, LeastCorners * 2);
        NativeArray<byte>.Copy(corners, 0, kept.corners, kept.cornerCount * kept.stride, corners.Length);
        NativeArray<ushort>.Copy(order, 0, kept.order, kept.orderCount, order.Length);
        var parts = new Lies[mesh.subMeshCount];
        for (int part = 0; part < parts.Length; part++)
        {
            var sub = mesh.GetSubMesh(part);
            parts[part] = new Lies { start = kept.orderCount + sub.indexStart, indices = sub.indexCount, corner = kept.cornerCount + sub.baseVertex };
        }
        kept.cornerCount += mesh.vertexCount;
        kept.orderCount += order.Length;
        kept.changed = true;
        return parts;
    }

    static void Grow<T>(ref T[] array, int wanted, int least)
    {
        if (array.Length < wanted) System.Array.Resize(ref array, Mathf.Max(least, array.Length * 2, wanted));
    }

    public static Mesh Mesh
    {
        get
        {
            if (kept.mesh == null)
            {
                kept.mesh = new Mesh { name = "The plants' shapes together", hideFlags = HideFlags.DontSave };
                kept.changed = true;
            }
            if (!kept.changed) return kept.mesh;
            kept.changed = false;
            using var cost = Cost.Of("PlantsShapes.Made");
            var mesh = kept.mesh;
            const MeshUpdateFlags quiet = MeshUpdateFlags.DontRecalculateBounds | MeshUpdateFlags.DontValidateIndices | MeshUpdateFlags.DontNotifyMeshUsers;
            int corners = kept.corners.Length / kept.stride;
            if (mesh.vertexCount != corners) mesh.SetVertexBufferParams(corners, kept.layout);
            if (mesh.subMeshCount == 0 || mesh.GetIndexCount(0) != kept.order.Length) mesh.SetIndexBufferParams(kept.order.Length, IndexFormat.UInt16);
            mesh.SetVertexBufferData(kept.corners, 0, 0, kept.cornerCount * kept.stride, 0, quiet);
            mesh.SetIndexBufferData(kept.order, 0, 0, kept.orderCount, quiet);
            mesh.subMeshCount = 1;
            mesh.SetSubMesh(0, new SubMeshDescriptor(0, kept.order.Length), quiet);
            mesh.bounds = new Bounds(Vector3.zero, Vector3.one * 100f);
            return mesh;
        }
    }
}
