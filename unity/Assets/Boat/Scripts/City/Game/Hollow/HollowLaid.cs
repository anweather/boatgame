using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Rendering;

// The kept city in the hollow (HollowKept) laid in the played world a little each frame, the nearest first (-hollow, HollowInWorld): what a body meets, cooked off the main thread; its rock in the broken cliffs' own look with its floors in flags, near and far, by a material kept as a file (Resources/Hollow rock), so that a build has the shader and that form of it, and its town by distance (TownDrawn), each corner with the light laid on it; its people by the hour, the hour that is shown alone (the next is laid a step a frame as it begins, Comes), those who keep their place in parts by where they stand, drawn no farther than one can tell them; its lake, a black still sheet over the whole hall hung upside down under it from the same meshes, which is drawn only where the lake can be seen (LakeSeen). Nothing in it throws a shadow but the houses and the people near the sun's spot while it falls, and whoever stands in reach of the one torch that has a shadow. The hall's own place is this transform's.
public sealed class HollowLaid : MonoBehaviour
{
    const string LakeLook = "Still water", RockLook = "Hollow rock";
    const int ShownAFrame = 24;

    static readonly VertexAttributeDescriptor[] RockCorner =
    {
        new(VertexAttribute.Position, VertexAttributeFormat.Float32, 3), new(VertexAttribute.Color, VertexAttributeFormat.UNorm8, 4), new(VertexAttribute.TexCoord0, VertexAttributeFormat.UNorm8, 4),
    };

    readonly TownDrawn shapes = new();
    readonly List<(Vector3 foot, List<Renderer> houses)> shading = new();
    readonly Dictionary<object, (Mesh mesh, Task cooked)> ahead = new();
    readonly List<(Mesh mesh, Transform on, Task cooked)> cooking = new();
    TownFolkMade[][] people;
    System.Func<PlacePerson, bool, int> ids;
    readonly List<TownFolkShown> about = new();
    IEnumerator<int> coming;
    GameObject folk, next;
    readonly List<GameObject> drawn = new();
    int hung;
    Transform under;
    Material rock;
    Vector3? shadedAt, spot;
    Vector4 torch;
    bool folkShade;

    public bool Done { get; private set; }
    public int Solids { get; private set; }
    public int Hour { get; private set; } = -1;

    public IEnumerable<int> Laying(HollowKept town, TownFolkMade[][] people, Vector3 eye, System.Func<PlacePerson, bool, int> ids = null)
    {
        this.people = people;
        this.ids = ids;
        eye = transform.InverseTransformPoint(eye);
        shapes.Palette(town.looks, KitGrain.ColourOf);
        rock = Rock();
        under = At(transform, "Under the lake", Vector3.zero);
        under.localScale = new Vector3(1f, -1f, 1f);
        under.gameObject.SetActive(false);
        var rocks = town.rock.OrderBy(p => (p.foot - eye).sqrMagnitude).ToList();
        var cells = town.cells.OrderBy(c => (c.town.foot - eye).sqrMagnitude).ToList();
        foreach (var p in rocks)
            if (Stood(p) is { } solid)
            {
                ahead[p] = Cooking(solid);
                yield return 0;
            }
        foreach (var c in cells)
        {
            if (c.town.solidTriangles.Length > 0) ahead[c] = Cooking(Shaped(c.town.solid, c.town.solidTriangles));
            yield return 1;
        }
        foreach (var p in rocks)
        {
            if (ahead.ContainsKey(p)) Solid(p, p.foot);
            foreach (int _ in Rock(p)) yield return 2;
        }
        foreach (var c in cells)
        {
            if (ahead.ContainsKey(c)) Solid(c, c.town.foot);
            foreach (int _ in Cell(c)) yield return 3;
        }
        town.rock.Clear();
        town.cells.Clear();
        Lake();
        yield return 4;
        while (coming != null)
        {
            Comes();
            yield return 5;
        }
        while (cooking.Count > 0) yield return 6;
        Done = true;
    }

    IEnumerable<int> Folk(int hour)
    {
        next = At(transform, "Folk at " + (PlaceHour)hour, Vector3.zero).gameObject;
        next.SetActive(false);
        foreach (var part in people[hour])
        {
            var shown = At(next.transform, "Folk", Vector3.zero).gameObject.AddComponent<TownFolkShown>();
            shown.shades = FolkShade;
            foreach (int _ in shown.Laying(part, ids)) yield return 0;
            if (part.walkers.Count == 0 && !part.dressed) Levels(shown.transform, AtLow.GoneSooner, (shown.GetComponentsInChildren<Renderer>(true), HollowLaying.FolkTo));
        }
        Destroy(folk);
        (folk, next) = (next, null);
        folk.SetActive(true);
        folk.GetComponentsInChildren(about);
        ShadeFolk();
    }

