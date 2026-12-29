using System.Collections.Generic;
using UnityEngine;

// The city's ground drawn (C38): each of CityPaving's skins made a mesh under the city's root in the building kit's look for its surface (paved streets and squares in stone, lanes in trodden earth), lying on the island's own ground and its collider, so no collider of its own; in the bone city its streets, lanes, square and door paths are bone cobbles, a picture made from numbers (BoneCobbles, C51: the paved streets fine, the main street's worn middle smoother, the lanes coarse, their worn middles smooth, the paths sparse; C53: the play greens beaten bone sand and the open plots worn earth) laid over BoneCobbles.Metres; the quay a deck at the plan's freeboard over the sea, solid (a box collider) in the dark of a doorway's opening, its top laid in slats across it in the deck's look, each a dressed slat drawn as its box (a rib look's long box is otherwise drawn as a rib tapering to its tip), with gaps between that show that dark (Slats, C71: it was one box in the deck's averaged colour, no planking seen; over the pier's pale look the joints barely read), on piles to the bed; the plan's waterfront (C41, CityPlan.waterfront): a stone wall along each quay stretch's sea edge from under the bed to its top and bollards at its moorings, and the stretch's fill built solid in stone from under the ground to its top across its width (C43: the ground's grid sags a walled fill narrower than its cells, Banks.Masonry), and a boardwalk stretch a deck at its heights on posts, slatted as the quay, each solid.
public static class CityGround
{
    public static string LookOf(CityPaving.Surface s) => s switch
    {
        CityPaving.Surface.Trodden => "Earth",
        CityPaving.Surface.Planked => "WornPlank",
        _ => "Stone",
    };

    public readonly struct Looks
    {
        public readonly string paved, trodden, kerb, worn, square, deck, pier, wall;

        public Looks(string paved, string trodden, string kerb, string worn, string square, string deck, string pier, string wall)
        {
            this.paved = paved;
            this.trodden = trodden;
            this.kerb = kerb;
            this.worn = worn;
            this.square = square;
            this.deck = deck;
            this.pier = pier;
            this.wall = wall;
        }

        public string Of(CityPaving.Surface s) => s switch
        {
            CityPaving.Surface.Trodden => trodden,
            CityPaving.Surface.Kerb => kerb,
            CityPaving.Surface.Worn => worn,
            CityPaving.Surface.Square => square,
            CityPaving.Surface.Planked => deck,
            CityPaving.Surface.Wall => wall,
            _ => paved,
        };
    }

    public static Looks? LooksOf(string theme) => KitBuildings.Face(theme)?.Ground is { } g ? new Looks(g.paved, g.trodden, g.kerb, g.worn, g.square, g.deck, g.pier, g.wall) : null;

    public static Color PavedColour(string theme) => LooksOf(theme) is { } looks ? KitMesh.ColourOf(looks.paved) : KitPalette.SwatchOf(KitLook.Stone).colour;

    static bool Cobbles(string theme) => KitBuildings.Face(theme)?.Ground is { cobbled: true };

    static readonly Dictionary<string, Material> walls = new();

    static Material Walled(string look)
    {
        if (walls.TryGetValue(look, out var walled) && walled != null) return walled;
        var stuff = KitGrain.StuffOf(look);
        var from = KitDrawn.Stuffed(look);
        if (from == null) return null;
        walled = new Material(from) { name = from.name + " (a street's wall)" };
        walled.SetTextureScale("_BaseMap", new Vector2(CityPaving.TileMetres / stuff.across, CityPaving.TileMetres / stuff.up));
        return walls[look] = walled;
    }

    static Material MaterialOf(Looks? looks, CityPaving.Surface s, string theme) => s == CityPaving.Surface.Wall && KitBuildings.StreetWall(theme) is { } own ? Walled(own) : s == CityPaving.Surface.Bare && KitBuildings.BareGround(theme) is { } bare ? KitDrawn.Material(bare) : looks is { } l ? (Cobbles(theme) && CobblesOf(s) is { } rough ? Cobbled(KitDrawn.Material(l.Of(s)), s, rough) : KitDrawn.Material(l.Of(s))) : Material(LookOf(s));

