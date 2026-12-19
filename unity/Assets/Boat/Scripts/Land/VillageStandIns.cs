using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// The village's stand-ins by distance (F50, D53, VillageLevels): once the village is laid (Make), its kit parts are merged by look, a mesh a material (and its shadows), into one LODGroup about its fire: whole (every part) to VillageLevels.WholeTo, plain (the big parts, a round one as a prism) to PlainTo, the block (each hut a wall and a cone of thatch, the shelter, the dock's boards, the clearing; laid by the same calls as the whole) to BlockTo, and the shrine's switches on the hill top (apart) merged by look but drawn at every distance as before, each handed over by a dithered cross-fade over FadeSeconds; the thatch (BuildingKit's roofs, drawn many at a time) is frayed through the plain and cross-fades to a plain cone at RoofsWholeTo, let go at BlockTo, by the dither bands it is given (BandRoofs). The parts keep their objects and solids, their renderers turned off; the fire's glow and smoke, the flames, and what is hung on the game post later stay their own. Off (and -no-village-standins), the village draws as before (Village.Unmerged); turned Off in play, the parts are drawn again in the one LODGroup as before and the thatch to 600 m (Switch), for a picture before. The starting village drawn anew (C149, Village.HomesDrawn) is in the whole level only; its plain and its block are each home's block (its walls a box, its roof hipped, in the reed of the round huts' walls).
[DefaultExecutionOrder(200)]
public class VillageStandIns : MonoBehaviour
{
    public const string Named = "Stand-ins";

    LODGroup group;
    Vector3 middle;
    float size = 1f, roofs = 1f, shown = 1f, keptFov = -1f, keptBias = -1f;
    bool off;
    readonly List<Renderer> whole = new(), plain = new(), block = new(), apartDrawn = new(), parts = new(), grouped = new();

    public int Parts { get; private set; }
    public int WholeTriangles { get; private set; }
    public int PlainTriangles { get; private set; }
    public int BlockTriangles { get; private set; }
    public IReadOnlyList<Renderer> Whole => whole;
    public IReadOnlyList<Renderer> Plain => plain;
    public IReadOnlyList<Renderer> Block => block;
    public LODGroup Group => group;
    public Vector3 Middle => transform.TransformPoint(middle);

    public static VillageStandIns Make(Village village, IReadOnlyList<Transform> leftOut, IReadOnlyList<Transform> apart, IReadOnlyDictionary<Material, VillageLevels.Shape> blocks, Vector3 fire, Transform wholeOnly = null, IReadOnlyDictionary<Material, VillageLevels.Shape> plainToo = null)
    {
        var s = village.gameObject.AddComponent<VillageStandIns>();
        s.Build(leftOut, apart, blocks, fire, wholeOnly, plainToo);
        return s;
    }

    static bool Under(Transform t, IReadOnlyList<Transform> roots)
    {
        foreach (var root in roots)
            if (root != null && t.IsChildOf(root)) return true;
        return false;
    }

