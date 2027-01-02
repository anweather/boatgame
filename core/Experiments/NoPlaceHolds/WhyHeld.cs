// Why a spot of an island's rock holds a player (679): whether the cubes left a doubt there (BrokenCliffs.Doubts), what the island's own second look sees there after it has mended, and what the check sees with everything solid and with each kind of solid thing left out in turn, so the rule at fault is told and not guessed.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using UnityEngine;

public static class WhyHeld
{
    const BindingFlags Any = BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance;
    const float Round = 14f;

    static object Of(object from, string field) => from.GetType().GetField(field, Any)?.GetValue(from);

    public static string Said(string place, Vector2[] spots)
    {
        var w = place.Split('/');
        int world = int.Parse(w[0]);
        var said = new StringBuilder();
        var island = HeldIsland.Raised(HeldAsked.Plan(world, w[1]), world, false);
        var rock = island.Of<BrokenCliffsStep.Made>().rock;
        var cliffs = Cliffs(rock);
        if (cliffs != null) Doubted(cliffs, spots, said);
        (rock as ILooksAgain)?.LookAgain();
        MadeWhole.Fill(island);
        var asked = HeldIsland.Asked(island, place, HeldAsked.Fine);
        foreach (var at in spots)
        {
            said.AppendLine($"{at.x:0.0}:{at.y:0.0}: hole {cliffs?.InHole(at.x, at.y)}, the old ground {cliffs?.Drawn(at.x, at.y):0.00}, page {cliffs?.layers?.page.name}");
            var near = asked.solids.Where(s => Near(s, at)).ToList();
            Walk(asked, at, near, "all", said, true);
            foreach (string name in near.Select(s => s.name).Distinct()) Walk(asked, at, near.Where(s => s.name != name).ToList(), $"without {name}", said, false);
            if (cliffs != null) Skin(cliffs, asked, at, said);
            if (cliffs != null) Rock(cliffs, at, said);
            River(island, at, said);
        }
        return said.ToString();
    }

    static BrokenCliffs Cliffs(object rock)
    {
        for (int deep = 0; rock != null && deep < 3; deep++)
        {
            if (rock is BrokenCliffs found) return found;
            var fields = rock.GetType().GetFields(Any);
            if (fields.FirstOrDefault(f => f.FieldType == typeof(BrokenCliffs)) is { } mine) return (BrokenCliffs)mine.GetValue(rock);
            rock = fields.FirstOrDefault(f => f.FieldType == typeof(IBrokenRock))?.GetValue(rock);
        }
        return null;
    }

    static void Doubted(BrokenCliffs cliffs, Vector2[] spots, StringBuilder said)
    {
        if (Of(cliffs, "doubted") is not Delegate doubted)
        {
            said.AppendLine("nothing is doubted anywhere");
            return;
        }
        var looks = ((IEnumerable)Of(doubted.DynamicInvoke(new object[] { null }), "Item1")).Cast<object>().Select(l => ((Vector2)Of(l, "lo"), (Vector2)Of(l, "hi"))).ToList();
        said.AppendLine($"{looks.Count} doubts");
        foreach (var at in spots)
        {
            foreach (var (lo, hi) in looks.Where(l => at.x > l.Item1.x - 3f && at.x < l.Item2.x + 3f && at.y > l.Item1.y - 3f && at.y < l.Item2.y + 3f)) said.AppendLine($"  {at.x:0.0}:{at.y:0.0} looked at, {lo.x:0} to {hi.x:0}, {lo.y:0} to {hi.y:0}");
        }
    }

    static void Rock(BrokenCliffs cliffs, Vector2 at, StringBuilder said)
    {
        var stones = Of(cliffs, "wedged") as WedgedStones;
        for (float dz = -1f; dz <= 1f; dz += 1f)
            for (float dx = -1f; dx <= 1f; dx += 1f)
            {
                float x = at.x + dx, z = at.y + dz;
                var spares = cliffs.Spare(x, z);
                said.AppendLine($"  {x:0.0}:{z:0.0} stones wedged to {stones?.HighAt(x, z):0.0}, heap to {cliffs.Heap(x, z):0.0}, spared {spares.Any}, scars {string.Join(", ", cliffs.scars.all.Where(s => Enumerable.Range(0, 24).Any(k => s.Bite((int)(x * BrokenCliffs.Unit), (int)((cliffs.Drawn(x, z) - 0.5f * k) * BrokenCliffs.Unit), (int)(z * BrokenCliffs.Unit), out int block) > int.MinValue && block != 0)).Select(s => $"{s.middle}"))}");
            }
    }

