using System.Collections.Generic;
using UnityEngine;

// A great city's farmsteads laid on its hinterland (C96): at each of the hinterland's farmsteads (Hinterland.Plan's places) the farmstead of the city's own pieces (BoneFarmstead): its layout and hand from the seed of its place, its front to the nearest way drawn within WayReach (an island path or a city street) and set back WayClear off its edge, else to its own road, and none of its pieces on a way, its loft rib house and its kelp hut store laid as the city's own plots are (CityBlocks.Add: entered, floored, carried down), its yard wall and its garden's rye and sea kale stood as the city's front pieces are, each on the ground at its middle and carried down; since C110 each piece the city's own kit's by role (BoneFarmstead.Piece), so a chalk farmstead's yard wall and garden are the missing look's blocks.
public static class CityFarmsteads
{
    public const int SeedFrom = 9300, HouseForm = 1;
    public const float WayReach = 80f, WayClear = 3f;

    public static bool Lays(CityPlan plan) => plan != null && plan.theme != null && Hinterland.SharesOf(plan.theme.id) is { settlements: true };

    public sealed class Said
    {
        public int farmsteads, houses, stores, walls, plants, turned, offWays;
        public readonly List<(Vector2 at, int layout, bool mirrored)> laid = new();

        public override string ToString() => $"{farmsteads} farmsteads ({houses} houses, {stores} stores, {walls} pieces of yard wall, {plants} plants in their gardens; {turned} turned to a way drawn near, {offWays} pieces left off a way)";
    }

    public static Said Lay(CityPlan plan, IEnumerable<HinterlandPlace> places, CityBlocks blocks, System.Func<Vector2, float> ground, float sea, IReadOnlyList<Way> drawn = null)
    {
        var said = new Said();
        if (!Lays(plan)) return said;
        var house = plan.theme.Of(BuildingRole.House);
        var hut = plan.theme.Of(BuildingRole.PoorHouse);
        foreach (var place in places)
        {
            if (place.kind != HinterlandPlaceKind.Farmstead) continue;
            var ways = new List<Way>();
            if (drawn != null) ways.AddRange(drawn);
            foreach (var st in plan.streets) if (st.way != null) ways.Add(st.way);
            var middle = place.at;
            var front = Front(place);
            if (Nearest(ways, middle, WayReach, out var on, out float half))
            {
                front = (on - middle).normalized;
                float back = BoneFarmstead.Deep * 0.5f + half + WayClear;
                if ((on - middle).magnitude < back) middle = on - front * back;
                said.turned++;
            }
            var side = new Vector2(front.y, -front.x);
            int seed = Mathf.FloorToInt(Seeded.Unit(SeedFrom, Mathf.RoundToInt(place.at.x * 4f), Mathf.RoundToInt(place.at.y * 4f)) * 1e6f);
            int layout = Mathf.FloorToInt(Seeded.Unit(seed, 1) * BoneFarmstead.Layouts) % BoneFarmstead.Layouts;
            bool mirrored = Seeded.Unit(seed, 2) < 0.5f;
            Vector2 World(Vector2 local) => middle + side * ((mirrored ? BoneFarmstead.Wide - local.x : local.x) - BoneFarmstead.Wide * 0.5f) - front * (local.y - BoneFarmstead.Deep * 0.5f);
            Vector2 Facing(Vector2 local) => (side * (mirrored ? -local.x : local.x) - front * local.y).normalized;
            foreach (var part in BoneFarmstead.Plan(layout, seed))
            {
                var at = World(part.at);
                var facing = Facing(part.Facing);
                if (Nearest(ways, at, Mathf.Max(part.frontage, part.depth) * 0.5f + 8f, out var wayAt, out float wayHalf) && (wayAt - at).magnitude < wayHalf + Mathf.Max(part.frontage, part.depth) * 0.5f + 0.5f)
                {
                    said.offWays++;
                    continue;
                }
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
                        var recipe = BoneFarmstead.Piece(plan.theme.id, part, seed);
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

    static bool Nearest(List<Way> ways, Vector2 p, float within, out Vector2 at, out float half)
    {
        at = p;
        half = 0f;
        float best = within;
        bool found = false;
        foreach (var w in ways)
        {
            var pts = w.points;
            for (int i = 1; i < pts.Count; i++)
            {
                var a = new Vector2(pts[i - 1].x, pts[i - 1].z);
                var b = new Vector2(pts[i].x, pts[i].z);
                var ab = b - a;
                float t = ab.sqrMagnitude > 1e-6f ? Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude) : 0f;
                var q = a + ab * t;
                float d = (q - p).magnitude - w.halfWidth;
                if (d < best)
                {
                    best = d;
                    at = q;
                    half = w.halfWidth;
                    found = true;
                }
            }
        }
        return found;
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
