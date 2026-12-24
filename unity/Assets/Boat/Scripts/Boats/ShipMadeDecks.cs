using System;
using System.Collections.Generic;
using UnityEngine;

// The open decks of the ship made as a home (ShipMade): each deck's boards laid lengthwise and worn pale where feet go (gangway to hatch, hatch to cabin and stern room, foot of each stair, round the wheel), her stairs and hatch at the plan's own places, her rails with their gap at the gangway, the breaks of her castles with their doors, pin rails with coiled lines, lanterns at the stern, the gangway and the doors; and at the wheel what a helmsman needs at hand: the compass in its lit box, the sand glass, the bell, the lead line, a mug, a stool, the chart's lectern.
public static class ShipMadeDecks
{
    const string Board = CityLooks.ShipBoard, Trodden = CityLooks.ShipTrodden, OldBoard = CityLooks.OldPlank, Tar = CityLooks.ShipTar, Oak = CityLooks.ShipOak, Dark = CityLooks.ShipOakDark, Pale = CityLooks.ShipOakPale, Grey = CityLooks.ShipGrey, GreyDark = CityLooks.ShipGreyDark, Cream = CityLooks.ShipCream, Orange = CityLooks.BillOrange, Beam = CityLooks.ShipBeam, Iron = CityLooks.Soot;

    public static readonly Vector3[] MainWay =
    {
        new(3f, 0f, ShipPlan.GangwayPort), new(1.2f, 0f, ShipPlan.GangwayPort), new(-1.2f, 0f, ShipPlan.GangwayPort), new(-3f, 0f, ShipPlan.GangwayPort),
    };

    public static float Trod(ShipPlan.Deck deck, float x, float z)
    {
        float Near(float ax, float az, float bx, float bz)
        {
            var a = new Vector2(ax, az);
            var ab = new Vector2(bx, bz) - a;
            float t = Mathf.Clamp01(Vector2.Dot(new Vector2(x, z) - a, ab) / Mathf.Max(1e-4f, ab.sqrMagnitude));
            return (new Vector2(x, z) - a - ab * t).magnitude;
        }
        float off = 9f;
        void Way(float ax, float az, float bx, float bz) => off = Mathf.Min(off, Near(ax, az, bx, bz));
        if (deck == ShipPlan.Deck.Main)
        {
            Way(-3.3f, ShipPlan.GangwayPort, 3.3f, ShipPlan.GangwayPort);
            foreach (float s in new[] { -1f, 1f })
            {
                Way(s * 1.2f, -4.6f, s * 1.2f, 6.9f);
                Way(s * 1.2f, 6.9f, 0f, 8.4f);
                Way(s * 1.2f, -4.6f, 0f, -8.5f);
                Way(s * 1.2f, -4.6f, 0f, -4.4f);
                Way(s * 1.85f, -4.7f, s * 1.2f, -4.2f);
                Way(s * 1.85f, 5.3f, s * 1.2f, 4.6f);
            }
        }
        else if (deck == ShipPlan.Deck.Wheel)
        {
            Way(0f, -11.65f, 0f, -11.9f);
            foreach (float s in new[] { -1f, 1f }) Way(s * 1.85f, -8.6f, s * 0.7f, -11.4f);
            Way(0.4f, -11.6f, 1.3f, -11.2f);
        }
        else if (deck == ShipPlan.Deck.Fore) foreach (float s in new[] { -1f, 1f }) Way(s * 1.85f, 8.5f, 0f, 11.3f);
        else if (deck == ShipPlan.Deck.Lower)
        {
            foreach (float s in new[] { -1f, 1f }) Way(s * 1.15f, -6.8f, s * 1.15f, 6.6f);
            Way(-1.15f, -0.9f, 1.15f, -0.9f);
        }
        return off;
    }

