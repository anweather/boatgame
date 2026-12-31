using System.Collections.Generic;
using UnityEngine;

// A great city's pieces (LayingPieces) given what the drawing thread does with each (C68, #1818): its object made and its packed meshes handed over, one a step; a tile's levels set as each of them comes, whichever is first; the boxes and solids a body meets; the street signs and furniture. In what order is LayingOrder's.
public sealed class CityLaying
{
    readonly CityJobs jobs;
    readonly CitySums sums;
    readonly CityPlan plan;
    readonly Transform root;
    readonly System.Func<Vector2, float> ground;
    readonly Material letters;
    readonly (Color worn, Color lush) earth;
    readonly LayingPieces pieces;
    Transform all, solid, signs, street;
    Material afar;
    Drawn[] drawn;
    GatheredAfar gathered;

    sealed class Drawn
    {
        public Transform root;
        public Renderer[] block, plain, whole;
    }

    public string Waterfront { get; private set; } = "";

    public ShipsDrawn Ships { get; private set; }

    public CityLaying(CityJobs jobs, CitySums sums, CityPlan plan, Transform root, System.Func<Vector2, float> ground, Material letters, (Color worn, Color lush) earth)
    {
        (this.jobs, this.sums, this.plan) = (jobs, sums, plan);
        (this.root, this.ground, this.letters, this.earth) = (root, ground, letters, earth);
        pieces = sums.pieces;
    }

    static LayingPiece Root(string what) => new(LayingKind.Root, Vector3.zero, 0f, 0f, LayingPieces.Everywhere, what);

    public void Queue(Shader windows, CityNight night)
    {
        Roots();
        if (sums.ships == null) Ground();
        else (Ships = new ShipsDrawn(jobs, sums.ships, root, windows, night)).Queue(pieces.ships);
        drawn = new Drawn[pieces.tiles.Count];
        for (int i = 0; i < drawn.Length; i++) Tile(pieces.tiles[i], drawn[i] = new Drawn());
        Boxes();
        Signs();
        foreach (var (piece, size) in pieces.furniture) jobs.Add(piece, CityScene.LayFurniture, () => Furnished(piece, size));
        if (sums.squares != null) new CitySquaresDrawn(jobs, sums.squares, root).Queue();
    }

    public void Stands() => gathered.Begin();

    void Roots()
    {
        gathered = GatheredAfar.On(root);
        var houses = CityHouses.Houses(root);
        all = CityHouses.Child(houses, "Buildings from their recipes");
        solid = CityHouses.Solids(houses);
        signs = CityHouses.SignsRoot(root);
        street = CityHouses.Child(root, "Street furniture");
        jobs.Add(Root("the plain houses"), CityScene.LayBuildings, () =>
        {
            CityHouses.Plain(houses, plan, sums.blocks);
            Come(houses);
        });
        if (sums.houses.shapedLater == null) Pictured();
    }

    void Pictured() => jobs.Add(Root("the houses' picture from far off"), CityScene.LayBuildings, () => { afar = AfarWorn.On(all, sums.houses.afar.sheet); });

    void Come(Transform under) => jobs.Fresh.AddRange(under.GetComponentsInChildren<Renderer>(true));

    Material Given(string look) => look == LayingPieces.AfarLook ? afar : CityGround.MaterialOf(plan.theme.id, look);

    static bool Next(LayingPiece p, System.Action<PackedMesh> raise)
    {
        if (p.packed == null || p.packed.Count == 0) return true;
        int last = p.packed.Count - 1;
        var next = p.packed[last];
        p.packed.RemoveAt(last);
        raise(next);
        return last == 0;
    }

    void Ground()
    {
        if (pieces.paved.Count > 0)
        {
            var paving = new CityPaved(root, sums.paved, earth);
            jobs.Add(Root("the paving's stones"), CityScene.LayGround, paving.Look);
            foreach (var cut in pieces.paved)
                jobs.Add(cut.piece, CityScene.LayGround, () =>
                {
                    if (paving.Draw(cut, jobs) is { } r) jobs.Fresh.Add(r);
                });
        }
        foreach (var p in pieces.ground)
            jobs.Add(p, CityScene.LayGround, () => Next(p, m =>
            {
                var r = PackedDrawn.Raise(root, m, Given);
                r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                jobs.Fresh.Add(r);
            }));
        jobs.Add(pieces.quay, CityScene.LayQuay, () => 
        {
            int was = root.childCount;
            CityGround.Quay(root, plan, CityFaces.SeaLevel, ground);
            for (int i = was; i < root.childCount; i++) Come(root.GetChild(i));
        });
        jobs.Add(pieces.waterfront, CityScene.LayQuay, () =>
        {
            Waterfront = CityGround.Waterfront(root, plan, CityFaces.SeaLevel, ground);
            Come(root.GetChild(root.childCount - 1));
        });
    }

