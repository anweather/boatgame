using System.Collections.Generic;
using UnityEngine;

// All of the near village that touches no Unity object (#1571, D61), made on a worker once a boat is within sight of the isle, in the isle's own frame: Far, the village's one far block and its lamps, which stand beside the isle's far shape from 12 km in (the tern over the isle's top, its five lamps at night); and, once the isle itself is near, the village laid light level by level (TownLight), what stops a body (NearSolids), its lamps, its fire and its landing's posts. The gleaners' reef raft is left out of it: it goes to the reef and back with them (NearVillageAlive). With -village-weather so are the hung flax, which comes in before rain, and the covers of the white pans.
public sealed class NearIsleMade
{
    public const string Raft = "the gleaners' reef raft";
    public const float From = CitySkyline.From, FadesOver = CitySkyline.FadesOver, PostHead = 1.2f;
    public static readonly Vector2[] Posts = { new(-2.9f, 41.2f), new(2.9f, 41.2f) };

    public readonly HomeVillagePlan plan;
    public readonly List<LaidSeat> rests;
    public readonly SettlementPlan settlement;
    public readonly TownLight town;
    public readonly List<(Vector3 at, float wide)> lamps = new();
    public readonly List<Vector3> vertices = new(), normals = new();
    public readonly List<Color> colours = new();
    public readonly List<int> triangles = new();
    public readonly float highest;
    public readonly KitRecipe raft;
    public readonly (KitRecipe recipe, Vector3 corner, float turn)? hung, covers;
    public readonly Vector3 fire;
    public List<NearSolids.Box> solids;

    public NearIsleMade(NearIsleLaid laid)
    {
        plan = laid.Plan;
        NearVillageMade.Hand(() => plan, null, null, null);
        settlement = NearVillageMade.Settlement(plan);
        for (int i = settlement.pieces.Count - 1; i >= 0; i--)
            if (settlement.pieces[i].recipe.type == Raft)
            {
                raft = settlement.pieces[i].recipe;
                settlement.pieces.RemoveAt(i);
            }
        if (VillageDay.On)
        {
            int at = settlement.pieces.FindIndex(p => p.recipe.type == NearVillageWorks.HungFlax);
            hung = settlement.pieces[at];
            settlement.pieces.RemoveAt(at);
            covers = NearVillageWorks.Covers(plan);
        }
        fire = new Vector3(plan.site.middle.x, plan.Ground(plan.site.middle), plan.site.middle.y);
        Lamps();
        rests = VillageSeats.Of(settlement, (x, z) => plan.Ground(new Vector2(x, z)));
        town = new TownLight(settlement, (x, z) => plan.Ground(new Vector2(x, z)), NearVillageMade.SightMost);
        foreach (var k in town.block)
        {
            int first = vertices.Count;
            var colour = KitMesh.ColourOf(KitMesh.Outdoors(k.look));
            vertices.AddRange(k.vertices);
            normals.AddRange(k.normals);
            for (int i = 0; i < k.vertices.Count; i++) colours.Add(colour);
            foreach (int t in k.triangles) triangles.Add(first + t);
            foreach (var v in k.vertices) highest = Mathf.Max(highest, v.y);
        }
    }

    public List<NearSolids.Box> Solids() => solids ??= NearSolids.Of(plan, settlement);

    void Lamps()
    {
        void Of(KitRecipe r, Vector3 corner, Quaternion way)
        {
            foreach (var g in r.glows)
                if (g.look == CityLooks.Glow) lamps.Add((corner + way * g.at, g.size.x));
        }
        foreach (var b in settlement.buildings)
        {
            var at = CottageDress.Corner(b);
            Of(SettlementKinds.Make(b, CottageDress.Below(b, plan.Ground)), new Vector3(at.x, b.floor, at.y), Quaternion.Euler(0f, b.Turn, 0f));
        }
        foreach (var (recipe, corner, turn) in settlement.pieces) Of(recipe, corner, Quaternion.Euler(0f, turn, 0f));
    }

    public Vector3 PostAt(int i)
    {
        var at = plan.site.At(Posts[i].x, Posts[i].y);
        return new Vector3(at.x, plan.Ground(at), at.y);
    }
}