    public IReadOnlyList<TownFolkShown> About => about;

    public void Comes()
    {
        if (coming != null && !coming.MoveNext()) coming = null;
    }

    static Material Rock()
    {
        var m = new Material(Resources.Load<Material>(RockLook)) { name = "The hollow's rock", hideFlags = HideFlags.DontSave };
        m.SetVector("_RockOld", HollowRock.Old);
        m.SetVector("_RockDark", HollowRock.Dark);
        m.SetVector("_RockFresh", HollowRock.White);
        m.SetVector("_RockSoft", HollowRock.Soft);
        m.SetVector("_RockTurf", HollowRock.Turf);
        return m;
    }

    static Transform At(Transform on, string name, Vector3 foot)
    {
        var at = new GameObject(name).transform;
        at.SetParent(on, false);
        at.localPosition = foot;
        return at;
    }

    Transform Drawn(string name, Vector3 foot)
    {
        var at = At(transform, name, foot);
        drawn.Add(at.gameObject);
        return at;
    }

    public void Shown(bool shown)
    {
        for (int n = 0; n < ShownAFrame && drawn.Count > 0; n++)
        {
            var one = drawn[hung = (hung + 1) % drawn.Count];
            if (one.activeSelf != shown) one.SetActive(shown);
        }
    }

    static Mesh Shaped(Vector3[] at, int[] tris)
    {
        var m = new Mesh { name = "The hollow, solid", indexFormat = at.Length > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16, hideFlags = HideFlags.DontUnloadUnusedAsset };
        m.SetVertices(at);
        m.SetTriangles(tris, 0);
        return m;
    }

    static Mesh Stood(HollowRockPiece p)
    {
        var (at, tris) = p.Stood();
        return tris.Length > 0 ? Shaped(at, tris) : null;
    }

    static (Mesh, Task) Cooking(Mesh mesh)
    {
        var id = mesh.GetEntityId();
        return (mesh, LowWork.Run(() => Physics.BakeMesh(id, false)));
    }

