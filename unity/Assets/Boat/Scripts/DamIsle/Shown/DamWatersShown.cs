using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// The dam's waters drawn (702): the lake one level sheet at the height it stands, the stream one that is lifted as it floods, the thin sheet on the overflow's steps, all three by the island waters' own shader (CastleWater), clear green and mirroring what stands round them; and the falling water, the overflow's strands and the sluice's jets, by the game's own (Falling water). What does not run is not drawn.
public sealed class DamWatersShown
{
    public const float MistWithin = 420f, FallsWithin = 1200f, Least = 0.02f, LakeMirrors = 0.6f, StreamMirrors = 0.3f;
    static readonly int RunsId = Shader.PropertyToID("_CastleRuns"), DrinksId = Shader.PropertyToID("_CastleDrinks"), FadesId = Shader.PropertyToID("_CastleFades"), ReachId = Shader.PropertyToID("_CastleReach"), ThereId = Shader.PropertyToID("_CastleThere"), WindId = Shader.PropertyToID("_FallsWind"), FacingId = Shader.PropertyToID("_FallsFacing");

    sealed class Drawn
    {
        public DamFalls.Fall fall;
        public Mesh falling, mist;
        public readonly MaterialPropertyBlock block = new();
    }

    readonly List<Object> kept = new();
    readonly List<Drawn> falls = new();
    readonly Transform root, lake, stream;
    readonly Renderer overflow;
    readonly Material skim, falling, mist;

    public DamWatersShown(Transform root, DamSheets.Sheet lakeSheet, DamSheets.Sheet streamSheet, DamSheets.Sheet overSheet, DamFalls made, Material still, Material runs, Material over)
    {
        this.root = root;
        still.SetVector(DrinksId, DamWatersLook.Lake);
        still.SetFloat(ReachId, LakeMirrors);
        runs.SetFloat(RunsId, 1f);
        runs.SetFloat(ReachId, StreamMirrors);
        runs.SetFloat(FadesId, DamSheets.StreamWide);
        runs.SetVector(DrinksId, DamWatersLook.Stream);
        over.SetFloat(RunsId, 1f);
        skim = over;
        lake = Laid("The lake", lakeSheet, still).transform;
        stream = Laid("The stream below", streamSheet, runs).transform;
        overflow = Laid("The overflow", overSheet, over);
        var look = Resources.Load<Material>(FallingWaterStep.Look);
        falling = FallingWaterStep.Kind(look, null, 1);
        mist = FallingWaterStep.Kind(look, "_MIST", 2);
        kept.Add(falling);
        kept.Add(mist);
        foreach (var f in made.all)
        {
            var d = new Drawn { fall = f, falling = FallingWaterStep.MeshOf("Dam's falling water", f.water.falling), mist = FallingWaterStep.MeshOf("Dam's mist", f.water.mist) };
            kept.Add(d.falling);
            kept.Add(d.mist);
            falls.Add(d);
        }
    }

    MeshRenderer Laid(string name, DamSheets.Sheet s, Material look)
    {
        var mesh = new Mesh { name = name, hideFlags = HideFlags.DontSave };
        mesh.SetVertices(s.at);
        mesh.SetNormals(s.up);
        mesh.SetUVs(0, s.laid);
        mesh.SetColors(s.colour);
        mesh.SetTriangles(s.tris, 0);
        kept.Add(mesh);
        var drawn = RaisedIsland.Part(root, name, mesh, look);
        drawn.shadowCastingMode = ShadowCastingMode.Off;
        return drawn;
    }

    public void Show(DamWater water, Camera eye, Vector3 wind)
    {
        lake.localPosition = Vector3.up * water.level;
        stream.localPosition = Vector3.up * water.flood;
        float over = DamFalls.Seen(-1, water.level, water.over, water.through) / DamFalls.SpillShows;
        overflow.enabled = over > Least;
        skim.SetFloat(ThereId, over);
        var m = root.localToWorldMatrix;
        float away = (eye.transform.position - m.MultiplyPoint3x4(new Vector3(DamSite.Pool.x, 6f, DamSite.Pool.y))).magnitude;
        if (away > FallsWithin) return;
        var sun = RenderSettings.sun;
        var toSun = sun != null ? -sun.transform.forward : Vector3.up;
        foreach (var d in falls)
        {
            float seen = DamFalls.Seen(d.fall.head, water.level, water.over, water.through);
            if (seen <= Least) continue;
            d.block.SetVector(WindId, new Vector4(wind.x, wind.z, 0f, (float)(GameClock.Now % 3600.0)));
            d.block.SetVector(FacingId, new Vector4(d.fall.way.x, d.fall.way.y, m.m13 + FallingWater.ShadedTo(d.fall.water.shade, toSun), 1f - seen));
            Graphics.DrawMesh(d.falling, m, falling, 0, eye, 0, d.block, false, false);
            d.block.SetVector(FacingId, new Vector4(d.fall.way.x, d.fall.way.y, m.m13 + FallingWater.ShadedTo(d.fall.water.shade, toSun), 1f - seen * DamFalls.Misted(d.fall.head)));
            if (away < MistWithin) Graphics.DrawMesh(d.mist, m, mist, 0, eye, 0, d.block, false, false);
        }
    }

    public void Release()
    {
        foreach (var o in kept) Object.Destroy(o);
        kept.Clear();
        falls.Clear();
    }
}
