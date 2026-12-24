using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// What stands along the way up to the city above the clouds (docs/design/studies/city-from-ground/quarters/the-way-up/), as building kit recipe pieces set in the place's own metres: the quay's edge, its boats and what is stacked there, the steps laid the whole way, the chain along the bare stair, the two woods with their ferns and their beards of lichen, one thing to stop for at each stage, the cairns on the rib, the basket's two ends, and the town far above as one sees it from below. Everything is set by hand or by where it stands; no seed.
public static class WayUpWorks
{
    const string Bark = CityLooks.TreeBark, OldBark = CityLooks.OldLog, Needle = CityLooks.LeafDeep, Fern = CityLooks.Herb, FernPale = CityLooks.LeafLight, Beard = CityLooks.DryLeaf, Moss = CityLooks.Moss, Iron = CityLooks.HullTar, Step = PeakParts.Stone, StepDark = PeakParts.Deep, StepPale = PeakParts.Bare;
    static KitRecipe r;
    static Grown g;
    static readonly object one = new();

    static float U(int k, int n, int salt) => PeakParts.U(k, n, salt);

    public static List<(KitRecipe recipe, Vector3 corner, float turn)> Pieces()
    {
        lock (one)
        {
            var all = new List<(KitRecipe, Vector3, float)>();
            void Put(string name, Vector3 at, Action<Vector3> draw)
            {
                r = new KitRecipe(WayUp.Key, name, BuildingRole.Street, true, 1f, 1f, 1);
                g = new Grown(r) { at = -at };
                draw(at);
                for (int i = 0; i < r.near.Count; i++) r.near[i] = r.near[i].Moved(Quaternion.identity, -at, -1);
                for (int i = 0; i < r.glows.Count; i++) r.glows[i] = r.glows[i].Moved(Quaternion.identity, -at, -1);
                all.Add((r, at, 0f));
            }
            var kept = new Dictionary<string, KitRecipe>();
            void Again(string name, Vector3 at, float turn, Action draw)
            {
                if (!kept.TryGetValue(name, out var made))
                {
                    r = new KitRecipe(WayUp.Key, name.Split('#')[0], BuildingRole.Street, true, 1f, 1f, 1);
                    g = new Grown(r);
                    draw();
                    kept[name] = made = r;
                }
                all.Add((made, at, turn));
            }
            Put("the basket", WayUpRock.LiftFoot, Basket);
            Steps(Put);
            Roots(Put);
            Chain(Put);
            Harbour(Put, Again);
            Trees(Again);
            Stops(Put);
            Cairns(Again);
            LiftEnds(Put);
            TownAbove(Put);
            return all;
        }
    }

    static void Block(string look, Vector3 middle, Vector3 size, Quaternion turn) => r.near.Add(new KitSolid(SolidShape.Box, look, -1, middle, size, turn, 0));

