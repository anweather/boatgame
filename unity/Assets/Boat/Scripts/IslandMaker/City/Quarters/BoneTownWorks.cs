using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// What stands in the bone town that is no building, each a building kit recipe with the place it is laid at: the quay and the jaws one sails in between, the fish landing; the Old One, one whale's backbone for a street from the quay to his skull, his ribs standing up either side of it and closing overhead as they climb; the hides and sails stretched across the lanes, the market's stalls about their fire, the wells, the children's greens, the lamps, the rib wall round the land side with its towers and gates, the yards behind the houses, the works' stacks and racks and boats, the rye gardens and the people. Nothing loose is laid in a way, before a door or in a building (Free); what is small is drawn only from near.
public static class BoneTownWorks
{
    public const string Paving = "the Old One's backbone", Steps = "steps", People = "the people";

    sealed class Laying
    {
        public readonly GroundWorks ground;
        public readonly List<(KitRecipe recipe, Vector3 corner, float turn)> pieces = new();
        public readonly List<(Vector2 at, float reach)> taken = new();
        public int seed = 1;

        public Laying(GroundWorks ground) => this.ground = ground;

        public float High(Vector2 p) => ground.Height(p.x, p.y);

        public static float ToHouse(BoneHouse h, Vector2 p)
        {
            var d = p - h.at;
            float x = Mathf.Abs(Vector2.Dot(d, h.Across)) - h.wide * 0.5f, z = Mathf.Abs(Vector2.Dot(d, h.Front)) - h.deep * 0.5f;
            return Mathf.Max(x, z);
        }

        public bool Free(Vector2 p, float reach, bool besideWays = false)
        {
            foreach (var w in BoneLandingWays.All)
                if (w.Off(p, out _, out _) < w.half + (besideWays ? 0.05f : reach)) return false;
            foreach (var h in BoneLanding.Houses)
            {
                if (h.kit == BoneLandingKit.Skull ? BoneLandingWays.SkullFloor.Outside(p) < reach + 1.5f : ToHouse(h, p) < reach + 0.1f) return false;
                var d = p - h.Door;
                float ahead = Vector2.Dot(d, h.Front), across = Mathf.Abs(Vector2.Dot(d, h.Across));
                if (ahead > -0.5f && ahead < 2.2f && across < reach + 0.6f) return false;
            }
            foreach (var (at, r) in taken)
                if (Vector2.Distance(at, p) < reach + r) return false;
            return true;
        }

        public KitRecipe Put(string type, float x, float z, float turn, Action<KitRecipe, int> make, float up = 0f, float level = float.NaN, bool near = false)
        {
            var r = BoneParts.Piece(type, ++seed);
            r.nearOnly = near;
            r.Begin(KitPart.Arch, BoneSkin.Ivory);
            make(r, seed * 131 + 7);
            pieces.Add((r, new Vector3(x, (float.IsNaN(level) ? High(new Vector2(x, z)) : level) + up, z), turn));
            return r;
        }

        public bool Loose(string type, float x, float z, float turn, float reach, Action<KitRecipe, int> make, bool near = true, bool besideWays = false, int tries = 13)
        {
            for (int k = 0; k < tries; k++)
            {
                float a = k * 2.399f, off = k == 0 ? 0f : 0.35f * Mathf.Sqrt(k) * (0.6f + reach * 0.5f);
                var p = new Vector2(x + Mathf.Cos(a) * off, z + Mathf.Sin(a) * off);
                if (!Free(p, reach, besideWays)) continue;
                taken.Add((p, reach * 0.8f));
                Put(type, p.x, p.y, turn, make, near: near);
                return true;
            }
            return false;
        }
    }

    static float U(int seed, int k, int salt) => BoneSkin.U(seed, k, salt);

    static float Heading(Vector2 way) => Mathf.Atan2(way.x, way.y) * Mathf.Rad2Deg;

    static Vector2 Right(Vector2 along) => new(along.y, -along.x);

    public static List<(KitRecipe recipe, Vector3 corner, float turn)> Of(GroundWorks ground)
    {
        var l = new Laying(ground);
        Quay(l);
        SeaGate(l);
        Backbone(l);
        OldOnesRibs(l);
        Overhead(l);
        Earthwork(l);
        Footings(l);
        DoorSteps(l);
        Market(l);
        Wells(l);
        Greens(l);
        Works(l);
        Boats(l);
        TownWall(l);
        Lamps(l);
        Listening(l);
        Cargo(l);
        Hearths(l);
        Yards(l);
        Gardens(l);
        Fronts(l);
        Edges(l);
        Folk(l);
        Birds(l);
        return l.pieces;
    }

    static void Quay(Laying l)
    {
        float west = BoneLandingGround.QuayWest - 1f, east = BoneLandingGround.QuayEast + 1f, face = BoneLandingGround.QuayFace, top = BoneLandingWays.Quay.height;
        for (float x = west; x < east - 0.1f; x += 8f)
        {
            float wide = Mathf.Min(8f, east - x);
            l.Put("the quay's face", x, face + 0.2f, 0f, (r, seed) =>
            {
                BoneSkin.Wall(r, new Vector3(wide, 0f, 0f), new Vector3(0f, 0f, 0f), BoneLandingGround.Dredged - top, 0.08f, seed, 0.82f, 1f);
                for (float k = 0.5f; k < wide; k += 1.05f)
                    if (U(seed, (int)(k * 9f), 9101) > 0.16f) BoneSkin.Drum(r, new Vector3(k, -0.05f, -0.2f), 0.7f, 0.34f + 0.1f * U(seed, (int)(k * 9f), 9103), seed + (int)(k * 9f));
            }, level: top);
        }
        l.Put("quay steps", 219f, face + 0.7f, 0f, (r, seed) =>
        {
            for (int i = 0; i < 9; i++) BoneParts.Slab(r, i % 2 == 0 ? BoneSkin.Grey : BoneSkin.Moss, new Vector3(0f, -0.2f * (i + 1f) - 0.6f, 0.35f + 0.32f * i), new Vector3(2.2f, 1.25f, 0.36f), Quaternion.identity, KitPart.Stair);
        }, level: top);
        foreach (float x in new[] { 205f, 213f, 225.5f, 234f, 242f, 250f, 258f })
        {
            l.taken.Add((new Vector2(x, face - 1.1f), 0.5f));
            l.Put("bone bollard", x, face - 1.1f, 40f * x, (r, seed) =>
            {
                BoneSkin.Rib(r, new[] { new Vector3(0f, -0.1f, 0f), new Vector3(0.05f, 0.85f, 0f) }, 0.17f, 0.13f, seed, BoneSkin.Grey);
                BoneSkin.Drum(r, new Vector3(0.05f, 0.78f, 0f), 0.56f, 0.28f, seed);
                BoneSkin.Drum(r, new Vector3(0.03f, 0.3f, 0f), 0.42f, 0.24f, seed, CityLooks.Rope);
            }, near: true);
        }
        l.taken.Add((new Vector2(170f, 279f), 2.4f));
        l.taken.Add((new Vector2(170f, 285f), 2.4f));
        l.Put("the fish landing", 170f, 274.5f, 0f, (r, seed) => BoneThings.FishLanding(r, seed, 21f, p => l.High(new Vector2(170f + p.x, 274.5f + p.y)) - 1.95f), level: 1.95f);
        foreach (var (x, z, turn, what) in new[] { (209f, 277.5f, 95f, 0), (237.6f, 278f, 20f, 0), (252f, 278.6f, 70f, 1), (246f, 275.4f, 10f, 2), (217f, 279.5f, 0f, 1), (241f, 281f, 60f, 3), (205.6f, 270.4f, 0f, 1), (256f, 272f, 15f, 0), (233.6f, 279.6f, 0f, 1), (222.6f, 280.6f, 70f, 3), (260f, 278.6f, 90f, 2), (201.4f, 275f, 84f, 2) })
            l.Loose("the quay's goods", x, z, turn, what is 2 ? 1.5f : 1f, (r, seed) => Small(r, seed, what switch { 0 => "bales", 1 => "pots", 2 => "planks", _ => "nets" }));
    }

    static void Small(KitRecipe r, int seed, string what)
    {
        switch (what)
        {
            case "bales": BoneThings.Bales(r, seed); break;
            case "pots": BoneThings.Pots(r, seed, 5); break;
            case "few pots": BoneThings.Pots(r, seed, 3); break;
            case "planks": BoneThings.Planks(r, seed); break;
            case "nets": BoneThings.Nets(r, seed); break;
            case "ribs": BoneThings.RibStack(r, seed); break;
            case "heap": BoneThings.BoneHeap(r, seed); break;
            case "baleen": BoneThings.BaleenRow(r, seed); break;
            case "baskets": BoneThings.Baskets(r, seed); break;
            case "midden": BoneThings.Midden(r, seed); break;
            case "rye": BoneThings.RyePot(r, seed); break;
            case "drum": BoneSkin.Drum(r, Vector3.zero, 0.5f, 0.42f, seed); break;
            default: throw new ArgumentException(what);
        }
    }

    public const float SeaGateX = 209f, SeaGateZ = 322f, SeaGateHalf = 14.5f, SeaGateHigh = 29f;

