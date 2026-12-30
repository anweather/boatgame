using System.Collections.Generic;
using UnityEngine;

// The meshes made for one drawn thing, given back when the thing is taken away, whoever takes it: Unity destroys the objects and leaves their meshes in memory. Each thing wears the set of meshes made for it (Wear), which goes when none wears it any more, so that several may wear one alike; Keep is for a root under which nothing hangs but what the kit drew for it. A copy (Instantiate) keeps nothing, for it shares what the first one has.
public sealed class OwnMeshes : MonoBehaviour
{
    public sealed class Set
    {
        readonly List<Mesh> meshes = new();
        int worn;

        public void Add(Mesh mesh) => meshes.Add(mesh);

        public void On() => worn++;

        public void Off()
        {
            if (--worn > 0) return;
            foreach (var mesh in meshes)
                if (mesh != null) Destroy(mesh);
            meshes.Clear();
        }
    }

    [System.NonSerialized] Set set;

    public static void Keep(Transform root)
    {
        var own = new Set();
        foreach (var drawn in root.GetComponentsInChildren<MeshFilter>(true))
            if (drawn.sharedMesh != null) own.Add(drawn.sharedMesh);
        Wear(root, own);
    }

    public static void Wear(Transform root, Set set)
    {
        if (!Application.isPlaying) return;
        set.On();
        root.gameObject.AddComponent<OwnMeshes>().set = set;
    }

    void OnDestroy()
    {
        set?.Off();
        set = null;
    }
}