    public static BoneCobbles.Rough? CobblesOf(CityPaving.Surface s) => BoneCobbles.Of(s);

    public const int CobbleSeed = 151;
    static readonly Dictionary<CityPaving.Surface, Material> cobbled = new();

    static readonly Dictionary<CityPaving.Surface, Color32[]> worked = new();

    public static bool CobbledAlready(CityPaving.Surface s) => cobbled.TryGetValue(s, out var m) && m != null;

    public static Color32[] CobblesWorked(string theme, CityPaving.Surface s) => Cobbles(theme) && CobblesOf(s) is { } rough ? BoneCobbles.Pixels(rough, CobbleSeed + (int)s) : null;

    public static void Worked(CityPaving.Surface s, Color32[] pixels)
    {
        if (pixels != null) worked[s] = pixels;
    }

    static Material Cobbled(Material from, CityPaving.Surface s, BoneCobbles.Rough rough)
    {
        if (from == null) return null;
        if (cobbled.TryGetValue(s, out var m) && m != null) return m;
        var tex = new Texture2D(BoneCobbles.Size, BoneCobbles.Size, TextureFormat.RGBA32, true) { name = "Bone cobbles, " + s, wrapMode = TextureWrapMode.Repeat, filterMode = FilterMode.Trilinear, anisoLevel = 4 };
        tex.SetPixels32(worked.TryGetValue(s, out var px) ? px : BoneCobbles.Pixels(rough, CobbleSeed + (int)s));
        worked.Remove(s);
        tex.Apply(true, true);
        m = new Material(from) { name = from.name + " (bone cobbles)" };
        m.SetTexture("_BaseMap", tex);
        m.SetTextureScale("_BaseMap", Vector2.one * (CityPaving.TileMetres / BoneCobbles.Metres));
        m.SetColor("_BaseColor", Color.white);
        cobbled[s] = m;
        return m;
    }

    static void Paint(Transform t, Material m)
    {
        if (m == null) return;
        foreach (var r in t.GetComponentsInChildren<Renderer>()) r.sharedMaterial = m;
    }

    static Material Material(string look) => KitDrawn.Paint(look);

    public const float CutTile = 64f;

    public sealed class Cut
    {
        public CityPaving.Surface surface;
        public Vector3 middle;
        public readonly List<Vector3> vertices = new(), normals = new();
        public readonly List<Vector2> uvs = new();
        public readonly List<int> triangles = new();
    }

    public static List<Cut> CutUp(CityPaving.Skin skin, float tile = CutTile)
    {
        var v = skin.vertices;
        var normals = new Vector3[v.Count];
        var t = skin.triangles;
        for (int i = 0; i + 2 < t.Count; i += 3)
        {
            var n = Vector3.Cross(v[t[i + 1]] - v[t[i]], v[t[i + 2]] - v[t[i]]);
            normals[t[i]] += n;
            normals[t[i + 1]] += n;
            normals[t[i + 2]] += n;
        }
        var cuts = new List<Cut>();
        var byKey = new Dictionary<long, (Cut cut, Dictionary<int, int> map)>();
        for (int i = 0; i + 2 < t.Count; i += 3)
        {
            var m = (v[t[i]] + v[t[i + 1]] + v[t[i + 2]]) / 3f;
            long key = ((long)Mathf.FloorToInt(m.x / tile) << 32) ^ (uint)Mathf.FloorToInt(m.z / tile);
            if (!byKey.TryGetValue(key, out var c))
            {
                byKey[key] = c = (new Cut { surface = skin.surface }, new Dictionary<int, int>());
                cuts.Add(c.cut);
            }
            for (int k = 0; k < 3; k++)
            {
                int was = t[i + k];
                if (!c.map.TryGetValue(was, out int at))
                {
                    c.map[was] = at = c.cut.vertices.Count;
                    c.cut.vertices.Add(v[was]);
                    c.cut.normals.Add(normals[was].sqrMagnitude > 1e-12f ? normals[was].normalized : Vector3.up);
                    c.cut.uvs.Add(was < skin.uvs.Count ? skin.uvs[was] : Vector2.zero);
                }
                c.cut.triangles.Add(at);
            }
        }
        foreach (var c in cuts)
        {
            var sum = Vector3.zero;
            foreach (var p in c.vertices) sum += p;
            c.middle = sum / Mathf.Max(1, c.vertices.Count);
        }
        return cuts;
    }