    static void SeaGate(Laying l) => l.Put("the sea gate", SeaGateX, SeaGateZ, 0f, (r, seed) =>
    {
        foreach (int s in new[] { -1, 1 })
        {
            float half = SeaGateHalf;
            BoneSkin.Rib(r, new[] { new Vector3(s * (half - 0.6f), -7f, 0f), new Vector3(s * (half + 0.8f), 0f, 0f), new Vector3(s * (half + 2.4f), 7f, 0.1f), new Vector3(s * (half + 1.8f), 14.5f, 0.2f * s), new Vector3(s * (half - 2.6f), 21.6f, 0.4f * s), new Vector3(s * 5.4f, 26.8f, 0.5f * s), new Vector3(-s * 0.8f, SeaGateHigh, 0.6f * s), new Vector3(-s * 5f, SeaGateHigh + 3.6f, 0.6f * s) }, 1.7f, 0.42f, seed + s, BoneSkin.Ivory, 0.2f, 10, 24);
            for (int k = 0; k < 5; k++) BoneSkin.Drum(r, new Vector3(s * (half + 0.6f) + 2.1f * Mathf.Cos(k * 1.26f), -1.6f + 0.25f * (k % 2), 2.1f * Mathf.Sin(k * 1.26f)), 2.4f, 2f, seed + k, k % 2 == 0 ? BoneSkin.Moss : BoneSkin.Grey);
            BoneSkin.Lamp(r, new Vector3(s * (half - 1.4f), 9.2f, 0f), 2.2f, seed, 3.6f, false, 0.5f);
            BoneSkin.Rib(r, new[] { new Vector3(s * (half + 1.6f), 9.4f, 0f), new Vector3(s * (half - 1.4f), 9.3f, 0f) }, 0.2f, 0.12f, seed);
            foreach (bool back in new[] { false, true })
                new Grown(r).Sheet(2, 5, (i, j) => new Vector3(s * (half - 0.4f - 1.1f * i), 8.9f - 1.05f * j, 0.15f * Mathf.Sin(i * 1.7f + j)), (_, j) => j == 3 ? BoneSkin.Ivory : BoneSkin.Ochre, false, back);
        }
        BoneParts.Gull(r, new Vector3(-4.8f, SeaGateHigh + 3.4f, 0f), 160f, seed);
        BoneParts.Gull(r, new Vector3(4.8f, SeaGateHigh + 3.4f, 0f), 60f, seed + 1);
    }, level: 0f);

    static readonly string[] old = { BoneLandingWays.Spine, BoneLandingWays.Well, BoneLandingWays.Stair };

    static void Backbone(Laying l)
    {
        int n = 0;
        foreach (var name in old)
        {
            var way = BoneLandingWays.Of(name);
            bool stair = name == BoneLandingWays.Stair;
            float every = stair ? 0.92f : 1.75f, wide = stair ? 2.1f : way.half * 0.86f;
            int count = Mathf.RoundToInt((way.Length - 0.5f) / every);
            for (int from = 0; from < count; from += 8)
            {
                int a = from, b = Mathf.Min(count, from + 8);
                var origin = way.At(0.4f + every * (a + 0.5f), out _, out float level);
                l.Put(Paving, origin.x, origin.y, 0f, (r, seed) =>
                {
                    for (int k = a; k < b; k++, n++)
                    {
                        var p = way.At(0.4f + every * (k + 0.5f), out var along, out _);
                        float y = l.High(p) - level;
                        if (stair)
                        {
                            float deep = every * 1.12f;
                            BoneSkin.Paver(r, new Vector3(p.x - origin.x, y + 0.02f, p.y - origin.y), Heading(along), deep, wide, way.half - wide * 0.5f - 0.1f, seed + k * 5);
                            BoneParts.Slab(r, BoneSkin.Grey, new Vector3(p.x - origin.x, y - 0.2f, p.y - origin.y), new Vector3(way.half * 2f - 0.3f, 0.4f, every * 0.9f), Quaternion.Euler(0f, Heading(along), 0f), KitPart.Stair);
                        }
                        else BoneSkin.Paver(r, new Vector3(p.x - origin.x, y + 0.005f, p.y - origin.y), Heading(along), every * 0.9f, wide * (0.94f + 0.12f * U(seed, k, 9111)), way.half - wide * 0.5f - 0.12f, seed + k * 5);
                    }
                }, level: level);
            }
        }
        for (int k = 0; k < 11; k++)
        {
            var p = Vector2.Lerp(new Vector2(264.4f, 200.4f), new Vector2(257f, 191.4f), k / 10f) + new Vector2(1.6f * Mathf.Sin(Mathf.PI * k / 10f), 0f);
            var way = new Vector2(-7.4f + 5f * Mathf.Cos(Mathf.PI * k / 10f), -9f);
            l.Put(Paving, p.x, p.y, Heading(way), (r, seed) => BoneSkin.Paver(r, Vector3.zero, 0f, 1.1f, 2.1f, 0.6f, seed), up: 0.005f);
        }
    }

    static void OldOnesRibs(Laying l)
    {
        void Pair(BoneWay way, float at, float half, float high, float reach, bool near, float thick)
        {
            var p = way.At(at, out var along, out float level);
            var across = Right(along);
            foreach (int side in new[] { -1, 1 })
            {
                float foot = float.NaN;
                Vector2 q = p;
                for (float more = 0f; more < 1.6f && float.IsNaN(foot); more += 0.1f)
                    foreach (float slide in new[] { 0f, 0.6f, -0.6f, 1.2f, -1.2f, 1.8f, -1.8f, 2.4f, -2.4f })
                    {
                        q = p + across * (side * (half + more)) + along * slide;
                        if (BoneLandingWays.All.Any(w => w.Off(q, out _, out _) < w.half + thick * 0.6f) || BoneLanding.Houses.Any(h => h.kit != BoneLandingKit.Skull && Laying.ToHouse(h, q) < thick * 0.4f || h.kit == BoneLandingKit.Skull && BoneLandingWays.SkullFloor.Outside(q) < 0.5f)) continue;
                        if (BoneLanding.Houses.Any(h => Mathf.Abs(Vector2.Dot(q - h.Door, h.Across)) < 0.75f + thick && Vector2.Dot(q - h.Door, h.Front) is > -0.4f and < 1.2f)) continue;
                        foot = Mathf.Abs(Vector2.Dot(q - p, across));
                        break;
                    }
                if (float.IsNaN(foot)) continue;
                l.taken.Add((q, thick + 0.25f));
                bool broken = U((int)(at * 13f) + side, 1, 9121) < 0.13f;
                l.Put("the Old One's ribs", q.x, q.y, Heading(along), (r, seed) =>
                {
                    float own = high * (0.92f + 0.16f * U(seed, 2, 9121));
                    Vector3 P(float x, float y, float z) => new(-side * x, y, z);
                    var line = broken
                        ? new[] { P(0f, -0.6f, 0f), P(-0.45f, own * 0.2f, 0f), P(-0.4f, own * 0.42f, 0.1f), P(0.1f, own * 0.58f, 0.15f) }
                        : new[] { P(0f, -0.6f, 0f), P(-0.5f, own * 0.2f, 0f), P(-0.55f, own * 0.45f, 0.1f), P(0.1f, own * 0.7f, 0.2f), P(foot * 0.5f * reach, own * 0.88f, 0.25f), P(foot * reach, own, 0.3f) };
                    BoneSkin.Rib(r, line, thick, thick * 0.34f, seed, null, 0.18f, 8, broken ? 8 : 14);
                    BoneSkin.Drum(r, new Vector3(0f, -0.25f, 0f), thick * 3f, 0.6f, seed + 1, U(seed, 3, 9121) < 0.5f ? BoneSkin.Moss : BoneSkin.Grey);
                    if (!near && !broken && U(seed, 4, 9121) < 0.7f) BoneSkin.Lamp(r, P(foot * 0.42f * reach, own * 0.85f, 0.2f), own * 0.85f - 3.5f, seed, 1.7f, false, 0.55f);
                }, level: l.High(q));
            }
        }
        var spine = BoneLandingWays.Of(BoneLandingWays.Spine);
        for (int k = 0; k < 8; k++) Pair(spine, 18f + 8.6f * k, spine.half + 0.35f, 7.6f + 0.55f * k, 0.82f, false, 0.34f + 0.012f * k);
        var throat = BoneLandingWays.Of(BoneLandingWays.Well);
        for (int k = 0; k < 7; k++) Pair(throat, 3.5f + 5.2f * k, throat.half + 0.6f, 9.5f + 0.3f * k, 1f, false, 0.42f);
        var stair = BoneLandingWays.Of(BoneLandingWays.Stair);
        for (int k = 0; k < 7; k++) Pair(stair, 1.5f + 3.7f * k, stair.half + 1.9f + 0.9f * Mathf.Sin(Mathf.PI * k / 6f), 10.5f + 4.5f * Mathf.Sin(Mathf.PI * (0.15f + 0.6f * k / 6f)), 1.02f, k % 2 == 1, 0.55f);
    }

    static readonly string[] cloths = { CityLooks.Hide, CityLooks.PaleHide, CityLooks.OldOchre, CityLooks.DarkHide, CityLooks.Hide, CityLooks.Ochre };

