using System.Collections.Generic;
using UnityEngine;

// The ice wall drawn (W03): its strip (IceWall.Strip, seracs between crevasses over a sea-cut notch), the brash ice at its foot (IceWall.Brash) and the surge's foam and spray at its foot (IceWall.Surge, Boat/IceSurge), the face mirrored in calm water (Boat/IceReflect), the mist's curtains before it (IceWall.Mist, thickened every few seconds by IceWall.Thick on the weather's clock), made round the eye's longitude while the eye is within IceWall.SeenFrom of it, made again after IceWall.MoveBy of sailing along it, drawn in Boat/IceWall and Boat/IceMist; the face solid near (its collider while the eye is within NearSolid), so no boat passes it, and hard (IsIce: a hull striking it or the drifting ice is holed as on rock); a calving's crack and fresh face handed to its shader (Calving); and the sea's cold share handed to the sea's shader as _IceWall every frame.
public class IceWallDrawn : MonoBehaviour
{
    public Shader shader;
    public Shader mistShader;
    public Shader reflectShader;
    public Shader surgeShader;

    public const float NearSolid = 4000f, MistEvery = 2f;

    static readonly int IceWallId = Shader.PropertyToID("_IceWall");
    static readonly int SeaHeightId = Shader.PropertyToID("_IceSeaHeight");
    readonly List<Vector3> points = new();
    readonly List<Vector2> uv = new();
    readonly List<Vector2> look = new();
    readonly List<Vector3> shelter = new();
    readonly List<int> triangles = new();
    readonly List<Color> mistColors = new();
    Mesh mesh, brash, mist, surge;
    MeshRenderer shown, brashShown, mistShown, reflectShown, surgeShown;
    MeshCollider solid;
    float middle = float.NaN, nextMist;
    int seedMade = int.MinValue;

    public static readonly HashSet<Collider> Solid = new();

    static readonly int CalveBoxId = Shader.PropertyToID("_IceCalveBox");
    static readonly int CalveStateId = Shader.PropertyToID("_IceCalveState");

    public static void Calving(float x0, float x1, float low, float top, float open, float fresh)
    {
        Shader.SetGlobalVector(CalveBoxId, new Vector4(x0, x1, low, top));
        Shader.SetGlobalVector(CalveStateId, new Vector4(open, fresh, 0f, 0f));
    }

    public static void NoCalving() => Shader.SetGlobalVector(CalveStateId, Vector4.zero);

    public static bool IsIce(Collider c) => c != null && Solid.Contains(c);

    public bool Shown => shown != null && shown.enabled;

    void Update()
    {
        using var cost = Cost.Of("IceWallDrawn.Update");
        Shader.SetGlobalVector(IceWallId, new Vector4(IceWall.Line, IceWall.ColdFrom, IceWall.ColdFull, 0f));
        var cam = Camera.main;
        if (cam == null || !FarFaces.Filled || shader == null) return;
        var at = new Vector2(cam.transform.position.x, cam.transform.position.z);
        bool near = IceWall.Near(at);
        if (shown != null)
        {
            shown.enabled = near;
            brashShown.enabled = near;
            if (mistShown != null) mistShown.enabled = near;
            if (reflectShown != null) reflectShown.enabled = near;
            if (surgeShown != null) surgeShown.enabled = near;
        }
        if (!near) return;
        if (reflectShown != null) reflectShown.sharedMaterial.SetFloat(SeaHeightId, FarFaces.SeaHeight?.Invoke() ?? 0.6f);
        int seed = FarFaces.Islands.Seed;
        float wanted = IceWall.StripMiddle(at.x, float.IsNaN(middle) ? at.x + 2f * IceWall.MoveBy : middle);
        if (wanted != middle || seed != seedMade) Make(seed, wanted);
        if (mist != null && GameClock.Reached(nextMist))
        {
            nextMist = GameClock.Time + MistEvery;
            IceWall.MistThick(seed, middle, FarFaces.WeatherNow, mistColors);
            mist.SetColors(mistColors);
        }
        bool solidNow = IceWall.Off(seed, at) < NearSolid;
        if (solid.enabled != solidNow)
        {
            solid.sharedMesh = solidNow ? mesh : null;
            solid.enabled = solidNow;
        }
    }

    MeshRenderer Child(string name, Mesh drawn, Shader with)
    {
        var go = new GameObject(name);
        go.transform.SetParent(transform, false);
        go.AddComponent<MeshFilter>().sharedMesh = drawn;
        var r = go.AddComponent<MeshRenderer>();
        r.sharedMaterial = new Material(with);
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        return r;
    }

    void Make(int seed, float at)
    {
        if (mesh == null)
        {
            mesh = new Mesh { name = "Ice wall", indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 };
            shown = Child("Ice wall", mesh, shader);
            solid = shown.gameObject.AddComponent<MeshCollider>();
            solid.enabled = false;
            Solid.Add(solid);
            brash = new Mesh { name = "Brash ice", indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 };
            brashShown = Child("Brash ice", brash, shader);
            if (reflectShader != null) reflectShown = Child("Ice wall mirrored", mesh, reflectShader);
            if (surgeShader != null)
            {
                surge = new Mesh { name = "Ice surge", indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 };
                surgeShown = Child("Ice surge", surge, surgeShader);
            }
            if (mistShader != null)
            {
                mist = new Mesh { name = "Ice mist", indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 };
                mist.MarkDynamic();
                mistShown = Child("Ice mist", mist, mistShader);
            }
        }
        var bounds = new Bounds(new Vector3(at, 0f, IceWall.Line), new Vector3(2f * IceWall.Span, 1400f, 4000f));
        IceWall.Strip(seed, at, points, uv, look, triangles);
        IceWall.Shelter(points, shelter);
        Fill(mesh, bounds);
        IceWall.Brash(seed, at, points, uv, look, triangles);
        shelter.Clear();
        for (int i = 0; i < points.Count; i++) shelter.Add(Vector3.zero);
        Fill(brash, bounds);
        if (surge != null)
        {
            IceWall.Surge(seed, at, points, uv, triangles);
            surge.Clear();
            surge.SetVertices(points);
            surge.SetUVs(0, uv);
            surge.SetTriangles(triangles, 0);
            surge.bounds = bounds;
        }
        if (mist != null)
        {
            IceWall.Mist(seed, at, points, uv, triangles);
            mist.Clear();
            mist.SetVertices(points);
            mist.SetUVs(0, uv);
            IceWall.MistThick(seed, at, FarFaces.WeatherNow, mistColors);
            mist.SetColors(mistColors);
            mist.SetTriangles(triangles, 0);
            mist.bounds = bounds;
            nextMist = GameClock.Time + MistEvery;
        }
        if (solid.enabled) { solid.sharedMesh = null; solid.sharedMesh = mesh; }
        middle = at;
        seedMade = seed;
    }

    void OnDestroy()
    {
        if (solid != null) Solid.Remove(solid);
    }

    void Fill(Mesh into, Bounds bounds)
    {
        into.Clear();
        into.SetVertices(points);
        into.SetUVs(0, uv);
        into.SetUVs(1, look);
        into.SetUVs(2, shelter);
        into.SetTriangles(triangles, 0);
        into.RecalculateNormals();
        into.bounds = bounds;
    }
}
