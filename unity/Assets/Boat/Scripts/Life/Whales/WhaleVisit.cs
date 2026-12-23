using System.Collections.Generic;
using UnityEngine;

// A whale turning aside to a boat (#1502): at the beginning of a round the machine that keeps the world asks whether the road will bring her within TurnsAside of where the boat will be a round later, on open water; then through that round she swims across to it, breathes twice on the way, comes up beside it, rolls to look, goes under it and lifts her tail beyond, and through the round after goes back to her road. The boat's place comes only from the sightings (a place, a way, a moment), taken every few seconds, sent to all and never changed, each eased in over a while: whoever has the same sightings has the same whale. Struck, she sounds at once and stays down and away.
public readonly struct WhaleSighting
{
    public readonly double world;
    public readonly Vector2 at, going;

    public WhaleSighting(double world, Vector2 at, Vector2 going)
    {
        this.world = world;
        this.at = at;
        this.going = going;
    }
}

public sealed class WhaleVisit
{
    public const float TurnsAside = 650f, OpenWater = 350f, Eases = 7f, Every = 5f, MostSpeed = 6f, Beside = 5.3f, UnderAt = 80f, LooksFrom = 62f, LooksTo = 74f, LooksUnder = 1.08f, PassesUnder = 3.4f, LastSighting = UnderAt - 3f, LeavesFrom = 106f, LeavesOver = 220f, ComesOver = WhaleRound.Seconds + 28f;

    static readonly float[] times = { 0f, 33f, 52f, 60f, 70f, 74f, UnderAt, 87f, 100f, 125f };
    static readonly float[] ahead = { -75f, -46f, -21f, -12f, -4.5f, -1.9f, 1.5f, 13f, 28f, 62f };
    static readonly float[] aside = { 70f, 34f, 12f, Beside + 1.4f, Beside, 4.3f, 0f, -9f, -14f, -18f };

    public readonly long group;
    public readonly double begins, meets;
    public readonly Vector2 way;
    public readonly float side, draught, deeper;
    readonly List<WhaleSighting> sightings = new();

    public WhaleVisit(long group, double begins, Vector2 way, float side, float draught, WhaleSighting first)
    {
        this.group = group;
        this.begins = begins;
        this.way = way.normalized;
        this.side = side < 0f ? -1f : 1f;
        this.draught = draught;
        deeper = Mathf.Clamp(draught - 0.6f, 0f, 6f);
        meets = begins + WhaleRound.Seconds;
        sightings.Add(first);
    }

    public IReadOnlyList<WhaleSighting> Sightings => sightings;

    public double Ends => meets + LeavesFrom + LeavesOver;

    public void Seen(WhaleSighting s)
    {
        if (s.world > meets + LastSighting) return;
        int i = sightings.Count;
        while (i > 0 && sightings[i - 1].world > s.world) i--;
        if (i == 0 || sightings[i - 1].world < s.world) sightings.Insert(i, s);
    }

    public Vector2 BoatAt(double world)
    {
        var s = sightings[0];
        var at = s.at + s.going * (float)(world - s.world);
        for (int i = 1; i < sightings.Count; i++)
        {
            s = sightings[i];
            if (s.world >= world) break;
            at = Vector2.Lerp(at, s.at + s.going * (float)(world - s.world), Mathf.SmoothStep(0f, 1f, (float)(world - s.world) / Eases));
        }
        return at;
    }

    public float Share(double world)
    {
        if (world <= begins || world >= Ends) return 0f;
        double leaves = meets + LeavesFrom;
        return world < leaves ? Mathf.SmoothStep(0f, 1f, (float)((world - begins) / ComesOver)) : 1f - Mathf.SmoothStep(0f, 1f, (float)((world - leaves) / LeavesOver));
    }

    public Vector2 At(double world, Vector2 onRoad)
    {
        float share = Share(world);
        if (share <= 0f) return onRoad;
        float t = (float)(world - meets);
        var beside = BoatAt(world) + way * Through(ahead, t) + new Vector2(way.y, -way.x) * (side * Through(aside, t));
        beside.x = World.Near(beside.x, onRoad.x);
        return Vector2.Lerp(onRoad, beside, share);
    }

    static float Through(float[] rows, float t)
    {
        int last = times.Length - 1;
        if (t <= times[0]) return rows[0];
        if (t >= times[last]) return rows[last];
        int i = 0;
        while (t > times[i + 1]) i++;
        float Slope(int k) => k == 0 || k == last ? 0f : (rows[k + 1] - rows[k - 1]) / (times[k + 1] - times[k - 1]);
        float wide = times[i + 1] - times[i], u = (t - times[i]) / wide, u2 = u * u, u3 = u2 * u;
        return rows[i] * (2f * u3 - 3f * u2 + 1f) + Slope(i) * wide * (u3 - 2f * u2 + u) + rows[i + 1] * (3f * u2 - 2f * u3) + Slope(i + 1) * wide * (u3 - u2);
    }

    public float Looks(double world)
    {
        float t = (float)(world - meets);
        return side * Mathf.SmoothStep(0f, 1f, (t - LooksFrom) / 4f) * (1f - Mathf.SmoothStep(0f, 1f, (t - LooksTo + 4f) / 4f));
    }

    public float Held(double world)
    {
        float t = (float)(world - meets);
        return Mathf.SmoothStep(0f, 1f, (t - LooksFrom) / 3.5f) * (1f - Mathf.SmoothStep(0f, 1f, (t - UnderAt - 1f) / 4f));
    }

    public float HeldAt(double world) => -Mathf.Lerp(LooksUnder, PassesUnder, Mathf.SmoothStep(0f, 1f, ((float)(world - meets) - LooksTo + 6.5f) / 5.5f));

    public float Deeper(double world)
    {
        float off = Mathf.Abs((float)(world - meets) - UnderAt);
        return deeper * (1f - Mathf.SmoothStep(0f, 1f, (off - 4f) / 6f));
    }

    public static WhaleVisit Would(WhaleGroup g, double world, Vector2 boat, Vector2 going, float draught, float openWithin)
    {
        double round = g.RoundOf(world, out float into);
        if (into > Every * 1.5f || going.magnitude > MostSpeed || openWithin < OpenWater) return null;
        double begins = g.Begins(round), under = begins + WhaleRound.Seconds + UnderAt;
        var there = g.LeaderAt(under);
        var off = World.Offset(there, boat + going * (float)(under - world));
        if (off.magnitude > TurnsAside) return null;
        var road = World.Offset(there, g.LeaderAt(under + 5.0));
        var way = going.magnitude > 0.5f ? going : road;
        if (Vector2.Dot(way, road) < 0f && going.magnitude <= 0.5f) way = -way;
        float side = Vector2.Dot(-off, new Vector2(way.y, -way.x));
        return new WhaleVisit(g.Key, begins, way, side, draught, new WhaleSighting(world, boat, going));
    }
}
