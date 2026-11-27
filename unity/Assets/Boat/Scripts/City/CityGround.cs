using UnityEngine;

// The city's ground drawn (C38): each of CityPaving's skins made a mesh under the city's root in the building kit's look for its surface (paved streets and squares in stone, lanes in trodden earth), lying on the island's own ground and its collider, so no collider of its own; the quay a plank deck at the plan's freeboard over the sea, solid (a box collider), on piles to the bed; the plan's waterfront (C41, CityPlan.waterfront): a stone wall along each quay stretch's sea edge from under the bed to its top and bollards at its moorings, and the stretch's fill built solid in stone from under the ground to its top across its width (C43: the ground's grid sags a walled fill narrower than its cells, Banks.Masonry), and a boardwalk stretch a plank deck at its heights on posts, each solid.
public static class CityGround
{
    public static KitLook LookOf(CityPaving.Surface s) => s switch
    {
        CityPaving.Surface.Trodden => KitLook.Earth,
        CityPaving.Surface.Planked => KitLook.WornPlank,
        _ => KitLook.Stone,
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
            _ => paved,
        };
    }

    public static Looks? LooksOf(string theme) => theme switch
    {
        "bone" => new Looks("bone.bonesand", "bone.bonesand", "bone.vertebra", "bone.shingle", "bone.shingle", "bone.rib", "bone.vertebra", "bone.vertebra"),
        _ => null,
    };

    static Material MaterialOf(Looks? looks, CityPaving.Surface s) => looks is { } l ? KitDrawn.Material(l.Of(s)) : Material(LookOf(s));

    static void Paint(Transform t, Material m)
    {
        if (m == null) return;
        foreach (var r in t.GetComponentsInChildren<Renderer>()) r.sharedMaterial = m;
    }

    static Material Material(KitLook look)
    {
        var kit = BuildingKit.Instance;
        return kit != null && kit.looks.Length > (int)look ? kit.looks[(int)look] : null;
    }

    public static Transform Draw(Transform root, CityPaving.Skin skin, string theme = null)
    {
        var go = new GameObject("City ground, " + skin.surface.ToString().ToLowerInvariant());
        go.transform.SetParent(root, false);
        var mesh = new Mesh { name = go.name, indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 };
        mesh.SetVertices(skin.vertices);
        mesh.SetUVs(0, skin.uvs);
        mesh.SetTriangles(skin.triangles, 0);
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        go.AddComponent<MeshFilter>().sharedMesh = mesh;
        var r = go.AddComponent<MeshRenderer>();
        r.sharedMaterial = MaterialOf(LooksOf(theme), skin.surface);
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
        r.sharedMaterial = looks is { } lk ? KitDrawn.Material(lk.deck) : Material(KitLook.WornPlank);
        foreach (var p in CityPaving.Piles(plan))
        {
            float bed = Mathf.Min(ground(p), seaLevel - 0.5f);
            if (bed > deck - CityPaving.QuayThick - 0.2f) continue;
            var o = root.position;
            var post = BuildingKit.Post(root, new Vector3(p.x + o.x, bed - 0.5f, p.y + o.z), new Vector3(p.x + o.x, deck - CityPaving.QuayThick, p.y + o.z), looks.HasValue ? PierThick : 0.35f, look: KitLook.Log);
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
                    Slab(front, "Quay wall", new Vector3(mid.x, (bed + e.top) * 0.5f, mid.y), b - a, len, e.top - bed, WallThick, KitLook.Stone, looks?.wall);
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
                    float foot = Mathf.Min(Mathf.Min(ground(a), ground(b)), ground(mid)) - FillUnder;
                    Slab(front, "Quay fill", new Vector3(mid.x, (foot + e.top) * 0.5f, mid.y), b - a, len, e.top - foot, (e.half + CityShore.FillPad) * 2f, KitLook.Stone, looks?.paved);
                    fillMetres += len;
                }
                foreach (var m in e.moorings)
                {
                    if (CityFurniture.PieceOf(plan.theme.id, "bollard") != null) continue;
                    BuildingKit.Post(front, new Vector3(m.x + o.x, e.top, m.y + o.z), new Vector3(m.x + o.x, e.top + BollardHigh, m.y + o.z), BollardThick, look: KitLook.Log);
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
                    Slab(front, "Boardwalk", new Vector3(mid.x, top - DeckThick * 0.5f, mid.y), b - a, len, DeckThick, e.half * 2f, KitLook.WornPlank, looks?.deck);
                    deckMetres += len;
                    decks++;
                    for (; postAt <= deckMetres; postAt += DeckPostsEvery)
                    {
                        var p = Vector2.Lerp(a, b, Mathf.InverseLerp(deckMetres - len, deckMetres, postAt));
                        float bed = Mathf.Min(ground(p), seaLevel - 0.5f);
                        if (bed < top - DeckThick) BuildingKit.Post(front, new Vector3(p.x + o.x, bed - 0.3f, p.y + o.z), new Vector3(p.x + o.x, top - DeckThick, p.y + o.z), 0.25f, look: KitLook.Log);
                    }
                }
            }
        }
        return string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0} quay wall pieces, {1:0} m; {2} bollards; {3} boardwalk pieces, {4:0} m; {5:0} m of quay built solid", walls, wallMetres, bollards, decks, deckMetres, fillMetres);
    }

    static void Slab(Transform parent, string name, Vector3 centre, Vector2 along, float length, float high, float wide, KitLook look, string cityLook = null)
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
