// The bench's memory weighed after each view with -bench-memory (#1277, #1278): Unity's memory counters, the largest things of each kind and the meshes kept readable by owner, into <out>.memory.txt.
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using Unity.Profiling;
using Unity.Profiling.LowLevel.Unsafe;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Profiling;

public static class BenchMemory
{
    public const string Flag = "-bench-memory";
    public const int Largest = 25;
    const double MB = 1048576.0;
    static readonly StringBuilder written = new StringBuilder();
    static readonly CultureInfo inv = CultureInfo.InvariantCulture;

    public static IEnumerator Weigh(string view, string benchFile)
    {
        var recorders = new List<(string name, ProfilerRecorder r)>();
        var handles = new List<ProfilerRecorderHandle>();
        ProfilerRecorderHandle.GetAvailable(handles);
        foreach (var h in handles)
        {
            var d = ProfilerRecorderHandle.GetDescription(h);
            if (d.Category != ProfilerCategory.Memory || d.UnitType != ProfilerMarkerDataUnit.Bytes) continue;
            recorders.Add((d.Name, ProfilerRecorder.StartNew(d.Category, d.Name)));
        }
        for (int i = 0; i < 4; i++) yield return null;
        var sb = new StringBuilder();
        sb.AppendLine($"== {view}");
        sb.AppendLine(string.Format(inv, "unity: total allocated {0:0} MB, reserved {1:0} MB, mono used {2:0} MB, mono heap {3:0} MB, graphics driver {4:0} MB", Profiler.GetTotalAllocatedMemoryLong() / MB, Profiler.GetTotalReservedMemoryLong() / MB, Profiler.GetMonoUsedSizeLong() / MB, Profiler.GetMonoHeapSizeLong() / MB, Profiler.GetAllocatedMemoryForGraphicsDriver() / MB));
        double used = Profiler.GetMonoUsedSizeLong() / MB;
        System.GC.Collect();
        System.GC.WaitForPendingFinalizers();
        System.GC.Collect();
        sb.AppendLine(string.Format(inv, "the C# heap once collected: {0:0} MB held, {1:0} MB of what was used was waiting to be collected", Profiler.GetMonoUsedSizeLong() / MB, used - Profiler.GetMonoUsedSizeLong() / MB));
        sb.AppendLine("counters (MB): " + string.Join(", ", recorders.Where(x => x.r.Valid).Select(x => (x.name, v: x.r.LastValue)).Where(x => x.v > 0).OrderByDescending(x => x.v).Select(x => string.Format(inv, "{0} {1:0.0}", x.name, x.v / MB))));
        foreach (var x in recorders) x.r.Dispose();
        Kinds(sb);
        Readable(sb);
        written.Append(sb);
        File.WriteAllText(Path.ChangeExtension(benchFile, ".memory.txt"), written.ToString());
    }

    static void Kinds(StringBuilder sb)
    {
        var textures = Resources.FindObjectsOfTypeAll<Texture>();
        Table(sb, "render targets", textures.OfType<RenderTexture>().Select(t => (t.name, Bytes(t), $"{t.width}x{t.height}x{Mathf.Max(1, t.volumeDepth)} {t.graphicsFormat} aa{t.antiAliasing}")));
        Table(sb, "textures", textures.Where(t => t is not RenderTexture).Select(t => (t.name, Bytes(t), $"{t.GetType().Name} {t.width}x{t.height} {t.graphicsFormat} mips {t.mipmapCount}{(t.isReadable ? ", readable" : "")}")));
        Table(sb, "meshes", Resources.FindObjectsOfTypeAll<Mesh>().Select(m => (m.name, MeshBytes(m) * (m.isReadable ? 2 : 1), $"{m.vertexCount} vertices{(m.isReadable ? ", readable (counted twice)" : "")}")));
        Table(sb, "shaders", Resources.FindObjectsOfTypeAll<Shader>().Select(s => (s.name, Profiler.GetRuntimeMemorySizeLong(s), "")));
        Table(sb, "sounds", Resources.FindObjectsOfTypeAll<AudioClip>().Select(a => (a.name, Profiler.GetRuntimeMemorySizeLong(a) > 0 ? Profiler.GetRuntimeMemorySizeLong(a) : (long)a.samples * a.channels * 4, $"{a.length:0.0} s {a.loadType}")));
    }

