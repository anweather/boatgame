using System.Collections.Generic;
using UnityEngine;

// A great city's fishing hamlets laid on its hinterland's beaches (C96, the user: "Yes, with a dugout"): at each of the hinterland's fishing hamlets (Hinterland.Plan's places) the hamlet of the city's own pieces (BoneHamlet): its layout and hand from the seed of its place, its sea side turned to the lowest ground round it (Seaward, on Rays bearings at Look metres) and its frame's water's edge laid where the ground meets the sea along that bearing (WaterAlong) and moved inland while its landing's seaward end would stand in water deeper than LandingWades (so it is drawn from its recipe, CityBlocks.WadesUnder), its huts and its fish landing laid as the city's plots are (CityBlocks.Add: entered, floored, carried down), its racks, drying line, harpoon rack, baleen chest and dugout canoe stood as the city's front pieces are, none on a way; since C110 each piece the city's own kit's by role (its landing the kit's settlement landing, else the missing look's block; C113: chalk's its own fish landing).
public static class CityHamlets
{
    public const int SeedFrom = 9500, Rays = 24;
    public const float Look = 40f, WaterFrom = -30f, WaterTo = 80f, WaterStep = 1f, InlandStep = 2f, InlandMost = 30f, LandingWades = 1.2f;

    public static bool Lays(CityPlan plan) => plan != null && plan.theme != null && Hinterland.SharesOf(plan.theme.id) is { settlements: true };

    public sealed class Said
    {
        public int hamlets, huts, landings, pieces, offWays, noWater, movedInland;
        public readonly List<(Vector2 at, int layout, bool mirrored, int huts)> laid = new();

        public override string ToString() => $"{hamlets} fishing hamlets ({huts} huts, {landings} fish landings, {pieces} racks, lines, harpoon racks, chests and dugouts; {offWays} pieces left off a way, {noWater} with no sea found near, moved inland {movedInland * InlandStep:0} m in all to keep a landing's end in wading water)";
    }

    public static Said Lay(CityPlan plan, IEnumerable<HinterlandPlace> places, CityBlocks blocks, System.Func<Vector2, float> ground, float sea, IReadOnlyList<Way> drawn = null)
    {
        var said = new Said();
        if (!Lays(plan)) return said;
        var hut = plan.theme.Of(BuildingRole.PoorHouse);
        var landingPiece = KitBuildings.Face(plan.theme.id)?.SettlementPiece(SettlementRole.Landing);
        var landing = landingPiece != null ? System.Array.Find(plan.theme.buildings, b => b.kit == landingPiece) : null;
        var ways = new List<Way>();
        if (drawn != null) ways.AddRange(drawn);
        foreach (var st in plan.streets) if (st.way != null) ways.Add(st.way);
        foreach (var place in places)
        {
            if (place.kind != HinterlandPlaceKind.Hamlet) continue;
            var front = Seaward(place.at, ground, sea);
            if (!WaterAlong(place.at, front, ground, sea, out var water))
            {
                said.noWater++;
                water = place.at;
            }
            var side = new Vector2(front.y, -front.x);
            int seed = Mathf.FloorToInt(Seeded.Unit(SeedFrom, Mathf.RoundToInt(place.at.x * 4f), Mathf.RoundToInt(place.at.y * 4f)) * 1e6f);
            int layout = Mathf.FloorToInt(Seeded.Unit(seed, 1) * BoneHamlet.Layouts) % BoneHamlet.Layouts;
            bool mirrored = Seeded.Unit(seed, 2) < 0.5f;
            var parts = BoneHamlet.Plan(layout, seed);
            var head = parts.Find(x => x.piece == HamletPiece.Landing);
            float along = (mirrored ? BoneHamlet.Wide - head.at.x : head.at.x) - BoneHamlet.Wide * 0.5f;
            for (float inland = 0f; inland < InlandMost; inland += InlandStep)
            {
                var end = water + side * along - front * (head.at.y - head.depth * 0.5f - 1f);
                if (ground(end + front) >= sea - LandingWades && ground(end + front + side * (head.frontage * 0.5f)) >= sea - LandingWades && ground(end + front - side * (head.frontage * 0.5f)) >= sea - LandingWades) break;
                water -= front * InlandStep;
                said.movedInland++;
            }
            var middle = water - front * (BoneHamlet.Deep * 0.5f - 1f);
            Vector2 World(Vector2 local) => middle + side * ((mirrored ? BoneHamlet.Wide - local.x : local.x) - BoneHamlet.Wide * 0.5f) - front * (local.y - BoneHamlet.Deep * 0.5f);
            Vector2 Facing(Vector2 local) => (side * (mirrored ? -local.x : local.x) - front * local.y).normalized;
            int huts = 0;
            foreach (var part in parts)
            {
                var at = World(part.at);
                var facing = Facing(part.Facing);
                float reach = Mathf.Max(part.frontage, part.depth) * 0.5f;
                if (OnAWay(ways, at, reach))
                {
                    said.offWays++;
                    continue;
                }
                switch (part.piece)
                {
                    case HamletPiece.Hut:
                    case HamletPiece.Landing:
                    {
                        bool isHut = part.piece == HamletPiece.Hut;
                        var type = isHut ? hut : landing;
                        if (type == null && !isHut)
                        {
                            var missing = KitBuildings.Settlement(plan.theme.id, SettlementRole.Landing, part.frontage, part.depth, seed);
                            if (missing == null) continue;
                            Stand(blocks, ground, missing, at, facing);
                            said.landings++;
                            continue;
                        }
                        if (type == null) continue;
                        blocks.Add(new CityPlot { type = type, at = at, front = facing, width = part.frontage, depth = part.depth, form = -1, mirrored = mirrored, standing = Standing.Low }, ground, sea);
                        if (isHut)
                        {
                            said.huts++;
                            huts++;
                        }
                        else said.landings++;
                        break;
                    }
                    default:
                    {
                        var recipe = BoneHamlet.Piece(plan.theme.id, part, seed);
                        if (recipe == null) continue;
                        Stand(blocks, ground, recipe, at, facing);
                        said.pieces++;
                        break;
                    }
                }
            }
            said.hamlets++;
            said.laid.Add((place.at, layout, mirrored, huts));
        }
        return said;
    }

