using System;
using System.Globalization;
using System.Linq;
using UnityEngine;

// Every place's offline facts from the one list (PlaceList): `places [key ...]` prints a line a place, its buildings, the homes among them, its people where its plan counts them, its pieces, and its triangles whole and plain, as its own test counts them.
[PlaceTool("places")]
public static class PlacesTool
{
    public static int Run(string[] args)
    {
        HomeIslandGround.Fill();
        foreach (var place in PlaceList.All.Where(p => args.Length < 2 || args.Skip(1).Contains(p.key)))
        {
            var plan = place.Plan;
            KitMesh whole = new(), plain = new() { plain = true, leavesWithin = true };
            void Both(KitRecipe r)
            {
                whole.Add(r, Vector3.zero, Quaternion.identity);
                plain.Add(r, Vector3.zero, Quaternion.identity);
            }
            foreach (var b in plan.buildings.Where(b => b.kit != null)) Both(SettlementKinds.Make(b, CottageDress.Below(b, place.Ground.Height)));
            foreach (var (recipe, _, _) in plan.pieces) Both(recipe);
            string people = place.people == null ? "people not counted" : $"{place.people()} people";
            Console.WriteLine(string.Format(CultureInfo.InvariantCulture, "{0}: {1} buildings, {2} homes, {3}, {4} pieces, {5:N0} whole, {6:N0} plain", place.key, plan.buildings.Count, plan.buildings.Count(b => b.household.lived), people, plan.pieces.Count, whole.Triangles, plain.Triangles));
        }
        return 0;
    }
}
