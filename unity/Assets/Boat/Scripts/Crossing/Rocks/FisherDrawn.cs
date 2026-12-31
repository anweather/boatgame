using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Rendering;

// The fisher at anchor drawn in the dugout (-sea-on-the-way, FisherBody): whole within FisherAtNight.NearTo and light past it, each moment's corners worked out on a worker and handed to the card when they are done, as often as the distance asks for (FisherAtNight.Every), painted by the boat's own look.
public sealed class FisherDrawn
{
    const MeshUpdateFlags Quick = MeshUpdateFlags.DontRecalculateBounds | MeshUpdateFlags.DontValidateIndices | MeshUpdateFlags.DontNotifyMeshUsers;
    static readonly Bounds holds = new(new Vector3(0.5f, 0.7f, 0.5f), new Vector3(5f, 3.5f, 4f));

    readonly FisherBody[] bodies;
    readonly Mesh[] meshes = new Mesh[2];
    readonly CliffPiece.Corner[][] corners = new CliffPiece.Corner[2][];
    readonly MeshFilter filter;
    readonly MeshRenderer drawn;
    Task laying;
    int laid;
    float next, watched;

    public FisherDrawn(Transform boat, Material look, FisherBody near, FisherBody far)
    {
        bodies = new[] { near, far };
        var body = new GameObject("The fisher").transform;
        body.SetParent(boat, false);
        filter = body.gameObject.AddComponent<MeshFilter>();
        drawn = body.gameObject.AddComponent<MeshRenderer>();
        drawn.sharedMaterial = look;
        drawn.enabled = false;
    }

    Mesh Made(int k)
    {
        if (meshes[k] != null) return meshes[k];
        var mesh = meshes[k] = SeaRockDrawn.MeshOf(new CliffPiece.Part { corners = bodies[k].first, tris = bodies[k].tris }, "A fisher", holds);
        mesh.MarkDynamic();
        return mesh;
    }

    public void Show(Vector3 crew, float away, double world, double sinceAnswered, float water, float pixel)
    {
        drawn.shadowCastingMode = away < FisherAtNight.NearTo ? ShadowCastingMode.On : ShadowCastingMode.Off;
        watched = Mathf.MoveTowards(watched, FisherAtNight.Bearing(crew), FisherAtNight.TurnsRate * GameClock.Step);
        if (laying != null)
        {
            if (!laying.IsCompleted) return;
            if (laying.IsFaulted) Debug.LogException(laying.Exception);
            else
            {
                var mesh = Made(laid);
                mesh.SetVertexBufferData(corners[laid], 0, 0, corners[laid].Length, 0, Quick);
                filter.sharedMesh = mesh;
                drawn.enabled = true;
            }
            laying = null;
        }
        if (!GameClock.Reached(next)) return;
        next = GameClock.Next(FisherAtNight.Every(away));
        laid = away < FisherAtNight.NearTo ? 0 : 1;
        var (body, into) = (bodies[laid], corners[laid] ??= (CliffPiece.Corner[])bodies[laid].first.Clone());
        var now = FisherAtNight.Now(world, crew, away, watched, sinceAnswered, water);
        float thick = pixel * away;
        laying = LowWork.First(() => body.Lay(now, into, thick));
    }

    public void Gone()
    {
        foreach (var m in meshes)
            if (m != null) Object.Destroy(m);
    }
}
