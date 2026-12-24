using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static WayUpLooks;

// What stands along the stair up the mountain (PeakStair), as building kit recipe pieces in the metres of the square they are kept in (PeakStops.Reaches): the steps, the dry wall that holds the slope, the posts and their cord on the outer hand, more of them the higher one is; the two woods, tall trees that drip and over them old bent ones under moss, with ferns beside the way, none where a basket goes over; and, never two minutes apart, something to stop for (Sights). Everything is set by hand or by where it stands; no seed.
public static class PeakStairWorks
{
    public const float Riser = 0.18f, MossFrom = 900f, BareFrom = 1230f, CordFrom = 560f, Trunks = 7f, TallTree = 31f;

    public static readonly (string what, Action<Sight> draw)[] Sights =
    {
        ("the cup on its cord", Cup), ("a gap, and the ship at the quay", Bench), ("the fallen tree", Fallen), ("the shelf for a load", Shelf), ("a bench where a basket goes by", Bench),
        ("three stones, and one adds a fourth", Stones), ("the shelf for a load", Shelf), ("a bench over the harbour", Bench), ("three stones, and one adds a fourth", Stones), ("where the sticks are left", Sticks), ("the cup on its cord", Cup),
        ("the bell that is answered", Bell), ("the fallen tree under moss", Fallen), ("a bench where the drip begins", Bench), ("three stones, and one adds a fourth", Stones), ("the first net, taller than a mast", Net), ("the last bench under the cloud", Bench),
    };

    public sealed class Sight
    {
        public PeakStair.Spot spot;
        public Vector3 at, into;
        public KitRecipe r;
        public Grown g;
    }

    public static List<(KitRecipe recipe, Vector3 corner, float turn)> Pieces(PeakStop stop)
    {
        var all = new List<(KitRecipe, Vector3, float)>();
        var kept = new Dictionary<string, KitRecipe>();
        KitRecipe New(string name) => new(stop.key, name, BuildingRole.Street, true, 1f, 1f, 1);
        void Put(string name, Vector3 at, Action<KitRecipe, Grown, Vector3> draw)
        {
            var r = New(name);
            draw(r, new Grown(r) { at = -at }, at);
            for (int i = 0; i < r.near.Count; i++) r.near[i] = r.near[i].Moved(Quaternion.identity, -at, -1);
            all.Add((r, at, 0f));
        }
        void Again(string name, Vector3 at, float turn, Action<KitRecipe, Grown> draw)
        {
            if (!kept.TryGetValue(name, out var r))
            {
                kept[name] = r = New(name.Split('#')[0]);
                draw(r, new Grown(r));
            }
            all.Add((r, at, turn));
        }
        var spots = Mine(stop);
        for (int from = 0; from < spots.Length - 1; from += 12)
        {
            var some = spots.Skip(from).Take(13).ToArray();
            Put("steps", some[some.Length / 2].at, (r, _, _) => Steps(r, some));
            Put("the dry wall", some[some.Length / 2].at, (r, _, _) => Walled(stop, r, some));
            if (some.Any(Corded)) Put("the cord at the hip", some[some.Length / 2].at, (_, g, _) => Cord(stop, g, some));
        }
        var (_, leg, first, last) = PeakStair.Runs[stop.run];
        for (int i = 0; i < Sights.Length; i++)
        {
            var (niche, into, on, k) = PeakStair.Niches[i];
            if (on != leg || k < first || k > last || leg == PeakStair.Runs[Mathf.Max(0, stop.run - 1)].leg && stop.run > 0 && k <= PeakStair.Runs[stop.run - 1].to) continue;
            var draw = Sights[i].draw;
            Put(Sights[i].what, niche - new Vector3(stop.seat.corner.x, 0f, stop.seat.corner.y), (r, g, at) => draw(new Sight { spot = spots[k - first], at = at - into * 0.1f, into = into, r = r, g = g }));
        }
        Woods(stop, Again);
        return all;
    }

    public static PeakStair.Spot[] Mine(PeakStop stop)
    {
        var (_, leg, from, to) = PeakStair.Runs[stop.run];
        return PeakStair.Legs[leg].Skip(from).Take(to - from + 1).Select(s => new PeakStair.Spot(s.at - new Vector3(stop.seat.corner.x, 0f, stop.seat.corner.y), s.along, s.gone, s.half)).ToArray();
    }