    public static Transform Draw(Transform root, Cut cut, string theme)
    {
        var go = new GameObject("City ground, " + cut.surface.ToString().ToLowerInvariant());
        go.transform.SetParent(root, false);
        var mesh = new Mesh { name = go.name, indexFormat = cut.vertices.Count > 65000 ? UnityEngine.Rendering.IndexFormat.UInt32 : UnityEngine.Rendering.IndexFormat.UInt16 };
        mesh.SetVertices(cut.vertices);
        mesh.SetNormals(cut.normals);
        mesh.SetUVs(0, cut.uvs);
        mesh.SetTriangles(cut.triangles, 0);
        mesh.RecalculateBounds();
        go.AddComponent<MeshFilter>().sharedMesh = mesh;
        var r = go.AddComponent<MeshRenderer>();
        r.sharedMaterial = MaterialOf(LooksOf(theme), cut.surface, theme);
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        return go.transform;
    }

    public static Transform Quay(Transform root, CityPlan plan, float seaLevel, System.Func<Vector2, float> ground)
    {
        var (from, to) = CityPaving.QuayLine(plan);
        var along = to - from;
        float len = along.magnitude;
        var dir = len > 1e-3f ? along / len : Vector2.up;
        float deck = CityPaving.QuayDeck(seaLevel);
        var quay = new GameObject("Quay").transform;
        quay.SetParent(root, false);
        var mid = (from + to) * 0.5f;
        quay.localPosition = new Vector3(mid.x, deck - CityPaving.QuayThick * 0.5f, mid.y);
        quay.localRotation = Quaternion.LookRotation(new Vector3(dir.x, 0f, dir.y));
        var top = GameObject.CreatePrimitive(PrimitiveType.Cube);
        top.name = "Quay deck";
        top.transform.SetParent(quay, false);
        top.transform.localScale = new Vector3(CityPaving.QuayWide, CityPaving.QuayThick, len);
        var looks = LooksOf(plan.theme.id);
        var r = top.GetComponent<MeshRenderer>();
        r.sharedMaterial = KitDrawn.Material(CityLooks.Opening);
        Slats(quay, Vector3.up * (CityPaving.QuayThick * 0.5f), CityPaving.QuayWide, len, looks?.deck ?? CityLooks.WornPlank);
        foreach (var p in CityPaving.Piles(plan))
        {
            float bed = Mathf.Min(ground(p), seaLevel - 0.5f);
            if (bed > deck - CityPaving.QuayThick - 0.2f) continue;
            var o = root.position;
            var post = KitDrawn.Post(root, new Vector3(p.x + o.x, bed - 0.5f, p.y + o.z), new Vector3(p.x + o.x, deck - CityPaving.QuayThick, p.y + o.z), looks.HasValue ? PierThick : 0.35f, KitDrawn.Paint(KitLook.Log));
            if (looks is { } pl) Paint(post, KitDrawn.Material(pl.pier));
        }
        return quay;
    }

    public const float PierThick = 0.7f, FillUnder = 0.5f, WallThick = 0.6f, WallUnder = 1.5f, BollardHigh = 0.8f, BollardThick = 0.3f, DeckThick = 0.3f, DeckPostsEvery = 4f;

