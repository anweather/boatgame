using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Rendering;

// The town in the caps laid in the played world from its plain shapes (CapTownMade), a little each frame, the nearest first: its ground in pieces in the test ground's own look, each cell of its shapes by distance (whole; the rooms' insides only near; the plain shapes in one paletted draw; its skyline), what glows told so in every level, everything a body meets a collider cooked off the main thread, and its people by the hour. It stands with its own metres' corner at this transform.
public sealed class CapTownLaid : MonoBehaviour
{
    public const float NearTo = 110f, RoomsTo = 62f, GroundNearTo = 90f, GroundFarTo = 2600f;
    public const string GroundLook = "CapTown/Town ground";
    static readonly int GlowId = Shader.PropertyToID("_KitGlow"), LookId = Shader.PropertyToID("_BaseMap"), PlaceId = Shader.PropertyToID("_TestGroundPlace"), TroddenId = Shader.PropertyToID("_TestGroundTrodden"), WetId = Shader.PropertyToID("_TestGroundWet");

    readonly List<Object> made = new();
    readonly Dictionary<CapHour, CapFolkShown> folk = new();
    readonly List<(Mesh mesh, Transform on, Task cooked)> cooking = new();
    Texture2D look;
    Material ground;
    CapTownGrass grass;

    public bool Done { get; private set; }
    public int Solids { get; private set; }
    public int SolidsWanted { get; private set; }
    public CapHour Hour { get; private set; }

    static Vector3 Flat(Vector3 p) => new(p.x, 0f, p.z);

    public IEnumerable<int> Laying(CapTownMade town, Vector3 eye)
    {
        eye = transform.InverseTransformPoint(eye);
        Shader.SetGlobalVector(PlaceId, transform.position);
        Shader.SetGlobalFloat(TroddenId, 1f);
        Shader.SetGlobalFloat(WetId, 1f);
        CapTownShown.Show(town.light, transform.position);
        Look();
        yield return 0;
        SolidsWanted = town.ground.Count + town.cells.Count(c => c.solidTriangles.Length > 0);
        foreach (var p in town.ground.OrderBy(p => (Flat(p.foot) - Flat(eye)).sqrMagnitude))
        {
            Ground(p);
            yield return 1;
        }
        var near = town.cells.OrderBy(c => (Flat(c.foot) - Flat(eye)).sqrMagnitude).ToList();
        foreach (var c in near)
        {
            if (c.solidTriangles.Length > 0) Solid(c);
            yield return 2;
        }
        foreach (var c in near)
            foreach (int _ in Cell(c)) yield return 3;
        foreach (var (hour, people) in town.folk)
        {
            var shown = folk[hour] = CapFolkShown.In(transform, "Folk at " + hour);
            shown.gameObject.SetActive(hour == Hour);
            foreach (int _ in shown.Laying(people)) yield return 4;
        }
        grass = new GameObject("Grass").AddComponent<CapTownGrass>();
        grass.transform.SetParent(transform, false);
        while (cooking.Count > 0) yield return 5;
        Done = true;
    }

    public void Round(Vector3 eye)
    {
        if (grass != null) grass.Round(eye);
    }

    public void Cooked()
    {
        for (int i = cooking.Count - 1; i >= 0; i--)
        {
            var (mesh, on, cooked) = cooking[i];
            if (!cooked.IsCompleted) continue;
            cooking.RemoveAt(i);
            on.gameObject.AddComponent<MeshCollider>().sharedMesh = mesh;
            Solids++;
        }
    }

    public void At(CapHour hour)
    {
        if (hour == Hour) return;
        Hour = hour;
        foreach (var (h, shown) in folk) shown.gameObject.SetActive(h == hour);
    }

    void Look()
    {
        var town = CapTownGround.The;
        look = new Texture2D(town.across, town.across, TextureFormat.RGBA32, true) { name = "The town in the caps' ground", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Trilinear, anisoLevel = 8 };
        look.SetPixels32(town.colours);
        look.Apply(true, true);
        made.Add(look);
        ground = new Material(Resources.Load<Material>(GroundLook)) { name = "The town in the caps' ground" };
        ground.SetTexture(LookId, look);
        made.Add(ground);
    }

    Mesh Meshed(string name, Vector3[] vertices, Vector3[] normals, Vector2[] uvs, int[] triangles)
    {
        var m = new Mesh { name = name, indexFormat = vertices.Length > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16 };
        m.SetVertices(vertices);
        if (normals != null) m.SetNormals(normals);
        if (uvs != null) m.SetUVs(0, uvs);
        m.SetTriangles(triangles, 0);
        m.RecalculateBounds();
        made.Add(m);
        return m;
    }

    Transform At(string name, Vector3 foot)
    {
        var at = new GameObject(name).transform;
        at.SetParent(transform, false);
        at.localPosition = foot;
        return at;
    }

