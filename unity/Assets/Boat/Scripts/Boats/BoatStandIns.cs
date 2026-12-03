using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// A boat's stand-ins by distance (F48, D53, BoatLevels): every boat that is not lashed under another is given them when a scene loads (Give), so the other players' boats have them as one's own. One LODGroup on the boat: whole (every renderer it draws, kept up to date as parts come and go) to BoatLevels.WholeTo, plain to PlainTo, its block to BlockTo, each handed over by a dithered cross-fade over FadeSeconds; the plain and the block are one mesh each in one material, so each is one draw: the plain in the kit's stone with its maps taken off and a palette of the boat's own looks for its texture (a texel a material, the mean of its texture times its colour), the block in the far islands' shader (its corners coloured from the same palette), bent with the world and thinned by the air as the far field is. From a little short of BlockTo the far field draws the same block in the same shader (FarShapes.Thing) to the horizon or the haze, so where the LODGroup lets it go the two are one picture. The hull and the ship's parts come from BoatLevels, the sails from each mast's sail as set and swung, the rest of a boat as a box a drawn part (BoatLevels.SmallestPart and up); the meshes are made again when a sail is set, furled or swung, a part comes or goes, or the boat is stowed or laid. Off (and -no-boat-standins) draws every boat whole at every distance, as before.
[DefaultExecutionOrder(200)]
[RequireComponent(typeof(Boat))]
public class BoatStandIns : MonoBehaviour
{
    public const string Named = "Stand-ins", OffFlag = "-no-boat-standins";
    public const float LookEvery = 0.25f, CountEvery = 1f, SmallestPart = 0.5f, YawStep = 4f, SetStep = 0.1f, FarFrom = 0.97f, Below = 0.999f;
    public const int PaletteSize = 64;

