// What the game's raising steps put on an island, as stands: the palms (PalmsStep), the beach's and inland plants and the fallen palms (PlantsStep, as PlantStand draws them) and the new flora (as FloraStand draws it), each at the level its distance shows.
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class Stands
{
    public static LeafSheet? Sheet;

    public static List<Stand> Today(RaisedIsland island)
    {
        var all = new List<Stand>();
        Palms(all, island.Of<PalmsStep.Made>().palms, island.worldSeed);
        var g = island.Of<PlantsStep.Made>();
        PlantStand.Prepare();
        Stand Plant(PlantStand.Kind k, ForestShapes.Shape s)
        {
            var flora = PlantStand.Flora(k);
            var stand = new Stand(k.ToString(), PlantStand.InMiddle(k) ? new[] { (s, PlantStand.WholeTo), (PlantStand.Middle(s), PlantStand.MiddleTo), (PlantStand.Afar(k, s), PlantStand.AfarTo) } : PlantStand.SeenAfar(k) ? new[] { (s, PlantStand.WholeTo), (PlantStand.Afar(k, s), PlantStand.AfarTo) } : new[] { (s, PlantStand.Small(k) ? PlantStand.Low : PlantStand.High) }) { tint = FloraPalette.ShaderTint(flora), undersides = flora != null ? 1f : 0f, leaves = flora is { } leafy ? LeafGrowth.Of(leafy) : default, foot = PlantStand.UnderOpenSky(k) ? 1f : 0.35f, shadow = !PlantStand.Shadowless(k), by = StandBy.Plants };
            all.Add(stand);
            return stand;
        }
        var plants = new Dictionary<PlantStand.Kind, Stand>();
        foreach (PlantStand.Kind k in System.Enum.GetValues(typeof(PlantStand.Kind))) plants[k] = Plant(k, ShapeOf(k));
        foreach (var b in g.beach ?? new List<BeachPlants.Piece>())
            plants[PlantStand.Of(b.kind)].places.Add(Matrix4x4.TRS(b.at + Vector3.down * (b.kind == BeachPlants.Kind.Driftwood ? b.size.y * 0.35f : 0.02f), Quaternion.Euler(0f, b.turn, 0f), b.size));
        foreach (var p in g.inland ?? new List<InlandPlants.Piece>()) plants[PlantStand.Of(p.kind)].places.Add(Matrix4x4.TRS(p.at + Vector3.down * 0.05f, Quaternion.Euler(0f, p.turn, 0f), p.size));
        foreach (var f in g.fallen ?? new List<FallenPalms.Log>())
            plants[f.rotten ? PlantStand.Kind.RottenPalm : PlantStand.Kind.FallenPalm].places.Add(Matrix4x4.TRS(f.middle + Vector3.down * f.across * 0.6f, Quaternion.LookRotation(f.way, Vector3.up), new Vector3(f.across, f.across, f.length)));
        foreach (var byKind in (g.flora ?? new List<FloraPiece>()).GroupBy(p => (p.kind, p.shape)))
        {
            var k = byKind.Key.kind;
            var stand = new Stand(k + " " + byKind.Key.shape, (FloraStand.Make(k, byKind.Key.shape, true), FloraStand.WholeTo(k)), (FloraStand.Make(k, byKind.Key.shape, false), TreeLevels.Off && FloraStand.IsTree(k) ? 1500f : FloraStand.FarTo(k))) { tint = FloraPalette.ShaderTint(k), undersides = 1f, alike = true, foot = FloraStand.FootLight(k), leaves = LeafGrowth.Of(k), shadow = FloraStand.IsTree(k), by = StandBy.Flora };
            foreach (var p in byKind) stand.places.Add(p.Stood(p.at + Vector3.down * 0.05f));
            all.Add(stand);
        }
        Own(all, island);
        all.RemoveAll(s => s.places.Count == 0);
        return all;
    }

    public static IEnumerable<Matrix4x4> Placed(RaisedIsland island, int slot)
    {
        var centre = island.plan.centre;
        foreach (var patch in island.Of<IslandPlantsStep.Made>().laid.patches)
            if (patch.kinds.TryGetValue(slot, out var list))
                foreach (var place in list)
                {
                    var own = place;
                    own.m03 -= centre.x;
                    own.m23 -= centre.y;
                    yield return own;
                }
    }

    public static IEnumerable<Matrix4x4> Placed(RaisedIsland island, string kind) => island.Of<IslandPlantsStep.Made>().laid.slots.Where(k => IslandPlantStand.KindOf(k).ToString() == kind).SelectMany(k => Placed(island, k));

    static void Own(List<Stand> all, RaisedIsland island)
    {
        Own(all, IslandPlantsStep.WholeLaid(island), Vector2.zero, Sheet, 0);
        if (island.Of<BrookRaisingStep.Made>().stood is { } brook)
            for (int k = 0; k < brook.Length; k++) Own(all, brook[k], island.plan.centre, brook[k].sheet, 0);
        if (island.Of<RiverRaisingStep.Made>().stood is { } river)
            for (int k = 0; k < river.Length; k++) Own(all, river[k], island.plan.centre, river[k].sheet, island.plan.made is RiverGround { amongOthers: true } ? 1 - k : k);
    }

    static void Own(List<Stand> all, IslandPlantStand.Laid laid, Vector2 off, LeafSheet? of, int which)
    {
        if (laid == null) return;
        foreach (int slot in laid.slots)
        {
            var kind = IslandPlantStand.KindOf(slot);
            var to = IslandPlantShapes.LevelsOf(kind);
            var leafed = of is { } sheet ? IslandPlantStand.LeafedOf(slot, sheet) : null;
            var shapes = leafed ?? IslandPlantStand.ShapesOf(slot);
            var stand = new Stand(kind + " " + slot % 8, (shapes[0], to.whole), (shapes[1], to.low), (shapes[2], leafed != null ? IslandPlantShapes.LeafedTo(to) : to.far)) { tint = IslandPlantStand.Tint, foot = IslandPlantStand.FootLight, shadow = to.shadow, alike = true, by = StandBy.Own, barked = IslandPlantShapes.Barked(kind), leaves = LeafGrowth.Of(kind), leafed = leafed != null, more = which };
            foreach (var patch in laid.patches)
                if (patch.kinds.TryGetValue(slot, out var list)) stand.places.AddRange(leafed != null ? IslandPlantStand.Leafed(slot, of.Value, list) : list);
            if (off != Vector2.zero)
                for (int k = 0; k < stand.places.Count; k++)
                {
                    var place = stand.places[k];
                    (place.m03, place.m23) = (place.m03 - off.x, place.m23 - off.y);
                    stand.places[k] = place;
                }
            all.Add(stand);
        }
    }

    public static ForestShapes.Shape ShapeOf(PlantStand.Kind k) => k switch
    {
        PlantStand.Kind.Vine when CutLeaves.On => IslandPlantShapes.CutGlory(true),
        PlantStand.Kind.SeaGrass when CutLeaves.On => IslandPlantShapes.CutSeaTuft(),
        PlantStand.Kind.Weed when CutLeaves.On => IslandPlantShapes.CutWeed(),
        PlantStand.Kind.Vine => ShoreShapes.Make(FloraKind.MorningGlory, 0, true),
        PlantStand.Kind.SeaGrass => PlantShapes.SeaGrass(),
        PlantStand.Kind.Driftwood => DriftwoodShape.Make(),
        PlantStand.Kind.Weed => PlantShapes.Weed(),
        PlantStand.Kind.Shells => PlantShapes.Shells(),
        PlantStand.Kind.Bush => PlantShapes.Bush(false),
        PlantStand.Kind.FloweringBush => PlantShapes.Bush(true),
        PlantStand.Kind.Screwpine => PlantShapes.Screwpine(),
        PlantStand.Kind.Fern => PlantShapes.Fern(),
        PlantStand.Kind.Thicket => PlantShapes.Thicket(),
        PlantStand.Kind.FallenPalm => PlantShapes.FallenPalm(false),
        _ => PlantShapes.FallenPalm(true),
    };

    public static void Palms(List<Stand> all, List<PalmGroves.Palm> palms, int worldSeed = 1)
    {
        foreach (var byShape in palms.GroupBy(p => p.shape))
        {
            float tall = PalmPlan.Height(byShape.Key);
            int seed = PalmPlan.Seed(worldSeed, byShape.Key);
            if (CutLeaves.On)
            {
                ForestShapes.Shape At(IslandPlantShapes.Level level) => PalmCut.Make(seed, tall, level);
                var cut = new Stand("Palm " + byShape.Key, (At(IslandPlantShapes.Level.Whole), TreeLevels.PalmWholeTo), (At(IslandPlantShapes.Level.Low), TreeLevels.PalmPlainTo), (At(IslandPlantShapes.Level.Far), 1e9f)) { tint = IslandPlantStand.Tint, foot = PlantStand.OpenSkyFoot, shadow = true, by = StandBy.Palms, trunk = PalmShape.Build(seed, tall, PalmShape.Detail.Whole).triangles[0].Count, leaves = LeafGrowth.Of(FloraKind.CoconutPalm), palm = PalmCut.Crown(seed, tall) };
                foreach (var p in byShape) cut.places.Add(Matrix4x4.TRS(p.at, Quaternion.Euler(0f, p.turn, 0f), Vector3.one * p.size));
                all.Add(cut);
                continue;
            }
            var whole = Palm(seed, tall, PalmShape.Detail.Whole);
            var stand = new Stand("Palm " + byShape.Key, (whole, TreeLevels.PalmWholeTo), (Palm(seed, tall, PalmShape.Detail.Plain), TreeLevels.PalmPlainTo), (Palm(seed, tall, PalmShape.Detail.Distant), 1e9f)) { tint = new Vector4(0f, 0f, 0.85f, 1.1f), foot = 1f, shadow = true, by = StandBy.Palms, trunk = PalmShape.Build(seed, tall, PalmShape.Detail.Whole).triangles[0].Count, leaves = LeafGrowth.Of(FloraKind.CoconutPalm) };
            foreach (var p in byShape) stand.places.Add(Matrix4x4.TRS(p.at, Quaternion.Euler(0f, p.turn, 0f), Vector3.one * p.size));
            all.Add(stand);
        }
    }

    static ForestShapes.Shape Palm(int seed, float height, PalmShape.Detail detail)
    {
        var m = PalmShape.Build(seed, height, detail);
        var s = new ForestShapes.Shape();
        s.verts.AddRange(m.vertices);
        s.normals.AddRange(m.normals);
        s.sway.AddRange(m.uvs[3]);
        int trunk = m.triangles[0].Max();
        var bark = new Color(0.46f, 0.39f, 0.31f);
        for (int i = 0; i < m.uv.Count; i++)
        {
            var c = i <= trunk ? bark * PalmPlan.TrunkShade(m.uv[i].y * PalmPlan.BarkLength) : FrondPlan.Painted(m.uv[i].x, m.uv[i].y);
            c = c.linear;
            c.a = 0f;
            s.colors.Add(c);
        }
        s.tris.AddRange(m.triangles[0]);
        s.tris.AddRange(m.triangles[1]);
        return s;
    }
}