    void Build(IReadOnlyList<Transform> leftOut, IReadOnlyList<Transform> apart, IReadOnlyDictionary<Material, VillageLevels.Shape> blocks, Vector3 fire, Transform wholeOnly, IReadOnlyDictionary<Material, VillageLevels.Shape> plainToo)
    {
        var root = new GameObject(Named).transform;
        root.SetParent(transform, false);
        var toLocal = transform.worldToLocalMatrix;
        var wholeParts = new Dictionary<(Material, ShadowCastingMode), List<CombineInstance>>();
        var plainParts = new Dictionary<(Material, ShadowCastingMode), (VillageLevels.Shape squared, List<CombineInstance> kept)>();
        var alone = new Dictionary<(Material, ShadowCastingMode), List<CombineInstance>>();
        var names = new Dictionary<(Material, ShadowCastingMode), string>();
        var merged = new List<MeshRenderer>();
        foreach (var r in GetComponentsInChildren<MeshRenderer>())
        {
            if (Under(r.transform, leftOut)) continue;
            if (!r.TryGetComponent<MeshFilter>(out var f) || f.sharedMesh == null || r.sharedMaterial == null) continue;
            var key = (r.sharedMaterial, r.shadowCastingMode);
            var at = toLocal * r.localToWorldMatrix;
            names.TryAdd(key, r.name);
            merged.Add(r);
            if (Under(r.transform, apart))
            {
                if (!alone.TryGetValue(key, out var own)) alone[key] = own = new List<CombineInstance>();
                own.Add(new CombineInstance { mesh = f.sharedMesh, transform = at });
                continue;
            }
            grouped.Add(r);
            if (!wholeParts.TryGetValue(key, out var list)) wholeParts[key] = list = new List<CombineInstance>();
            list.Add(new CombineInstance { mesh = f.sharedMesh, transform = at });
            if (wholeOnly != null && r.transform.IsChildOf(wholeOnly)) continue;
            if (!plainParts.TryGetValue(key, out var p)) plainParts[key] = p = (new VillageLevels.Shape(), new List<CombineInstance>());
            Squared(f.sharedMesh, at, p.squared, p.kept);
        }
        foreach (var kv in alone)
            apartDrawn.Add(Drawn(root, $"{names[kv.Key]} ({kv.Key.Item1.name}), apart", Combined($"Village, apart, {kv.Key.Item1.name}", kv.Value), kv.Key.Item1, kv.Key.Item2));
        foreach (var kv in wholeParts)
        {
            var mesh = Combined($"Village, whole, {kv.Key.Item1.name}", kv.Value);
            whole.Add(Drawn(root, $"{names[kv.Key]} ({kv.Key.Item1.name}), whole", mesh, kv.Key.Item1, kv.Key.Item2));
            WholeTriangles += Count(mesh);
        }
        foreach (var kv in plainParts)
        {
            var parts = new List<CombineInstance>(kv.Value.kept);
            if (kv.Value.squared.Triangles > 0) parts.Add(new CombineInstance { mesh = Filled(kv.Value.squared, "squared"), transform = Matrix4x4.identity });
            if (parts.Count == 0) continue;
            var mesh = Combined($"Village, plain, {kv.Key.Item1.name}", parts);
            plain.Add(Drawn(root, $"{names[kv.Key]} ({kv.Key.Item1.name}), plain", mesh, kv.Key.Item1, kv.Key.Item2));
            PlainTriangles += Count(mesh);
        }
        if (plainToo != null)
            foreach (var kv in plainToo)
            {
                if (kv.Value.Triangles == 0) continue;
                var local = Local(kv.Value, toLocal);
                plain.Add(Drawn(root, $"{kv.Key.name}, plain as its block", Filled(local, $"plain, {kv.Key.name}"), kv.Key, ShadowCastingMode.Off));
                PlainTriangles += local.Triangles;
            }
        foreach (var kv in blocks)
        {
            if (kv.Value.Triangles == 0) continue;
            var local = Local(kv.Value, toLocal);
            var mesh = Filled(local, $"block, {kv.Key.name}");
            block.Add(Drawn(root, $"{FirstOf(names, kv.Key)} ({kv.Key.name}), block", mesh, kv.Key, ShadowCastingMode.Off));
            BlockTriangles += local.Triangles;
        }
        foreach (var r in merged) r.enabled = false;
        parts.AddRange(merged);
        Parts = merged.Count;
        middle = transform.InverseTransformPoint(fire);
        size = VillageLevels.GroupSize;
        group = GetComponent<LODGroup>();
        if (group == null) group = gameObject.AddComponent<LODGroup>();
        group.fadeMode = LODFadeMode.CrossFade;
        group.animateCrossFading = true;
        LODGroup.crossFadeAnimationDuration = VillageLevels.FadeSeconds;
        FollowTheView();
    }

    static VillageLevels.Shape Local(VillageLevels.Shape world, Matrix4x4 toLocal)
    {
        var local = new VillageLevels.Shape();
        for (int i = 0; i < world.vertices.Count; i++)
        {
            local.vertices.Add(toLocal.MultiplyPoint3x4(world.vertices[i]));
            local.normals.Add(toLocal.MultiplyVector(world.normals[i]).normalized);
            local.uvs.Add(world.uvs[i]);
        }
        local.triangles.AddRange(world.triangles);
        return local;
    }

    static void Squared(Mesh mesh, Matrix4x4 at, VillageLevels.Shape into, List<CombineInstance> kept)
    {
        var b = mesh.bounds;
        var x = at.MultiplyVector(new Vector3(b.extents.x, 0f, 0f));
        var y = at.MultiplyVector(new Vector3(0f, b.extents.y, 0f));
        var z = at.MultiplyVector(new Vector3(0f, 0f, b.extents.z));
        if (!VillageLevels.Kept(new Vector3(x.magnitude, y.magnitude, z.magnitude) * 2f)) return;
        var centre = at.MultiplyPoint3x4(b.center);
        switch (mesh.name)
        {
            case "Cylinder":
                into.Round(centre - y, centre + y, x, z, VillageLevels.SidesFor(Mathf.Max(x.magnitude, z.magnitude)));
                break;
            case "Cube":
            case "Sphere":
                into.Box(centre, x, y, z);
                break;
            default:
                kept.Add(new CombineInstance { mesh = mesh, transform = at });
                break;
        }
    }