    public static void Boards(ShipWright w, ShipDress d, string name, float from, float to, bool under, ShipPlan.Box? grating = null)
    {
        ShipParts.Floor f = null;
        foreach (var o in ShipParts.Floors) if (o.name == name) f = o;
        var holes = new List<ShipPlan.Box>(f.holes);
        if (grating is { } open) holes.Add(open);
        const float pitch = ShipParts.BoardPitch;
        int lanes = 18;
        float narrowest = float.MaxValue;
        for (float z = from; z <= to; z += 0.25f) narrowest = Mathf.Min(narrowest, f.HalfAt(z) - 0.02f);
        for (int lane = -lanes; lane < lanes; lane++)
        {
            float x0 = lane * pitch + 0.006f, x1 = (lane + 1) * pitch - 0.006f, inner = Mathf.Min(Mathf.Abs(x0), Mathf.Abs(x1));
            float third = f.deck == ShipPlan.Deck.Main ? 1.5f : 1.2f, plank = 3f * third, joint = Mathf.Max(Mathf.Abs(x0), Mathf.Abs(x1)) < narrowest ? plank : third, butt = plank * ShipWright.U(lane + 40, 51), start = Mathf.Floor((from - butt) / joint) * joint + butt;
            for (float a = start; a < to; a += joint)
            {
                float z0 = Mathf.Max(a, from), z1 = Mathf.Min(a + joint, to);
                float again = float.NaN;
                foreach (var h in holes)
                {
                    if (x1 <= h.xMin || x0 >= h.xMax) continue;
                    if (z0 >= h.zMin && z1 <= h.zMax) z1 = z0;
                    else if (z0 < h.zMin && z1 > h.zMin)
                    {
                        if (z1 > h.zMax) again = h.zMax;
                        z1 = h.zMin;
                    }
                    else if (z0 < h.zMax && z1 > h.zMax) z0 = h.zMax;
                }
                if (z1 - z0 < 0.02f) continue;
                if (!float.IsNaN(again)) a = again - joint;
                float h0 = f.HalfAt(z0) + (under ? 0.06f : -0.02f), h1 = f.HalfAt(z1) + (under ? 0.06f : -0.02f);
                if (inner >= Mathf.Max(h0, h1)) continue;
                float mx = (x0 + x1) * 0.5f, mz = (z0 + z1) * 0.5f;
                int along = Mathf.FloorToInt((mz - butt) / plank), key = (lane + 30) * 37 + along + 9;
                float u = ShipWright.U(key, 52), worn = d.Worn ? Trod(f.deck, mx, Mathf.Clamp((along + 0.5f) * plank + butt, from + 0.4f, to - 0.4f)) + 0.35f * (u - 0.5f) : 9f;
                string look = under ? Pale : (d.Worn ? worn < 0.42f : u < 0.25f) ? CityLooks.DeckWoodTrod : CityLooks.DeckWood;
                float y = f.y - (under ? ShipParts.BoardThick : 0.004f * ShipWright.U(key, 53));
                Vector3 P(float x, float half, float z) => new(Mathf.Clamp(x, -half, half), y, z);
                w.Quad(look, P(x0, h0, z0), P(x0, h1, z1), P(x1, h1, z1), P(x1, h0, z0), ShipWright.Uv(look, key, z0, 0f), ShipWright.Uv(look, key, z1, 0f), ShipWright.Uv(look, key, z1, 1f), ShipWright.Uv(look, key, z0, 1f), under ? Vector3.down : Vector3.up);
            }
        }
        if (under)
        {
            for (float a = from; a < to - 0.01f; a += 1.7f)
            {
                float b = Mathf.Min(to, a + 1.7f), ha = f.HalfAt(a) + 0.07f, hb = f.HalfAt(b) + 0.07f;
                foreach (var (l, r) in Spans(holes, a, b, ha, hb)) w.Flat(Tar, new Vector3(l, f.y - 0.045f, a), new Vector3(l, f.y - 0.045f, b), new Vector3(r, f.y - 0.045f, b), new Vector3(r, f.y - 0.045f, a), Vector3.down, 2);
            }
            return;
        }
        for (float a = from, b; a < to - 0.01f; a = b)
        {
            b = Mathf.Min(to, a + 1.5f);
            foreach (var h in holes) foreach (float e in new[] { h.zMin, h.zMax }) if (e > a + 0.01f && e < b) b = e;
            float ha = f.HalfAt(a) - 0.01f, hb = f.HalfAt(b) - 0.01f;
            foreach (var (l, r) in Spans(holes, a, b, ha, hb)) w.Quad(Tar, new Vector3(l, f.y - 0.03f, a), new Vector3(l, f.y - 0.03f, b), new Vector3(r, f.y - 0.03f, b), new Vector3(r, f.y - 0.03f, a), Vector2.one * 0.5f, Vector2.one * 0.5f, Vector2.one * 0.5f, Vector2.one * 0.5f, Vector3.up);
        }
        foreach (float side in new[] { -1f, 1f })
        {
            var path = new List<Vector3>();
            int n = Mathf.CeilToInt((to - from) / 1.2f);
            for (int i = 0; i <= n; i++)
            {
                float z = Mathf.Lerp(from, to, i / (float)n);
                path.Add(new Vector3(side * (f.HalfAt(z) - 0.12f), f.y + 0.01f, z));
            }
            w.Bent(Dark, path, _ => 0.26f, _ => 0.07f, Vector3.up, false, path.ConvertAll(_ => new Vector3(side, -1f, 0f)));
        }
    }

    static IEnumerable<(float, float)> Spans(List<ShipPlan.Box> holes, float a, float b, float ha, float hb)
    {
        float half = Mathf.Min(ha, hb);
        foreach (var h in holes)
            if (h.zMin < b - 0.005f && h.zMax > a + 0.005f)
            {
                yield return (-half, h.xMin);
                yield return (h.xMax, half);
                yield break;
            }
        yield return (-half, half);
    }

    public static void Lay(ShipWright w, ShipDress d)
    {
        Boards(w, d, "main deck", ShipPlan.Break, ShipPlan.Forecastle, false);
        Boards(w, d, "wheel deck", ShipPlan.Stern + ShipPlan.Wall, ShipPlan.Break, false);
        Boards(w, d, "fore deck", ShipPlan.Forecastle, ShipPlan.ForeDeckEnd, false);
        Bulwarks(w, d);
        Rails(w, d);
        Stairs(w, d);
        Breaks(w, d);
        PinRails(w, d);
        Helm(w, d);
        Lamps(w, d);
        ForeDeck(w, d);
        ShipMadeThings.OnDeck(w, d);
    }