    static void Walled(PeakStop stop, KitRecipe r, PeakStair.Spot[] some)
    {
        for (int i = 1; i < some.Length; i++)
        {
            var s = some[i];
            var into = -Outer(stop, s);
            Vector3 corner = new(stop.seat.corner.x, 0f, stop.seat.corner.y), foot = s.at + into * (s.half + 0.42f), behind = foot + corner + into * 0.8f;
            if (PeakStair.Niches.Any(n => (n.at - foot - corner).magnitude < PeakStair.NicheRound + 0.8f) || PeakStair.Off(foot.x + corner.x, foot.z + corner.z, out _) < PeakStair.Half + 0.2f) continue;
            float high = Mathf.Min(PeakSeats.Made(behind.x, behind.z) - s.at.y, 1.1f + 0.9f * U(Mathf.RoundToInt(s.gone / 5f), 1, 841));
            Courses(r, s, foot, into, high);
        }
    }

    static void Courses(KitRecipe r, PeakStair.Spot s, Vector3 foot, Vector3 into, float high)
    {
        const float each = 0.34f;
        for (int row = 0; row * each < high - 0.2f; row++)
        {
            int k = Mathf.RoundToInt(s.gone * 3f) * 13 + row;
            if (row > 2 && U(k, 1, 842) < 0.25f) continue;
            float wide = 0.98f + 0.3f * U(k, 2, 842);
            var at = foot + into * (0.05f * row + 0.1f * U(k, 3, 842)) + s.along * (0.4f * (U(k, 4, 842) - 0.5f) + 0.5f * (row % 2)) + Vector3.up * (each * (row + 0.5f) - 0.06f);
            Block(r, U(k, 5, 842) switch { < 0.4f => StepDark, < 0.75f => WayUpLooks.Step, < 0.88f => StepPale, _ => s.at.y is > 60f and < BareFrom ? Moss : PeakParts.Rubble }, at, new Vector3(0.6f, each - 0.02f, wide), Quaternion.LookRotation(s.along, Vector3.up) * Quaternion.Euler(2f * (U(k, 6, 842) - 0.5f), 7f * (U(k, 7, 842) - 0.5f), 3f * (U(k, 8, 842) - 0.5f)));
        }
    }

    static Vector3 Outer(PeakStop stop, in PeakStair.Spot s) => -PeakStair.Uphill(new PeakStair.Spot(s.at + new Vector3(stop.seat.corner.x, 0f, stop.seat.corner.y), s.along, s.gone, s.half));

    static bool Corded(PeakStair.Spot s) => s.half > PeakStair.Half || s.at.y > CordFrom && Mathf.FloorToInt(s.gone / 60f) % 2 == 0 || s.at.y > BareFrom;

    static string Stone(float high, float luck) => luck switch { < 0.5f => WayUpLooks.Step, < 0.8f => StepDark, _ => high > MossFrom && luck > 0.93f ? Moss : StepPale };

    static void Steps(KitRecipe r, PeakStair.Spot[] some)
    {
        for (int i = 1; i < some.Length; i++)
        {
            PeakStair.Spot a = some[i - 1], b = some[i];
            float flat = Mathf.Max(0.05f, b.gone - a.gone), rise = b.at.y - a.at.y;
            var turn = Quaternion.LookRotation(a.along, Vector3.up);
            if (rise < 0.04f)
            {
                int k = Mathf.RoundToInt(a.gone * 7f);
                Block(r, Stone(a.at.y, U(k, 1, 801)), (a.at + b.at) * 0.5f - Vector3.up * 0.17f, new Vector3(a.half * 2f + 0.1f, 0.34f, flat * 1.08f), turn);
                continue;
            }
            for (int n = Mathf.CeilToInt(a.at.y / Riser); n * Riser < b.at.y; n++)
            {
                float t = (n * Riser - a.at.y) / rise, tread = flat * Riser / rise, wide = PeakStair.Half * 2f - 0.3f + 0.6f * U(n, 2, 802);
                var at = Vector3.Lerp(a.at, b.at, t) + a.along * (tread * 0.5f) + a.Side * (0.22f * (U(n, 3, 803) - 0.5f));
                at.y = n * Riser - 0.2f - 0.02f * U(n, 4, 804);
                Block(r, Stone(a.at.y, U(n, 5, 805)), at, new Vector3(wide, 0.4f, tread * 1.24f), turn * Quaternion.Euler(3f * (U(n, 6, 806) - 0.5f), 11f * (U(n, 7, 807) - 0.5f), 3f * (U(n, 8, 808) - 0.5f)));
            }
        }
    }

