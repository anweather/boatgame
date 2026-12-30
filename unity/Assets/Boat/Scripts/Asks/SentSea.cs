using System;
using System.Collections.Generic;
using UnityEngine;

// The sea the board sends crews out over, as far as anybody is sent (#1569, SendsOut.FindsKm), read off the land once a world, on a worker, since it takes many seconds and a board cannot wait for it: the islands as asks see them (AskPlaces), and for each how its coast runs (ChartCoast) and what it shows over the sea (the signs, handed in, since they are above this).
public sealed class SentSea
{
    public readonly int worldSeed;
    public readonly List<AskPlace> places;
    readonly Dictionary<long, Vector2[]> coasts = new();
    readonly Dictionary<long, IReadOnlyList<ShoreSign>> signs = new();

    public SentSea(int worldSeed, Func<IslandPlan, bool> flaxGrows, Func<long, IReadOnlyList<ShoreSign>> signsOf)
    {
        this.worldSeed = worldSeed;
        places = AskPlaces.Of(worldSeed, flaxGrows, SendsOut.FindsKm);
        var near = new List<IslandPlan>();
        IslandPlan.NearInWorld(worldSeed, IslandPlan.Home(worldSeed).DockHead, SendsOut.FindsKm * 1000f, near);
        foreach (var plan in near)
        {
            long island = KeyOf(plan);
            coasts[island] = ChartCoast.Of(plan, plan.half);
            signs[island] = signsOf?.Invoke(island);
        }
    }

    public static long KeyOf(IslandPlan plan) => Chart.KeyOf(plan.centre);

    public Vector2[] CoastOf(long island) => coasts.TryGetValue(island, out var coast) ? coast : null;

    public IReadOnlyList<ShoreSign> SignsOf(long island) => signs.TryGetValue(island, out var shown) ? shown : null;
}
