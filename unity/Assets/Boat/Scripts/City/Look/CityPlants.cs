using System.Collections.Generic;
using UnityEngine;

// The plants at a great city's houses (C51, the user: "not every house has plants ... some variety who has what"): the city's own (the bone city's beach rye, in tufts or growing from a vertebra pot) at under PlantsShare of the houses by the seed, by its door on one side or both, a pot by it, or a row along its front, each clear of its doorway (C66), of the streets and of the open ground.
public sealed class CityPlants
{
    public const float PlantsShare = 0.5f, PlantOut = 0.55f, PlantApart = 0.7f, PlantStreetClear = 0.4f, PlantClear = 0.25f;

    public int plants, planted;

    readonly CityPieces on;
    readonly CityPlan plan;
    readonly CityBlocks blocks;
    readonly System.Func<Vector2, float> ground;
    readonly string city;
    readonly CityOpenGround spaces;

    public CityPlants(CityPieces on, CityOpenGround spaces)
    {
        this.on = on;
        this.spaces = spaces;
        (plan, blocks, ground, city) = (on.plan, on.blocks, on.ground, on.city);
    }

    bool PlantFree(Vector2 at)
    {
        if (spaces.InSpace(at)) return false;
        foreach (var st in plan.streets)
            if (st.way.Nearest(at, out _) < st.way.halfWidth + PlantStreetClear) return false;
        return true;
    }

    public void Lay()
    {
        var tuft = on.Kind("rye tuft");
        var pot = on.Kind("rye pot");
        if (tuft == null) return;
        var houses = new List<CityBlocks.Laid>();
        foreach (var k in blocks.kits) if (k.recipe.role == BuildingRole.House || k.recipe.role == BuildingRole.PoorHouse) houses.Add(k);
        foreach (var k in houses)
        {
            int seed = Mathf.FloorToInt(Seeded.Unit(CityFronts.SeedFrom + 9, Mathf.RoundToInt(k.corner.x * 4f), Mathf.RoundToInt(k.corner.z * 4f)) * 1e6f);
            float u = Seeded.Unit(seed, 1);
            if (u >= PlantsShare || k.recipe.doors.Count == 0) continue;
            var fwd = k.turn * Vector3.forward;
            var front = new Vector2(-fwd.x, -fwd.z);
            var side = new Vector2(front.y, -front.x);
            var d = k.recipe.doors[0];
            var door = KitOnGround.Placed(k.recipe, k.corner, front, k.mirrored, d.at.x, d.at.z);
            var spots = new List<(Vector2 at, KitType kind)>();
            float beside = CityPieces.DoorHalf(k.recipe, d) + tuft.frontage * 0.5f + PlantClear;
            int scheme = Mathf.FloorToInt(u / PlantsShare * 4f);
            if (scheme == 0) spots.Add((door + front * PlantOut + side * (Seeded.Unit(seed, 2) < 0.5f ? beside : -beside), tuft));
            else if (scheme == 1) { spots.Add((door + front * PlantOut + side * beside, tuft)); spots.Add((door + front * PlantOut - side * beside, tuft)); }
            else if (scheme == 2 && pot != null) spots.Add((door + front * PlantOut + side * (Seeded.Unit(seed, 3) < 0.5f ? beside : -beside), pot));
            else
            {
                int n = 3 + Mathf.FloorToInt(Seeded.Unit(seed, 4) * 4f);
                float dir = Seeded.Unit(seed, 5) < 0.5f ? 1f : -1f;
                for (int i = 0; i < n; i++) spots.Add((door + front * PlantOut + side * (dir * (beside + 0.2f + i * PlantApart)), tuft));
            }
            int laid = 0;
            foreach (var (at, kind) in spots)
            {
                if (!PlantFree(at) || on.InADoorWay(at, kind.frontage * 0.5f)) continue;
                var recipe = KitBuildings.Front(city, kind, kind.frontage, seed + laid * 7 + 11);
                if (recipe == null) continue;
                var corner = at + side * (kind.frontage * 0.5f) + front * (kind.depth * 0.5f);
                blocks.kits.Add(new CityBlocks.Laid(recipe, new Vector3(corner.x, ground(at), corner.y), CityBlocks.Facing(front), false));
                on.taken.Put((at, front, kind.frontage, kind.depth));
                laid++;
            }
            plants += laid;
            if (laid > 0) planted++;
        }
    }
}
