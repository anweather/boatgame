using System.Collections.Generic;
using UnityEngine;

// What grows in paving nobody keeps (#1769): places in the paving's own metres, each with a kind of growth, a size, a turn and how soon it is left out with distance (rank, nought the first to go, PavingWeeds), for a plant the game already draws there (whoever lays the paving says which of its island's plants is a tuft, a weed or a flower). In a hollow a stone has left stand weeds, two or three together where it is deep; in the joints at the sides and where three stones meet, tufts of grass; none on a stone, few where feet go. A lower upkeep adds to them and takes none away but where a stone they stood beside has gone too.
public readonly struct PavingGrowth
{
    public enum Kind { Tuft, Weed, Flower }

    public readonly Kind kind;
    public readonly Vector2 at;
    public readonly float size, turn, rank;
    public readonly bool inHollow;

    public PavingGrowth(Kind kind, Vector2 at, float size, float turn, bool inHollow, float rank)
    {
        this.kind = kind;
        this.at = at;
        this.size = size;
        this.turn = turn;
        this.inHollow = inHollow;
        this.rank = rank;
    }

    internal static IEnumerable<PavingGrowth> On(PavingLaid laid, int from, int to)
    {
        for (int k = from; k < to; k++)
        {
            if (laid.Lies(k).edge < -0.35f) continue;
            foreach (var g in laid[k].held ? InJoint(laid, k) : InHollow(laid, k)) yield return g;
        }
    }

    static float Few(PavingLaid laid) => Mathf.Min(1f, laid.paving.laying.wide / 0.31f);

    static IEnumerable<PavingGrowth> InHollow(PavingLaid laid, int k)
    {
        float wide = laid.paving.laying.wide, trodden = laid.Lies(k).Trodden, likes = Mathf.Clamp01((0.65f - laid.Lies(k).upkeep) / 0.65f) * Mathf.Lerp(0.95f, 0.22f, trodden) * Few(laid);
        for (int n = 0; n < 3; n++)
        {
            if (laid.Unit(k, 10 + n) >= likes * (n == 0 ? 1f : 0.45f)) continue;
            float way = laid.Unit(k, 14 + n) * 2f * Mathf.PI, off = wide * (n == 0 ? 0.16f : 0.3f) * laid.Unit(k, 18 + n), which = laid.Unit(k, 22 + n);
            var kind = which < 0.4f ? Kind.Tuft : which < 0.92f ? Kind.Weed : Kind.Flower;
            yield return new PavingGrowth(kind, laid.Middle(k) + new Vector2(Mathf.Cos(way), Mathf.Sin(way)) * off, Mathf.Lerp(0.45f, 1f, laid.Unit(k, 26 + n)) * Mathf.Lerp(1f, 0.6f, trodden), laid.Unit(k, 30 + n) * 360f, true, laid.Unit(k, 41 + n));
        }
    }

    static IEnumerable<PavingGrowth> InJoint(PavingLaid laid, int k)
    {
        float green = laid[k].green;
        if (green < 0.3f || laid.Unit(k, 34) >= (green - 0.2f) * 0.75f * Mathf.Lerp(1f, 0.15f, laid.Lies(k).Trodden) * Few(laid)) yield break;
        var (at, found) = Joint(laid, k, laid.Middle(k));
        if (found) yield return new PavingGrowth(laid.Unit(k, 36) < 0.8f ? Kind.Tuft : Kind.Weed, at, Mathf.Lerp(0.25f, 0.6f, laid.Unit(k, 37)), laid.Unit(k, 38) * 360f, false, laid.Unit(k, 44));
    }

    static (Vector2 at, bool found) Joint(PavingLaid laid, int k, Vector2 middle)
    {
        if (!laid.Neighbour(k, (int)(laid.Unit(k, 35) * 7.99f), out int other)) return (middle, false);
        var way = laid.Middle(other) - middle;
        float low = 0f, high = 1f;
        var own = laid.Drawn(middle).own;
        for (int n = 0; n < 12; n++)
        {
            float mid = (low + high) * 0.5f;
            if (laid.Drawn(middle + way * mid).own == own) low = mid;
            else high = mid;
        }
        return (middle + way * low, true);
    }
}
