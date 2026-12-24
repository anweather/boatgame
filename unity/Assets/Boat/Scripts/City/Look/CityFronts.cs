using System.Collections.Generic;
using UnityEngine;

// A city's streets fronted (C51, the curator from the bone city's pictures: "a camp on a lawn"): the city's own front pieces (KitBuildings.Fronts: the bone city's rib fence, yard wall, drying line, midden and kelp rack) laid wherever no building stands, in this order, each part finding what the ones before it took (CityPieces): the open ground kept (CityOpenGround), the landward wall (CityWallLaid), the quay's deck, the plants at the houses (CityPlants), the streets' sides (CityStreetSides), then what stands on the open ground and the market's square. Each piece stands on the ground at its middle, carried down, drawn with the buildings from its recipe and counted in CityBlocks.made. On the quay's deck: a kerb along both its edges from QuayKerbFrom, KerbGap between pieces where boats tie, a drying line and the quay's goods at its landward end. Plain; the scene lays it.
public sealed class CityFronts
{
    public const float OnLand = 0.3f, Taken = 0.6f, KerbIn = 0.35f, KerbLong = 5f, KerbGap = 1.2f, QuayKerbFrom = 4f, Shortest = 1.2f;
    public const int SeedFrom = 141;

    CityPieces laid;
    CityWallLaid wall;
    CityOpenGround open;
    CityStreetSides sides;
    CityPlants plants;

    public IReadOnlyList<(Vector2 at, float radius)> Towers => wall?.Towers ?? System.Array.Empty<(Vector2, float)>();

    public void Lay(CityPlan plan, CityBlocks blocks, System.Func<Vector2, float> ground, float sea, List<(Vector2 from, Vector2 to)> paths = null)
    {
        string city = CityThemes.KitOf(plan.theme).id;
        var kinds = KitBuildings.Fronts(city);
        laid = new CityPieces(plan, blocks, ground, sea, city, kinds);
        wall = new CityWallLaid(laid);
        open = new CityOpenGround(laid);
        sides = new CityStreetSides(laid);
        plants = new CityPlants(laid, open);
        if (kinds.Length == 0) return;
        laid.Take(paths);
        using (Cost.Of("CityFronts.Spaces")) open.Spaces();
        using (Cost.Of("CityFronts.Plots")) sides.Plots();
        using (Cost.Of("CityFronts.Wall")) wall.Lay();
        using (Cost.Of("CityFronts.Quay")) Quay(laid);
        using (Cost.Of("CityFronts.Plants")) plants.Lay();
        using (Cost.Of("CityFronts.Side")) sides.Lay();
        using (Cost.Of("CityFronts.Open")) open.Open();
        using (Cost.Of("CityFronts.Square")) open.Square();
    }

    public static void At(List<Vector2> line, List<float> along, float t, out Vector2 at, out Vector2 dir)
    {
        int i = 0;
        while (i + 2 < line.Count && along[i + 1] < t) i++;
        float seg = Mathf.Max(1e-4f, along[i + 1] - along[i]);
        dir = (line[i + 1] - line[i]) / seg;
        at = line[i] + dir * (t - along[i]);
    }

    public int onQuay;

    void Quay(CityPieces on)
    {
        var (from, to) = CityPaving.QuayLine(on.plan);
        float len = (to - from).magnitude;
        if (len < 4f) return;
        var dir = (to - from) / len;
        var across = new Vector2(dir.y, -dir.x);
        float half = CityPaving.QuayWide * 0.5f, deck = CityPaving.QuayDeck(on.sea);
        var kerb = on.Kind("quay kerb");
        int seed = Mathf.FloorToInt(Seeded.Unit(SeedFrom, Mathf.RoundToInt(from.x * 4f), Mathf.RoundToInt(from.y * 4f)) * 1e6f);
        if (kerb != null)
            for (int sd = -1; sd <= 1; sd += 2)
                for (float t = QuayKerbFrom; t + Shortest < len; t += KerbLong + KerbGap)
                {
                    float l = Mathf.Min(KerbLong, len - t);
                    var off = across * (sd * (half - KerbIn));
                    if (on.Place(kerb, from + dir * t + off, from + dir * (t + l) + off, -across * sd, deck, seed + Mathf.RoundToInt(t) * 2 + sd)) onQuay++;
                }
        var line = on.Kind("drying line");
        if (line != null)
        {
            var off = across * (half - KerbIn - 1f);
            if (on.Place(line, from + dir * (QuayKerbFrom + 1f) + off, from + dir * (QuayKerbFrom + 1f + line.frontage) + off, -across, deck, seed + 7)) onQuay++;
        }
        var goods = new[] { "baleen chest", "baleen chest", "baleen chest", "vertebra stool", "harpoon rack" };
        for (int i = 0; i < goods.Length; i++)
        {
            var piece = KitBuildings.Furniture(on.city, goods[i]);
            if (piece == null) continue;
            float t = QuayKerbFrom + 1.2f + i * 1.3f;
            var at2 = from + dir * t - across * (half - KerbIn - 1.2f);
            var front = across;
            var side = new Vector2(front.y, -front.x);
            var corner = at2 + side * (piece.frontage * 0.5f) + front * (piece.depth * 0.5f);
            on.blocks.kits.Add(new CityBlocks.Laid(piece, new Vector3(corner.x, deck + (i == 2 ? 0.62f : 0f), corner.y), CityBlocks.Facing(front), false));
            on.blocks.Made(piece, new Vector3(corner.x, deck, corner.y), front, false);
            onQuay++;
        }
    }

    public string Said()
    {
        var sb = new System.Text.StringBuilder();
        foreach (var kv in laid.metres) sb.Append(string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0} {1:0} m, ", kv.Key, kv.Value));
        sb.Append(laid.pieces).Append(" pieces (").Append(sides.unplotted).Append(" m of street side with no plot within ").Append(CityStreetSides.PlotWithin).Append(" m left bare), ").Append(onQuay).Append(" on the quay's deck; ").Append(plants.plants).Append(" plants at ").Append(plants.planted).Append(" houses; ").Append(laid.acrossDoors).Append(" pieces left out across a doorway; ");
        sb.Append(open.greens).Append(" play greens, ").Append(open.playThings).Append(" play things, ").Append(open.greenEdges).Append(" fence and kerb pieces round them, ").Append(open.greenBenches).Append(" benches, ").Append(open.greenRye).Append(" rye tufts; open plots ");
        foreach (var kv in open.uses) sb.Append(kv.Key).Append(' ').Append(kv.Value).Append(", ");
        sb.Append(open.openThings).Append(" things on them; ").Append(open.onSquare).Append(" on the market's square; ");
        return sb.Append(string.Format(System.Globalization.CultureInfo.InvariantCulture, "the wall {0:0} m in {1} pieces ({4} stepped down a slope), {2} gates, {5} coastal towers, {7} turrets, {8} watchtowers, {6} end piers, the largest gap under it {3:0} cm", wall.wallMetres, wall.wallPieces, wall.wallGates, wall.wallGap * 100f, wall.wallSteps, wall.wallTowers, wall.wallEnds, wall.wallTurrets, wall.wallWatchtowers)).ToString();
    }
}