    static bool OnTheWay(PeakStop stop, Vector3 p) => PeakStair.Off(p.x + stop.seat.corner.x, p.z + stop.seat.corner.y, out _) < PeakStair.Half + 0.05f;

    static void Cord(PeakStop stop, Grown g, PeakStair.Spot[] some)
    {
        for (int i = 3; i < some.Length; i += 3)
        {
            PeakStair.Spot a = some[i - 3], b = some[i];
            if (!Corded(a) || !Corded(b)) continue;
            Vector3 outA = Outer(stop, a), outB = Outer(stop, b), p = a.at + outA * (a.half + 0.12f), q = b.at + outB * (b.half + 0.12f);
            if (Vector3.Dot(outA, outB) < 0.3f) continue;
            if (Enumerable.Range(0, 9).Any(k => OnTheWay(stop, Vector3.Lerp(p, q, k / 8f)))) continue;
            PeakParts.Pole(g, p - Vector3.up * 0.5f, p + Vector3.up * 1.06f, 0.05f, a.at.y > MossFrom ? Moss : PeakParts.Timber);
            PeakParts.Pole(g, q - Vector3.up * 0.5f, q + Vector3.up * 1.06f, 0.05f, b.at.y > MossFrom ? Moss : PeakParts.Timber);
            if ((p - q).magnitude < 5f) PeakParts.Line(g, p + Vector3.up * 0.98f, q + Vector3.up * 0.98f, 0.07f, 0.024f);
        }
    }

    static void Woods(PeakStop stop, WayUpAgain again)
    {
        const float each = 4.4f;
        var ground = new PeakStopGround(stop);
        int n = Mathf.FloorToInt((stop.seat.size - 26f) / each);
        for (int j = 0; j < n; j++)
            for (int i = 0; i < n; i++)
            {
                float x = 13f + each * (i + 0.5f + 0.7f * (U(i, j + stop.run * 41, 821) - 0.5f)), z = 13f + each * (j + 0.5f + 0.7f * (U(i, j + stop.run * 41, 822) - 0.5f));
                Grows(stop, ground, again, x, z, i, j);
            }
    }

    static void Grows(PeakStop stop, PeakStopGround ground, WayUpAgain again, float x, float z, int i, int j)
    {
        float wx = x + stop.seat.corner.x, wz = z + stop.seat.corner.y, off = PeakStair.Off(wx, wz, out float way), luck = U(i, j + stop.run * 41, 823);
        if (PeakStair.RunAt(wx, wz) != stop.run || off < 1.75f || off > 34f || PeakStair.Niches.Any(n => new Vector2(n.at.x - wx, n.at.z - wz).magnitude < PeakStair.NicheRound + 0.5f)) return;
        float y = ground.Height(x, z), slope = Mathf.Max(Mathf.Abs(ground.Height(x + 1f, z) - ground.Height(x - 1f, z)), Mathf.Abs(ground.Height(x, z + 1f) - ground.Height(x, z - 1f))) * 0.5f;
        if (y < 14f || y > BareFrom || PeakSeats.All.Any(s => s.Within(wx, wz) > 0f && s.shelves.Any(l => l.Off(wx, wz) < 4f))) return;
        bool moss = y > MossFrom;
        float turn = 360f * U(i, j, 824);
        if (off > 2.9f && slope < 3.4f && luck < (moss ? 0.36f : 0.38f) && ClearOfBaskets(wx, wz, y, moss ? 12f : TallTree))
        {
            int kind = (i * 7 + j * 3) % (moss ? 5 : 4);
            if (moss) again($"an old mossy tree#{kind}", new Vector3(x, y - 0.3f, z), turn, (r, g) => WayUpTrees.Bent(r, g, kind));
            else again($"a tall tree#{kind}", new Vector3(x, y - 0.4f, z), turn, (r, g) => WayUpTrees.Tall(r, g, kind));
        }
        else if (off < 11f && slope < 4f && luck > 0.45f)
        {
            int kind = (i + j * 5) % 5;
            again($"ferns#{kind}", new Vector3(x, y, z), turn, (r, g) => WayUpTrees.Fronds(r, g, kind));
        }
    }

