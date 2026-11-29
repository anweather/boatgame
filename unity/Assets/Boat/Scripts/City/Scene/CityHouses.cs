using System.Collections.Generic;
using UnityEngine;

// The city's buildings and street signs drawn (C39): CityBlocks' walls, roofs and doors as three meshes in the city's own colours (its walls' and roofs' materials as its own looks colour them, CityLooks.ColourOf; the kit's stone, thatch and doorway looks painted so), drawn from both sides, a box collider a walled block (an open one's posts are not solid), and a building made to be entered (C59) its shell's boxes and door ramps (CityBlocks.held) on one object a building, at its corner and turn; and a name sign at each end of every main and side street (the plan's street-corner signs, CitySign "street corner"): a post SignBeside the street and SignIn from its end (C71: never on another street, SignClear off its edge, OnAStreet: tried on the street's other side, then SignIn farther in at a time to SignFarthestIn, else left out; one stood in the main street's way at a corner and stopped the scripted walk in Mawas), a board across the way one walks lettered on both faces with the street's name, readable from 10 m (the scene's own letters material, which hides the far face's letters behind the board; the font's own draws through it, mirrored). The buildings from their recipes are drawn in tiles of BonesTile metres, each a near mesh with the bones round (KitMesh's bones) while the tile stands over BonesNearOver of the screen's height and a far one with the bones as their boxes (plainBones) and no rooms' floors (leavesWithin, C59) to BonesFarOver; their door leaves not in either (C64: each a body of its own on its hinge, City/Game/CityIndoorsShown) (C49: a city of round bones is 1.25 million triangles), without the pieces laid between and before the buildings (C53: the fences, walls, racks, lines, middens, plants, play things and the quay's goods, a recipe of the furniture's role; thinned counts their solids), which are a pixel or two past the near mesh's reach.
public static class CityHouses
{
    public const float BonesTile = 64f, BonesNearOver = 0.25f, BonesFarOver = 0.004f;
    public const float SignBeside = 0.6f, SignIn = 2f, SignHigh = 2.4f, BoardLeast = 1.2f, LetterWide = 0.17f, BoardHigh = 0.45f, Letters = 0.045f;

    public static Color ColourOf(CityPlan plan, string entry, Color otherwise)
    {
        foreach (var l in CityLooks.All)
            if (l.city == plan.theme.id && l.entry == entry) return CityLooks.ColourOf(l.biome, l.source, l.entry);
        return otherwise;
    }

    static Material Painted(string look, Color colour)
    {
        var from = KitPaints.Of(look);
        if (from == null) return null;
        var m = new Material(from) { name = from.name + " (city)" };
        m.SetColor("_BaseColor", colour);
        m.SetFloat("_Cull", 0f);
        return m;
    }

    static void Drawn(Transform root, string name, CityBlocks.Skin skin, Material m)
    {
        var go = new GameObject(name);
        go.transform.SetParent(root, false);
        var mesh = new Mesh { name = name, indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 };
        mesh.SetVertices(skin.vertices);
        mesh.SetTriangles(skin.triangles, 0);
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        go.AddComponent<MeshFilter>().sharedMesh = mesh;
        go.AddComponent<MeshRenderer>().sharedMaterial = m;
    }

    public static int thinned;

