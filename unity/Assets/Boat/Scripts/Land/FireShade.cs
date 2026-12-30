using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// What a village's fire throws a shade of, for the fire alone (614): the faces it meets first (FireMeets), found once, for it stands still and so does the village; in still meshes that keep no copy in main memory, a side of the fire and a block each. Of its six sides only those are thrown that a camera can read anything of (SidesInPicture), asked right before it looks. The sun's list is not thrown by this fire while this stands (FireShadow's layers); people, plants and all that moves are thrown by both as ever. Should the fire be moved, or reach farther than it was asked for, Fits says no and the village is thrown whole again.
public sealed class FireShade
{
    const float Moved = 0.02f;

    readonly Transform village;
    readonly Vector3 at;
    readonly float reach;
    readonly List<(MeshRenderer drawn, int side)> pieces = new();
    int thrown = SidesInPicture.All;
    bool on;

    public readonly Light light;

    public FireShade(Transform village, Light light, float reach)
    {
        (this.village, this.light, this.reach) = (village, light, reach);
        at = village.InverseTransformPoint(light.transform.position);
    }

    public bool Fits => light != null && light.range <= reach && (village.InverseTransformPoint(light.transform.position) - at).sqrMagnitude < Moved * Moved;

    public void Raise(Transform root, FireMeets.Piece piece, Material look)
    {
        var mesh = new Mesh { name = "Shade of the fire", hideFlags = HideFlags.DontSave, indexFormat = piece.at.Length > ushort.MaxValue ? IndexFormat.UInt32 : IndexFormat.UInt16 };
        mesh.SetVertices(piece.at);
        mesh.SetNormals(piece.ways);
        mesh.SetTriangles(piece.tris, 0);
        mesh.UploadMeshData(true);
        var drawn = RaisedIsland.Part(root, "Shade of the fire", mesh, look);
        drawn.shadowCastingMode = ShadowCastingMode.ShadowsOnly;
        drawn.renderingLayerMask = FireShadow.FiresOwn;
        drawn.enabled = false;
        pieces.Add((drawn, piece.side));
    }

    public void Switch(bool on)
    {
        if (this.on == on || light == null) return;
        this.on = on;
        FireShadow.Throws(light, FireShadow.Everything | (on ? FireShadow.FiresOwn : FireShadow.SunsOwn));
        foreach (var (drawn, _) in pieces) drawn.enabled = on;
        if (on) RenderPipelineManager.beginCameraRendering += Look;
        else RenderPipelineManager.beginCameraRendering -= Look;
    }

    void Look(ScriptableRenderContext context, Camera cam)
    {
        int seen = cam.orthographic ? SidesInPicture.All : SidesInPicture.Seen(at, reach, village.InverseTransformPoint(cam.transform.position), Ray(cam, 0f, 0f), Ray(cam, 1f, 0f), Ray(cam, 1f, 1f), Ray(cam, 0f, 1f));
        if (seen == thrown) return;
        thrown = seen;
        foreach (var (drawn, side) in pieces) drawn.forceRenderingOff = (seen >> side & 1) == 0;
    }

    Vector3 Ray(Camera cam, float across, float up) => village.InverseTransformDirection(cam.ViewportPointToRay(new Vector3(across, up)).direction);

    public void Drop()
    {
        Switch(false);
        RenderPipelineManager.beginCameraRendering -= Look;
        foreach (var (drawn, _) in pieces)
            if (drawn != null && drawn.TryGetComponent<MeshFilter>(out var filter)) RaisedIsland.Destroy(filter.sharedMesh);
        pieces.Clear();
    }
}
