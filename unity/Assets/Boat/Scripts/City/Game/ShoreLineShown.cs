using System.Collections.Generic;
using UnityEngine;

// The rope to the shore and its stake drawn in the sailing world (#1631, ShoreLine) while anybody goes ashore along it and until the ship's sails have been fetched: one small mesh in the kit's own rope, laid again as she swings, in world metres. Not there at all at any other time.
public sealed class ShoreLineShown : MonoBehaviour
{
    public const int Sides = 5;
    public const float MovesFrom = 0.02f, StakeThick = 0.11f;

    readonly List<Vector3> vertices = new(), normals = new();
    readonly List<int> triangles = new();
    Mesh mesh;
    Vector3 laidFrom = Vector3.positiveInfinity;
    Vector2 laidTo;

    public static ShoreLineShown Begin(Transform under)
    {
        var go = new GameObject("The rope to the shore");
        go.transform.SetParent(under, false);
        var shown = go.AddComponent<ShoreLineShown>();
        shown.mesh = new Mesh { name = "The rope to the shore" };
        shown.mesh.MarkDynamic();
        go.AddComponent<MeshFilter>().sharedMesh = shown.mesh;
        go.AddComponent<MeshRenderer>().sharedMaterial = KitDrawn.Material(CityLooks.Rope);
        return shown;
    }

    public void Lay(Vector3 bow, Vector2 shore, Vector2 inland, float sea, System.Func<Vector2, float> ground)
    {
        if ((bow - laidFrom).sqrMagnitude < MovesFrom * MovesFrom && shore == laidTo) return;
        if (shore != laidTo) Stake(shore + inland * ShoreLine.StakeIn, ground);
        (laidFrom, laidTo) = (bow, shore);
        transform.SetPositionAndRotation(bow, Quaternion.identity);
        ShoreLine.Tube(ShoreLine.Points(bow, shore, inland, sea, ground), Sides, vertices, normals, triangles);
        for (int i = 0; i < vertices.Count; i++) vertices[i] -= bow;
        mesh.SetVertices(vertices);
        mesh.SetNormals(normals);
        mesh.SetTriangles(triangles, 0);
        mesh.RecalculateBounds();
    }

    Transform stake;

    void Stake(Vector2 at, System.Func<Vector2, float> ground)
    {
        if (stake != null) Destroy(stake.gameObject);
        float y = ground(at);
        stake = KitDrawn.Post(transform.parent, new Vector3(at.x, y - 0.4f, at.y), new Vector3(at.x, y + ShoreLine.StakeHigh + 0.15f, at.y), StakeThick, KitDrawn.Material(CityLooks.Drift));
    }

    void OnDestroy()
    {
        if (stake != null) Destroy(stake.gameObject);
        Destroy(mesh);
    }
}
