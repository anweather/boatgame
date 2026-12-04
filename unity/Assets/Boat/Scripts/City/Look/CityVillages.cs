using System.Collections.Generic;
using UnityEngine;

// A great city's villages laid on its hinterland (C96, the user: "Yes, city pieces"): each of the villages the island maker laid when it settled the island (Hinterland.villages: BoneVillage's plan in the place's frame, its spine and rib lanes already drawn as the island's ways), its rib houses and kelp huts laid as the city's plots are (CityBlocks.Add: entered, floored, carried down), each rib house in its form and the village's hand, its play things, rib fence, midden and kelp racks stood as the city's front pieces are, none on a way; since C110 each piece the city's own kit's by role (BoneVillage.Piece), so a chalk village's fence, midden, racks and play things are the missing look's blocks.
public static class CityVillages
{
    public static bool Lays(CityPlan plan) => plan != null && plan.theme != null && Hinterland.SharesOf(plan.theme.id) is { settlements: true };

    public sealed class Said
    {
        public int villages, houses, huts, pieces, offWays;
        public readonly List<(Vector2 at, int layout, bool mirrored, int houses)> laid = new();

        public override string ToString() => $"{villages} villages ({houses} rib houses, {huts} kelp huts, {pieces} play things, fences, middens and racks; {offWays} pieces left off a way)";
    }

    public static Said Lay(CityPlan plan, Hinterland hinterland, CityBlocks blocks, System.Func<Vector2, float> ground, float sea, IReadOnlyList<Way> drawn = null)
    {
        var said = new Said();
        if (!Lays(plan) || hinterland == null) return said;
        var house = plan.theme.Of(BuildingRole.House);
        var hut = plan.theme.Of(BuildingRole.PoorHouse);
        foreach (var v in hinterland.villages)
        {
            var ways = new List<Way>();
            if (drawn != null)
                foreach (var w in drawn)
                    if (!v.ways.Contains(w)) ways.Add(w);
            int homes = 0;
            foreach (var part in v.parts)
            {
                float reach = Mathf.Max(part.frontage, part.depth) * 0.5f;
                if (OnAWay(ways, part.at, reach))
                {
                    said.offWays++;
                    continue;
                }
                switch (part.piece)
                {
                    case VillagePiece.House:
                    case VillagePiece.Hut:
                    {
                        bool isHouse = part.piece == VillagePiece.House;
                        var type = isHouse ? house : hut;
                        if (type == null) continue;
                        int form = isHouse && type.forms != null && part.form < type.forms.Length ? part.form : -1;
                        blocks.Add(new CityPlot { type = type, at = part.at, front = part.front, width = part.frontage, depth = part.depth, form = form, mirrored = v.mirrored, standing = isHouse ? Standing.Middle : Standing.Low }, ground, sea);
                        if (isHouse) said.houses++;
                        else said.huts++;
                        homes++;
                        break;
                    }
                    default:
                    {
                        var recipe = BoneVillage.Piece(plan.theme.id, part, v.seed);
                        if (recipe == null) continue;
                        Stand(blocks, ground, recipe, part.at, part.front);
                        said.pieces++;
                        break;
                    }
                }
            }
            said.villages++;
            said.laid.Add((v.at, v.layout, v.mirrored, homes));
        }
        return said;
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
                if (BoneVillage.Segment(p, a, b) < w.halfWidth + reach + 0.5f) return true;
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
