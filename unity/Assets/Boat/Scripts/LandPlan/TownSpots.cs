using System.Collections.Generic;
using UnityEngine;

// Where on the sea each place of the list has its isle (-town), as data: the isle's middle, the half of the square the place was drawn on and how far past it the land falls away to the sea bed, and which height of the place's own is the sea's (a place high in its mountains stands on one that comes out of the water below it). They lie in rows west of the town in the caps, a short sail apart, clear of every other fixed island, but for the city above the clouds, which lies as far north as the ice allows, so that its noon stands low enough to reach under the rock it hangs from; a place that is another at a different moment (a tide, a swell) shares its isle. The home village has none: it stands on the home island.
public readonly struct TownSpot
{
    public const float Clear = 250f, StepLeast = 1.2f, Most = 560f, RoundShare = 0.62f;

    public readonly string key;
    public readonly Vector2 centre;
    public readonly float size, rim, sea;

    public TownSpot(string key, Vector2 centre, float size, float rim, float sea)
    {
        this.key = key;
        this.centre = centre;
        this.size = size;
        this.rim = rim;
        this.sea = sea;
    }

    public bool OverTheCloud => sea < -1500f;

    public float Half => size * 0.5f + rim;

    public float Step => Mathf.Max(StepLeast, Half * 2f / Most);

    public Vector3 CornerAt(float seaAt) => new(centre.x - size * 0.5f, -seaAt, centre.y - size * 0.5f);

    public bool Crowded(IslandPlan p) => (p.centre - centre).magnitude - p.half - Half < Clear;
}

public static class TownSpots
{
    const float West = -5800f, South = -3500f, Apart = 2200f;

    static Vector2 At(int row, int along) => new(West - Apart * along, South + Apart * row);

    static readonly Vector2 PeakAt = new(-19000f, 33000f);

    public static readonly TownSpot[] All =
    {
        new("cap-landing", IslandPlan.CapsIsleCentre, 600f, 80f, 0f),
        new("fjord-town", At(0, 0), 900f, 320f, 0f),
        new("stilt-quarter", At(0, 1), 480f, 80f, 0f),
        new("hulk-landing", At(0, 2), 600f, 80f, 0f),
        new("giant-landing", At(1, 0), 600f, 80f, 0f),
        new("rookery-landing", At(1, 1), 600f, 120f, 0f),
        new("fjord-village", At(1, 2), 800f, 320f, 0f),
        new("coastal-village", At(2, 0), 400f, 80f, 0f),
        new("field-village", At(2, 1), 400f, 80f, 1f),
        new("forest-village", At(2, 2), 400f, 80f, 1f),
        new("valley-quarter", At(-1, 0), 400f, 100f, 1f),
        new("tundra-village", At(-1, 1), 400f, 80f, 0f),
        new("mountain-village", At(-1, 2), 640f, 260f, 48f),
        new("cone-landing", At(0, 3), 900f, 120f, 0f),
        new("chalk-quarter", At(1, 3), 640f, 120f, 0f),
        new("salt-quarter", At(2, 3), 480f, 80f, 0f),
        new("bone-landing", At(-1, 3), 460f, 80f, 0f),
        new("peak-hanging", PeakAt, 220f, 2790f, -2225f),
    };

    public static readonly (string on, string key, Vector3 off)[] Upon = { ("peak-hanging", "peak-crown", new(-125f, 100f, -52f)) };

    public static Vector3 OffOf(string key) => System.Array.Find(Upon, u => u.key == key).off;

    public static TownSpot? Of(string key)
    {
        TownSpot? best = null;
        foreach (var s in All)
            if (key.StartsWith(s.key) && (best == null || s.key.Length > best.Value.key.Length)) best = s;
        return best;
    }
}