    internal static void Bulwarks(ShipWright w, ShipDress d)
    {
        foreach (float side in new[] { -1f, 1f })
            foreach (var (from, to, floor) in new[] { (ShipPlan.Stern + 0.1f, ShipPlan.Break, ShipPlan.WheelDeck), (ShipPlan.Break, ShipPlan.Forecastle, ShipPlan.MainDeck), (ShipPlan.Forecastle, 13.4f, ShipPlan.ForeDeck) })
            {
                int n = Mathf.CeilToInt((to - from) / 1.2f);
                for (int i = 0; i < n; i++)
                {
                    float a = Mathf.Lerp(from, to, i / (float)n), b = Mathf.Lerp(from, to, (i + 1) / (float)n);
                    int rows = Mathf.Max(1, Mathf.RoundToInt((ShipParts.SideTop(a) - floor) / 0.24f));
                    for (int j = 0; j < rows; j++)
                    {
                        Vector3 P(float z, float f) => new(side * (ShipParts.Half(z) - 0.1f), Mathf.Lerp(floor, ShipParts.SideTop(z), f), z);
                        float f0 = j / (float)rows, f1 = (j + 0.95f) / rows;
                        int key = 5000 + j * 13 + i / 3 + (side > 0f ? 400 : 0);
                        string look = floor == ShipPlan.MainDeck ? j == rows - 1 ? Cream : Oak : GreyDark;
                        w.Quad(look, P(a, f0), P(b, f0), P(b, f1), P(a, f1), ShipWright.Uv(look, key, a, 0f), ShipWright.Uv(look, key, b, 0f), ShipWright.Uv(look, key, b, 1f), ShipWright.Uv(look, key, a, 1f), Vector3.left * side);
                    }
                    if (i > 0) w.Timber(Beam, new Vector3(side * (ShipParts.Half(a) - 0.15f), floor, a), new Vector3(side * (ShipParts.Half(a) - 0.12f), ShipParts.SideTop(a), a), 0.11f, 0.1f, Vector3.right, false);
                }
            }
    }

    static bool AtGangway(float z) => Mathf.Abs(z - ShipPlan.GangwayPort) < ShipPlan.GangwayPortHalf;

