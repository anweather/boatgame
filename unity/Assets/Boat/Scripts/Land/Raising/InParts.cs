using System.Collections;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine;
using UnityEngine.Rendering;

// An island's big maps and meshes handed to the card a slice at a time (#1647, HandedOver): each yields when its frame's turn is spent, and goes on in the next.
public static class InParts
{
    public const double PartMs = 1.0;
    public const MeshUpdateFlags Quick = MeshUpdateFlags.DontValidateIndices | MeshUpdateFlags.DontNotifyMeshUsers | MeshUpdateFlags.DontRecalculateBounds;

    public static FrameTurn Turn() => new(PartMs, () => GameClock.WorkerSeconds);

    public static IEnumerable Filled<T>(Texture2D map, T[] cells, FrameTurn turn) where T : struct
    {
        foreach (var _ in Copied(map.GetRawTextureData<T>(), cells, turn)) yield return null;
        if (turn.Spent)
        {
            yield return null;
            turn.Again();
        }
        map.Apply(false, true);
    }

    public static IEnumerable Copied<T>(NativeArray<T> into, T[] cells, FrameTurn turn) where T : struct
    {
        foreach (var (from, count) in HandedOver.Slices(Mathf.Min(cells.Length, into.Length), UnsafeUtility.SizeOf<T>()))
        {
            if (turn.Spent)
            {
                yield return null;
                turn.Again();
            }
            NativeArray<T>.Copy(cells, from, into, from, count);
        }
    }

    public static IEnumerable Cornered<T>(Mesh mesh, VertexAttributeDescriptor[] layout, T[] corners, FrameTurn turn) where T : struct
    {
        mesh.SetVertexBufferParams(corners.Length, layout);
        foreach (var (from, count) in HandedOver.Slices(corners.Length, UnsafeUtility.SizeOf<T>()))
        {
            if (turn.Spent)
            {
                yield return null;
                turn.Again();
            }
            mesh.SetVertexBufferData(corners, from, from, count, 0, Quick);
        }
    }

    public static IEnumerable Indexed(Mesh mesh, int[] tris, Bounds bounds, FrameTurn turn)
    {
        mesh.SetIndexBufferParams(tris.Length, IndexFormat.UInt32);
        foreach (var (from, count) in HandedOver.Slices(tris.Length, sizeof(int)))
        {
            if (turn.Spent)
            {
                yield return null;
                turn.Again();
            }
            mesh.SetIndexBufferData(tris, from, from, count, Quick);
        }
        mesh.subMeshCount = 1;
        mesh.SetSubMesh(0, new SubMeshDescriptor(0, tris.Length, MeshTopology.Triangles) { bounds = bounds, vertexCount = mesh.vertexCount }, Quick);
        mesh.bounds = bounds;
    }
}
