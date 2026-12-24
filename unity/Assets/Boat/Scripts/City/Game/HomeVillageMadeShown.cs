using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Object = UnityEngine.Object;

// The home village made again (D56, docs/design/studies/home-village-made/), drawn in play in place of the houses of C149 behind -home-village-made: its ten buildings and what stands between them, each from its own recipe (HomeVillageMade), its lamps (HomeVillageLamps), and from afar the recipes' own blocks, but for the great tree, whose plain crown is drawn. What the village itself makes for hands to use stays the game's own and its recipes are left out (KeptByTheVillage); the old houses stay as walls and floors nobody sees, so doors, beds and fires are where play has them.
public static class HomeVillageMadeShown
{
    public static HashSet<string> KeptByTheVillage => HomeVillageParts.KeptByTheVillage;
    const string TheTree = "flame tree";
    public static HashSet<string> Stopping => HomeVillageParts.Stopping;

    public static bool On => HomeVillageLaid.Made;

    public static void Draw(Transform village, Transform root, HomeVillagePlan plan, Func<Material, VillageLevels.Shape> farther)
    {
        foreach (Transform child in village)
            if (child.name == "Hut") Bare(child);
        HomeVillageMade.Hand(() => plan, null);
        var made = HomeVillageMade.Settlement(plan);
        KitMesh homes = KitMesh.Made(), between = KitMesh.Made(), stops = KitMesh.Made(), waits = KitMesh.Made(), waitsAndStops = KitMesh.Made(), far = new(), farTree = new() { plain = true };
        var lamps = new List<(Vector3, float)>();
        var rests = new List<LaidSeat>();
        void Lit(KitRecipe recipe, Vector3 corner, Quaternion way)
        {
            foreach (var g in recipe.glows)
                if (g.look == CityLooks.Glow) lamps.Add((corner + way * g.at, g.size.x));
        }
        var parts = VillageDay.On ? new HomeVillageParts(plan, true) : null;
        KitMesh Of(string key, bool stopping, KitMesh usual) => parts == null || !parts.changes.Contains(key) ? stopping ? stops : usual : parts.showers.Contains(key) ? null : stopping ? waitsAndStops : waits;
        var times = new Dictionary<string, int>();
        foreach (var b in made.buildings)
        {
            var recipe = SettlementKinds.Make(b, CottageDress.Below(b, (x, z) => plan.Ground(new Vector2(x, z))));
            var at = CottageDress.Corner(b);
            var corner = new Vector3(at.x, b.floor, at.y);
            var way = Quaternion.Euler(0f, b.Turn, 0f);
            Of("house " + b.seed, b.kit == HomeVillageKit.Sails, homes)?.Add(recipe, corner, way, b.mirrored);
            if (b.seed < 0 || !plan.huts[b.seed].Round) far.AddBlock(recipe, corner, way, b.mirrored);
            Lit(recipe, corner, way);
            VillageSeats.Add(rests, recipe, corner, way, b.mirrored);
        }
        foreach (var (recipe, corner, turn) in made.pieces)
        {
            times.TryGetValue(recipe.type, out int nth);
            times[recipe.type] = nth + 1;
            if (KeptByTheVillage.Contains(recipe.type)) continue;
            var way = Quaternion.Euler(0f, turn, 0f);
            Of(recipe.type + " " + nth, Stopping.Contains(recipe.type), between)?.Add(recipe, corner, way);
            if (recipe.type == TheTree) farTree.Add(recipe, corner, way);
            else if (recipe.block.Count > 0) far.AddBlock(recipe, corner, way);
            Lit(recipe, corner, way);
            VillageSeats.Add(rests, recipe, corner, way, false);
        }
        var gong = HomeVillageWorks.TheGong(plan);
        between.Add(gong.recipe, gong.corner, Quaternion.Euler(0f, gong.turn, 0f));
        HomeVillageLamps.Hang(root, lamps);
        var burning = lamps.ConvertAll(l => l.Item1);
        foreach (var m in new[] { homes, between, stops }) burning.AddRange(m.hearths);
        ThrowsShade.On(root.gameObject, () => ShadeShapes.Of(homes.skins.Concat(between.skins).Concat(stops.skins).ToList(), burning));
        SeatsLaid.Lay(typeof(HomeVillageMadeShown), rests, root.localToWorldMatrix);
        KitDrawn.Draw(root, "Homes made again", homes, false);
        KitDrawn.Draw(root, "Between the homes", between, false);
        KitDrawn.Draw(root, "The tree, the gate, the sail walk and the sail house", stops, true);
        if (parts != null)
        {
            HomeVillageWeatherShown.Begin(root, plan, parts, KitDrawn.Draw(root, "What only a storm changes", waits, false), KitDrawn.Draw(root, "What only a storm changes, and stops one", waitsAndStops, true));
            HomeStormHands.Begin(root, plan);
            VillageWetShown.Begin(root, plan.site.seed, plan.site.middle, (x, z) => plan.Ground(new Vector2(x, z)), lamps);
        }
        foreach (var skin in far.skins) Farther(farther, skin);
        foreach (var skin in farTree.skins) Farther(farther, skin);
    }

    static void Farther(Func<Material, VillageLevels.Shape> farther, KitMesh.Skin skin)
    {
        if (skin.triangles.Count == 0 || farther(KitDrawn.Material(skin.look)) is not { } shape) return;
        int from = shape.vertices.Count;
        shape.vertices.AddRange(skin.vertices);
        shape.normals.AddRange(skin.normals);
        foreach (var v in skin.vertices) shape.uvs.Add(new Vector2(v.x + v.z, v.y));
        foreach (int t in skin.triangles) shape.triangles.Add(from + t);
    }

    public static void Bare(Transform old)
    {
        foreach (var drawn in old.GetComponentsInChildren<MeshRenderer>(true)) Object.DestroyImmediate(drawn);
    }
}
