using System.Collections.Generic;
using UnityEngine;

// The city's buildings and street signs drawn (C39): CityBlocks' walls, roofs and doors as three meshes in the city's own colours (its walls' and roofs' materials as its own looks colour them, CityLooks.ColourOf; the kit's stone and thatch looks painted so, its doors the kit's doorway as the library paints it), drawn from both sides, a box collider a walled block (an open one's posts are not solid), and a building made to be entered (C59) its shell's boxes and door ramps (CityBlocks.held) on one object a building, at its corner and turn; and a name sign at each end of every main and side street (the plan's street-corner signs, CitySign "street corner"): a post SignBeside the street and SignIn from its end (C71: never on another street, SignClear off its edge, OnAStreet: tried on the street's other side, then SignIn farther in at a time to SignFarthestIn, else left out; one stood in the main street's way at a corner and stopped the scripted walk in Mawas), a board across the way one walks lettered on both faces with the street's name, readable from 10 m and drawn to StandIns.CityWhole (F47: past it a board is a few pixels; before, every sign's four draws went on to the island's line), the letters LettersOff (3 cm) off each face (C86: 5 mm before, under the world's own precision at a city 100 km out, so the board hid them at some distances) (the scene's own letters material, which hides the far face's letters behind the board; the font's own draws through it, mirrored). The buildings from their recipes are drawn in tiles of BonesTile metres, each an LODGroup of three levels by StandIns' metres (F47, D53, KitLevels: cross-faded by a dither): whole, the bones round (KitMesh's bones), to StandIns.CityWhole; plain (KitMesh.plain: the bones as their boxes, round shapes squared, small parts left out, no rooms' floors, leavesWithin, C59) to StandIns.CityPlain; and block (KitMesh.AddBlock: the recipes' block lists, the walls' parts as their boxes) to StandIns.CityBlockTo, past the island's shown line; the plain and block levels one mesh a tile in the looks' colours (KitDrawn.Paletted), the whole one a mesh a look; their door leaves in none (C64: each a body of its own on its hinge, City/Game/CityIndoorsShown) (C49: a city of round bones is 1.25 million triangles), without the pieces laid between and before the buildings (C53: the fences, walls, racks, lines, middens, plants, play things and the quay's goods, a recipe of the furniture's role; thinned counts their solids), which are a pixel or two past the near mesh's reach.
public static class CityHouses
{
    public const float BonesTile = 64f;
    public const float SignBeside = 0.6f, SignIn = 2f, SignHigh = 2.4f, BoardLeast = 1.2f, LetterWide = 0.17f, BoardHigh = 0.45f, Letters = 0.045f, BoardThick = 0.05f, LettersOff = 0.03f;

    public static Color ColourOf(CityPlan plan, string entry, Color otherwise)
    {
        foreach (var l in CityLooks.All)
            if (l.city == plan.theme.id && l.entry == entry) return CityLooks.ColourOf(l.biome, l.source, l.entry);
        return otherwise;
    }

    static Material Painted(string look)
    {
        var from = KitPaints.Of(look);
        if (from == null) return null;
        var m = new Material(from) { name = from.name + " (city)" };
        m.SetFloat("_Cull", 0f);
        return m;
    }

