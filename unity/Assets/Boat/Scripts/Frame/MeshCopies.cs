using System.Collections.Generic;
using UnityEngine;

// The main-memory copy a mesh the game makes keeps beside the one on the graphics card (experiment #1278, X50): once a
// thing is drawn and its colliders are made, the meshes nothing reads back let that copy go (Mesh.UploadMeshData), and
// a mesh a collider uses, a script writes again (Rewritten) or a caller keeps is left readable.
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
        letting.Step(double.MaxValue);
        return letting.Let;
    }

    public sealed class Letting
    {
        readonly List<Mesh> meshes = new();
        int next;

        public int Let { get; private set; }
        public bool Done => next >= meshes.Count;

        public Letting(Transform under, ICollection<Mesh> kept = null, IEnumerable<Mesh> apart = null)
        {
            if (under == null) return;
            rewritten.RemoveWhere(m => m == null);
            var solid = new HashSet<Mesh>();
            foreach (var c in under.GetComponentsInChildren<MeshCollider>(true))
                if (c.sharedMesh != null) solid.Add(c.sharedMesh);
            var seen = new HashSet<Mesh>();
            void Take(Mesh m)
            {
                if (m != null && !solid.Contains(m) && (kept == null || !kept.Contains(m)) && seen.Add(m)) meshes.Add(m);
            }
            foreach (var f in under.GetComponentsInChildren<MeshFilter>(true)) Take(f.sharedMesh);
            foreach (var m in apart ?? System.Array.Empty<Mesh>()) Take(m);
        }

        public void Step(double ms)
        {
            long from = GameClock.Ticks;
            double ticks = ms * GameClock.TicksASecond / 1000.0;
            while (next < meshes.Count)
            {
                if (LetGo(meshes[next++])) Let++;
                if (GameClock.Ticks - from >= ticks) break;
            }
        }
    }
}
