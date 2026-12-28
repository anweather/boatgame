using System.Collections.Generic;
using UnityEngine;

// The decks of a city that floats (#1790, brief 503; CityFloors says which): its market, all round the market's own hulls, and each crossing of its planks over water, laid in rows of rafts, hatch covers and old hulls of unlike sizes side by side (HulkDecks), each a hand's breadth higher or lower than the next, water between them and rope and fenders in the gaps; its rim ragged. No earth. Nothing here moves: the planks beside do not either.
public static class CityDecks
{
    public const float Gap = 0.42f, Uneven = 0.07f, Clear = 0.35f, Look = 0.4f, HeadHigh = 1.9f, Under = 0.5f, DeepLeast = 2.6f, DeepMost = 4.4f, WideLeast = 3.6f, WideMost = 7.5f, Beyond = 4f, CrossingShare = 0.8f, CrossingMost = 7f, Least = 1.6f, WetUnder = 0.3f, LashedEvery = 2.6f, Solid = 0.3f;
    const int Salt = 5040;

    public sealed class Laid
    {
        public int decks, lashings, crossings;
        public float area, high;

        public string Said() => string.Format(System.Globalization.CultureInfo.InvariantCulture, "decks: {0} over {1:0} m2, {2} crossings, {3} lashings", decks, area, crossings, lashings);
    }

    public static bool Afloat(CityPlan plan) => CityFloors.Earthen(plan) && CityThemes.KitOf(plan.theme).floors.low == CityFloor.Decks;

    public static float High(CityPlan plan)
    {
        foreach (var a in plan.areas)
            if (a.kind == "market" && a.top > 0f) return a.top;
        return CityPlans.Freeboard;
    }

    public static Laid Lay(CityPlan plan, CityBlocks blocks, CityUnderfoot underfoot, System.Func<Vector2, float> ground, float sea)
    {
        var laid = new Laid();
        if (!Afloat(plan)) return laid;
        var kit = CityThemes.KitOf(plan.theme);
        laid.high = High(plan);
        if (ground(plan.market) < sea - WetUnder)
            Rows(laid, kit, blocks, underfoot, ground, sea, plan.market, blocks.marketFront, plan.marketRadius + Beyond, Taken(blocks, plan.market, blocks.marketFront, laid.high));
        foreach (var a in plan.areas)
        {
            if (!CityJoins.IsJoint(a) || a.radius < Least || ground(a.at) > sea - WetUnder || (a.at - plan.market).magnitude < plan.marketRadius + Beyond) continue;
            float round = Mathf.Min(CrossingMost, a.radius * CrossingShare);
            if (blocks.made.Exists(m => CityBlocks.Distance(m, a.at) < round * 0.5f)) continue;
            laid.crossings++;
            Rows(laid, kit, blocks, underfoot, ground, sea, a.at, a.front, round, new List<(Vector2 lo, Vector2 hi)>());
        }
        return laid;
    }

    static void Rows(Laid laid, KitCity kit, CityBlocks blocks, CityUnderfoot underfoot, System.Func<Vector2, float> ground, float sea, Vector2 middle, Vector2 front, float round, List<(Vector2 lo, Vector2 hi)> taken)
    {
        front = front.sqrMagnitude > 1e-6f ? front.normalized : Vector2.up;
        var side = new Vector2(front.y, -front.x);
        int seed = Mathf.FloorToInt(Seeded.Unit(Salt, Mathf.RoundToInt(middle.x * 4f), Mathf.RoundToInt(middle.y * 4f)) * 1e6f), n = 0;
        float U(int k) => Seeded.Unit(seed, k, Salt);
        for (float v = -round; v < round - 1f; n++)
        {
            float deep = Mathf.Min(Mathf.Lerp(DeepLeast, DeepMost, U(n * 31)), round - v), at = v + deep * 0.5f, chord = Mathf.Sqrt(Mathf.Max(0f, round * round - at * at)) + 1.4f * (U(n * 31 + 1) - 0.5f);
            v += deep + Gap;
            if (deep < Least || chord < Least * 0.5f) continue;
            int own = seed + n * 97, row = n;
            foreach (var (left, right) in Free(-chord, chord, at - deep * 0.5f, at + deep * 0.5f, taken))
                foreach (var (u, wide) in Parted(left, right, k => U(row * 31 + 2 + k * 5))) Cell(laid, kit, blocks, underfoot, ground, sea, middle + side * (u + wide * 0.5f) + front * at, front, wide, deep, own + Mathf.RoundToInt(u * 7f));
        }
    }

    static IEnumerable<(float at, float wide)> Parted(float left, float right, System.Func<int, float> chance)
    {
        int k = 0;
        for (float u = left; u < right - Least * 0.5f; k++)
        {
            float wide = Mathf.Lerp(WideLeast, WideMost, chance(k));
            if (right - u - wide < WideLeast * 0.6f) wide = right - u;
            yield return (u, wide);
            u += wide + Gap;
        }
    }

    static List<(float from, float to)> Free(float from, float to, float low, float high, List<(Vector2 lo, Vector2 hi)> taken)
    {
        var runs = new List<(float, float)>();
        float begun = float.NaN;
        for (float u = from; u <= to; u += Look)
        {
            bool shut = taken.Exists(t => u > t.lo.x && u < t.hi.x && high > t.lo.y && low < t.hi.y);
            if (!shut && float.IsNaN(begun)) begun = u;
            if (!shut && u + Look <= to || float.IsNaN(begun)) continue;
            if (u - begun > Least) runs.Add((begun, u));
            begun = float.NaN;
        }
        return runs;
    }

