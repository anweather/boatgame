using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static WayUpLooks;

// What is laid along the way up to the city above the clouds (docs/design/studies/city-from-ground/quarters/the-way-up/), as building kit recipe pieces set in the place's own metres: the steps, the roots, the chain along the bare stair, one thing to stop for at each stage and the cairns. Everything is set by hand or by where it stands; no seed.
public static class WayUpWorks
{
    static readonly object one = new();

    public static List<(KitRecipe recipe, Vector3 corner, float turn)> Pieces()
    {
        lock (one)
        {
            var all = new List<(KitRecipe, Vector3, float)>();
            var kept = new Dictionary<string, KitRecipe>();
            void Put(string name, Vector3 at, Action<KitRecipe, Grown, Vector3> draw)
            {
                var r = New(name);
                draw(r, new Grown(r) { at = -at }, at);
                for (int i = 0; i < r.near.Count; i++) r.near[i] = r.near[i].Moved(Quaternion.identity, -at, -1);
                for (int i = 0; i < r.glows.Count; i++) r.glows[i] = r.glows[i].Moved(Quaternion.identity, -at, -1);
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
            WayUpHarbour.Lift(Put);
            Steps(Put);
            Roots(Put);
            Chain(Put);
            WayUpHarbour.Laid(Put, Again);
            WayUpTrees.Stood(Again);
            Stops(Put);
            Cairns(Again);
            WayUpTown.Hung(Put);
            return all;
        }
    }

    static KitRecipe New(string name) => new(WayUp.Key, name, BuildingRole.Street, true, 1f, 1f, 1);

    public static WaySpot SpotAt(float high) => WayUpLine.Spots.First(s => s.at.y >= high);

    static float High(WayStage stage) => stage is WayStage.Grey or WayStage.Out ? 0.2f : 0.18f;

    static float Reached(int to)
    {
        var spots = WayUpLine.Spots;
        int from = to;
        while (from > 0 && WayUpLine.Stepped(spots[from - 1])) from--;
        float laid = spots[from].at.y;
        for (int i = from; i < to; i++)
        {
            if (spots[i + 1].at.y - spots[i].at.y < Level) laid = spots[i + 1].at.y;
            while (laid < spots[i + 1].at.y) laid += High(spots[i].stage);
        }
        return laid;
    }

    const float Level = 0.02f;

    static void Steps(WayUpPut put)
    {
        var spots = WayUpLine.Spots;
        for (int i = 0; i < spots.Length - 1;)
        {
            if (!WayUpLine.Stepped(spots[i]))
            {
                i++;
                continue;
            }
            int to = i;
            while (to < spots.Length - 1 && to < i + 9 && WayUpLine.Stepped(spots[to])) to++;
            int from = i, till = to;
            put("steps", spots[(from + till) / 2].at, (r, _, _) => Laid(r, from, till));
            i = to;
        }
    }

    static string Stone(WayStage stage, float luck) => stage == WayStage.Out ? luck switch { < 0.5f => Dry, < 0.75f => DryDark, _ => DryPale } : luck switch { < 0.5f => Step, < 0.8f => StepDark, _ => StepPale };

    static void Laid(KitRecipe r, int from, int to)
    {
        float laidTo = Reached(from);
        for (int i = from; i < to; i++)
        {
            WaySpot a = WayUpLine.Spots[i], b = WayUpLine.Spots[i + 1];
            float rise = b.at.y - a.at.y, flat = new Vector2(b.at.x - a.at.x, b.at.z - a.at.z).magnitude, high = High(a.stage);
            if (rise < Level)
            {
                var flag = (a.at + b.at) * 0.5f;
                Block(r, Stone(a.stage, U(i, 1, 501)), flag - Vector3.up * 0.16f, new Vector3(WayUpLine.HalfOf(a.stage) * 2f + 0.1f, 0.32f, flat * 1.06f), Quaternion.LookRotation(a.along, Vector3.up));
                laidTo = b.at.y;
                continue;
            }
            while (laidTo < b.at.y)
            {
                Stair(r, a, b, laidTo, rise, flat);
                laidTo += high;
            }
        }
    }

    static void Stair(KitRecipe r, WaySpot a, WaySpot b, float laidTo, float rise, float flat)
    {
        float high = High(a.stage);
        float t = Mathf.Clamp01((laidTo - a.at.y) / rise), tread = flat * high / rise;
        int k = Mathf.RoundToInt(laidTo * 50f);
        float half = WayUpLine.HalfOf(a.stage), wide = half * 2f + (a.stage == WayStage.Harbour ? 0.1f : -0.35f) + (a.stage == WayStage.Harbour ? 0.15f : 0.75f) * U(k, 2, 502), worn = a.stage == WayStage.Harbour ? 0.03f : 0.075f;
        var at = Vector3.Lerp(a.at, b.at, t) + a.along * (tread * 0.5f);
        at.y = laidTo + high * 0.72f + worn * (U(k, 3, 503) - 0.5f);
        var turn = Quaternion.LookRotation(a.along, Vector3.up) * Quaternion.Euler(4f * (U(k, 4, 504) - 0.5f), (a.stage == WayStage.Harbour ? 4f : 13f) * (U(k, 5, 505) - 0.5f), 3.6f * (U(k, 6, 506) - 0.5f));
        string look = Stone(a.stage, U(k, 7, 507));
        if (a.stage != WayStage.Harbour && U(k, 8, 508) < (a.stage == WayStage.Stream ? 0.6f : 0.42f))
        {
            float cut = wide * (0.38f + 0.24f * U(k, 9, 509));
            Block(r, look, at + a.side * (wide * 0.5f - cut * 0.5f) - Vector3.up * 0.2f, new Vector3(cut - 0.02f, 0.4f, tread * 1.24f), turn);
            Block(r, Stone(a.stage, U(k, 10, 510)), at - a.side * (cut * 0.5f) - Vector3.up * 0.21f, new Vector3(wide - cut - 0.02f, 0.4f, tread * 1.2f), turn * Quaternion.Euler(0f, 7f * (U(k, 12, 512) - 0.5f), 3f * (U(k, 13, 513) - 0.5f)));
        }
        else Block(r, look, at - Vector3.up * 0.2f + a.side * (0.2f * (U(k, 11, 511) - 0.5f)), new Vector3(wide, 0.4f, tread * 1.22f), turn);
    }

    static void Roots(WayUpPut put)
    {
        var spots = WayUpLine.Spots;
        for (int i = 2; i < spots.Length - 8; i += 8)
        {
            if (spots[i].stage is not (WayStage.Wood or WayStage.Moss) || spots[i + 7].stage is not (WayStage.Wood or WayStage.Moss)) continue;
            int from = i;
            put("roots across the way", spots[i + 4].at, (r, g, _) =>
            {
                for (int k = from; k < from + 8; k++) Crossed(r, g, k);
            });
        }
    }

    static void Crossed(KitRecipe r, Grown g, int k)
    {
        var s = WayUpLine.Spots[k];
        float half = WayUpLine.HalfOf(s.stage), slant = 0.7f * (U(k, 1, 591) - 0.5f), thick = 0.075f + 0.05f * U(k, 2, 592);
        if (U(k, 3, 593) < 0.62f)
        {
            Vector3 a = s.at - s.side * (half + 0.75f) + s.along * slant, b = s.at + s.side * (half + 0.6f) - s.along * slant;
            g.Tube(new[] { a + Vector3.up * 0.14f, Vector3.Lerp(a, b, 0.3f) + Vector3.up * 0.045f + s.along * 0.1f, Vector3.Lerp(a, b, 0.65f) + Vector3.up * 0.02f - s.along * 0.09f, b - Vector3.up * 0.16f }, t => thick * (1.2f - 0.5f * t), 7, (x, _) => s.stage == WayStage.Moss && x % 3 == 0 ? Moss : OldBark, null, false);
        }
        else if (U(k, 4, 594) < 0.7f) Block(r, U(k, 5, 595) < 0.5f ? Step : StepDark, s.at + s.side * (1.1f * (U(k, 6, 596) - 0.5f)) - Vector3.up * 0.1f, new Vector3(0.55f + 0.4f * U(k, 7, 597), 0.26f, 0.42f + 0.25f * U(k, 8, 598)), Quaternion.Euler(4f, 360f * U(k, 9, 599), 3f));
    }

    static void Chain(WayUpPut put)
    {
        var spots = WayUpLine.Spots;
        for (int i = 0; i < spots.Length - 4; i += 4)
        {
            if (spots[i].stage != WayStage.Grey || spots[i + 4].stage != WayStage.Grey) continue;
            WaySpot a = spots[i], b = spots[i + 4];
            put("the chain", (a.at + b.at) * 0.5f, (r, g, _) =>
            {
                Vector3 Held(WaySpot s) => s.at - s.side * (WayUpLine.HalfOf(s.stage) + 0.08f) + Vector3.up * 1.02f;
                Vector3 from = Held(a), to = Held(b);
                g.Tube(new[] { from - a.side * 0.5f, from + a.side * 0.05f }, _ => 0.022f, 5, (_, _) => Iron);
                int links = Mathf.CeilToInt((to - from).magnitude / 0.105f);
                var way = Quaternion.LookRotation((to - from).normalized, Vector3.up);
                for (int k = 0; k < links; k++)
                {
                    float t = (k + 0.5f) / links;
                    var at = Vector3.Lerp(from, to, t) - Vector3.up * (0.15f * 4f * t * (1f - t));
                    Block(r, Iron, at, k % 2 == 0 ? new Vector3(0.045f, 0.014f, 0.13f) : new Vector3(0.014f, 0.045f, 0.13f), way);
                }
            });
        }
    }

    static void Stops(WayUpPut put)
    {
        Cup(put);
        Fallen(put);
        Sticks(put);
        Shelf(put);
        Bench(put);
    }

    static void Cup(WayUpPut put)
    {
        var cup = SpotAt(47f);
        var spout = cup.at - cup.side * 1.95f;
        put("the cup on its cord", spout, (r, g, at) =>
        {
            var turn = Quaternion.LookRotation(cup.along, Vector3.up);
            float y = cup.at.y;
            Block(r, Step, new Vector3(at.x, y + 0.2f, at.z), new Vector3(0.75f, 0.6f, 1.3f), turn);
            Block(r, StepDark, new Vector3(at.x, y + 0.5f, at.z) - cup.side * 0.34f, new Vector3(0.12f, 0.16f, 1.3f), turn);
            Block(r, StepDark, new Vector3(at.x, y + 0.5f, at.z) + cup.side * 0.34f, new Vector3(0.12f, 0.16f, 1.3f), turn);
            foreach (float end in new[] { -0.6f, 0.6f }) Block(r, StepDark, new Vector3(at.x, y + 0.5f, at.z) + cup.along * end, new Vector3(0.74f, 0.16f, 0.12f), turn);
            Block(r, CityLooks.FreshWater, new Vector3(at.x, y + 0.53f, at.z), new Vector3(0.58f, 0.04f, 1.1f), turn);
            var from = new Vector3(at.x, y + 1.35f, at.z) - cup.side * 1.1f;
            PeakParts.Pole(g, from, new Vector3(at.x, y + 1.12f, at.z) - cup.side * 0.12f, 0.055f, PeakParts.Cane);
            PeakParts.Pole(g, new Vector3(at.x, y, at.z) + cup.along * 0.78f, new Vector3(at.x, y + 1.7f, at.z) + cup.along * 0.78f, 0.05f, PeakParts.Timber);
            PeakParts.Line(g, new Vector3(at.x, y + 1.6f, at.z) + cup.along * 0.76f, new Vector3(at.x, y + 0.98f, at.z) + cup.along * 0.56f + cup.side * 0.12f, 0.05f, 0.012f);
            g.Tube(new[] { new Vector3(at.x, y + 0.86f, at.z) + cup.along * 0.56f + cup.side * 0.12f, new Vector3(at.x, y + 0.98f, at.z) + cup.along * 0.56f + cup.side * 0.12f }, _ => 0.055f, 8, (_, _) => PeakParts.Pale);
        });
    }

    static void Fallen(WayUpPut put)
    {
        var under = SpotAt(121f);
        put("the fallen tree", under.at, (r, g, at) =>
        {
            Vector3 root = at - under.side * 9f + Vector3.up * 5.6f, crown = at + under.side * 13f - Vector3.up * 2.2f, middle = at + Vector3.up * 2.95f;
            g.Tube(new[] { root, Vector3.Lerp(root, middle, 0.5f) + Vector3.up * 0.15f, middle, Vector3.Lerp(middle, crown, 0.5f), crown }, t => 0.72f - 0.3f * t, 11, (i, _) => i < 7 ? Moss : OldBark, (a, t) => 1f + 0.08f * Mathf.Sin(a * 4f + 9f * t));
            for (int k = 0; k < 12; k++)
            {
                float a = 2f * Mathf.PI * k / 12f;
                Vector3 way = under.along * Mathf.Cos(a) + Vector3.up * Mathf.Sin(a);
                g.Tube(new[] { root + way * 0.4f, root + way * 1.5f - under.side * 0.3f, root + way * (2.1f + 0.7f * U(k, 1, 561)) - under.side * (0.2f + 0.9f * U(k, 2, 562)) }, t => 0.17f * (1.05f - 0.85f * t), 5, (_, _) => k % 3 == 0 ? Moss : OldBark, null, false);
            }
            for (int k = 0; k < 11; k++)
            {
                float t = 0.2f + 0.055f * k;
                var on = Vector3.Lerp(root, middle, Mathf.Min(1f, t * 1.6f)) - Vector3.up * 0.55f;
                float drop = 0.35f + 0.75f * U(k, 3, 563);
                g.Leaf(2, 2, (i, j) => on + under.along * ((i - 1) * 0.14f * (1f - 0.35f * j) + 0.4f * (U(k, 4, 564) - 0.5f)) - Vector3.up * (drop * j * 0.5f), k % 2 == 0 ? Moss : Fern);
            }
        });
    }

    static void Sticks(WayUpPut put)
    {
        var sticks = SpotAt(186f);
        put("where the sticks are left", sticks.at - sticks.side * 1.9f, (r, g, at) =>
        {
            float y = sticks.at.y;
            foreach (float end in new[] { -1f, 1f }) PeakParts.Pole(g, new Vector3(at.x, y - 0.5f, at.z) + sticks.along * end, new Vector3(at.x, y + 1.05f, at.z) + sticks.along * end, 0.07f, Moss);
            PeakParts.Pole(g, new Vector3(at.x, y + 0.98f, at.z) - sticks.along * 1.15f, new Vector3(at.x, y + 0.98f, at.z) + sticks.along * 1.15f, 0.05f, OldBark);
            for (int k = 0; k < 13; k++)
            {
                float on = -0.95f + 0.155f * k + 0.06f * U(k, 1, 571), long_ = 1.35f + 0.5f * U(k, 2, 572);
                var foot = new Vector3(at.x, y - 0.03f, at.z) + sticks.along * (on + 0.16f * (U(k, 3, 573) - 0.5f)) + sticks.side * (0.46f + 0.14f * U(k, 4, 574));
                var head = foot + (new Vector3(at.x, y + 1.02f, at.z) + sticks.along * on + sticks.side * 0.05f - foot).normalized * long_;
                PeakParts.Pole(g, foot, head, 0.02f + 0.008f * U(k, 5, 575), k % 4 == 0 ? PeakParts.Cane : k % 4 == 1 ? PeakParts.Pale : OldBark);
            }
        });
    }

    static void Shelf(WayUpPut put)
    {
        var niche = SpotAt(258f);
        put("the shelf for a load", niche.at - niche.side * 0.75f, (r, g, at) =>
        {
            var turn = Quaternion.LookRotation(niche.along, Vector3.up);
            Block(r, Step, new Vector3(at.x, niche.at.y + 0.42f, at.z) - niche.side * 0.26f, new Vector3(0.7f, 0.16f, 1.5f), turn);
            foreach (float end in new[] { -0.55f, 0.55f }) Block(r, StepDark, new Vector3(at.x, niche.at.y + 0.1f, at.z) - niche.side * 0.3f + niche.along * end, new Vector3(0.5f, 0.6f, 0.24f), turn);
        });
    }

    static void Bench(WayUpPut put)
    {
        var bench = WayUpLine.Spots[^12];
        put("the bench over the cloud", bench.at - bench.side * 1.9f, (r, g, at) =>
        {
            var turn = Quaternion.LookRotation(bench.along, Vector3.up);
            Block(r, DryPale, new Vector3(at.x, 406.42f, at.z), new Vector3(0.55f, 0.14f, 2.6f), turn);
            foreach (float end in new[] { -0.95f, 0.95f }) Block(r, Dry, new Vector3(at.x, 406.16f, at.z) + bench.along * end, new Vector3(0.45f, 0.42f, 0.34f), turn);
        });
    }

    static void Cairns(WayUpAgain again)
    {
        foreach (var (high, hand) in new[] { (150.6f, 1f), (171f, -1f), (196f, 1f), (212f, 1f), (312f, 1f), (331f, -1f), (352f, 1f), (374f, -1f), (396f, 1f) })
        {
            var s = SpotAt(high);
            var p = s.at + s.side * (hand * (WayUpLine.HalfOf(s.stage) + 0.42f));
            float y = WayUpRock.Floor(p.x, p.z, s.at.y + 1.5f, 5f);
            if (float.IsNaN(y)) continue;
            int kind = (int)high % 3;
            bool dry = s.stage == WayStage.Out;
            again($"a cairn#{kind}{dry}", new Vector3(p.x, y, p.z), high * 31f, (r, g) =>
            {
                float up = -0.2f, round = 0.42f;
                for (int k = 0; up < 0.95f + 0.2f * kind; k++)
                {
                    float thick = 0.13f + 0.08f * U(k, kind, 581);
                    Block(r, Stone(s.stage, U(k, kind, 582)), new Vector3(0.09f * (U(k, kind, 583) - 0.5f), up + thick * 0.5f, 0.09f * (U(k, kind, 584) - 0.5f)), new Vector3(round * 2f * (0.8f + 0.3f * U(k, kind, 585)), thick, round * 1.7f * (0.8f + 0.3f * U(k, kind, 586))), Quaternion.Euler(3f * (U(k, kind, 587) - 0.5f), 70f * k, 3f * (U(k, kind, 588) - 0.5f)));
                    up += thick * 0.95f;
                    round *= 0.88f;
                }
            });
        }
    }
}