    public static void Blocks(Transform root, CityPlan plan, CityBlocks blocks)
    {
        thinned = 0;
        var houses = new GameObject("Buildings").transform;
        houses.SetParent(root, false);
        var wall = ColourOf(plan, plan.materials.wall, new Color(0.8f, 0.76f, 0.68f));
        var roof = ColourOf(plan, plan.materials.roof, new Color(0.45f, 0.36f, 0.24f));
        Drawn(houses, "Walls", blocks.walls, Painted("Stone", wall));
        Drawn(houses, "Roofs", blocks.roofs, Painted("Thatch", roof));
        Drawn(houses, "Doors", blocks.doors, Painted("Opening", new Color(0.07f, 0.055f, 0.04f)));
        if (blocks.cradle.vertices.Count > 0)
        {
            Drawn(houses, "The ship's cradle", blocks.cradle, KitPaints.Of("Log"));
        }
        if (blocks.kits.Count > 0)
        {
            var all = new GameObject("Buildings from their recipes").transform;
            all.SetParent(houses, false);
            var tiles = new Dictionary<long, (KitMesh near, KitMesh far)>();
            var walkedInto = new KitMesh { plainBones = true, leavesApart = true };
            foreach (var k in blocks.kits)
            {
                if (k.WalkedInto) walkedInto.Add(k.recipe, k.corner, k.turn, k.mirrored);
                long key = ((long)Mathf.FloorToInt(k.corner.x / BonesTile) << 32) ^ (uint)Mathf.FloorToInt(k.corner.z / BonesTile);
                if (!tiles.TryGetValue(key, out var t)) tiles[key] = t = (new KitMesh { leavesApart = true }, new KitMesh { plainBones = true, leavesWithin = true });
                t.near.Add(k.recipe, k.corner, k.turn, k.mirrored);
                if (k.recipe.role != BuildingRole.Furniture || BoneWall.Part(k.recipe.type) != null) t.far.Add(k.recipe, k.corner, k.turn, k.mirrored);
                else thinned += k.recipe.near.Count;
            }
            foreach (var t in tiles.Values)
            {
                var tile = new GameObject("Tile").transform;
                tile.SetParent(all, false);
                var near = KitDrawn.Draw(tile, "Near", t.near, false).GetComponentsInChildren<Renderer>();
                var far = KitDrawn.Draw(tile, "Far", t.far, false).GetComponentsInChildren<Renderer>();
                var lod = tile.gameObject.AddComponent<LODGroup>();
                lod.SetLODs(new[] { new LOD(BonesNearOver, near), new LOD(BonesFarOver, far) });
                lod.RecalculateBounds();
            }
            if (walkedInto.Triangles > 0)
                foreach (var r in KitDrawn.Draw(all, "Open buildings, solid", walkedInto, true).GetComponentsInChildren<Renderer>())
                    r.enabled = false;
        }
        var solid = new GameObject("Buildings, solid").transform;
        solid.SetParent(houses, false);
        foreach (var (k, boxes) in blocks.held)
        {
            var laid = blocks.kits[k];
            var go = new GameObject("Shell, " + laid.recipe.type);
            go.transform.SetParent(solid, false);
            go.transform.localPosition = laid.corner;
            go.transform.localRotation = laid.turn;
            foreach (var (centre, size, turn) in boxes)
            {
                if (turn == Quaternion.identity)
                {
                    var c = go.AddComponent<BoxCollider>();
                    c.center = centre;
                    c.size = size;
                    continue;
                }
                var tilted = new GameObject("Ramp");
                tilted.transform.SetParent(go.transform, false);
                tilted.transform.localPosition = centre;
                tilted.transform.localRotation = turn;
                tilted.AddComponent<BoxCollider>().size = size;
            }
        }
        foreach (var b in blocks.blocks)
        {
            if (b.open) continue;
            var go = new GameObject("Block");
            go.transform.SetParent(solid, false);
            go.transform.localPosition = b.centre;
            go.transform.localRotation = Quaternion.Euler(0f, b.yaw, 0f);
            go.AddComponent<BoxCollider>().size = b.size;
        }
    }

    static Material lettered;

    static Material Lettered(Font font, Material letters)
    {
        if (letters == null) return font.material;
        if (lettered == null)
        {
            lettered = new Material(letters) { name = "City letters (the font's)" };
            Font.textureRebuilt += f => { if (f == font && lettered != null) lettered.SetTexture("_BaseMap", f.material.mainTexture); };
        }
        lettered.SetTexture("_BaseMap", font.material.mainTexture);
        return lettered;
    }

    public const float SignClear = 0.4f, SignFarthestIn = 12f;

    public static int SignsMoved, SignsLeftOut;

    public static Rect[] StreetBounds(CityPlan plan)
    {
        var b = new Rect[plan.streets.Count];
        for (int i = 0; i < b.Length; i++)
        {
            var w = plan.streets[i].way;
            float lx = float.MaxValue, lz = float.MaxValue, hx = float.MinValue, hz = float.MinValue;
            foreach (var q in w.points)
            {
                lx = Mathf.Min(lx, q.x);
                lz = Mathf.Min(lz, q.z);
                hx = Mathf.Max(hx, q.x);
                hz = Mathf.Max(hz, q.z);
            }
            float pad = w.halfWidth + SignClear;
            b[i] = Rect.MinMaxRect(lx - pad, lz - pad, hx + pad, hz + pad);
        }
        return b;
    }