    internal static void Rails(ShipWright w, ShipDress d)
    {
        foreach (float side in new[] { -1f, 1f })
            foreach (var (from, to) in new[] { (ShipPlan.Stern + 0.06f, ShipPlan.Break), (ShipPlan.Break, ShipPlan.GangwayPort - ShipPlan.GangwayPortHalf), (ShipPlan.GangwayPort + ShipPlan.GangwayPortHalf, ShipPlan.Forecastle), (ShipPlan.Forecastle, ShipPlan.Bow - 0.45f) })
            {
                Vector3 At(float z, float up) => new(side * (ShipParts.Half(z) - 0.05f), ShipParts.SideTop(z) + up, z);
                int n = Mathf.Max(2, Mathf.CeilToInt((to - from) / 1.1f));
                var cap = new List<Vector3>();
                var rail = new List<Vector3>();
                for (int i = 0; i <= n; i++)
                {
                    float z = Mathf.Lerp(from, to, i / (float)n);
                    cap.Add(At(z, 0.03f));
                    rail.Add(At(z, ShipParts.PostHigh));
                }
                w.Bent(d.Worn ? Trodden : Pale, cap, _ => 0.2f, _ => 0.06f, Vector3.up);
                w.Bent(d.Worn ? Trodden : Pale, rail, _ => 0.12f, _ => 0.08f, Vector3.up);
                int posts = Mathf.CeilToInt((to - from) / 0.72f);
                for (int k = 0; k <= posts; k++)
                {
                    float z = Mathf.Lerp(from + 0.06f, to - 0.06f, k / (float)posts);
                    bool end = k == 0 || k == posts;
                    if (end) w.Box(Cream, At(z, ShipParts.PostHigh * 0.5f + 0.08f), new Vector3(0.12f, ShipParts.PostHigh + 0.1f, 0.12f));
                    else w.Turned(k % 4 == 2 ? Grey : Cream, At(z, 0.05f), ShipParts.PostHigh - 0.08f, 0.08f, 4);
                }
            }
        foreach (float side in new[] { -1f, 1f })
        {
            float z = ShipPlan.GangwayPort, y = ShipParts.SideTop(z), x = side * (ShipParts.Half(z) - 0.02f);
            w.Box(Trodden, new Vector3(x, y + 0.03f, z), new Vector3(0.3f, 0.06f, ShipPlan.GangwayPortHalf * 2f));
            foreach (float s in new[] { -1f, 1f })
            {
                var foot = new Vector3(x, y - 0.35f, z + s * (ShipPlan.GangwayPortHalf + 0.07f));
                w.Spar(Orange, new[] { foot, foot + Vector3.up * 1.25f }, _ => 0.065f, 7);
                w.g.Tube(new[] { foot + Vector3.up * 1.22f, foot + Vector3.up * 1.3f, foot + Vector3.up * 1.38f }, t => 0.095f * Mathf.Sin(Mathf.PI * (0.15f + 0.8f * t)), 8, (_, _) => Cream);
            }
            for (int k = 0; k < 3; k++) w.Box(Pale, new Vector3(side * (ShipParts.Half(z) + 0.12f), y - 0.35f - 0.38f * k, z), new Vector3(0.2f, 0.05f, 0.5f));
        }
        Across(w, ShipPlan.Break, ShipPlan.WheelDeck, ShipPlan.WheelStairs());
        Across(w, ShipPlan.Forecastle, ShipPlan.ForeDeck, ShipPlan.ForeStairs());
        float half = ShipParts.Half(ShipPlan.Stern) - 0.05f, top = ShipParts.CastleTop(ShipPlan.Stern);
        Run(w, new Vector3(-half, top, ShipPlan.Stern + 0.06f), new Vector3(half, top, ShipPlan.Stern + 0.06f), ShipParts.PostHigh, 0.5f);
        float front = ShipParts.Half(ShipPlan.ForeDeckEnd) - 0.05f, gap = ShipPlan.BowspritDiameter * 0.5f + 0.1f;
        foreach (float s in new[] { -1f, 1f }) Run(w, new Vector3(s * gap, ShipPlan.ForeDeck, ShipPlan.ForeDeckEnd), new Vector3(s * front, ShipPlan.ForeDeck, ShipPlan.ForeDeckEnd), ShipPlan.Rail, 0.3f);
        float hh = ShipPlan.HatchHalf + ShipParts.CoamingThick * 0.5f, hy = ShipPlan.MainDeck + ShipParts.CoamingHigh, up = ShipPlan.Rail - ShipParts.CoamingHigh;
        Run(w, new Vector3(-hh, hy, ShipPlan.HatchAft), new Vector3(-hh, hy, ShipPlan.HatchFore), up, 0.5f);
        Run(w, new Vector3(hh, hy, ShipPlan.HatchAft), new Vector3(hh, hy, ShipPlan.HatchFore), up, 0.5f);
        Run(w, new Vector3(-hh, hy, ShipPlan.HatchFore), new Vector3(hh, hy, ShipPlan.HatchFore), up, 0.4f);
        foreach (float s in new[] { -1f, 1f }) w.Box(Tar, new Vector3(s * hh, ShipPlan.MainDeck + ShipParts.CoamingHigh * 0.5f, (ShipPlan.HatchAft + ShipPlan.HatchFore) * 0.5f), new Vector3(ShipParts.CoamingThick, ShipParts.CoamingHigh, ShipPlan.HatchFore - ShipPlan.HatchAft));
        w.Box(Tar, new Vector3(0f, ShipPlan.MainDeck + ShipParts.CoamingHigh * 0.5f, ShipPlan.HatchFore + 0.05f), new Vector3(hh * 2f + 0.1f, ShipParts.CoamingHigh, ShipParts.CoamingThick));
        foreach (float s in new[] { -1f, 1f }) w.Flat(Oak, new Vector3(s * ShipPlan.HatchHalf, ShipPlan.MainDeck, ShipPlan.HatchAft), new Vector3(s * ShipPlan.HatchHalf, ShipPlan.MainDeck, ShipPlan.HatchFore), new Vector3(s * ShipPlan.HatchHalf, ShipPlan.MainDeck - ShipPlan.DeckThick, ShipPlan.HatchFore), new Vector3(s * ShipPlan.HatchHalf, ShipPlan.MainDeck - ShipPlan.DeckThick, ShipPlan.HatchAft), Vector3.left * s, 3);
        foreach (float z in new[] { ShipPlan.HatchAft, ShipPlan.HatchFore }) w.Flat(Oak, new Vector3(-ShipPlan.HatchHalf, ShipPlan.MainDeck, z), new Vector3(ShipPlan.HatchHalf, ShipPlan.MainDeck, z), new Vector3(ShipPlan.HatchHalf, ShipPlan.MainDeck - ShipPlan.DeckThick, z), new Vector3(-ShipPlan.HatchHalf, ShipPlan.MainDeck - ShipPlan.DeckThick, z), z < -3f ? Vector3.forward : Vector3.back, 4);
    }

    public static void Run(ShipWright w, Vector3 a, Vector3 b, float high, float every)
    {
        w.Timber(Trodden, a + Vector3.up * high, b + Vector3.up * high, 0.12f, 0.08f, Vector3.up);
        int n = Mathf.Max(1, Mathf.CeilToInt((b - a).magnitude / every));
        for (int k = 0; k <= n; k++)
        {
            var foot = Vector3.Lerp(a, b, k / (float)n);
            if (k == 0 || k == n) w.Timber(Cream, foot, foot + Vector3.up * (high + 0.1f), 0.11f, 0.11f, Vector3.forward);
            else w.Turned(k % 4 == 2 ? Grey : Cream, foot, high - 0.04f, 0.08f, 4);
        }
    }

    static void Across(ShipWright w, float z, float floor, IEnumerable<ShipPlan.Stair> stairs)
    {
        float half = ShipParts.Half(z) - 0.05f;
        var cuts = new List<(float from, float to)>();
        foreach (var s in stairs) cuts.Add((s.head.x - s.width * 0.5f, s.head.x + s.width * 0.5f));
        cuts.Sort((p, q) => p.from.CompareTo(q.from));
        float at = -half;
        foreach (var (from, to) in cuts)
        {
            Run(w, new Vector3(at, floor, z), new Vector3(from - 0.05f, floor, z), ShipPlan.Rail, 0.42f);
            at = to + 0.05f;
        }
        Run(w, new Vector3(at, floor, z), new Vector3(half, floor, z), ShipPlan.Rail, 0.42f);
        w.Box(Orange, new Vector3(0f, floor - 0.1f, z + (z < 0f ? 0.06f : -0.06f)), new Vector3(half * 2f, 0.2f, 0.12f));
        w.Box(Cream, new Vector3(0f, floor - 0.24f, z + (z < 0f ? 0.04f : -0.04f)), new Vector3(half * 2f, 0.07f, 0.1f));
    }