    static void Overhead(Laying l)
    {
        void Over(string name, float from, float to, float every, float share, float high)
        {
            var way = BoneLandingWays.Of(name);
            int n = 0;
            for (float s = from; s < Mathf.Min(to, way.Length - 1f); s += every, n++)
            {
                if (U(n, (int)from, 9131) > share) continue;
                var p = way.At(s, out var along, out float level);
                var across = Right(along);
                float left = Wall(p, -across, way), right = Wall(p, across, way);
                if (left > 5f || right > 5f) continue;
                float long_ = 1.7f + 1.2f * U(n, 3, 9131), h = high + 0.55f * U(n, 4, 9131);
                int own = n + (int)(from * 7f);
                l.Put("a hide overhead", p.x, p.y, Heading(along), (r, seed) =>
                {
                    float a = h + 0.5f * (U(seed, 1, 9133) - 0.5f), b = h + 0.7f * (U(seed, 2, 9133) - 0.5f);
                    string look = cloths[own % cloths.Length], patch = cloths[(own * 5 + 2) % cloths.Length];
                    BoneSkin.Sail(r, new Vector3(-left, a, -long_ * 0.5f), new Vector3(right, b, -long_ * 0.5f + 0.4f), new Vector3(right, b + 0.3f, long_ * 0.5f), new Vector3(-left, a - 0.2f, long_ * 0.5f - 0.3f), 0.42f, look, look == CityLooks.DarkHide ? look : CityLooks.OldOchre == look ? CityLooks.DarkHide : CityLooks.Hide, seed, patch);
                    if (own % 2 == 0) BoneSkin.Lamp(r, new Vector3(0f, (a + b) * 0.5f - 0.35f, long_ * 0.5f + 0.3f), 0.55f, seed, 1.3f, false, 0.55f);
                    BoneParts.Cord(r, new Vector3(-left, a, long_ * 0.5f + 0.3f), new Vector3(right, b, long_ * 0.5f + 0.3f), 0.03f);
                }, level: level);
            }
            for (float s = from + every * 0.5f; s < Mathf.Min(to, way.Length - 1f); s += every * 2f, n++)
            {
                var p = way.At(s, out var along, out float level);
                var across = Right(along);
                float left = Wall(p, -across, way), right = Wall(p, across, way);
                if (left > 5f || right > 5f) continue;
                int kind = n % 3;
                l.Put("a line across the lane", p.x, p.y, Heading(along), (r, seed) =>
                {
                    Vector3 a = new(-left, 3.3f, 0f), b = new(right, 3.5f, 0.2f), mid = (a + b) * 0.5f + Vector3.down * 0.18f;
                    BoneParts.Cord(r, a, mid, 0.025f);
                    BoneParts.Cord(r, mid, b, 0.025f);
                    for (int i = 0; i < 6; i++)
                    {
                        var at = Vector3.Lerp(a, b, (i + 0.7f) / 6.4f) + Vector3.down * 0.13f;
                        if (kind == 0) BoneSkin.Fish(r, at, 0.5f + 0.12f * U(seed, i, 9135), 0f, seed + i);
                        else if (kind == 1) BoneParts.Slab(r, i % 2 == 0 ? BoneParts.Kelp : BoneParts.NewKelp, at + Vector3.down * 0.3f, new Vector3(0.17f, 0.6f + 0.2f * U(seed, i, 9137), 0.02f), Quaternion.Euler(3f, 12f * i, 0f));
                        else if (i % 2 == 0) foreach (bool back in new[] { false, true }) new Grown(r).Sheet(3, 2, (u, v) => at + new Vector3((u / 3f - 0.5f) * 0.55f, -0.36f * v, 0.05f * Mathf.Sin(u * 2f + v)), (_, _) => i == 2 ? BoneSkin.Ochre : CityLooks.Linen, false, back);
                    }
                }, level: level, near: true);
            }
        }
        Over(BoneLandingWays.Comb, 6f, 62f, 3.4f, 0.8f, 3.9f);
        Over(BoneLandingWays.Needle, 3f, 33f, 3f, 0.85f, 3.4f);
        Over(BoneLandingWays.Spine, 30f, 84f, 6.4f, 0.72f, 5f);
        Over(BoneLandingWays.Pos, 12f, 45f, 5f, 0.7f, 3.9f);
        Over(BoneLandingWays.Newa, 18f, 60f, 6f, 0.5f, 3.1f);
        Over(BoneLandingWays.FishSteps, 3f, 30f, 4f, 0.7f, 3.8f);
    }

    static float Wall(Vector2 p, Vector2 way, BoneWay own)
    {
        for (float s = own.half; s < 5.5f; s += 0.1f)
            foreach (var h in BoneLanding.Houses)
                if (Laying.ToHouse(h, p + way * s) < -0.15f) return s;
        return 9f;
    }

    static void Earthwork(Laying l)
    {
        foreach (var w in l.ground.walls)
        {
            if (w.Length < 0.6f || w.Highest < 0.45f) continue;
            var d = (w.to - w.from) / w.Length;
            int n = Mathf.Max(1, Mathf.CeilToInt(w.Length / 2.6f));
            for (int k = 0; k < n; k++)
            {
                Vector2 a = Vector2.Lerp(w.from, w.to, k / (float)n) + w.outward * 0.44f, b = Vector2.Lerp(w.from, w.to, (k + 1f) / n) + w.outward * 0.44f, mid = (a + b) * 0.5f;
                bool cut = false;
                for (float t = 0f; t <= 1f; t += 0.2f)
                {
                    var q = Vector2.Lerp(a, b, t);
                    cut |= BoneLandingWays.All.Any(o => o.Off(q, out _, out _) < o.half + 0.12f) || BoneLanding.Houses.Any(h => Vector2.Distance(q, h.Door + h.Front * 0.4f) < 1f || Laying.ToHouse(h, q) < -0.25f && h.kit is not BoneLandingKit.Skull);
                }
                if (cut) continue;
                float low = Mathf.Min(l.High(a + w.outward * 0.5f), Mathf.Min(l.High(b + w.outward * 0.5f), l.High(mid + w.outward * 0.7f)));
                if (w.top - low < 0.4f) continue;
                l.Put("a wall of vertebrae", a.x, a.y, 0f, (r, seed) =>
                {
                    Vector3 to = new(b.x - a.x, 0f, b.y - a.y);
                    bool turned = Vector3.Dot(Vector3.Cross(to, Vector3.up), new Vector3(w.outward.x, 0f, w.outward.y)) < 0f;
                    BoneSkin.Wall(r, turned ? to : Vector3.zero, turned ? Vector3.zero : to, low - w.top - 0.2f, 0.16f, seed, 0.5f, 0.5f);
                }, level: w.top);
            }
        }
    }

    static void Footings(Laying l)
    {
        foreach (var h in BoneLanding.Houses.Where(h => h.kit is BoneLandingKit.RibHouse or BoneLandingKit.KelpHut))
        {
            float floor = BoneLanding.FloorOf(h), w = h.wide * 0.5f + 0.36f, d = h.deep * 0.5f;
            foreach (var (a, b, out_) in new[] { (h.at + h.Across * w - h.Front * (d + 0.6f), h.at + h.Across * w + h.Front * (d - 0.4f), h.Across), (h.at - h.Across * w - h.Front * (d + 0.6f), h.at - h.Across * w + h.Front * (d - 0.4f), -h.Across), (h.at - h.Across * w - h.Front * (d + 0.72f), h.at + h.Across * w - h.Front * (d + 0.72f), -h.Front) })
            {
                int n = Mathf.Max(1, Mathf.RoundToInt(Vector2.Distance(a, b) / 1.6f));
                for (int k = 0; k < n; k++)
                {
                    Vector2 p = Vector2.Lerp(a, b, k / (float)n), q = Vector2.Lerp(a, b, (k + 1f) / n), mid = (p + q) * 0.5f;
                    float low = Mathf.Min(l.High(p + out_ * 0.45f), Mathf.Min(l.High(q + out_ * 0.45f), l.High(mid + out_ * 0.45f)));
                    if (floor - low < 0.34f || floor - low > 3.5f) continue;
                    if (new[] { p, q, mid }.Any(o => BoneLandingWays.All.Any(v => v.Off(o + out_ * 0.2f, out _, out _) < v.half) || BoneLanding.Houses.Any(e => e.name != h.name && Laying.ToHouse(e, o) < 0.12f))) continue;
                    l.Put("a house's footing", p.x, p.y, 0f, (r, seed) =>
                    {
                        Vector3 to = new(q.x - p.x, 0f, q.y - p.y);
                        bool turned = Vector3.Dot(Vector3.Cross(to, Vector3.up), new Vector3(out_.x, 0f, out_.y)) < 0f;
                        BoneSkin.Wall(r, turned ? to : Vector3.zero, turned ? Vector3.zero : to, low - floor - 0.25f, 0.12f, seed, 0.46f, 0.44f);
                    }, level: floor);
                }
            }
        }
    }

