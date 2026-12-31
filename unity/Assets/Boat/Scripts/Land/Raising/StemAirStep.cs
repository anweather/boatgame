using UnityEngine;

// What moves about an island on a stem (brief 420) in Unity: its falls, one mesh and one draw, and its birds, another, by the Evening Door's own shaders, moved on the world's clock and by the wind there. The materials are files (Resources/Stem falls, Stem birds), so a build has their shaders.
public sealed partial class StemAirStep : RaisingStep
{
    public sealed partial class Made
    {
        public Mesh fallsDrawn, birdsDrawn;
        public Material fallsLook, birdsLook;
        public System.Threading.Tasks.Task<float> asked;
        public float wet, nextAsk;
    }

    static readonly int BirdsClockId = Shader.PropertyToID("_BirdsClock"), BirdsOutId = Shader.PropertyToID("_BirdsOut"), WindId = Shader.PropertyToID("_FallsWind"), WetId = Shader.PropertyToID("_FallsWet");

    static Mesh Laid(string name, Vector3[] at, Vector3[] outward, int[] tris, System.Action<Mesh> rest)
    {
        var mesh = new Mesh { name = name, hideFlags = HideFlags.DontSave };
        mesh.SetVertices(at);
        mesh.SetNormals(outward);
        rest(mesh);
        mesh.SetTriangles(tris, 0);
        mesh.RecalculateBounds();
        var b = mesh.bounds;
        b.Expand(2f * Blown);
        mesh.bounds = b;
        return mesh;
    }

    public override void Raise(RaisedIsland island)
    {
        var g = island.Of<Made>();
        if (g.falls is { } falls) g.fallsDrawn = Laid("Falls from the brim", falls.at.ToArray(), falls.outward.ToArray(), falls.tris.ToArray(), mesh =>
        {
            mesh.SetUVs(0, falls.corner);
            mesh.SetUVs(1, falls.more);
        });
        if (g.birds is { } birds) g.birdsDrawn = Laid("Birds about the brim", birds.middle, birds.outward, birds.tris, mesh =>
        {
            mesh.SetUVs(0, birds.corner);
            mesh.SetUVs(1, birds.ring);
        });
        if (g.rock != null) LandOverhead.Give(g.overhead = new OverheadHere(g.rock, island.root.transform.position));
        g.falls = null;
        g.birds = null;
    }

    public override void Draw(RaisedIsland island, Camera eye)
    {
        var g = island.Of<Made>();
        if (!island.shown || island.root == null || g.fallsDrawn == null) return;
        var place = island.root.transform.position;
        if (g.fallsDrawn.bounds.SqrDistance(eye.transform.position - place) > ShownWithin * ShownWithin) return;
        var m = island.root.transform.localToWorldMatrix;
        if (g.fallsLook == null) g.fallsLook = Resources.Load<Material>("Stem falls");
        if (g.birdsLook == null) g.birdsLook = Resources.Load<Material>("Stem birds");
        var sea = SeaInScene.Handed;
        var sky = SkyInScene.Handed;
        g.fallsLook.SetVector(WindId, sea.Here ? sea.WindAt(place) : Vector3.zero);
        g.fallsLook.SetFloat(WetId, Wet(g, sky, new Vector2(place.x, place.z)));
        Graphics.DrawMesh(g.fallsDrawn, m, g.fallsLook, 0, eye, 0, null, false, false);
        g.birdsLook.SetFloat(BirdsClockId, (float)(GameClock.World % CliffBirds.Period));
        g.birdsLook.SetFloat(BirdsOutId, sky.Here ? Out(sky.Hour, sky.StormAt(new Vector2(place.x, place.z))) : 1f);
        Graphics.DrawMesh(g.birdsDrawn, m, g.birdsLook, 0, eye, 0, null, false, false);
    }

    static float Wet(Made g, ISky sky, Vector2 place)
    {
        if (g.asked is { IsCompleted: true })
        {
            g.wet = g.asked.Result;
            g.asked = null;
        }
        if (g.asked != null || !sky.Here || GameClock.RealFrameTime < g.nextAsk) return g.wet;
        g.nextAsk = GameClock.RealFrameTime + AsksEvery;
        Asks(g, sky, place);
        return g.wet;
    }

    static void Asks(Made g, ISky sky, Vector2 place)
    {
        int seed = sky.Seed;
        float shift = sky.HourShift, latitude = sky.Latitude;
        double now = GameClock.World;
        var pace = Pace.Settings;
        g.asked = LowWork.Run(() => WetAt(seed, place, now, pace, shift, latitude));
    }

    public override void Drop(RaisedIsland island)
    {
        var g = island.Of<Made>();
        if (g.overhead != null) LandOverhead.Take(g.overhead);
        g.overhead = null;
        RaisedIsland.Destroy(g.fallsDrawn);
        RaisedIsland.Destroy(g.birdsDrawn);
        g.fallsDrawn = g.birdsDrawn = null;
    }
}
