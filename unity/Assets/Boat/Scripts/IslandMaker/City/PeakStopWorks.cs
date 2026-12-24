using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static WayUpLooks;

// What stands at the harbour in the rain and at the two landings of the lift (PeakStops), as building kit recipe pieces in each stop's own metres: the frames the basket's and the barrel's ropes are made fast to at a foot and hang from at a head, with their wheels; the low stage one steps over, the planks out over the edge; the steps between the harbour's shelves and the walls that hold them; and at a landing its kerb, its rope at the hip, its cistern, its kettle on the embers, its bench and what waits to go up (PeakLandingWorks). The harbour's quay, boats, washing and lamps are the way up's own (WayUpHarbour).
public static class PeakStopWorks
{
    const float Frame = 5.6f, Step = 0.18f;

    static readonly object one = new();

    public static List<(KitRecipe recipe, Vector3 corner, float turn)> Pieces(PeakStop stop)
    {
        if (stop.run >= 0) return PeakStairWorks.Pieces(stop);
        lock (one)
        {
            var all = new List<(KitRecipe, Vector3, float)>();
            var kept = new Dictionary<string, KitRecipe>();
            KitRecipe New(string name) => new(stop.key, name, BuildingRole.Street, true, 1f, 1f, 1);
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
            Lifts(stop, Put);
            if (stop.key == PeakStops.HarbourKey) Harbour(stop, Put, Again);
            else Landing(stop, Put, Again);
            return all;
        }
    }

    static void Lifts(PeakStop stop, WayUpPut put)
    {
        var way = Array.FindIndex(PeakStops.All, s => s.key == stop.key);
        if (way > 0) Head(stop, PeakPitch.All[way - 1], put);
        Foot(stop, PeakPitch.All[way], put);
    }

    static void Head(PeakStop stop, PeakPitch p, WayUpPut put)
    {
        Vector3 basket = stop.Here(p.head), barrel = stop.Here(p.barrelHead), into = new(p.open.x, 0f, p.open.y);
        put("the wheel's frame", basket, (r, g, _) => Hung(r, g, basket, barrel, into, 1.9f));
        put("the stage at the edge", basket + into * 2.4f, (r, _, _) =>
        {
            var side = new Vector3(into.z, 0f, -into.x);
            for (int k = 0; k < 9; k++) Block(r, k % 3 == 0 ? PeakParts.Pale : PeakParts.Board, basket + into * (1.24f + 0.29f * k) - Vector3.up * 0.04f, new Vector3(3f, 0.08f, 0.26f), Quaternion.LookRotation(into, Vector3.up));
            foreach (float s in new[] { -1.2f, 1.2f }) PeakParts.Beam(r, basket + into * 1.2f + side * s - Vector3.up * 0.18f, basket + into * 5f + side * s - Vector3.up * 0.18f, 0.18f, 0.2f, PeakParts.Dark);
        });
    }

    static void Foot(PeakStop stop, PeakPitch p, WayUpPut put)
    {
        Vector3 basket = stop.Here(p.foot), barrel = stop.Here(p.barrelFoot), into = new(p.open.x, 0f, p.open.y);
        put("the foot's frame", basket, (r, g, _) => Hung(r, g, basket, barrel, -into, 1.7f));
        put("the basket's stage", basket, (r, g, _) =>
        {
            for (int k = 0; k < 3; k++) Block(r, k == 1 ? PeakParts.Pale : PeakParts.Board, basket + into * (1.3f + 0.3f * k) - Vector3.up * 0.06f, new Vector3(2.3f, 0.12f, 0.28f), Quaternion.LookRotation(into, Vector3.up));
            PeakParts.Lamp(r, g, basket + into * 1.5f + new Vector3(into.z, 0f, -into.x) * 2f + Vector3.up * 2.2f, 1.2f);
            PeakParts.Pole(g, basket + into * 1.5f + new Vector3(into.z, 0f, -into.x) * 2.3f - Vector3.up * 0.4f, basket + into * 1.5f + new Vector3(into.z, 0f, -into.x) * 2.2f + Vector3.up * 2.5f, 0.06f, PeakParts.Timber);
        });
    }

