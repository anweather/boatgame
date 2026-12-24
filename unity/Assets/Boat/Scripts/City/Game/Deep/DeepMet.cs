using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

// What a thrown thing, a boat or a hand meets in the city under the sea (brief 361): the rock and the houses near the eye as colliders, cooked off the main thread a piece at a time and let go again far away. One's own body is held off by the solid itself (DeepSolid), so nobody waits for these.
public sealed class DeepMet : MonoBehaviour
{
    public const float Within = 34f, Beyond = 48f, Every = 0.25f;
    public const int AtOnce = 2;

    sealed class One
    {
        public DeepReady of;
        public Mesh mesh;
        public MeshCollider collider;
        public Task cooked;
    }

    readonly List<One> all = new();
    float next;

    public int Held { get; private set; }

    public void Begin(DeepOpened opened)
    {
        foreach (var p in opened.pieces) if (p.metAt != null) all.Add(new One { of = p });
    }

    public void Round(Vector3 eye)
    {
        if (!GameClock.Reached(next)) return;
        next = GameClock.Next(Every);
        int cooking = 0;
        Held = 0;
        foreach (var o in all)
        {
            float off = DeepPicked.Off(eye, o.of.piece.lo, o.of.piece.hi);
            if (o.cooked != null && o.cooked.IsCompleted) Stands(o);
            if (off > Beyond) LetGo(o);
            else if (off < Within && o.mesh == null && cooking < AtOnce) Cooks(o);
            if (o.cooked != null) cooking++;
            if (o.collider != null) Held++;
        }
    }

    static void Cooks(One o)
    {
        o.mesh = new Mesh { name = "Deep, solid", indexFormat = o.of.metAt.Length > 65535 ? UnityEngine.Rendering.IndexFormat.UInt32 : UnityEngine.Rendering.IndexFormat.UInt16 };
        o.mesh.SetVertices(o.of.metAt);
        o.mesh.SetTriangles(o.of.metFaces, 0);
        var id = o.mesh.GetEntityId();
        o.cooked = LowWork.Run(() => Physics.BakeMesh(id, false));
    }

    void Stands(One o)
    {
        o.cooked = null;
        o.collider = new GameObject("Solid", typeof(MeshCollider)).GetComponent<MeshCollider>();
        o.collider.transform.SetParent(transform, false);
        o.collider.sharedMesh = o.mesh;
    }

    static void LetGo(One o)
    {
        if (o.mesh == null || o.cooked != null) return;
        if (o.collider != null) Destroy(o.collider.gameObject);
        Destroy(o.mesh);
        o.mesh = null;
        o.collider = null;
    }

    void OnDestroy()
    {
        foreach (var o in all)
        {
            o.cooked?.Wait();
            if (o.mesh != null) Destroy(o.mesh);
        }
    }
}
