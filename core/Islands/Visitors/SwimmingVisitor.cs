// One clumsy visitor of the city under the sea (brief 436): the game's own body there (DeepSwum, with its breath, the currents, the bell that rides and the hand that comes) with a will of its own drawn from its seed; it writes down where it was held fast, was in rock, left what there is, or where the hand did not bring it to air.
using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class SwimmingVisitor
{
    public const float Dt = 1f / 20f, HandAtMost = 90f;
    const float Cell = 3f;

    readonly DeepSwum body;
    readonly DeepSolid solid;
    readonly IReadOnlyList<Vector3> lures;
    readonly System.Random dice;
    readonly int seed, will;

    public readonly List<VisitorFound> found = new();
    public readonly HashSet<(int, int, int)> been = new();
    public float second;
    public int led;
    public Vector3 at;

    Vector3 windowFrom, was, goal;
    float yaw, pitch, up, side, ahead = 1f, thinks, windowEnds, blocked, handSince = -1f, inRockSince = -1f;

    public SwimmingVisitor(DeepSolid solid, IReadOnlyList<Vector3> lures, int seed)
    {
        body = new DeepSwum(solid, Vector3.zero);
        this.solid = body.solid;
        this.lures = lures;
        this.seed = seed;
        will = seed % 8;
        dice = new System.Random(seed * 7919 + 29);
        at = body.ride.at + new Vector3(0f, seed < 8 ? 0.7f : -1.5f, 0f);
        windowFrom = was = at;
        windowEnds = 10f;
        yaw = Any(0f, 360f);
    }

    public static (int, int, int) CellOf(Vector3 p) => (Mathf.FloorToInt(p.x / Cell), Mathf.FloorToInt(p.y / Cell), Mathf.FloorToInt(p.z / Cell));

    float Any(float from, float to) => from + (float)dice.NextDouble() * (to - from);

    void Found(string kind, string note) => found.Add(new VisitorFound(kind, seed, second, at, was, note));

    void Goes(SwumWish wish)
    {
        second += Dt;
        var world = new DeepTurned(Vector3.zero).World(at);
        if (!body.Holds(world) && !body.Dry)
        {
            Found("out of the place", "");
            at = body.ride.at + Vector3.down * 1.5f;
            return;
        }
        at = new DeepTurned(Vector3.zero).Own(body.Goes(world, wish, Dt).eye);
    }

    SwumWish Wish(float turned, float leans, float rises, bool hurry) => new() { ahead = ahead, side = side, up = rises, yaw = turned, pitch = leans, hurry = hurry };

    void Wills()
    {
        thinks -= Dt;
        bool held = (at - was).magnitude < Dt * 0.3f;
        was = at;
        blocked = held ? blocked + Dt : 0f;
        if (will == 0)
        {
            yaw += held ? 20f : -2f;
            return;
        }
        if (will == 5 || will == 2)
        {
            if (thinks <= 0f || (goal - at).magnitude < 0.6f) (goal, thinks) = (lures[dice.Next(lures.Count)], Any(30f, 90f));
            var to = goal - at;
            yaw = Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg;
            pitch = Mathf.Asin(Mathf.Clamp(to.y / Mathf.Max(to.magnitude, 0.01f), -1f, 1f)) * Mathf.Rad2Deg;
            if (blocked < 0.5f) return;
            up = Any(-1f, 1f);
            side = Any(-1f, 1f);
            return;
        }
        if (thinks > 0f && blocked < 1f + will) return;
        (yaw, pitch, up, side, ahead, blocked) = (Any(0f, 360f), Any(-80f, 80f), will == 3 ? 1f : dice.Next(3) - 1, will == 4 ? Any(-1f, 1f) : 0f, will == 4 ? -1f : 1f, 0f);
        thinks = Any(3f, 25f);
    }

    public void Goes(float seconds)
    {
        for (float until = second + seconds; second < until;)
        {
            Wills();
            Goes(Wish(yaw, pitch, up, will % 2 == 0));
            Looks();
        }
    }

    void Looks()
    {
        been.Add(CellOf(at));
        if (body.Rescue != null)
        {
            if (handSince < 0f) (handSince, led) = (second, led + 1);
            if (second - handSince > HandAtMost)
            {
                Found("the hand does not come to air", "");
                handSince = second + 1e6f;
            }
            (windowFrom, windowEnds) = (at, second + 10f);
            return;
        }
        if (handSince >= 0f && !body.Dry && at.y < -1f) Found("let go where there is no air", "");
        handSince = -1f;
        bool rock = solid.Off(at) < DeepSwim.Wide - 0.2f;
        inRockSince = !rock ? -1f : inRockSince < 0f ? second : inRockSince;
        if (rock && second - inRockSince > 1f)
        {
            Found("in rock or a wall", FormattableString.Invariant($"{solid.Off(at):0.00} m off"));
            inRockSince = second + 30f;
        }
        if ((at - windowFrom).magnitude > 0.5f) (windowFrom, windowEnds) = (at, second + 10f);
        if (second < windowEnds) return;
        windowEnds = second + 30f;
        if (body.InTheRide) return;
        var from = at;
        for (int k = 0; k < 10; k++)
            for (int i = 0; i < 20; i++)
            {
                ahead = 1f;
                side = 0f;
                Goes(k < 8 ? Wish(k * 45f, 0f, 0f, true) : new SwumWish { up = k == 8 ? 1f : -1f, hurry = true });
                if (body.Rescue != null || (at - from).magnitude > 0.5f) return;
            }
        Found("stuck", solid.AirAt(at, out _) ? "in air" : "in water");
    }
}
