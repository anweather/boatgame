using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Rendering;

// Any kept town (TownKept) laid in the played world a little each frame, the nearest first: its ground in pieces in the test ground's own look, what a body meets of each cell a collider cooked off the main thread, each cell of its shapes by distance (whole with its straw fringed, then bare; its rooms' insides only near; its plain shapes in one paletted draw; its skyline), what glows told how brightly by the place's own numbers, its people by the hour, the grass round the eye, its stones and trees; its lamps, lids and nearest rooms handed to the shaders. It stands with the place's own corner at this transform, the place's sea at the world's.
public sealed class TownLaid : MonoBehaviour
{
    public const float NearTo = 110f, FringeTo = 70f, RoomsTo = 62f, GroundNearTo = 90f, GroundFarTo = 2600f;
    public const string GroundLook = "CapTown/Town ground", BladesLook = "CapTown/Town blades";
    static readonly int GlowId = Shader.PropertyToID("_KitGlow"), LookId = Shader.PropertyToID("_BaseMap"), LitId = Shader.PropertyToID("_Glow"), PlaceId = Shader.PropertyToID("_TestGroundPlace"), TroddenId = Shader.PropertyToID("_TestGroundTrodden"), WetId = Shader.PropertyToID("_TestGroundWet");

    readonly List<Object> made = new();
    readonly TownFolkShown[] folk = new TownFolkShown[TownKept.Hours];
    readonly List<(Mesh mesh, Transform on, Task cooked)> cooking = new();
    TownLamps lamps;
    TownGrass grass;
    Material ground, blades;
    Texture2D straw;

    public bool Done { get; private set; }
    public int Solids { get; private set; }
    public int Hour { get; private set; }

    static Vector3 Flat(Vector3 p) => new(p.x, 0f, p.z);

    public IEnumerable<int> Laying(TownKept town, TownFolkMade[] people, Vector3 eye)
    {
        eye = transform.InverseTransformPoint(eye);
        Shader.SetGlobalVector(PlaceId, transform.position);
        Shader.SetGlobalFloat(TroddenId, 1f);
        Shader.SetGlobalFloat(WetId, 1f);
        lamps = town.lamps;
        CanopyLight.Show(lamps.canopies, lamps.lamps, lamps.grid, transform.position, TownLamps.LeastOpen);
        Looks(town.land);
        yield return 0;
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
        for (int h = 0; h < folk.Length; h++)
        {
            folk[h] = new GameObject("Folk at " + (PlaceHour)h).AddComponent<TownFolkShown>();
            folk[h].transform.SetParent(transform, false);
            folk[h].gameObject.SetActive(h == Hour);
            foreach (int _ in folk[h].Laying(people[h])) yield return 4;
        }
        grass = new GameObject("Grass").AddComponent<TownGrass>();
        grass.transform.SetParent(transform, false);
        grass.On(town.land, blades);
        yield return 5;
        Scattered(town.land);
        while (cooking.Count > 0) yield return 6;
        Done = true;
    }

    public void Round(Vector3 eye)
    {
        if (grass != null) grass.Round(eye);
    }

