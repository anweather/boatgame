using System;
using System.Collections.Generic;
using UnityEngine;

// The rock a place of the list brings with it, by the place's key (-town): what a body meets of it where people walk, for the town's file (Met), and the whole of it for the raising of its isle (Handed). A place with none stands on its isle's own ground.
public static class PlaceRocks
{
    static readonly Dictionary<string, (Func<TownSpot, List<(Vector3[] at, int[] tris)>> met, RockRaised raised, CliffLook look)> all = new()
    {
        [PeakHanging.Key] = (PeakCliffs.Met, (spot, heights, n, step, half) => new PeakCliffs(spot, heights, n, step, half), new CliffLook(PeakCliffs.Faces, PeakCliffs.Tops)),
    };

    delegate IBrokenRock RockRaised(TownSpot spot, float[] heights, int n, float step, float half);

    public static List<(Vector3[] at, int[] tris)> Met(TownSpot? spot) => spot is { } s && all.TryGetValue(s.key, out var rock) ? rock.met(s) : null;

    public static RockHanded Handed(TownSpot spot, IMadeGround ground) => all.TryGetValue(spot.key, out var rock) ? new RockHanded(ground, (heights, n, step, half) => rock.raised(spot, heights, n, step, half), rock.look) : null;
}