    static string FirstOf(Dictionary<(Material, ShadowCastingMode), string> names, Material look)
    {
        foreach (var kv in names)
            if (kv.Key.Item1 == look) return kv.Value;
        return look.name;
    }

    static int Count(Mesh m)
    {
        long n = 0;
        for (int i = 0; i < m.subMeshCount; i++) n += m.GetIndexCount(i);
        return (int)(n / 3);
    }

    static Mesh Combined(string name, List<CombineInstance> parts)
    {
        var mesh = new Mesh { name = name, hideFlags = HideFlags.DontSave, indexFormat = IndexFormat.UInt32 };
        mesh.CombineMeshes(parts.ToArray(), true, true);
        mesh.RecalculateBounds();
        foreach (var p in parts)
            if (p.mesh != null && p.mesh.name.StartsWith("Village, ")) Destroy(p.mesh);
        return mesh;
    }

    static Mesh Filled(VillageLevels.Shape s, string name)
    {
        var mesh = new Mesh { name = "Village, " + name, hideFlags = HideFlags.DontSave, indexFormat = IndexFormat.UInt32 };
        mesh.SetVertices(s.vertices);
        mesh.SetNormals(s.normals);
        mesh.SetUVs(0, s.uvs);
        mesh.SetTriangles(s.triangles, 0);
        mesh.RecalculateBounds();
        mesh.RecalculateTangents();
        return mesh;
    }

    static MeshRenderer Drawn(Transform root, string name, Mesh mesh, Material look, ShadowCastingMode shadows)
    {
        var go = new GameObject(name);
        go.transform.SetParent(root, false);
        go.AddComponent<MeshFilter>().sharedMesh = mesh;
        var r = go.AddComponent<MeshRenderer>();
        r.sharedMaterial = look;
        r.shadowCastingMode = shadows;
        return r;
    }

    void OnDestroy()
    {
        foreach (var list in new[] { whole, plain, block, apartDrawn })
            foreach (var r in list)
                if (r != null && r.TryGetComponent<MeshFilter>(out var f) && f.sharedMesh != null) Destroy(f.sharedMesh);
    }

    void LateUpdate()
    {
        using var cost = Cost.Of("VillageStandIns.LateUpdate");
        var cam = Camera.main;
        if (group == null || cam == null) return;
        if (VillageLevels.Off != off) Switch(VillageLevels.Off);
        if (off) return;
        FollowTheView();
        float away = Vector3.Distance(cam.transform.position, Middle);
        roofs = VillageLevels.Toward(roofs, VillageLevels.RoofsWhole(away), GameClock.Step);
        shown = VillageLevels.Toward(shown, away < VillageLevels.BlockTo, GameClock.Step);
        if (BuildingKit.Instance != null) BuildingKit.Instance.BandRoofs(VillageLevels.WholeRoofs(shown, roofs), VillageLevels.PlainRoofs(shown, roofs));
    }

    void Switch(bool on)
    {
        off = on;
        foreach (var r in parts) if (r != null) r.enabled = off;
        foreach (var list in new[] { whole, plain, block, apartDrawn })
            foreach (var r in list) if (r != null) r.enabled = !off;
        keptFov = -1f;
        roofs = shown = 1f;
        if (off)
        {
            group.fadeMode = LODFadeMode.None;
            group.SetLODs(new[] { new LOD(VillageLevels.UnmergedLeast, grouped.ToArray()) });
            group.RecalculateBounds();
            if (BuildingKit.Instance != null) BuildingKit.Instance.UnbandRoofs();
        }
        else
        {
            group.fadeMode = LODFadeMode.CrossFade;
            group.animateCrossFading = true;
        }
    }

    void FollowTheView()
    {
        var cam = Camera.main;
        float fov = cam != null ? cam.fieldOfView : 60f, bias = QualitySettings.lodBias;
        if (Mathf.Abs(fov - keptFov) < 0.5f && Mathf.Abs(bias - keptBias) < 0.01f) return;
        keptFov = fov;
        keptBias = bias;
        float wholeTo = VillageLevels.Share(size, VillageLevels.WholeTo, fov, bias);
        float plainTo = Mathf.Min(VillageLevels.Share(size, VillageLevels.PlainTo, fov, bias), wholeTo * VillageLevels.Below);
        float blockTo = Mathf.Min(VillageLevels.Share(size, VillageLevels.BlockTo, fov, bias), plainTo * VillageLevels.Below);
        group.SetLODs(new[]
        {
            new LOD(wholeTo, whole.ToArray()),
            new LOD(plainTo, plain.ToArray()),
            new LOD(blockTo, block.ToArray()),
        });
        group.localReferencePoint = middle;
        group.size = size;
    }
}