    public static bool ClearOfBaskets(float x, float z, float high, float tall)
    {
        foreach (var p in PeakPitch.All)
            foreach (var (a, b) in new[] { (p.foot, p.head), (p.barrelFoot, p.barrelHead) })
            {
                var way = new Vector2(b.x - a.x, b.z - a.z);
                var from = new Vector2(x - a.x, z - a.z);
                float t = Mathf.Clamp01(Vector2.Dot(from, way) / way.sqrMagnitude);
                if ((from - way * t).magnitude < Trunks && Mathf.Lerp(a.y, b.y, t) - PeakMountain.Sea < high + tall + 2f) return false;
            }
        return true;
    }

    static Quaternion Along(Sight s) => Quaternion.LookRotation(s.spot.along, Vector3.up);

    static void Cup(Sight s)
    {
        var turn = Along(s);
        Block(s.r, WayUpLooks.Step, s.at + Vector3.up * 0.2f, new Vector3(0.75f, 0.6f, 1.3f), turn);
        foreach (float side in new[] { -0.34f, 0.34f }) Block(s.r, StepDark, s.at + Vector3.up * 0.5f + s.into * side, new Vector3(0.12f, 0.16f, 1.3f), turn);
        foreach (float end in new[] { -0.6f, 0.6f }) Block(s.r, StepDark, s.at + Vector3.up * 0.5f + s.spot.along * end, new Vector3(0.74f, 0.16f, 0.12f), turn);
        Block(s.r, CityLooks.FreshWater, s.at + Vector3.up * 0.53f, new Vector3(0.58f, 0.04f, 1.1f), turn);
        PeakParts.Pole(s.g, s.at + s.into * 1.6f + Vector3.up * 1.6f, s.at + s.into * 0.1f + Vector3.up * 1.12f, 0.055f, PeakParts.Cane);
        var post = s.at + s.spot.along * 0.8f;
        PeakParts.Pole(s.g, post - Vector3.up * 0.3f, post + Vector3.up * 1.7f, 0.05f, PeakParts.Timber);
        var hangs = s.at + s.spot.along * 0.6f - s.into * 0.14f;
        PeakParts.Line(s.g, post + Vector3.up * 1.6f, hangs + Vector3.up * 0.98f, 0.05f, 0.012f);
        s.g.Tube(new[] { hangs + Vector3.up * 0.86f, hangs + Vector3.up * 0.98f }, _ => 0.055f, 8, (_, _) => PeakParts.Pale);
    }

    static void Bench(Sight s)
    {
        var turn = Along(s);
        Block(s.r, StepPale, s.at + Vector3.up * 0.42f, new Vector3(0.55f, 0.14f, 2.4f), turn);
        foreach (float end in new[] { -0.85f, 0.85f }) Block(s.r, StepDark, s.at + s.spot.along * end + Vector3.up * 0.14f, new Vector3(0.45f, 0.46f, 0.34f), turn);
    }

    static void Shelf(Sight s)
    {
        var turn = Along(s);
        Block(s.r, WayUpLooks.Step, s.at + Vector3.up * 1.02f, new Vector3(0.7f, 0.16f, 1.5f), turn);
        foreach (float end in new[] { -0.55f, 0.55f }) Block(s.r, StepDark, s.at + s.spot.along * end + Vector3.up * 0.4f, new Vector3(0.5f, 1.2f, 0.26f), turn);
        PeakParts.Basket(s.g, s.at + s.spot.along * 0.3f + Vector3.up * 1.1f, 0.56f, 5, PeakParts.Cloth);
    }

    static void Stones(Sight s)
    {
        float up = -0.1f, round = 0.36f;
        for (int k = 0; k < 4; k++)
        {
            float thick = 0.2f - 0.025f * k;
            Block(s.r, Stone(s.at.y, U(k, 1, 831)), s.at + new Vector3(0.06f * (U(k, 2, 831) - 0.5f), up + thick * 0.5f, 0.06f * (U(k, 3, 831) - 0.5f)), new Vector3(round * 2f, thick, round * 1.7f), Quaternion.Euler(0f, 70f * k, 0f));
            up += thick * 0.97f;
            round *= 0.74f;
        }
        for (int k = 0; k < 5; k++) Block(s.r, Stone(s.at.y, U(k, 4, 831)), s.at + s.spot.along * (0.7f + 0.22f * k) + s.into * (0.2f * U(k, 5, 831)) + Vector3.up * 0.02f, new Vector3(0.2f, 0.12f, 0.16f), Quaternion.Euler(0f, 50f * k, 0f));
    }