    static void DoorSteps(Laying l)
    {
        foreach (var h in BoneLanding.Houses.Where(h => h.kit is BoneLandingKit.RibHouse or BoneLandingKit.KelpHut or BoneLandingKit.Vault))
        {
            float floor = BoneLanding.FloorOf(h);
            var out_ = h.Door + h.Front * 0.75f;
            float fall = floor - l.High(out_);
            if (Mathf.Abs(fall) < 0.24f) continue;
            int n = Mathf.CeilToInt(Mathf.Abs(fall) / 0.2f);
            l.Put(Steps, h.Door.x, h.Door.y, Heading(h.Front), (r, seed) =>
            {
                for (int i = 0; i < n; i++)
                {
                    float y = -fall * (i + 1f) / (n + 1f), deep = 0.3f;
                    BoneParts.Slab(r, i % 2 == 0 ? BoneSkin.Grey : BoneSkin.Honey, new Vector3(0f, y - 0.3f, 0.32f + deep * i), new Vector3(1.4f, 0.6f, deep + 0.06f), Quaternion.identity, KitPart.Stair);
                }
            }, level: floor, up: 0.02f);
        }
    }

    static void Market(Laying l)
    {
        var c = BoneLandingWays.MarketPlace.at;
        void Great(float x, float z, float turn, float half, float high) => l.Put("the market's ribs", x, z, turn, (r, seed) =>
        {
            foreach (int s in new[] { -1, 1 })
            {
                BoneSkin.Rib(r, new[] { new Vector3(s * half, -0.6f, 0f), new Vector3(s * (half + 0.9f), high * 0.25f, 0f), new Vector3(s * (half + 0.4f), high * 0.52f, 0.1f * s), new Vector3(s * (half * 0.62f), high * 0.82f, 0.2f * s), new Vector3(-s * 0.4f, high, 0.3f * s), new Vector3(-s * 2f, high + 1.6f, 0.3f * s) }, 0.5f, 0.17f, seed + s, null, 0.12f, 8, 16);
                BoneSkin.Drum(r, new Vector3(s * half, -0.25f, 0f), 1.6f, 0.85f, seed + s, BoneSkin.Grey);
            }
            for (int i = 0; i < 3; i++) BoneSkin.Lamp(r, new Vector3((i - 1) * 3.4f, high * (0.93f - 0.1f * Mathf.Abs(i - 1)), 0f), high * 0.93f - 4.1f, seed + i, 1.5f, false, 0.55f);
        });
        float[] xs = { 260.4f, 268.6f, 277f };
        foreach (float x in xs)
        {
            foreach (int s in new[] { -1, 1 }) l.taken.Add((new Vector2(x, c.y + s * 8.7f), 0.9f));
            Great(x, c.y, 90f, 8.7f, 12.6f);
        }
        for (int i = 0; i < 2; i++)
        {
            float x = xs[i];
            foreach (int s in new[] { -1, 1 })
            {
                string look = (i + s) % 2 == 0 ? CityLooks.PaleHide : CityLooks.Hide, patch = i == 0 ? CityLooks.Ochre : CityLooks.DarkHide;
                l.Put("the market's sails", x, c.y, 0f, (r, seed) => BoneSkin.Sail(r, new Vector3(0.1f, 9.6f, s * 5.6f), new Vector3(8.2f, 9.3f, s * 5.8f), new Vector3(8.2f, 5.4f, s * 9.2f), new Vector3(0.1f, 5.7f, s * 9.2f), 0.7f, look, CityLooks.Hide, seed, patch, false));
            }
        }
        l.taken.Add((c + new Vector2(1f, 0f), 2f));
        l.Put("the market's fire", c.x + 1f, c.y, 0f, (r, seed) =>
        {
            for (int k = 0; k < 10; k++) BoneSkin.Drum(r, new Vector3(1.05f * Mathf.Cos(0.628f * k), -0.05f, 1.05f * Mathf.Sin(0.628f * k)), 0.55f, 0.46f, seed + k, k % 3 == 0 ? CityLooks.Soot : null);
            BoneHomes.Flame(r, new Vector3(0f, 0.1f, 0f), 1f, seed);
            BoneSkin.Drum(r, new Vector3(0f, 0.95f, 0f), 0.95f, 0.6f, seed + 20, CityLooks.Soot);
            foreach (float a in new[] { 0.4f, 2.5f, 4.6f }) BoneSkin.Rib(r, new[] { new Vector3(1.3f * Mathf.Cos(a), 0f, 1.3f * Mathf.Sin(a)), new Vector3(0.8f * Mathf.Cos(a), 1.5f, 0.8f * Mathf.Sin(a)), new Vector3(-0.1f * Mathf.Cos(a), 2.7f, -0.1f * Mathf.Sin(a)) }, 0.09f, 0.05f, seed);
            BoneSkin.Smoke(r, new Vector3(0f, 2.6f, 0f), 0.9f);
        });
        for (int k = 0; k < 4; k++)
        {
            float a = 0.785f + 1.571f * k;
            var p = c + new Vector2(1f + 3.1f * Mathf.Cos(a), 3.1f * Mathf.Sin(a));
            l.Loose("jawbone bench", p.x, p.y, 90f - a * Mathf.Rad2Deg + 90f, 0.7f, (r, seed) => BoneGreat.Bench(r, Vector3.zero, 90f, 2.4f, seed), true, false, 5);
        }
        int n = 0;
        foreach (var (x, z, turn) in new[] { (263.4f, 185.6f, 0f), (268.4f, 185.8f, 0f), (273.6f, 185.6f, 0f), (279.4f, 186f, 0f), (268.4f, 200.4f, 180f), (279.2f, 199.8f, 180f), (284f, 189.4f, -90f), (258.6f, 199.6f, 130f) })
        {
            int kind = n++;
            l.Loose("kelp stall", x, z, turn, 1.3f, (r, seed) =>
            {
                BoneParts.Slab(r, BoneSkin.Ivory, new Vector3(0f, 0.84f, 0f), new Vector3(2.1f, 0.08f, 0.8f), Quaternion.Euler(-2f, 0f, 1f), KitPart.Plank);
                foreach (float s in new[] { -0.8f, 0.8f }) for (int k = 0; k < 2; k++) BoneSkin.Drum(r, new Vector3(s, -0.05f + 0.43f * k, 0f), 0.46f, 0.44f, seed + k);
                BoneHomes.Goods(r, new Vector3(-0.2f, 0.89f, 0f), new[] { "fish", "teeth", "loaves", "cloth", "lamps", "combs", "ropes", "drums" }[kind], seed);
                foreach (int s in new[] { -1, 1 })
                {
                    BoneSkin.Rib(r, new[] { new Vector3(s * 1.2f, -0.1f, -0.75f), new Vector3(s * 1.28f, 1.2f, -0.72f), new Vector3(s * 1.15f, 2.3f, -0.6f) }, 0.08f, 0.05f, seed);
                    BoneSkin.Rib(r, new[] { new Vector3(s * 1.2f, -0.1f, 0.95f), new Vector3(s * 1.3f, 1.2f, 0.95f), new Vector3(s * 1.15f, 2.12f, 0.95f) }, 0.08f, 0.05f, seed + 1);
                }
                BoneSkin.Sail(r, new Vector3(-1.35f, 2.42f, -0.8f), new Vector3(1.35f, 2.42f, -0.8f), new Vector3(1.4f, 2.12f, 1.15f), new Vector3(-1.4f, 2.12f, 1.15f), 0.14f, cloths[(kind * 2 + 5) % 6], CityLooks.DarkHide, seed, null);
                if (kind % 2 == 0) BoneSkin.Lamp(r, new Vector3(0.9f, 2.1f, 0.8f), 0.3f, seed, 1.2f, false, 0.5f);
                BoneParts.Basket(r, new Vector3(-0.85f, 0f, -0.65f), 0.5f, 0.36f, seed, kind == 0 ? BoneParts.SplitFish : null);
            }, false);
        }
        int mats = 0;
        foreach (var (x, z, turn, goods) in new[] { (262.6f, 190.4f, 24f, "cloth"), (265.4f, 197f, 170f, "combs"), (274.8f, 197.4f, 200f, "ropes"), (275.6f, 190.2f, -20f, "drums"), (263f, 194.6f, 96f, "loaves") })
        {
            int kind = mats++;
            l.Loose("a seller's mat", x, z, turn, 1.05f, (r, seed) =>
            {
                BoneParts.Slab(r, kind % 2 == 0 ? BoneParts.Rye : CityLooks.DarkHide, new Vector3(0f, 0.03f, 0f), new Vector3(2f, 0.04f, 1.25f), Quaternion.identity);
                BoneParts.Slab(r, kind % 2 == 0 ? BoneSkin.Ochre : CityLooks.PaleHide, new Vector3(0f, 0.04f, 0f), new Vector3(1.7f, 0.04f, 0.16f), Quaternion.identity);
                BoneHomes.Goods(r, new Vector3(0f, 0.06f, 0.28f), goods, seed);
                BoneHomes.Goods(r, new Vector3(0.05f, 0.06f, -0.3f), goods, seed + 9);
                BoneParts.Basket(r, new Vector3(-1.2f, 0f, -0.5f), 0.46f, 0.4f, seed, null);
                BoneSkin.Drum(r, new Vector3(1.25f, 0f, -0.45f), 0.44f, 0.4f, seed + 3);
            });
        }
        l.Loose("ambergris censer", 256.4f, 196.6f, 80f, 0.7f, BoneThings.Censer);
    }

