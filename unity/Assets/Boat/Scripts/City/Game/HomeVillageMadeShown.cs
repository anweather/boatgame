using System;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

// The home village made again (D56, docs/design/studies/home-village-made/), drawn in play in place of the houses of C149 behind -home-village-made: its ten buildings and what stands between them, each from its own recipe (HomeVillageMade), its lamps (HomeVillageLamps), and from afar the houses as HomeAfar has them, on one picture painted from the whole ones (AfarSheet), and the great tree's plain crown; the old round huts' thatch, hidden under the new roofs, is taken off. What the village itself makes for hands to use stays the game's own and its recipes are left out (KeptByTheVillage); the old houses stay as walls and floors nobody sees, so doors, beds and fires are where play has them.
public static class HomeVillageMadeShown
{
    public static HashSet<string> KeptByTheVillage => HomeVillageParts.KeptByTheVillage;
    public static HashSet<string> Stopping => HomeVillageParts.Stopping;

    public static bool On => HomeVillageLaid.Made;

    public static Material Draw(Transform village, Transform root, HomeVillagePlan plan, HomeVillageShapes shapes, Func<Material, VillageLevels.Shape> farther)
    {
        foreach (Transform child in village)
            if (child.name == "Hut")
            {
                Bare(child);
                Unroof(child);
            }
        HomeVillageLamps.Hang(root, shapes.lamps).SeenAfar();
        WindowLamps.Hang(root, shapes.lamps, Village.Instance != null ? Village.Instance.DockHead : Vector3.zero, false);
        SeatsLaid.Lay(typeof(HomeVillageMadeShown), shapes.rests, root.localToWorldMatrix);
        LaddersLaid.Lay(typeof(HomeVillageMadeShown), shapes.ladders.ConvertAll(l => l.Moved(root.rotation, root.position)));
        var room = shapes.room;
        Overhead.Hangs(typeof(HomeVillageMadeShown), feet => room.Over(root == null ? feet : root.InverseTransformPoint(feet)) + (root == null ? 0f : root.position.y));
        KitDrawn.Draw(root, "Homes made again", shapes.homes, false);
        KitDrawn.Draw(root, "Between the homes", shapes.between, false);
        Stands(root, "The tree, the gate, the sail walk and the sail house", shapes.stops);
        var floats = NetFloatsShown.Begin(root, plan);
        if (shapes.parts != null)
        {
            var weather = HomeVillageWeatherShown.Begin(root, plan, shapes, KitDrawn.Draw(root, "What only a storm changes", shapes.waits, false), Stands(root, "What only a storm changes, and stops one", shapes.waitsAndStops));
            floats.takenIn = () => weather.Stormy;
            HomeStormHands.Begin(root, plan);
            BoatsAshoreShown.Begin(root, plan, Vector2.zero, HomeVillageParts.Canoes(plan), name => weather.Drawn(HomeVillageParts.CanoeKey(name)), village, () => VillagePeople.Home, b => HomeCast.GrownOf(b.house), () => weather.Stormy);
            VillageWetShown.Begin(root, plan.site.seed, plan.site.middle, (x, z) => plan.Ground(new Vector2(x, z)), shapes.lamps);
        }
        var afar = KitDrawn.Afar(shapes.farSheet);
        foreach (var skin in shapes.far.skins) Farther(farther, skin, afar);
        foreach (var skin in shapes.farTree.skins) Farther(farther, skin, KitDrawn.Material(skin.look));
        return afar;
    }

    public static Transform Stands(Transform root, string name, KitMesh mesh)
    {
        var drawn = KitDrawn.Draw(root, name, mesh, false);
        foreach (var k in HomeVillageSolids.Stopping(mesh))
        {
            var solid = new GameObject(k.look + ", solid");
            solid.transform.SetParent(drawn, false);
            var m = new Mesh { name = name + ", " + solid.name, hideFlags = HideFlags.DontSave, indexFormat = k.vertices.Count > 65000 ? UnityEngine.Rendering.IndexFormat.UInt32 : UnityEngine.Rendering.IndexFormat.UInt16 };
            m.SetVertices(k.vertices);
            m.SetTriangles(k.triangles, 0);
            solid.AddComponent<MeshCollider>().sharedMesh = m;
        }
        return drawn;
    }

    static void Unroof(Transform old)
    {
        if (BuildingKit.Instance == null) return;
        foreach (Transform part in old)
            if (part.name == BuildingKit.Thatched) BuildingKit.Instance.Unroof(part.position);
    }

    static void Farther(Func<Material, VillageLevels.Shape> farther, KitMesh.Skin skin, Material material)
    {
        if (skin.triangles.Count == 0 || farther(material) is not { } shape) return;
        int from = shape.vertices.Count;
        shape.vertices.AddRange(skin.vertices);
        shape.normals.AddRange(skin.normals);
        for (int i = 0; i < skin.vertices.Count; i++) shape.uvs.Add(CutLeavesDrawn.Is(skin.look) || skin.look == AfarSheet.Look ? skin.UvOf(i) : new Vector2(skin.vertices[i].x + skin.vertices[i].z, skin.vertices[i].y));
        foreach (int t in skin.triangles) shape.triangles.Add(from + t);
    }

    public static void Bare(Transform old)
    {
        foreach (var drawn in old.GetComponentsInChildren<MeshRenderer>(true)) Object.DestroyImmediate(drawn);
    }
}
