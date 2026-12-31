using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// The sea lion that lies on the oars, drawn and heard (#1782): each frame posed by the world's clock (SeaLionMoves), eased where what is said of it changes, written as one small mesh in the animals' own material and drawn once with its shadow. Nothing of it is made until there is one within SeenTo.
public sealed class SeaLionDrawn
{
    public const float SeenTo = 420f;

    readonly AshoreBody body = new();
    readonly List<HeardThing> heard = new();
    Mesh mesh;
    AshorePose pose;
    double heardTo;

    public void Show(in SeaLionSaid said, AshoreGround ground, Vector2 centre, Material material, Vector3 eye, Vector2? after, double clock, float dt)
    {
        var at = said.At(clock);
        var origin = new Vector3(centre.x, 0f, centre.y);
        if ((new Vector2(eye.x, eye.z) - centre - at).magnitude > SeenTo)
        {
            pose = default;
            return;
        }
        pose = SeaLionMoves.Eased(pose, SeaLionMoves.Pose(said, clock, ground.Height(at), ground.Up(at), after), dt);
        body.Clear();
        AshoreShapes.Put(body, pose, eye - origin);
        SeaLionMoves.Hear(said, heardTo, clock, pose.at, heard);
        heardTo = clock;
        HeardHere.Play(heard, origin, eye);
        if (body.indices == 0) return;
        if (mesh == null)
        {
            mesh = new Mesh { name = "Sea lion", hideFlags = HideFlags.DontSave };
            mesh.MarkDynamic();
        }
        mesh.Clear();
        mesh.SetVertices(body.verts, 0, body.corners);
        mesh.SetNormals(body.normals, 0, body.corners);
        mesh.SetColors(body.colours, 0, body.corners);
        mesh.SetTriangles(body.tris, 0, body.indices, 0);
        var rp = new RenderParams(material) { shadowCastingMode = ShadowCastingMode.On, receiveShadows = true, worldBounds = new Bounds(origin + pose.at, Vector3.one * 7f) };
        DrawsTold.Tell("sea lion", rp, mesh, 0, 1);
        Graphics.RenderMesh(rp, mesh, 0, Matrix4x4.Translate(origin));
    }

    public void Forget()
    {
        if (mesh != null) Object.Destroy(mesh);
        mesh = null;
    }
}
