using System.Globalization;
using Unity.Profiling;
using UnityEngine;

// Unity's render counters over a bench view: the means a frame of its draws, batches, SetPass calls, triangles and vertices, and the most mesh memory; a release build keeps no mesh memory, so there the meshes held are counted from their buffers.
public sealed class RenderCounts
{
    public const string Heading = "# the means a frame of Unity's render counters and the most of its mesh memory over the view (a counter a release build does not keep reads -1; a release build keeps no mesh memory, so the meshes held are counted from their buffers, said in mesh_from)",
        Columns = "view,draws,batches,setpass,triangles,vertices,mesh_mb,meshes,mesh_from,far_drawn,beside_drawn";

    const double MB = 1048576.0;

    struct Mean
    {
        ProfilerRecorder kept;
        double sum;

        public void From(string name)
        {
            kept = Started(kept, ProfilerCategory.Render, name);
            sum = 0.0;
        }

        public void Frame() => sum += Last(kept);

        public readonly double Over(double frames) => sum / frames;
    }

    struct Most
    {
        ProfilerRecorder kept;
        public long most;

        public void From(string name)
        {
            kept = Started(kept, ProfilerCategory.Memory, name);
            most = 0;
        }

        public void Frame() => most = System.Math.Max(most, Last(kept));
    }

    Mean draws, batches, setPass, triangles, vertices;
    Most meshMemory, meshes;
    int frames;

    static ProfilerRecorder Started(ProfilerRecorder kept, ProfilerCategory category, string name) => kept.Valid ? kept : ProfilerRecorder.StartNew(category, name);

    static long Last(ProfilerRecorder kept) => kept.Valid ? kept.LastValue : -1;

    public void Begin()
    {
        draws.From("Draw Calls Count");
        batches.From("Batches Count");
        setPass.From("SetPass Calls Count");
        triangles.From("Triangles Count");
        vertices.From("Vertices Count");
        meshMemory.From("Mesh Memory");
        meshes.From("Mesh Count");
        frames = 0;
    }

    public void Frame()
    {
        frames++;
        draws.Frame();
        batches.Frame();
        setPass.Frame();
        triangles.Frame();
        vertices.Frame();
        meshMemory.Frame();
        meshes.Frame();
    }

    public string Said(string view)
    {
        double n = System.Math.Max(1, frames);
        var far = FarShapes.Instance;
        bool kept = meshMemory.most > 0;
        double mb = kept ? meshMemory.most / MB : MeshBytes(out meshes.most) / MB;
        return string.Format(CultureInfo.InvariantCulture, "{0},{1:0},{2:0},{3:0},{4:0},{5:0},{6:0.0},{7},{8},{9},{10}", view, draws.Over(n), batches.Over(n), setPass.Over(n), triangles.Over(n), vertices.Over(n), mb, meshes.most, kept ? "profiler" : "counted", far != null ? far.Drawn : 0, far != null ? far.DrawnBeside : 0);
    }

    static long MeshBytes(out long count)
    {
        var all = Resources.FindObjectsOfTypeAll<Mesh>();
        count = all.Length;
        long bytes = 0;
        foreach (var m in all) bytes += BenchMemory.MeshBytes(m);
        return bytes;
    }
}