    public static void Stair(ShipWright w, ShipDress d, ShipPlan.Stair s)
    {
        var side = new Vector3(s.Way.z, 0f, -s.Way.x);
        for (int k = 0; k + 1 < s.risers; k++)
        {
            var t = s.Tread(k);
            w.Timber(d.Worn ? Trodden : Pale, t - side * s.width * 0.5f - Vector3.up * 0.025f + s.Way * 0.02f, t + side * s.width * 0.5f - Vector3.up * 0.025f + s.Way * 0.02f, s.Going + 0.04f, 0.05f, Vector3.up, false);
        }
        foreach (float k in new[] { -1f, 1f })
        {
            var off = side * (k * (s.width * 0.5f + 0.03f));
            w.Timber(Oak, s.foot + off + Vector3.up * 0.07f, s.head + off + Vector3.up * 0.03f, 0.06f, 0.26f, Vector3.up);
            if (s.below == ShipPlan.LowerDeckRoom)
            {
                w.Rope(s.foot + off + Vector3.up * 0.95f, s.head + off - Vector3.up * 0.15f, 0.06f, 0.045f, 4);
                continue;
            }
            Vector3 low = s.foot + off + Vector3.up * (s.Rise + ShipPlan.Rail), high = s.head + off + Vector3.up * ShipPlan.Rail;
            w.Spar(Trodden, low, high, 0.07f, 0.07f, 6);
            w.Timber(Cream, s.foot + off, low + Vector3.up * 0.08f, 0.09f, 0.09f, Vector3.forward);
            for (int i = 1; i < 4; i++)
            {
                var foot = Vector3.Lerp(s.foot + Vector3.up * s.Rise, s.head, i / 4f) + off;
                w.Turned(Cream, foot, ShipPlan.Rail - 0.02f, 0.075f, 4);
            }
        }
    }

    internal static void Stairs(ShipWright w, ShipDress d)
    {
        foreach (var s in ShipPlan.Stairs) if (s.below != ShipPlan.LowerDeckRoom) Stair(w, d, s);
    }

    internal static void Breaks(ShipWright w, ShipDress d)
    {
        foreach (var (z, floor, ceiling, way) in new[] { (ShipPlan.Break, ShipPlan.MainDeck, ShipPlan.WheelDeck - ShipPlan.DeckThick, 1f), (ShipPlan.Forecastle, ShipPlan.MainDeck, ShipPlan.ForeDeck - ShipPlan.DeckThick, -1f) })
        {
            float half = ShipParts.Half(z) - 0.12f, door = 0.45f, high = Mathf.Min(ShipPlan.DoorHigh, ceiling - floor);
            int n = 26;
            foreach (bool outer in new[] { true, false })
            {
                w.Within = !outer;
                float face = z + (outer ? way * 0.05f : -way * 0.03f);
                for (int k = 0; k < n; k++)
                {
                    float x0 = Mathf.Lerp(-half, half, k / (float)n), x1 = Mathf.Lerp(-half, half, (k + 1f) / n) - 0.012f;
                    void Part(float a, float b, float lo, float hi)
                    {
                        if (b - a < 0.01f || hi - lo < 0.02f) return;
                        if (!outer && hi == ceiling) hi += 0.17f;
                        int key = 6000 + k + (z > 0f ? 60 : 0);
                        string look = outer ? k % 7 == 3 ? Dark : Oak : k % 5 == 1 ? Pale : Oak;
                        w.Quad(look, new Vector3(a, lo, face), new Vector3(a, hi, face), new Vector3(b, hi, face), new Vector3(b, lo, face), ShipWright.Uv(look, key, lo, 0f), ShipWright.Uv(look, key, hi, 0f), ShipWright.Uv(look, key, hi, 1f), ShipWright.Uv(look, key, lo, 1f), Vector3.forward * (outer ? way : -way));
                    }
                    if (x1 <= -door || x0 >= door) Part(x0, x1, floor, ceiling);
                    else
                    {
                        Part(x0, Mathf.Min(x1, -door), floor, ceiling);
                        Part(Mathf.Max(x0, door), x1, floor, ceiling);
                        Part(Mathf.Max(x0, -door), Mathf.Min(x1, door), floor + high, ceiling);
                    }
                }
                w.Within = false;
            }
            foreach (float s in new[] { -1f, 1f }) w.Box(Cream, new Vector3(s * (door + 0.05f), floor + high * 0.5f, z), new Vector3(0.1f, high, 0.2f));
            w.Box(Cream, new Vector3(0f, floor + high + 0.03f, z + way * 0.03f), new Vector3(door * 2f + 0.3f, 0.1f, 0.22f));
            Leaf(w, new Vector3(way > 0f ? -door : door, floor, z + way * 0.1f), way, high);
            if (z > 0f) continue;
            foreach (float s in new[] { -1f, 1f }) w.Coil(new Vector3(s * 0.95f, floor, z + 0.45f), 0.26f, 3);
        }
    }

