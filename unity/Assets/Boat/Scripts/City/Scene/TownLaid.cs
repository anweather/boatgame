using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Rendering;

// Any kept town (TownKept) laid in the played world a little each frame, the nearest first: its ground in pieces in the test ground's own look, what a body meets of each cell a collider cooked off the main thread, each cell of its shapes by distance, looks of one sheen in one draw (TownLot; whole with its straw fringed, then bare; its rooms' insides only near; its plain shapes in one draw; its skyline), what glows told how brightly by the place's own numbers, its people by the hour, the grass round the eye, its stones and trees; its lamps, lids and nearest rooms handed to the shaders. It stands with the place's own corner at this transform, the place's sea at the world's.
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
    Texture2D straw, palette;
    readonly Dictionary<string, Material> painted = new();
    static readonly Dictionary<object, (Mesh mesh, Task cooked)> ahead = new();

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
        Palette(town.looks);
        if (ahead.Count == 0) CookAhead(town);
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

    public void Walkers(List<Vector3> into, List<Vector3> heading)
    {
        if (Done) folk[Hour].Feet(into, heading);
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
        straw = StrawPicture.Made();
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
        var m = Shaped(name, vertices, normals, uvs, triangles);
        made.Add(m);
        return m;
    }

    static Mesh Shaped(string name, Vector3[] vertices, Vector3[] normals, Vector2[] uvs, int[] triangles)
    {
        var m = new Mesh { name = name, indexFormat = vertices.Length > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16 };
        m.SetVertices(vertices);
        if (normals != null) m.SetNormals(normals);
        if (uvs != null) m.SetUVs(0, uvs);
        m.SetTriangles(triangles, 0);
        m.RecalculateBounds();
        m.hideFlags = HideFlags.DontUnloadUnusedAsset;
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
            drawn.GetComponent<MeshFilter>().sharedMesh = levels.Count == 0 ? Cooked(p, at) : Meshed("Town ground", p.vertices, p.normals, p.uvs, triangles);
            var r = drawn.GetComponent<MeshRenderer>();
            r.sharedMaterial = ground;
            if (levels.Count > 0) r.shadowCastingMode = ShadowCastingMode.Off;
            levels.Add(new Renderer[] { r });
        }
        KitLevels.Set(at.gameObject.AddComponent<LODGroup>(), levels.ToArray(), new[] { GroundNearTo, GroundFarTo });
    }

    public static void CookAhead(TownKept town)
    {
        foreach (var p in town.ground) ahead[p] = Cooking(Shaped("Town ground", p.vertices, p.normals, p.uvs, p.near));
        foreach (var c in town.cells)
            if (c.solidTriangles.Length > 0) ahead[c] = Cooking(Shaped("Town, solid", c.solid, null, null, c.solidTriangles));
    }

    static (Mesh, Task) Cooking(Mesh mesh)
    {
        var id = mesh.GetEntityId();
        return (mesh, Task.Run(() => Physics.BakeMesh(id, false)));
    }

    Mesh Cooked(object what, Transform on)
    {
        var (mesh, cooked) = ahead[what];
        ahead.Remove(what);
        made.Add(mesh);
        cooking.Add((mesh, on, cooked));
        return mesh;
    }

    void Solid(TownCell c)
    {
        Cooked(c, At("Solid " + c.at.x + "," + c.at.y, c.foot));
        c.solid = System.Array.Empty<Vector3>();
        c.solidTriangles = System.Array.Empty<int>();
    }

    void Throws(Transform at, TownCell c)
    {
        if (lamps == null || !LampShades.Switched) return;
        var skins = c.near.Concat(c.rooms).Where(l => l != null).Select(l => l.shape).ToList();
        var burning = lamps.lamps.Where(l => l.kind != CanopyLampKind.Window).Select(l => l.at - at.localPosition).ToList();
        ThrowsShade.On(at.gameObject, () => ShadeShapes.Of(skins, burning));
    }

    IEnumerable<int> Cell(TownCell c)
    {
        var at = At("Cell " + c.at.x + "," + c.at.y, c.foot);
        List<Renderer> whole = new(), far = new(), rooms = new();
        foreach (var l in c.near)
        {
            whole.Add(Lot(at, l, true));
            yield return whole.Count;
        }
        foreach (var s in c.Of(TownPart.Glows)) whole.Add(Glowing(at, s));
        foreach (var s in c.Of(TownPart.FarGlows)) far.Add(Glowing(at, s));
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
        Level(far.Append(Lot(at, c.plain, true)), QuarterPieces.MiddleTo);
        yield return whole.Count;
        Level(far.Append(Lot(at, c.skyline, true)), QuarterPieces.SkylineTo);
        if (levels.Count > 0) KitLevels.Set(at.gameObject.AddComponent<LODGroup>(), levels.ToArray(), to.ToArray());
        yield return whole.Count;
        if (c.rooms.Length > 0)
        {
            var within = At("Rooms " + c.at.x + "," + c.at.y, c.foot);
            foreach (var l in c.rooms)
            {
                rooms.Add(Lot(within, l, false));
                yield return rooms.Count;
            }
            KitLevels.Set(within.gameObject.AddComponent<LODGroup>(), new[] { rooms.Where(r => r != null).ToArray() }, new[] { RoomsTo });
        }
        Throws(at, c);
        foreach (var part in c.parts) part.Clear();
        c.near = c.rooms = System.Array.Empty<TownLot>();
        c.plain = c.skyline = null;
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

    Renderer Kept(MeshRenderer r, bool shades)
    {
        r.shadowCastingMode = shades ? ShadowCastingMode.On : ShadowCastingMode.Off;
        var mesh = r.GetComponent<MeshFilter>().sharedMesh;
        mesh.UploadMeshData(true);
        made.Add(mesh);
        return r;
    }

    Renderer Glowing(Transform at, KitMesh.Skin s)
    {
        var r = KitDrawn.Skin(at, "Town", s, false);
        if (r == null) return null;
        var block = new MaterialPropertyBlock();
        block.SetVector(GlowId, lamps.GlowOf(s.look));
        r.SetPropertyBlock(block);
        return Kept(r, false);
    }

    void Palette(List<string> looks)
    {
        palette = new Texture2D(TownLot.MostLooks, 1, TextureFormat.RGBA32, false) { name = "The town's colours", filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp };
        for (int i = 0; i < palette.width; i++) palette.SetPixel(i, 0, i < looks.Count ? KitGrain.ColourOf(looks[i]) : Color.black);
        palette.Apply(false);
        made.Add(palette);
        KitDrawn.Material(CityLooks.Stone);
    }

    Material Painted(string look)
    {
        string paint = TownLot.PaintOf(look);
        if (painted.TryGetValue(paint, out var known)) return known;
        var m = painted[paint] = StandInLooks.Paletted(KitDrawn.Paint(paint), palette, "The town, " + paint);
        made.Add(m);
        return m;
    }

    Renderer Lot(Transform at, TownLot lot, bool shades)
    {
        if (lot == null) return null;
        if (lot.colours.Count == 0) return KitDrawn.Skin(at, "Town", lot.shape, false) is { } own ? Kept(own, shades) : null;
        var go = new GameObject("Town, " + TownLot.PaintOf(lot.shape.look), typeof(MeshFilter), typeof(MeshRenderer));
        go.transform.SetParent(at, false);
        var uvs = new List<Vector2>(lot.colours.Count);
        foreach (byte c in lot.colours) uvs.Add(new Vector2((c + 0.5f) / TownLot.MostLooks, 0.5f));
        var m = new Mesh { name = go.name, indexFormat = lot.shape.vertices.Count > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16 };
        m.SetVertices(lot.shape.vertices);
        m.SetNormals(lot.shape.normals);
        m.SetUVs(0, uvs);
        m.SetTriangles(lot.shape.triangles, 0);
        m.RecalculateBounds();
        go.GetComponent<MeshFilter>().sharedMesh = m;
        var r = go.GetComponent<MeshRenderer>();
        r.sharedMaterial = Painted(lot.shape.look);
        KitDrawn.Layered(r, lot.shape.look);
        return Kept(r, shades);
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
