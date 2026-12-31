using System;
using UnityEngine;

// The ground a thrown thing comes down on where this machine has none to stand on (-between-two): the machine that keeps the things may be kilometres from the friend who throws, and the island the friend stands on is raised on the friend's machine alone, so there the island's plan answers. Without it a coconut thrown on a far hill fell through the hill to the sea on the keeper's machine, and then lay a stone's throw farther down the slope than the friend saw it land, a torch went out and an egg did not break. Which plan lies under a place is asked again only when the thing has gone some way.
public sealed class LandBetween
{
    public const float AsksAgain = 40f;

    readonly Func<Vector2, Func<Vector2, float>> under;
    Func<Vector2, float> plan;
    Vector2 askedAt = new(float.NaN, float.NaN);

    public LandBetween(Func<Vector2, Func<Vector2, float>> under) => this.under = under;

    float Planned(Vector2 at)
    {
        if (!((at - askedAt).sqrMagnitude < AsksAgain * AsksAgain)) (plan, askedAt) = (under(at), at);
        return plan != null ? plan(at) : float.NegativeInfinity;
    }

    public float Ground(Vector3 at, float? stoodOn, bool raised, float nothing)
    {
        if (raised && stoodOn is { } firm) return firm;
        float highest = Mathf.Max(stoodOn ?? float.NegativeInfinity, Planned(new Vector2(at.x, at.z)));
        return float.IsNegativeInfinity(highest) ? nothing : highest;
    }
}
