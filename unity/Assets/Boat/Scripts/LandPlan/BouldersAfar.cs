// The great boulders and outcrops an ordinary island has, as its far shape holds them (643): those as wide as a hut and wider, laid by the rocks' own rules from the same seed (IslandRocks), each one heap in the light its stone has, so that a ridge of stones stands there from afar and does not come at once with the island itself.
using System.Collections.Generic;
using UnityEngine;

public static class BouldersAfar
{
    public const float Widest = 3.5f, Light = 0.85f;

    public readonly struct Stone
    {
        public readonly PlantedHeaps.Heap heap;
        public readonly float foot;
        public readonly Color colour;

        public Stone(PlantedHeaps.Heap heap, float foot, Color colour) => (this.heap, this.foot, this.colour) = (heap, foot, colour);
    }

    public static List<Stone> Of(IslandPlan plan, List<Vector2> trees)
    {
        var stones = new List<Stone>();
        if (plan.made == null || plan.outline || plan.farPoints > 0 || plan.planted?.home != null || plan.planted == null && plan.woodsAfar == null) return stones;
        var heights = BeachPlants.Heights(plan, out int n, out float step);
        foreach (var r in IslandRocks.OnOpenGround(plan, heights, n, step, trees))
        {
            if (r.size.x < Widest || plan.rockAfar?.Found?.Refuses(new Vector2(r.at.x, r.at.z)) == true) continue;
            var c = plan.made.Stone(r.kind).linear * Light;
            c.a = 1f;
            stones.Add(new Stone(new PlantedHeaps.Heap(r.at + Vector3.up * r.size.y, (r.size.x + r.size.z) * 0.25f, r.size.y), r.at.y, c));
        }
        return stones;
    }
}