    void Tile(LayingPieces.Levels l, Drawn d)
    {
        if (l.block != null) Level(l.block, l, d, CityHouses.BlockLevel, r => d.block = r);
        Level(l.plain, l, d, CityHouses.PlainLevel, r => d.plain = r);
        Level(l.whole, l, d, CityHouses.WholeLevel, r => d.whole = r);
        if (l.walked == null) return;
        var walked = l.walked;
        jobs.Add(walked, CityScene.LayBuildings, () =>
        {
            if (walked.solid == null) return;
            var open = KitDrawn.Root(all, "Open buildings, solid");
            jobs.Bake(open.gameObject.AddComponent<MeshCollider>(), PackedDrawn.Solid(walked.solid, "Open buildings, solid"));
        });
    }

    void Level(LayingPiece p, LayingPieces.Levels l, Drawn d, string name, System.Action<Renderer[]> came)
    {
        Transform under = null;
        var made = new List<Renderer>();
        var packed = new List<PackedMesh>();
        bool far = l.tile.works && name == CityHouses.BlockLevel;
        jobs.Add(p, CityScene.LayBuildings, () =>
        {
            bool last = Next(p, m =>
            {
                if (d.root == null) d.root = CityHouses.Child(all, "Tile");
                if (under == null) under = KitDrawn.Root(d.root, name);
                var r = PackedDrawn.Raise(under, m, Given);
                r.enabled = false;
                made.Add(r);
                if (far) packed.Add(m);
            });
            if (!last) return false;
            if (made.Count == 0) return true;
            foreach (var r in made) r.enabled = true;
            jobs.Fresh.AddRange(made);
            came(made.ToArray());
            CityHouses.Lods(d.root, d.whole, d.plain, d.block, l.tile.works);
            if (far) gathered.Walls(l.tile.at, d.block, packed, d.root.GetComponent<LODGroup>());
            return true;
        });
    }

    public void QueueLater()
    {
        Pictured();
        foreach (var (piece, tile) in pieces.FromAfar())
        {
            var d = drawn[piece.tile];
            Level(piece, tile, d, CityHouses.BlockLevel, r => d.block = r);
        }
    }

    void Boxes()
    {
        foreach (var (piece, kit, boxes) in pieces.shells) jobs.Add(piece, CityScene.LayBuildings, () => CityHouses.Shell(solid, sums.blocks, kit, boxes));
        foreach (var (piece, from) in pieces.ramps) jobs.Add(piece, CityScene.LayBuildings, () => CityHouses.Ramps(solid, sums.steps.ramps, from, LayingPieces.BoxesAPiece));
        foreach (var (piece, from) in pieces.blocks)
            jobs.Add(piece, CityScene.LayBuildings, () =>
            {
                for (int n = from; n < Mathf.Min(from + LayingPieces.BoxesAPiece, sums.blocks.blocks.Count); n++) CityHouses.Block(solid, sums.blocks.blocks[n]);
            });
    }

    void Signs()
    {
        var named = new System.Text.StringBuilder();
        foreach (var s in sums.signs)
            foreach (var b in s.boards) named.Append(b.name);
        string signNames = named.ToString();
        jobs.Add(Root("the signs' letters"), CityScene.LaySigns, () => CityHouses.WarmLetters(signNames));
        foreach (var (piece, sign) in pieces.signs)
            jobs.Add(piece, CityScene.LaySigns, () =>
            {
                CityHouses.Sign(signs, sign, letters);
                Come(signs.GetChild(signs.childCount - 1));
            });
    }

    bool Furnished(LayingPiece p, int size)
    {
        if (p.packed == null || p.packed.Count == 0) return true;
        bool fades = SmallLevels.Fades(size);
        var tile = KitDrawn.Root(street, fades ? "Tile, to " + SmallLevels.SizeClasses[size] + " m" : "Tile");
        var renderers = System.Array.ConvertAll(p.packed.ToArray(), m => (Renderer)PackedDrawn.Raise(tile, m));
        var packed = p.packed;
        p.packed = null;
        jobs.Fresh.AddRange(renderers);
        sums.furniture.tilesDrawn++;
        if (fades) SmallStandIns.Fade(tile.gameObject, renderers, SmallLevels.SizeClasses[size], SmallLevels.ClassLine(size));
        else KitLevels.Set(tile.gameObject.AddComponent<LODGroup>(), new[] { renderers }, new[] { StandIns.CityPlain });
        float to = fades ? SmallLevels.ClassLine(size) : StandIns.CityPlain;
        if (to >= StandIns.CityPlain) gathered.Furniture(size, p.at, to, renderers, packed, tile.GetComponent<LODGroup>());
        return true;
    }
}
