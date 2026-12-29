using System.Collections.Generic;
using UnityEngine;

// A great city's laying as jobs (C68, CityJobs), each made nearest the eye first in its phase: first its ground and quay with every tile of buildings as a block and plain; then the tiles' whole skins; then what is walked into and its boxes, the street signs and the street furniture.
public sealed class CityLaying
{
    public const int BlocksAJob = 16;

    readonly CityJobs jobs;
    readonly CitySums sums;
    readonly CityPlan plan;
    readonly Transform root;
    readonly System.Func<Vector2, float> ground;
    readonly Material letters;
    readonly (Color worn, Color lush) earth;
    Transform houses, all, solid, signs, street;
    Material afar;
    readonly List<(CityHouses.HouseTile tile, System.Action drawn)> later = new();

    public string Waterfront { get; private set; } = "";

    public CityLaying(CityJobs jobs, CitySums sums, CityPlan plan, Transform root, System.Func<Vector2, float> ground, Material letters, (Color worn, Color lush) earth)
    {
        (this.jobs, this.sums, this.plan) = (jobs, sums, plan);
        (this.root, this.ground, this.letters, this.earth) = (root, ground, letters, earth);
    }

    public ShipsDrawn Ships { get; private set; }

    public void Queue(Shader windows, CityNight night)
    {
        if (sums.ships == null) Ground();
        else (Ships = new ShipsDrawn(jobs, sums.ships, root, windows, night)).Queue();
        Roots();
        foreach (var t in sums.houses.tiles)
        {
            Tile(t);
            if (t.walkedInto.Triangles > 0) WalkedInto(t);
        }
        Boxes();
        Signs();
        Furniture();
        if (sums.squares != null) new CitySquaresDrawn(jobs, sums.squares, root).Queue();
    }

    void Ground()
    {
        string theme = plan.theme.id;
        if (sums.paved != null)
        {
            var paving = new CityPaved(root, sums.paved, earth);
            jobs.First(CityScene.LayGround, paving.Look, "the paving's stones");
            foreach (var cut in sums.paved.cuts) jobs.Add(0, cut.middle, CityScene.LayGround, () => paving.Draw(cut), "a tile of paving");
        }
        foreach (var cut in sums.cuts) jobs.Add(0, cut.middle, CityScene.LayGround, () => CityGround.Draw(root, cut, theme));
        var (qf, qt) = CityPaving.QuayLine(plan);
        var quayAt = new Vector3((qf.x + qt.x) * 0.5f, 0f, (qf.y + qt.y) * 0.5f);
        jobs.Add(0, quayAt, CityScene.LayQuay, () => CityGround.Quay(root, plan, CityFaces.SeaLevel, ground));
        jobs.Add(0, quayAt, CityScene.LayQuay, () => Waterfront = CityGround.Waterfront(root, plan, CityFaces.SeaLevel, ground));
    }

    void Roots()
    {
        jobs.First(CityScene.LayBuildings, () =>
        {
            houses = CityHouses.Houses(root);
            CityHouses.Plain(houses, plan, sums.blocks);
            all = CityHouses.Child(houses, "Buildings from their recipes");
            solid = CityHouses.Solids(houses);
            signs = CityHouses.SignsRoot(root);
            street = CityHouses.Child(root, "Street furniture");
        }, "the houses' roots and the plain houses");
        if (sums.houses.shapedLater == null) Pictured();
    }

    void Pictured() => jobs.First(CityScene.LayBuildings, () => afar = AfarWorn.On(all, sums.houses.afar.sheet), "the houses' picture from far off");

    public void QueueLater()
    {
        Pictured();
        foreach (var (tile, drawn) in later) jobs.Add(0, tile.at, CityScene.LayBuildings, drawn, "a tile's block shape, come later");
        later.Clear();
    }

    Renderer[] Block(CityHouses.HouseTile t, Transform tile) => t.works ? Painted(tile, CityHouses.BlockLevel, t.block) : CityHouses.One(AfarWorn.Drawn(tile, CityHouses.BlockLevel, t.block.Of(AfarSheet.Look), afar));

    static Renderer[] Painted(Transform tile, string level, KitMesh mesh)
    {
        var root = KitDrawn.Root(tile, level);
        KitDrawn.Paletted(root, level, mesh);
        return root.GetComponentsInChildren<Renderer>();
    }

