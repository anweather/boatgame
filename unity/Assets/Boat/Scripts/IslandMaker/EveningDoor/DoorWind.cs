using System;
using UnityEngine;

// The wind about the Evening Door (#1625, D64), a plain sum of the open wind and the island's ground, no chance in it (D2). Behind the ring there is a lee, deeper the higher the wall upwind stands over the masts for its distance. Under the arch the wind along the way in is squeezed: it blows harder, never past the game's own most of a gust, and leaves the far end as a tongue that widens and dies out; the wind across the way in is stopped by the walls, so with the wind from north or south the gap is still and a ship carries her way or rows. Its sign is the game's own for a gust, dark ruffled water (Ruffled), seen from outside before a crew is in it, and the lee's is smooth water (Smooth). Metres in the island's frame; wind in any unit.
public sealed class DoorWind
{
    public const float Squeezed = 1.4f, AcrossLeft = 0.15f, LeeLeft = 0.25f, SailsStand = 10f, ShelterFrom = 0.08f, ShelterWhole = 0.35f, LooksUpwind = 900f, Look = 12f;
    public const float HalfWide = 46f, TongueLong = 240f, DrawnInLong = 60f, Spreads = 0.16f, Soft = 14f, AlongFrom = 0.15f, AlongWhole = 0.5f, RuffledFrom = 1.05f, SmoothUnder = 0.5f;

    readonly Func<Vector2, float> surface;

    public DoorWind(EveningDoorIsle isle) => surface = isle.Surface;

    public float Lee(Vector2 at, Vector2 wind)
    {
        if (wind.sqrMagnitude < 1e-8f) return 1f;
        var from = -wind.normalized;
        float most = 0f;
        for (float t = Look; t <= LooksUpwind; t += Look) most = Mathf.Max(most, (surface(at + from * t) - SailsStand) / t);
        return Mathf.Lerp(1f, LeeLeft, IslandShape.Edge(ShelterFrom, ShelterWhole, most));
    }

    public static float InTheTongue(Vector2 at, Vector2 wind)
    {
        float open = wind.magnitude;
        if (open < 1e-4f) return 0f;
        float past = wind.x > 0f ? at.x - EveningDoorIsle.GateBay : EveningDoorIsle.GateSea - at.x, before = wind.x > 0f ? EveningDoorIsle.GateSea - at.x : at.x - EveningDoorIsle.GateBay;
        float off = Mathf.Abs(at.y - EveningDoorIsle.SeawayNorth), wide = HalfWide + Spreads * Mathf.Max(0f, past), share = 1f - IslandShape.Edge(wide - Soft, wide + Soft, off);
        if (past <= 0f && before <= 0f) return share;
        share *= IslandShape.Edge(AlongFrom, AlongWhole, Mathf.Abs(wind.x) / open);
        return share * (past > 0f ? 1f - IslandShape.Edge(0f, TongueLong, past) : 1f - IslandShape.Edge(0f, DrawnInLong, before));
    }

    public Vector2 At(Vector2 at, Vector2 wind) => Vector2.Lerp(wind * Lee(at, wind), new Vector2(wind.x * Squeezed, wind.y * AcrossLeft), InTheTongue(at, wind));

    public float Share(Vector2 at, Vector2 wind) => wind.sqrMagnitude < 1e-8f ? 1f : At(at, wind).magnitude / wind.magnitude;

    public bool Ruffled(Vector2 at, Vector2 wind) => Share(at, wind) > RuffledFrom;

    public bool Smooth(Vector2 at, Vector2 wind) => Share(at, wind) < SmoothUnder;
}
