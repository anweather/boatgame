using UnityEngine;

// The hem of the raft's roof moved in play (#1709, behind -raft-made): its few hundred corners laid again by RaftHem while it is in sight, by the wind where she is. Never compiled in Unity by its maker.
public sealed class RaftHemSway : MonoBehaviour
{
    Boat boat;
    Mesh own;
    Renderer drawn;
    Vector3[] laid, moved;
    Vector2[] uvs;

    public static void On(GameObject hem, Mesh mesh, Boat boat)
    {
        var sway = hem.AddComponent<RaftHemSway>();
        sway.boat = boat;
        sway.laid = mesh.vertices;
        sway.moved = mesh.vertices;
        sway.uvs = mesh.uv;
        sway.own = Instantiate(mesh);
        sway.own.name = mesh.name + " in the wind";
        sway.own.MarkDynamic();
        var bounds = mesh.bounds;
        bounds.Expand(2f * (RaftHem.Pushed + RaftHem.Flutters));
        sway.own.bounds = bounds;
        sway.drawn = hem.GetComponent<Renderer>();
        hem.GetComponent<MeshFilter>().sharedMesh = sway.own;
    }

    void LateUpdate()
    {
        using var cost = Cost.Of("RaftHemSway.LateUpdate");
        if (boat == null || drawn == null || !drawn.isVisible || !boat.theSea.Here) return;
        var wind = transform.InverseTransformDirection(boat.theSea.WindAt(transform.position));
        RaftHem.Swayed(laid, uvs, wind, (float)(GameClock.Now % 1000.0), moved);
        own.SetVertices(moved, 0, moved.Length, UnityEngine.Rendering.MeshUpdateFlags.DontRecalculateBounds);
    }

    void OnDestroy()
    {
        if (own != null) Destroy(own);
    }
}