    static void Table(StringBuilder sb, string kind, IEnumerable<(string name, long bytes, string what)> all)
    {
        var list = all.OrderByDescending(x => x.bytes).ToList();
        long sum = list.Sum(x => x.bytes);
        sb.AppendLine(string.Format(inv, "{0}: {1} of them, {2:0.0} MB", kind, list.Count, sum / MB));
        foreach (var x in list.Take(Largest)) sb.AppendLine(string.Format(inv, "  {0,9:0.00} MB  {1}  {2}", x.bytes / MB, string.IsNullOrEmpty(x.name) ? "(no name)" : x.name, x.what));
    }

    public static long Bytes(Texture t)
    {
        long runtime = Profiler.GetRuntimeMemorySizeLong(t);
        if (runtime > 0) return runtime;
        var f = t.graphicsFormat;
        if (f == GraphicsFormat.None) return 0;
        long bytes = 0;
        int w = t.width, h = t.height, mips = Mathf.Max(1, t.mipmapCount);
        for (int i = 0; i < mips; i++) bytes += (long)GraphicsFormatUtility.ComputeMipmapSize(Mathf.Max(1, w >> i), Mathf.Max(1, h >> i), f);
        int layers = t is RenderTexture rt ? Mathf.Max(1, rt.volumeDepth) * Mathf.Max(1, rt.antiAliasing) : t is Texture3D t3 ? t3.depth : t is Texture2DArray a ? a.depth : t is Cubemap ? 6 : 1;
        return bytes * layers;
    }

    public static long MeshBytes(Mesh m)
    {
        long bytes = 0;
        for (int s = 0; s < m.vertexBufferCount; s++) bytes += (long)m.GetVertexBufferStride(s) * m.vertexCount;
        long indices = 0;
        for (int k = 0; k < m.subMeshCount; k++) indices += (long)m.GetIndexCount(k);
        return bytes + indices * (m.indexFormat == UnityEngine.Rendering.IndexFormat.UInt16 ? 2 : 4);
    }

    static void Readable(StringBuilder sb)
    {
        var owner = new Dictionary<Mesh, string>();
        var collided = new HashSet<Mesh>();
        foreach (var f in Object.FindObjectsByType<MeshFilter>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (f.sharedMesh != null && !owner.ContainsKey(f.sharedMesh)) owner[f.sharedMesh] = Owner(f.transform);
        foreach (var s in Object.FindObjectsByType<SkinnedMeshRenderer>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (s.sharedMesh != null && !owner.ContainsKey(s.sharedMesh)) owner[s.sharedMesh] = Owner(s.transform);
        foreach (var c in Object.FindObjectsByType<MeshCollider>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (c.sharedMesh != null)
            {
                collided.Add(c.sharedMesh);
                if (!owner.ContainsKey(c.sharedMesh)) owner[c.sharedMesh] = Owner(c.transform);
            }
        var rows = Resources.FindObjectsOfTypeAll<Mesh>().Where(m => m.isReadable)
            .GroupBy(m => owner.TryGetValue(m, out var o) ? o : "(on no renderer or collider)")
            .Select(g => (owner: g.Key, count: g.Count(), bytes: g.Sum(MeshBytes), collider: g.Where(collided.Contains).Sum(MeshBytes)))
            .OrderByDescending(r => r.bytes).ToList();
        sb.AppendLine(string.Format(inv, "readable meshes (their main-memory copies): {0} meshes, {1:0.0} MB, of which a collider reads {2:0.0} MB", rows.Sum(r => r.count), rows.Sum(r => r.bytes) / MB, rows.Sum(r => r.collider) / MB));
        foreach (var r in rows.Take(Largest)) sb.AppendLine(string.Format(inv, "  {0,9:0.00} MB  {1} meshes  collider {2:0.00} MB  {3}", r.bytes / MB, r.count, r.collider / MB, r.owner));
        var loose = Resources.FindObjectsOfTypeAll<Mesh>().Where(m => m.isReadable && !owner.ContainsKey(m))
            .GroupBy(m => m.name).Select(g => (name: g.Key, count: g.Count(), bytes: g.Sum(MeshBytes))).OrderByDescending(r => r.bytes).ToList();
        sb.AppendLine(string.Format(inv, "readable meshes on no renderer or collider, by name: {0} names", loose.Count));
        foreach (var r in loose.Take(Largest)) sb.AppendLine(string.Format(inv, "  {0,9:0.00} MB  {1} meshes  {2}", r.bytes / MB, r.count, r.name));
    }

    static string Owner(Transform t)
    {
        var root = t.root;
        if (t == root || t.parent == root) return root.name;
        var under = t;
        while (under.parent != root) under = under.parent;
        return root.name + "/" + under.name;
    }
}
