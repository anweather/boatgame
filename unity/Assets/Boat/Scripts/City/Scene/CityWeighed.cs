using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Profiling;

// A city's meshes weighed and let go (C68, the study's C65.2 and C65.3): Of counts the meshes under a laid city (the streets, buildings, furniture, doors and furnished rooms; its people's are drawn instanced and are its CityPeople's own), their vertices, triangles and bytes on the graphics card (each vertex stream's stride times its vertices, and the indices) and in memory (as much again for a mesh kept readable, as the drawer keeps them); Memory says the game's whole memory as Unity counts it (the managed heap beside it; the graphics driver's share only in a development build); Heap the managed heap in use and what is live after a whole collection, and how long that took (a measure's: it collects); LetGo destroys every mesh the city made under it (never the engine's own primitives, which its posts, slabs and signs' boards share), so letting the city's objects go gives their memory back; Levels counts its buildings' tiles by level (F47: whole, plain, block), each level's draws (a mesh's parts), triangles and vertex bytes.
public static class CityWeighed
{
    public struct Weight
    {
        public int meshes, readable;
        public long vertices, triangles, card, memory;

        public override string ToString() => string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0:N0} meshes ({1:N0} kept readable), {2:N0} vertices, {3:N0} triangles, {4:0.0} MB on the graphics card, {5:0.0} MB in memory", meshes, readable, vertices, triangles, card / 1048576.0, memory / 1048576.0);
    }

    static HashSet<Mesh> primitives;

    static HashSet<Mesh> Primitives()
    {
        if (primitives != null) return primitives;
        primitives = new HashSet<Mesh>();
        foreach (PrimitiveType t in System.Enum.GetValues(typeof(PrimitiveType)))
        {
            var go = GameObject.CreatePrimitive(t);
            var f = go.GetComponent<MeshFilter>();
            if (f != null && f.sharedMesh != null) primitives.Add(f.sharedMesh);
            Object.DestroyImmediate(go);
        }
        return primitives;
    }

    public static HashSet<Mesh> Made(Transform under)
    {
        var kept = Primitives();
        var made = new HashSet<Mesh>();
        foreach (var f in under.GetComponentsInChildren<MeshFilter>(true))
            if (f.sharedMesh != null && !kept.Contains(f.sharedMesh)) made.Add(f.sharedMesh);
        foreach (var c in under.GetComponentsInChildren<MeshCollider>(true))
            if (c.sharedMesh != null && !kept.Contains(c.sharedMesh)) made.Add(c.sharedMesh);
        return made;
    }

    public static Weight Of(Transform under)
    {
        var w = new Weight();
        foreach (var m in Made(under))
        {
            w.meshes++;
            long bytes = 0;
            bytes += VertexBytes(m);
            long indices = Indices(m);
            bytes += indices * (m.indexFormat == UnityEngine.Rendering.IndexFormat.UInt32 ? 4 : 2);
            w.vertices += m.vertexCount;
            w.triangles += indices / 3;
            w.card += bytes;
            if (m.isReadable)
            {
                w.readable++;
                w.memory += bytes;
            }
        }
        return w;
    }

    public static string Levels(Transform under)
    {
        var names = new[] { CityHouses.WholeLevel, CityHouses.PlainLevel, CityHouses.BlockLevel };
        var draws = new int[names.Length];
        var triangles = new long[names.Length];
        var bytes = new long[names.Length];
        int tiles = 0;
        foreach (var g in under.GetComponentsInChildren<LODGroup>(true))
        {
            bool tile = false;
            foreach (var r in g.GetComponentsInChildren<MeshRenderer>(true))
            {
                int level = -1;
                for (var t = r.transform; t != null && t != g.transform && level < 0; t = t.parent) level = System.Array.IndexOf(names, t.name);
                var f = r.GetComponent<MeshFilter>();
                if (level < 0 || f == null || f.sharedMesh == null) continue;
                tile = true;
                var m = f.sharedMesh;
                draws[level] += m.subMeshCount;
                triangles[level] += Indices(m) / 3;
                bytes[level] += VertexBytes(m);
            }
            if (tile) tiles++;
        }
        var said = new System.Text.StringBuilder().Append(tiles).Append(" tiles");
        for (int i = 0; i < names.Length; i++) said.AppendFormat(System.Globalization.CultureInfo.InvariantCulture, "; {0} {1:N0} draws, {2:N0} triangles, {3:0.00} MB", names[i].ToLowerInvariant(), draws[i], triangles[i], bytes[i] / 1048576.0);
        return said.ToString();
    }

    static long Indices(Mesh m)
    {
        long last = 0;
        for (int sub = 0; sub < m.subMeshCount; sub++) last = System.Math.Max(last, m.GetIndexStart(sub) + (long)m.GetIndexCount(sub));
        return last;
    }

    static readonly List<UnityEngine.Rendering.VertexAttributeDescriptor> attributes = new();

    public static long VertexBytes(Mesh m)
    {
        m.GetVertexAttributes(attributes);
        long stride = 0;
        foreach (var a in attributes) stride += (long)FormatBytes(a.format) * a.dimension;
        return stride * m.vertexCount;
    }

    static int FormatBytes(UnityEngine.Rendering.VertexAttributeFormat format) => format switch
    {
        UnityEngine.Rendering.VertexAttributeFormat.Float32 or UnityEngine.Rendering.VertexAttributeFormat.UInt32 or UnityEngine.Rendering.VertexAttributeFormat.SInt32 => 4,
        UnityEngine.Rendering.VertexAttributeFormat.UNorm8 or UnityEngine.Rendering.VertexAttributeFormat.SNorm8 or UnityEngine.Rendering.VertexAttributeFormat.UInt8 or UnityEngine.Rendering.VertexAttributeFormat.SInt8 => 1,
        _ => 2,
    };

    public static int LetGo(Transform under)
    {
        var made = Made(under);
        foreach (var m in made) Object.Destroy(m);
        return made.Count;
    }

    public static long Allocated => Profiler.GetTotalAllocatedMemoryLong();

    public static string Heap()
    {
        long before = System.GC.GetTotalMemory(false);
        double from = GameClock.RealSeconds;
        long live = System.GC.GetTotalMemory(true);
        double took = GameClock.RealSeconds - from;
        return string.Format(System.Globalization.CultureInfo.InvariantCulture, "the managed heap {0:0.0} MB in use, {1:0.0} MB live after a whole collection, which took {2:0} ms; Mono's heap {3:0.0} MB", before / 1048576.0, live / 1048576.0, took * 1000.0, Profiler.GetMonoHeapSizeLong() / 1048576.0);
    }

    public static string Memory()
    {
        long heap = System.GC.GetTotalMemory(false), card = Profiler.GetAllocatedMemoryForGraphicsDriver();
        return string.Format(System.Globalization.CultureInfo.InvariantCulture, "Unity allocated {0:0.0} MB (reserved {1:0.0}), the managed heap {2:0.0} MB, the graphics driver {3}; meshes alive {4:N0}", Allocated / 1048576.0, Profiler.GetTotalReservedMemoryLong() / 1048576.0, heap / 1048576.0, card > 0 ? (card / 1048576.0).ToString("0.0", System.Globalization.CultureInfo.InvariantCulture) + " MB" : "not counted in this build", Resources.FindObjectsOfTypeAll<Mesh>().Length);
    }
}