    public static readonly Vector2[] Water = { new(219.6f, 169.4f), new(283f, 194.6f), new(171f, 236f), new(223.6f, 268.6f), new(230.6f, 211f), new(301.6f, 239.4f), new(312f, 186.6f), new(150f, 258f) };

    static void Wells(Laying l)
    {
        void Well(float x, float z, float size, bool great) => l.Loose("a well", x, z, 20f, great ? 1.7f : 1.15f, (r, seed) =>
        {
            float reach = 0.72f * size;
            for (int i = 0; i < 9; i++)
                for (int k = 0; k < 2; k++)
                {
                    float a = 2f * Mathf.PI * (i + 0.5f * k) / 9f;
                    BoneSkin.Drum(r, new Vector3(Mathf.Cos(a) * reach, -0.1f + 0.4f * k, Mathf.Sin(a) * reach), 0.56f * size, 0.43f, seed + i * 3 + k, k == 0 && i % 2 == 0 ? BoneSkin.Moss : null);
                }
            r.near.Add(new KitSolid(SolidShape.Smooth, CityLooks.Slate, r.parts.Count - 1, new Vector3(0f, 0.42f, 0f), new Vector3(reach * 1.8f, 0.04f, reach * 1.8f), Quaternion.identity, 20));
            for (int i = 0; i < 3; i++)
            {
                float a = 2.1f * i + 0.4f;
                BoneSkin.Rib(r, new[] { new Vector3(Mathf.Cos(a) * reach * 1.7f, -0.2f, Mathf.Sin(a) * reach * 1.7f), new Vector3(Mathf.Cos(a) * reach * 1.6f, 1.6f, Mathf.Sin(a) * reach * 1.6f), new Vector3(-Mathf.Cos(a) * 0.2f, 3.1f * size, -Mathf.Sin(a) * 0.2f) }, 0.12f, 0.05f, seed + i);
            }
            BoneParts.Cord(r, new Vector3(0f, 2.7f * size, 0f), new Vector3(0f, 1.2f, 0f), 0.03f);
            BoneParts.Basket(r, new Vector3(0f, 0.9f, 0f), 0.36f, 0.3f, seed);
            BoneParts.Slab(r, BoneSkin.Grey, new Vector3(reach + 0.75f * size, 0.18f, 0f), new Vector3(0.6f, 0.42f, 1.3f), Quaternion.identity, KitPart.Tub);
            BoneParts.Slab(r, CityLooks.Slate, new Vector3(reach + 0.75f * size, 0.38f, 0f), new Vector3(0.42f, 0.05f, 1.1f), Quaternion.identity, KitPart.Tub);
            if (great) BoneSkin.Lamp(r, new Vector3(0.2f, 3f * size, 0f), 0.6f, seed, 1.5f, false, 0.55f);
        }, false);
        for (int i = 0; i < Water.Length; i++) Well(Water[i].x, Water[i].y, i == 0 ? 1.25f : i % 2 == 1 ? 1f : 0.9f, i == 0);
        foreach (var (x, z, turn) in new[] { (225.4f, 167.4f, 40f), (215.4f, 171.4f, 100f), (223.4f, 175.9f, 5f) }) l.Loose("jawbone bench", x, z, turn, 0.75f, (r, seed) => BoneGreat.Bench(r, Vector3.zero, 0f, 2.2f, seed));
    }

    static void Greens(Laying l)
    {
        void Play(Vector2 green, params (string name, float x, float z, float turn, float reach)[] things)
        {
            foreach (var (name, x, z, turn, reach) in things)
            {
                var p = green + new Vector2(x, z);
                if (!l.Free(p, reach * 0.8f)) continue;
                var r = BonePlay.Make(name);
                r.nearOnly = true;
                l.taken.Add((p, reach));
                var by = Quaternion.Euler(0f, turn, 0f) * new Vector3(r.frontage * 0.5f, 0f, r.depth * 0.5f);
                l.pieces.Add((r, new Vector3(p.x - by.x, l.High(p), p.y - by.z), turn));
            }
        }
        Play(BoneLandingWays.NewaGreen.at, ("sand ring", 3.4f, 4f, 0f, 1.7f), ("rib swing", -4.4f, 4.2f, 35f, 1.3f), ("vertebra stepping stones", 3.6f, -3.8f, -20f, 1.5f), ("jaw-bone climbing arch", -3.4f, -4f, 70f, 1.5f));
        Play(BoneLandingWays.Green.at, ("vertebra stepping stones", 2.4f, 2.8f, -20f, 1.4f), ("rib swing", -3f, 2.2f, 35f, 1.2f), ("jaw-bone climbing arch", -2.4f, -2.8f, 70f, 1.4f));
        var g = BoneLandingWays.NewaGreen.at;
        l.taken.Add((g + new Vector2(0.4f, 5.4f), 1.3f));
        l.Put("the slide", g.x - 0.4f, g.y + 4.6f, 20f, (r, seed) =>
        {
            foreach (int s in new[] { -1, 1 }) BoneSkin.Rib(r, new[] { new Vector3(s * 0.3f, 0.05f, -1.6f), new Vector3(s * 0.33f, 0.5f, -0.6f), new Vector3(s * 0.33f, 1.35f, 0.5f), new Vector3(s * 0.3f, 1.75f, 1.1f) }, 0.1f, 0.08f, seed + s, BoneSkin.Ivory);
            foreach (bool back in new[] { false, true }) new Grown(r).Sheet(1, 5, (i, j) => new Vector3((i - 0.5f) * 0.56f, 0.02f + 1.6f * Mathf.Pow(j / 5f, 1.4f), Mathf.Lerp(-1.6f, 1.0f, j / 5f)), (_, _) => BoneSkin.Honey, false, back);
            BoneSkin.Stair(r, new Vector3(0f, 0f, 2.6f), new Vector3(0f, 1.6f, 1.15f), 0.6f, false);
        }, near: true);
        foreach (var (x, z, turn) in new[] { (g.x + 6.4f, g.y + 1.2f, 0f), (g.x - 6.6f, g.y - 1.6f, 0f), (BoneLandingWays.Green.at.x + 5f, BoneLandingWays.Green.at.y, 0f) }) l.Loose("jawbone bench", x, z, turn, 0.75f, (r, seed) => BoneGreat.Bench(r, Vector3.zero, 90f, 2.4f, seed));
    }

    static void Works(Laying l)
    {
        foreach (var (what, x, z, turn, reach) in new (string, float, float, float, float)[]
        {
            ("ribs", 187.4f, 266.6f, 0f, 1.5f), ("ribs", 148f, 263.5f, 80f, 1.6f), ("ribs", 158.5f, 263f, 95f, 1.6f), ("ribs", 171.6f, 263.6f, 10f, 1.5f), ("heap", 162f, 259.4f, 0f, 1.1f), ("heap", 201.4f, 262f, 0f, 1.1f), ("heap", 128f, 272f, 0f, 1.1f),
            ("baleen", 134f, 262f, 170f, 1.3f), ("baleen", 131f, 267f, 120f, 1.3f), ("baleen", 146.4f, 267f, 160f, 1.3f), ("pots", 201f, 266.4f, 0f, 0.9f), ("pots", 160.4f, 275.6f, 0f, 0.9f), ("pots", 143f, 276.6f, 0f, 0.9f), ("pots", 194f, 268f, 0f, 0.8f),
            ("baskets", 175.6f, 274.8f, 60f, 0.8f), ("nets", 166f, 281f, 0f, 0.9f), ("nets", 178f, 278.6f, 0f, 0.9f), ("midden", 141f, 249f, 30f, 1.3f), ("midden", 176f, 247f, 70f, 1.3f), ("nets", 317f, 274f, 0f, 0.9f), ("baskets", 311f, 267f, 0f, 0.9f), ("bales", 288f, 201f, 40f, 0.9f),
        }) l.Loose(what, x, z, turn, what == "ribs" ? 2.6f : reach, (r, seed) => Small(r, seed, what));
        foreach (var (x, z, turn, length, fish) in new[] { (136f, 286f, 60f, 10.8f, false), (131f, 292f, 58f, 8.1f, false), (163f, 276.4f, 0f, 8.1f, true), (290f, 263.5f, 96f, 10.8f, false), (293f, 276f, 88f, 8.1f, false), (331f, 262f, 20f, 8.1f, false), (310f, 262.4f, 100f, 5.4f, true), (146f, 246f, 170f, 8.1f, false), (143f, 235f, 180f, 8.1f, true), (276f, 256f, 92f, 10.8f, true), (276f, 251f, 92f, 8.1f, false) })
        {
            var way = Quaternion.Euler(0f, turn, 0f) * Vector3.forward;
            bool clear = true;
            for (float s = 0f; s <= length; s += 0.9f) clear &= l.Free(new Vector2(x + way.x * s, z + way.z * s), 1.1f);
            if (!clear) continue;
            for (float s = 0f; s <= length; s += 1.2f) l.taken.Add((new Vector2(x + way.x * s, z + way.z * s), 1.1f));
            l.Put(fish ? "fish rack" : "kelp rack", x, z, turn, (r, seed) => BoneThings.Rack(r, seed, length, 2.7f, fish));
        }
        l.Loose("harpoon rack", 145.6f, 273.6f, 0f, 1f, BoneThings.HarpoonRack);
        l.Loose("harpoon rack", 243.4f, 272.4f, 80f, 1f, BoneThings.HarpoonRack);
        l.Loose("ambergris censer", 215.5f, 118.5f, 30f, 0.9f, BoneThings.Censer);
    }

