using System;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

// The home village made again (D56, docs/design/studies/home-village-made/), drawn in play in place of the houses of C149 behind -home-village-made: its ten buildings and what stands between them, each from its own recipe (HomeVillageMade), its lamps (HomeVillageLamps), and from afar the recipes' own blocks, but for the great tree, whose plain crown is drawn. What the village itself makes for hands to use stays the game's own and its recipes are left out (KeptByTheVillage); the old houses stay as walls and floors nobody sees, so doors, beds and fires are where play has them.
public static class HomeVillageMadeShown
{
    public static readonly HashSet<string> KeptByTheVillage = new() { "dock", "round the fire", "canoe yard" };
    const string TheTree = "flame tree";
    public static readonly HashSet<string> Stopping = new() { TheTree, "canoe gate", "sail walk" };

    public static bool On => HomeVillageLaid.Made;

    public static void Draw(Transform village, Transform root, HomeVillagePlan plan, Func<Material, VillageLevels.Shape> farther)
    {
        foreach (Transform child in village)
            if (child.name == "Hut") Bare(child);
        HomeVillageMade.Hand(() => plan, null);
        var made = HomeVillageMade.Settlement(plan);
        KitMesh homes = KitMesh.Made(), between = KitMesh.Made(), stops = KitMesh.Made(), far = new(), farTree = new() { plain = true };
        var lamps = new List<(Vector3, float)>();
        void Lit(KitRecipe recipe, Vector3 corner, Quaternion way)
        {
            foreach (var g in recipe.glows)
                if (g.look == CityLooks.Glow) lamps.Add((corner + way * g.at, g.size.x));
        }
        foreach (var b in made.buildings)
        {
            var recipe = SettlementKinds.Make(b, CottageDress.Below(b, (x, z) => plan.Ground(new Vector2(x, z))));
            var at = CottageDress.Corner(b);
            var corner = new Vector3(at.x, b.floor, at.y);
            var way = Quaternion.Euler(0f, b.Turn, 0f);
            (b.kit == HomeVillageKit.Sails ? stops : homes).Add(recipe, corner, way, b.mirrored);
            if (b.seed < 0 || !plan.huts[b.seed].Round) far.AddBlock(recipe, corner, way, b.mirrored);
            Lit(recipe, corner, way);
        }
        foreach (var (recipe, corner, turn) in made.pieces)
        {
            if (KeptByTheVillage.Contains(recipe.type)) continue;
            var way = Quaternion.Euler(0f, turn, 0f);
            (Stopping.Contains(recipe.type) ? stops : between).Add(recipe, corner, way);
            if (recipe.type == TheTree) farTree.Add(recipe, corner, way);
            else if (recipe.block.Count > 0) far.AddBlock(recipe, corner, way);
            Lit(recipe, corner, way);
        }
        HomeVillageLamps.Hang(root, lamps);
        KitDrawn.Draw(root, "Homes made again", homes, false);
        KitDrawn.Draw(root, "Between the homes", between, false);
        KitDrawn.Draw(root, "The tree, the gate, the sail walk and the sail house", stops, true);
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