    static void Hung(KitRecipe r, Grown g, Vector3 basket, Vector3 barrel, Vector3 behind, float back)
    {
        Vector3 along = barrel - basket;
        along.y = 0f;
        along = along.normalized;
        Vector3 a = basket - along * 1.9f, b = barrel + along * 1.6f;
        foreach (var post in new[] { a, Vector3.Lerp(basket, barrel, 0.5f), b })
        {
            Vector3 foot = post + behind * back - Vector3.up * 1.6f, top = post + Vector3.up * Frame;
            PeakParts.Beam(r, foot, top, 0.26f, 0.26f);
            PeakParts.Beam(r, post + behind * (back + 2.4f) - Vector3.up * 1.2f, Vector3.Lerp(foot, top, 0.82f), 0.17f, 0.17f, PeakParts.Dark);
        }
        PeakParts.Beam(r, a + Vector3.up * Frame - along * 0.4f, b + Vector3.up * Frame + along * 0.4f, 0.28f, 0.3f, PeakParts.Dark);
        foreach (var (at, hangs) in new[] { (basket, PeakPitch.HangsUnder), (barrel, PeakPitch.BarrelUnder) }) Wheel(r, g, at, hangs, behind);
    }

    static void Wheel(KitRecipe r, Grown g, Vector3 at, float hangs, Vector3 behind)
    {
        const float round = 0.62f;
        var axle = at + Vector3.up * (Frame - 0.9f);
        const int n = 12;
        for (int k = 0; k < n; k++)
        {
            float a = 2f * Mathf.PI * k / n, b = 2f * Mathf.PI * (k + 1) / n;
            Vector3 P(float t) => axle + (behind * Mathf.Cos(t) + Vector3.up * Mathf.Sin(t)) * round;
            PeakParts.Beam(r, P(a), P(b), 0.16f, 0.09f, PeakParts.Pale);
            if (k % 2 == 0) PeakParts.Beam(r, axle, P(a), 0.05f, 0.05f, PeakParts.Dark);
        }
        foreach (float s in new[] { -0.16f, 0.16f }) PeakParts.Beam(r, axle + Vector3.Cross(behind, Vector3.up) * s, axle + Vector3.Cross(behind, Vector3.up) * s + Vector3.up * 0.95f, 0.08f, 0.1f, PeakParts.Timber);
        PeakParts.Line(g, at + Vector3.up * hangs, axle - Vector3.up * round, 0f, 0.05f);
    }

    static void Harbour(PeakStop stop, WayUpPut put, WayUpAgain again)
    {
        var ground = new PeakStopGround(stop);
        WayUpHarbour.Laid(put, (name, at, turn, draw) =>
        {
            if (name.StartsWith("ferns")) at.y = ground.Height(at.x, at.z);
            again(name, at, turn, draw);
        });
        Stairs(put, new Vector3(84f, 1.8f, 55.6f), new Vector3(84f, 5.4f, 62.9f), 1.35f);
        Stairs(put, new Vector3(89.6f, 5.4f, 66.4f), new Vector3(89.6f, 9.7f, 74f), 1.2f);
        Walled(put, 57f, 126f, 62.6f, 1.6f, 5.3f, (82.5f, 85.5f));
        Walled(put, 60f, 122f, 73.4f, 5.2f, 9.6f, (88.3f, 90.9f));
        Wood(stop, ground, again);
    }

