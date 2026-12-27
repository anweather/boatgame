using UnityEngine;

// What moves before the Evening Door's cliffs (#1660) in Unity: its white birds, one mesh and one draw, and its thin falls with their spray, another, each moved by its own shader on the world's clock and drawn only from near enough to be seen; neither makes anything or asks anything of the processor from frame to frame.
public sealed partial class CliffAirStep : RaisingStep
{
    public sealed partial class Made
    {
        public Mesh birdsDrawn, fallsDrawn;
    }

    static readonly int BirdsClockId = Shader.PropertyToID("_BirdsClock"), BirdsOutId = Shader.PropertyToID("_BirdsOut"), WindId = Shader.PropertyToID("_FallsWind");

    public override void Begin(Islands islands)
    {
        if (islands.cliffBirds == null && Shader.Find("Boat/Cliff Birds") is { } birds) islands.cliffBirds = new Material(birds) { hideFlags = HideFlags.DontSave };
        if (islands.blownFalls == null && Shader.Find("Boat/Blown Falls") is { } falls) islands.blownFalls = new Material(falls) { hideFlags = HideFlags.DontSave };
    }

    public override void Raise(RaisedIsland island)
    {
        var g = island.Of<Made>();
        if (g.birds != null)
        {
            g.birdsDrawn = new Mesh { name = "Cliff birds", hideFlags = HideFlags.DontSave };
            g.birdsDrawn.SetVertices(g.birds.middle);
            g.birdsDrawn.SetNormals(g.birds.outward);
            g.birdsDrawn.SetUVs(0, g.birds.corner);
            g.birdsDrawn.SetUVs(1, g.birds.ring);
            g.birdsDrawn.SetTriangles(g.birds.tris, 0);
            Widened(g.birdsDrawn);
        }
        if (g.falls != null)
        {
            g.fallsDrawn = new Mesh { name = "Blown falls", hideFlags = HideFlags.DontSave };
            g.fallsDrawn.SetVertices(g.falls.at);
            g.fallsDrawn.SetNormals(g.falls.outward);
            g.fallsDrawn.SetUVs(0, g.falls.corner);
            g.fallsDrawn.SetUVs(1, g.falls.more);
            g.fallsDrawn.SetTriangles(g.falls.tris, 0);
            Widened(g.fallsDrawn);
        }
        g.birds = null;
        g.falls = null;
    }

    static void Widened(Mesh mesh)
    {
        mesh.RecalculateBounds();
        var b = mesh.bounds;
        b.Expand(2f * TallestWave);
        mesh.bounds = b;
    }

    public override void Draw(RaisedIsland island, Camera eye)
    {
        var g = island.Of<Made>();
        if (!island.shown || island.root == null || g.birdsDrawn == null && g.fallsDrawn == null) return;
        var place = island.root.transform.position;
        var from = eye.transform.position;
        float away = (g.birdsDrawn != null ? g.birdsDrawn : g.fallsDrawn).bounds.SqrDistance(from - place);
        var m = island.root.transform.localToWorldMatrix;
        if (g.birdsDrawn != null && away < CliffBirds.ShownWithin * CliffBirds.ShownWithin && island.owner.cliffBirds is { } birds && birds != null)
        {
            var sky = SkyInScene.Handed;
            birds.SetFloat(BirdsClockId, (float)(GameClock.World % CliffBirds.Period));
            birds.SetFloat(BirdsOutId, sky.Here ? Out(sky.Hour, sky.StormAt(new Vector2(place.x, place.z))) : 1f);
            Graphics.DrawMesh(g.birdsDrawn, m, birds, 0, eye, 0, null, false, false);
        }
        if (g.fallsDrawn != null && away < BlownFalls.ShownWithin * BlownFalls.ShownWithin && island.owner.blownFalls is { } falls && falls != null)
        {
            var sea = SeaInScene.Handed;
            falls.SetVector(WindId, sea.Here ? sea.WindAt(place) : Vector3.zero);
            Graphics.DrawMesh(g.fallsDrawn, m, falls, 0, eye, 0, null, false, false);
        }
    }

    public override void Drop(RaisedIsland island)
    {
        var g = island.Of<Made>();
        RaisedIsland.Destroy(g.birdsDrawn);
        RaisedIsland.Destroy(g.fallsDrawn);
        g.birdsDrawn = g.fallsDrawn = null;
    }
}

public partial class Islands
{
    public Material cliffBirds, blownFalls;
}
