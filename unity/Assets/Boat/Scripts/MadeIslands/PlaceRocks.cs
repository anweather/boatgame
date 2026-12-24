using System;
using System.Collections.Generic;
using UnityEngine;

// The rock a place of the list brings with it, by the place's key (-town): what a body meets of it where people walk, for the town's file (Met), and the whole of it for the raising of its isle (Handed). How high its mountain stands, for the clouds, where it stands over them (Mountain). A place with none stands on its isle's own ground.
public static class PlaceRocks
{
    static readonly Dictionary<string, (Func<TownSpot, List<(Vector3[] at, int[] tris)>> met, RockRaised raised, CliffLook look)> all = new()
    {
        [PeakHanging.Key] = (PeakCliffs.Met, (spot, heights, n, step, half) => new PeakCliffs(spot, heights, n, step, half), CliffLook.Peak),
    };

    static readonly Dictionary<string, PlaceMountain> mountains = new()
    {
        [PeakHanging.Key] = new PlaceMountain(PeakMountain.Axis, PeakMountain.SeenFor, PeakMountain.OverTheSea),
    };

    public static PlaceMountain Mountain(TownSpot spot) => mountains.TryGetValue(spot.key, out var mountain) ? mountain : null;

    delegate IBrokenRock RockRaised(TownSpot spot, float[] heights, int n, float step, float half);

    static readonly Dictionary<string, Func<TownSpot, List<(Vector3[] at, int[] tris)>>> upon = new() { [PeakCrown.Key] = PeakCliffs.MetOnTheCrown };

    public static List<(Vector3[] at, int[] tris)> MetAt(string key) => upon.TryGetValue(key, out var met) ? met(TownSpots.Of(Array.Find(TownSpots.Upon, u => u.key == key).on).Value) : Met(TownSpots.Of(key));

    public static List<(Vector3[] at, int[] tris)> Met(TownSpot? spot) => spot is { } s && all.TryGetValue(s.key, out var rock) ? rock.met(s) : null;

    public static RockHanded Handed(TownSpot spot, IMadeGround ground) => all.TryGetValue(spot.key, out var rock) ? new RockHanded(ground, (heights, n, step, half) => rock.raised(spot, heights, n, step, half), rock.look) : null;
}

public sealed class PlaceMountain
{
    public readonly Vector2 off;
    public readonly float reach;
    public readonly Func<Vector2, float> high;

    public PlaceMountain(Vector2 off, float reach, Func<Vector2, float> high)
    {
        this.off = off;
        this.reach = reach;
        this.high = high;
    }
}
