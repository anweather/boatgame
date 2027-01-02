using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Every piece of a great city's laying (LayingPiece), from its sums (CitySums): its ground a mesh a tile of CutTile metres whatever its surfaces, its paving, its quay, each tile of buildings as a block, plain and whole and what is walked into of it, the boxes, signs and furniture; and what a worker makes ready of each. The drawing half (CityLaying) gives each what is then done with it.
public sealed class LayingPieces
{
    public const int BoxesAPiece = 16;
    public const float Everywhere = float.MaxValue, SignTo = StandIns.CityWhole;

    public sealed class Levels
    {
        public CityHouses.HouseTile tile;
        public LayingPiece block, plain, whole, walked;
        bool seen, near;
        List<PackedMesh> blocks, plains, wholes;
        PackedSolid solid;

        void Seen()
        {
            lock (this)
            {
                if (seen) return;
                tile.makeSeen();
                plains = KitPacked.Meshes(CityHouses.PlainLevel, KitPacked.Paletted(tile.plain));
                if (block != null) blocks = Blocks(tile);
                tile.plain.LetGo();
                if (block != null) tile.block.LetGo();
                seen = true;
            }
        }

        void Near()
        {
            lock (this)
            {
                if (near) return;
                tile.makeNear();
                wholes = KitPacked.Meshes(CityHouses.WholeLevel, KitPacked.Even(tile.whole.skins));
                if (walked != null) solid = KitPacked.Solid(tile.walkedInto.skins.Concat(tile.walkedUpTo.skins));
                tile.whole.LetGo();
                tile.walkedInto.LetGo();
                tile.walkedUpTo.LetGo();
                near = true;
            }
        }

        public void Makes()
        {
            if (block != null) block.make = () => { Seen(); (block.packed, blocks) = (blocks, null); };
            plain.make = () => { Seen(); (plain.packed, plains) = (plains, null); };
            whole.make = () => { Near(); (whole.packed, wholes) = (wholes, null); };
            if (walked != null) walked.make = () => { Near(); (walked.solid, solid) = (solid, null); };
        }
    }

    public sealed class PavedReady
    {
        public PavedStreets.Cut cut;
        public LayingPiece piece;
        public Vector3[] at, normals;
        public List<Vector4> lies, way;

        public void Make()
        {
            int n = cut.corners.Count;
            (at, normals, lies, way) = (new Vector3[n], new Vector3[n], new(n), new(n));
            for (int k = 0; k < n; k++)
            {
                var c = cut.corners[k];
                (at[k], normals[k]) = (c.at, c.normal);
                lies.Add(c.lies);
                way.Add(c.way);
            }
        }
    }

    public sealed class Ship
    {
        public ShipsLaid.Levels body;
        public LayingPiece plain, whole, solid;
        public List<PackedMesh> rooms;

        public void Makes()
        {
            plain.make = () =>
            {
                plain.packed = KitPacked.Meshes(CityHouses.PlainLevel, KitPacked.Paletted(body.plain));
                body.plain.LetGo();
            };
            whole.make = () =>
            {
                whole.packed = KitPacked.Meshes(CityHouses.WholeLevel, KitPacked.Even(body.whole.skins));
                rooms = KitPacked.Meshes("Rooms", KitPacked.Even(body.rooms.skins));
                body.whole.LetGo();
                body.rooms.LetGo();
            };
        }
    }

    public const string AfarLook = "houses from afar";

    public readonly List<LayingPiece> all = new(), ground = new();
    public readonly List<PavedReady> paved = new();
    public readonly List<Levels> tiles = new();
    public readonly List<Ship> ships = new();
    public readonly List<(LayingPiece piece, int kit, List<(Vector3 centre, Vector3 size, Quaternion turn)> boxes)> shells = new();
    public readonly List<(LayingPiece piece, int from)> ramps = new(), blocks = new();
    public readonly List<(LayingPiece piece, SignPost sign)> signs = new();
    public readonly List<(LayingPiece piece, int size)> furniture = new();
    public LayingPiece quay, waterfront;

    LayingPiece Add(LayingPiece p)
    {
        all.Add(p);
        return p;
    }

    static List<PackedMesh> Blocks(CityHouses.HouseTile t) => KitPacked.Meshes(CityHouses.BlockLevel, t.works ? KitPacked.Paletted(t.block) : KitPacked.Given(t.block.Of(AfarSheet.Look), AfarLook));