    static void Stairs(WayUpPut put, Vector3 low, Vector3 high, float half)
    {
        int n = Mathf.RoundToInt((high.y - low.y) / Step);
        float rise = (high.y - low.y) / n, tread = (high.z - low.z) / n;
        put("steps", (low + high) * 0.5f, (r, _, _) =>
        {
            for (int k = 0; k < n; k++)
            {
                float top = low.y + rise * (k + 1), deep = Mathf.Min(top - low.y + 0.3f, 1.1f);
                Block(r, U(k, 1, 701) switch { < 0.5f => WayUpLooks.Step, < 0.8f => StepDark, _ => StepPale }, new Vector3(low.x + 0.05f * (U(k, 2, 701) - 0.5f), top - deep * 0.5f, low.z + tread * (k + 0.5f)), new Vector3(half * 2f + 0.16f * U(k, 3, 701), deep, tread * 1.12f), Quaternion.Euler(0f, 1.6f * (U(k, 4, 701) - 0.5f), 0f));
            }
        });
    }

    static void Walled(WayUpPut put, float x0, float x1, float z, float low, float high, (float from, float to) gap)
    {
        const float each = 11f;
        for (float x = x0; x < x1; x += each)
        {
            float from = x, to = Mathf.Min(x1, x + each);
            put("the shelf's wall", new Vector3((from + to) * 0.5f, low, z), (r, _, _) =>
            {
                int rows = Mathf.CeilToInt((high - low) / 0.52f);
                for (int row = 0; row < rows; row++) Course(r, from, to, new Vector3(0f, low, z), (high - low) / rows, row, gap);
            });
        }
    }

    static void Course(KitRecipe r, float from, float to, Vector3 foot, float tall, int row, (float from, float to) gap)
    {
        for (float at = from - 0.6f * (row % 2); at < to;)
        {
            int k = Mathf.RoundToInt(at * 19f) + row * 977;
            float wide = 0.8f + 0.9f * U(k, 1, 711), mid = at + wide * 0.5f;
            at += wide;
            if (mid > gap.from && mid < gap.to) continue;
            Block(r, U(k, 2, 711) switch { < 0.45f => WayUpLooks.Step, < 0.8f => StepDark, _ => PeakParts.Rubble }, new Vector3(mid, foot.y + 0.24f + tall * row, foot.z - 0.12f + 0.04f * row + 0.08f * U(k, 3, 711)), new Vector3(wide - 0.03f, tall - 0.02f, 0.7f), Quaternion.Euler(0f, 2.4f * (U(k, 4, 711) - 0.5f), 0f));
        }
    }

    static void Wood(PeakStop stop, PeakStopGround ground, WayUpAgain again)
    {
        const float each = 7.5f;
        int n = Mathf.FloorToInt((stop.seat.size - 24f) / each);
        for (int j = 0; j < n; j++)
            for (int i = 0; i < n; i++)
            {
                float x = 12f + each * (i + 0.5f + 0.7f * (U(i, j, 721) - 0.5f)), z = 12f + each * (j + 0.5f + 0.7f * (U(i, j, 722) - 0.5f)), y = ground.Height(x, z);
                if (y < 6f || U(i, j, 723) > 0.62f || stop.seat.shelves.Any(s => s.Off(stop.seat.corner.x + x, stop.seat.corner.y + z) < 3.5f)) continue;
                float slope = Mathf.Max(Mathf.Abs(ground.Height(x + 1f, z) - ground.Height(x - 1f, z)), Mathf.Abs(ground.Height(x, z + 1f) - ground.Height(x, z - 1f))) * 0.5f;
                if (slope > 2.1f || InTheBasketsWay(stop, x, z)) continue;
                int kind = (i * 7 + j * 3) % 4;
                again($"a tall tree#{kind}", new Vector3(x, y - 0.4f, z), 360f * U(i, j, 724), (r, g) => WayUpTrees.Tall(r, g, kind));
            }
    }

    static bool InTheBasketsWay(PeakStop stop, float x, float z)
    {
        var p = PeakPitch.All[0];
        Vector3 from = stop.Here(p.foot), way = p.head - p.foot;
        var flat = new Vector2(way.x, way.z).normalized;
        var off = new Vector2(x - from.x, z - from.z);
        return Vector2.Dot(off, flat) > -6f && Mathf.Abs(off.x * flat.y - off.y * flat.x) < 13f;
    }