    void Ground(CapTownGround.CapTownPiece p)
    {
        var at = At("Ground", p.foot);
        var levels = new List<Renderer[]>();
        foreach (var triangles in new[] { p.near, p.far })
        {
            var drawn = new GameObject(levels.Count == 0 ? "Near" : "Far", typeof(MeshFilter), typeof(MeshRenderer));
            drawn.transform.SetParent(at, false);
            var mesh = Meshed("Town ground", p.vertices, p.normals, p.uvs, triangles);
            drawn.GetComponent<MeshFilter>().sharedMesh = mesh;
            var r = drawn.GetComponent<MeshRenderer>();
            r.sharedMaterial = ground;
            if (levels.Count == 0) Cook(mesh, at);
            else r.shadowCastingMode = ShadowCastingMode.Off;
            levels.Add(new Renderer[] { r });
        }
        KitLevels.Set(at.gameObject.AddComponent<LODGroup>(), levels.ToArray(), new[] { GroundNearTo, GroundFarTo });
    }

    void Solid(CapTownMade.CapTownCell c)
    {
        var mesh = Meshed("Town, solid", c.solid, null, null, c.solidTriangles);
        Cook(mesh, At("Solid " + c.at.x + "," + c.at.y, c.foot));
        c.solid = null;
        c.solidTriangles = System.Array.Empty<int>();
    }

    void Cook(Mesh mesh, Transform on)
    {
        var id = mesh.GetEntityId();
        cooking.Add((mesh, on, LowWork.Run(() => Physics.BakeMesh(id, false))));
    }

    IEnumerable<int> Cell(CapTownMade.CapTownCell c)
    {
        var at = At("Cell " + c.at.x + "," + c.at.y, c.foot);
        var whole = new List<Renderer>();
        foreach (var s in c.near)
        {
            Skin(at, s, whole, true);
            yield return whole.Count;
        }
        foreach (var s in c.glows) Skin(at, s, whole, false);
        var glows = new List<Renderer>();
        foreach (var s in c.farGlows) Skin(at, s, glows, false);
        yield return whole.Count;
        var levels = new List<Renderer[]>();
        var to = new List<float>();
        void Level(IEnumerable<Renderer> shown, float till)
        {
            var kept = shown.Where(r => r != null).ToArray();
            if (kept.Length == 0) return;
            levels.Add(kept);
            to.Add(till);
        }
        Level(whole, NearTo);
        Level(glows.Append(Plain(at, "Plain", c.plain)), QuarterPieces.MiddleTo);
        yield return whole.Count;
        Level(glows.Append(Plain(at, "Skyline", c.skyline)), QuarterPieces.SkylineTo);
        if (levels.Count > 0) KitLevels.Set(at.gameObject.AddComponent<LODGroup>(), levels.ToArray(), to.ToArray());
        yield return whole.Count;
        if (c.rooms.Count > 0)
        {
            var within = At("Rooms " + c.at.x + "," + c.at.y, c.foot);
            var rooms = new List<Renderer>();
            foreach (var s in c.rooms)
            {
                Skin(within, s, rooms, false);
                yield return rooms.Count;
            }
            KitLevels.Set(within.gameObject.AddComponent<LODGroup>(), new[] { rooms.ToArray() }, new[] { RoomsTo });
        }
        c.near.Clear();
        c.rooms.Clear();
        c.glows.Clear();
        c.farGlows.Clear();
        c.plain = c.skyline = null;
    }

    void Skin(Transform at, KitMesh.Skin s, List<Renderer> into, bool shades)
    {
        var r = KitDrawn.Skin(at, "Town", s, false);
        if (r == null) return;
        r.shadowCastingMode = shades ? ShadowCastingMode.On : ShadowCastingMode.Off;
        var mesh = r.GetComponent<MeshFilter>().sharedMesh;
        mesh.UploadMeshData(true);
        made.Add(mesh);
        var glow = CapTownLight.GlowOf(s.look);
        if (glow != Vector2.zero)
        {
            var block = new MaterialPropertyBlock();
            block.SetVector(GlowId, glow);
            r.SetPropertyBlock(block);
        }
        into.Add(r);
    }

    Renderer Plain(Transform at, string name, KitMesh shapes)
    {
        var r = shapes == null ? null : KitDrawn.Paletted(at, name, shapes);
        if (r == null) return null;
        r.shadowCastingMode = ShadowCastingMode.On;
        var mesh = r.GetComponent<MeshFilter>().sharedMesh;
        mesh.UploadMeshData(true);
        made.Add(mesh);
        return r;
    }

    void OnDestroy()
    {
        CapTownShown.Hide();
        Shader.SetGlobalVector(PlaceId, Vector4.zero);
        Shader.SetGlobalFloat(TroddenId, 0f);
        Shader.SetGlobalFloat(WetId, 0f);
        foreach (var o in made) if (o != null) Destroy(o);
    }
}