    static void Boats(Laying l)
    {
        foreach (var (x, z, turn, length, cargo) in new[] { (212f, 286.8f, 88f, 8.6f, true), (229.5f, 287f, 93f, 9f, false), (229f, 290f, 86f, 8.4f, true), (246.5f, 286.9f, 91f, 8.8f, false), (175.4f, 291f, 12f, 8f, false), (256f, 300f, 40f, 8.6f, false), (219f, 341f, 170f, 9f, true) })
            l.Put("whale boat, afloat", x, z, turn, (r, seed) => BoneThings.Boat(r, seed, length, true, cargo), level: -0.32f);
        foreach (var (x, z, turn, length) in new[] { (184f, 280.6f, 8f, 8.4f), (190.5f, 281f, -6f, 8f), (122f, 289f, 22f, 8f), (276f, 279.6f, 14f, 7.6f), (313f, 281f, -12f, 8f) })
        {
            l.taken.Add((new Vector2(x, z), 3f));
            l.Put("whale boat, drawn up", x, z, turn, (r, seed) =>
            {
                BoneThings.Boat(r, seed, length, U(seed, 3, 9151) < 0.5f, false);
                foreach (float s in new[] { -1f, 1f }) foreach (float at in new[] { -1.8f, 1.6f }) BoneSkin.Rod(r, BoneSkin.Grey, new Vector3(s * 1.5f, -0.45f, at), new Vector3(s * 0.85f, 0.5f, at), 0.06f);
            }, up: 0.12f);
        }
    }

    static readonly Vector2[] wallWest = { new(111f, 304f), new(113f, 288f), new(118f, 262f), new(127f, 234f), new(138f, 206f), new(152f, 184f), new(166f, 162f), new(175f, 142f), new(177f, 124f), new(178f, 106f), new(192f, 84f), new(212f, 60f), new(238f, 40f), new(268f, 32f), new(296f, 42f), new(313f, 66f), new(322f, 94f), new(338f, 122f), new(353f, 146f), new(357f, 176f), new(352f, 206f), new(350f, 232f), new(352f, 256f), new(351f, 282f), new(350f, 303f) };
    public static readonly (float at, string name)[] WallGates = { (0.093f, "the tail gate"), (0.735f, "the hill gate") };

    static void TownWall(Laying l)
    {
        var line = SettlementSums.Curve(wallWest, 5);
        var along = new float[line.Length];
        for (int i = 1; i < line.Length; i++) along[i] = along[i - 1] + Vector2.Distance(line[i - 1], line[i]);
        float whole = along[^1];
        Vector2 At(float s, out Vector2 way)
        {
            int i = 1;
            while (i < line.Length - 1 && along[i] < s) i++;
            way = (line[i] - line[i - 1]).normalized;
            return Vector2.Lerp(line[i - 1], line[i], (s - along[i - 1]) / Mathf.Max(1e-3f, along[i] - along[i - 1]));
        }
        const float each = 6f;
        int n = Mathf.RoundToInt(whole / each);
        for (int k = 0; k < n; k++)
        {
            float s0 = whole * k / n, s1 = whole * (k + 1f) / n;
            if (WallGates.Any(g => Mathf.Abs((s0 + s1) * 0.5f - g.at * whole) < each)) continue;
            Vector2 a = At(s0, out _), b = At(s1, out _);
            if (l.High(a) < 0.2f && l.High(b) < 0.2f) continue;
            float base_ = l.High(a), fall = l.High(b) - base_;
            for (float t = 0.2f; t < 1f; t += 0.2f) l.taken.Add((Vector2.Lerp(a, b, t), 1f));
            l.Put("the rib wall", a.x, a.y, 0f, (r, seed) =>
            {
                Vector3 to = new(b.x - a.x, fall, b.y - a.y);
                var flat = new Vector3(to.x, 0f, to.z).normalized;
                var out_ = Vector3.Cross(flat, Vector3.up);
                var turn = Quaternion.LookRotation(to.normalized, Vector3.up);
                BoneParts.Slab(r, BoneSkin.Grey, to * 0.5f + Vector3.up * 0.35f, new Vector3(0.95f, 1.7f, to.magnitude + 0.2f), turn, KitPart.Wall);
                for (int j = 0; j < 4; j++)
                {
                    var foot = to * ((j + 0.5f) / 4f);
                    float high = 3.4f + 0.9f * U(seed, j, 9161);
                    BoneSkin.Rib(r, new[] { foot + Vector3.up * 0.2f, foot + Vector3.up * high * 0.45f - out_ * 0.55f, foot + Vector3.up * high * 0.8f - out_ * 0.5f, foot + Vector3.up * high - out_ * 0.05f }, 0.19f, 0.07f, seed + j, null, 0.2f, 6, 6);
                }
                r.Begin(KitPart.Screen, BoneParts.Baleen);
                BoneParts.Slab(r, BoneParts.Baleen, to * 0.5f + Vector3.up * 1.75f - out_ * 0.25f, new Vector3(0.08f, 1.3f, to.magnitude), turn);
            });
        }
        foreach (var (at, name) in WallGates)
        {
            var p = At(at * whole, out var way);
            l.taken.Add((p, 5f));
            l.Put(name, p.x, p.y, Heading(Right(way)), (r, seed) =>
            {
                foreach (int s in new[] { -1, 1 })
                {
                    BoneSkin.Drum(r, new Vector3(s * 4.2f, -0.6f, 0f), 2.6f, 2.2f, seed + s, BoneSkin.Grey);
                    BoneSkin.Drum(r, new Vector3(s * 4.2f, 1.6f, 0f), 2.3f, 1.9f, seed + s + 3);
                    BoneSkin.Rib(r, new[] { new Vector3(s * 3.6f, 0f, 0f), new Vector3(s * 4f, 3f, 0f), new Vector3(s * 2.6f, 6f, 0f), new Vector3(-s * 0.5f, 7.6f, 0.1f * s), new Vector3(-s * 2f, 9f, 0.1f * s) }, 0.5f, 0.16f, seed + s, BoneSkin.Ivory, 0.1f, 8, 12);
                    BoneSkin.Lamp(r, new Vector3(s * 2.6f, 4.7f, 0f), 0.9f, seed, 1.8f, false, 0.55f);
                }
            });
        }
        foreach (var (at, coast) in new[] { (0.006f, true), (0.994f, true), (0.22f, false), (0.37f, false), (0.52f, false), (0.63f, false), (0.86f, false) })
        {
            var p = At(at * whole, out var way);
            l.taken.Add((p, 3.5f));
            l.Put(coast ? "coastal tower" : "watchtower", p.x, p.y, Heading(Right(way)), (r, seed) =>
            {
                float wide = coast ? 4.6f : 2.9f, high = coast ? 6.8f : 3.6f, deck = coast ? high : 7f;
                int rows = Mathf.RoundToInt(high / 1.15f);
                for (int k = 0; k < rows; k++) BoneSkin.Drum(r, new Vector3(0.12f * KitNoise.Hash(seed, k, 9171), -0.8f + (high + 0.8f) * k / rows, 0f), wide * (1f - 0.02f * k), (high + 0.8f) / rows, seed + k, k == 0 ? BoneSkin.Moss : null, false, 0.92f);
                if (!coast)
                    foreach (var (x, z) in new[] { (-1f, -1f), (1f, -1f), (1f, 1f), (-1f, 1f) }) BoneSkin.Rib(r, new[] { new Vector3(x * 1.1f, high - 0.6f, z * 1.1f), new Vector3(x * 1.5f, high + 1.6f, z * 1.5f), new Vector3(x * 1.4f, deck, z * 1.4f) }, 0.2f, 0.14f, seed);
                BoneParts.Slab(r, BoneSkin.Honey, new Vector3(0f, deck + 0.05f, 0f), new Vector3(wide * 1.18f, 0.2f, wide * 1.18f), Quaternion.Euler(0f, 12f, 0f), KitPart.Decking);
                for (int k = 0; k < 12; k++)
                {
                    float a = 0.5236f * k, reach = wide * 0.6f;
                    BoneSkin.Rib(r, new[] { new Vector3(Mathf.Cos(a) * reach, deck, Mathf.Sin(a) * reach), new Vector3(Mathf.Cos(a) * reach * 1.12f, deck + 1.35f, Mathf.Sin(a) * reach * 1.12f) }, 0.08f, 0.04f, seed + k, null, 0f, 5, 2);
                }
                foreach (int s in new[] { -1, 1 }) BoneSkin.Rib(r, new[] { new Vector3(s * wide * 0.5f, deck, 0f), new Vector3(s * wide * 0.52f, deck + 2f, 0f), new Vector3(s * 0.2f, deck + 3.6f, 0f), new Vector3(-s * 0.9f, deck + 4.6f, 0f) }, 0.24f, 0.08f, seed + s, BoneSkin.Ivory);
                BoneSkin.Lamp(r, new Vector3(0f, deck + 3.4f, 0f), 1.2f, seed, 2.6f, false, 0.6f);
            });
        }
    }

