using System.Collections.Generic;
using UnityEngine;

// The ground, the kit and the tally a great city's front pieces share while they are laid (C51): what is taken, the ways out of the doors, each piece's kind by its name, and the two ways a piece is laid: stretched between two points (Place: never across a doorway) or stood at one (Stand).
public sealed class CityPieces
{
    const float DoorWay = 4f, DoorBeside = 0.6f, AcrossEvery = 0.25f;

    public readonly CityPlan plan;
    public readonly CityBlocks blocks;
    public readonly System.Func<Vector2, float> ground;
    public readonly float sea;
    public readonly string city;
    public readonly KitType[] kinds;
    public readonly CityTaken taken = new();
    public readonly SortedDictionary<string, float> metres = new();
    public int pieces;
    readonly List<(Vector2 mid, Vector2 front, float wide, float deep)> doorWays = new(), doorKeeps = new();
    public int acrossDoors;

    public CityPieces(CityPlan plan, CityBlocks blocks, System.Func<Vector2, float> ground, float sea, string city, KitType[] kinds)
    {
        (this.plan, this.blocks, this.ground, this.sea, this.city, this.kinds) = (plan, blocks, ground, sea, city, kinds);
    }

    public void Take(List<(Vector2 from, Vector2 to)> paths)
    {
        foreach (var k in blocks.made) taken.Put(k);
        foreach (var pl in plan.plots) if (!CityBlocks.Drawn(pl)) taken.Put((pl.at, pl.front.sqrMagnitude > 1e-6f ? pl.front.normalized : Vector2.up, pl.width, pl.depth));
        foreach (var k in blocks.kits)
        {
            var fwd = k.turn * Vector3.forward;
            var front = new Vector2(-fwd.x, -fwd.z);
            if (k.recipe.type is EarthworkWall.Name or EarthworkFace.Name) taken.Put((KitOnGround.Placed(k.recipe, k.corner, front, false, k.recipe.frontage * 0.5f, k.recipe.depth * 0.5f), front, k.recipe.frontage, k.recipe.depth));
            foreach (var d in k.recipe.doors)
            {
                var door = KitOnGround.Placed(k.recipe, k.corner, front, k.mirrored, d.at.x, d.at.z);
                taken.Put((door + front * (DoorWay * 0.5f), front, d.wide + DoorBeside * 2f, DoorWay));
                doorWays.Add((door + front * (DoorWay * 0.5f), front, DoorHalf(k.recipe, d) * 2f + DoorBeside * 2f, DoorWay));
                doorKeeps.Add((door + front * (DoorWay * 0.5f), front, DoorHalf(k.recipe, d) * 2f, DoorWay));
            }
        }
        foreach (var t in plan.furniture) taken.Put((t.at, Vector2.up, 0.1f, 0.1f));
        if (paths != null)
            foreach (var (from, to) in paths)
            {
                var along = to - from;
                if (along.sqrMagnitude < 1e-4f) continue;
                taken.Put(((from + to) * 0.5f, along.normalized, CityPaving.PathWide + DoorBeside * 2f, along.magnitude + 1f));
            }
    }

    public void Counted(KitType kind, float run)
    {
        metres.TryGetValue(kind.name, out float m);
        metres[kind.name] = m + run;
        pieces++;
    }

    public static float DoorHalf(KitRecipe r, KitDoor d)
    {
        float half = d.wide * 0.5f;
        foreach (var t in r.thresholds)
            if (d.at.x > t.lo.x - 0.1f && d.at.x < t.hi.x + 0.1f) half = Mathf.Max(half, Mathf.Max(d.at.x - t.lo.x, t.hi.x - d.at.x));
        return half;
    }

    public static int SeedAt(int salt, Vector2 at) => Mathf.FloorToInt(Seeded.Unit(salt, Mathf.RoundToInt(at.x * 4f), Mathf.RoundToInt(at.y * 4f)) * 1e6f);

    public KitType Kind(string name)
    {
        foreach (var k in kinds) if (k.name == name) return k;
        return null;
    }

    bool AcrossADoor(Vector2 pa, Vector2 pb)
    {
        float run = (pb - pa).magnitude;
        int n = Mathf.Max(1, Mathf.CeilToInt(run / AcrossEvery));
        foreach (var w in doorWays)
        {
            if (CityBlocks.Distance(w, (pa + pb) * 0.5f) > run * 0.5f + 1f) continue;
            for (int i = 0; i <= n; i++)
                if (CityBlocks.Distance(w, Vector2.Lerp(pa, pb, i / (float)n)) <= 0f)
                {
                    acrossDoors++;
                    return true;
                }
        }
        return false;
    }

    public bool InADoorWay(Vector2 at, float within)
    {
        foreach (var w in doorKeeps)
            if (CityBlocks.Distance(w, at) <= within) return true;
        return false;
    }

    public bool Place(KitType kind, Vector2 pa, Vector2 pb, Vector2 toward, float y, int seed)
    {
        var chord = pb - pa;
        float run = chord.magnitude;
        if (run < CityFronts.Shortest || AcrossADoor(pa, pb)) return false;
        var dir = chord / run;
        var front = new Vector2(dir.y, -dir.x);
        if (Vector2.Dot(front, toward) < 0f) front = -front;
        var side = new Vector2(front.y, -front.x);
        var corner = Vector2.Dot(-side, dir) > 0f ? pa : pb;
        var recipe = KitBuildings.Front(city, kind, run, seed);
        if (recipe == null) return false;
        var mid = corner - side * (run * 0.5f) - front * (kind.depth * 0.5f);
        var at = new Vector3(corner.x, float.IsNaN(y) ? ground(mid) : y, corner.y);
        blocks.kits.Add(new CityBlocks.Laid(recipe, at, CityBlocks.Facing(front), false));
        blocks.Made(recipe, at, front, false);
        taken.Put(blocks.made[blocks.made.Count - 1]);
        if (float.IsNaN(y)) blocks.carried += KitOnGround.CarryDown(recipe, at, front, false, ground);
        Counted(kind, run);
        return true;
    }

    public void Stand(KitRecipe recipe, Vector2 at, Vector2 front, bool carry = true)
    {
        if (recipe == null) return;
        if (carry) blocks.Stand(recipe, at, ground(at), front, ground);
        else
        {
            var corner = at + new Vector2(front.y, -front.x) * (recipe.frontage * 0.5f) + front * (recipe.depth * 0.5f);
            blocks.kits.Add(new CityBlocks.Laid(recipe, new Vector3(corner.x, ground(at), corner.y), CityBlocks.Facing(front), false));
        }
    }
}