    static void Sticks(Sight s)
    {
        foreach (float end in new[] { -1f, 1f }) PeakParts.Pole(s.g, s.at + s.spot.along * end - Vector3.up * 0.5f, s.at + s.spot.along * end + Vector3.up * 1.05f, 0.07f, Moss);
        PeakParts.Pole(s.g, s.at - s.spot.along * 1.15f + Vector3.up * 0.98f, s.at + s.spot.along * 1.15f + Vector3.up * 0.98f, 0.05f, OldBark);
        for (int k = 0; k < 13; k++)
        {
            float on = -0.95f + 0.155f * k + 0.06f * U(k, 1, 571);
            var foot = s.at + s.spot.along * (on + 0.16f * (U(k, 3, 573) - 0.5f)) - s.into * (0.46f + 0.1f * U(k, 4, 574)) - Vector3.up * 0.03f;
            var head = foot + (s.at + s.spot.along * on - s.into * 0.05f + Vector3.up * 1.02f - foot).normalized * (1.35f + 0.5f * U(k, 2, 572));
            PeakParts.Pole(s.g, foot, head, 0.02f + 0.008f * U(k, 5, 575), k % 4 == 0 ? PeakParts.Cane : k % 4 == 1 ? PeakParts.Pale : OldBark);
        }
    }

    static void Bell(Sight s)
    {
        foreach (float end in new[] { -0.5f, 0.5f }) PeakParts.Pole(s.g, s.at + s.spot.along * end - Vector3.up * 0.5f, s.at + s.spot.along * end + Vector3.up * 2.1f, 0.07f, Moss);
        PeakParts.Pole(s.g, s.at - s.spot.along * 0.75f + Vector3.up * 2.05f, s.at + s.spot.along * 0.75f + Vector3.up * 2.05f, 0.06f, PeakParts.Timber);
        s.g.Tube(new[] { s.at + Vector3.up * 1.86f, s.at + Vector3.up * 1.7f, s.at + Vector3.up * 1.42f }, t => 0.05f + 0.13f * t, 10, (_, _) => Iron);
        PeakParts.Line(s.g, s.at + Vector3.up * 2.02f, s.at + Vector3.up * 1.84f, 0f, 0.02f);
        PeakParts.Line(s.g, s.at + Vector3.up * 1.44f, s.at + Vector3.up * 1.05f, 0f, 0.012f);
    }

    static void Fallen(Sight s)
    {
        Vector3 root = s.at + s.into * 7f + Vector3.up * 6.4f, crown = s.at - s.into * 15f - Vector3.up * 3f, middle = s.at - s.into * 1.9f + Vector3.up * 2.95f;
        s.g.Tube(new[] { root, Vector3.Lerp(root, middle, 0.5f) + Vector3.up * 0.15f, middle, Vector3.Lerp(middle, crown, 0.5f), crown }, t => 0.66f - 0.3f * t, 11, (i, _) => i < 7 ? Moss : OldBark, (a, t) => 1f + 0.08f * Mathf.Sin(a * 4f + 9f * t));
        for (int k = 0; k < 11; k++)
        {
            float a = 2f * Mathf.PI * k / 11f;
            Vector3 way = s.spot.along * Mathf.Cos(a) + Vector3.up * Mathf.Sin(a);
            s.g.Tube(new[] { root + way * 0.4f, root + way * 1.4f + s.into * 0.3f, root + way * (1.9f + 0.7f * U(k, 1, 561)) + s.into * (0.2f + 0.8f * U(k, 2, 562)) }, t => 0.16f * (1.05f - 0.85f * t), 5, (_, _) => k % 3 == 0 ? Moss : OldBark, null, false);
        }
    }

    static void Net(Sight s)
    {
        Vector3 a = s.at + s.into * 0.6f - s.spot.along * 5f, b = s.at + s.into * 0.6f + s.spot.along * 5f;
        foreach (var p in new[] { a, b }) PeakParts.Pole(s.g, p - Vector3.up * 3f, p + Vector3.up * 11f, 0.12f, PeakParts.Timber, 7);
        for (int k = 0; k <= 9; k++) PeakParts.Line(s.g, a + Vector3.up * (1.6f + k), b + Vector3.up * (1.6f + k), 0.2f, 0.012f);
        for (int k = 1; k < 12; k++) PeakParts.Line(s.g, Vector3.Lerp(a, b, k / 12f) + Vector3.up * 10.4f, Vector3.Lerp(a, b, k / 12f) + Vector3.up * 1.4f, 0f, 0.01f, 1);
    }
}