    static void Leaf(ShipWright w, Vector3 hinge, float way, float high)
    {
        var along = new Vector3(way > 0f ? -0.25f : 0.25f, 0f, way * 0.97f).normalized;
        for (int k = 0; k < 4; k++)
        {
            var a = hinge + along * (0.03f + 0.21f * k);
            w.Timber(k % 2 == 0 ? Grey : GreyDark, a + along * 0.1f + Vector3.up * 0.03f, a + along * 0.1f + Vector3.up * (high - 0.05f), 0.05f, 0.2f, along);
        }
        foreach (float y in new[] { 0.35f, high - 0.4f }) w.Timber(Tar, hinge + Vector3.up * y, hinge + along * 0.82f + Vector3.up * y, 0.08f, 0.1f, Vector3.up);
        w.g.Tube(new[] { hinge + along * 0.76f + new Vector3(0.05f, 1f, 0f), hinge + along * 0.76f + new Vector3(-0.05f, 1f, 0f) }, _ => 0.05f, 7, (_, _) => CityLooks.Copper);
    }

    internal static void PinRails(ShipWright w, ShipDress d)
    {
        foreach (var m in ShipPlan.Masts)
        {
            float y = ShipPlan.MainDeck + 0.95f, r = m.diameter * 0.5f + 0.16f;
            foreach (float z in new[] { -r, r })
            {
                w.Box(Oak, new Vector3(0f, y, m.z + z), new Vector3(r * 2f + 0.2f, 0.09f, 0.12f));
                for (int k = 0; k < 4; k++)
                {
                    float x = Mathf.Lerp(-r, r, (k + 0.5f) / 4f);
                    w.Rope(new Vector3(x, y - 0.17f, m.z + z), new Vector3(x, y + 0.17f, m.z + z), 0f, 0.045f, 1, Beam);
                    if (k % 2 == 0 || d.Worn) Hank(w, new Vector3(x, y - 0.02f, m.z + z * 1.2f), 0.34f + 0.1f * ShipWright.U(k + m.index * 5, 61));
                    w.Rope(new Vector3(x, y, m.z + z), new Vector3(x * 0.3f, m.yards[0].high - 0.4f, m.z + z * 0.55f), 0f, 0.02f, 1, null, 3);
                }
            }
            foreach (float x in new[] { -r, r }) foreach (float z in new[] { -r, r }) w.Timber(Oak, new Vector3(x, ShipPlan.MainDeck, m.z + z), new Vector3(x, y + 0.08f, m.z + z), 0.1f, 0.1f, Vector3.forward);
        }
        foreach (float side in new[] { -1f, 1f })
            for (float z = -4.2f; z < 5.6f; z += 1.05f)
                if (!AtGangway(z) && Mathf.Abs(z - ShipPlan.GangwayPort) > 0.7f && ShipWright.U(Mathf.RoundToInt(z * 10f), side > 0f ? 62 : 63) < (d.Worn ? 0.6f : 0.25f))
                    Hank(w, new Vector3(side * (ShipParts.Half(z) - 0.2f), ShipParts.SideTop(z) + 0.02f, z), 0.42f);
    }

    public static void Hank(ShipWright w, Vector3 top, float drop)
    {
        for (int k = 0; k < 2; k++)
        {
            float s = 0.055f + 0.02f * k;
            w.g.Tube(new[] { top, top + new Vector3(s * 0.4f, -drop * 0.3f, s), top + new Vector3(0f, -drop - 0.05f * k, s * 0.5f), top + new Vector3(-s * 0.4f, -drop * 0.3f, -s), top }, _ => 0.02f, 3, (_, _) => k == 0 ? CityLooks.Rope : CityLooks.OldRope, null, false);
        }
    }