    static void Lamps(Laying l)
    {
        void Post(Vector2 q, float turn, float high) => l.Put("rib hoop lamp", q.x, q.y, turn, (r, seed) =>
        {
            BoneSkin.Drum(r, new Vector3(0f, -0.15f, 0f), 0.46f, 0.42f, seed);
            BoneSkin.Rib(r, new[] { new Vector3(0f, 0.1f, 0f), new Vector3(-0.1f, high * 0.5f, 0f), new Vector3(0f, high * 0.86f, 0f), new Vector3(0.3f, high, 0f), new Vector3(0.62f, high - 0.08f, 0f) }, 0.095f, 0.035f, seed, null, 0f, 6, 8);
            BoneSkin.Lamp(r, new Vector3(0.55f, high - 0.04f, 0f), 0.42f, seed, 1.4f, false, 0.55f);
        });
        void Line(string name, float from, float every, float high)
        {
            var way = BoneLandingWays.Of(name);
            int side = 1;
            for (float s = from; s < way.Length - 1f; s += every, side = -side)
            {
                var p = way.At(s, out var along, out _);
                foreach (int k in new[] { 1, -1 })
                {
                    var across = Right(along) * (side * k);
                    bool set = false;
                    foreach (float more in new[] { 0f, 1f, -1f, 2f, -2f, 3f, -3f })
                    {
                        var q = way.At(Mathf.Clamp(s + more, 0.5f, way.Length - 0.5f), out _, out _) + across * (way.half + 0.32f);
                        if (!l.Free(q, 0.22f)) continue;
                        l.taken.Add((q, 0.3f));
                        Post(q, Heading(across) + 90f, high);
                        set = true;
                        break;
                    }
                    if (set) break;
                }
            }
        }
        Line(BoneLandingWays.Road, 8f, 21f, 2.9f);
        Line(BoneLandingWays.Strand, 6f, 18f, 2.9f);
        Line(BoneLandingWays.Brow, 3f, 7f, 2.8f);
        Line("the brow walk", 6f, 18f, 2.7f);
        Line(BoneLandingWays.Pos, 34f, 16f, 2.7f);
        Line(BoneLandingWays.Newa, 10f, 17f, 2.6f);
        Line(BoneLandingWays.Comb, 4f, 17f, 2.7f);
        Line(BoneLandingWays.Spine, 5f, 11f, 3.1f);
        Line("the green path", 14f, 16f, 2.6f);
        foreach (var (x, z) in new[] { (206f, 280.6f), (238f, 280.8f), (254f, 280.6f), (219f, 280.8f), (205f, 121.5f), (220.6f, 121f), (213f, 101f), (203f, 226f), (320f, 243f) })
            if (l.Free(new Vector2(x, z), 0.25f)) Post(new Vector2(x, z), 30f * x, 3f);
    }

    static void Yards(Laying l)
    {
        int n = 0;
        foreach (var h in BoneLanding.Houses.Where(h => h.lived && h.kit is BoneLandingKit.RibHouse or BoneLandingKit.KelpHut))
        {
            n++;
            Vector2 At(float a, float b) => h.at + h.Across * a - h.Front * (h.deep * 0.5f + b);
            string trade = h.trade;
            string own = trade switch { "whaler" => "ribs", "rib-setter" => "ribs", "rib carrier" => "heap", "fisher" or "net mender" or "crab catcher" => "nets", "comb cutter" or "baleen splitter" => "baleen", "kelp-cutter" or "kelp-layers" or "kelp raker" => "baskets", _ => n % 3 == 0 ? "pots" : n % 3 == 1 ? "baskets" : "few pots" };
            var p = At(1.1f, 1.7f);
            l.Loose(own, p.x, p.y, 50f * n, own is "ribs" ? 2f : 0.85f, (r, seed) => Small(r, seed, own), true, false, 7);
            var q = At(-1.4f, 2.2f);
            int kind = n % 4;
            l.Loose("a drying line", q.x, q.y, Heading(h.Across) - 90f, 1.4f, (r, seed) =>
            {
                foreach (float x in new[] { -1.4f, 1.4f }) BoneSkin.Rib(r, new[] { new Vector3(x, -0.2f, 0f), new Vector3(x * 1.08f, 1.1f, 0f), new Vector3(x * 0.96f, 2.1f, 0f) }, 0.08f, 0.045f, seed);
                BoneSkin.Rod(r, BoneSkin.Honey, new Vector3(-1.6f, 1.98f, 0f), new Vector3(1.6f, 2.02f, 0f), 0.04f);
                for (int i = 0; i < 7; i++)
                {
                    var at = new Vector3(-1.2f + 0.4f * i, 1.96f, 0f);
                    if (kind == 0) BoneSkin.Fish(r, at, 0.6f, 0f, seed + i);
                    else if (kind == 1 && i % 2 == 0)
                        foreach (bool back in new[] { false, true }) new Grown(r).Sheet(3, 3, (u, v) => at + new Vector3((u / 3f - 0.5f) * 0.7f, -0.36f * v, 0.05f * Mathf.Sin(u * 2f + v + i)), (_, _) => i == 2 ? BoneSkin.Ochre : i == 4 ? CityLooks.Woad : CityLooks.Linen, false, back);
                    else if (kind >= 2) BoneParts.Slab(r, i % 2 == 0 ? BoneParts.Kelp : BoneParts.OldKelp, at + Vector3.down * 0.45f, new Vector3(0.22f, 0.9f + 0.25f * U(seed, i, 9181), 0.03f), Quaternion.Euler(3f, 20f * i, 0f));
                }
            }, true, false, 7);
            for (int k = 0; k < 10; k++)
            {
                var g = At(-2f + 0.55f * (k % 5) * (h.wide / 5f), 3.4f + 0.7f * (k / 5));
                if (l.Free(g, 0.2f)) l.Put(n % 2 == 0 ? "sea kale" : "beach rye", g.x, g.y, 70f * k, (r, seed) => BoneThings.Plant(r, seed, n % 2 == 0), near: true);
            }
            var f = At(h.wide * 0.5f - 0.1f, 4.6f);
            Fence(l, At(-h.wide * 0.5f, 4.9f), f);
        }
    }

    public static readonly (float x, float z)[] YardFires = { (257.4f, 243.8f), (222f, 190.6f), (297.4f, 249.4f) };

    static void Listening(Laying l)
    {
        var hall = BoneLanding.Houses.First(h => h.kit is BoneLandingKit.RibHall);
        for (int i = 0; i < 11; i++)
        {
            float a = (i - 5f) * 0.29f, reach = 13.5f + 1.2f * (i % 2);
            var p = hall.at - hall.Front * (hall.deep * 0.5f - 8f + reach * Mathf.Cos(a)) + hall.Across * (reach * 1.1f * Mathf.Sin(a));
            l.Loose("a listener's rib", p.x, p.y, Heading(hall.Front) + a * Mathf.Rad2Deg, 0.7f, (r, seed) =>
            {
                float high = 3.4f + 1.9f * U(seed, 1, 9411);
                BoneSkin.Drum(r, new Vector3(0f, -0.3f, 0f), 0.95f, 0.6f, seed, i % 3 == 0 ? BoneSkin.Moss : null);
                BoneSkin.Rib(r, new[] { new Vector3(0f, 0f, 0f), new Vector3(0f, high * 0.4f, -0.35f), new Vector3(0f, high * 0.8f, -0.05f), new Vector3(0f, high, 0.55f) }, 0.17f, 0.06f, seed, null, 0.2f);
                foreach (bool back in new[] { false, true }) new Grown(r).Sheet(2, 4, (u, v) => new Vector3((u / 2f - 0.5f) * 0.42f, high * 0.84f - 0.42f * v, 0.12f + 0.05f * Mathf.Sin(u + v * 1.3f)), (_, v) => v == 1 ? CityLooks.Linen : BoneSkin.Ochre, false, back);
                if (i % 2 == 0) BoneSkin.Lamp(r, new Vector3(0.62f, 0.32f, 0.3f), 0f, seed, 1f, false, 0.35f);
            }, false);
        }
    }

    static void Cargo(Laying l)
    {
        int n = 0;
        foreach (var (x, z, what) in new[] { (233.6f, 272.4f, "bales"), (235f, 270.8f, "few pots"), (222.6f, 273.4f, "nets"), (221.4f, 270.9f, "baskets"), (237.8f, 273.6f, "ribs"), (239.8f, 267.6f, "baskets"), (185.4f, 267.4f, "bales"), (158f, 268.6f, "baleen"), (176f, 268.4f, "few pots"), (173.6f, 276f, "nets"), (166f, 267.8f, "planks"), (164.6f, 276.4f, "heap") })
        {
            int turn = 47 * n++;
            l.Loose(what, x, z, turn, what is "ribs" ? 1.9f : 0.95f, (r, seed) => Small(r, seed, what));
        }
    }