    static void Steps(Action<string, Vector3, Action<Vector3>> put)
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
            put("steps", spots[(from + till) / 2].at, _ => Laid(from, till));
            i = to;
        }
    }

    static float laidTo = -1f;

    static void Laid(int from, int to)
    {
        for (int i = from; i < to; i++)
        {
            WaySpot a = WayUpLine.Spots[i], b = WayUpLine.Spots[i + 1];
            if (i == 0 || !WayUpLine.Stepped(WayUpLine.Spots[i - 1])) laidTo = a.at.y;
            float rise = b.at.y - a.at.y, flat = new Vector2(b.at.x - a.at.x, b.at.z - a.at.z).magnitude, high = a.stage switch { WayStage.Grey => 0.2f, WayStage.Out => 0.2f, _ => 0.18f };
            if (rise < 0.02f)
            {
                var flag = (a.at + b.at) * 0.5f;
                Block(U(i, 1, 501) < 0.6f ? Step : StepDark, flag - Vector3.up * 0.16f, new Vector3(WayUpLine.HalfOf(a.stage) * 2f + 0.1f, 0.32f, flat * 1.06f), Quaternion.LookRotation(a.along, Vector3.up));
                laidTo = b.at.y;
                continue;
            }
            while (laidTo < b.at.y)
            {
                float t = Mathf.Clamp01((laidTo - a.at.y) / rise), tread = flat * high / rise;
                int k = Mathf.RoundToInt(laidTo * 50f);
                float half = WayUpLine.HalfOf(a.stage), wide = half * 2f + (a.stage == WayStage.Harbour ? 0.1f : -0.35f) + (a.stage == WayStage.Harbour ? 0.15f : 0.75f) * U(k, 2, 502), worn = a.stage == WayStage.Harbour ? 0.03f : 0.075f;
                var at = Vector3.Lerp(a.at, b.at, t) + a.along * (tread * 0.5f);
                at.y = laidTo + high * 0.72f + worn * (U(k, 3, 503) - 0.5f);
                var turn = Quaternion.LookRotation(a.along, Vector3.up) * Quaternion.Euler(4f * (U(k, 4, 504) - 0.5f), (a.stage == WayStage.Harbour ? 4f : 13f) * (U(k, 5, 505) - 0.5f), 3.6f * (U(k, 6, 506) - 0.5f));
                string look = U(k, 7, 507) switch { < 0.5f => Step, < 0.8f => StepDark, _ => StepPale };
                if (a.stage != WayStage.Harbour && U(k, 8, 508) < (a.stage == WayStage.Stream ? 0.6f : 0.42f))
                {
                    float cut = wide * (0.38f + 0.24f * U(k, 9, 509));
                    Block(look, at + a.side * (wide * 0.5f - cut * 0.5f) - Vector3.up * 0.2f, new Vector3(cut - 0.02f, 0.4f, tread * 1.24f), turn);
                    Block(U(k, 10, 510) < 0.5f ? StepDark : Step, at - a.side * (cut * 0.5f) - Vector3.up * 0.21f, new Vector3(wide - cut - 0.02f, 0.4f, tread * 1.2f), turn * Quaternion.Euler(0f, 7f * (U(k, 12, 512) - 0.5f), 3f * (U(k, 13, 513) - 0.5f)));
                }
                else Block(look, at - Vector3.up * 0.2f + a.side * (0.2f * (U(k, 11, 511) - 0.5f)), new Vector3(wide, 0.4f, tread * 1.22f), turn);
                laidTo += high;
            }
        }
    }

    static void Roots(Action<string, Vector3, Action<Vector3>> put)
    {
        var spots = WayUpLine.Spots;
        for (int i = 2; i < spots.Length - 8; i += 8)
        {
            if (spots[i].stage is not (WayStage.Wood or WayStage.Moss) || spots[i + 7].stage is not (WayStage.Wood or WayStage.Moss)) continue;
            int from = i;
            put("roots across the way", spots[i + 4].at, _ =>
            {
                for (int k = from; k < from + 8; k++)
                {
                    var s = spots[k];
                    float half = WayUpLine.HalfOf(s.stage), slant = 0.7f * (U(k, 1, 591) - 0.5f), thick = 0.075f + 0.05f * U(k, 2, 592);
                    if (U(k, 3, 593) < 0.62f)
                    {
                        Vector3 a = s.at - s.side * (half + 0.75f) + s.along * slant, b = s.at + s.side * (half + 0.6f) - s.along * slant;
                        g.Tube(new[] { a + Vector3.up * 0.14f, Vector3.Lerp(a, b, 0.3f) + Vector3.up * 0.045f + s.along * 0.1f, Vector3.Lerp(a, b, 0.65f) + Vector3.up * 0.02f - s.along * 0.09f, b - Vector3.up * 0.16f }, t => thick * (1.2f - 0.5f * t), 7, (x, _) => s.stage == WayStage.Moss && x % 3 == 0 ? Moss : OldBark, null, false);
                    }
                    else if (U(k, 4, 594) < 0.7f) Block(U(k, 5, 595) < 0.5f ? Step : StepDark, s.at + s.side * (1.1f * (U(k, 6, 596) - 0.5f)) - Vector3.up * 0.1f, new Vector3(0.55f + 0.4f * U(k, 7, 597), 0.26f, 0.42f + 0.25f * U(k, 8, 598)), Quaternion.Euler(4f, 360f * U(k, 9, 599), 3f));
                }
            });
        }
    }

    static void Chain(Action<string, Vector3, Action<Vector3>> put)
    {
        var spots = WayUpLine.Spots;
        for (int i = 0; i < spots.Length - 4; i += 4)
        {
            if (spots[i].stage != WayStage.Grey || spots[i + 4].stage != WayStage.Grey) continue;
            WaySpot a = spots[i], b = spots[i + 4];
            put("the chain", (a.at + b.at) * 0.5f, _ =>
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
                    Block(Iron, at, k % 2 == 0 ? new Vector3(0.045f, 0.014f, 0.13f) : new Vector3(0.014f, 0.045f, 0.13f), way);
                }
            });
        }
    }

    static void Conifer(int kind)
    {
        float high = 23f + 3f * kind, round = 0.34f + 0.07f * kind;
        g.Tube(new[] { new Vector3(0f, -1.2f, 0f), new Vector3(0f, 0.5f, 0f), new Vector3(0.05f, 2.2f, 0f), new Vector3(0.12f, high * 0.45f, 0.08f), new Vector3(0.05f, high, 0f) }, t => round * (t < 0.1f ? 1.7f : t < 0.3f ? 1.28f : t < 0.6f ? 1f : t < 0.9f ? 0.72f : 0.12f), 9, (i, j) => (i + j + kind) % 5 == 0 ? OldBark : Bark, (a, t) => 1f + (t < 0.3f ? 0.22f : 0.06f) * Mathf.Sin(a * 5f + kind));
        for (int k = 0; k < 4 + kind; k++)
        {
            float a = 2.4f * k + kind, y = 3.4f + 2.3f * k;
            var way = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
            g.Tube(new[] { Vector3.up * y, way * 0.9f + Vector3.up * (y + 0.05f), way * (1.3f + 0.6f * U(k, kind, 521)) + Vector3.up * (y - 0.3f) }, t => 0.05f * (1.1f - t), 4, (_, _) => OldBark, null, false);
        }
        int rows = 8;
        for (int row = 0; row < rows; row++)
        {
            float t = row / (rows - 1f), y = Mathf.Lerp(high * 0.44f, high * 0.97f, t), reach = Mathf.Lerp(4.2f, 0.9f, Mathf.Pow(t, 0.8f));
            const int n = 5;
            for (int k = 0; k < n; k++)
            {
                float a = 2f * Mathf.PI * (k + 0.5f * (row % 2) + 0.24f * U(row, k, 522)) / n, far = reach * (0.78f + 0.4f * U(row, k, 523));
                Vector3 way = new(Mathf.Cos(a), 0f, Mathf.Sin(a)), side = new(-way.z, 0f, way.x), root = Vector3.up * (y + 0.6f * U(row, k, 524));
                g.Leaf(2, 2, (i, j) =>
                {
                    float v = j / 2f, across = (i - 1) * (0.25f + 0.95f * Mathf.Sin(Mathf.PI * Mathf.Min(1f, v * 0.8f + 0.1f))) * far * 0.36f;
                    return root + way * (far * v) + side * across + Vector3.up * (-far * (0.12f + 0.42f * v) * v - 0.35f * Mathf.Abs(i - 1) * far * 0.22f);
                }, Needle);
            }
        }
    }

    static void Gnarled(int kind)
    {
        float high = 6.4f + 1.3f * kind, lean = 0.9f + 0.5f * (kind % 3);
        Vector3 On(float t) => new(lean * t * t + 0.35f * Mathf.Sin(5f * t + kind), high * t, 0.45f * Mathf.Sin(4f * t + 2f * kind));
        g.Tube(new[] { new Vector3(0f, -1f, 0f), On(0.06f), On(0.2f), On(0.42f), On(0.66f), On(0.86f), On(1f) }, t => (0.42f + 0.05f * kind) * (t < 0.1f ? 1.5f : 1.12f - 0.85f * t), 9, (i, j) => (i * 3 + j * 5 + kind) % 7 < 4 ? Moss : Bark, (a, t) => 1f + 0.17f * Mathf.Sin(a * 3f + 7f * t));
        for (int k = 0; k < 4; k++)
        {
            float a = 2f * Mathf.PI * k / 4f + kind;
            var way = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
            g.Tube(new[] { On(0.05f) + way * 0.2f, way * 0.62f + Vector3.up * 0.02f, way * 1.05f - Vector3.up * 0.75f }, t => 0.2f * (1.1f - 0.8f * t), 6, (_, _) => Moss, null, false);
        }
        for (int k = 0; k < 6; k++)
        {
            float a = 2.2f * k + 0.8f * kind, t0 = 0.47f + 0.09f * k, far = 1.9f + 1.5f * U(k, kind, 531);
            Vector3 way = new(Mathf.Cos(a), 0f, Mathf.Sin(a)), from = On(Mathf.Min(0.97f, t0));
            Vector3 Limb(float t) => from + way * (far * t) + Vector3.up * (1.1f * Mathf.Sin(2f * t) + 0.22f * Mathf.Sin(9f * t + k));
            g.Tube(new[] { Limb(0f), Limb(0.3f), Limb(0.55f), Limb(0.8f), Limb(1f) }, t => 0.15f * (1.05f - 0.85f * t), 6, (i, j) => (i + j + k) % 3 < 2 ? Moss : Bark, null, false);
            for (int n = 0; n < 11; n++)
            {
                float on = 0.12f + 0.08f * n, drop = 0.35f + 0.95f * U(k * 13 + n, kind, 532) * U(k * 13 + n, kind, 536), wide = 0.035f + 0.045f * U(k * 13 + n, kind, 533), turn = 3f * U(n, k, 534), sways = 0.12f * (U(n, k + kind, 537) - 0.5f);
                Vector3 at = Limb(on) - Vector3.up * 0.07f, side = new(Mathf.Cos(turn), 0f, Mathf.Sin(turn));
                g.Leaf(1, 4, (i, j) => at + side * ((i - 0.5f) * 2f * wide * (1f - 0.22f * j) + sways * Mathf.Sin(0.9f * j)) - Vector3.up * (drop * j / 4f), n % 4 == 0 ? FernPale : Beard);
            }
            for (int n = 0; n < 5; n++)
            {
                float on = 0.45f + 0.13f * n, spin = 2.4f * n + k;
                Vector3 at = Limb(on) + Vector3.up * 0.1f, out_ = new(Mathf.Cos(spin), 0.25f, Mathf.Sin(spin)), side = Vector3.Cross(out_, Vector3.up).normalized * (0.2f + 0.14f * U(n, k, 535));
                g.Leaf(2, 2, (i, j) => at + out_ * (0.42f * j) + side * ((i - 1) * (j == 1 ? 1f : 0.35f)) - Vector3.up * (0.06f * j * j), n % 2 == 0 ? Fern : Needle);
            }
        }
    }

    static void Ferns(int kind)
    {
        int clumps = 2 + kind % 2;
        for (int c = 0; c < clumps; c++)
        {
            var foot = new Vector3(0.75f * Mathf.Cos(2.1f * c + kind) * (c > 0 ? 1f : 0f), -0.12f, 0.75f * Mathf.Sin(2.1f * c + kind) * (c > 0 ? 1f : 0f));
            const int fronds = 6;
            for (int k = 0; k < fronds; k++)
            {
                float a = 2f * Mathf.PI * (k + 0.4f * U(k, c + kind * 5, 541)) / fronds, far = 0.55f + 0.45f * U(k, c + kind * 5, 542), up = 0.5f + 0.32f * U(k, c + kind * 5, 543);
                Vector3 way = new(Mathf.Cos(a), 0f, Mathf.Sin(a)), side = new(-way.z, 0f, way.x);
                g.Leaf(2, 3, (i, j) =>
                {
                    float v = j / 3f;
                    return foot + way * (far * v) + side * ((i - 1) * 0.2f * Mathf.Sin(Mathf.PI * Mathf.Min(1f, v * 0.86f + 0.1f))) + Vector3.up * (up * (2.4f * v - 2.1f * v * v) - 0.05f * Mathf.Abs(i - 1));
                }, (k + c) % 3 == 0 ? FernPale : Fern);
            }
        }
    }

    static void Trees(Action<string, Vector3, float, Action> again)
    {
        const float each = 4.6f;
        var stood = new List<Vector2>();
        for (int j = 20; j < 115; j++)
            for (int i = 20; i < 178; i++)
            {
                float x = (i + 0.5f + 0.42f * PeakRock.Noise(i, j, 0f, 551)) * each, z = (j + 0.5f + 0.42f * PeakRock.Noise(i, j, 1f, 552)) * each, luck = 0.5f + 0.5f * PeakRock.Noise(i, j, 2f, 553);
                float off = WayUpLine.Off(x, z, out float floor, out int near);
                var spot = WayUpLine.Spots[near];
                if (off > 34f || spot.stage is not (WayStage.Stream or WayStage.Wood or WayStage.Moss)) continue;
                bool moss = spot.stage == WayStage.Moss, stream = spot.stage == WayStage.Stream;
                if (stream && (spot.at.y < 34f && luck > 0.2f || spot.at.y < 56f && luck > 0.45f)) continue;
                if (spot.at.y > 209f && luck > 0.4f || spot.at.y > 215f) continue;
                if (stream && WayUpRock.Stream.Any(s => (s.x - x) * (s.x - x) + (s.z - z) * (s.z - z) < 6f)) continue;
                float y = WayUpRock.Floor(x, z, floor + 26f, 52f);
                if (float.IsNaN(y)) continue;
                var at = new Vector3(x, y, z);
                float turn = 360f * U(i, j, 554);
                float clear = moss ? 1.75f : 2f;
                if (off > clear && luck < (moss ? 0.62f : 0.66f) && (off < 20f || luck < 0.4f) && stood.All(s => (s - new Vector2(x, z)).sqrMagnitude > (moss ? 8f : 11f)))
                {
                    stood.Add(new Vector2(x, z));
                    int kind = (i * 7 + j * 3) % (moss ? 5 : 4);
                    if (moss) again($"an old mossy tree#{kind}", at, turn, () => Gnarled(kind));
                    else again($"a tall tree#{kind}", at, turn, () => Conifer(kind));
                }
                else if (off > 1.5f && off < 13f)
                {
                    int kind = (i + j * 5) % 5;
                    again($"ferns#{kind}", at, turn, () => Ferns(kind));
                }
            }
        for (int i = 12; i < WayUpLine.Spots.Length; i += 2)
        {
            var s = WayUpLine.Spots[i];
            if (s.stage is not (WayStage.Stream or WayStage.Wood or WayStage.Moss) || s.at.y > 214f) continue;
            foreach (float hand in new[] { -1f, 1f })
            {
                if (U(i, hand > 0f ? 1 : 2, 556) < 0.36f) continue;
                float off = WayUpLine.HalfOf(s.stage) + 0.55f + 1.6f * U(i, hand > 0f ? 3 : 4, 557);
                var p = s.at + s.side * (hand * off);
                float y = WayUpRock.Floor(p.x, p.z, s.at.y + 2.6f, 5f);
                if (float.IsNaN(y)) continue;
                int kind = (i + (hand > 0f ? 2 : 0)) % 5;
                again($"ferns#{kind}", new Vector3(p.x, y, p.z), 360f * U(i, 5, 558), () => Ferns(kind));
            }
        }
    }

    static WaySpot SpotAt(float high) => WayUpLine.Spots.First(s => s.at.y >= high);

    static void Stops(Action<string, Vector3, Action<Vector3>> put)
    {
        var cup = SpotAt(47f);
        var spout = cup.at - cup.side * 1.95f;
        put("the cup on its cord", spout, at =>
        {
            var turn = Quaternion.LookRotation(cup.along, Vector3.up);
            float y = cup.at.y;
            Block(Step, new Vector3(at.x, y + 0.2f, at.z), new Vector3(0.75f, 0.6f, 1.3f), turn);
            Block(StepDark, new Vector3(at.x, y + 0.5f, at.z) - cup.side * 0.34f, new Vector3(0.12f, 0.16f, 1.3f), turn);
            Block(StepDark, new Vector3(at.x, y + 0.5f, at.z) + cup.side * 0.34f, new Vector3(0.12f, 0.16f, 1.3f), turn);
            foreach (float end in new[] { -0.6f, 0.6f }) Block(StepDark, new Vector3(at.x, y + 0.5f, at.z) + cup.along * end, new Vector3(0.74f, 0.16f, 0.12f), turn);
            Block(CityLooks.FreshWater, new Vector3(at.x, y + 0.53f, at.z), new Vector3(0.58f, 0.04f, 1.1f), turn);
            var from = new Vector3(at.x, y + 1.35f, at.z) - cup.side * 1.1f;
            PeakParts.Pole(g, from, new Vector3(at.x, y + 1.12f, at.z) - cup.side * 0.12f, 0.055f, PeakParts.Cane);
            PeakParts.Pole(g, new Vector3(at.x, y, at.z) + cup.along * 0.78f, new Vector3(at.x, y + 1.7f, at.z) + cup.along * 0.78f, 0.05f, PeakParts.Timber);
            PeakParts.Line(g, new Vector3(at.x, y + 1.6f, at.z) + cup.along * 0.76f, new Vector3(at.x, y + 0.98f, at.z) + cup.along * 0.56f + cup.side * 0.12f, 0.05f, 0.012f);
            g.Tube(new[] { new Vector3(at.x, y + 0.86f, at.z) + cup.along * 0.56f + cup.side * 0.12f, new Vector3(at.x, y + 0.98f, at.z) + cup.along * 0.56f + cup.side * 0.12f }, _ => 0.055f, 8, (_, _) => PeakParts.Pale);
        });
        var under = SpotAt(121f);
        put("the fallen tree", under.at, at =>
        {
            Vector3 root = at - under.side * 9f + Vector3.up * 5.6f, crown = at + under.side * 13f - Vector3.up * 2.2f, middle = at + Vector3.up * 2.95f;
            g.Tube(new[] { root, Vector3.Lerp(root, middle, 0.5f) + Vector3.up * 0.15f, middle, Vector3.Lerp(middle, crown, 0.5f), crown }, t => 0.72f - 0.3f * t, 11, (i, j) => (i * 5 + j * 3) % 7 < 4 ? Moss : OldBark, (a, t) => 1f + 0.08f * Mathf.Sin(a * 4f + 9f * t));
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
        var sticks = SpotAt(186f);
        put("where the sticks are left", sticks.at - sticks.side * 1.9f, at =>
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
        var niche = SpotAt(258f);
        put("the shelf for a load", niche.at - niche.side * 0.75f, at =>
        {
            var turn = Quaternion.LookRotation(niche.along, Vector3.up);
            Block(Step, new Vector3(at.x, niche.at.y + 0.42f, at.z) - niche.side * 0.26f, new Vector3(0.7f, 0.16f, 1.5f), turn);
            foreach (float end in new[] { -0.55f, 0.55f }) Block(StepDark, new Vector3(at.x, niche.at.y + 0.1f, at.z) - niche.side * 0.3f + niche.along * end, new Vector3(0.5f, 0.6f, 0.24f), turn);
        });
        var bench = WayUpLine.Spots[^12];
        put("the bench over the cloud", bench.at - bench.side * 1.9f, at =>
        {
            var turn = Quaternion.LookRotation(bench.along, Vector3.up);
            Block(StepPale, new Vector3(at.x, 406.42f, at.z), new Vector3(0.55f, 0.14f, 2.6f), turn);
            foreach (float end in new[] { -0.95f, 0.95f }) Block(Step, new Vector3(at.x, 406.16f, at.z) + bench.along * end, new Vector3(0.45f, 0.42f, 0.34f), turn);
        });
    }

    static void Cairns(Action<string, Vector3, float, Action> again)
    {
        foreach (var (high, hand) in new[] { (150.6f, 1f), (171f, -1f), (196f, 1f), (212f, 1f), (312f, 1f), (331f, -1f), (352f, 1f), (374f, -1f), (396f, 1f) })
        {
            var s = SpotAt(high);
            var p = s.at + s.side * (hand * (WayUpLine.HalfOf(s.stage) + 0.42f));
            float y = WayUpRock.Floor(p.x, p.z, s.at.y + 1.5f, 5f);
            if (float.IsNaN(y)) continue;
            int kind = (int)high % 3;
            again($"a cairn#{kind}", new Vector3(p.x, y, p.z), high * 31f, () =>
            {
                float up = -0.2f, round = 0.42f;
                for (int k = 0; up < 0.95f + 0.2f * kind; k++)
                {
                    float thick = 0.13f + 0.08f * U(k, kind, 581);
                    Block(U(k, kind, 582) switch { < 0.4f => Step, < 0.7f => StepDark, _ => StepPale }, new Vector3(0.09f * (U(k, kind, 583) - 0.5f), up + thick * 0.5f, 0.09f * (U(k, kind, 584) - 0.5f)), new Vector3(round * 2f * (0.8f + 0.3f * U(k, kind, 585)), thick, round * 1.7f * (0.8f + 0.3f * U(k, kind, 586))), Quaternion.Euler(3f * (U(k, kind, 587) - 0.5f), 70f * k, 3f * (U(k, kind, 588) - 0.5f)));
                    up += thick * 0.95f;
                    round *= 0.88f;
                }
            });
        }
    }

    static void Basket(Vector3 at)
    {
        const float half = PeakHangingWorks.BasketHalf;
        PeakParts.Floor(r, at.x - half, at.x + half, at.z - half, at.z + half, at.y + 0.04f, 7, false);
        foreach (float x in new[] { -1f, 1f })
            foreach (float z in new[] { -1f, 1f })
            {
                PeakParts.Pole(g, at + new Vector3(x * half, -0.12f, z * half), at + new Vector3(x * half, 1.08f, z * half), 0.05f, PeakParts.Timber);
                PeakParts.Line(g, at + new Vector3(x * half, 1.05f, z * half), at + Vector3.up * 3.6f, 0f, 0.03f);
            }
        foreach (float y in new[] { 0.36f, 0.7f, 1.04f })
        {
            PeakParts.Line(g, at + new Vector3(-half, y, half), at + new Vector3(half, y, half), 0.02f, 0.035f);
            PeakParts.Line(g, at + new Vector3(-half, y, -half), at + new Vector3(half, y, -half), 0.02f, 0.035f);
            PeakParts.Line(g, at + new Vector3(half, y, -half), at + new Vector3(half, y, half), 0.02f, 0.035f);
        }
        foreach (float z in new[] { -1f, 1f }) PeakParts.Hanging(g, at + new Vector3(-half, 0.98f, z * half), at + new Vector3(half, 0.98f, z * half), 0.8f, PeakParts.OldMat, 3, 0.02f);
        PeakParts.Line(g, at + Vector3.up * 3.6f, at + Vector3.up * 190f, 0f, 0.055f, 1);
        PeakParts.Lashed(g, at + Vector3.up * 3.62f, 0.13f, 0.34f);
        var brake = at + new Vector3(half * 0.72f, 0.04f, 0f);
        PeakParts.Beam(r, brake, brake + Vector3.up * 1.5f, 0.1f, 0.1f, PeakParts.Dark);
        PeakParts.Pole(g, brake + new Vector3(-0.08f, 1.05f, -0.1f), brake + new Vector3(-0.3f, 1.34f, 0.42f), 0.035f, PeakParts.Pale);
        PeakParts.Line(g, brake + Vector3.up * 1.48f, at + Vector3.up * 3.55f, 0f, 0.022f);
    }

    static void LiftEnds(Action<string, Vector3, Action<Vector3>> put)
    {
        Vector3 head = WayUpRock.LiftHead, back = new(-0.7071f, 0f, 0.7071f), side = new(0.7071f, 0f, 0.7071f);
        put("the lift's gallows", head + back * 3f, _ =>
        {
            foreach (float s in new[] { -1f, 1f })
            {
                Vector3 foot = head + back * 4.4f + side * (s * 2.2f), top = head + Vector3.up * 5f + side * (s * 0.8f);
                PeakParts.Beam(r, foot - Vector3.up * 0.6f, top, 0.24f, 0.24f);
                PeakParts.Beam(r, head + back * 7f + side * (s * 2.2f) - Vector3.up * 0.4f, top, 0.18f, 0.18f);
            }
            PeakParts.Beam(r, head + Vector3.up * 4.95f - side * 1.5f, head + Vector3.up * 4.95f + side * 1.5f, 0.26f, 0.26f, PeakParts.Dark);
            var axle = head + Vector3.up * 4.4f;
            for (int k = 0; k < 14; k++)
            {
                float a = 2f * Mathf.PI * k / 14f, b = 2f * Mathf.PI * (k + 1) / 14f;
                Vector3 P(float t) => axle + (back * Mathf.Cos(t) + Vector3.up * Mathf.Sin(t)) * 0.55f;
                PeakParts.Beam(r, P(a), P(b), 0.16f, 0.09f, PeakParts.Pale);
                if (k % 2 == 0) PeakParts.Beam(r, axle, P(a), 0.05f, 0.05f, PeakParts.Dark);
            }
            for (int k = 0; k < 11; k++)
            {
                var at = head + back * (1.55f + 0.3f * k) - Vector3.up * 0.0f;
                Block(k % 3 == 0 ? PeakParts.Pale : PeakParts.Board, at, new Vector3(2.7f, 0.07f, 0.27f), Quaternion.LookRotation(back, Vector3.up));
            }
            foreach (float s in new[] { -1f, 1f }) PeakParts.Beam(r, head + back * 1.45f + side * (s * 1.1f) - Vector3.up * 0.14f, head + back * 5f + side * (s * 1.1f) - Vector3.up * 0.14f, 0.15f, 0.2f, PeakParts.Dark);
        });
        var foot_ = WayUpRock.LiftFoot;
        put("the basket's stage", foot_, _ =>
        {
            foreach (var (x, z) in new[] { (-2.2f, -1.9f), (2.2f, -1.9f), (-2.2f, 1.9f), (2.2f, 1.9f) }) PeakParts.Pole(g, foot_ + new Vector3(x, -0.6f, z), foot_ + new Vector3(x, 0.95f, z), 0.09f, PeakParts.Timber);
            for (int k = 0; k < 4; k++) PeakParts.Basket(g, foot_ + new Vector3(-3.4f - 0.2f * (k % 2), -0.2f, -0.6f + 0.95f * k), 0.62f + 0.12f * U(k, 1, 591), k);
        });
    }

    static void Harbour(Action<string, Vector3, Action<Vector3>> put, Action<string, Vector3, float, Action> again)
    {
        for (float x = 58f; x < 125f; x += 6.7f)
        {
            float from = x;
            put("the quay's edge", new Vector3(x + 3.35f, 1.6f, 41f), _ =>
            {
                for (int k = 0; k < 6; k++)
                    for (int row = 0; row < 4; row++) Block(U(k, row + (int)from, 601) switch { < 0.4f => Step, < 0.8f => StepDark, _ => PeakParts.Rubble }, new Vector3(from + 1.117f * (k + 0.5f + 0.3f * (row % 2)), 1.62f - 0.5f * row, 40.9f - 0.06f * row + 0.05f * U(k, row, 602)), new Vector3(1.1f, 0.48f, 0.95f), Quaternion.Euler(0f, 2f * (U(k, row, 603) - 0.5f), 0f));
            });
        }
        for (float x = 58f; x < 124f; x += 11f)
        {
            float from = x;
            put("the quay's flags", new Vector3(x + 5.5f, 1.8f, 49f), _ =>
            {
                for (int row = 0; row < 15; row++)
                    for (float at = from - 0.4f * (row % 2); at < from + 10.9f;)
                    {
                        int k = Mathf.RoundToInt(at * 23f) + row * 701;
                        float wide = 0.8f + 0.8f * U(k, 1, 671), z = 41.7f + 0.98f * row;
                        if (U(k, 2, 672) > 0.04f && !(z > 54.6f && at > 80.6f && at < 95f)) Block(U(k, 3, 673) switch { < 0.55f => Step, < 0.85f => PeakParts.Rubble, _ => StepPale }, new Vector3(at + wide * 0.5f, 1.8f - 0.1f + 0.022f * U(k, 4, 674), z), new Vector3(wide - 0.035f, 0.24f, 0.95f), Quaternion.Euler(0.9f * (U(k, 5, 675) - 0.5f), 1.6f * (U(k, 6, 676) - 0.5f), 0.9f * (U(k, 7, 677) - 0.5f)));
                        at += wide;
                    }
            });
        }
        foreach (float x in new[] { 66f, 79f, 91f, 104f }) again("a mooring post", new Vector3(x, 1.7f, 41.6f), 0f, () =>
        {
            PeakParts.Pole(g, new Vector3(0f, -0.5f, 0f), new Vector3(0f, 0.75f, 0f), 0.15f, PeakParts.Timber, 8);
            PeakParts.Lashed(g, new Vector3(0f, 0.42f, 0f), 0.2f, 0.3f);
        });
        put("the quay's steps", new Vector3(96f, 0.6f, 39.6f), _ =>
        {
            for (int k = 0; k < 13; k++) Block(k % 3 == 0 ? StepDark : Step, new Vector3(94f + 0.38f * k, 1.7f - 0.2f * k - 0.5f, 39.7f), new Vector3(0.42f, 1f, 1.7f), Quaternion.identity);
        });
        foreach (var (x, z, turn, n) in new[] { (73f, 38.2f, 84f, 0), (85.5f, 37.6f, 96f, 1), (110f, 38f, 92f, 2) }) again($"a slate boat#{n}", new Vector3(x, 0f, z), turn, () => Boat(n));
        foreach (var (x, z, n) in new[] { (69.5f, 52.8f, 0), (92.6f, 52.4f, 1), (101f, 45f, 2), (108f, 52.6f, 0), (64f, 45.4f, 1) }) again($"stacked slates#{n}", new Vector3(x, 1.8f, z), 17f * n, () =>
        {
            for (int row = 0; row < 2 + n; row++)
                for (int k = 0; k < 11; k++) Block(U(k, row, 611) < 0.6f ? PeakParts.Slate : PeakParts.Slated, new Vector3(0.1f * k, 0.22f + 0.02f * row, 0.55f * row), new Vector3(0.05f, 0.46f, 0.5f), Quaternion.Euler(0f, 0f, 14f));
        });
        foreach (var (x, z, n) in new[] { (88.6f, 50.4f, 0), (114.6f, 52.6f, 1), (79.8f, 45.2f, 2), (68f, 65.4f, 3) }) put("what waits for the basket", new Vector3(x, 1.8f, z), at =>
        {
            float y = z > 60f ? 5.4f : 1.8f;
            for (int k = 0; k < 4 + n % 2; k++) PeakParts.Basket(g, new Vector3(at.x + 0.75f * (k % 3) - 0.6f, y, at.z + 0.7f * (k / 3)), 0.55f + 0.2f * U(k, n, 621), 7 * n + k, k % 2 == 0 ? PeakParts.Grey : null);
        });
        foreach (var (a, b, drop) in new[] { (new Vector3(86.8f, 4.5f, 56f), new Vector3(98.6f, 4.3f, 56.6f), 0f), (new Vector3(74f, 8.2f, 65.8f), new Vector3(86f, 8f, 66.4f), 0f) })
            put("cloth that never dries", (a + b) * 0.5f, _ =>
            {
                PeakParts.Line(g, a, b, 0.24f);
                foreach (var end in new[] { a, b }) PeakParts.Pole(g, new Vector3(end.x, end.y - 3f, end.z), end + Vector3.up * 0.1f, 0.06f);
                for (int k = 0; k < 5; k++)
                {
                    float t = 0.14f + 0.17f * k, u = t + 0.11f;
                    Vector3 On(float v) => Vector3.Lerp(a, b, v) - Vector3.up * (0.96f * v * (1f - v));
                    PeakParts.Hanging(g, On(t), On(u), 0.7f + 0.4f * U(k, 3, 631), k % 3 == 0 ? PeakParts.Cloth : PeakParts.Grey, k, 0.05f);
                }
            });
        foreach (var (x, y, z) in new[] { (86.9f, 1.8f, 57.6f), (92.6f, 5.4f, 63.4f), (117.2f, 1.8f, 53.4f), (86f, 9.7f, 74.9f), (70.6f, 1.8f, 55.6f) }) put("a lamp", new Vector3(x, y, z), at =>
        {
            PeakParts.Pole(g, at - Vector3.up * 0.3f, at + Vector3.up * 2.7f, 0.06f, PeakParts.Timber);
            PeakParts.Beam(r, at + Vector3.up * 2.6f, at + new Vector3(0f, 2.6f, -0.6f), 0.06f, 0.06f, PeakParts.Dark);
            PeakParts.Lamp(r, g, at + new Vector3(0f, 2.05f, -0.55f), 1.15f);
        });
        for (int k = 0; k < 46; k++)
        {
            float x = 59f + 62f * U(k, 1, 641), z = 57f + 36f * U(k, 2, 642), y = WayUpRock.Floor(x, z, 30f, 34f);
            if (float.IsNaN(y) || WayUpLine.Off(x, z, out _, out _) < 2.4f || WayUp.Buildings.Any(h => Mathf.Abs(h.at.x - x) < h.wide * 0.5f + 0.7f && Mathf.Abs(h.at.y - z) < h.deep * 0.5f + 0.7f) || WayUp.Lanes.Any(l => Mathf.Abs(l.line[0].z - z) < l.half + 0.5f && Mathf.Abs(l.line[0].y - y) < 1f)) continue;
            int kind = k % 5;
            again($"ferns#{kind}", new Vector3(x, y, z), 360f * U(k, 3, 643), () => Ferns(kind));
        }
    }

    static void Boat(int n)
    {
        const float half = 3.1f;
        Vector3 Rib(float a, float t)
        {
            float u = 2f * t - 1f, wide = 1.05f * Mathf.Sqrt(Mathf.Max(0f, 1f - Mathf.Pow(Mathf.Abs(u), 2.6f))), s = a * Mathf.PI, up = 0.62f + 0.42f * u * u;
            return new Vector3(half * u, up - (up + 0.24f) * Mathf.Sin(s), wide * Mathf.Cos(s));
        }
        g.Sheet(8, 12, (i, j) => Rib(i / 8f, j / 12f), (i, _) => i is 0 or 7 ? PeakParts.Pale : PeakParts.Dark);
        g.Sheet(8, 12, (i, j) => Rib(i / 8f, j / 12f) + Vector3.up * 0.03f, (_, _) => PeakParts.Board, false, true);
        foreach (float x in new[] { -1.3f, 0.2f, 1.6f }) Block(PeakParts.Board, new Vector3(x, 0.4f, 0f), new Vector3(0.26f, 0.04f, 1.75f), Quaternion.identity);
        if (n != 1) for (int k = 0; k < 9; k++) Block(PeakParts.Slate, new Vector3(-0.8f + 0.09f * k, 0.26f, 0f), new Vector3(0.05f, 0.42f, 0.8f), Quaternion.Euler(0f, 0f, 16f));
        PeakParts.Pole(g, new Vector3(-2f, 0.62f, 0.5f), new Vector3(2.2f, 0.7f, 0.2f), 0.03f, PeakParts.Pale);
    }

    static void TownAbove(Action<string, Vector3, Action<Vector3>> put)
    {
        float Face(float x, float y)
        {
            float z = 668f;
            while (z < 930f && WayUpRock.Rock(new Vector3(x, y, z)) <= 0f) z += 1f;
            return z;
        }
        for (int row = 0; row < 5; row++)
        {
            float y = WayUp.Town.y - 32f + 16f * row, x = 1094f + 9f * row + 9f * U(row, 1, 661), end = 1214f + 6f * row - 16f * U(row, 2, 661);
            Vector3? was = null;
            for (int k = 0; x < end; k++)
            {
                int own = row * 31 + k;
                float wide = 6.5f + 4.5f * U(own, 3, 653), z = Face(x, y), high = 4.2f + 2.4f * U(own, 4, 654), lift = 5f * (U(own, 7, 657) - 0.5f);
                var at = new Vector3(x, y + lift, z);
                x += wide + (U(own, 8, 658) < 0.24f ? 9f : 1.2f);
                if (z > 900f) continue;
                if (was is { } w && (at - w).magnitude < 26f)
                {
                    var from = w;
                    put("the galleries above", (from + at) * 0.5f, _ =>
                    {
                        Vector3 a = from - Vector3.forward * 5.8f, b = at - Vector3.forward * 5.8f;
                        PeakParts.Beam(r, a, b, 1.6f, 0.2f, PeakParts.Board);
                        PeakParts.Beam(r, a + new Vector3(0f, 1.05f, -0.8f), b + new Vector3(0f, 1.05f, -0.8f), 0.1f, 0.1f, PeakParts.Dark);
                        foreach (float t in new[] { 0.2f, 0.5f, 0.8f }) PeakParts.Beam(r, Vector3.Lerp(a, b, t), Vector3.Lerp(from, at, t) + new Vector3(0f, -5.5f, 1.5f), 0.26f, 0.26f, PeakParts.Dark);
                    });
                }
                was = at;
                put("the town above", at, _ => Hangs(at, wide, high, own));
            }
        }
    }

    static void Hangs(Vector3 at, float wide, float high, int own)
    {
        const float deep = 6f;
        var mid = at + new Vector3(0f, high * 0.5f, -2.2f);
        Block((own * 7 % 5) switch { 0 or 3 => PeakParts.Cloth, 1 => PeakParts.Pale, 2 => PeakParts.Stone, _ => PeakParts.Board }, mid, new Vector3(wide, high, deep), Quaternion.identity);
        foreach (float s in new[] { -1f, 1f }) Block(own % 2 == 0 ? PeakParts.Slated : PeakParts.Slate, mid + new Vector3(0f, high * 0.5f + 0.95f, s * 1.75f), new Vector3(wide + 1.5f, 0.34f, 4.3f), Quaternion.Euler(s * 29f, 0f, 0f));
        for (int k = 0; k < 2; k++) Block(U(own, 9 + k, 659) < 0.55f ? CityLooks.OiledLamp : PeakParts.Dark, mid + new Vector3(wide * (k - 0.5f) * 0.5f, 0.2f, -deep * 0.5f - 0.06f), new Vector3(1.1f, 1.3f, 0.12f), Quaternion.identity);
        foreach (float s in new[] { -0.46f, 0f, 0.46f }) PeakParts.Beam(r, mid + new Vector3(s * wide, -high * 0.5f, -deep * 0.48f), at + new Vector3(s * wide, -8.5f, 2.5f), 0.4f, 0.4f, PeakParts.Dark);
        Block(PeakParts.Board, mid + new Vector3(0f, -high * 0.5f - 0.12f, -0.8f), new Vector3(wide + 1.6f, 0.3f, deep + 2f), Quaternion.identity);
        if (own % 4 == 1) PeakParts.Hanging(g, mid + new Vector3(-wide * 0.5f, high * 0.1f, -deep * 0.5f - 0.7f), mid + new Vector3(wide * 0.1f, high * 0.1f, -deep * 0.5f - 0.7f), 3.6f, own % 8 == 1 ? PeakParts.Blue : PeakParts.Cloth, own, 0.3f);
    }
}
