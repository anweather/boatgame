using System;
using System.Collections.Generic;
using UnityEngine;

// One ordinary island's trail to a view (D36): where its start, its stop and its seat are, which way the seat faces, what it gives away and where that stands, in metres round the island's middle; and the trail laid as a settlement plan of pieces (TrailLaid), so that it is drawn, thinned and stood on as any small place is. Which island has one, and all these numbers, are ViewTrails'.
public enum TrailGoal
{
    Raft,
    Isle,
    Homes,
    Canoe,
}

public sealed class ViewTrail
{
    public TrailGoal goal;
    public Vector2 start, stop, seat, at;
    public Vector3 eye;
    public float startWay, faces, away, tall, wide, length, climbs, seenFrom;
    public int seed, stopKind;
    public string of = "";
    public Find find;
    public readonly List<Vector2> stumps = new();
    public readonly List<Vector2> line = new(), on = new();
    public readonly List<(Vector2 at, float reach)> felled = new();

    public string Line() => string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0} {1}{2:0} m off at {3:0} degrees, {4:0.00} by {5:0.0} degrees in the eye; {6:0} m of path up {7:0} m, seen from {8:0}% of it", goal, of, away, faces, tall, wide, length, climbs, seenFrom * 100f);
}

public sealed class LeftOnShore
{
    public Find find;
    public Vector2 at;
    public float turn;
    public bool byHomes;
    public int seed;
}

public static class TrailLaid
{
    public const float RaftUp = 0.55f, RaftLeast = 0.1f;

    public static float RaftTurn(ViewTrail t) => t.faces + 30f + t.seed % 40;

    public static float RaftHeel(ViewTrail t) => 5f + t.seed % 9;

    public static float CanoeTurn(ViewTrail t) => t.faces + 60f + t.seed % 50;

    public static Vector3 RaftFoot(ViewTrail t, Func<Vector2, float> height) => new(t.at.x, Mathf.Max(height(t.at) + RaftUp, RaftLeast), t.at.y);

    public static (Vector3 at, Quaternion turn)? Lies(ViewTrail t, Func<Vector2, float> height) => t.goal switch
    {
        TrailGoal.Raft => FindPieces.OnRaft(t.find, RaftFoot(t, height), RaftTurn(t), RaftHeel(t)),
        TrailGoal.Canoe => FindPieces.InCanoe(t.find, new Vector3(t.at.x, height(t.at) + TrailPieces.CanoeUp, t.at.y), CanoeTurn(t)),
        _ => null,
    };

    public static (Vector3 at, Quaternion turn) Lies(LeftOnShore left, Func<Vector2, float> height) => FindPieces.OnLeft(left.find, new Vector3(left.at.x, height(left.at), left.at.y), left.turn, left.byHomes, left.seed);

    public static SmallPlace Place(LeftOnShore left, Func<Vector2, float> height, int sightMost) => new(FindPieces.LeftHere, Of(left, height), (x, z) => height(new Vector2(x, z)), sightMost);

    public static SettlementPlan Of(LeftOnShore left, Func<Vector2, float> height, Vector2 by = default)
    {
        var plan = new SettlementPlan("left-" + left.seed);
        var r = new KitRecipe("plain", FindPieces.LeftHere, BuildingRole.Street, true, 1f, 1f, 5);
        plan.pieces.Add((r, new Vector3(left.at.x + by.x, 0f, left.at.y + by.y), 0f));
        FindPieces.Left(r, (x, z, up) => new Vector3(x, height(new Vector2(x, z) + left.at) + up, z), Vector2.zero, left.turn, left.byHomes, left.seed, Rags[left.seed % Rags.Length]);
        return plan;
    }

    public static SeenFar SeenAs(TrailGoal goal) => goal switch { TrailGoal.Isle => SeenFar.Isle, TrailGoal.Homes => SeenFar.Smoke, _ => SeenFar.Mast };

    public static SmallPlace Place(ViewTrail t, Func<Vector2, float> height, int sightMost) => new("the trail to a view", Of(t, height), (x, z) => height(new Vector2(x, z)), sightMost);

    static readonly string[] Rags = { CityLooks.FlameDeep, CityLooks.Linen, CityLooks.FlaxBlue };

    public static SettlementPlan Of(ViewTrail t, Func<Vector2, float> height, Vector2 by = default)
    {
        var plan = new SettlementPlan("trail-" + t.seed);
        string rag = Rags[t.seed % Rags.Length];
        void Piece(string type, Vector2 at, Action<KitRecipe, Func<float, float, float, Vector3>> lay)
        {
            var r = new KitRecipe("plain", type, BuildingRole.Street, true, 1f, 1f, plan.pieces.Count + 5);
            plan.pieces.Add((r, new Vector3(at.x + by.x, 0f, at.y + by.y), 0f));
            lay(r, (x, z, up) => new Vector3(x - at.x, height(new Vector2(x, z)) + up, z - at.y));
        }
        Piece(TrailPieces.Start, t.start, (r, on) => TrailPieces.Sign(r, on, t.start, t.startWay, t.seed, rag));
        Piece(TrailPieces.Stop, t.stop, (r, on) => TrailPieces.WorthAStop(r, on, t.stop, t.stopKind, t.seed, rag));
        for (int k = 0; k < t.stumps.Count; k++)
        {
            int n = k;
            Piece(TrailPieces.Stumps, t.stumps[k], (r, on) => TrailPieces.Stump(r, on, t.stumps[n], t.seed % 1000 + n));
        }
        Piece(TrailPieces.View, t.seat, (r, on) => TrailPieces.Seat(r, on, t.seat, t.faces, t.seed % 1000, CityLooks.Drift, CityLooks.Damp));
        if (t.goal == TrailGoal.Raft) Piece(TrailPieces.Wreck, t.at, (r, on) => TrailPieces.Raft(r, new Vector3(0f, RaftFoot(t, height).y, 0f), RaftTurn(t), RaftHeel(t), t.faces - 80f, t.seed % 1000, rag, false));
        if (t.goal == TrailGoal.Canoe) Piece(TrailPieces.Beached, t.at, (r, on) => TrailPieces.Canoe(r, on, t.at, CanoeTurn(t), TrailPieces.CanoeLong, t.seed % 1000, rag));
        return plan;
    }
}