    public static string Waterfront(Transform root, CityPlan plan, float seaLevel, System.Func<Vector2, float> ground)
    {
        var o = root.position;
        var looks = LooksOf(plan.theme.id);
        var front = new GameObject("Waterfront").transform;
        front.SetParent(root, false);
        int walls = 0, bollards = 0, decks = 0;
        float wallMetres = 0f, deckMetres = 0f, fillMetres = 0f;
        foreach (var e in plan.waterfront)
        {
            if (e.kind == CityEdgeKind.Quay)
            {
                for (int k = 1; k < e.edge.Count; k++)
                {
                    var a = e.edge[k - 1];
                    var b = e.edge[k];
                    float len = (b - a).magnitude;
                    if (len < 0.05f) continue;
                    var mid = (a + b) * 0.5f;
                    float bed = Mathf.Min(ground(mid), seaLevel - WallUnder);
                    Built(front, "Quay wall", new Vector3(mid.x, e.top, mid.y), b - a, len, e.top - bed, WallThick, plan.theme.id, looks, k);
                    wallMetres += len;
                    walls++;
                }
                for (int k = 1; k < e.line.Count; k++)
                {
                    var a = e.line[k - 1];
                    var b = e.line[k];
                    float len = (b - a).magnitude;
                    if (len < 0.05f) continue;
                    var mid = (a + b) * 0.5f;
                    float foot = Mathf.Min(Mathf.Min(Mathf.Min(ground(a), ground(b)), ground(mid)) - FillUnder, seaLevel - WallUnder);
                    Built(front, "Quay fill", new Vector3(mid.x, e.top, mid.y), b - a, len, e.top - foot, (e.half + CityShore.FillPad) * 2f, plan.theme.id, looks, k);
                    fillMetres += len;
                }
                foreach (var (a, b, half, k) in Backs(e, ground))
                {
                    var mid = (a + b) * 0.5f;
                    float foot = Mathf.Min(Mathf.Min(ground(a), Mathf.Min(ground(b), ground(mid))) - FillUnder, seaLevel - WallUnder);
                    Built(front, "Quay back", new Vector3(mid.x, e.top - CornerLower, mid.y), b - a, (b - a).magnitude, e.top - CornerLower - foot, half * 2f, plan.theme.id, looks, k);
                }
                for (int k = 1; k + 1 < e.line.Count; k++) Corner(front, e, k, seaLevel - WallUnder, ground, plan.theme.id, looks);
                foreach (var m in e.moorings)
                {
                    if (CityFurniture.PieceOf(plan.theme.id, "bollard") != null) continue;
                    KitDrawn.Post(front, new Vector3(m.x + o.x, e.top, m.y + o.z), new Vector3(m.x + o.x, e.top + BollardHigh, m.y + o.z), BollardThick, KitDrawn.Paint(KitLook.Log));
                    bollards++;
                }
            }
            else if (e.kind == CityEdgeKind.Boardwalk)
            {
                float postAt = 0f;
                for (int k = 1; k < e.line.Count; k++)
                {
                    var a = e.line[k - 1];
                    var b = e.line[k];
                    float len = (b - a).magnitude;
                    if (len < 0.05f) continue;
                    float ha = k - 1 < e.heights.Count ? e.heights[k - 1] : e.top, hb = k < e.heights.Count ? e.heights[k] : e.top;
                    var mid = (a + b) * 0.5f;
                    float top = Mathf.Max(ha, hb);
                    Slab(front, "Boardwalk", new Vector3(mid.x, top - DeckThick * 0.5f, mid.y), b - a, len, DeckThick, e.half * 2f, "Log", CityLooks.Opening);
                    var walk = new GameObject("Boardwalk slats").transform;
                    walk.SetParent(front, false);
                    walk.localPosition = new Vector3(mid.x, top, mid.y);
                    walk.localRotation = Quaternion.LookRotation(new Vector3((b - a).x, 0f, (b - a).y));
                    Slats(walk, Vector3.zero, e.half * 2f, len + 0.05f, looks?.deck ?? CityLooks.WornPlank);
                    deckMetres += len;
                    decks++;
                    for (; postAt <= deckMetres; postAt += DeckPostsEvery)
                    {
                        var p = Vector2.Lerp(a, b, Mathf.InverseLerp(deckMetres - len, deckMetres, postAt));
                        float bed = Mathf.Min(ground(p), seaLevel - 0.5f);
                        if (bed < top - DeckThick) KitDrawn.Post(front, new Vector3(p.x + o.x, bed - 0.3f, p.y + o.z), new Vector3(p.x + o.x, top - DeckThick, p.y + o.z), 0.25f, KitDrawn.Paint(KitLook.Log));
                    }
                }
            }
        }
        return string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0} quay wall pieces, {1:0} m; {2} bollards; {3} boardwalk pieces, {4:0} m; {5:0} m of quay built solid", walls, wallMetres, bollards, decks, deckMetres, fillMetres);
    }

    public const float SlatEvery = 0.32f, SlatGap = 0.05f, SlatThick = 0.07f, SlatProud = 0.012f;

    public static int Slats(Transform parent, Vector3 deckTop, float wide, float length, string look)
    {
        var r = new KitRecipe("quay", "deck", BuildingRole.Furniture, true, wide, length, 0) { Bones = BoneForm.Plain };
        int n = Mathf.Max(1, Mathf.RoundToInt(length / SlatEvery));
        float each = length / n, y = deckTop.y + SlatProud;
        for (int i = 0; i < n; i++)
        {
            float a = i * each + SlatGap * 0.5f, b = a + each - SlatGap;
            r.Box(look, new Vector3(0f, y - SlatThick, a), new Vector3(wide, y, b));
        }
        var mesh = new KitMesh();
        mesh.Add(r, Vector3.zero, Quaternion.identity);
        if (CommandLine.Has(KitBuildings.WholeFlag)) KitGrain.LaidAll(mesh);
        var drawn = KitDrawn.Draw(parent, "Deck slats", mesh, false);
        drawn.localPosition = new Vector3(deckTop.x - wide * 0.5f, 0f, deckTop.z - length * 0.5f);
        return n;
    }

    public const float CapThick = 0.14f, CapOver = 0.05f, CapSteps = 0.006f;

    const float CornerFrom = 0.03f, CornerLower = 0.012f;

    static void Corner(Transform front, CityEdge e, int k, float bed, System.Func<Vector2, float> ground, string theme, Looks? looks)
    {
        Vector2 at = e.line[k], into = (at - e.line[k - 1]).normalized, on = (e.line[k + 1] - at).normalized, along = into + on;
        float turn = Vector2.Angle(into, on) * Mathf.Deg2Rad * 0.5f, half = e.half + CityShore.FillPad;
        if (turn < CornerFrom || along.sqrMagnitude < 1e-4f) return;
        float foot = Mathf.Min(Mathf.Min(ground(at), Mathf.Min(ground((at + e.line[k - 1]) * 0.5f), ground((at + e.line[k + 1]) * 0.5f))) - FillUnder, bed);
        Built(front, "Quay corner", new Vector3(at.x, e.top - CornerLower, at.y), along, 2f * half * Mathf.Sin(turn), e.top - CornerLower - foot, 2f * half * Mathf.Cos(turn), theme, looks, k);
    }

    public static void QuaysUnderfoot(CityPlan plan, CityUnderfoot underfoot, System.Func<Vector2, float> ground)
    {
        foreach (var e in plan.waterfront)
            if (e.kind == CityEdgeKind.Quay)
            {
                for (int k = 1; k < e.line.Count; k++) underfoot.Add(e.line[k - 1], e.line[k], e.half + CityShore.FillPad, e.top);
                foreach (var (a, b, half, _) in Backs(e, ground)) underfoot.Add(a, b, half, e.top);
            }
    }

    const float BackMost = 13.5f, BackStep = 0.5f, BackLevel = 0.3f, BackIn = 1f;

    static float Back(CityEdge e, int k, System.Func<Vector2, float> ground)
    {
        var from = (e.line[k] + e.line[k - 1]) * 0.5f + Inland(e, k) * (e.half + CityShore.FillPad);
        for (float d = 0f; d <= BackMost; d += BackStep)
            if (ground(from + Inland(e, k) * d) >= e.top - BackLevel) return d;
        return -1f;
    }

    static Vector2 Inland(CityEdge e, int k)
    {
        var along = e.line[k] - e.line[k - 1];
        var inland = new Vector2(along.y, -along.x).normalized;
        return Vector2.Dot(inland, e.line[k] - e.edge[k]) < 0f ? -inland : inland;
    }

    static List<(Vector2 a, Vector2 b, float half, int k)> Backs(CityEdge e, System.Func<Vector2, float> ground)
    {
        var laid = new List<(Vector2, Vector2, float, int)>();
        if (e.edge.Count != e.line.Count) return laid;
        int n = e.line.Count;
        var deep = new float[n];
        for (int k = 1; k < n; k++) deep[k] = Back(e, k, ground);
        for (int k = 1; k < n; k++)
        {
            float before = k > 1 ? deep[k - 1] : -1f, after = k + 1 < n ? deep[k + 1] : -1f, d = deep[k] >= 0f ? deep[k] : before > 0f && after > 0f ? Mathf.Max(before, after) : 0f;
            if (d <= 0f) continue;
            var on = (e.line[k] - e.line[k - 1]).normalized;
            float Past(int other) => 0.1f + (d + e.half + CityShore.FillPad) * Mathf.Tan(Mathf.Min(60f, Vector2.Angle(on, e.line[other] - e.line[other - 1])) * 0.5f * Mathf.Deg2Rad);
            var shift = Inland(e, k) * (e.half + CityShore.FillPad - BackIn * 0.5f + d * 0.5f);
            laid.Add((e.line[k - 1] - on * (k > 1 ? Past(k - 1) : 0f) + shift, e.line[k] + on * (k + 1 < n ? Past(k + 1) : 0f) + shift, (d + BackIn) * 0.5f, k));
        }
        return laid;
    }

    static void Built(Transform parent, string name, Vector3 top, Vector2 along, float length, float high, float wide, string theme, Looks? looks, int which)
    {
        float under = CapSteps * (which % 3), half = wide * 0.5f, end = length * 0.5f + 0.025f;
        string wall = KitBuildings.StreetWall(theme) ?? looks?.wall ?? CityLooks.CliffWorn, cap = looks?.paved ?? wall;
        var r = new KitRecipe(theme, "quay body", BuildingRole.Street, true, wide, length, which) { Bones = BoneForm.Plain };
        r.Box(wall, new Vector3(-half, -high, -end), new Vector3(half, -CapThick, end));
        r.Box(cap, new Vector3(-half - CapOver, -CapThick, -end), new Vector3(half + CapOver, -under, end));
        var mesh = new KitMesh();
        mesh.Add(r, Vector3.zero, Quaternion.identity);
        if (KitBuildings.Grained(theme)) KitGrain.LaidAll(mesh);
        var drawn = KitDrawn.Draw(parent, name, mesh, false);
        drawn.localPosition = top;
        drawn.localRotation = Quaternion.LookRotation(new Vector3(along.x, 0f, along.y));
        var solid = drawn.gameObject.AddComponent<BoxCollider>();
        solid.center = Vector3.down * (high * 0.5f);
        solid.size = new Vector3(wide, high, length + 0.05f);
    }

    static void Slab(Transform parent, string name, Vector3 centre, Vector2 along, float length, float high, float wide, string look, string cityLook = null)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name;
        go.transform.SetParent(parent, false);
        go.transform.localPosition = centre;
        go.transform.localRotation = Quaternion.LookRotation(new Vector3(along.x, 0f, along.y));
        go.transform.localScale = new Vector3(wide, high, length + 0.05f);
        var r = go.GetComponent<MeshRenderer>();
        r.sharedMaterial = cityLook != null ? KitDrawn.Material(cityLook) : Material(look);
    }
}