    static void River(RaisedIsland island, Vector2 at, StringBuilder said)
    {
        if (island.Of<RiverRaisingStep.Made>().land is not { } river) return;
        var things = new RiverMade(river, Color.black).things;
        var here = river.At(at);
        said.AppendLine($"  river: ground {here.ground:0.00} level {here.level:0.00}");
        foreach (var s in things.stones.Where(s => (new Vector2(s.at.x, s.at.z) - at).magnitude < 2.5f + s.size.x * 0.6f)) said.AppendLine($"  stone {s.salt} at {s.at} size {s.size} broken {s.broken} stepping {s.stepping} great {s.great}");
        foreach (var t in things.trunks.Where(t => ((new Vector2(t.from.x, t.from.z) + new Vector2(t.to.x, t.to.z)) * 0.5f - at).magnitude < 6f)) said.AppendLine($"  trunk {t.salt} {t.from} to {t.to} thick {t.thick} across {t.across}");
        foreach (var w in river.walls)
            if (w.line.Exists(p => (p - at).magnitude < 5f)) said.AppendLine($"  wall of {w.line.Count} corners, blocks {w.blocks}, foot {w.foot:0.0}, top {w.top(at):0.0}, great {w.great != null}, nearest {w.line.OrderBy(p => (p - at).magnitude).First()}");
        foreach (var c in river.courses)
            foreach (var f in c.falls) if ((f.at - at).magnitude < 15f) said.AppendLine($"  fall of {c.name} at {f.at} way {f.way} half {f.half:0.0} top {f.top:0.0} foot {f.foot:0.0}");
        foreach (var s in river.stills) if ((s.at - at).magnitude < 15f) said.AppendLine($"  still {s.name} at {s.at} half {s.half} level {s.level:0.0}");
    }

    static bool Near(HeldPlaces.Solid s, Vector2 at)
    {
        foreach (var p in s.triangles) if (Mathf.Abs(p.x - at.x) < Round && Mathf.Abs(p.z - at.y) < Round) return true;
        return false;
    }

    static void Walk(HeldPlaces.Asked asked, Vector2 at, List<WalkedColumns.Solid> solids, string name, StringBuilder said, bool columns)
    {
        var h = new HeldPlaces(new HeldPlaces.Asked { name = name, cell = 0.25f, lo = at - Vector2.one * Round, hi = at + Vector2.one * Round, ground = asked.ground, water = asked.water, town = asked.town, solids = solids });
        said.AppendLine($"  {name}: {string.Join("; ", h.Places().Select(p => $"({p.at.x:0.0}, {p.at.y:0.0}, {p.at.z:0.0}) {p.area:0.0} m2 {p.short_:0.00} short, on {p.by}"))}");
        if (!columns) return;
        said.Append(h.Rim());
        for (int j = -2; j <= 2; j++)
            for (int k = -4; k <= 4; k++) said.AppendLine("    " + h.Column(at.x + k * 0.25f, at.y + j * 0.5f));
    }

    static void Skin(BrokenCliffs cliffs, HeldPlaces.Asked asked, Vector2 at, StringBuilder said)
    {
        var solids = new List<WalkedColumns.Solid>();
        foreach (var (x, y, z) in BrokenSkin.Chunks(cliffs, 1f))
        {
            var key = new CliffKey(CliffKey.Near, x, y, z);
            if (key.Lo.x > at.x + Round || key.Lo.z > at.y + Round || key.Lo.x + key.Size < at.x - Round || key.Lo.z + key.Size < at.y - Round) continue;
            var (points, tris) = CliffPiece.Underfoot(cliffs, key);
            solids.Add(HeldIsland.Of("rock", points, tris));
        }
        var own = new HeldPlaces.Asked { name = "own", cell = 0.25f, ground = (x, z) => cliffs.InHole(x, z) ? float.NaN : cliffs.Drawn(x, z), water = (_, _) => 0f, town = asked.town };
        Walk(own, at, solids, "what its own second look sees", said, false);
        foreach (float by in new[] { 0f, 0.0625f, 0.125f, 0.1875f })
            foreach (float to in new[] { 0f, 0.0625f, 0.125f, 0.1875f }) Walk(own, new Vector2(Mathf.Floor(at.x) + by, Mathf.Floor(at.y) + to), solids, $"the same, its columns moved by {by} and {to}", said, false);
    }
}