    static List<(Vector2 lo, Vector2 hi)> Taken(CityBlocks blocks, Vector2 middle, Vector2 front, float high)
    {
        var taken = new List<(Vector2, Vector2)>();
        var side = new Vector2(front.y, -front.x);
        var r = blocks.marketRecipe;
        if (r == null) return taken;
        foreach (var s in r.near)
        {
            s.Bounds(out var lo, out var hi);
            if (lo.y + blocks.marketCorner.y > high + HeadHigh || hi.y + blocks.marketCorner.y < high - Under) continue;
            Vector2 low = Vector2.one * float.MaxValue, most = Vector2.one * float.MinValue;
            for (int c = 0; c < 4; c++)
            {
                var p = KitOnGround.Placed(r, blocks.marketCorner, blocks.marketFront, false, (c & 1) == 0 ? lo.x : hi.x, (c & 2) == 0 ? lo.z : hi.z) - middle;
                var q = new Vector2(Vector2.Dot(p, side), Vector2.Dot(p, front));
                low = Vector2.Min(low, q);
                most = Vector2.Max(most, q);
            }
            taken.Add((low - Vector2.one * Clear, most + Vector2.one * Clear));
        }
        return taken;
    }

    public static float Stands(CityPlan plan, CityUnderfoot underfoot, Vector2 p) => !underfoot.On(p, out float top) && Afloat(plan) && (p - plan.market).sqrMagnitude < 0.01f ? High(plan) : underfoot.At(p);

    public const float HullShare = 0.2f, SplitShare = 0.42f, HullLeast = 5.4f, SplitLeast = 4.8f, TurnMost = 7f, Wider = 0.32f;

    static void Cell(Laid laid, KitCity kit, CityBlocks blocks, CityUnderfoot underfoot, System.Func<Vector2, float> ground, float sea, Vector2 mid, Vector2 front, float wide, float deep, int seed)
    {
        float roll = Seeded.Unit(seed, 11, Salt), at = Seeded.Unit(seed, 12, Salt);
        var side = new Vector2(front.y, -front.x);
        if (wide > HullLeast && roll < HullShare)
        {
            One(laid, kit, blocks, underfoot, ground, sea, mid, front, wide, deep, seed, 3);
            return;
        }
        if (wide > SplitLeast && roll < HullShare + SplitShare)
        {
            float first = wide * Mathf.Lerp(0.36f, 0.64f, at), second = wide - first - Gap;
            One(laid, kit, blocks, underfoot, ground, sea, mid - side * ((wide - first) * 0.5f), side, deep, first, seed + 1, 0);
            One(laid, kit, blocks, underfoot, ground, sea, mid + side * ((wide - second) * 0.5f), Seeded.Unit(seed, 13, Salt) < 0.5f ? front : side, Seeded.Unit(seed, 13, Salt) < 0.5f ? second : deep, Seeded.Unit(seed, 13, Salt) < 0.5f ? deep : second, seed + 2, 1);
            return;
        }
        float turn = (at * 2f - 1f) * TurnMost * Mathf.Deg2Rad, sine = Mathf.Abs(Mathf.Sin(turn));
        var turned = new Vector2(front.x * Mathf.Cos(turn) - front.y * Mathf.Sin(turn), front.x * Mathf.Sin(turn) + front.y * Mathf.Cos(turn));
        One(laid, kit, blocks, underfoot, ground, sea, mid, turned, wide - sine * deep * 0.8f - Wider * Seeded.Unit(seed, 14, Salt), deep - sine * wide * 0.55f, seed, at < 0.7f ? 0 : 2);
    }

    static void One(Laid laid, KitCity kit, CityBlocks blocks, CityUnderfoot underfoot, System.Func<Vector2, float> ground, float sea, Vector2 mid, Vector2 front, float wide, float deep, int seed, int kind)
    {
        if (ground(mid) > sea - WetUnder) return;
        float y = laid.high + Uneven * (Seeded.Unit(seed, 1, Salt) * 2f - 1f);
        var side = new Vector2(front.y, -front.x);
        var corner = mid + side * (wide * 0.5f) + front * (deep * 0.5f);
        blocks.kits.Add(new CityBlocks.Laid(kit.deck(kind, wide, deep, y - sea, seed), new Vector3(corner.x, sea, corner.y), CityBlocks.Facing(front), false));
        var solid = new List<(Vector3, Vector3, Quaternion)>();
        foreach (var (from, to, half) in kit.walked(kind, wide, deep))
        {
            solid.Add((new Vector3((from + to) * 0.5f, y - sea - Solid * 0.5f, deep * 0.5f), new Vector3(to - from, Solid, half * 2f), Quaternion.identity));
            Vector2 a = mid + side * (wide * 0.5f - from), b = mid + side * (wide * 0.5f - to);
            underfoot.Add(a, b, half, y);
        }
        blocks.held[blocks.kits.Count - 1] = solid;
        laid.decks++;
        laid.area += wide * deep;
        if (kind == 3) return;
        int ropes = Mathf.Max(1, Mathf.RoundToInt(wide / LashedEvery));
        for (int k = 0; k < ropes; k++)
        {
            var rope = kit.lashing(Gap, y - sea, seed + k);
            var at = mid + side * (wide * (0.5f - (k + 0.5f) / ropes) + 0.6f) - front * (deep * 0.5f - 0.3f);
            blocks.kits.Add(new CityBlocks.Laid(rope, new Vector3(at.x, sea, at.y), CityBlocks.Facing(front), false));
            laid.lashings++;
        }
    }
}
