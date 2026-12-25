using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Rendering;

// The town in the caps' grass round the eye in play: the test grounds' own blades (TestGroundBlades) by the town's ground, shaped on a worker each time the eye has gone a few metres and handed over whole, so no frame waits for them.
public sealed class CapTownGrass : MonoBehaviour
{
    public const float Reach = 34f, Moved = 3f, Sleeps = 60f;
    public const string BladesLook = "CapTown/Town blades";
    static readonly int LookId = Shader.PropertyToID("_BaseMap");

    sealed class Shape
    {
        public Vector2 at;
        public Vector3[] vertices, normals;
        public Vector2[] uvs;
        public int[] triangles;
    }

    Mesh mesh;
    Texture2D palette;
    MeshRenderer drawn;
    Task<Shape> making;
    Vector2 madeAt = new(float.MaxValue, float.MaxValue);

    void Awake()
    {
        var go = new GameObject("Grass round the eye", typeof(MeshFilter), typeof(MeshRenderer));
        go.transform.SetParent(transform, false);
        mesh = new Mesh { name = "Town grass", indexFormat = IndexFormat.UInt32 };
        mesh.MarkDynamic();
        go.GetComponent<MeshFilter>().sharedMesh = mesh;
        drawn = go.GetComponent<MeshRenderer>();
        drawn.sharedMaterial = Resources.Load<Material>(BladesLook);
        drawn.shadowCastingMode = ShadowCastingMode.Off;
        palette = TestGroundGrass.Palette();
        var block = new MaterialPropertyBlock();
        block.SetTexture(LookId, palette);
        drawn.SetPropertyBlock(block);
    }

    static Shape Shaped(Vector2 at)
    {
        var town = CapTownGround.The;
        var s = new Shape { at = at };
        TestGroundBlades.Shaped(TestGroundBlades.Around(at, Reach, town.ground, (x, z, _) => town.TurfAt(x, z)), out s.vertices, out s.normals, out s.uvs, out s.triangles);
        return s;
    }

    public void Round(Vector3 eye)
    {
        var local = transform.InverseTransformPoint(eye);
        var at = new Vector2(local.x, local.z);
        if (making != null)
        {
            if (!making.IsCompleted) return;
            if (!making.IsFaulted) Hand(making.Result);
            else Debug.LogException(making.Exception);
            making = null;
        }
        if (Vector2.Distance(at, madeAt) <= Moved || at.x < -Sleeps || at.y < -Sleeps || at.x > CapLandingGround.Span + Sleeps || at.y > CapLandingGround.Span + Sleeps) return;
        madeAt = at;
        making = LowWork.Run(() => Shaped(at));
    }

    void Hand(Shape s)
    {
        mesh.Clear();
        mesh.SetVertices(s.vertices);
        mesh.SetNormals(s.normals);
        mesh.SetUVs(0, s.uvs);
        mesh.SetTriangles(s.triangles, 0);
        mesh.RecalculateBounds();
    }

    void OnDestroy()
    {
        Destroy(mesh);
        Destroy(palette);
    }
}
