using System.Collections.Generic;
using UnityEngine;

// A bone city's farmsteads laid on its hinterland (C96): at each of the hinterland's farmsteads (Hinterland.Plan's places) the farmstead of the city's own pieces (BoneFarmstead): its layout and hand from the seed of its place, its front to its road, its loft rib house and its kelp hut store laid as the city's own plots are (CityBlocks.Add: entered, floored, carried down), its yard wall and its garden's rye and sea kale stood as the city's front pieces are, each on the ground at its middle and carried down.
public static class CityFarmsteads
{
    public const int SeedFrom = 9300, HouseForm = 1;

    public static bool Lays(CityPlan plan) => plan != null && plan.theme != null && plan.theme.id == BoneFarmstead.City;

    public sealed class Said
    {
        public int farmsteads, houses, stores, walls, plants;
        public readonly List<(Vector2 at, int layout, bool mirrored)> laid = new();

        public override string ToString() => $"{farmsteads} farmsteads ({houses} houses, {stores} stores, {walls} pieces of yard wall, {plants} plants in their gardens)";
    }

    public static Said Lay(CityPlan plan, IEnumerable<HinterlandPlace> places, CityBlocks blocks, System.Func<Vector2, float> ground, float sea)
    {
        var said = new Said();
        if (!Lays(plan)) return said;
        var house = plan.theme.Of(BuildingRole.House);
        var hut = plan.theme.Of(BuildingRole.PoorHouse);
        foreach (var place in places)
        {
            if (place.kind != HinterlandPlaceKind.Farmstead) continue;
            var front = Front(place);
            var side = new Vector2(front.y, -front.x);
            int seed = Mathf.FloorToInt(Seeded.Unit(SeedFrom, Mathf.RoundToInt(place.at.x * 4f), Mathf.RoundToInt(place.at.y * 4f)) * 1e6f);
            int layout = Mathf.FloorToInt(Seeded.Unit(seed, 1) * BoneFarmstead.Layouts) % BoneFarmstead.Layouts;
            bool mirrored = Seeded.Unit(seed, 2) < 0.5f;
            Vector2 World(Vector2 local) => place.at + side * ((mirrored ? BoneFarmstead.Wide - local.x : local.x) - BoneFarmstead.Wide * 0.5f) - front * (local.y - BoneFarmstead.Deep * 0.5f);
            Vector2 Facing(Vector2 local) => (side * (mirrored ? -local.x : local.x) - front * local.y).normalized;
            foreach (var part in BoneFarmstead.Plan(layout, seed))
            {
                var at = World(part.at);
                var facing = Facing(part.Facing);
                switch (part.piece)
                {
                    case FarmPiece.House:
                    case FarmPiece.Store:
                    {
                        bool isHouse = part.piece == FarmPiece.House;
                        var type = isHouse ? house : hut;
                        if (type == null) continue;
                        var plot = new CityPlot { type = type, at = at, front = facing, width = part.frontage, depth = part.depth, form = isHouse && type.forms != null && type.forms.Length > HouseForm ? HouseForm : -1, mirrored = mirrored, standing = Standing.Middle };
                        blocks.Add(plot, ground, sea);
                        if (isHouse) said.houses++;
                        else said.stores++;
                        break;
                    }
                    default:
                    {
                        var recipe = BoneFarmstead.Piece(part, seed);
                        if (recipe == null) continue;
                        Stand(blocks, ground, recipe, at, facing);
                        if (part.piece == FarmPiece.Wall) said.walls++;
                        else said.plants++;
                        break;
                    }
                }
            }
            said.farmsteads++;
            said.laid.Add((place.at, layout, mirrored));
        }
        return said;
    }

    static Vector2 Front(HinterlandPlace place)
    {
        var pts = place.road?.points;
        if (pts != null && pts.Count >= 2)
        {
            var last = pts[pts.Count - 1];
            var end = new Vector2(last.x, last.z);
            for (int i = pts.Count - 2; i >= 0; i--)
            {
                var p = new Vector2(pts[i].x, pts[i].z);
                if ((p - end).sqrMagnitude > 64f) return (p - place.at).normalized;
            }
        }
        return Vector2.up;
    }

    static void Stand(CityBlocks blocks, System.Func<Vector2, float> ground, KitRecipe recipe, Vector2 at, Vector2 front)
    {
        var side = new Vector2(front.y, -front.x);
        var corner = at + side * (recipe.frontage * 0.5f) + front * (recipe.depth * 0.5f);
        var c = new Vector3(corner.x, ground(at), corner.y);
        blocks.kits.Add(new CityBlocks.Laid(recipe, c, Quaternion.LookRotation(new Vector3(-front.x, 0f, -front.y)), false));
        blocks.carried += CityBlocks.CarryDown(recipe, c, front, false, ground);
    }
}