    public static bool SignSpot(CityPlan plan, Rect[] bounds, Vector2 end, Vector2 along, Vector2 side, float beside, out Vector2 at)
    {
        for (float back = SignIn; back <= SignFarthestIn; back += SignIn)
            foreach (float hand in new[] { 1f, -1f })
            {
                at = end + along * back + side * (beside * hand);
                if (!OnAStreet(plan, bounds, at)) return true;
                if (back == SignIn && hand > 0f) SignsMoved++;
            }
        at = default;
        return false;
    }

    public static bool OnAStreet(CityPlan plan, Rect[] bounds, Vector2 at)
    {
        for (int i = 0; i < plan.streets.Count; i++)
        {
            if (!bounds[i].Contains(at)) continue;
            var w = plan.streets[i].way;
            if (w.Nearest(at, out _) < w.halfWidth + SignClear) return true;
        }
        return false;
    }

    public static int Signs(Transform root, CityPlan plan, System.Func<Vector2, float> ground, Material letters)
    {
        SignsMoved = SignsLeftOut = 0;
        var bounds = StreetBounds(plan);
        var signs = new GameObject("Street signs").transform;
        signs.SetParent(root, false);
        var font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        var byName = new Dictionary<string, CityStreet>();
        foreach (var s in plan.streets)
            if (s.name != null && !byName.ContainsKey(s.name)) byName[s.name] = s;
        int n = 0;
        foreach (var sign in plan.signs)
        {
            if (sign.on != "street corner" || !byName.TryGetValue(sign.words, out var street)) continue;
            var pts = street.way.points;
            if (pts.Count < 2) continue;
            bool first = (new Vector2(pts[0].x, pts[0].z) - sign.at).sqrMagnitude < (new Vector2(pts[pts.Count - 1].x, pts[pts.Count - 1].z) - sign.at).sqrMagnitude;
            var end = first ? pts[0] : pts[pts.Count - 1];
            var next = first ? pts[1] : pts[pts.Count - 2];
            var along = new Vector2(next.x - end.x, next.z - end.z);
            if (along.sqrMagnitude < 1e-6f) continue;
            along.Normalize();
            var side = new Vector2(along.y, -along.x);
            if (!SignSpot(plan, bounds, new Vector2(end.x, end.z), along, side, Mathf.Max(0.6f, street.way.halfWidth) + SignBeside, out var at))
            {
                SignsLeftOut++;
                continue;
            }
            float foot = ground(at);
            var post = new GameObject("Sign, " + street.name).transform;
            post.SetParent(signs, false);
            post.localPosition = new Vector3(at.x, foot, at.y);
            post.localRotation = Quaternion.LookRotation(new Vector3(along.x, 0f, along.y));
            KitDrawn.Post(post, post.position, post.position + Vector3.up * (SignHigh + BoardHigh * 0.5f), 0.1f, KitPaints.Of("Pole"));
            float wide = Mathf.Max(BoardLeast, street.name.Length * LetterWide + 0.3f);
            var board = GameObject.CreatePrimitive(PrimitiveType.Cube);
            board.name = "Board";
            Object.Destroy(board.GetComponent<Collider>());
            board.transform.SetParent(post, false);
            board.transform.localPosition = new Vector3(-wide * 0.5f + 0.05f, SignHigh, 0f);
            board.transform.localScale = new Vector3(wide, BoardHigh, 0.05f);
            var plank = KitPaints.Of("WornPlank");
            if (plank != null) board.GetComponent<MeshRenderer>().sharedMaterial = plank;
            for (int face = 0; face < 2; face++)
            {
                var t = new GameObject("Lettering").AddComponent<TextMesh>();
                t.transform.SetParent(post, false);
                t.transform.localPosition = new Vector3(-wide * 0.5f + 0.05f, SignHigh, face == 0 ? -0.03f : 0.03f);
                t.transform.localRotation = Quaternion.Euler(0f, face == 0 ? 0f : 180f, 0f);
                t.font = font;
                t.fontSize = 64;
                t.characterSize = Letters;
                t.anchor = TextAnchor.MiddleCenter;
                t.alignment = TextAlignment.Center;
                t.color = new Color(0.08f, 0.06f, 0.04f);
                t.text = street.name;
                t.GetComponent<MeshRenderer>().sharedMaterial = Lettered(font, letters);
            }
            n++;
        }
        if (lettered != null) lettered.SetTexture("_BaseMap", font.material.mainTexture);
        return n;
    }
}
