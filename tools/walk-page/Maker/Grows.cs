using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// What grows at a place whose island the walk page's tellers do not tell (`leafs` in places.json: the cay, the first landfall, the bay behind the Door): its coconut palms as the game cuts them from the leaves' sheet (PalmCut), and the cut leaves of whatever its people planted (HomeSprays), as plants (Isle/Flora.cs) beside its shapes.
public static class Grows
{
    const int Palms = 5;
    const float High = 9f;

    public static void Write(string folder, IEnumerable<(KitRecipe recipe, Vector3 corner, Quaternion turn, bool mirrored)> made, IEnumerable<TestTree> trees, Vector2 middle, float reach, float size)
    {
        var stands = new List<Stand>();
        var mesh = KitMesh.Made();
        foreach (var (recipe, corner, turn, mirrored) in made) mesh.Add(recipe, corner, turn, mirrored);
        for (int sheet = 0; sheet < CityLooks.CutSheets.Length; sheet++)
            if (mesh.skins.Find(k => k.look == CityLooks.CutSheets[sheet]) is { } s && s.triangles.Count > 0) Sprays.Lay(stands, "Village sprays", sheet, s.vertices, s.normals, s.uvs, s.triangles, 4000f, Sprays.Cell);
        foreach (var byForm in trees.Where(t => Palm(t) && Vector2.Distance(new Vector2(t.foot.x, t.foot.z), middle) <= reach).GroupBy(t => Mathf.Abs(Mathf.RoundToInt(t.foot.x * 7f + t.foot.z * 13f)) % Palms).OrderBy(g => g.Key))
        {
            int seed = PalmPlan.Seed(1, byForm.Key);
            ForestShapes.Shape At(IslandPlantShapes.Level level) => PalmCut.Make(seed, High, level);
            var stand = new Stand("Palm " + byForm.Key, (At(IslandPlantShapes.Level.Whole), TreeLevels.PalmWholeTo), (At(IslandPlantShapes.Level.Low), TreeLevels.PalmPlainTo), (At(IslandPlantShapes.Level.Far), 4000f)) { shadow = true, palm = PalmCut.Crown(seed, High) };
            foreach (var t in byForm) stand.places.Add(Matrix4x4.TRS(t.foot + Vector3.down * 0.05f, Quaternion.Euler(0f, t.turn * (t.turn > 7f ? 1f : Mathf.Rad2Deg), 0f), Vector3.one * (t.height / High)));
            stands.Add(stand);
        }
        Flora.Write(folder, stands, Vector3.zero, size);
    }

    public static bool Palm(TestTree t) => t.species == TestSpecies.Palm && t.kind is not (TestTreeKind.Log or TestTreeKind.Mat) && t.height >= 0.5f;
}
