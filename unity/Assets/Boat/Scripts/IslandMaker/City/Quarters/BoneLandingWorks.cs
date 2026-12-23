using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// What stands in the bone city's landing quarter that is no building, each a building kit recipe with the place it is laid at: the quay and its bollards, the fish landing on its piers, the jaw gate over the spine's foot, the retaining walls of whole vertebrae the yards' earthwork asks for, the steps at the doors, the two stairs of vertebrae, the Old One (the whale's skeleton the way up runs inside of) with its skull at the look-out, the boats, the racks, the lamps, the ribs that cross over the narrow lanes with kelp and fish hung from them, the well, the play green, the fences along the drops, and what the people make, mend, sell and leave lying, in clusters by the rule of who works there. Nothing loose is laid in a way, a doorway or a building (Free).
public static class BoneLandingWorks
{
    sealed class Laying
    {
        public readonly GroundWorks ground;
        public readonly List<(KitRecipe recipe, Vector3 corner, float turn)> pieces = new();
        public readonly List<(Vector2 from, Vector2 to)> doors = new();
        public readonly List<(Vector2 at, float reach)> taken = new();
        public int seed = 1;

        public Laying(GroundWorks ground)
        {
            this.ground = ground;
            foreach (var h in BoneLanding.Houses)
            {
                var path = BoneLanding.DoorPath(h).line;
                for (int i = 1; i < path.Length; i++) doors.Add((path[i - 1], path[i]));
            }
        }

        public float High(Vector2 p) => ground.Height(p.x, p.y);

        public bool Free(Vector2 p, float reach)
        {
            foreach (var w in BoneLandingWays.All)
                if (w.Off(p, out _, out _) < w.half + reach) return false;
            foreach (var h in BoneLanding.Houses)
            {
                var d = p - h.at;
                float x = Mathf.Abs(d.x * -h.Front.y + d.y * h.Front.x) - h.wide * 0.5f, z = Mathf.Abs(Vector2.Dot(d, h.Front)) - h.deep * 0.5f;
                if (Mathf.Max(x, z) < reach + 0.1f) return false;
            }
            foreach (var (a, b) in doors)
            {
                var ab = b - a;
                float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / Mathf.Max(ab.sqrMagnitude, 1e-6f));
                if (Vector2.Distance(p, a + ab * t) < reach + 0.55f) return false;
            }
            foreach (var (at, r) in taken)
                if (Vector2.Distance(at, p) < reach + r) return false;
            return true;
        }

        public void Put(string type, float x, float z, float turn, Action<KitRecipe, int> make, float up = 0f, float level = float.NaN)
        {
            var r = BoneParts.Piece(type, ++seed);
            make(r, seed * 131 + 7);
            pieces.Add((r, new Vector3(x, (float.IsNaN(level) ? High(new Vector2(x, z)) : level) + up, z), turn));
        }