    public void Lit(Vector3 eye, float fire, float lamp)
    {
        if (lamps == null) return;
        var near = new TownNear(lamps.rooms, transform.position, eye, IndoorLight.Rooms, fire, lamp);
        IndoorLight.Lit(near.at, near.size, near.door, near.doorTwo, near.fires, near.lamps, near.Count);
        CanopyLight.Near(near.boxes, near.halves);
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

    public void At(int hour)
    {
        if (hour == Hour) return;
        Hour = hour;
        for (int h = 0; h < folk.Length; h++)
            if (folk[h] != null) folk[h].gameObject.SetActive(h == hour);
    }

    void Looks(TownLand land)
    {
        var look = new Texture2D(land.across, land.along, TextureFormat.RGBA32, true) { name = "The town's ground", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Trilinear, anisoLevel = 8 };
        look.SetPixels32(land.colours);
        look.Apply(true, true);
        ground = new Material(Resources.Load<Material>(GroundLook)) { name = "The town's ground" };
        ground.SetTexture(LookId, look);
        blades = Resources.Load<Material>(BladesLook);
        straw = TestGroundScattered.Straw();
        made.Add(look);
        made.Add(ground);
        made.Add(straw);
    }

    void Scattered(TownLand land)
    {
        TestGrounds.Stand(land);
        var go = new GameObject("Stones and trees");
        go.SetActive(false);
        go.transform.SetParent(transform, false);
        var s = go.AddComponent<TestGroundScattered>();
        s.stones = new Material(Resources.Load<Material>(GroundLook)) { name = "The town's stones" };
        s.tufts = blades;
        s.bark = new Material(Resources.Load<Material>(GroundLook)) { name = "The town's bark" };
        s.bark.SetFloat(LitId, 0f);
        made.Add(s.stones);
        made.Add(s.bark);
        go.SetActive(true);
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

    void Ground(TownLand.Piece p)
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

    void Solid(TownCell c)
    {
        Cook(Meshed("Town, solid", c.solid, null, null, c.solidTriangles), At("Solid " + c.at.x + "," + c.at.y, c.foot));
        c.solid = System.Array.Empty<Vector3>();
        c.solidTriangles = System.Array.Empty<int>();
    }

    void Cook(Mesh mesh, Transform on)
    {
        var id = mesh.GetEntityId();
        cooking.Add((mesh, on, LowWork.Run(() => Physics.BakeMesh(id, false))));
    }

    IEnumerable<int> Cell(TownCell c)
    {
        var at = At("Cell " + c.at.x + "," + c.at.y, c.foot);
        List<Renderer> whole = new(), far = new(), rooms = new();
        foreach (var s in c.Of(TownPart.Near))
        {
            Skin(at, s, whole, true);
            yield return whole.Count;
        }
        foreach (var s in c.Of(TownPart.Glows)) Skin(at, s, whole, false);
        foreach (var s in c.Of(TownPart.FarGlows)) Skin(at, s, far, false);
        var levels = new List<Renderer[]>();
        var to = new List<float>();
        void Level(IEnumerable<Renderer> shown, float till)
        {
            var kept = shown.Where(r => r != null).ToArray();
            if (kept.Length == 0) return;
            levels.Add(kept);
            to.Add(till);
        }
        var fringe = Straw(at, c.Of(TownPart.Fringe));
        yield return whole.Count;
        if (fringe.Count > 0) Level(whole.Concat(fringe), FringeTo);
        Level(whole.Concat(Straw(at, c.Of(TownPart.Bare))), NearTo);
        yield return whole.Count;
        Level(far.Append(Plain(at, "Plain", c.Of(TownPart.Plain))), QuarterPieces.MiddleTo);
        yield return whole.Count;
        Level(far.Append(Plain(at, "Skyline", c.Of(TownPart.Skyline))), QuarterPieces.SkylineTo);
        if (levels.Count > 0) KitLevels.Set(at.gameObject.AddComponent<LODGroup>(), levels.ToArray(), to.ToArray());
        yield return whole.Count;
        if (c.Of(TownPart.Rooms).Count > 0)
        {
            var within = At("Rooms " + c.at.x + "," + c.at.y, c.foot);
            foreach (var s in c.Of(TownPart.Rooms))
            {
                Skin(within, s, rooms, false);
                yield return rooms.Count;
            }
            KitLevels.Set(within.gameObject.AddComponent<LODGroup>(), new[] { rooms.ToArray() }, new[] { RoomsTo });
        }
        foreach (var part in c.parts) part.Clear();
    }

    List<Renderer> Straw(Transform at, List<KitMesh.Skin> skins)
    {
        var drawn = new List<Renderer>();
        foreach (var s in skins)
        {
            var go = new GameObject("Straw", typeof(MeshFilter), typeof(MeshRenderer));
            go.transform.SetParent(at, false);
            var mesh = Meshed("Town straw", s.vertices.ToArray(), s.normals.ToArray(), s.uvs.ToArray(), s.triangles.ToArray());
            mesh.UploadMeshData(true);
            go.GetComponent<MeshFilter>().sharedMesh = mesh;
            var r = go.GetComponent<MeshRenderer>();
            r.sharedMaterial = blades;
            r.shadowCastingMode = ShadowCastingMode.On;
            var block = new MaterialPropertyBlock();
            block.SetTexture(LookId, straw);
            block.SetFloat(LitId, 0f);
            r.SetPropertyBlock(block);
            drawn.Add(r);
        }
        return drawn;
    }

    void Skin(Transform at, KitMesh.Skin s, List<Renderer> into, bool shades)
    {
        var r = KitDrawn.Skin(at, "Town", s, false);
        if (r == null) return;
        r.shadowCastingMode = shades ? ShadowCastingMode.On : ShadowCastingMode.Off;
        var mesh = r.GetComponent<MeshFilter>().sharedMesh;
        mesh.UploadMeshData(true);
        made.Add(mesh);
        var glow = lamps.GlowOf(s.look);
        if (glow != Vector2.zero)
        {
            var block = new MaterialPropertyBlock();
            block.SetVector(GlowId, glow);
            r.SetPropertyBlock(block);
        }
        into.Add(r);
    }

    Renderer Plain(Transform at, string name, List<KitMesh.Skin> skins)
    {
        if (skins.Count == 0) return null;
        var shapes = new KitMesh();
        shapes.skins.AddRange(skins);
        var r = KitDrawn.Paletted(at, name, shapes);
        if (r == null) return null;
        r.shadowCastingMode = ShadowCastingMode.On;
        var mesh = r.GetComponent<MeshFilter>().sharedMesh;
        mesh.UploadMeshData(true);
        made.Add(mesh);
        return r;
    }

    void OnDestroy()
    {
        CanopyLight.None();
        IndoorLight.None();
        Shader.SetGlobalVector(PlaceId, Vector4.zero);
        Shader.SetGlobalFloat(TroddenId, 0f);
        Shader.SetGlobalFloat(WetId, 0f);
        foreach (var o in made) if (o != null) Destroy(o);
    }
}
