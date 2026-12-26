using System.Collections.Generic;
using UnityEngine;

// What the starting village drew for itself (C149, the review's finding 11), let go with it: its meshes, the ground's heights handed to the kit's stain, and the stain itself, so a village drawn again does not leave the last one's behind.
public sealed class HomeVillageLetGo : MonoBehaviour
{
    public Texture2D stain;
    public Material afar;
    public TownHeard heard;
    readonly List<Mesh> meshes = new();

    public void Keep(Transform drawn)
    {
        foreach (var f in drawn.GetComponentsInChildren<MeshFilter>(true))
            if (f.sharedMesh != null && !meshes.Contains(f.sharedMesh)) meshes.Add(f.sharedMesh);
        foreach (var c in drawn.GetComponentsInChildren<MeshCollider>(true))
            if (c.sharedMesh != null && !meshes.Contains(c.sharedMesh)) meshes.Add(c.sharedMesh);
    }

    public int Kept => meshes.Count;

    void OnDestroy()
    {
        if (heard != null && TownHeard.Here == heard) TownHeard.Here = null;
        foreach (var m in meshes) Gone(m);
        meshes.Clear();
        if (afar != null)
        {
            Gone(afar.mainTexture);
            Gone(afar);
        }
        if (stain == null) return;
        KitGroundStain.Hide();
        Gone(stain);
        stain = null;
    }

    static void Gone(Object o)
    {
        if (o == null) return;
        if (Application.isPlaying) Destroy(o);
        else DestroyImmediate(o);
    }
}
