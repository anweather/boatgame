// What stands wrong in a city made land first, read from its shapes (#1794): holes in its walks of boards one could step into, ground heaped on its houses' walls, and its street signs, those that stand in a square and those close by one another. Told by E1794 (`sights <kind>:<world>`), held by SightsStandWellTests.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public sealed class SightsRead
{
    const float Grain = 0.05f, Hole = 0.2f, Beside = 0.25f, Heaped = 0.5f, Company = CitySigns.SharedWithin;

    public int boardsAsked, holes, seamsAsked, seams, walls, heaped, posts, names, inSquares, together, mostNames, leftOut;
    public readonly List<Vector2> holesAt = new(), seamsAt = new(), heapedAt = new(), togetherAt = new();
    public float heapedMost;

    readonly HashSet<(int, int)> boarded = new();

    public SightsRead(CityPlan plan, IslandShape shape)
    {
        Func<Vector2, float> ground = p => Mathf.Max(shape.Height(p), shape.banks.Masonry(p));
        var underfoot = new CityUnderfoot(ground);
        var blocks = new CityBlocks();
        if (plan.ships != null)
        {
            var ships = new ShipsLaid(LandFirst.By.Ships(plan), false);
            ships.As(blocks, underfoot);
            Signs(plan, ShipSigns.Spots(plan, ships.made));
            return;
        }
        foreach (var p in plan.plots) blocks.Add(p, ground, 0f, plan.slip);
        blocks.Market(plan, ground);
        blocks.Walkways(plan, ground, 0f, underfoot);
        CityDecks.Lay(plan, blocks, underfoot, ground, 0f);
        Walls(blocks, ground);
        int from = blocks.kits.Count;
        CityBoardwalks.Lay(plan, blocks, underfoot, ground, 0f);
        Boards(blocks, from);
        if (plan.boarded) Seams(plan, underfoot, ground);
        Signs(plan, CitySigns.SignSpots(plan, underfoot.At));
    }

    void Walls(CityBlocks blocks, Func<Vector2, float> ground)
    {
        foreach (var l in blocks.kits.Where(l => l.plot != null && l.plot.type.role is BuildingRole.House or BuildingRole.PoorHouse))
        {
            float w = l.recipe.frontage, d = l.recipe.depth, foot = l.corner.y + l.recipe.floor;
            foreach (var (a, b) in new[] { (new Vector2(-Beside, 0f), new Vector2(-Beside, d)), (new Vector2(w + Beside, 0f), new Vector2(w + Beside, d)), (new Vector2(0f, d + Beside), new Vector2(w, d + Beside)) })
            {
                walls++;
                float most = Enumerable.Range(0, 9).Max(k => Over(Vector2.Lerp(a, b, k / 8f)));
                heapedMost = Mathf.Max(heapedMost, most);
                if (most <= Heaped) continue;
                heaped++;
                heapedAt.Add(l.plot.at);
            }

            float Over(Vector2 p)
            {
                var at = l.corner + l.turn * new Vector3(p.x, 0f, p.y);
                return ground(new Vector2(at.x, at.z)) - foot;
            }
        }
    }

    void Boards(CityBlocks blocks, int from)
    {
        var decks = blocks.kits.Skip(from).Where(l => l.recipe.type == CityBoardwalks.Name).ToList();
        foreach (var l in decks)
            foreach (var s in l.recipe.near.Where(s => Mathf.Abs(s.size.y - CityBoardwalks.PlankThick) < 0.001f))
                Each(l, s.at.x - s.size.x * 0.5f, s.at.x + s.size.x * 0.5f, s.at.z - s.size.z * 0.5f, s.at.z + s.size.z * 0.5f, Grain * 0.7f, p => boarded.Add(Of(p)));
        foreach (var l in decks)
            Each(l, 0f, l.recipe.frontage, 0f, l.recipe.depth, Hole, p =>
            {
                boardsAsked++;
                for (float x = -Hole * 0.5f; x <= Hole * 0.5f + 0.001f; x += Grain)
                    for (float z = -Hole * 0.5f; z <= Hole * 0.5f + 0.001f; z += Grain)
                        if (boarded.Contains(Of(p + new Vector2(x, z)))) return;
                holes++;
                holesAt.Add(p);
            });
    }

    void Seams(CityPlan plan, CityUnderfoot underfoot, Func<Vector2, float> ground)
    {
        foreach (var a in plan.areas.Where(a => a.radius > 0f && a.kind == CityYard.Square && ground(a.at) <= CityBoardwalks.OverTheSea))
            for (float x = -a.radius; x <= a.radius; x += Hole)
                for (float z = -a.radius; z <= a.radius; z += Hole)
                {
                    var p = a.at + new Vector2(x, z);
                    if (a.Off(p) > -0.1f || (a.form?.InTheWater(p) ?? false)) continue;
                    seamsAsked++;
                    if (Enumerable.Range(0, 25).Any(k => boarded.Contains(Of(p + new Vector2(k % 5 - 2, k / 5 - 2) * Grain)))) continue;
                    if (underfoot.OnBoards(p) != null) continue;
                    seams++;
                    seamsAt.Add(p);
                }
    }

    static (int, int) Of(Vector2 p) => (Mathf.FloorToInt(p.x / Grain), Mathf.FloorToInt(p.y / Grain));

    static void Each(CityBlocks.Laid l, float x0, float x1, float z0, float z1, float step, Action<Vector2> one)
    {
        for (float x = x0; x <= x1; x += step)
            for (float z = z0; z <= z1; z += step)
            {
                var at = l.corner + l.turn * new Vector3(x, 0f, z);
                one(new Vector2(at.x, at.z));
            }
    }

    void Signs(CityPlan plan, List<SignPost> signs)
    {
        posts = signs.Count;
        leftOut = CitySigns.SignsLeftOut;
        foreach (var s in signs)
        {
            names += s.boards.Count;
            mostNames = Mathf.Max(mostNames, s.boards.Count);
            if (plan.areas.Any(a => a.radius > 0f && a.kind == CityYard.Square && a.Off(s.at) < 0f) || plan.ships == null && plan.OffTheMarket(s.at) < 0f) inSquares++;
            if (!signs.Any(o => o.at != s.at && (o.at - s.at).magnitude < Company)) continue;
            together++;
            togetherAt.Add(s.at);
        }
    }

    public string Said() => $"boards {boardsAsked} asked, {holes} holes {At(holesAt)}; {seamsAsked} asked in squares of boards, {seams} open {At(seamsAt)}; walls {walls}, ground heaped on {heaped}, {heapedMost:0.0} m at most {At(heapedAt)}; {names} names on {posts} posts, {mostNames} on one, {leftOut} left out, {inSquares} in a square, {together} within {Company:0} m of another {At(togetherAt)}";

    static string At(List<Vector2> at) => at.Count == 0 ? "" : "(" + string.Join(" ", at.GroupBy(p => (Mathf.RoundToInt(p.x / 8f), Mathf.RoundToInt(p.y / 8f))).OrderByDescending(g => g.Count()).Select(g => g.First()).Take(8).Select(p => $"{p.x:0},{p.y:0}")) + ")";
}