    public static Vector2 Seaward(Vector2 at, System.Func<Vector2, float> ground, float sea)
    {
        var best = Vector2.up;
        float lowest = float.MaxValue;
        for (int k = 0; k < Rays; k++)
        {
            float a = k * Mathf.PI * 2f / Rays;
            var d = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
            float h = ground(at + d * Look) + 0.5f * ground(at + d * Look * 0.5f);
            if (h < lowest)
            {
                lowest = h;
                best = d;
            }
        }
        return best;
    }

    public static bool WaterAlong(Vector2 at, Vector2 seaward, System.Func<Vector2, float> ground, float sea, out Vector2 water)
    {
        water = at;
        for (float t = WaterFrom; t <= WaterTo; t += WaterStep)
        {
            var p = at + seaward * t;
            if (ground(p) >= sea) continue;
            if (ground(p - seaward * WaterStep) < sea) continue;
            water = p;
            return true;
        }
        return false;
    }

    static bool OnAWay(List<Way> ways, Vector2 p, float reach)
    {
        foreach (var w in ways)
        {
            var pts = w.points;
            for (int i = 1; i < pts.Count; i++)
            {
                var a = new Vector2(pts[i - 1].x, pts[i - 1].z);
                var b = new Vector2(pts[i].x, pts[i].z);
                var ab = b - a;
                float t = ab.sqrMagnitude > 1e-6f ? Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude) : 0f;
                if ((a + ab * t - p).magnitude < w.halfWidth + reach + 0.5f) return true;
            }
        }
        return false;
    }

    static void Stand(CityBlocks blocks, System.Func<Vector2, float> ground, KitRecipe recipe, Vector2 at, Vector2 front)
    {
        var side = new Vector2(front.y, -front.x);
        var corner = at + side * (recipe.frontage * 0.5f) + front * (recipe.depth * 0.5f);
        var c = new Vector3(corner.x, Mathf.Max(ground(at), 0f), corner.y);
        blocks.kits.Add(new CityBlocks.Laid(recipe, c, Quaternion.LookRotation(new Vector3(-front.x, 0f, -front.y)), false));
        blocks.carried += CityBlocks.CarryDown(recipe, c, front, false, ground);
    }
}
