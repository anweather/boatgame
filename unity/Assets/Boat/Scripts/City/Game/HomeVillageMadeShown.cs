using System.Collections.Generic;
using UnityEngine;

// The home village made again (D56, docs/design/studies/home-village-made/), drawn in play in place of the houses of C149 behind -home-village-made: its ten buildings and what stands between them, each from its own recipe (HomeVillageMade). What the village itself makes for hands to use stays the game's own and its recipes are left out (KeptByTheVillage); the old houses stay as walls and floors nobody sees, so doors, beds and fires are where play has them.
public static class HomeVillageMadeShown
{
    public static readonly HashSet<string> KeptByTheVillage = new() { "dock", "round the fire", "canoe yard" };
    public static readonly HashSet<string> Stopping = new() { "flame tree", "canoe gate", "sail walk" };

    public static bool On => HomeVillageLaid.Made;

    public static void Draw(Transform village, Transform root, HomeVillagePlan plan)
    {
        foreach (Transform child in village)
            if (child.name == "Hut") Bare(child);
        HomeVillageMade.Hand(() => plan, null);
        var made = HomeVillageMade.Settlement(plan);
        KitMesh homes = KitMesh.Made(), between = KitMesh.Made(), stops = KitMesh.Made();
        foreach (var b in made.buildings)
        {
            var corner = CottageDress.Corner(b);
            homes.Add(SettlementKinds.Make(b, CottageDress.Below(b, (x, z) => plan.Ground(new Vector2(x, z)))), new Vector3(corner.x, b.floor, corner.y), Quaternion.Euler(0f, b.Turn, 0f), b.mirrored);
        }
        var lamps = new List<(Vector3, float)>();
        foreach (var (recipe, corner, turn) in made.pieces)
        {
            if (KeptByTheVillage.Contains(recipe.type)) continue;
            var way = Quaternion.Euler(0f, turn, 0f);
            (Stopping.Contains(recipe.type) ? stops : between).Add(recipe, corner, way);
            if (recipe.type != "by the fire")
                foreach (var g in recipe.glows) lamps.Add((corner + way * g.at, g.size.x));
        }
        HomeVillageLamps.Hang(root, lamps);
        KitDrawn.Draw(root, "Homes made again", homes, false);
        KitDrawn.Draw(root, "Between the homes", between, false);
        KitDrawn.Draw(root, "The tree, the gate and the sail walk", stops, true);
    }

    public static void Bare(Transform old)
    {
        foreach (var drawn in old.GetComponentsInChildren<MeshRenderer>(true)) Object.DestroyImmediate(drawn);
    }
}
