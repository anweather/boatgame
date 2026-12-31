using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The city's buildings and street signs drawn (C39): CityBlocks' walls, roofs and doors as three meshes in the city's own colours (its walls' and roofs' materials as its own looks colour them, with no picture, for these meshes have no places on one, the material library's swatch for each, CityLook.Colour; the kit's stone and thatch looks painted so by the library, MaterialFaces' Coloured, its doors the kit's doorway as the library paints it), drawn from both sides, a box collider a walled block (an open one's posts are not solid), and a building made to be entered (C59) its shell's boxes and door ramps (CityBlocks.held) on one object a building, at its corner and turn; and a name sign at each end of every main and side street (the plan's street-corner signs, CitySign "street corner"): a post SignBeside the street and SignIn from its end (C71: never on another street, SignClear off its edge, OnAStreet: tried on the street's other side, then SignIn farther in at a time to SignFarthestIn, else left out; one stood in the main street's way at a corner and stopped the scripted walk in Mawas), a board across the way one walks lettered on both faces with the street's name, readable from 10 m and drawn to StandIns.CityWhole (F47: past it a board is a few pixels; before, every sign's four draws went on to the island's line), the letters LettersOff (3 cm) off each face (C86: 5 mm before, under the world's own precision at a city 100 km out, so the board hid them at some distances) (the scene's own letters material, which hides the far face's letters behind the board; the font's own draws through it, mirrored). The buildings from their recipes are drawn in tiles of BonesTile metres, each an LODGroup of three levels by StandIns' metres (F47, D53, KitLevels: cross-faded by a dither): whole, the bones round (KitMesh's bones), to StandIns.CityWhole; plain (KitMesh.plain: the bones as their boxes, round shapes squared, small parts left out, no rooms' floors, leavesWithin, C59) to StandIns.CityPlain; and block (KitMesh.AddBlock: the recipes' block lists, the walls' parts as their boxes; since #477 some sixty triangles that keep the building's outline, painted, CityAfar) to StandIns.CityBlockTo, past the island's shown line; the plain level one mesh a tile in the looks' colours (KitDrawn.Paletted), the block one in the city's one picture (KitDrawn.Afar), the whole one a mesh a look; their door leaves in none (C64: each a body of its own on its hinge, City/Game/CityIndoorsShown) (C49: a city of round bones is 1.25 million triangles), without the pieces laid between and before the buildings (C53: the fences, walls, racks, lines, middens, plants, play things and the quay's goods, a recipe of the furniture's role; thinned counts their solids), which are a pixel or two past the near mesh's reach.
public static class CityHouses
{
    public const float BonesTile = 64f;
    public const float SignHigh = 2.4f, BoardLeast = 1.2f, LetterWide = 0.17f, BoardHigh = 0.45f, Letters = 0.045f, BoardThick = 0.05f, BoardEvery = 0.5f, LettersOff = 0.03f;

    static readonly int PictureId = Shader.PropertyToID("_BaseMap");

    static Material Painted(KitLook look, Color? colour = null)
    {
        var from = KitDrawn.Paint(look);
        if (from == null) return null;
        var m = MaterialFaces.Materials.Coloured(look, colour, true, from.name + " (city)");
        m.SetTexture(PictureId, null);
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
        public bool works;
    }

    public sealed class Tiled
    {
        public readonly List<HouseTile> tiles = new();
        public CityAfar afar;
        public System.Action shapedLater;
        public int thinned;
    }

    static bool NearOnly(KitRecipe r) => r.role == BuildingRole.Furniture && BoneWall.Part(r.type) == null && r.type != BoneFieldWall.Name;

    static bool OwnShape(KitRecipe r) => r.type == BoneFieldWall.Name && r.block.Count > 0;

    const float WorksLeast = 0.12f;
    const int WorksPainted = 2;

    public static Tiled TilesOf(CityBlocks blocks, bool grained = false)
    {
        var made = new Tiled();
        var tiles = new Dictionary<(bool, int, int), HouseTile>();
        var kitsOf = new List<List<(CityBlocks.Laid laid, int afar)>>();
        var asked = new List<CityAfar.Asked>();
        foreach (var k in blocks.kits)
        {
            if (blocks.apart.Contains(k.recipe)) continue;
            bool works = EarthworksLaid.Is(k.recipe);
            float wide = works ? EarthworksLaid.Tile : BonesTile;
            var key = (works, Mathf.FloorToInt(k.corner.x / wide), Mathf.FloorToInt(k.corner.z / wide));
            if (!tiles.TryGetValue(key, out var t))
            {
                tiles[key] = t = new HouseTile { works = works };
                made.tiles.Add(t);
                kitsOf.Add(new List<(CityBlocks.Laid, int)>());
            }
            bool nearOnly = works || OwnShape(k.recipe) || NearOnly(k.recipe);
            kitsOf[made.tiles.IndexOf(t)].Add((k, nearOnly ? -1 : asked.Count));
            t.at += k.corner;
            t.kits++;
            if (nearOnly) made.thinned += works || OwnShape(k.recipe) ? 0 : k.recipe.near.Count;
            else asked.Add(new CityAfar.Asked(k.recipe, k.plot != null || k.recipe.type == BoneFieldWall.Name));
        }
        made.afar = CityAfarKept.Toned(asked, AfarWorn.Folder, AfarWorn.Shipped, out var shaped);
        void Afar(int i)
        {
            foreach (var (k, afar) in kitsOf[i])
                if (afar >= 0) made.afar.Lay(afar, made.tiles[i].block, k.corner, k.turn, k.mirrored);
        }
        if (shaped != null) made.shapedLater = () =>
        {
            shaped();
            LowWork.For(0, made.tiles.Count, Afar);
        };
        LowWork.For(0, made.tiles.Count, i =>
        {
            if (shaped == null) Afar(i);
            Fill(made, made.tiles[i], kitsOf[i], grained);
        });
        return made;
    }

    static void Fill(Tiled made, HouseTile t, List<(CityBlocks.Laid laid, int afar)> kits, bool grained)
    {
        var walls = grained && !t.works ? made.afar.WidestWalls(kits.Where(k => k.afar >= 0).Select(k => k.afar)) : null;
        foreach (var (k, afar) in kits)
        {
            if (k.WalkedInto) t.walkedInto.Add(k.recipe, k.corner, k.turn, k.mirrored);
            t.whole.Add(k.recipe, k.corner, k.turn, k.mirrored);
            if (t.works || OwnShape(k.recipe))
            {
                t.plain.Add(k.recipe, k.corner, k.turn, k.mirrored);
                t.block.AddBlock(k.recipe, k.corner, k.turn, k.mirrored);
            }
            if (afar < 0) continue;
            made.afar.Plain(afar, t.plain, k.corner, k.turn, k.mirrored, walls);
        }
        t.at /= Mathf.Max(1, t.kits);
        if (!grained) return;
        if (t.works)
        {
            GrainWidest.Laid(t.plain.skins, WorksLeast, WorksPainted);
            GrainWidest.Laid(t.block.skins, WorksLeast, 1);
        }
        else CityAfar.WallsPainted(t.plain, walls);
        KitGrain.LaidAll(t.whole);
        KitGrain.LaidAll(t.walkedInto);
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
        if (CityColours.Fallen(plan) is { } fallen) Debug.LogWarning(fallen);
        Drawn(houses, "Walls", blocks.walls, Painted(KitLook.Stone, CityColours.Wall(plan)));
        Drawn(houses, "Roofs", blocks.roofs, Painted(KitLook.Thatch, CityColours.Roof(plan)));
        Drawn(houses, "Doors", blocks.doors, Painted(KitLook.Opening));
        if (blocks.cradle.vertices.Count > 0) Drawn(houses, "The ship's cradle", blocks.cradle, KitDrawn.Paint(KitLook.Log));
    }

    public const string WholeLevel = "Whole", PlainLevel = "Plain", BlockLevel = "Block";

    public static Renderer[] One(Renderer r) => r == null ? null : new[] { r };

    public static void Lods(Transform tile, Renderer[] whole, Renderer[] plain, Renderer[] block, bool works = false)
    {
        var lod = tile.GetComponent<LODGroup>();
        if (lod == null) lod = tile.gameObject.AddComponent<LODGroup>();
        KitLevels.Set(lod, new[] { whole, plain, block }, works ? new[] { EarthworksLaid.WholeTo, EarthworksLaid.PaintedTo, StandIns.CityBlockTo } : new[] { StandIns.CityWhole, block == null ? StandIns.CityBlockTo : StandIns.CityPlain, StandIns.CityBlockTo });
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

    public static void Ramps(Transform solid, List<(Vector3 centre, Vector3 size, Quaternion turn)> ramps, int from, int count)
    {
        for (int k = from; k < Mathf.Min(from + count, ramps.Count); k++)
        {
            var go = new GameObject("Street, solid");
            go.transform.SetParent(solid, false);
            go.transform.localPosition = ramps[k].centre;
            go.transform.localRotation = ramps[k].turn;
            go.AddComponent<BoxCollider>().size = ramps[k].size;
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

    public static Transform SignsRoot(Transform root) => Child(root, "Street signs");

    public static void Sign(Transform signs, SignPost s, Material letters)
    {
        var post = new GameObject("Sign, " + s.boards[0].name).transform;
        post.SetParent(signs, false);
        post.localPosition = new Vector3(s.at.x, s.foot, s.at.y);
        post.localRotation = Turned(s.boards[0].along);
        KitDrawn.Post(post, post.position, post.position + Vector3.up * (SignHigh + BoardEvery * (s.boards.Count - 1) + BoardHigh * 0.5f), 0.1f, KitDrawn.Paint(KitLook.Pole));
        for (int k = 0; k < s.boards.Count; k++)
        {
            var on = post;
            if (k > 0)
            {
                on = new GameObject("Board, " + s.boards[k].name).transform;
                on.SetParent(post, false);
                on.localPosition = Vector3.up * (BoardEvery * k);
                on.rotation = post.parent.rotation * Turned(s.boards[k].along);
            }
            Board(on, s.boards[k].name, letters);
        }
        KitLevels.Set(post.gameObject.AddComponent<LODGroup>(), new[] { post.GetComponentsInChildren<Renderer>() }, new[] { StandIns.CityWhole });
    }

    static Quaternion Turned(Vector2 along) => Quaternion.LookRotation(new Vector3(along.x, 0f, along.y));

    static void Board(Transform post, string name, Material letters)
    {
        var font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        float wide = Mathf.Max(BoardLeast, name.Length * LetterWide + 0.3f);
        var board = GameObject.CreatePrimitive(PrimitiveType.Cube);
        board.name = "Board";
        Object.Destroy(board.GetComponent<Collider>());
        board.transform.SetParent(post, false);
        board.transform.localPosition = new Vector3(-wide * 0.5f + 0.05f, SignHigh, 0f);
        board.transform.localScale = new Vector3(wide, BoardHigh, BoardThick);
        var plank = KitDrawn.Paint(KitLook.WornPlank);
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
            t.text = name;
            t.GetComponent<MeshRenderer>().sharedMaterial = Lettered(font, letters);
        }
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
}