        public bool Loose(string type, float x, float z, float turn, float reach, Action<KitRecipe, int> make)
        {
            for (int k = 0; k < 13; k++)
            {
                float a = k * 2.399f, off = k == 0 ? 0f : 0.35f * Mathf.Sqrt(k) * (0.6f + reach * 0.5f);
                var p = new Vector2(x + Mathf.Cos(a) * off, z + Mathf.Sin(a) * off);
                if (!Free(p, reach)) continue;
                taken.Add((p, reach * 0.8f));
                Put(type, p.x, p.y, turn, make);
                return true;
            }
            return false;
        }
    }

    static float U(int seed, int k, int salt) => BoneParts.U(seed, k, salt);

    static float Heading(Vector2 way) => Mathf.Atan2(way.x, way.y) * Mathf.Rad2Deg;

    public static List<(KitRecipe recipe, Vector3 corner, float turn)> Of(GroundWorks ground)
    {
        var l = new Laying(ground);
        Quay(l);
        Landing(l);
        Gate(l);
        Walls(l);
        DoorSteps(l);
        Stair(l, BoneLandingWays.Of(BoneLandingWays.Stair));
        Stair(l, BoneLandingWays.Of(BoneLandingWays.Brow));
        OldOne(l);
        Covers(l);
        Bones(l);
        Places(l);
        Boats(l);
        Overhead(l);
        Racks(l);
        Lamps(l);
        Work(l);
        Doors(l);
        Fences(l);
        Yards(l);
        Gardens(l);
        Stalls(l);
        Strung(l);
        Birds(l);
        return l.pieces;
    }

    static void Quay(Laying l)
    {
        float west = BoneLandingGround.QuayWest - 1f, east = BoneLandingGround.QuayEast + 1f, face = BoneLandingGround.QuayFace, top = BoneLandingWays.Quay.height;
        const float stairAt = 219f;
        for (float x = west; x < east - 0.1f; x += 8f)
        {
            float x0 = x, x1 = Mathf.Min(east, x + 8f);
            l.Put("quay wall", x0, face + 0.25f, 0f, (r, seed) =>
            {
                BoneParts.Wall(r, new Vector3(x1 - x0, 0f, 0f), Vector3.zero, _ => BoneLandingGround.Dredged - top - 0.5f, _ => 0.06f, 0.9f, 0.78f, seed, (a, y) => Mathf.Abs(x1 - a - stairAt) < 1.1f && y > -1.75f);
                for (float k = 0.35f; k < x1 - x0; k += 0.72f)
                {
                    if (Mathf.Abs(x0 + k - stairAt) < 1.4f || U(seed, (int)(k * 9f), 7501) < 0.13f) continue;
                    BoneParts.Drum(r, U(seed, (int)(k * 9f), 7503) < 0.3f ? BoneParts.OldBone : BoneParts.Vertebra, new Vector3(k, -0.05f, -0.15f), 0.66f, 0.34f + 0.08f * U(seed, (int)(k * 9f), 7505), 50f * k, true);
                }
            }, level: top);
        }
        l.Put("quay steps", stairAt, face + 0.3f, 0f, (r, seed) =>
        {
            for (int i = 0; i < 10; i++) BoneParts.Slab(r, i % 2 == 0 ? BoneParts.OldRib : BoneParts.OldBone, new Vector3(0f, -0.2f * (i + 0.5f) - 0.7f, -0.6f + 0.33f * i), new Vector3(2.1f, 1.5f, 0.36f), Quaternion.identity, KitPart.Stair);
            foreach (float s in new[] { -1f, 1f }) BoneParts.Bowed(r, BoneParts.Rib, new Vector3(s * 1.25f, 0f, -0.7f), new Vector3(s * 1.25f, 1f, 0.2f), Vector3.up * 0.3f, 0.08f, 0.05f, 4);
        }, level: top);
        foreach (float x in new[] { 205f, 212f, 225.5f, 233f, 241f, 249f, 257f })
        {
            l.taken.Add((new Vector2(x, face - 1.1f), 0.5f));
            l.Put("bone bollard", x, face - 1.1f, 40f * x, (r, seed) =>
            {
                BoneParts.Bowed(r, BoneParts.Rib, new Vector3(0f, -0.1f, 0f), new Vector3(0.04f, 0.8f, 0f), Vector3.zero, 0.15f, 0.12f, 1);
                BoneParts.Drum(r, BoneParts.Vertebra, new Vector3(0.04f, 0.74f, 0f), 0.52f, 0.28f, 0f, true);
                BoneParts.Block(r, KitPart.Lashing, CityLooks.Rope, new Vector3(-0.17f, 0.42f, -0.17f), new Vector3(0.2f, 0.6f, 0.17f));
            });
        }
    }

    static void Landing(Laying l)
    {
        const float x = 170f, from = 274.5f, length = 21f, top = 1.95f;
        l.taken.Add((new Vector2(x, 279f), 2.4f));
        l.taken.Add((new Vector2(x, 284f), 2.4f));
        l.Put("the fish landing", x, from, 0f, (r, seed) =>
        {
            for (float z = 0.6f; z < length; z += 3.3f)
                foreach (float s in new[] { -1.4f, 1.4f })
                {
                    float foot = l.High(new Vector2(x + s, from + z)) - top;
                    for (float y = foot - 0.3f; y < -0.35f; y += 0.42f) BoneParts.Drum(r, U(seed, (int)(z * 7f + y * 3f + s), 7511) < 0.4f ? BoneParts.OldBone : BoneParts.Vertebra, new Vector3(s, Mathf.Min(y, -0.62f), z), 0.7f, 0.44f, 40f * y, true);
                    if (s > 0f) BoneParts.Bowed(r, BoneParts.Rib, new Vector3(-2f, -0.2f, z), new Vector3(2f, -0.2f, z), Vector3.zero, 0.13f, 0.11f, 2, KitPart.Beam);
                }
            foreach (float s in new[] { -1.4f, 0f, 1.4f }) BoneParts.Bowed(r, BoneParts.OldRib, new Vector3(s, -0.13f, -0.2f), new Vector3(s, -0.13f, length), Vector3.zero, 0.09f, 0.08f, 5, KitPart.Beam);
            for (int i = 0; i < 74; i++)
            {
                float z = length * i / 74f, more = 0.18f * U(seed, i, 7513);
                BoneParts.Slab(r, U(seed, i, 7515) < 0.4f ? BoneParts.OldRib : BoneParts.Rib, new Vector3(0.1f * KitNoise.Hash(seed, i, 7517), -0.03f, z + 0.12f), new Vector3(3.7f + more, 0.09f, 0.235f), Quaternion.Euler(0f, 1.6f * KitNoise.Hash(seed, i, 7519), 0f), KitPart.Decking);
            }
            for (int i = 0; i < 5; i++) BoneParts.Slab(r, BoneParts.OldBone, new Vector3(0f, -0.14f - 0.16f * i, -0.2f - 0.36f * i), new Vector3(2.8f, 0.24f, 0.44f), Quaternion.identity, KitPart.Stair);
            foreach (float z in new[] { 12.5f, 15.2f, 17.9f })
            {
                var h = new BoneHump(1.6f, 2.7f);
                BoneParts.Pair(r, 0f, z, h, 0.09f, 0.45f, seed + (int)z, BoneParts.Rib, footHigh: 0f, steps: 5);
            }
            foreach (float y in new[] { 1.75f, 2.25f })
                foreach (float s in new[] { -1f, 1f })
                {
                    float at = s * (new BoneHump(1.6f, 2.7f).HalfAt(y) - 0.12f);
                    BoneParts.Bowed(r, BoneParts.OldRib, new Vector3(at, y, 12.3f), new Vector3(at, y, 18.1f), Vector3.zero, 0.035f, 0.03f, 2, KitPart.Beam);
                    if (y > 2f || s < 0f) for (int i = 0; i < 15; i++) if (U(seed, i + (int)(y * 9f + s * 40f), 7521) < 0.8f) BoneParts.Split(r, new Vector3(at, y - 0.03f, 12.6f + 0.36f * i), 0.62f + 0.16f * U(seed, i, 7523), 90f, seed + i);
                }
            BoneLandingKit.Counter(r, new Vector3(-1f, 0f, 8.2f), 90f, 2.2f, seed);
            for (int i = 0; i < 6; i++) BoneParts.Slab(r, BoneParts.SplitFish, new Vector3(-1f, 0.88f + 0.02f * i, 7.4f + 0.3f * i), new Vector3(0.5f, 0.06f, 0.14f), Quaternion.Euler(0f, 24f * KitNoise.Hash(seed, i, 7525), 0f));
            BoneParts.Basket(r, new Vector3(-1.1f, 0f, 10.1f), 0.62f, 0.42f, seed, BoneParts.SplitFish);
            BoneParts.Basket(r, new Vector3(1.35f, 0f, 6.8f), 0.55f, 0.4f, seed + 1);
            BoneParts.Pot(r, new Vector3(1.4f, 0f, 9f), 0.6f, 0.62f, seed + 2);
            foreach (float z in new[] { length - 0.4f, 11f }) BoneParts.Drum(r, BoneParts.Vertebra, new Vector3(1.6f, 0f, z), 0.46f, 0.62f, 20f, true);
        }, level: top);
    }

    public const float GateAt = 21f, GateHalf = 3.7f, GateRise = 8.1f;

    static void Gate(Laying l)
    {
        var way = BoneLandingWays.Of(BoneLandingWays.Spine);
        var p = way.At(GateAt, out var along, out _);
        l.taken.Add((p, 4f));
        l.Put("the jaw gate", p.x, p.y, Heading(along), (r, seed) =>
        {
            foreach (float s in new[] { -1f, 1f })
            {
                BoneParts.Drum(r, BoneParts.OldBone, new Vector3(s * (GateHalf + 0.15f), -0.5f, 0f), 1.9f, 1.2f, 0f, true);
                BoneParts.Along(r, BoneParts.Rib, new[]
                {
                    new Vector3(s * (GateHalf + 0.1f), 0.2f, 0f), new Vector3(s * (GateHalf + 0.55f), 1.7f, 0.05f), new Vector3(s * (GateHalf + 0.45f), 3.3f, 0.1f), new Vector3(s * (GateHalf - 0.2f), 5.4f, 0.1f * s), new Vector3(s * (GateHalf - 1.4f), 7.1f, 0.14f * s),
                    new Vector3(s * 0.55f, GateRise + 0.05f, 0.18f * s), new Vector3(-s * 0.7f, GateRise + 0.75f, 0.2f * s), new Vector3(-s * 1.5f, GateRise + 1.75f, 0.2f * s),
                }, 0.5f, 0.12f);
                for (int i = 0; i < 7; i++) r.Add(SolidShape.Round, CityLooks.Rope, new Vector3(s * (GateHalf + 0.36f), 1.0f + 0.055f * i, 0.02f), new Vector3(1.0f, 0.05f, 1.0f), Quaternion.Euler(0f, 0f, 4f));
                for (int k = 0; k < 3; k++) BoneParts.Slab(r, BoneParts.Dyed, new Vector3(s * (GateHalf - 0.35f - 0.32f * k), 3.35f + 0.1f * (k % 2), -0.36f), new Vector3(0.28f, 2.1f + 0.3f * (k % 2), 0.03f), Quaternion.Euler(2f, 0f, 2f * (k - 1)));
                BoneParts.Bowed(r, BoneParts.Rib, new Vector3(s * (GateHalf + 0.2f), 4.62f, -0.36f), new Vector3(s * (GateHalf - 1.3f), 4.48f, -0.36f), Vector3.zero, 0.05f, 0.04f, 2, KitPart.Beam);
            }
            BoneLandingKit.Festoon(r, new Vector3(-GateHalf + 0.8f, 6.1f, 0f), new Vector3(GateHalf - 0.8f, 6.1f, 0f), 0.5f, seed, 3);
            BoneParts.Gull(r, new Vector3(-1.35f, GateRise + 1.68f, 0f), 160f, seed);
        });
    }

    static bool Crossed(Vector2 from, Vector2 to, float past, out List<(float from, float to)> gaps)
    {
        gaps = new List<(float from, float to)>();
        var d = to - from;
        float length = d.magnitude;
        if (length < 0.01f) return false;
        d /= length;
        foreach (var h in BoneLanding.Houses)
        {
            var line = BoneLanding.DoorPath(h).line;
            for (int i = 1; i < line.Length; i++)
                if (WaysThroughWalls.Crosses(line[i - 1], line[i], from, to, out var at)) gaps.Add((Vector2.Dot(at - from, d) - 0.75f, Vector2.Dot(at - from, d) + 0.75f));
        }
        for (float s = 0f; s < length; s += 0.25f)
        {
            var p = from + d * s;
            foreach (var w in BoneLandingWays.All)
                if (w.Off(p, out _, out _) < w.half + past) gaps.Add((s - 0.15f, s + 0.15f));
        }
        return gaps.Count > 0;
    }

    static void Walls(Laying l)
    {
        int n = 0;
        foreach (var w in l.ground.walls)
        {
            n++;
            float length = w.Length;
            if (length < 0.5f) continue;
            var d = (w.to - w.from) / length;
            Vector2 a = w.from + w.outward * 0.42f, b = w.to + w.outward * 0.42f;
            Crossed(a, b, 0.1f, out var gaps);
            float Foot(float at)
            {
                var p = a + d * at + w.outward * 0.45f;
                return Mathf.Min(l.High(p) - w.top, l.High(p + w.outward * 0.4f) - w.top) - 0.15f;
            }
            l.Put("a yard's wall", 0f, 0f, 0f, (r, seed) =>
            {
                bool big = w.Highest > 1.3f;
                Vector3 V(Vector2 p) => new(p.x - a.x, 0f, p.y - a.y);
                BoneParts.Wall(r, V(b), V(a), x => Foot(length - x), _ => 0.12f, 0.62f, big ? 0.6f : 0.5f, seed, (x, _) => gaps.Any(g => length - x > g.from && length - x < g.to), true, 0.35f);
            }, level: 0f);
            var last = l.pieces[l.pieces.Count - 1];
            l.pieces[l.pieces.Count - 1] = (last.recipe, new Vector3(a.x, w.top, a.y), 0f);
        }
    }

    static void DoorSteps(Laying l)
    {
        foreach (var h in BoneLanding.Houses)
        {
            var (line, from, to) = BoneLanding.DoorPath(h);
            if (line.Length < 3) continue;
            var a = line[1];
            var b = line[2];
            BoneLandingWays.Nearest(b, out var street, out _);
            float length = Vector2.Distance(a, b) - (street?.half ?? 0f) + 0.1f;
            if (length < 0.3f) continue;
            var d = (b - a).normalized;
            var end = a + d * length;
            float start = from - 0.06f, fall = l.High(end) - start;
            if (Mathf.Abs(fall) < 0.22f && Mathf.Abs(l.High(a + d * length * 0.5f) - start) < 0.3f) continue;
            int n = Mathf.Max(1, Mathf.Max(Mathf.RoundToInt(length / 0.4f), Mathf.CeilToInt(Mathf.Abs(fall) / 0.2f)));
            l.Put("a door's steps", a.x, a.y, Heading(d), (r, seed) =>
            {
                for (int i = 0; i < n; i++)
                {
                    float t = (i + 0.5f) / n, z = length * t, y = fall * t, ground = l.High(a + d * z) - start;
                    y = Mathf.Max(y, ground + 0.03f);
                    float deep = Mathf.Max(0.3f, y - ground + 0.35f);
                    for (int k = -1; k <= 1; k++) BoneParts.Drum(r, U(seed, i * 3 + k, 7531) < 0.4f ? BoneParts.OldBone : BoneParts.Vertebra, new Vector3(k * 0.44f + 0.05f * KitNoise.Hash(seed, i, 7533), y - deep, z), 0.58f, deep, 30f * i);
                }
            }, level: start);
        }
    }

    static void Stair(Laying l, BoneWay way)
    {
        const float tread = 0.46f;
        int n = Mathf.RoundToInt(way.Length / tread);
        for (int from = 0; from < n; from += 12)
        {
            int first = from, to = Mathf.Min(n, from + 12);
            var origin = way.At(way.Length * (first + 0.5f) / n, out _, out float level);
            l.Put("vertebra steps", origin.x, origin.y, 0f, (r, seed) =>
            {
                for (int i = first; i < to; i++)
                {
                    var p = way.At(way.Length * (i + 0.5f) / n, out var along, out float h);
                    var across = new Vector2(along.y, -along.x);
                    int drums = Mathf.RoundToInt(way.half * 2f / 0.62f);
                    for (int k = 0; k < drums; k++)
                    {
                        float side = (k + 0.5f) / drums * 2f - 1f;
                        var q = p + across * (side * (way.half - 0.2f)) + along * (0.05f * KitNoise.Hash(seed + i, k, 7541));
                        bool middle = Mathf.Abs(side) < 0.45f;
                        BoneParts.Drum(r, U(seed + i, k, 7543) < (middle ? 0.12f : 0.4f) ? BoneParts.OldBone : BoneParts.Vertebra, new Vector3(q.x - origin.x, h - level - 0.42f + 0.02f * KitNoise.Hash(seed + i, k, 7545), q.y - origin.y), 0.68f, 0.48f, 37f * (i + k));
                    }
                }
            }, level: level + 0.03f);
        }
    }

    public const float RibEvery = 2.9f;

    static void OldOne(Laying l)
    {
        var way = BoneLandingWays.Of(BoneLandingWays.Stair);
        int n = Mathf.FloorToInt((way.Length - 2.5f) / RibEvery);
        var crown = new List<Vector3>();
        for (int i = 0; i <= n; i++)
        {
            var p = way.At(1.2f + RibEvery * i, out var along, out float level);
            float t = i / (float)n, swell = Mathf.Sin(Mathf.PI * (0.18f + 0.68f * t)), half = Mathf.Lerp(2.3f, 3.5f, swell), rise = Mathf.Lerp(4.2f, 6.6f, swell);
            bool broken = i == 3 || i == n - 1;
            crown.Add(new Vector3(p.x, level + rise + 0.25f, p.y));
            var across = new Vector2(along.y, -along.x);
            l.taken.Add((p + across * half, 0.9f));
            l.taken.Add((p - across * half, 0.9f));
            l.Put("the Old One's ribs", p.x, p.y, Heading(along), (r, seed) =>
            {
                var h = new BoneHump(half, rise);
                foreach (int side in new[] { -1, 1 })
                {
                    float foot = l.High(p + across * (side * half)) - level;
                    var line = BoneParts.RibLine(0f, 0f, h, side, 0f, 0f, side * 0.35f + 0.25f, 9, broken && side > 0 ? 0.62f : 1f);
                    line.Insert(0, new Vector3(side * (half + 0.12f), Mathf.Min(-0.7f, foot - 0.8f), -0.05f));
                    BoneParts.Along(r, i % 3 == 1 ? BoneParts.OldRib : BoneParts.Rib, line, 0.4f, broken && side > 0 ? 0.26f : 0.19f);
                    BoneParts.Drum(r, BoneParts.OldBone, new Vector3(side * (half + 0.2f), foot - 0.25f, 0.45f), 0.9f, 0.55f, 40f * i, true);
                }
                if (i % 2 == 0)
                {
                    float y = rise * 0.8f, w = h.HalfAt(y) - 0.2f;
                    BoneLandingKit.Festoon(r, new Vector3(-w, y, 0f), new Vector3(w, y, 0f), 0.35f, seed, 1);
                }
                else if (!broken) BoneParts.Fronds(r, new Vector3(-h.HalfAt(rise * 0.86f), rise * 0.86f, 0.2f), new Vector3(h.HalfAt(rise * 0.86f) * 0.2f, rise * 0.9f, 0.2f), 1.2f, seed, Standing.Middle, 0.7f);
            }, level: level);
        }
        l.Put("the Old One's back", crown[0].x, crown[0].z, 0f, (r, seed) =>
        {
            var tail = crown[0] + (crown[0] - crown[1]) * 0.9f + Vector3.down * 1.4f;
            var line = new List<Vector3> { tail };
            line.AddRange(crown);
            BoneParts.Canal(r, Vector3.Lerp(line[0], line[1], 0.02f) - crown[0], 1.15f, Quaternion.LookRotation((line[1] - line[0]).normalized, Vector3.up));
            int k = 0;
            for (int i = 1; i < line.Count; i++)
                for (int m = 0; m < 3; m++, k++)
                {
                    if (k is 11 or 12 or 21) continue;
                    var at = Vector3.Lerp(line[i - 1], line[i], (m + 0.5f) / 3f) - crown[0];
                    float size = 0.88f + 0.2f * U(seed, k, 7551);
                    var lie = Quaternion.LookRotation((line[i] - line[i - 1]).normalized, Vector3.up);
                    BoneParts.EndOn(r, U(seed, k, 7553) < 0.35f ? BoneParts.OldBone : BoneParts.Vertebra, at, size, 0.92f, lie);
                    BoneParts.Bowed(r, BoneParts.Rib, at + Vector3.up * 0.25f, at + lie * new Vector3(0f, 1.05f, -0.4f), Vector3.zero, 0.15f, 0.06f, 1);
                }
        }, level: crown[0].y);
        l.taken.Add((new Vector2(191.5f, 131f), 4.6f));
        l.Put("the Old One's skull", 191.5f, 131f, -28f, Skull);
        var shelf = BoneLandingWays.Shelf.at;
        l.Put("the look-out's bench", shelf.x + 0.6f, shelf.y + 3.1f, 6f, (r, seed) => BoneLandingKit.Bench(r, Vector3.zero, 0f, seed, 2.8f));
        l.taken.Add((new Vector2(shelf.x + 0.6f, shelf.y + 3.1f), 1.5f));
    }

    static void Covers(Laying l)
    {
        foreach (var (name, from, to) in BoneLandingWays.Covered)
        {
            var way = BoneLandingWays.Of(name);
            bool old = name == BoneLandingWays.Stair;
            float half = old ? 2.75f : way.half + 0.62f, rise = old ? 5.1f : 3.5f;
            int n = Mathf.RoundToInt((to - from) / 2.4f);
            for (int i = 0; i < n; i++)
            {
                Vector2 a = way.At(Mathf.Lerp(from, to, i / (float)n), out _, out float low), b = way.At(Mathf.Lerp(from, to, (i + 1f) / n), out _, out float high);
                var d = (b - a).normalized;
                var across = new Vector2(d.y, -d.x);
                float length = Vector2.Distance(a, b), foot = Mathf.Min(l.High(a + across * half), l.High(a - across * half)) - low;
                l.taken.Add((a + across * half, 0.6f));
                l.taken.Add((a - across * half, 0.6f));
                l.Put("a kelp-roofed way", a.x, a.y, Heading(d), (r, seed) =>
                {
                    var h = new BoneHump(half, rise + 0.12f * KitNoise.Hash(seed, 1, 7781));
                    var by = Quaternion.Euler(-Mathf.Atan2(high - low, length) * Mathf.Rad2Deg, 0f, 0f);
                    var roof = BoneParts.Piece("roof", seed);
                    BoneParts.Roof(roof, 0f, -0.12f, length + 0.2f, h, seed, Standing.Middle, old ? 0.36f : 0.3f, null, true);
                    int first = r.parts.Count;
                    r.parts.AddRange(roof.parts);
                    r.partLooks.AddRange(roof.partLooks);
                    foreach (var s in roof.near) r.near.Add(s.Moved(by, Vector3.zero, s.part + first));
                    if (!old)
                        for (int k = 0; k < (i == n - 1 ? 2 : 1); k++)
                        {
                            float z = k * length, y = k * (high - low);
                            foreach (int side in new[] { -1, 1 })
                            {
                                var line = BoneParts.RibLine(0f, z + side * 0.06f, h, side, 0f, i == 0 || k == 1 ? 0.8f : 0f, 0f, 6);
                                for (int m = 0; m < line.Count; m++) line[m] += Vector3.up * y;
                                line.Insert(0, new Vector3(side * half, y + Mathf.Min(-0.25f, foot - 0.2f), z));
                                BoneParts.Along(r, BoneParts.Rib, line, 0.13f, 0.055f);
                            }
                        }
                    BoneParts.Hung(r, new Vector3(0f, rise - 0.25f + (high - low) * 0.5f, length * 0.5f), 0.45f);
                }, level: low);
            }
        }
    }

    static void Skull(KitRecipe r, int seed)
    {
        r.Begin(KitPart.Tower, BoneParts.Vertebra);
        void Part(SolidShape shape, string look, Vector3 at, Vector3 size, Quaternion turn) => r.near.Add(new KitSolid(shape, look, r.parts.Count - 1, at, size, turn, 0, 0f, BoneForm.Plain));
        Part(SolidShape.Dome, BoneParts.Vertebra, new Vector3(0f, 1.7f, -1.2f), new Vector3(5.4f, 4.4f, 5.2f), Quaternion.Euler(-6f, 0f, 0f));
        Part(SolidShape.Dome, BoneParts.OldBone, new Vector3(0f, 2.4f, -2.6f), new Vector3(3.6f, 4.0f, 3f), Quaternion.Euler(-24f, 0f, 0f));
        foreach (float s in new[] { -1f, 1f })
        {
            BoneParts.Along(r, BoneParts.Rib, new[] { new Vector3(s * 1.5f, 2.3f, 0.4f), new Vector3(s * 1.35f, 2.35f, 2.4f), new Vector3(s * 0.95f, 1.75f, 4.6f), new Vector3(s * 0.35f, 0.75f, 7f), new Vector3(s * 0.12f, 0.1f, 8.4f) }, 0.85f, 0.22f);
            BoneParts.Along(r, BoneParts.OldRib, new[] { new Vector3(s * 2.5f, 0.2f, -0.6f), new Vector3(s * 2.75f, 0.35f, 2.2f), new Vector3(s * 2.0f, 0.1f, 5.4f), new Vector3(s * 0.7f, -0.3f, 8f) }, 0.42f, 0.2f);
            Part(SolidShape.Dome, CityLooks.Opening, new Vector3(s * 2.12f, 1.75f, 0.45f), new Vector3(1.0f, 1.25f, 1.2f), Quaternion.Euler(0f, 0f, -s * 70f));
            BoneParts.Bowed(r, BoneParts.Vertebra, new Vector3(s * 1.55f, 2.75f, 0.8f), new Vector3(s * 2.75f, 1.2f, -0.6f), new Vector3(s * 0.5f, 0.35f, 0.1f), 0.42f, 0.34f, 4);
        }
        Part(SolidShape.Dome, CityLooks.Opening, new Vector3(0f, 3.05f, 1.5f), new Vector3(0.75f, 0.7f, 1.1f), Quaternion.Euler(12f, 0f, 0f));
        BoneParts.Gull(r, new Vector3(0.3f, 4.2f, -1.6f), 200f, seed);
    }

    static void Bones(Laying l)
    {
        void Ribs(float x, float z, float turn, int count, float high, float lean) => l.Put("bones of the hill", x, z, turn, (r, seed) =>
        {
            for (int i = 0; i < count; i++)
            {
                var by = Quaternion.Euler(0f, turn, 0f);
                var at = by * new Vector3(0f, 0f, i * 2.3f);
                float foot = l.High(new Vector2(x + at.x, z + at.z)) - l.High(new Vector2(x, z)), h = high * (0.55f + 0.5f * Mathf.Sin(Mathf.PI * (i + 0.6f) / count)) * (0.85f + 0.3f * U(seed, i, 7561));
                float stop = U(seed, i, 7563) < 0.3f ? 0.55f : 1f;
                BoneParts.Along(r, i % 2 == 0 ? BoneParts.Rib : BoneParts.OldRib, new[] { new Vector3(-0.1f, foot - 1f, i * 2.3f), new Vector3(0.05f, foot + h * 0.35f, i * 2.3f), new Vector3(h * 0.12f * lean, foot + h * 0.7f * (0.6f + 0.4f * stop), i * 2.3f + 0.15f), new Vector3(h * 0.38f * lean * stop, foot + h * (0.5f + 0.5f * stop), i * 2.3f + 0.3f) }, 0.34f, 0.12f);
            }
        });
        Ribs(178f, 158f, 68f, 7, 5.6f, 1f);
        Ribs(364f, 214f, 12f, 6, 7f, 1f);
        Ribs(142f, 196f, 20f, 5, 4.2f, 1f);
        Ribs(300f, 158f, 80f, 5, 4.4f, -1f);
        foreach (var (x, z, size) in new[] { (181f, 154f, 1.5f), (244f, 150f, 1.2f), (248f, 143f, 1.6f), (296f, 154f, 1.3f), (268f, 158f, 1.1f), (274f, 151f, 1.7f), (146f, 206f, 1.2f), (353f, 224f, 1.8f), (357f, 236f, 1.4f), (232f, 158f, 1.3f), (262f, 150f, 1f), (190f, 230f, 1.1f), (188f, 222f, 1.4f), (187f, 236f, 0.9f), (310f, 164f, 1.2f), (120f, 250f, 1.3f), (338f, 232f, 1.2f) })
        {
            if (!l.Free(new Vector2(x, z), size * 0.6f)) continue;
            l.taken.Add((new Vector2(x, z), size * 0.6f));
            l.Put("a boulder of the hill", x, z, 47f * x, (r, seed) => BoneParts.EndOn(r, U(seed, 1, 7565) < 0.5f ? BoneParts.OldBone : BoneParts.Vertebra, Vector3.up * size * 0.28f, size, size * 0.8f, Quaternion.Euler(14f, 0f, 10f)));
        }
    }

    static void Places(Laying l)
    {
        var well = BoneLandingWays.WellYard.at;
        l.taken.Add((well, 1.9f));
        l.Put("the listeners' well", well.x - 0.3f, well.y - 0.8f, 20f, (r, seed) =>
        {
            for (int i = 0; i < 11; i++)
                for (int k = 0; k < 2; k++)
                {
                    float a = 2f * Mathf.PI * (i + 0.5f * k) / 11f;
                    BoneParts.Drum(r, U(seed, i * 2 + k, 7571) < 0.3f ? BoneParts.OldBone : BoneParts.Vertebra, new Vector3(Mathf.Cos(a) * 1.05f, -0.1f + 0.4f * k, Mathf.Sin(a) * 1.05f), 0.62f, 0.44f, 33f * i, true);
                }
            r.Add(SolidShape.Smooth, CityLooks.Opening, new Vector3(0f, 0.32f, 0f), new Vector3(1.7f, 0.04f, 1.7f), Quaternion.identity);
            for (int i = 0; i < 3; i++)
            {
                float a = 2.1f * i + 0.4f;
                BoneParts.Bowed(r, BoneParts.Rib, new Vector3(Mathf.Cos(a) * 1.75f, -0.1f, Mathf.Sin(a) * 1.75f), new Vector3(-Mathf.Cos(a) * 0.25f, 3.6f, -Mathf.Sin(a) * 0.25f), new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * 0.35f, 0.12f, 0.05f, 5);
            }
            BoneParts.Cord(r, new Vector3(0f, 3.15f, 0f), new Vector3(0f, 1.1f, 0f), 0.035f);
            BoneParts.Basket(r, new Vector3(0f, 0.8f, 0f), 0.36f, 0.3f, seed);
            BoneParts.Block(r, KitPart.Tub, BoneParts.OldBone, new Vector3(1.5f, 0f, -0.5f), new Vector3(2.1f, 0.42f, 0.9f));
            BoneParts.Block(r, KitPart.Tub, CityLooks.Opening, new Vector3(1.62f, 0.4f, -0.38f), new Vector3(1.98f, 0.43f, 0.78f));
        });
        foreach (var (x, z, turn) in new[] { (225.2f, 167.6f, 40f), (216.2f, 172f, 100f), (222f, 165.6f, 5f), (203f, 108f, 70f), (218f, 103f, 40f), (258f, 189.5f, 90f), (246f, 130f, -14f), (252f, 128.2f, -18f), (266f, 123.4f, -4f) })
            l.Loose("jawbone bench", x, z, turn, 0.8f, (r, seed) => BoneLandingKit.Bench(r, Vector3.zero, 90f, seed));
        l.Loose("ambergris censer", 213f, 111f, 30f, 0.9f, Censer);
        l.Loose("ambergris censer", 256.5f, 197.5f, 80f, 0.9f, Censer);
        l.Loose("harpoon rack", 144.6f, 273.6f, 0f, 1f, HarpoonRack);
        l.Loose("harpoon rack", 243f, 279f, 80f, 1f, HarpoonRack);
        var green = BoneLandingWays.Green.at;
        foreach (var (name, x, z, turn, reach) in new[] { ("sand ring", 1.8f, -1.6f, 0f, 1.7f), ("rib swing", -3.2f, 2.2f, 35f, 1.2f), ("vertebra stepping stones", 2.2f, 2.6f, -20f, 1.4f), ("jaw-bone climbing arch", -2.4f, -2.6f, 70f, 1.4f) })
        {
            var p = green + new Vector2(x, z);
            var r = BonePlay.Make(name);
            l.taken.Add((p, reach));
            var by = Quaternion.Euler(0f, turn, 0f) * new Vector3(r.frontage * 0.5f, 0f, r.depth * 0.5f);
            l.pieces.Add((r, new Vector3(p.x - by.x, l.High(p), p.y - by.z), turn));
        }
    }

    static void Censer(KitRecipe r, int seed)
    {
        for (int i = 0; i < 3; i++)
        {
            float a = 2.094f * i;
            BoneParts.Bowed(r, BoneParts.Oiled, new Vector3(Mathf.Cos(a) * 0.65f, -0.05f, Mathf.Sin(a) * 0.65f), new Vector3(-Mathf.Cos(a) * 0.18f, 2.35f, -Mathf.Sin(a) * 0.18f), new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * 0.12f, 0.06f, 0.025f, 4);
        }
        BoneParts.Cord(r, new Vector3(0f, 2.05f, 0f), new Vector3(0f, 1.2f, 0f), 0.02f);
        BoneParts.Drum(r, BoneParts.Vertebra, new Vector3(0f, 1f, 0f), 0.44f, 0.22f);
        r.Add(SolidShape.Cone, CityLooks.Ember, new Vector3(0f, 1.27f, 0f), new Vector3(0.18f, 0.14f, 0.18f), Quaternion.identity);
        for (int i = 0; i < 3; i++) BoneParts.Slab(r, BoneParts.Dyed, new Vector3(0.12f * (i - 1), 1.72f, 0.02f * i), new Vector3(0.1f, 0.5f, 0.02f), Quaternion.Euler(0f, 0f, 6f * (i - 1)));
    }

    static void HarpoonRack(KitRecipe r, int seed)
    {
        foreach (float x in new[] { -0.9f, 0.9f })
        {
            BoneParts.Drum(r, BoneParts.OldBone, new Vector3(x, -0.1f, 0f), 0.5f, 0.45f, 0f, true);
            BoneParts.Bowed(r, BoneParts.Rib, new Vector3(x, 0.2f, 0f), new Vector3(x * 0.94f, 1.45f, 0f), Vector3.right * x * 0.08f, 0.07f, 0.04f, 3);
        }
        BoneParts.Bowed(r, BoneParts.Rib, new Vector3(-1.05f, 1.25f, 0f), new Vector3(1.05f, 1.28f, 0f), Vector3.zero, 0.06f, 0.05f, 2, KitPart.Beam);
        for (int i = 0; i < 5; i++)
        {
            float x = -0.68f + 0.34f * i;
            BoneParts.Bowed(r, CityLooks.OldLog, new Vector3(x, 0f, 0.42f), new Vector3(x + 0.03f, 2.5f + 0.2f * U(seed, i, 7581), -0.32f), Vector3.zero, 0.028f, 0.022f, 1);
            r.Add(SolidShape.Pyramid, BoneParts.Rib, new Vector3(x + 0.03f, 2.64f + 0.2f * U(seed, i, 7581), -0.37f), new Vector3(0.1f, 0.34f, 0.04f), Quaternion.Euler(-16f, 0f, 0f));
        }
    }

    public static void Boat(KitRecipe r, int seed, float length, bool oars, bool cargo)
    {
        const int stations = 9;
        float beam = length * 0.12f, deep = 0.72f;
        Vector3 At(int i, float up)
        {
            float t = i / (stations - 1f) * 2f - 1f, full = Mathf.Pow(Mathf.Max(0f, 1f - t * t), 0.62f), sheer = 0.52f * t * t * Mathf.Abs(t), keel = 0.36f * Mathf.Pow(Mathf.Abs(t), 3.2f);
            return new Vector3(beam * full * Mathf.Pow(up, 0.55f), Mathf.Lerp(keel, deep + sheer, up), t * length * 0.5f);
        }
        string plank = U(seed, 1, 7591) < 0.5f ? CityLooks.Tarred : CityLooks.OldPlank;
        const int strakes = 5;
        r.Begin(KitPart.Plank, plank);
        for (int side = -1; side <= 1; side += 2)
            for (int i = 1; i < stations; i++)
                for (int k = 0; k < strakes; k++)
                {
                    Vector3 M(int s, float u)
                    {
                        var p = At(s, u);
                        return new Vector3(p.x * side, p.y, p.z);
                    }
                    Vector3 a = M(i - 1, k / (float)strakes), b = M(i, k / (float)strakes), c = M(i, (k + 1f) / strakes), d = M(i - 1, (k + 1f) / strakes);
                    Vector3 along = ((b + c) - (a + d)) * 0.5f, up = ((c + d) - (a + b)) * 0.5f, mid = (a + b + c + d) * 0.25f;
                    if (up.magnitude < 0.01f) continue;
                    r.Add(SolidShape.Box, k == strakes - 1 ? BoneParts.Dyed : k == 0 ? CityLooks.OldPlank : plank, mid + Vector3.Cross(along, up).normalized * side * (0.012f * k), new Vector3(0.035f, up.magnitude + 0.05f, along.magnitude + 0.04f), Quaternion.LookRotation(along.normalized, up.normalized));
                }
        for (int i = 1; i < stations; i++)
            foreach (int side in new[] { -1, 1 })
            {
                Vector3 a = At(i - 1, 1f), b = At(i, 1f);
                a.x *= side;
                b.x *= side;
                BoneParts.Bowed(r, BoneParts.Rib, a + Vector3.up * 0.03f, b + Vector3.up * 0.03f, Vector3.zero, 0.05f, 0.048f, 1, KitPart.Beam);
                if (i < stations - 1) BoneParts.Along(r, BoneParts.OldRib, new[] { new Vector3(0f, At(i, 0f).y + 0.06f, b.z), new Vector3(At(i, 0.4f).x * side * 0.9f, At(i, 0.4f).y + 0.03f, b.z), new Vector3(b.x * 0.94f, b.y, b.z) }, 0.04f, 0.03f);
            }
        foreach (int end in new[] { -1, 1 })
        {
            float z = end * length * 0.5f;
            BoneParts.Along(r, BoneParts.Rib, new[] { new Vector3(0f, 0.12f, z * 0.8f), new Vector3(0f, 0.42f, z * 0.97f), new Vector3(0f, 1.25f, z * 1.03f), new Vector3(0f, end > 0 ? 2.05f : 1.6f, z * 1.02f), new Vector3(0f, end > 0 ? 2.5f : 1.8f, z * 0.94f) }, 0.11f, 0.045f);
        }
        for (int i = 2; i < stations - 2; i++)
        {
            var p = At(i, 0.66f);
            BoneParts.Slab(r, CityLooks.OldPlank, new Vector3(0f, p.y, p.z + 0.2f), new Vector3(p.x * 2f, 0.05f, 0.3f), Quaternion.identity, KitPart.Plank);
        }
        if (oars) for (int i = 0; i < 4; i++) BoneParts.Bowed(r, CityLooks.OldLog, new Vector3(-0.35f + 0.2f * i, 0.8f + 0.03f * i, -length * 0.34f + 0.2f * i), new Vector3(-0.2f + 0.12f * i, 0.86f + 0.03f * i, length * 0.3f), Vector3.zero, 0.035f, 0.03f, 1);
        if (!cargo) return;
        BoneParts.Pot(r, new Vector3(0.2f, 0.4f, -0.6f), 0.5f, 0.55f, seed, true);
        BoneParts.Pot(r, new Vector3(-0.28f, 0.4f, -1.1f), 0.46f, 0.5f, seed + 1, true);
        BoneParts.Slab(r, BoneParts.Rye, new Vector3(0f, 0.65f, 1.2f), new Vector3(0.9f, 0.42f, 0.9f), Quaternion.Euler(0f, 12f, 0f));
    }

    static void Boats(Laying l)
    {
        foreach (var (x, z, turn, length, cargo) in new[] { (212f, 286.6f, 88f, 8.6f, true), (229.5f, 286.8f, 93f, 9f, false), (229f, 289.6f, 86f, 8.4f, true), (246.5f, 286.7f, 91f, 8.8f, false), (175.4f, 291f, 12f, 8f, false), (258f, 296f, 40f, 8.6f, false) })
            l.Put("whale boat, afloat", x, z, turn, (r, seed) => Boat(r, seed, length, true, cargo), level: -0.32f);
        foreach (var (x, z, turn, length) in new[] { (184f, 279.6f, 8f, 8.4f), (190.5f, 280f, -6f, 8f), (122f, 288f, 22f, 8f), (276f, 277.2f, 14f, 7.6f), (313f, 279f, -12f, 8f) })
        {
            l.taken.Add((new Vector2(x, z), 3f));
            l.Put("whale boat, drawn up", x, z, turn, (r, seed) =>
            {
                Boat(r, seed, length, U(seed, 3, 7593) < 0.5f, false);
                foreach (float s in new[] { -1f, 1f })
                    foreach (float at in new[] { -1.8f, 1.6f }) BoneParts.Bowed(r, BoneParts.Rib, new Vector3(s * 1.5f, -0.45f, at), new Vector3(s * 0.85f, 0.5f, at), Vector3.zero, 0.06f, 0.04f, 1);
            }, up: 0.12f);
        }
        l.taken.Add((new Vector2(203f, 278.5f), 2.6f));
        l.Put("whale boat on her side, mending", 206f, 266f, 74f, (r, seed) =>
        {
            Boat(r, seed, 8.2f, false, false);
            for (int k = 0; k < 4; k++) BoneParts.Drum(r, BoneParts.OldBone, new Vector3(0f, -0.55f, -2.4f + 1.6f * k), 0.6f, 0.58f, 30f * k, true);
        }, up: 0.52f);
        l.taken.Add((new Vector2(206f, 266f), 2.6f));
    }

    static void Overhead(Laying l)
    {
        void Crossing(BoneWay way, float at, int kind, float high)
        {
            if (BoneLandingWays.IsCovered(way.name, at + 1f) || BoneLandingWays.IsCovered(way.name, at - 1f)) return;
            var p = way.At(at, out var along, out float level);
            var across = new Vector2(along.y, -along.x);
            float half = way.half + 0.75f;
            foreach (int side in new[] { -1, 1 })
            {
                var q = p + across * (side * half);
                foreach (var h in BoneLanding.Houses)
                    if (Mathf.Abs(Vector2.Dot(q - h.at, h.Front)) < h.deep * 0.5f + 0.25f && Mathf.Abs(Vector2.Dot(q - h.at, new Vector2(-h.Front.y, h.Front.x))) < h.wide * 0.5f + 0.25f) return;
                foreach (var (a, b) in l.doors)
                {
                    var ab = b - a;
                    if (Vector2.Distance(q, a + ab * Mathf.Clamp01(Vector2.Dot(q - a, ab) / Mathf.Max(ab.sqrMagnitude, 1e-6f))) < 0.8f) return;
                }
            }
            l.taken.Add((p + across * half, 0.4f));
            l.taken.Add((p - across * half, 0.4f));
            l.Put("ribs over the lane", p.x, p.y, Heading(along), (r, seed) =>
            {
                var h = new BoneHump(half, high);
                foreach (int side in new[] { -1, 1 })
                {
                    float foot = l.High(p + across * (side * half)) - level;
                    BoneParts.Drum(r, BoneParts.OldBone, new Vector3(side * half, foot - 0.25f, 0f), 0.6f, 0.55f, 0f, true);
                    var line = BoneParts.RibLine(0f, 0.1f * side, h, side, 0f, 0.7f, 0f, 6);
                    line.Insert(0, new Vector3(side * half, Mathf.Min(-0.2f, foot - 0.1f), 0.1f * side));
                    BoneParts.Along(r, kind == 2 ? BoneParts.OldRib : BoneParts.Rib, line, 0.13f, 0.05f);
                }
                float y = Mathf.Max(2.45f, high * 0.8f), w = h.HalfAt(y) - 0.02f;
                BoneParts.Bowed(r, BoneParts.OldRib, new Vector3(-w - 0.2f, y, 0.05f), new Vector3(w + 0.2f, y + 0.05f, 0.05f), Vector3.zero, 0.045f, 0.04f, 1, KitPart.Beam);
                if (kind == 0) BoneParts.Hung(r, new Vector3(0f, y, 0.05f), 0.2f);
                else if (kind == 1) BoneParts.Fronds(r, new Vector3(-w, y, 0.05f), new Vector3(w, y, 0.05f), 0.5f, seed, Standing.Middle, 0.9f);
                else
                    for (int i = 0; i < 5; i++) BoneParts.Split(r, new Vector3(Mathf.Lerp(-w, w, (i + 0.5f) / 5f), y - 0.03f, 0.05f), 0.42f, 0f, seed + i);
            }, level: level);
        }
        var comb = BoneLandingWays.Of(BoneLandingWays.Comb);
        for (int i = 0; i < 9; i++) Crossing(comb, 9f + 7.1f * i, i % 3, 3.5f + 0.3f * (i % 2));
        var newa = BoneLandingWays.Of(BoneLandingWays.Newa);
        for (int i = 0; i < 9; i++) Crossing(newa, 12f + 11f * i, (i + 1) % 3, 3.3f);
        var well = BoneLandingWays.Of(BoneLandingWays.Well);
        for (int i = 0; i < 4; i++) Crossing(well, 5f + 8f * i, i % 2, 3.9f);
        var pos = BoneLandingWays.Of(BoneLandingWays.Pos);
        for (int i = 0; i < 4; i++) Crossing(pos, 7f + 21f * i, i % 2 == 0 ? 0 : 1, 4.4f);
        Crossing(BoneLandingWays.Of("Fish steps"), 13f, 2, 3.4f);
    }

    static void Rack(KitRecipe r, int seed, float length, float high, bool fish)
    {
        int bays = Mathf.Max(1, Mathf.RoundToInt(length / 2.7f));
        var h = new BoneHump(1.05f, high);
        for (int i = 0; i <= bays; i++) BoneParts.Pair(r, 0f, length * i / bays, h, 0.085f, 0.5f, seed + i, i % 2 == 0 ? BoneParts.Rib : BoneParts.OldRib, BoneParts.OldBone, 0.24f, 5);
        foreach (float y in fish ? new[] { high * 0.5f, high * 0.78f } : new[] { high * 0.72f, high + 0.02f })
            foreach (float s in y > high ? new[] { 0f } : new[] { -1f, 1f })
            {
                float x = s * (h.HalfAt(Mathf.Min(y, high)) + 0.05f);
                BoneParts.Bowed(r, BoneParts.OldRib, new Vector3(x, y, -0.25f), new Vector3(x, y, length + 0.25f), Vector3.zero, 0.04f, 0.035f, bays, KitPart.Beam);
                if (!fish) BoneParts.Fronds(r, new Vector3(x + s * 0.04f, y, 0f), new Vector3(x + s * 0.04f, y, length), y > high ? 1.3f : 1.05f, seed + (int)(s * 3f + y * 7f), Standing.Middle, 0.84f);
                else
                    for (int i = 0; i < length / 0.3f; i++)
                        if (U(seed, i + (int)(s * 50f + y * 90f), 7601) < 0.82f) BoneParts.Split(r, new Vector3(x, y - 0.03f, 0.15f + 0.3f * i), 0.55f + 0.2f * U(seed, i, 7603), 90f, seed + i);
            }
    }

    static void Racks(Laying l)
    {
        foreach (var (x, z, turn, length, fish) in new[] { (136f, 285f, 60f, 10.8f, false), (131f, 291f, 58f, 8.1f, false), (163.4f, 276.2f, 0f, 8.1f, true), (292f, 263f, 96f, 10.8f, false), (293f, 276f, 88f, 8.1f, false), (264f, 263f, 92f, 5.4f, true), (143f, 249f, 160f, 5.4f, false), (147.5f, 233f, 200f, 5.4f, false), (176f, 226f, 170f, 5.4f, true), (331f, 262f, 20f, 8.1f, false), (238.6f, 240.4f, 143f, 8.1f, false), (235.2f, 237f, 143f, 8.1f, false), (240.6f, 231f, 143f, 5.4f, true), (219.4f, 261.6f, 95f, 5.4f, true), (204f, 236f, 175f, 8.1f, false), (200.6f, 236f, 175f, 8.1f, false), (276f, 254f, 92f, 8.1f, false), (276f, 250.6f, 92f, 8.1f, false) })
        {
            var way = Quaternion.Euler(0f, turn, 0f) * Vector3.forward;
            bool clear = true;
            for (float s = 0f; s <= length; s += 0.9f) clear &= l.Free(new Vector2(x + way.x * s, z + way.z * s), 1.1f);
            if (!clear) continue;
            for (float s = 0f; s <= length; s += 1.2f) l.taken.Add((new Vector2(x + way.x * s, z + way.z * s), 1.1f));
            l.Put(fish ? "fish rack" : "kelp rack", x, z, turn, (r, seed) => Rack(r, seed, length, 2.7f, fish));
        }
    }

    static void Lamps(Laying l)
    {
        void Line(string name, float from, float every)
        {
            var way = BoneLandingWays.Of(name);
            int side = 1;
            for (float s = from; s < way.Length - 1f; s += every, side = -side)
            {
                var p = way.At(s, out var along, out _);
                var across = new Vector2(along.y, -along.x) * side;
                foreach (float more in new[] { 0f, 1.2f, -1.2f, 2.4f, -2.4f })
                {
                    var q = p + across * (way.half + 0.42f) + along * more;
                    if (!l.Free(q, 0.3f)) continue;
                    l.taken.Add((q, 0.35f));
                    l.Put("rib hoop lamp", q.x, q.y, Heading(across) + 90f, (r, _) => BoneParts.Lamp(r, Vector3.zero, 0f, 2.7f));
                    break;
                }
            }
        }
        Line(BoneLandingWays.Spine, 12f, 12f);
        Line(BoneLandingWays.Road, 8f, 22f);
        Line(BoneLandingWays.Strand, 14f, 21f);
        Line(BoneLandingWays.Pos, 14f, 22f);
        Line(BoneLandingWays.Brow, 3f, 8f);
        Line("the brow walk", 6f, 18f);
        foreach (var (x, z) in new[] { (207f, 279.5f), (238f, 279.8f), (256f, 279.5f), (257f, 201f), (283f, 184.5f), (214f, 166f), (203f, 118.5f), (221f, 122.5f) }) l.Loose("rib hoop lamp", x, z, 30f * x, 0.35f, (r, _) => BoneParts.Lamp(r, Vector3.zero, 0f, 2.9f));
    }

    static void RibStack(KitRecipe r, int seed)
    {
        for (int k = 0; k < 3; k++) BoneParts.Drum(r, BoneParts.OldBone, new Vector3(0f, -0.05f, -2f + 2f * k), 0.5f, 0.28f, 40f * k, true);
        for (int layer = 0; layer < 3; layer++)
            for (int i = 0; i < 5 - layer; i++)
            {
                float x = (i - (4 - layer) * 0.5f) * 0.36f;
                BoneParts.Bowed(r, U(seed, layer * 5 + i, 7611) < 0.3f ? BoneParts.OldRib : BoneParts.Rib, new Vector3(x, 0.36f + 0.24f * layer, -2.6f + 0.3f * U(seed, layer * 5 + i, 7613)), new Vector3(x + 0.05f, 0.36f + 0.24f * layer, 2.4f + 0.5f * U(seed, layer * 5 + i, 7615)), Vector3.up * 0.16f, 0.14f, 0.07f, 4);
            }
    }

    static void BoneHeap(KitRecipe r, int seed)
    {
        for (int i = 0; i < 11; i++)
        {
            float a = 2.4f * i, off = 0.36f * Mathf.Sqrt(i), size = 0.5f + 0.25f * U(seed, i, 7621), up = 0.55f * Mathf.Max(0f, 1f - off);
            BoneParts.EndOn(r, U(seed, i, 7623) < 0.35f ? BoneParts.OldBone : BoneParts.Vertebra, new Vector3(Mathf.Cos(a) * off, size * 0.34f + up, Mathf.Sin(a) * off), size, size * 0.8f, Quaternion.Euler(70f * U(seed, i, 7625), 80f * i, 0f));
        }
    }

    static void BaleenRow(KitRecipe r, int seed)
    {
        foreach (float x in new[] { -1.5f, 1.5f }) BoneParts.Bowed(r, BoneParts.Rib, new Vector3(x, -0.2f, 0.1f), new Vector3(x, 1.5f, 0f), Vector3.zero, 0.07f, 0.05f, 1);
        BoneParts.Bowed(r, BoneParts.Rib, new Vector3(-1.7f, 1.3f, 0f), new Vector3(1.7f, 1.33f, 0f), Vector3.zero, 0.055f, 0.045f, 2, KitPart.Beam);
        for (int i = 0; i < 12; i++)
        {
            if (U(seed, i, 7631) < 0.12f) continue;
            float high = 1.8f + 0.7f * U(seed, i, 7633);
            BoneParts.Slab(r, U(seed, i, 7635) < 0.3f ? BoneParts.OldBaleen : BoneParts.Baleen, new Vector3(-1.4f + 0.255f * i, high * 0.49f, -0.16f), new Vector3(0.21f, high, 0.03f), Quaternion.Euler(9f, 0f, 3f * KitNoise.Hash(seed, i, 7637)));
        }
    }

    static void Pots(KitRecipe r, int seed, int n)
    {
        for (int i = 0; i < n; i++)
        {
            float a = 2.4f * i + seed, off = 0.42f * Mathf.Sqrt(i);
            BoneParts.Pot(r, new Vector3(Mathf.Cos(a) * off, -0.03f, Mathf.Sin(a) * off), 0.42f + 0.18f * U(seed, i, 7643), 0.45f + 0.35f * U(seed, i, 7645), seed + i, U(seed, i, 7647) < 0.5f);
        }
    }

    static void Baskets(KitRecipe r, int seed)
    {
        for (int i = 0; i < 3; i++) BoneParts.Basket(r, new Vector3(0.62f * i - 0.6f, 0f, 0.35f * (i % 2)), 0.5f + 0.12f * U(seed, i, 7651), 0.32f + 0.12f * U(seed, i, 7653), seed + i, i == 0 ? BoneParts.SplitFish : i == 1 ? BoneParts.NewKelp : null);
    }

    static void Nets(KitRecipe r, int seed)
    {
        r.Begin(KitPart.Tub, CityLooks.Net);
        for (int i = 0; i < 4; i++) r.Add(SolidShape.Dome, CityLooks.Net, new Vector3(0.24f * Mathf.Cos(i * 2.2f), 0.09f + 0.05f * i, 0.2f * Mathf.Sin(i * 2.2f)), new Vector3(1.0f - 0.18f * i, 0.2f, 0.8f - 0.13f * i), Quaternion.Euler(0f, 40f * i, 5f));
        for (int i = 0; i < 16; i++)
        {
            float a = 23f * i, reach = 0.3f + 0.24f * U(seed, i, 7655);
            Vector3 Lie(float turn, float up) => new(Mathf.Cos(turn * Mathf.Deg2Rad) * reach, up, Mathf.Sin(turn * Mathf.Deg2Rad) * reach * 0.8f);
            BoneParts.Cord(r, Lie(a, 0.13f + 0.1f * U(seed, i, 7657)), Lie(a + 95f + 50f * U(seed, i, 7659), 0.14f + 0.12f * U(seed, i, 7661)), 0.032f);
        }
        for (int i = 0; i < 5; i++) BoneParts.Drum(r, BoneParts.Vertebra, new Vector3(0.56f * Mathf.Cos(i * 1.4f), 0f, 0.5f * Mathf.Sin(i * 1.4f)), 0.17f, 0.12f);
    }

    static void Planks(KitRecipe r, int seed)
    {
        foreach (float z in new[] { -1.1f, 1.1f }) BoneParts.Drum(r, BoneParts.OldBone, new Vector3(0f, -0.05f, z), 0.44f, 0.25f, 0f, true);
        for (int layer = 0; layer < 4; layer++)
            for (int i = 0; i < 4; i++) BoneParts.Slab(r, (layer + i) % 3 == 0 ? CityLooks.OldPlank : CityLooks.WornPlank, new Vector3((i - 1.5f) * 0.27f, 0.25f + 0.075f * layer, 0.12f * KitNoise.Hash(seed, layer * 4 + i, 7661)), new Vector3(0.25f, 0.06f, 3.9f), Quaternion.Euler(0f, 0.8f * KitNoise.Hash(seed, layer, 7663), 0f), KitPart.Plank);
    }

    static void Bales(KitRecipe r, int seed)
    {
        for (int i = 0; i < 4; i++)
        {
            var at = new Vector3(i < 3 ? 0.78f * (i - 1) : 0.1f, i < 3 ? 0.27f : 0.76f, 0.08f * i);
            BoneParts.Slab(r, i == 1 ? BoneParts.Baleen : i == 3 ? BoneParts.OldRye : BoneParts.Rye, at, new Vector3(0.7f, 0.5f, 0.95f), Quaternion.Euler(0f, 9f * KitNoise.Hash(seed, i, 7671), 0f));
            foreach (float z in new[] { -0.25f, 0.25f }) BoneParts.Slab(r, CityLooks.Rope, at + Vector3.forward * z, new Vector3(0.73f, 0.53f, 0.04f), Quaternion.Euler(0f, 9f * KitNoise.Hash(seed, i, 7671), 0f));
        }
    }

    static void Midden(KitRecipe r, int seed)
    {
        r.Add(SolidShape.Dome, BoneParts.Shingle, new Vector3(0f, 0.2f, 0f), new Vector3(3f, 0.6f, 2.2f), Quaternion.identity);
        for (int i = 0; i < 7; i++) BoneParts.EndOn(r, BoneParts.OldBone, new Vector3(1.0f * Mathf.Cos(i * 1.9f), 0.32f, 0.75f * Mathf.Sin(i * 1.9f)), 0.3f + 0.2f * U(seed, i, 7681), 0.26f, Quaternion.Euler(40f * U(seed, i, 7683), 70f * i, 0f));
        for (int i = 0; i < 3; i++) BoneParts.Bowed(r, BoneParts.OldRib, new Vector3(-0.9f + 0.4f * i, 0.4f, -0.8f), new Vector3(0.5f + 0.3f * i, 0.55f, 0.8f), Vector3.up * 0.25f, 0.07f, 0.03f, 3);
    }

    static void Work(Laying l)
    {
        foreach (var (what, x, z, turn, reach) in new (string, float, float, float, float)[]
        {
            ("ribs", 189f, 250.5f, 15f, 1.6f), ("ribs", 142f, 263.5f, 80f, 1.6f), ("ribs", 158.5f, 263f, 95f, 1.6f), ("ribs", 187.6f, 264.6f, 0f, 1.5f), ("heap", 187.8f, 257f, 0f, 1.1f), ("heap", 161f, 260f, 0f, 1.1f), ("heap", 204f, 251f, 0f, 1.1f), ("heap", 128f, 272f, 0f, 1.1f),
            ("baleen", 141f, 258.5f, 200f, 1.3f), ("baleen", 126.5f, 265f, 100f, 1.3f), ("baleen", 147f, 262.5f, 160f, 1.3f), ("pots", 203f, 265.6f, 0f, 0.9f), ("pots", 159.8f, 275.6f, 0f, 0.9f), ("pots", 143.6f, 277f, 0f, 0.9f), ("pots", 192.5f, 266.2f, 0f, 0.8f), ("pots", 243f, 266.6f, 0f, 0.8f),
            ("bales", 236.5f, 277.5f, 20f, 1f), ("bales", 251.5f, 278f, 70f, 1f), ("bales", 209.5f, 277.6f, 95f, 1f), ("pots", 254f, 277.4f, 0f, 0.9f), ("pots", 234f, 279.3f, 0f, 0.8f), ("baskets", 247f, 280f, 10f, 0.9f), ("baskets", 176f, 274.8f, 60f, 0.8f), ("baskets", 260f, 277.6f, 30f, 0.9f),
            ("nets", 199.5f, 278.5f, 0f, 0.9f), ("nets", 270f, 275.8f, 0f, 0.9f), ("nets", 166f, 281f, 0f, 0.9f), ("nets", 317f, 274f, 0f, 0.9f), ("nets", 175.5f, 231f, 0f, 0.8f), ("planks", 212.5f, 268.4f, 84f, 1.4f), ("planks", 244f, 270.5f, 95f, 1.4f),
            ("midden", 148f, 217f, 30f, 1.3f), ("midden", 176f, 249f, 70f, 1.3f), ("midden", 317f, 240f, 0f, 1.3f), ("heap", 249f, 214f, 0f, 1f), ("ribs", 235f, 220f, 150f, 1.4f), ("baleen", 283.6f, 178f, 180f, 1.1f), ("pots", 263.7f, 184.3f, 0f, 0.6f), ("bales", 284f, 206.5f, 20f, 0.8f), ("baskets", 270.5f, 204.5f, 0f, 0.7f),
            ("pots", 163f, 246.5f, 0f, 0.6f), ("baskets", 168f, 219.2f, 30f, 0.6f), ("baskets", 157.5f, 234.4f, 0f, 0.6f), ("pots", 166f, 233f, 0f, 0.6f), ("baskets", 168.5f, 215f, 0f, 0.6f), ("nets", 157f, 219.5f, 0f, 0.7f), ("pots", 174f, 198f, 0f, 0.6f), ("baskets", 219f, 210f, 0f, 0.5f), ("pots", 224.6f, 199.5f, 0f, 0.5f), ("baskets", 226f, 219.5f, 0f, 0.5f), ("pots", 218.6f, 231.6f, 0f, 0.6f),
            ("pots", 267.6f, 235.4f, 0f, 0.6f), ("baskets", 283f, 239.5f, 0f, 0.7f), ("nets", 302f, 252f, 0f, 0.8f), ("baskets", 295f, 237f, 0f, 0.7f), ("pots", 311f, 191.6f, 0f, 0.6f), ("pots", 331f, 166f, 0f, 0.7f), ("bales", 204f, 114f, 40f, 0.9f), ("ribs", 243f, 251.6f, 100f, 1.4f),
        })
        {
            Action<KitRecipe, int> make = what switch { "ribs" => RibStack, "heap" => BoneHeap, "baleen" => BaleenRow, "pots" => reach < 0.85f ? (r, k) => Pots(r, k, 3) : (r, k) => Pots(r, k, 4 + (int)(4f * U(k, 0, 7641))), "bales" => Bales, "baskets" => Baskets, "nets" => Nets, "planks" => Planks, _ => Midden };
            l.Loose(what, x, z, turn, reach, make);
        }
    }

    static void RyePot(KitRecipe r, int seed)
    {
        BoneParts.Drum(r, U(seed, 1, 7691) < 0.4f ? BoneParts.OldBone : BoneParts.Vertebra, new Vector3(0f, -0.05f, 0f), 0.5f + 0.12f * U(seed, 2, 7693), 0.42f, 60f * U(seed, 3, 7695), true);
        r.Begin(KitPart.Panel, BoneParts.Rye);
        for (int i = 0; i < 11; i++)
        {
            float a = 2.4f * i, high = 0.45f + 0.4f * U(seed, i, 7697);
            r.Add(SolidShape.Pyramid, i % 3 == 0 ? BoneParts.OldRye : BoneParts.Rye, new Vector3(0.1f * Mathf.Cos(a), 0.35f + high * 0.5f, 0.1f * Mathf.Sin(a)), new Vector3(0.05f, high, 0.02f), Quaternion.Euler(20f * Mathf.Sin(a), 57f * i, -20f * Mathf.Cos(a)));
        }
    }

    static void Doors(Laying l)
    {
        int n = 0;
        foreach (var h in BoneLanding.Houses)
        {
            n++;
            if (h.kit is not (BoneLandingKit.RibHouse or BoneLandingKit.KelpHut)) continue;
            var across = new Vector2(-h.Front.y, h.Front.x);
            int seed = h.Seed;
            foreach (float s in new[] { -1f, 1f })
            {
                float u = U(seed, (int)s + 2, 7701);
                var p = h.Door + h.Front * 0.55f + across * (s * Mathf.Min(h.wide * 0.5f - 0.2f, 1.7f));
                if (u < 0.34f) l.Loose("rye pot", p.x, p.y, 90f * u, 0.32f, RyePot);
                else if (u < 0.5f) l.Loose("pots", p.x, p.y, 0f, 0.42f, (r, k) =>
                {
                    BoneParts.Pot(r, new Vector3(-0.2f, -0.03f, 0f), 0.44f, 0.5f, k, true);
                    BoneParts.Pot(r, new Vector3(0.24f, -0.03f, 0.12f), 0.34f, 0.36f, k + 1);
                });
                else if (u < 0.66f) l.Loose("stool", p.x, p.y, 300f * u, 0.35f, (r, k) =>
                {
                    BoneParts.Drum(r, BoneParts.Vertebra, new Vector3(0f, -0.03f, 0f), 0.52f, 0.42f, 30f, true);
                    BoneParts.Basket(r, new Vector3(0.45f, 0f, 0.1f), 0.36f, 0.26f, k);
                });
                else if (u < 0.78f && h.standing != Standing.High) l.Loose("nets", p.x, p.y, 0f, 0.5f, Nets);
            }
        }
    }

    static void Fence(KitRecipe r, int seed, Vector3 a, Vector3 b, Func<float, float> foot, float tall = 1.3f)
    {
        float length = Vector3.Distance(a, b);
        int n = Mathf.RoundToInt(length / 0.42f);
        for (int i = 0; i < n; i++)
        {
            if (U(seed, i, 7711) < 0.08f) continue;
            float t = (i + 0.5f) / n, high = tall * (0.75f + 0.3f * U(seed, i, 7713));
            var p = Vector3.Lerp(a, b, t);
            p.y = foot(t);
            BoneParts.Bowed(r, U(seed, i, 7715) < 0.4f ? BoneParts.OldRib : BoneParts.Rib, p - Vector3.up * 0.25f, p + new Vector3(0.12f * KitNoise.Hash(seed, i, 7717), high, 0.14f * KitNoise.Hash(seed, i, 7719)), Vector3.zero, 0.055f, 0.03f, 1);
        }
        int rails = Mathf.Max(1, Mathf.RoundToInt(length / 2.4f));
        for (int i = 0; i < rails; i++)
        {
            Vector3 p = Vector3.Lerp(a, b, i / (float)rails), q = Vector3.Lerp(a, b, (i + 1f) / rails);
            p.y = foot(i / (float)rails) + 0.6f * tall;
            q.y = foot((i + 1f) / rails) + 0.63f * tall;
            BoneParts.Bowed(r, BoneParts.Rib, p, q, Vector3.zero, 0.042f, 0.035f, 1, KitPart.Beam);
        }
    }

    static void Fences(Laying l)
    {
        void Run(params (float x, float z)[] points)
        {
            for (int i = 1; i < points.Length; i++)
            {
                Vector2 a = new(points[i - 1].x, points[i - 1].z), b = new(points[i].x, points[i].z);
                float length = Vector2.Distance(a, b);
                int pieces = Mathf.Max(1, Mathf.RoundToInt(length / 1.6f));
                float start = float.NaN;
                for (int k = 0; k <= pieces; k++)
                {
                    bool clear = k < pieces;
                    if (clear)
                        for (float t = 0f; t <= 1f; t += 0.25f) clear &= l.Free(Vector2.Lerp(a, b, (k + t) / pieces), 0.16f);
                    if (clear && float.IsNaN(start)) start = k / (float)pieces;
                    if (clear || float.IsNaN(start)) continue;
                    Vector2 p = Vector2.Lerp(a, b, start), q = Vector2.Lerp(a, b, k / (float)pieces);
                    start = float.NaN;
                    float level = l.High(p);
                    l.Put("rib fence", p.x, p.y, 0f, (r, seed) => Fence(r, seed, Vector3.zero, new Vector3(q.x - p.x, 0f, q.y - p.y), t => l.High(Vector2.Lerp(p, q, t)) - level, p.y < 136f && q.y > 118f && p.x < 285f ? 0.85f : 1.3f));
                }
            }
        }
        Run((212f, 124.5f), (222f, 130.4f), (236f, 134f), (250f, 130f), (265f, 124.6f), (279f, 123.6f));
        Run((196f, 130f), (196.5f, 136.4f), (199f, 137.3f));
        Run((203.4f, 136.8f), (205f, 133f), (208.5f, 128.4f));
        Run((324f, 184.6f), (340f, 171f), (340.2f, 154f), (326f, 141f), (306f, 134.4f), (296f, 126.6f));
        Run((258f, 235.5f), (266f, 233.2f), (280f, 236.2f), (300f, 244f), (312f, 253f));
        Run((272f, 227f), (283f, 230f), (296f, 235.6f), (308f, 242.4f));
        Run((318f, 238f), (334f, 239f), (334f, 253f), (322f, 253.6f));
        Run((156f, 232f), (157f, 224f));
        Run((241f, 249f), (246f, 241f), (254f, 229f));
        Run((230.4f, 250.4f), (233.6f, 244.6f), (238.8f, 237.6f), (246.4f, 229.6f));
        Run((239f, 235f), (247f, 224f));
        Run((286f, 186f), (298f, 187f), (310f, 183f));
    }

    static void Yards(Laying l)
    {
        foreach (var h in BoneLanding.Houses)
        {
            if (!h.lived) continue;
            int seed = h.Seed;
            var across = new Vector2(-h.Front.y, h.Front.x);
            float side = h.wide * 0.5f + 1.3f, back = h.deep * 0.5f + 3.2f, front = h.deep * 0.5f - 1f;
            Vector2 At(float a, float b) => h.at + across * a + h.Front * b;
            bool walled = h.standing != Standing.Low && U(seed, 1, 7731) < 0.55f;
            void Run(Vector2 a, Vector2 b)
            {
                float length = Vector2.Distance(a, b);
                int pieces = Mathf.Max(1, Mathf.RoundToInt(length / 1.4f));
                for (int k = 0; k < pieces; k++)
                {
                    Vector2 p = Vector2.Lerp(a, b, k / (float)pieces), q = Vector2.Lerp(a, b, (k + 1f) / pieces);
                    if (!l.Free(p, 0.25f) || !l.Free(q, 0.25f) || !l.Free((p + q) * 0.5f, 0.25f)) continue;
                    float level = l.High(p), end = l.High(q) - level;
                    if (Mathf.Abs(end) > 0.8f) continue;
                    if (walled) l.Put("yard wall", p.x, p.y, 0f, (r, s) => BoneParts.Wall(r, Vector3.zero, new Vector3(q.x - p.x, 0f, q.y - p.y), x => Mathf.Lerp(0f, end, x / length * pieces) - 0.25f, x => Mathf.Lerp(0f, end, x / length * pieces) + 0.62f + 0.3f * U(s, 2, 7733), 0.4f, 0.4f, s, null, true, 0.35f, false));
                    else l.Put("rib fence", p.x, p.y, 0f, (r, s) => Fence(r, s, Vector3.zero, new Vector3(q.x - p.x, 0f, q.y - p.y), t => end * t, h.standing == Standing.Low ? 1f : 1.2f));
                }
            }
            Run(At(-side, front), At(-side, -back));
            Run(At(-side, -back), At(side, -back));
            Run(At(side, -back), At(side, front));
            for (float a = -side + 0.7f; a < side - 0.4f; a += 0.62f)
                for (float b = 0.9f; b < 2.6f; b += 0.7f)
                {
                    var p = At(a, -h.deep * 0.5f - b);
                    if (!l.Free(p, 0.2f) || U(seed, (int)(a * 13f + b * 31f), 7735) < 0.2f) continue;
                    bool kale = U(seed, 3, 7737) < 0.5f;
                    l.Put(kale ? "sea kale" : "beach rye", p.x, p.y, 77f * a, (r, s) => Plant(r, s, kale));
                }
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
            for (float b = -g.deep * 0.5f + 0.7f; b < g.deep * 0.5f - 0.3f; b += 0.85f)
                for (float a = -g.wide * 0.5f + 0.5f; a < g.wide * 0.5f - 0.2f; a += kale ? 0.75f : 0.5f)
                {
                    var o = by * new Vector3(a, 0f, b);
                    var p = new Vector2(g.x + o.x, g.z + o.z);
                    if (!l.Free(p, 0.15f) || U(n, (int)(a * 11f + b * 37f), 7751) < 0.1f) continue;
                    l.Put(kale ? "sea kale" : "beach rye", p.x, p.y, 53f * a, (r, s) => Plant(r, s, kale));
                }
        }
    }

    static void Stalls(Laying l)
    {
        int n = 0;
        foreach (var (x, z, turn) in new[] { (240.2f, 270.4f, 176f), (245.2f, 271f, 184f), (218.2f, 269.2f, 168f), (258.6f, 186.6f, 20f), (281f, 205f, 190f), (222f, 177.6f, 200f) })
        {
            int kind = n++;
            l.Loose("kelp stall", x, z, turn, 1.35f, (r, seed) =>
            {
                BoneLandingKit.Stall(r, Vector3.zero, 0f, (kind * 5) % 6, seed);
                foreach (float s in new[] { -1f, 1f }) BoneParts.Bowed(r, BoneParts.Rib, new Vector3(s * 1.25f, -0.1f, 0.5f), new Vector3(s * 1.15f, 2.5f, -0.35f), Vector3.right * s * 0.14f + Vector3.forward * 0.2f, 0.075f, 0.045f, 4);
                BoneParts.Bowed(r, BoneParts.Rib, new Vector3(-1.4f, 2.44f, -0.2f), new Vector3(1.4f, 2.46f, -0.2f), Vector3.up * 0.06f, 0.05f, 0.04f, 2, KitPart.Beam);
                BoneParts.Awning(r, -1.45f, 1.45f, -1.05f, 0.85f, 2.42f, 2.62f, seed, Standing.Middle, kind % 2 == 0 ? BoneParts.Dyed : null, 0.1f);
            });
        }
        foreach (var (x, z, turn, kind) in new[] { (235.4f, 273.4f, 14f, 0), (222.4f, 275.6f, 70f, 1), (233.6f, 276.4f, 95f, 2), (221f, 279.4f, 8f, 0), (252f, 273.6f, 20f, 1), (207f, 274.6f, 80f, 2), (257.4f, 196.4f, 88f, 1), (258f, 203.6f, 10f, 2), (280.6f, 190f, 85f, 0), (300f, 267f, 40f, 0), (282f, 268f, 95f, 2), (173.4f, 219f, 20f, 0), (166.4f, 227.6f, 65f, 0), (155f, 249.8f, 60f, 2), (147f, 266.8f, 90f, 1) })
            l.Loose("a mat spread", x, z, turn, 0.95f, (r, seed) =>
            {
                for (int i = 0; i < 2; i++) BoneParts.Slab(r, kind == 1 ? BoneParts.Dyed : i == 0 ? BoneParts.Rye : BoneParts.OldRye, new Vector3(0.62f * (i * 2 - 1) * 0.92f, 0.03f + 0.01f * i, 0.1f * i), new Vector3(1.18f, 0.03f, 1.7f), Quaternion.Euler(0f, 4f * (i * 2 - 1), 0f));
                for (int i = 0; i < 12; i++)
                {
                    var at = new Vector3(-0.9f + 0.36f * (i % 6), 0.07f, i < 6 ? -0.4f : 0.42f);
                    if (kind == 0) BoneParts.Slab(r, BoneParts.SplitFish, at, new Vector3(0.2f, 0.04f, 0.6f), Quaternion.Euler(0f, 12f * KitNoise.Hash(seed, i, 7771), 0f));
                    else if (kind == 1 && i % 2 == 0) BoneParts.Pot(r, at, 0.24f + 0.1f * U(seed, i, 7773), 0.24f + 0.16f * U(seed, i, 7775), seed + i, i % 3 == 0);
                    else if (kind == 2) BoneParts.Slab(r, i % 3 == 0 ? BoneParts.NewKelp : BoneParts.Kelp, at, new Vector3(0.26f, 0.05f, 0.72f), Quaternion.Euler(0f, 18f * KitNoise.Hash(seed, i, 7777), 0f));
                }
            });
        foreach (var (x, z) in new[] { (166.4f, 221f), (163.4f, 235.6f), (157.4f, 246.2f), (170f, 210f), (186f, 200.5f), (164.6f, 259.4f) })
            l.Loose("a cooking ring", x, z, 0f, 0.75f, (r, seed) =>
            {
                for (int i = 0; i < 9; i++) BoneParts.EndOn(r, i % 3 == 0 ? BoneParts.OldBone : BoneParts.Vertebra, new Vector3(0.55f * Mathf.Cos(i * 0.698f), 0.08f, 0.55f * Mathf.Sin(i * 0.698f)), 0.28f, 0.24f, Quaternion.Euler(0f, 40f * i, 0f));
                for (int i = 0; i < 5; i++) r.Add(SolidShape.Cone, CityLooks.Ember, new Vector3(0.16f * Mathf.Cos(i * 1.3f), 0.14f, 0.16f * Mathf.Sin(i * 1.3f)), new Vector3(0.12f, 0.24f + 0.1f * U(seed, i, 7761), 0.12f), Quaternion.identity);
                for (int i = 0; i < 3; i++) BoneParts.Bowed(r, BoneParts.OldRib, new Vector3(0.62f * Mathf.Cos(i * 2.09f), 0f, 0.62f * Mathf.Sin(i * 2.09f)), new Vector3(-0.08f * Mathf.Cos(i * 2.09f), 1.35f, -0.08f * Mathf.Sin(i * 2.09f)), Vector3.zero, 0.04f, 0.02f, 2);
                BoneParts.Cord(r, new Vector3(0f, 1.25f, 0f), new Vector3(0f, 0.75f, 0f), 0.02f);
                BoneParts.Drum(r, BoneParts.Soot, new Vector3(0f, 0.42f, 0f), 0.44f, 0.34f);
            });
    }

    static void Strung(Laying l)
    {
        for (int i = 0; i < BoneLanding.Houses.Length; i++)
            for (int k = i + 1; k < BoneLanding.Houses.Length; k++)
            {
                BoneHouse a = BoneLanding.Houses[i], b = BoneLanding.Houses[k];
                if (a.kit != BoneLandingKit.RibHouse || b.kit != BoneLandingKit.RibHouse || Vector2.Dot(a.Front, b.Front) > -0.8f || a.form is "inn" or "side-on" || b.form is "inn" or "side-on") continue;
                Vector2 p = a.Door - a.Front * 0.5f, q = b.Door - b.Front * 0.5f;
                if (Vector2.Distance(p, q) > 11f || Vector2.Dot((q - p).normalized, a.Front) < 0.75f) continue;
                float level = BoneLanding.FloorOf(a) + a.high - 0.15f, end = BoneLanding.FloorOf(b) + b.high - 0.15f;
                l.Put("a line from house to house", p.x, p.y, 0f, (r, seed) =>
                {
                    var to = new Vector3(q.x - p.x, end - level, q.y - p.y);
                    BoneLandingKit.Festoon(r, Vector3.zero, to, 0.3f, seed, 1);
                    BoneParts.Fronds(r, to * 0.24f + Vector3.down * 0.2f, to * 0.42f + Vector3.down * 0.27f, 0.75f, seed + 1, Standing.Middle, 0.9f);
                    for (int m = 0; m < 4; m++) BoneParts.Split(r, to * (0.58f + 0.055f * m) + Vector3.down * 0.27f, 0.55f, Heading(q - p) + 90f, seed + m);
                }, level: level);
            }
    }

    static void Plant(KitRecipe r, int seed, bool kale)
    {
        r.Begin(KitPart.Panel, BoneParts.Kelp);
        int n = kale ? 6 : 7;
        for (int i = 0; i < n; i++)
        {
            float a = 360f * i / n + 40f * U(seed, i, 7741), high = kale ? 0.34f : 0.55f + 0.3f * U(seed, i, 7743);
            var by = Quaternion.Euler(0f, a, 0f) * Quaternion.Euler(kale ? 48f : 14f, 0f, 0f);
            r.Add(SolidShape.Pyramid, kale ? CityLooks.Turf : i % 3 == 0 ? BoneParts.OldRye : BoneParts.Rye, by * new Vector3(0f, high * 0.5f, 0.02f), new Vector3(kale ? 0.22f : 0.05f, high, 0.025f), by);
        }
    }

    static void Birds(Laying l)
    {
        foreach (var (x, z, up, turn) in new[] { (212f, 283.7f, 0.34f, 20f), (228.8f, 283.8f, 0.36f, 190f), (251f, 283.8f, 0.35f, 80f), (208.4f, 280.2f, 0f, 130f), (217f, 279f, 0f, 260f), (168.6f, 293f, 0.05f, 40f), (171f, 290.5f, 0.04f, 200f) })
            l.Put("a gull", x, z, turn, (r, seed) => BoneParts.Gull(r, Vector3.zero, 0f, seed), up: up, level: z > 288f ? 1.95f : 1.6f);
    }
}