    public static bool Off = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), OffFlag) >= 0;
    public static int Remade;

    static Texture2D palette;
    static Material paletted, far;
    static readonly Dictionary<Material, int> paints = new();
    static readonly Color[] colours = new Color[PaletteSize];

    Boat boat;
    LODGroup group;
    MeshRenderer plainDrawn, blockDrawn;
    Mesh plainMesh, blockMesh;
    readonly BoatLevels.Shape plain = new(), block = new();
    readonly List<Renderer> whole = new();
    readonly List<Renderer> seen = new();
    int wholeCount = -1;
    long made = long.MinValue;
    float lookedAt = float.NegativeInfinity, countedAt = float.NegativeInfinity, keptFov = -1f, keptBias = -1f;
    bool shown;
    Vector3 middle;
    float size = 1f;

    public int PlainTriangles => plain.Triangles;
    public int BlockTriangles => block.Triangles;

    public float BlockSum
    {
        get
        {
            float sum = 0f;
            foreach (var v in block.vertices) sum += Mathf.Abs(v.x) + Mathf.Abs(v.y) + Mathf.Abs(v.z);
            return sum;
        }
    }
    public IReadOnlyList<Renderer> Whole => whole;
    public LODGroup Group => group;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Watch()
    {
        SceneManager.sceneLoaded -= Loaded;
        SceneManager.sceneLoaded += Loaded;
        Give();
    }

    static void Loaded(Scene scene, LoadSceneMode mode) => Give();

    public static void Give()
    {
        foreach (var b in FindObjectsByType<Boat>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (b.GetComponent<BoatStandIns>() == null && Under(b) == null) b.gameObject.AddComponent<BoatStandIns>();
    }

    static Boat Under(Boat b) => b.transform.parent != null ? b.transform.parent.GetComponentInParent<Boat>(true) : null;

    void Start()
    {
        boat = GetComponent<Boat>();
        group = GetComponent<LODGroup>();
        if (group == null) group = gameObject.AddComponent<LODGroup>();
        group.fadeMode = LODFadeMode.CrossFade;
        group.animateCrossFading = true;
        LODGroup.crossFadeAnimationDuration = BoatLevels.FadeSeconds;
        var root = new GameObject(Named).transform;
        root.SetParent(transform, false);
        plainDrawn = Drawn(root, "Plain", out plainMesh, Paletted());
        blockDrawn = Drawn(root, "Block", out blockMesh, Far());
        shown = false;
        Show(false);
    }

    static MeshRenderer Drawn(Transform root, string name, out Mesh mesh, Material look)
    {
        var go = new GameObject(name);
        go.transform.SetParent(root, false);
        mesh = new Mesh { name = "Boat, " + name.ToLowerInvariant(), hideFlags = HideFlags.DontSave };
        mesh.MarkDynamic();
        go.AddComponent<MeshFilter>().sharedMesh = mesh;
        var r = go.AddComponent<MeshRenderer>();
        r.sharedMaterial = look;
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        r.enabled = false;
        return r;
    }

    void OnDisable() => FarShapes.LetGoThing(transform);

    void OnDestroy()
    {
        if (plainMesh != null) Destroy(plainMesh);
        if (blockMesh != null) Destroy(blockMesh);
    }

    void LateUpdate()
    {
        using var cost = Cost.Of("BoatStandIns.LateUpdate");
        if (boat == null || group == null) return;
        bool wanted = !Off && !boat.Stowed && Under(boat) == null;
        if (wanted != shown) Show(wanted);
        if (!wanted) return;
        float now = GameClock.RealSeconds;
        if (now - countedAt >= CountEvery || wholeCount < 0)
        {
            countedAt = now;
            Count();
        }
        if (now - lookedAt >= LookEvery || made == long.MinValue)
        {
            lookedAt = now;
            long key = Key();
            if (key != made)
            {
                made = key;
                Make();
            }
        }
        FollowTheView();
    }

    void Show(bool on)
    {
        shown = on;
        group.enabled = on;
        plainDrawn.enabled = on;
        blockDrawn.enabled = on;
        if (on)
        {
            wholeCount = -1;
            made = long.MinValue;
        }
        else FarShapes.LetGoThing(transform);
    }

    void Count()
    {
        seen.Clear();
        foreach (var r in GetComponentsInChildren<Renderer>(true))
            if (r is not ParticleSystemRenderer && (r.transform.parent == null || r.transform.parent.name != Named) && r.GetComponentInParent<Loose>(true) == null) seen.Add(r);
        if (seen.Count == wholeCount) return;
        wholeCount = seen.Count;
        whole.Clear();
        whole.AddRange(seen);
        keptFov = -1f;
    }

    long Key()
    {
        long k = 17;
        void Add(long v) => k = k * 31 + v;
        foreach (var b in Boats())
        {
            Add(b.MastCount);
            for (int m = 0; m < b.MastCount; m++)
            {
                var sail = b.SailOf(m);
                Add(sail != null ? Mathf.RoundToInt(sail.set / SetStep) : -1);
                var boom = b.Rig.RigOf(m) != null ? b.Rig.RigOf(m).Find("Boom") : null;
                Add(boom != null ? Mathf.RoundToInt(Mathf.DeltaAngle(0f, boom.localEulerAngles.y) / YawStep) : 0);
            }
        }
        int on = 0;
        foreach (var r in whole) if (r != null && r.enabled && r.gameObject.activeInHierarchy) on++;
        Add(on);
        return k;
    }

    List<Boat> Boats()
    {
        var all = new List<Boat>();
        foreach (var b in GetComponentsInChildren<Boat>(true)) if (b.isActiveAndEnabled || b == boat) all.Add(b);
        return all;
    }

    void Make()
    {
        Remade++;
        plain.Clear();
        block.Clear();
        var boats = Boats();
        var skipped = new HashSet<Renderer>();
        foreach (var b in boats)
        {
            var look = b.transform.Find("Look");
            if (look != null)
                foreach (var name in new[] { "Hull", "Deck", "Lid (keeps the sea out of the look)", "Bilge water" })
                    if (look.Find(name) is { } t && t.TryGetComponent<Renderer>(out var r)) skipped.Add(r);
            Hull(b, look);
            Sails(b, skipped);
        }
        Parts(skipped);
        Fill(plainMesh, plain);
        Fill(blockMesh, block);
        var bounds = blockMesh.bounds;
        middle = bounds.center;
        size = Mathf.Max(bounds.size.x, Mathf.Max(bounds.size.y, bounds.size.z));
        keptFov = -1f;
        FarShapes.Thing(transform, blockMesh, BoatLevels.BlockTo * FarFrom);
    }

    void Hull(Boat b, Transform look)
    {
        var at = transform.InverseTransformPoint(b.transform.position);
        var turn = Quaternion.Inverse(transform.rotation) * b.transform.rotation;
        if (b.GetComponent<ShipLook>() != null)
        {
            var paint = new BoatLevels.Paints { hull = Kit(KitLook.Tarred, false), wet = Kit(KitLook.Tarred, true), deck = Kit(KitLook.WornPlank, false), waterline = ShipPlan.Waterline };
            BoatLevels.ShipHull(plain, true, paint);
            BoatLevels.ShipHull(block, false, paint);
            BoatLevels.ShipRig(plain, true, l => Kit(l, false), m => Furled(b, m));
            BoatLevels.ShipRig(block, false, l => Kit(l, false), m => Furled(b, m));
            return;
        }
        var d = b.design;
        Material hullLook = look != null && look.Find("Hull") is { } h && h.TryGetComponent<Renderer>(out var hr) ? hr.sharedMaterial : b.hullMaterial;
        int hull = PaintOf(hullLook);
        var paints = new BoatLevels.Paints { hull = hull, wet = hull, deck = hull, waterline = float.NegativeInfinity };
        if (!d.awash || d.carved) BoatLevels.Hull(plain, d, BoatLevels.PlainStations, BoatLevels.PlainSection, null, z => BoatLevels.OpenDeck(d, z), paints, at, turn);
        BoatLevels.Hull(block, d, BoatLevels.BlockStations, BoatLevels.BlockSection, null, null, paints, at, turn);
    }

    static bool Furled(Boat b, int mast) => b.SailOf(mast) is not { } s || s.set < ShipLook.FurledBelow;

    void Sails(Boat b, HashSet<Renderer> skipped)
    {
        for (int m = 0; m < b.MastCount; m++)
        {
            var rig = b.Rig.RigOf(m);
            var cloth = rig != null ? rig.Find("Boom/Sail") : null;
            if (cloth == null || !cloth.TryGetComponent<MeshFilter>(out var mf) || mf.sharedMesh == null) continue;
            if (cloth.TryGetComponent<Renderer>(out var drawn)) skipped.Add(drawn);
            if (Furled(b, m) || drawn == null || !drawn.enabled) continue;
            var c = mf.sharedMesh.bounds;
            float foot = c.min.y, head = foot + BoatLevels.SailHigh(b.design) * Mathf.Max(b.SailOf(m).set, 0.02f);
            Vector3 P(float y, float z) => transform.InverseTransformPoint(cloth.TransformPoint(new Vector3(0f, y, z)));
            int paint = PaintOf(drawn.sharedMaterial);
            var belly = transform.InverseTransformVector(cloth.TransformVector(new Vector3(c.center.x, 0f, 0f)));
            BoatLevels.Sail(plain, P(foot, c.max.z), P(foot, c.min.z), P(head, c.max.z), P(head, c.min.z), belly, Vector3.up, paint, true);
            BoatLevels.Sail(block, P(foot, c.max.z), P(foot, c.min.z), P(head, c.max.z), P(head, c.min.z), belly, Vector3.up, paint, false);
        }
    }

    void Parts(HashSet<Renderer> skipped)
    {
        var shipParts = transform.Find(ShipLook.Named);
        foreach (var r in whole)
        {
            if (r == null || skipped.Contains(r) || r is not MeshRenderer || !r.enabled || !r.gameObject.activeInHierarchy) continue;
            if (shipParts != null && r.transform.IsChildOf(shipParts)) continue;
            if (!r.TryGetComponent<MeshFilter>(out var mf) || mf.sharedMesh == null) continue;
            var b = mf.sharedMesh.bounds;
            var size = Vector3.Scale(b.size, r.transform.lossyScale);
            float most = Mathf.Max(size.x, Mathf.Max(size.y, size.z));
            if (most < SmallestPart) continue;
            var at = transform.InverseTransformPoint(r.transform.TransformPoint(b.center));
            var turn = Quaternion.Inverse(transform.rotation) * r.transform.rotation;
            int paint = PaintOf(r.sharedMaterial);
            plain.Box(at, turn, size, paint);
            if (r.name == "Mast") block.Box(at, turn, size, paint);
        }
    }

    static void Fill(Mesh mesh, BoatLevels.Shape s)
    {
        var uvs = new List<Vector2>(s.vertices.Count);
        var cs = new List<Color>(s.vertices.Count);
        foreach (int p in s.paints)
        {
            uvs.Add(new Vector2((p + 0.5f) / PaletteSize, 0.5f));
            cs.Add(colours[Mathf.Clamp(p, 0, PaletteSize - 1)].linear);
        }
        mesh.Clear();
        mesh.SetVertices(s.vertices);
        mesh.SetNormals(s.normals);
        mesh.SetUVs(0, uvs);
        mesh.SetColors(cs);
        mesh.SetTriangles(s.triangles, 0);
        mesh.RecalculateBounds();
    }

    void FollowTheView()
    {
        var cam = Camera.main;
        float fov = cam != null ? cam.fieldOfView : 60f, bias = QualitySettings.lodBias;
        if (Mathf.Abs(fov - keptFov) < 0.5f && Mathf.Abs(bias - keptBias) < 0.01f) return;
        keptFov = fov;
        keptBias = bias;
        float wholeTo = BoatLevels.Share(size, BoatLevels.WholeTo, fov, bias);
        float plainTo = Mathf.Min(BoatLevels.Share(size, BoatLevels.PlainTo, fov, bias), wholeTo * Below);
        float blockTo = Mathf.Min(BoatLevels.Share(size, BoatLevels.BlockTo, fov, bias), plainTo * Below);
        group.SetLODs(new[]
        {
            new LOD(wholeTo, whole.ToArray()),
            new LOD(plainTo, new Renderer[] { plainDrawn }),
            new LOD(blockTo, new Renderer[] { blockDrawn }),
        });
        group.localReferencePoint = middle;
        group.size = size;
    }

    static int Kit(KitLook look, bool wet) => PaintOf(BuildingKit.Of(look, KitTheme.Home, wet));

    public static Material Far()
    {
        if (far != null) return far;
        var shader = Shader.Find(FarShapes.IslandShader);
        if (shader != null) far = new Material(shader) { name = "Boats' blocks", hideFlags = HideFlags.DontSave };
        return far;
    }

    public static Material Paletted()
    {
        if (paletted != null) return paletted;
        var from = BuildingKit.Of(KitLook.Stone);
        if (from == null) return null;
        palette = new Texture2D(PaletteSize, 1, TextureFormat.RGBA32, false) { name = "The boats' looks' colours", filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.DontSave };
        for (int i = 0; i < PaletteSize; i++) colours[i] = Color.grey;
        palette.SetPixels(colours);
        palette.Apply(false);
        paints.Clear();
        paletted = new Material(from) { name = "Boats' stand-ins", hideFlags = HideFlags.DontSave };
        foreach (var map in new[] { "_BumpMap", "_ParallaxMap", "_OcclusionMap", "_DetailAlbedoMap", "_DetailNormalMap", "_MetallicGlossMap", "_SpecGlossMap" })
            if (paletted.HasProperty(map)) paletted.SetTexture(map, null);
        foreach (var word in new[] { "_NORMALMAP", "_PARALLAXMAP", "_OCCLUSIONMAP", "_DETAIL_MULX2", "_DETAIL_SCALED", "_METALLICSPECGLOSSMAP" })
            paletted.DisableKeyword(word);
        paletted.SetTexture("_BaseMap", palette);
        paletted.SetTextureScale("_BaseMap", Vector2.one);
        paletted.SetTextureOffset("_BaseMap", Vector2.zero);
        paletted.SetColor("_BaseColor", Color.white);
        return paletted;
    }

    public static int PaintOf(Material m)
    {
        if (m == null) return 0;
        if (paints.TryGetValue(m, out int i)) return i;
        if (Paletted() == null) return 0;
        i = Mathf.Min(paints.Count + 1, PaletteSize - 1);
        paints[m] = i;
        colours[i] = ColourOf(m);
        palette.SetPixel(i, 0, colours[i]);
        palette.Apply(false);
        return i;
    }

    static Color ColourOf(Material m)
    {
        var tint = m.HasProperty("_BaseColor") ? m.GetColor("_BaseColor") : m.HasProperty("_Color") ? m.color : Color.white;
        var tex = m.HasProperty("_BaseMap") ? m.GetTexture("_BaseMap") : m.HasProperty("_MainTex") ? m.GetTexture("_MainTex") : null;
        var mean = tex != null ? MeanOf(tex) : Color.white;
        var t = tint.linear;
        return new Color(Mathf.Clamp01(mean.r * t.r), Mathf.Clamp01(mean.g * t.g), Mathf.Clamp01(mean.b * t.b), 1f).gamma;
    }

    static Color MeanOf(Texture tex)
    {
        const int Side = 16;
        var rt = RenderTexture.GetTemporary(Side, Side, 0, RenderTextureFormat.ARGBFloat, RenderTextureReadWrite.Linear);
        var before = RenderTexture.active;
        Graphics.Blit(tex, rt);
        RenderTexture.active = rt;
        var read = new Texture2D(Side, Side, TextureFormat.RGBAFloat, false, true);
        read.ReadPixels(new Rect(0, 0, Side, Side), 0, 0);
        read.Apply();
        RenderTexture.active = before;
        RenderTexture.ReleaseTemporary(rt);
        var sum = Color.clear;
        foreach (var c in read.GetPixels()) sum += c;
        Destroy(read);
        return sum / (Side * Side);
    }
}
