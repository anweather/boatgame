using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Rendering;

// The town in the caps laid in the played world from its plain shapes (CapTownMade), a little each frame, the nearest first: its ground in pieces in the test ground's own look, each cell of its shapes by distance (whole; the rooms' insides only near; the plain shapes in one paletted draw; its skyline), what glows told so in every level, everything a body meets a collider cooked off the main thread, and its people by the hour. It stands with its own metres' corner at this transform.
public sealed class CapTownLaid : MonoBehaviour
{
    public const float NearTo = 110f, RoomsTo = 62f, GroundNearTo = 90f, GroundFarTo = 2600f, Trodden = 0.72f;
    public const string GroundLook = "CapTown/Town ground";
    static readonly int GlowId = Shader.PropertyToID("_KitGlow"), LookId = Shader.PropertyToID("_BaseMap"), PlaceId = Shader.PropertyToID("_TestGroundPlace"), TroddenId = Shader.PropertyToID("_TestGroundTrodden"), WetId = Shader.PropertyToID("_TestGroundWet");

    readonly List<Object> made = new();
    readonly Dictionary<CapHour, CapFolkShown> folk = new();
    readonly List<(Mesh mesh, Transform on, Task cooked)> cooking = new();
    static readonly Dictionary<object, (Mesh mesh, Task cooked)> ahead = new();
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
        Shader.SetGlobalFloat(TroddenId, Trodden);
        Shader.SetGlobalFloat(WetId, 1f);
        CapTownShown.Show(town.light, transform.position);
        Look();
        Palette(town.looks);
        yield return 0;
        if (ahead.Count == 0) CookAhead(town);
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

    bool shownBefore;

    public void At(CapHour hour, float clock, Transform eye)
    {
        if (hour != Hour)
        {
            Hour = hour;
            foreach (var (h, shown) in folk) shown.gameObject.SetActive(h == hour);
            shownBefore = false;
        }
        if (!folk.TryGetValue(hour, out var now) || !Done) return;
        now.At(clock, eye, !shownBefore);
        shownBefore = true;
        if (sleepers == null && CapSleepersShown.Near(clock)) sleepers = CapSleepersShown.In(transform);
        if (sleepers != null) sleepers.At(clock, eye);
    }

    CapSleepersShown sleepers;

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

    public static void CookAhead(CapTownMade town)
    {
        foreach (var p in town.ground) ahead[p] = Cooking(Shaped("Town ground", p.vertices, p.normals, p.uvs, p.near));
        foreach (var c in town.cells)
            if (c.solidTriangles.Length > 0) ahead[c] = Cooking(Shaped("Town, solid", c.solid, null, null, c.solidTriangles));
    }

    static (Mesh, Task) Cooking(Mesh mesh)
    {
        var id = mesh.GetEntityId();
        return (mesh, LowWork.Run(() => Physics.BakeMesh(id, false)));
    }

    Mesh Cooked(object what, Transform on)
    {
        var (mesh, cooked) = ahead[what];
        ahead.Remove(what);
        made.Add(mesh);
        cooking.Add((mesh, on, cooked));
        return mesh;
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

    void Ground(CapTownGround.CapTownPiece p)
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

    void Solid(CapTownMade.CapTownCell c)
    {
        Cooked(c, At("Solid " + c.at.x + "," + c.at.y, c.foot));
        c.solid = null;
        c.solidTriangles = System.Array.Empty<int>();
    }

    IEnumerable<int> Cell(CapTownMade.CapTownCell c)
    {
        var at = At("Cell " + c.at.x + "," + c.at.y, c.foot);
        var whole = new List<Renderer>();
        foreach (var l in c.near)
        {
            whole.Add(Lot(at, l, true));
            yield return whole.Count;
        }
        foreach (var s in c.glows) whole.Add(Glowing(at, s));
        var glows = new List<Renderer>();
        foreach (var s in c.farGlows) glows.Add(Glowing(at, s));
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
        Level(glows.Append(Lot(at, c.plain, true)), QuarterPieces.MiddleTo);
        yield return whole.Count;
        Level(glows.Append(Lot(at, c.skyline, true)), QuarterPieces.SkylineTo);
        if (levels.Count > 0) KitLevels.Set(at.gameObject.AddComponent<LODGroup>(), levels.ToArray(), to.ToArray());
        yield return whole.Count;
        if (c.rooms.Count > 0)
        {
            var within = At("Rooms " + c.at.x + "," + c.at.y, c.foot);
            var rooms = new List<Renderer>();
            foreach (var l in c.rooms)
            {
                rooms.Add(Lot(within, l, false));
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
        var r = KitDrawn.Skin(at, "Town", s, false, homely: false);
        if (r == null) return null;
        var block = new MaterialPropertyBlock();
        block.SetVector(GlowId, CapTownLight.GlowOf(s.look));
        r.SetPropertyBlock(block);
        return Kept(r, false);
    }

    readonly Dictionary<string, Material> painted = new();
    Texture2D palette;

    void Palette(List<string> looks)
    {
        palette = new Texture2D(CapTownLot.MostLooks, 1, TextureFormat.RGBA32, false) { name = "The town in the caps' colours", filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp };
        for (int i = 0; i < palette.width; i++) palette.SetPixel(i, 0, i < looks.Count ? KitEmbers.In(looks[i], KitMesh.ColourOf(looks[i])) : Color.black);
        palette.Apply(false);
        made.Add(palette);
        KitDrawn.Material(CapGrowth.Lantern);
    }

    Material Painted(string look)
    {
        string paint = CapTownLot.PaintOf(look);
        if (painted.TryGetValue(paint, out var known)) return known;
        var m = painted[paint] = KitGlows.Embers(StandInLooks.Paletted(KitDrawn.Paint(paint), palette, "The town in the caps, " + paint));
        made.Add(m);
        return m;
    }

    Renderer Lot(Transform at, CapTownLot lot, bool shades)
    {
        if (lot == null) return null;
        if (lot.colours.Count == 0) return KitDrawn.Skin(at, "Town", lot.shape, false, homely: false) is { } woven ? Kept(woven, shades) : null;
        var go = new GameObject("Town, " + CapTownLot.PaintOf(lot.shape.look), typeof(MeshFilter), typeof(MeshRenderer));
        go.transform.SetParent(at, false);
        var uvs = new List<Vector2>(lot.colours.Count);
        foreach (byte c in lot.colours) uvs.Add(new Vector2((c + 0.5f) / CapTownLot.MostLooks, 0.5f));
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
        foreach (var (_, _, cooked) in cooking) cooked.Wait();
        foreach (var (mesh, cooked) in ahead.Values)
        {
            cooked.Wait();
            Destroy(mesh);
        }
        ahead.Clear();
        CapTownShown.Hide();
        Shader.SetGlobalVector(PlaceId, Vector4.zero);
        Shader.SetGlobalFloat(TroddenId, 0f);
        Shader.SetGlobalFloat(WetId, 0f);
        foreach (var o in made) if (o != null) Destroy(o);
    }
}
