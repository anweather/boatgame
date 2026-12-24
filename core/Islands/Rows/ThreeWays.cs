// Three ways to lay the islands otherwise than in rows (brief 339), side by side on paper: Bent, the whole net bent by a broad soft pattern; the game's own chains (IslandChains), islands drawn to bent lines that die out at both ends; Thrown, places thrown in big squares with room kept between. Each says only where a body would stand; IslandRoom finds the nearest clear place.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class ThreeWays
{
    public static readonly (string name, string what, Action<int, List<PlacedIsland>, IList<Vector3>> way)[] All =
    {
        ("today", "today, in squares", null),
        ("bent", "a: the net bent", Bent),
        ("chains", "b: chains", IslandChains.Lay),
        ("thrown", "c: thrown freely", Thrown),
    };

    static float Pattern(int seed, Vector2 at, float cell, int salt)
    {
        int around = Mathf.RoundToInt(World.Around / cell);
        cell = World.Around / around;
        float fx = (at.x - World.West) / cell, fz = at.y / cell;
        int ix = Mathf.FloorToInt(fx), iz = Mathf.FloorToInt(fz);
        float tx = fx - ix, tz = fz - iz;
        tx = tx * tx * (3f - 2f * tx);
        tz = tz * tz * (3f - 2f * tz);
        float V(int a, int b) => Seeded.Unit(seed, IslandRecipe.Key(((a % around) + around) % around, b), salt) * 2f - 1f;
        return Mathf.Lerp(Mathf.Lerp(V(ix, iz), V(ix + 1, iz), tx), Mathf.Lerp(V(ix, iz + 1), V(ix + 1, iz + 1), tx), tz);
    }

    static Vector2 Push(int seed, Vector2 at, float cell, float most, int salt) => new Vector2(Pattern(seed, at, cell, salt), Pattern(seed, at, cell, salt + 1)) * most;

    public static void Bent(int seed, List<PlacedIsland> placed, IList<Vector3> avoid)
    {
        var room = new IslandRoom(seed, placed, avoid);
        foreach (var b in room.bodies) room.Near(b, b.middle + Push(seed, b.middle, 40000f, 12000f, 971) + Push(seed, b.middle, 15000f, 2500f, 973));
    }

    public static void Thrown(int seed, List<PlacedIsland> placed, IList<Vector3> avoid)
    {
        const float Big = 4f * IslandRecipe.Square;
        var room = new IslandRoom(seed, placed, avoid);
        foreach (var b in room.bodies)
        {
            var corner = new Vector2(World.West + Mathf.Floor((b.middle.x - World.West) / Big) * Big, World.South + Mathf.Floor((b.middle.y - World.South) / Big) * Big);
            Vector2 At(int k) => corner + new Vector2(Seeded.Unit(seed, b.key, 1200 + 2 * k), Seeded.Unit(seed, b.key, 1201 + 2 * k)) * Big;
            bool stands = false;
            for (int k = 0; k < 40 && !stands; k++) stands = room.At(b, At(k));
            if (!stands) room.Near(b, At(0));
        }
    }
}