    static Material Painted(string look, Color colour)
    {
        var m = Painted(look);
        m?.SetColor("_BaseColor", colour);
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

    public sealed class HouseTile
    {
        public Vector3 at;
        public readonly KitMesh whole = new() { leavesApart = true }, plain = new() { plain = true, plainBones = true, leavesWithin = true, leavesApart = true }, block = new() { plain = true, plainBones = true, leavesWithin = true, leavesApart = true }, walkedInto = new() { plainBones = true, leavesApart = true };
        public int kits;
    }

    public sealed class Tiled
    {
        public readonly List<HouseTile> tiles = new();
        public int thinned;
    }

    public static Tiled TilesOf(CityBlocks blocks)
    {
        var made = new Tiled();
        var tiles = new Dictionary<long, HouseTile>();
        var kitsOf = new List<List<CityBlocks.Laid>>();
        foreach (var k in blocks.kits)
        {
            long key = ((long)Mathf.FloorToInt(k.corner.x / BonesTile) << 32) ^ (uint)Mathf.FloorToInt(k.corner.z / BonesTile);
            if (!tiles.TryGetValue(key, out var t))
            {
                tiles[key] = t = new HouseTile();
                made.tiles.Add(t);
                kitsOf.Add(new List<CityBlocks.Laid>());
            }
            kitsOf[made.tiles.IndexOf(t)].Add(k);
            t.at += k.corner;
            t.kits++;
            if (k.recipe.role == BuildingRole.Furniture && BoneWall.Part(k.recipe.type) == null && k.recipe.type != BoneFieldWall.Name) made.thinned += k.recipe.near.Count;
        }
        System.Threading.Tasks.Parallel.For(0, made.tiles.Count, i =>
        {
            var t = made.tiles[i];
            foreach (var k in kitsOf[i])
            {
                if (k.WalkedInto) t.walkedInto.Add(k.recipe, k.corner, k.turn, k.mirrored);
                t.whole.Add(k.recipe, k.corner, k.turn, k.mirrored);
                if (k.recipe.role == BuildingRole.Furniture && BoneWall.Part(k.recipe.type) == null && k.recipe.type != BoneFieldWall.Name) continue;
                t.plain.Add(k.recipe, k.corner, k.turn, k.mirrored);
                t.block.AddBlock(k.recipe, k.corner, k.turn, k.mirrored);
            }
            t.at /= Mathf.Max(1, t.kits);
        });
        return made;
    }

    public static Transform Houses(Transform root) => Child(root, "Buildings");

    public static Transform Child(Transform parent, string name)
    {
        var t = new GameObject(name).transform;
        t.SetParent(parent, false);
        return t;
    }

    public static void Plain(Transform houses, CityPlan plan, CityBlocks blocks)
    {
        var wall = ColourOf(plan, plan.materials.wall, new Color(0.8f, 0.76f, 0.68f));
        var roof = ColourOf(plan, plan.materials.roof, new Color(0.45f, 0.36f, 0.24f));
        Drawn(houses, "Walls", blocks.walls, Painted("Stone", wall));
        Drawn(houses, "Roofs", blocks.roofs, Painted("Thatch", roof));
        Drawn(houses, "Doors", blocks.doors, Painted("Opening"));
        if (blocks.cradle.vertices.Count > 0) Drawn(houses, "The ship's cradle", blocks.cradle, KitPaints.Of("Log"));
    }

    public const string WholeLevel = "Whole", PlainLevel = "Plain", BlockLevel = "Block";

    public static void Tile(Transform all, HouseTile t)
    {
        var tile = Child(all, "Tile");
        var whole = KitDrawn.Draw(tile, WholeLevel, t.whole, false).GetComponentsInChildren<Renderer>();
        Lods(tile, whole, One(KitDrawn.Paletted(tile, PlainLevel, t.plain)), One(KitDrawn.Paletted(tile, BlockLevel, t.block)));
    }

    public static Renderer[] One(Renderer r) => r == null ? null : new[] { r };

    public static void Lods(Transform tile, Renderer[] whole, Renderer[] plain, Renderer[] block)
    {
        var lod = tile.GetComponent<LODGroup>();
        if (lod == null) lod = tile.gameObject.AddComponent<LODGroup>();
        KitLevels.Set(lod, new[] { whole, plain, block }, new[] { StandIns.CityWhole, StandIns.CityPlain, StandIns.CityBlockTo });
    }

    public static void WalkedInto(Transform all, KitMesh walkedInto)
    {
        if (walkedInto.Triangles <= 0) return;
        foreach (var r in KitDrawn.Draw(all, "Open buildings, solid", walkedInto, true).GetComponentsInChildren<Renderer>())
            r.enabled = false;
    }

    public static void Blocks(Transform root, CityPlan plan, CityBlocks blocks, Tiled tiled = null)
    {
        tiled ??= TilesOf(blocks);
        thinned = tiled.thinned;
        var houses = Houses(root);
        Plain(houses, plan, blocks);
        if (blocks.kits.Count > 0)
        {
            var all = Child(houses, "Buildings from their recipes");
            foreach (var t in tiled.tiles)
            {
                Tile(all, t);
                WalkedInto(all, t.walkedInto);
            }
        }
        Solid(houses, blocks);
    }

    public static void Solid(Transform houses, CityBlocks blocks)
    {
        var solid = Solids(houses);
        foreach (var (k, boxes) in blocks.held) Shell(solid, blocks, k, boxes);
        foreach (var b in blocks.blocks) Block(solid, b);
    }

    public static Transform Solids(Transform houses) => Child(houses, "Buildings, solid");

    public static void Shell(Transform solid, CityBlocks blocks, int k, List<(Vector3 centre, Vector3 size, Quaternion turn)> boxes)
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

    public static void Block(Transform solid, CityBlocks.Block b)
    {
        if (b.open) return;
        var go = new GameObject("Block");
        go.transform.SetParent(solid, false);
        go.transform.localPosition = b.centre;
        go.transform.localRotation = Quaternion.Euler(0f, b.yaw, 0f);
        go.AddComponent<BoxCollider>().size = b.size;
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

    public readonly struct SignAt
    {
        public readonly string name;
        public readonly Vector2 at, along;
        public readonly float foot;

        public SignAt(string name, Vector2 at, Vector2 along, float foot)
        {
            this.name = name;
            this.at = at;
            this.along = along;
            this.foot = foot;
        }
    }

    public static List<SignAt> SignSpots(CityPlan plan, System.Func<Vector2, float> ground)
    {
        SignsMoved = SignsLeftOut = 0;
        var spots = new List<SignAt>();
        var bounds = StreetBounds(plan);
        var byName = new Dictionary<string, CityStreet>();
        foreach (var s in plan.streets)
            if (s.name != null && !byName.ContainsKey(s.name)) byName[s.name] = s;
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
            spots.Add(new SignAt(street.name, at, along, ground(at)));
        }
        return spots;
    }

    public static Transform SignsRoot(Transform root) => Child(root, "Street signs");

    public static void Sign(Transform signs, SignAt s, Material letters)
    {
        var font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        var post = new GameObject("Sign, " + s.name).transform;
        post.SetParent(signs, false);
        post.localPosition = new Vector3(s.at.x, s.foot, s.at.y);
        post.localRotation = Quaternion.LookRotation(new Vector3(s.along.x, 0f, s.along.y));
        KitDrawn.Post(post, post.position, post.position + Vector3.up * (SignHigh + BoardHigh * 0.5f), 0.1f, KitPaints.Of("Pole"));
        float wide = Mathf.Max(BoardLeast, s.name.Length * LetterWide + 0.3f);
        var board = GameObject.CreatePrimitive(PrimitiveType.Cube);
        board.name = "Board";
        Object.Destroy(board.GetComponent<Collider>());
        board.transform.SetParent(post, false);
        board.transform.localPosition = new Vector3(-wide * 0.5f + 0.05f, SignHigh, 0f);
        board.transform.localScale = new Vector3(wide, BoardHigh, BoardThick);
        var plank = KitPaints.Of("WornPlank");
        if (plank != null) board.GetComponent<MeshRenderer>().sharedMaterial = plank;
        for (int face = 0; face < 2; face++)
        {
            var t = new GameObject("Lettering").AddComponent<TextMesh>();
            t.transform.SetParent(post, false);
            t.transform.localPosition = new Vector3(-wide * 0.5f + 0.05f, SignHigh, (face == 0 ? -1f : 1f) * (BoardThick * 0.5f + LettersOff));
            t.transform.localRotation = Quaternion.Euler(0f, face == 0 ? 0f : 180f, 0f);
            t.font = font;
            t.fontSize = 64;
            t.characterSize = Letters;
            t.anchor = TextAnchor.MiddleCenter;
            t.alignment = TextAlignment.Center;
            t.color = new Color(0.08f, 0.06f, 0.04f);
            t.text = s.name;
            t.GetComponent<MeshRenderer>().sharedMaterial = Lettered(font, letters);
        }
        KitLevels.Set(post.gameObject.AddComponent<LODGroup>(), new[] { post.GetComponentsInChildren<Renderer>() }, new[] { StandIns.CityWhole });
    }

    public const string SignLetters = " '-.,0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz";
    static bool warm;

    public static void WarmLetters(string more = "")
    {
        if (warm && more.Length == 0) return;
        warm = true;
        float from = GameClock.RealSeconds;
        Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf").RequestCharactersInTexture(SignLetters + more, 64);
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "CITY the signs' letters drawn into the font's texture in {0:0.0} ms", (GameClock.RealSeconds - from) * 1000f));
    }

    public static void SignsLettered()
    {
        var font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (lettered != null) lettered.SetTexture("_BaseMap", font.material.mainTexture);
    }

    public static int Signs(Transform root, CityPlan plan, System.Func<Vector2, float> ground, Material letters, List<SignAt> spots = null)
    {
        spots ??= SignSpots(plan, ground);
        var signs = SignsRoot(root);
        foreach (var s in spots) Sign(signs, s, letters);
        SignsLettered();
        return spots.Count;
    }
}