    static void Landing(PeakStop stop, WayUpPut put, WayUpAgain again)
    {
        int way = Array.FindIndex(PeakStops.All, s => s.key == stop.key), dark = way - 1;
        float half = stop.seat.size * 0.5f, y = stop.begins.Value.stand.y;
        Vector3 At(float x, float z) => new(half + x, y, half + z);
        Vector3 head = stop.Here(PeakPitch.All[way - 1].head) - At(0f, 0f), barrel = stop.Here(PeakPitch.All[way - 1].barrelHead) - At(0f, 0f);
        var ends = PeakStair.Legs.SelectMany(l => new[] { l[0].at, l[^1].at }).Select(p => new Vector3(p.x - stop.seat.corner.x - half, 0f, p.z - stop.seat.corner.y - half)).ToArray();
        for (int part = 0; part < 6; part++)
        {
            int from = part * 9;
            put("the landing's kerb", At(12f * Mathf.Cos((from + 4.5f) * Mathf.PI / 27f), 12f * Mathf.Sin((from + 4.5f) * Mathf.PI / 27f)), (r, g, _) =>
            {
                for (int k = from; k < from + 9; k++) Kerb(r, g, At(0f, 0f), k, head, barrel, ends);
            });
        }
        put("the cistern", At(-9.9f, -4.2f), (r, g, at) =>
        {
            foreach (var (x, z, wide, deep) in new[] { (-1f, 0f, 0.3f, 2.3f), (1f, 0f, 0.3f, 2.3f), (0f, -1f, 2.3f, 0.3f), (0f, 1f, 2.3f, 0.3f) }) Block(r, x * z == 0f && x < 0f ? StepDark : WayUpLooks.Step, at + new Vector3(x, 0.4f, z), new Vector3(wide, 0.95f, deep), Quaternion.identity);
            Block(r, CityLooks.FreshWater, at + Vector3.up * 0.62f, new Vector3(1.8f, 0.05f, 1.8f), Quaternion.identity);
            PeakLandingWorks.Catches(g, at);
        });
        PeakLandingWorks.Waits(put, At, stop.Here(PeakPitch.All[way].foot) - At(0f, 0f), dark);
        put("the kettle", At(7f, -0.6f), (r, g, at) =>
        {
            for (int k = 0; k < 7; k++) Block(r, k % 2 == 0 ? StepDark : WayUpLooks.Step, at + new Vector3(0.42f * Mathf.Cos(k * 0.9f), 0.08f, 0.42f * Mathf.Sin(k * 0.9f)), new Vector3(0.26f, 0.24f, 0.22f), Quaternion.Euler(0f, -51f * k, 0f));
            r.glows.Add(new KitSolid(SolidShape.Round, CityLooks.Ember, -1, at + Vector3.up * 0.08f, new Vector3(0.5f, 0.08f, 0.5f), Quaternion.identity, 0));
            for (int k = 0; k < 3; k++) PeakParts.Pole(g, at + new Vector3(0.6f * Mathf.Cos(k * 2.1f), 0f, 0.6f * Mathf.Sin(k * 2.1f)), at + Vector3.up * 1.25f, 0.025f, OldBark);
            g.Tube(new[] { at + Vector3.up * 0.38f, at + Vector3.up * 0.5f, at + Vector3.up * 0.66f }, t => 0.16f + 0.04f * Mathf.Sin(Mathf.PI * t), 9, (_, _) => Iron);
            PeakParts.Line(g, at + Vector3.up * 0.66f, at + Vector3.up * 1.2f, 0f, 0.012f);
        });
        put("the bench", At(1.6f, 6f), (r, _, at) =>
        {
            Block(r, StepPale, at + Vector3.up * 0.42f, new Vector3(2.4f, 0.14f, 0.5f), Quaternion.identity);
            foreach (float s in new[] { -0.9f, 0.9f }) Block(r, StepDark, at + new Vector3(s, 0.16f, 0f), new Vector3(0.3f, 0.42f, 0.42f), Quaternion.identity);
        });
        put("what waits to go up", At(-9.4f, 4f), (r, g, at) =>
        {
            for (int k = 0; k < 6; k++) PeakParts.Basket(g, at + new Vector3(0.72f * (k % 3) - 0.6f, 0f, 0.74f * (k / 3)), 0.55f + 0.2f * U(k, dark, 731), 11 * k + dark, k % 2 == 0 ? PeakParts.Cloth : null);
        });
        again("a barrel to spare", At(-10.6f, 0.4f), 20f, (r, g) => g.Tube(new[] { 0f, 0.3f, 0.85f, 1.4f, 1.65f }.Select(up => Vector3.up * up).ToArray(), t => 0.6f + 0.16f * Mathf.Sin(Mathf.PI * t), 13, (i, j) => j == 1 || j == 4 ? PeakParts.Rope : i % 3 == 0 ? PeakParts.Pale : PeakParts.Board));
        foreach (var (x, z) in new[] { (2.2f, 2.4f), (-6f, 6.6f) }) put("a lamp", At(x, z), (r, g, at) =>
        {
            PeakParts.Pole(g, at - Vector3.up * 0.3f, at + Vector3.up * 2.7f, 0.06f, PeakParts.Timber);
            PeakParts.Beam(r, at + Vector3.up * 2.6f, at + new Vector3(0f, 2.6f, -0.6f), 0.06f, 0.06f, PeakParts.Dark);
            PeakParts.Lamp(r, g, at + new Vector3(0f, 2.05f, -0.55f), 1.15f);
        });
    }