    void Tile(CityHouses.HouseTile t)
    {
        Transform tile = null, wholeRoot = null;
        Renderer[] plain = null, block = null;
        var whole = new List<Renderer>();
        bool waits = !t.works && sums.houses.shapedLater != null;
        var wholeSkins = KitTogether.Shared(t.whole.skins);
        jobs.Add(0, t.at, CityScene.LayBuildings, () =>
        {
            tile = CityHouses.Child(all, "Tile");
            wholeRoot = KitDrawn.Root(tile, CityHouses.WholeLevel);
            if (waits) return;
            block = Block(t, tile);
            CityHouses.Lods(tile, null, null, block, t.works);
        }, "a tile's block shape");
        if (waits) later.Add((t, () =>
        {
            block = Block(t, tile);
            CityHouses.Lods(tile, whole.Count > 0 ? whole.ToArray() : null, plain, block);
        }));
        jobs.Add(0, t.at, CityScene.LayBuildings, () =>
        {
            plain = Painted(tile, CityHouses.PlainLevel, t.plain);
            CityHouses.Lods(tile, null, plain, block, t.works);
        }, "a tile's plain shape");
        for (int s = 0; s < wholeSkins.Count; s++)
        {
            var skins = wholeSkins[s];
            int corners = 0;
            foreach (var k in skins) corners += k.vertices.Count;
            bool last = s == wholeSkins.Count - 1;
            jobs.Add(1, t.at, CityScene.LayBuildings, () =>
            {
                var r = EvenDrawn.Skins(wholeRoot, CityHouses.WholeLevel, skins);
                r.enabled = false;
                whole.Add(r);
                if (!last) return;
                foreach (var n in whole) n.enabled = true;
                CityHouses.Lods(tile, whole.ToArray(), plain, block, t.works);
            }, "a tile's whole skin of " + corners + " vertices" + (last ? ", the last, and its levels" : ""));
        }
    }

    void WalkedInto(CityHouses.HouseTile t)
    {
        jobs.Add(2, t.at, CityScene.LayBuildings, () =>
        {
            var open = KitDrawn.Root(all, "Open buildings, solid");
            foreach (var skins in KitTogether.Shared(t.walkedInto.skins))
            {
                var r = EvenDrawn.Skins(open, "Open buildings, solid", skins);
                if (r == null) continue;
                r.enabled = false;
                var mesh = r.GetComponent<MeshFilter>().sharedMesh;
                jobs.Bake(r.gameObject.AddComponent<MeshCollider>(), mesh);
            }
        }, "a tile's walked-into buildings, " + t.walkedInto.Triangles + " triangles");
    }

    void Boxes()
    {
        foreach (var (k, boxes) in sums.blocks.held)
        {
            int at = k;
            var held = boxes;
            jobs.Add(2, sums.blocks.kits[at].corner, CityScene.LayBuildings, () => CityHouses.Shell(solid, sums.blocks, at, held), "a shell's boxes");
        }
        for (int r = 0; r < sums.steps.ramps.Count; r += BlocksAJob)
        {
            int from = r;
            jobs.Add(2, sums.steps.ramps[from].centre, CityScene.LayBuildings, () => CityHouses.Ramps(solid, sums.steps.ramps, from, BlocksAJob), BlocksAJob + " street ramps");
        }
        for (int b = 0; b < sums.blocks.blocks.Count; b += BlocksAJob)
        {
            int from = b;
            jobs.Add(2, sums.blocks.blocks[from].centre, CityScene.LayBuildings, () =>
            {
                for (int n = from; n < Mathf.Min(from + BlocksAJob, sums.blocks.blocks.Count); n++) CityHouses.Block(solid, sums.blocks.blocks[n]);
            }, BlocksAJob + " blocks' boxes");
        }
    }

    void Signs()
    {
        var named = new System.Text.StringBuilder();
        foreach (var s in sums.signs)
            foreach (var b in s.boards) named.Append(b.name);
        string signNames = named.ToString();
        jobs.First(CityScene.LaySigns, () => CityHouses.WarmLetters(signNames));
        foreach (var s in sums.signs)
        {
            var sign = s;
            jobs.Add(2, new Vector3(sign.at.x, sign.foot, sign.at.y), CityScene.LaySigns, () => CityHouses.Sign(signs, sign, letters));
        }
    }

    void Furniture()
    {
        foreach (var kv in sums.furniture.tiles)
        {
            var mesh = kv.Value;
            var at = CityFurniture.MiddleOf(kv.Key.tile);
            int size = kv.Key.size;
            jobs.Add(2, at, CityScene.LayFurniture, () => sums.furniture.DrawTile(street, mesh, size));
        }
    }
}