    void Solid(object what, Vector3 foot)
    {
        var (mesh, cooked) = ahead[what];
        ahead.Remove(what);
        shapes.Owned(mesh);
        cooking.Add((mesh, At(transform, "Solid stone", foot), cooked));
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
            return;
        }
    }

    MeshRenderer Rock(Transform at, HollowSkinPart part)
    {
        if (part.Empty) return null;
        var go = new GameObject("Rock", typeof(MeshFilter), typeof(MeshRenderer));
        go.transform.SetParent(at, false);
        go.GetComponent<MeshFilter>().sharedMesh = TownDrawn.Lit("The hollow's rock", RockCorner, part.Corners(), part.tris, part.light);
        var r = go.GetComponent<MeshRenderer>();
        r.sharedMaterial = rock;
        shapes.Kept(r, false);
        return r;
    }

    IEnumerable<int> Rock(HollowRockPiece p)
    {
        var at = Drawn("Rock", p.foot);
        var near = Rock(at, p.near);
        yield return 0;
        var far = Rock(at, p.far);
        Levels(at, AtLow.PlainerSooner, (new Renderer[] { near }, HollowLaying.RockNearTo), (new Renderer[] { far }, HollowLaying.FarTo));
        if (far != null && p.foot.y > 0f) Again(p.foot, new[] { (Renderer)far });
        yield return 1;
    }

    IEnumerable<int> Cell(HollowCell c)
    {
        var at = Drawn("Town", c.town.foot);
        List<Renderer> near = new(), far = new(), small = new();
        foreach (var (lot, light) in c.Near)
        {
            near.Add(shapes.Lot(at, lot, false, light));
            yield return near.Count;
        }
        shading.Add((c.town.foot, near.ToList()));
        foreach (var s in c.town.Of(TownPart.Glows)) near.Add(Glowing(at, s));
        yield return near.Count;
        far.Add(shapes.Lot(at, c.town.plain, false, c.plain));
        foreach (var s in c.town.Of(TownPart.FarGlows)) far.Add(Glowing(at, s));
        Levels(at, AtLow.Held, (near.ToArray(), HollowLaying.NearTo), (far.ToArray(), HollowLaying.FarTo));
        if (c.town.foot.y > 0f) Again(c.town.foot, far);
        yield return near.Count;
        var within = Drawn("Small things", c.town.foot);
        foreach (var (lot, light) in c.Rooms)
        {
            small.Add(shapes.Lot(within, lot, false, light));
            yield return small.Count;
        }
        Levels(within, AtLow.GoneSooner, (small.ToArray(), HollowLaying.SmallTo));
    }

    Renderer Glowing(Transform at, KitMesh.Skin s) => shapes.Glowing(at, s, new Vector2(HollowLookPaint.Said(s.look).glows, 0f));

    static void Levels(Transform at, AtLow atLow, params (Renderer[] shown, float to)[] levels)
    {
        var kept = levels.Select(l => (shown: l.shown.Where(r => r != null).ToArray(), l.to)).Where(l => l.shown.Length > 0).ToArray();
        if (kept.Length > 0) KitLevels.Set(at.gameObject.AddComponent<LODGroup>(), kept.Select(l => l.shown).ToArray(), kept.Select(l => l.to).ToArray(), atLow);
    }

    void Again(Vector3 foot, IEnumerable<Renderer> drawn)
    {
        var at = At(under, "Again", foot);
        var block = new MaterialPropertyBlock();
        foreach (var from in drawn)
        {
            if (from == null) continue;
            var go = new GameObject("Again", typeof(MeshFilter), typeof(MeshRenderer));
            go.transform.SetParent(at, false);
            go.GetComponent<MeshFilter>().sharedMesh = from.GetComponent<MeshFilter>().sharedMesh;
            var r = go.GetComponent<MeshRenderer>();
            r.sharedMaterials = from.sharedMaterials;
            r.renderingLayerMask = from.renderingLayerMask;
            r.shadowCastingMode = ShadowCastingMode.Off;
            from.GetPropertyBlock(block);
            r.SetPropertyBlock(block);
        }
    }

    void Lake()
    {
        var m = shapes.Owned(new Mesh { name = "The hollow's lake" });
        var (low, high) = HollowRock.Lake;
        m.SetVertices(new[] { new Vector3(low.x, 0f, low.y), new Vector3(low.x, 0f, high.y), new Vector3(high.x, 0f, high.y), new Vector3(high.x, 0f, low.y) });
        m.SetTriangles(new[] { 0, 1, 2, 0, 2, 3 }, 0);
        var go = new GameObject("Lake", typeof(MeshFilter), typeof(MeshRenderer));
        go.transform.SetParent(transform, false);
        go.GetComponent<MeshFilter>().sharedMesh = m;
        var r = go.GetComponent<MeshRenderer>();
        r.sharedMaterial = Resources.Load<Material>(LakeLook);
        r.shadowCastingMode = ShadowCastingMode.Off;
    }

    public void LakeInSight(bool seen)
    {
        if (under != null && under.gameObject.activeSelf != seen) under.gameObject.SetActive(seen);
    }

    bool FolkShade(Bounds body) => HollowLaying.FolkShade(body.min - transform.position, body.max - transform.position, spot, torch);

    void ShadeFolk()
    {
        foreach (var shown in about) shown.Shade();
    }

    public void Shades(Vector3? spot, Vector4 torch)
    {
        (this.spot, this.torch) = (spot, torch);
        bool any = spot != null || torch.w > 0f;
        if (any || folkShade) ShadeFolk();
        folkShade = any;
        if (spot == null && shadedAt == null || spot is { } p && shadedAt is { } was && (p - was).sqrMagnitude < 9f) return;
        shadedAt = spot;
        foreach (var (foot, houses) in shading)
        {
            var mode = HollowLaying.SunShades(foot, spot) ? ShadowCastingMode.On : ShadowCastingMode.Off;
            foreach (var r in houses) if (r != null) r.shadowCastingMode = mode;
        }
    }

    public void At(int hour)
    {
        if (hour == Hour) return;
        Hour = hour;
        DropNext();
        coming = Folk(hour).GetEnumerator();
    }

    void DropNext()
    {
        if (next == null) return;
        foreach (var shown in next.GetComponentsInChildren<TownFolkShown>(true)) shown.Gone();
        Destroy(next);
        next = null;
    }

    void OnDestroy()
    {
        DropNext();
        foreach (var (_, _, cooked) in cooking) cooked.Wait();
        foreach (var (mesh, cooked) in ahead.Values)
        {
            cooked.Wait();
            Destroy(mesh);
        }
        if (rock != null) Destroy(rock);
        shapes.Drop();
    }
}
