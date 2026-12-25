// One clumsy visitor of the two ways into the city in the cave (brief 436): the game's own body there (PassageBody) begun somewhere in a passage, with a will of its own drawn from its seed: on along the passage or against it, at whatever is ahead, backwards, hopping, into the walls, its hands now open and now closed; it writes down where it was in rock, held fast, or fell out of the cave.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public sealed class WaysVisitor
{
    public const float Dt = 1f / 30f, Moved = 0.5f, Window = 6f, Lowest = -60f;

    readonly PassageShape shape;
    readonly System.Random dice;
    readonly int seed, will;
    readonly PassageBody body;

    public readonly List<VisitorFound> found = new();
    public readonly HashSet<(int, int, int)> been = new();
    public float second;

    Vector3 windowFrom, was;
    float yaw, pitch, thinks, windowEnds = Window, blocked, side, ahead = 1f, inRock;
    bool left, right;

    public WaysVisitor(PassageShape shape, IReadOnlyList<Vector3> begins, int seed)
    {
        (this.shape, this.seed) = (shape, seed);
        will = seed % 6;
        dice = new System.Random(seed * 7919 + 31);
        body = new PassageBody(shape, begins[dice.Next(begins.Count)]);
        windowFrom = was = body.at;
        yaw = Any(0f, 6.28f);
    }

    float Any(float from, float to) => from + (float)dice.NextDouble() * (to - from);

    void Found(string kind, string note) => found.Add(new VisitorFound(kind, seed, second, body.at, was, note));

    void Goes(BodyAsks asks)
    {
        body.Step(Dt, asks);
        second += Dt;
    }

    public void Goes(float seconds)
    {
        for (float until = second + seconds; second < until;)
        {
            var before = body.at;
            thinks -= Dt;
            if (will == 0) yaw += blocked > 0.1f ? 0.4f : -0.03f;
            else if (thinks <= 0f || blocked > 1.2f)
            {
                (thinks, blocked, yaw, pitch) = (Any(2f, 14f), 0f, Any(0f, 6.28f), Any(-1f, 1f));
                (left, right) = (dice.Next(3) == 0, dice.Next(3) == 0);
                (ahead, side) = will == 1 ? (-1f, 0f) : will == 4 ? (1f, Any(-1f, 1f)) : (1f, 0f);
            }
            Goes(new BodyAsks { ahead = ahead, side = side, yaw = yaw, pitch = pitch, jump = will == 2 && dice.Next(25) == 0 || dice.Next(300) == 0, left = left, right = right });
            blocked = (body.at - before).magnitude < Dt * 0.4f ? blocked + Dt : 0f;
            if (!Looks()) return;
        }
    }

    bool Looks()
    {
        var at = body.at;
        been.Add((Mathf.FloorToInt(at.x), Mathf.FloorToInt(at.y), Mathf.FloorToInt(at.z)));
        if (at.y < Lowest)
        {
            Found("out of the place", "it falls for ever");
            return false;
        }
        inRock = shape.Air(at.x, at.y + body.high * 0.55f, at.z) < 0.02f ? inRock + Dt : 0f;
        if (inRock > 1f)
        {
            Found("inside something", "in the rock");
            inRock = -1e6f;
        }
        if ((at - windowFrom).magnitude > Moved) (windowFrom, windowEnds, was) = (at, second + Window, at);
        if (second < windowEnds) return true;
        for (int k = 0; k < 10; k++)
            for (int i = 0; i < 60; i++)
            {
                Goes(new BodyAsks { ahead = 1f, yaw = k * 0.785f, pitch = k == 8 ? 1.2f : k == 9 ? -1.2f : 0f, jump = i is 5 or 35, left = k > 5, right = k > 5 && i > 30 });
                if ((body.at - at).magnitude > Moved) return true;
            }
        Found("stuck", FormattableString.Invariant($"{body.high:0.00} high"));
        windowEnds = float.MaxValue;
        return false;
    }
}