    static void Hearths(Laying l)
    {
        foreach (var (x, z) in YardFires)
            l.Loose("a yard's fire", x, z, 0f, 0.8f, (r, seed) =>
            {
                for (int k = 0; k < 7; k++) BoneSkin.Drum(r, new Vector3(0.5f * Mathf.Cos(0.898f * k), -0.05f, 0.5f * Mathf.Sin(0.898f * k)), 0.32f, 0.28f, seed + k, k % 3 == 0 ? CityLooks.Soot : null);
                BoneHomes.Flame(r, new Vector3(0f, 0.05f, 0f), 0.5f, seed);
                BoneSkin.Drum(r, new Vector3(0f, 0.52f, 0f), 0.44f, 0.3f, seed + 20, CityLooks.Soot);
                foreach (float a in new[] { 0.4f, 2.5f, 4.6f }) BoneSkin.Rib(r, new[] { new Vector3(0.75f * Mathf.Cos(a), 0f, 0.75f * Mathf.Sin(a)), new Vector3(0.45f * Mathf.Cos(a), 0.8f, 0.45f * Mathf.Sin(a)), new Vector3(-0.06f * Mathf.Cos(a), 1.5f, -0.06f * Mathf.Sin(a)) }, 0.05f, 0.035f, seed);
                BoneSkin.Smoke(r, new Vector3(0f, 1.3f, 0f), 0.45f);
            });
    }

    static void Fence(Laying l, Vector2 a, Vector2 b, float tall = 1.15f)
    {
        float length = Vector2.Distance(a, b);
        int pieces = Mathf.Max(1, Mathf.RoundToInt(length / 1.7f));
        for (int k = 0; k < pieces; k++)
        {
            Vector2 p = Vector2.Lerp(a, b, k / (float)pieces), q = Vector2.Lerp(a, b, (k + 1f) / pieces);
            if (!l.Free(p, 0.18f) || !l.Free(q, 0.18f) || !l.Free((p + q) * 0.5f, 0.18f)) continue;
            float end = l.High(q) - l.High(p);
            if (Mathf.Abs(end) > 1f) continue;
            l.Put("rib fence", p.x, p.y, 0f, (r, seed) =>
            {
                Vector3 to = new(q.x - p.x, end, q.y - p.y);
                for (int i = 0; i < 4; i++) BoneSkin.Rod(r, BoneSkin.BoneOf(seed + i, 0.4f), to * ((i + 0.5f) / 4f) - Vector3.up * 0.2f, to * ((i + 0.5f) / 4f) + new Vector3(0.1f * KitNoise.Hash(seed, i, 9185), tall * (0.75f + 0.35f * U(seed, i, 9187)), 0.1f * KitNoise.Hash(seed, i, 9189)), 0.06f, 0.03f);
                BoneSkin.Rod(r, BoneSkin.Honey, Vector3.up * tall * 0.62f, to + Vector3.up * tall * 0.65f, 0.045f, 0.04f);
            }, near: true);
        }
    }

    static void Edges(Laying l)
    {
        void Run(params (float x, float z)[] points)
        {
            for (int i = 1; i < points.Length; i++) Fence(l, new Vector2(points[i - 1].x, points[i - 1].z), new Vector2(points[i].x, points[i].z), 0.95f);
        }
        Run((216f, 126.5f), (225f, 132f), (237f, 135.4f), (250f, 131f), (265f, 126.4f), (279f, 125.4f));
        Run((324f, 184.6f), (340f, 171f), (340.2f, 154f), (326f, 141f), (306f, 134.4f), (296f, 128.6f));
        Run((286f, 186f), (298f, 187f), (310f, 183f));
        Run((189f, 229f), (197f, 230.4f), (205f, 229f));
        Run((189f, 213.4f), (197f, 212.6f), (205f, 213f));
        foreach (var (x, z, turn) in new[] { (246f, 131f, -14f), (256f, 128.6f, -18f), (270f, 125f, -4f), (207f, 104f, 60f) }) l.Loose("jawbone bench", x, z, turn, 0.8f, (r, seed) => BoneGreat.Bench(r, Vector3.zero, 0f, 2.6f, seed));
        foreach (var (x, z, turn, high) in new[] { (170f, 178f, 60f, 6f), (236f, 148f, 80f, 5f), (300f, 160f, 80f, 4.6f), (185f, 172f, 75f, 5.4f) })
            for (int i = 0; i < 6; i++)
            {
                var o = Quaternion.Euler(0f, turn, 0f) * new Vector3(0f, 0f, 2.4f * i);
                var p = new Vector2(x + o.x, z + o.z);
                int k = i;
                l.Loose("bones of the hill", p.x, p.y, turn, 0.5f, (r, seed) =>
                {
                    float h = high * (0.55f + 0.5f * Mathf.Sin(Mathf.PI * (k + 0.6f) / 6f));
                    BoneSkin.Rib(r, new[] { new Vector3(-0.1f, -0.8f, 0f), new Vector3(-0.2f, h * 0.4f, 0f), new Vector3(h * 0.12f, h * 0.75f, 0.15f), new Vector3(h * 0.4f, h, 0.3f) }, 0.32f, 0.11f, seed, null, 0.35f, 7, 8);
                }, false, false, 1);
            }
    }

    static void Gardens(Laying l)
    {
        int n = 0;
        foreach (var g in BoneLanding.Gardens)
        {
            n++;
            bool kale = n % 3 == 0;
            var by = Quaternion.Euler(0f, g.turn, 0f);
            for (float b = -g.deep * 0.5f + 0.7f; b < g.deep * 0.5f - 0.3f; b += 1.1f)
            {
                float row = b;
                l.Put("a garden row", g.x, g.z, g.turn, (r, seed) =>
                {
                    BoneParts.Slab(r, BoneSkin.Turf, new Vector3(0f, 0.03f, row), new Vector3(g.wide - 1f, 0.24f, 0.5f), Quaternion.identity);
                    for (float a = -g.wide * 0.5f + 0.7f; a < g.wide * 0.5f - 0.5f; a += kale ? 0.7f : 0.45f)
                    {
                        float high = kale ? 0.4f : 0.7f + 0.3f * U(seed, (int)(a * 9f), 9191);
                        r.near.Add(new KitSolid(SolidShape.Pyramid, kale ? CityLooks.LeafDeep : BoneParts.Rye, r.parts.Count - 1, new Vector3(a, high * 0.5f + 0.1f, row), new Vector3(kale ? 0.5f : 0.14f, high, kale ? 0.4f : 0.12f), Quaternion.Euler(8f * KitNoise.Hash(seed, (int)(a * 7f), 9193), 60f * a, 0f), 6));
                    }
                });
            }
        }
    }

    static void Fronts(Laying l)
    {
        foreach (var h in BoneLanding.Houses.Where(h => h.kit is BoneLandingKit.RibHouse or BoneLandingKit.KelpHut))
        {
            int seed = h.Seed;
            foreach (float s in new[] { -1f, 1f })
            {
                float u = U(seed, (int)s + 2, 9201);
                if (h.form == "shop" && s * BoneHouses.Hand(seed) > 0f || h.form == "inn") continue;
                var p = h.at + h.Front * (h.deep * 0.5f - 0.1f) + h.Across * (s * (h.wide * 0.5f - 0.35f));
                if (Vector2.Distance(p, h.Door) < 1.05f || u > 0.72f) continue;
                string what = u < 0.3f ? "rye" : u < 0.5f ? "drum" : "few pots";
                if (BoneLandingWays.All.Any(w => w.Off(p, out _, out _) < w.half * 0.8f + 0.28f)) continue;
                l.Put("by the door", p.x, p.y, 200f * u, (r, k) =>
                {
                    if (what == "few pots") BoneParts.Pot(r, Vector3.zero, 0.4f, 0.5f, k, true);
                    else Small(r, k, what);
                }, near: true);
            }
        }
        var inn = BoneLanding.Houses.First(h => h.form == "inn");
        foreach (var (a, b) in new[] { (-2.6f, 2.4f), (2.7f, 2.6f) })
        {
            var p = inn.Door + inn.Across * a + inn.Front * b;
            l.Loose("the inn's bench", p.x, p.y, Heading(inn.Across), 0.8f, (r, seed) => BoneGreat.Bench(r, Vector3.zero, 90f, 2.2f, seed));
        }
    }

    static void Folk(Laying l)
    {
        foreach (var f in BoneFolk.All)
        {
            var r = BoneFolk.Drawn(f);
            float up = float.IsNaN(f.level) ? Mathf.Max(l.High(f.at), 0f) : f.level;
            l.pieces.Add((r, new Vector3(f.at.x, up, f.at.y), f.turn));
        }
    }

    static void Birds(Laying l)
    {
        foreach (var (x, z, up, turn) in new[] { (212f, 283.9f, 0.4f, 20f), (228.8f, 283.9f, 0.4f, 190f), (251f, 283.9f, 0.4f, 80f), (208.4f, 280.2f, 0f, 130f), (168.6f, 293f, 0.05f, 40f), (171f, 290.5f, 0.04f, 200f) })
            l.Put("a gull", x, z, turn, (r, seed) => BoneParts.Gull(r, Vector3.zero, 0f, seed), up: up, level: z > 288f ? 1.95f : 1.6f, near: true);
    }
}
