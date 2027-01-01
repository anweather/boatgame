using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

// A city's sets of small tiles (GatheredSets, 691) in Unity: once the city stands each set's meshes are joined on a worker and handed over, one set a frame and aside, then all hung in the city at once, for whoever counts its objects looks through all of them when their number changes (CitiesInWorld); and a few times a second each set is drawn gathered or tile by tile, never both and never neither.
public sealed class GatheredAfar : MonoBehaviour
{
    const float LookEvery = 0.2f;

    sealed class Drawn
    {
        public GatheredSets.Set set;
        public readonly List<Renderer> tiles = new();
        public Renderer[] joined;
    }

    readonly GatheredSets sets = new();
    readonly Dictionary<GatheredSets.Set, Drawn> all = new();
    readonly Queue<Drawn> waiting = new();
    Task<List<PackedMesh>> joining;
    Transform aside;
    float nextLook;
    bool begun, hung;

    public static GatheredAfar On(Transform root)
    {
        var on = CityHouses.Child(root, "Gathered from far off");
        return on.gameObject.AddComponent<GatheredAfar>();
    }

    public void Walls(Vector3 at, Renderer[] tile, List<PackedMesh> packed, LODGroup group) => Take(sets.OfWalls(at), tile, packed, group);

    public void Furniture(int size, Vector3 at, float to, Renderer[] tile, List<PackedMesh> packed, LODGroup group) => Take(sets.OfFurniture(at, size, to), tile, packed, group);

    void Take(GatheredSets.Set set, Renderer[] tile, List<PackedMesh> packed, LODGroup group)
    {
        if (tile.Length == 0) return;
        if (!all.TryGetValue(set, out var d)) all[set] = d = new Drawn { set = set };
        d.tiles.AddRange(tile);
        set.packed.AddRange(packed);
        set.middles.Add(transform.parent.InverseTransformPoint(group.transform.TransformPoint(group.localReferencePoint)));
    }

    public void Begin()
    {
        if (begun) return;
        begun = true;
        foreach (var d in all.Values)
        {
            if (GatheredSets.Pays(d.set)) waiting.Enqueue(d);
            else d.set.packed = null;
        }
    }

    void Join()
    {
        if (waiting.Count == 0)
        {
            Hang();
            return;
        }
        var d = waiting.Peek();
        var packed = d.set.packed;
        joining ??= LowWork.Run(() => GatheredSets.Joined(packed));
        if (!joining.IsCompleted) return;
        waiting.Dequeue();
        d.set.packed = null;
        if (joining.IsFaulted) Debug.LogException(joining.Exception);
        else
        {
            if (aside == null) aside = new GameObject("Gathered").transform;
            d.joined = joining.Result.ConvertAll(m => (Renderer)PackedDrawn.Raise(aside, m)).ToArray();
            foreach (var r in d.joined)
            {
                r.enabled = false;
                r.GetComponent<MeshFilter>().sharedMesh.UploadMeshData(true);
            }
        }
        joining = null;
    }

    void Hang()
    {
        hung = true;
        if (aside == null) return;
        foreach (var d in all.Values)
        {
            if (d.joined == null) continue;
            bool off = d.tiles[0] != null && d.tiles[0].forceRenderingOff;
            foreach (var r in d.joined) r.forceRenderingOff = off;
        }
        aside.SetParent(transform, false);
    }

    void OnDestroy()
    {
        if (!hung && aside != null) Destroy(aside.gameObject);
    }

    void LateUpdate()
    {
        using var cost = Cost.Of("GatheredAfar.LateUpdate");
        if (!begun) return;
        if (!hung) Join();
        if (!hung) return;
        if (!GameClock.Reached(nextLook) || Camera.main == null) return;
        nextLook = GameClock.Next(LookEvery);
        var eye = transform.parent.InverseTransformPoint(Camera.main.transform.position);
        foreach (var d in all.Values)
        {
            if (d.joined == null) continue;
            bool gathers = GatheredSets.Gathers(d.set, eye);
            if (gathers == d.set.gathered) continue;
            d.set.gathered = gathers;
            foreach (var r in d.joined) r.enabled = gathers;
            foreach (var r in d.tiles)
                if (r != null) r.enabled = !gathers;
        }
    }
}
