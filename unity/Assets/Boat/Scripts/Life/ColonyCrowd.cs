using UnityEngine;

// A colony grown to a crowd (K43): on an island whose birds are its whole point, for every bird that goes out to fish there are some that stay by the ledges all day, each sitting a while, then up for one turn over the crag and down to its own place again, so the air there is never still or silent, until the hush. By the clock and the bird's own numbers alone.
public sealed partial class Colony
{
    const float SitLeast = 14f, SitMost = 50f, TurnLeast = 16f, TurnMost = 42f, OverLeast = 6f, OverMost = 24f;

    public bool StaysHome(int bird) => crowd * loose > 1 && bird >= count / (crowd * loose);

    BirdAt AtHome(int bird, double clock, Vector3 spot)
    {
        float round = Mathf.Lerp(TurnLeast, TurnMost, U(bird, 20)), flies = 2f * Mathf.PI * round / (kind.speed * 0.8f), sits = Mathf.Lerp(SitLeast, SitMost, U(bird, 21));
        float into = (float)((clock + U(bird, 22) * (double)(flies + sits)) % (flies + sits));
        if (into < sits) return Sitting(spot, BirdDoing.AtNest);
        float p = (into - sits) / flies, way = U(bird, 23) * Mathf.PI * 2f, hand = U(bird, 24) < 0.5f ? 1f : -1f, turn = Mathf.SmoothStep(0f, 1f, p) * Mathf.PI * 2f * hand + way;
        var at = new Vector3(spot.x + (Mathf.Cos(turn) - Mathf.Cos(way)) * round, 0f, spot.z + (Mathf.Sin(turn) - Mathf.Sin(way)) * round);
        float ground = Mathf.Max(spot.y, island.Height(new Vector2(at.x, at.z)) + 2f), lift = Mathf.Sin(Mathf.PI * p);
        at.y = Mathf.Lerp(spot.y, ground + Mathf.Lerp(OverLeast, OverMost, U(bird, 25)), Mathf.Clamp01(1.6f * lift));
        return new BirdAt { at = at, doing = BirdDoing.Homing };
    }
}
