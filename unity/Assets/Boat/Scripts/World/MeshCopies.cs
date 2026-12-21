using System.Collections.Generic;
using UnityEngine;

// The main-memory copy a mesh the game makes keeps beside the one on the graphics card (experiment #1278, X50): once a
// thing is drawn and its colliders are made, the meshes nothing reads back let that copy go (Mesh.UploadMeshData), and
// a mesh a collider uses, a script writes again (Rewritten) or a caller keeps is left readable; a Letting lets go a few a
// frame, within its milliseconds and BytesAFrame sent to the graphics card (B529: a frame sending a city's whole
// level at once waited 75 ms on the card).
public static class MeshCopies
{
    static readonly HashSet<Mesh> rewritten = new();

    public static void Rewritten(Mesh mesh)
    {
        if (mesh != null) rewritten.Add(mesh);
    }

    public static bool LetGo(Mesh mesh)
    {
        if (mesh == null || !mesh.isReadable || rewritten.Contains(mesh)) return false;
        mesh.UploadMeshData(true);
        return true;
    }

    public static int LetGo(Transform under, ICollection<Mesh> kept = null)
    {
        var letting = new Letting(under, kept);
        letting.Step(double.MaxValue, long.MaxValue);
        return letting.Let;
    }

    public sealed class Letting
    {
        readonly List<Mesh> meshes = new();
        int next;

        public int Let { get; private set; }
        public bool Done => next >= meshes.Count;

        public Letting(Transform under, ICollection<Mesh> kept = null)
        {
            if (under == null) return;
            rewritten.RemoveWhere(m => m == null);
            var solid = new HashSet<Mesh>();
            foreach (var c in under.GetComponentsInChildren<MeshCollider>(true))
                if (c.sharedMesh != null) solid.Add(c.sharedMesh);
            var seen = new HashSet<Mesh>();
            foreach (var f in under.GetComponentsInChildren<MeshFilter>(true))
            {
                var m = f.sharedMesh;
                if (m == null || solid.Contains(m) || (kept != null && kept.Contains(m)) || !seen.Add(m)) continue;
                meshes.Add(m);
            }
        }

        public long Sent { get; private set; }
        public long MostInAFrame { get; private set; }

        public void Step(double ms, long bytes = BytesAFrame)
        {
            long from = GameClock.Ticks;
            double ticks = ms * GameClock.TicksASecond / 1000.0;
            long sent = 0;
            while (next < meshes.Count)
            {
                var mesh = meshes[next];
                long size = mesh != null && mesh.isReadable ? BytesOf(mesh) : 0;
                if (sent > 0 && sent + size > bytes) break;
                next++;
                if (LetGo(mesh))
                {
                    Let++;
                    sent += size;
                }
                if (GameClock.Ticks - from >= ticks) break;
            }
            Sent += sent;
            if (sent > MostInAFrame) MostInAFrame = sent;
        }
    }

    public const long BytesAFrame = 4L << 20;

    public static long BytesOf(Mesh mesh)
    {
        long bytes = 0;
        int corners = mesh.vertexCount;
        for (int s = 0; s < mesh.vertexBufferCount; s++) bytes += (long)mesh.GetVertexBufferStride(s) * corners;
        int index = mesh.indexFormat == UnityEngine.Rendering.IndexFormat.UInt32 ? 4 : 2;
        for (int k = 0; k < mesh.subMeshCount; k++) bytes += (long)mesh.GetIndexCount(k) * index;
        return bytes;
    }
}