    static void Kerb(KitRecipe r, Grown g, Vector3 middle, int k, Vector3 head, Vector3 barrel, Vector3[] ends)
    {
        Vector3 On(float n, float round) => new(round * Mathf.Cos(n * Mathf.PI / 27f), 0f, round * Mathf.Sin(n * Mathf.PI / 27f));
        Vector3 at = On(k + 0.5f, PeakSeats.Landing - 0.25f), next = On(k + 1f, PeakSeats.Landing - 0.4f), was = On(k, PeakSeats.Landing - 0.4f);
        var turn = Quaternion.LookRotation(at.normalized, Vector3.up);
        for (int row = 0; row < 3; row++) Block(r, U(k, row, 741) switch { < 0.5f => WayUpLooks.Step, < 0.8f => StepDark, _ => StepPale }, middle + at * (1f + 0.004f * row) - Vector3.up * (0.2f + 0.5f * row), new Vector3(1.46f, 0.48f, 0.7f), turn * Quaternion.Euler(0f, 3f * (U(k, row, 742) - 0.5f), 0f));
        bool Open(Vector3 p, float wide) => (new Vector3(p.x, 0f, p.z) - new Vector3(head.x, 0f, head.z)).magnitude < wide || (new Vector3(p.x, 0f, p.z) - new Vector3(barrel.x, 0f, barrel.z)).magnitude < 2.4f || ends.Any(e => (new Vector3(p.x, 0f, p.z) - e).magnitude < 2.6f);
        if (at.z > 5f || Open(was, 3.3f) || Open(next, 3.3f)) return;
        PeakParts.Pole(g, middle + was - Vector3.up * 0.4f, middle + was + Vector3.up * 1.1f, 0.05f, PeakParts.Timber);
        PeakParts.Pole(g, middle + next - Vector3.up * 0.4f, middle + next + Vector3.up * 1.1f, 0.05f, PeakParts.Timber);
        foreach (float up in new[] { 0.6f, 1.02f }) PeakParts.Line(g, middle + was + Vector3.up * up, middle + next + Vector3.up * up, 0.04f, 0.03f);
    }
}