    public LayingPieces(CitySums sums, CityPlan plan)
    {
        if (sums.ships == null) Ground(sums, plan);
        else Ships(sums.ships);
        bool later = sums.houses.shapedLater != null;
        foreach (var t in sums.houses.tiles)
        {
            int id = tiles.Count;
            var l = new Levels { tile = t };
            float plainTo = t.works ? EarthworksLaid.PaintedTo : StandIns.CityPlain, wholeTo = t.works ? EarthworksLaid.WholeTo : StandIns.CityWhole;
            bool blocked = t.works || !later;
            if (blocked) l.block = Add(new LayingPiece(LayingKind.Block, t.at, t.half, plainTo, Everywhere, "a tile's block shape") { tile = id });
            l.plain = Add(new LayingPiece(LayingKind.Plain, t.at, t.half, wholeTo, blocked ? plainTo : Everywhere, "a tile's plain shape") { tile = id });
            l.whole = Add(new LayingPiece(LayingKind.Whole, t.at, t.half, 0f, wholeTo, "a tile's whole shape") { tile = id });
            if (t.open) l.walked = Add(new LayingPiece(LayingKind.Solid, t.at, t.half, 0f, LayingOrder.AtHand, "a tile's walked-into buildings"));
            l.Makes();
            tiles.Add(l);
        }
        Boxes(sums);
        foreach (var s in sums.signs) signs.Add((Add(new LayingPiece(LayingKind.Sign, new Vector3(s.at.x, s.foot, s.at.y), 1f, 0f, SignTo, "a street's sign")), s));
        foreach (var kv in sums.furniture.tiles)
        {
            var mesh = kv.Value;
            int size = kv.Key.size;
            float to = SmallLevels.Fades(size) ? SmallLevels.ClassLine(size) : StandIns.CityPlain;
            var p = Add(new LayingPiece(LayingKind.Small, CityFurniture.MiddleOf(kv.Key.tile), CityFurniture.Tile * 0.5f, 0f, to, "a tile of furniture"));
            p.make = () => p.packed = KitPacked.Meshes("Tile", KitPacked.Homely(mesh.skins));
            furniture.Add((p, size));
        }
    }

    const int ShipsFrom = 1 << 20;

    void Ships(ShipsLaid laid)
    {
        foreach (var l in laid.bodies)
        {
            int id = ShipsFrom + ships.Count;
            float half = new Vector2(l.hi.x - l.lo.x, l.hi.z - l.lo.z).magnitude * 0.5f;
            var s = new Ship
            {
                body = l,
                plain = Add(new LayingPiece(LayingKind.Plain, l.Middle, half, l.WholeTo, Everywhere, "a ship's plain shape") { tile = id }),
                whole = Add(new LayingPiece(LayingKind.Whole, l.Middle, half, 0f, l.WholeTo, "a ship whole") { tile = id }),
            };
            if (l.solidTriangles.Length > 0) s.solid = Add(new LayingPiece(LayingKind.Solid, l.Middle, half, 0f, LayingOrder.AtHand, "a ship's solid"));
            s.Makes();
            ships.Add(s);
        }
    }

    void Ground(CitySums sums, CityPlan plan)
    {
        float half = CityGround.CutTile * 0.5f;
        if (sums.paved != null)
            foreach (var cut in sums.paved.cuts)
            {
                var ready = new PavedReady { cut = cut, piece = Add(new LayingPiece(LayingKind.Ground, cut.middle, half, 0f, Everywhere, "a tile of paving")) };
                ready.piece.make = ready.Make;
                paved.Add(ready);
            }
        foreach (var here in sums.cuts.GroupBy(c => c.tile))
        {
            var cuts = here.ToList();
            var middle = Vector3.zero;
            foreach (var c in cuts) middle += c.middle / cuts.Count;
            var p = Add(new LayingPiece(LayingKind.Ground, middle, half, 0f, Everywhere, "a tile of ground"));
            p.make = () => p.packed = CityGround.Packed(cuts);
            ground.Add(p);
        }
        var (qf, qt) = CityPaving.QuayLine(plan);
        var quayAt = new Vector3((qf.x + qt.x) * 0.5f, 0f, (qf.y + qt.y) * 0.5f);
        quay = Add(new LayingPiece(LayingKind.Quay, quayAt, (qt - qf).magnitude * 0.5f, 0f, Everywhere, "the quay"));
        waterfront = Add(new LayingPiece(LayingKind.Quay, quayAt, (qt - qf).magnitude * 0.5f, 0f, Everywhere, "the waterfront"));
    }

    void Boxes(CitySums sums)
    {
        LayingPiece Box(Vector3 at, string what) => Add(new LayingPiece(LayingKind.Box, at, 0f, 0f, LayingOrder.AtHand, what));
        foreach (var (k, boxes) in sums.blocks.held) shells.Add((Box(sums.blocks.kits[k].corner, "a shell's boxes"), k, boxes));
        for (int r = 0; r < sums.steps.ramps.Count; r += BoxesAPiece) ramps.Add((Box(sums.steps.ramps[r].centre, "street ramps"), r));
        for (int b = 0; b < sums.blocks.blocks.Count; b += BoxesAPiece) blocks.Add((Box(sums.blocks.blocks[b].centre, "blocks' boxes"), b));
    }

    public List<(LayingPiece piece, Levels tile)> FromAfar()
    {
        var come = new List<(LayingPiece, Levels)>();
        for (int i = 0; i < tiles.Count; i++)
        {
            var l = tiles[i];
            if (l.block != null) continue;
            l.block = new LayingPiece(LayingKind.Block, l.tile.at, l.tile.half, StandIns.CityPlain, Everywhere, "a tile's block shape, come later") { tile = i };
            l.block.make = () => { l.block.packed = Blocks(l.tile); l.tile.block.LetGo(); };
            come.Add((l.block, l));
        }
        return come;
    }
}
