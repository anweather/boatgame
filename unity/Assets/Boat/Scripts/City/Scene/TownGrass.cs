using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Rendering;

// A kept town's grass round the eye in play, as the town in the caps has it (CapTownGrass): the test grounds' own blades by the town's ground (TownLand), shaped on a worker each time the eye has gone a few metres and handed over whole, so no frame waits for them.
public sealed class TownGrass : MonoBehaviour
{
    public const float Reach = 34f, Moved = 3f, Sleeps = 60f;
    static readonly int LookId = Shader.PropertyToID("_BaseMap");

    sealed class Shape
    {
        public Vector3[] vertices, normals;
        public Vector2[] uvs;
        public int[] triangles;
    }

    TownLand land;
    Mesh mesh;
    Texture2D palette;
    Task<Shape> making;
    Vector2 madeAt = new(float.MaxValue, float.MaxValue);

    public void On(TownLand ground, Material blades)
    {
        land = ground;
        var go = new GameObject("Grass round the eye", typeof(MeshFilter), typeof(MeshRenderer));
        go.transform.SetParent(transform, false);
        mesh = new Mesh { name = "Town grass", indexFormat = IndexFormat.UInt32 };
        mesh.MarkDynamic();
        go.GetComponent<MeshFilter>().sharedMesh = mesh;
        var drawn = go.GetComponent<MeshRenderer>();
        drawn.sharedMaterial = blades;
        drawn.shadowCastingMode = ShadowCastingMode.Off;
        palette = TestGroundGrass.Palette();
        var block = new MaterialPropertyBlock();
        block.SetTexture(LookId, palette);
        drawn.SetPropertyBlock(block);
    }

    static Shape Shaped(TownLand land, Vector2 at)
    {
        var s = new Shape();
        TestGroundBlades.Shaped(TestGroundBlades.Around(at, Reach, land, (x, z, _) => land.TurfAt(x, z)), out s.vertices, out s.normals, out s.uvs, out s.triangles);
        return s;
    }

    public void Round(Vector3 eye)
    {
        if (land == null) return;
        var local = transform.InverseTransformPoint(eye);
        var at = new Vector2(local.x, local.z);
        if (making != null)
        {
            if (!making.IsCompleted) return;
            if (!making.IsFaulted) Hand(making.Result);
            else Debug.LogException(making.Exception);
            making = null;
        }
        if (Vector2.Distance(at, madeAt) <= Moved || land.Within(at.x, at.y) < -Sleeps) return;
        madeAt = at;
        var on = land;
        making = LowWork.Run(() => Shaped(on, at));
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