    public static void Wheel(ShipWright w)
    {
        Vector3 hub = ShipPlan.Wheel - Vector3.forward * 0.05f;
        float r = ShipPlan.WheelDiameter * 0.5f;
        var rim = new List<Vector3>();
        for (int k = 0; k <= 24; k++)
        {
            float a = 2f * Mathf.PI * k / 24f;
            rim.Add(hub + new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f) * r);
        }
        w.Bent(Beam, rim, _ => 0.07f, _ => 0.075f, Vector3.forward, false);
        w.Bent(CityLooks.Copper, rim.ConvertAll(p => p - Vector3.forward * 0.037f), _ => 0.008f, _ => 0.03f, Vector3.forward, false);
        w.Spar(CityLooks.Copper, hub - Vector3.forward * 0.09f, hub + Vector3.forward * 0.05f, 0.13f, 0.19f, 10);
        for (int k = 0; k < ShipPlan.WheelSpokes; k++)
        {
            float a = 2f * Mathf.PI * k / ShipPlan.WheelSpokes;
            var way = new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f);
            w.Spar(k == 2 ? Orange : Beam, new[] { hub, hub + way * r * 0.55f, hub + way * r, hub + way * (r + 0.04f), hub + way * (r + 0.14f) }, t => t is > 0.35f and < 0.6f ? 0.026f : t > 0.8f ? 0.024f : 0.018f, 6);
        }
    }

    internal static void Helm(ShipWright w, ShipDress d)
    {
        float y = ShipPlan.WheelDeck, z = ShipPlan.WheelAt + 0.12f;
        foreach (float x in new[] { -0.2f, 0.2f })
            w.Bent(Oak, new[] { new Vector3(x * 1.35f, y, z), new Vector3(x, y + 0.35f, z), new Vector3(x * 0.8f, y + 0.9f, z), new Vector3(x * 0.95f, y + 1.24f, z) }, t => t < 0.2f ? 0.15f : 0.09f, t => t < 0.2f ? 0.34f : 0.2f, Vector3.forward);
        w.Box(Cream, new Vector3(0f, y + 1.23f, z), new Vector3(0.52f, 0.06f, 0.3f));
        w.Box(Oak, new Vector3(0f, y + 0.06f, z), new Vector3(0.74f, 0.12f, 0.42f));
        w.Spar(Tar, new Vector3(0f, y + ShipPlan.WheelAxle, z - 0.1f), new Vector3(0f, y + ShipPlan.WheelAxle, z + 0.22f), 0.12f, 0.12f, 8);
        var b = new Vector3(0.78f, y, -10.45f);
        w.Spar(Oak, new[] { b, b + Vector3.up * 0.5f, b + Vector3.up * 0.86f }, t => 0.24f - 0.05f * Mathf.Sin(Mathf.PI * t), 8);
        w.Spar(CityLooks.Copper, new[] { b + Vector3.up * 0.86f, b + Vector3.up * 0.93f }, _ => 0.25f, 12, false);
        w.g.Tube(new[] { b + Vector3.up * 0.9f, b + Vector3.up * 0.905f }, _ => 0.23f, 12, (_, _) => CityLooks.Linen);
        w.Flat(Orange, b + new Vector3(-0.02f, 0.915f, 0f), b + new Vector3(0f, 0.915f, 0.19f), b + new Vector3(0.02f, 0.915f, 0f), b + new Vector3(0f, 0.915f, -0.02f), Vector3.up);
        foreach (float s in new[] { -1f, 1f }) w.Lantern(b + new Vector3(s * 0.34f, 1.12f, 0f), 0.02f, 0.085f);
        w.Box(Tar, b + new Vector3(0f, 1.15f, 0f), new Vector3(0.8f, 0.035f, 0.05f));
        w.Timber(Tar, b + new Vector3(0f, 0.9f, 0.23f), b + new Vector3(0f, 1.15f, 0.02f), 0.04f, 0.03f, Vector3.right);
        ShipMadeThings.Glass(w, new Vector3(-0.62f, y + 0.62f, -10.75f));
        w.Box(Oak, new Vector3(-0.62f, y + 0.3f, -10.75f), new Vector3(0.3f, 0.6f, 0.3f));
        w.Box(Trodden, new Vector3(-0.62f, y + 0.61f, -10.75f), new Vector3(0.36f, 0.04f, 0.36f));
        ShipMadeThings.Bell(w, new Vector3(-0.95f, y + 1.42f, ShipPlan.Break + 0.04f), 0.13f, CityLooks.Copper);
        w.Timber(Oak, new Vector3(-1.2f, y + 0.9f, ShipPlan.Break + 0.04f), new Vector3(-1.2f, y + 1.55f, ShipPlan.Break + 0.04f), 0.08f, 0.08f, Vector3.forward);
        w.Timber(Oak, new Vector3(-0.7f, y + 0.9f, ShipPlan.Break + 0.04f), new Vector3(-0.7f, y + 1.55f, ShipPlan.Break + 0.04f), 0.08f, 0.08f, Vector3.forward);
        w.Timber(Oak, new Vector3(-1.28f, y + 1.55f, ShipPlan.Break + 0.04f), new Vector3(-0.62f, y + 1.55f, ShipPlan.Break + 0.04f), 0.09f, 0.09f, Vector3.up);
        if (!d.played) Lectern(w, y);
        w.Coil(new Vector3(-1.45f, y, -12.6f), 0.28f, 4, 0.05f);
        w.Spar(Iron, new Vector3(-1.45f, y + 0.2f, -12.6f), new Vector3(-1.45f, y + 0.5f, -12.55f), 0.07f, 0.1f, 6);
        ShipMadeThings.Stool(w, new Vector3(-0.85f, y, -11.75f));
        if (d.Worn)
        {
            ShipMadeThings.Mug(w, new Vector3(-0.72f, y + 0.63f, -10.63f), CityLooks.Woad);
            RigShapes.Cloth(w.g, new Vector3(1.15f, y + 0.98f, ShipPlan.Break + 0.02f), new Vector3(0.35f, y + 0.98f, ShipPlan.Break + 0.02f), 0.62f, 3, CityLooks.Woad);
        }
        Bench(w, d, y);
    }

    static void Lectern(ShipWright w, float y)
    {
        w.Turned(Oak, ShipPlan.Peg - Vector3.up * 0.02f, 0.3f, 0.06f);
        var c = ShipPlan.ChartTable;
        w.Turned(Oak, new Vector3(c.x, y, c.z), 0.95f, 0.16f, 8);
        w.Box(Oak, new Vector3(c.x, y + 0.03f, c.z), new Vector3(0.45f, 0.06f, 0.45f));
        var lean = Quaternion.Euler(18f, 0f, 0f);
        w.Box(Trodden, new Vector3(c.x, y + 1.0f, c.z), new Vector3(0.8f, 0.04f, 0.6f), lean);
        ShipMadeThings.Chart(w, new Vector3(c.x, y + 1.026f, c.z), lean, 0.68f, 0.5f);
    }

    static void Bench(ShipWright w, ShipDress d, float y)
    {
        w.Box(Trodden, new Vector3(0f, y + 0.45f, -13.45f), new Vector3(2.9f, 0.06f, 0.42f));
        foreach (float x in new[] { -1.3f, 0f, 1.3f }) w.Box(Oak, new Vector3(x, y + 0.22f, -13.45f), new Vector3(0.08f, 0.42f, 0.36f));
        if (d.wedge) w.Bent(CityLooks.ShipOakPale, new[] { new Vector3(1.05f, y + 0.53f, -13.5f), new Vector3(1.2f, y + 0.515f, -13.42f), new Vector3(1.36f, y + 0.49f, -13.34f) }, _ => 0.15f, t => 0.1f - 0.08f * t, Vector3.up);
        if (!d.Worn) return;
        w.Box(CityLooks.Russet, new Vector3(-0.75f, y + 0.52f, -13.45f), new Vector3(0.95f, 0.09f, 0.4f));
        w.Box(CityLooks.Woad, new Vector3(0.4f, y + 0.52f, -13.45f), new Vector3(0.75f, 0.09f, 0.4f));
    }

    internal static void Lamps(ShipWright w, ShipDress d)
    {
        float top = ShipParts.CastleTop(ShipPlan.Stern);
        foreach (var (x, up, size) in new[] { (0f, 1.95f, 0.3f), (-1.9f, 1.05f, 0.2f), (1.9f, 1.05f, 0.2f) })
        {
            var foot = new Vector3(x, top - 0.1f, ShipPlan.Stern - 0.2f);
            var head = new Vector3(x, top + up, ShipPlan.Stern - 0.55f);
            w.g.Tube(new[] { foot, Vector3.Lerp(foot, head, 0.5f) + Vector3.back * 0.12f, head }, _ => 0.045f, 6, (_, _) => CityLooks.Copper);
            w.Lantern(head + Vector3.up * (size * 2.1f), 0f, size, CityLooks.Copper);
        }
        foreach (float side in new[] { -1f, 1f })
        {
            float z = ShipPlan.GangwayPort + ShipPlan.GangwayPortHalf + 0.07f;
            var foot = new Vector3(side * (ShipParts.Half(z) - 0.02f), ShipParts.SideTop(z) + 0.95f, z);
            w.g.Tube(new[] { foot, foot + new Vector3(0f, 0.75f, 0.05f), foot + new Vector3(side * 0.18f, 1.0f, 0f), foot + new Vector3(side * 0.4f, 1.0f, -0.12f) }, _ => 0.03f, 6, (_, _) => Orange);
            w.Lantern(foot + new Vector3(side * 0.4f, 1.0f, -0.12f), 0.1f, 0.14f);
        }
        w.Lantern(new Vector3(0.62f, ShipPlan.MainDeck + 2.2f, ShipPlan.Break + 0.22f), 0.08f, 0.12f);
        w.Lantern(new Vector3(-0.62f, ShipPlan.MainDeck + 1.92f, ShipPlan.Forecastle - 0.22f), 0.04f, 0.11f);
        w.Lantern(new Vector3(0f, 1.62f, 15.35f), 0.12f, 0.15f, CityLooks.Copper);
    }

    internal static void ForeDeck(ShipWright w, ShipDress d)
    {
        float y = ShipPlan.ForeDeck;
        w.Box(Oak, new Vector3(-0.95f, y + 0.3f, 10.6f), new Vector3(0.5f, 0.6f, 0.35f));
        w.Spar(Beam, new Vector3(-1.4f, y + 0.55f, 10.6f), new Vector3(-0.5f, y + 0.55f, 10.6f), 0.24f, 0.24f, 8);
        w.Coil(new Vector3(1.38f, y, 11f), 0.32f, 5);
        w.Coil(new Vector3(1.05f, y, 9.6f), 0.28f, 3);
        foreach (float s in new[] { -1f, 1f })
        {
            w.Timber(Dark, new Vector3(s * 0.75f, y + 0.45f, 12.4f), new Vector3(s * 1.75f, y + 0.62f, 13.2f), 0.16f, 0.18f, Vector3.up);
            var at = new Vector3(s * 1.72f, y - 0.35f, 13.2f);
            w.Rope(new Vector3(s * 1.72f, y + 0.55f, 13.18f), at, 0f, 0.04f);
            if (s > 0f || d.played) continue;
            w.Spar(Iron, at, at - Vector3.up * 1.15f, 0.09f, 0.1f, 6);
            w.Box(Oak, at - Vector3.up * 0.1f, new Vector3(0.12f, 0.12f, 1f));
            w.Bent(Iron, new[] { at + new Vector3(-0.42f, -0.8f, 0f), at + new Vector3(-0.25f, -1.08f, 0f), at + new Vector3(0f, -1.18f, 0f), at + new Vector3(0.25f, -1.08f, 0f), at + new Vector3(0.42f, -0.8f, 0f) }, _ => 0.08f, _ => 0.09f, Vector3.forward);
        }
    }
}
