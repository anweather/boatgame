// What an eye sees in a cave (#211), its field marched ray by ray: by a torch in the hand with no other light, or its door from outside by day; the painted hands, the hearth and the pots drawn from the plan's list.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

public sealed class CavePicture
{
    public const float Field = 78f, Far = 60f, Torchlight = 5.5f, Bounce = 0.012f, GroundCell = 0.5f;
    public const int GroundSide = 160;

    static readonly Vector3 Sun = new Vector3(0.75f, 0.6f, -0.25f).normalized, FlameColour = new(1f, 0.66f, 0.34f);

    readonly HomeCave cave;
    readonly CaveField field;
    readonly List<CaveThing> hands, pots;
    readonly CaveThing hearth;
    readonly float[] ground = new float[GroundSide * GroundSide];
    readonly Vector2 corner;

    public CavePicture(HomeCave cave)
    {
        this.cave = cave;
        field = cave.plan.field;
        hands = cave.plan.things.Where(t => t.kind is CaveThingKind.LeftHand or CaveThingKind.RightHand).ToList();
        pots = cave.plan.things.Where(t => t.kind > CaveThingKind.Hearth).ToList();
        hearth = cave.plan.things.First(t => t.kind == CaveThingKind.Hearth);
        corner = new Vector2(cave.door.at.x, cave.door.at.z) - Vector2.one * (GroundSide * GroundCell * 0.5f);
        for (int j = 0; j < GroundSide; j++)
            for (int i = 0; i < GroundSide; i++) ground[j * GroundSide + i] = cave.Drawn(corner + new Vector2(i, j) * GroundCell);
    }

    float Ground(float x, float z)
    {
        float u = Mathf.Clamp((x - corner.x) / GroundCell, 0f, GroundSide - 1.01f), v = Mathf.Clamp((z - corner.y) / GroundCell, 0f, GroundSide - 1.01f);
        int i = (int)u, j = (int)v, k = j * GroundSide + i;
        return Mathf.Lerp(Mathf.Lerp(ground[k], ground[k + 1], u - i), Mathf.Lerp(ground[k + GroundSide], ground[k + GroundSide + 1], u - i), v - j);
    }

    float Scene(Vector3 p) => Mathf.Min(Mathf.Max((p.y - Ground(p.x, p.z)) * 0.3f, field.Distance(p) * 1.4f), Things(p));

    float Things(Vector3 p)
    {
        float d = float.MaxValue;
        if ((p - hearth.at).sqrMagnitude < 1.5f)
            for (int k = 0; k < 9; k++)
            {
                float a = k * Mathf.PI * 2f / 9f;
                var q = p - hearth.at - new Vector3(Mathf.Cos(a) * hearth.size, 0.04f, Mathf.Sin(a) * hearth.size);
                d = Mathf.Min(d, new Vector3(q.x, q.y * 1.3f, q.z).magnitude * 0.75f - 0.075f - 0.02f * Seeded.Unit(5, k));
            }
        else d = (p - hearth.at).magnitude - 1.1f;
        foreach (var pot in pots) d = Mathf.Min(d, Pot(pot, p));
        return d;
    }

    static float Pot(CaveThing pot, Vector3 p)
    {
        var q = p - pot.at;
        float round = Mathf.Sqrt(q.x * q.x + q.z * q.z), size = pot.size;
        if (new Vector2(round, q.y).magnitude > size * 4f) return new Vector2(round, q.y).magnitude - size * 3f;
        float tall = pot.kind == CaveThingKind.Bowl ? size * 0.8f : pot.kind == CaveThingKind.Flask ? size * 2.1f : size * 1.7f;
        if (pot.kind == CaveThingKind.BrokenJar) tall = size * (0.9f + 0.35f * Mathf.Sin(Mathf.Atan2(q.z, q.x) * 2f + pot.turn));
        float t = Mathf.Clamp01(q.y / tall);
        float wide = pot.kind == CaveThingKind.Bowl ? size * Mathf.Lerp(0.45f, 1f, Mathf.Sqrt(t)) : pot.kind == CaveThingKind.Flask ? size * (0.25f + 0.55f * Mathf.Sin(Mathf.Clamp01(t * 1.35f) * Mathf.PI * 0.95f)) : size * (0.5f + 0.42f * Mathf.Sin(t * Mathf.PI * 0.85f));
        return Mathf.Max(Mathf.Max(round - wide, wide - 0.025f - round - (q.y < 0.02f ? 1f : 0f)), Mathf.Abs(q.y - tall * 0.5f) - tall * 0.5f) * 0.55f;
    }

    public Picture Torch(Vector3 eye, Vector3 at, int width, int height)
    {
        var (ahead, right, up) = Frame(eye, at);
        var flame = eye + right * 0.45f + ahead * 0.35f - up * 0.05f;
        return Draw(eye, ahead, right, up, width, height, p =>
        {
            var n = Normal(p);
            var to = flame - p;
            float d = to.magnitude;
            var way = to / d;
            float lit = Mathf.Max(0f, Vector3.Dot(n, way)) / (d * d + 0.3f) * Shade(p + n * 0.03f, way, d - 0.05f);
            float round = Mathf.Clamp01(Scene(p + n * 0.4f) / 0.35f);
            var c = Skin(p, n);
            float light = Torchlight * lit + Bounce * round * 6f / (1f + d * d * 0.25f);
            return new Vector3(c.x * FlameColour.x, c.y * FlameColour.y, c.z * FlameColour.z) * light;
        }, new Vector3(0.002f, 0.002f, 0.004f));
    }

    public Picture Day(Vector3 eye, Vector3 at, int width, int height)
    {
        var (ahead, right, up) = Frame(eye, at);
        return Draw(eye, ahead, right, up, width, height, p =>
        {
            var n = Normal(p);
            bool hollow = p.y < Ground(p.x, p.z) - 0.15f;
            float into = cave.plan.door.Local(new Vector2(p.x, p.z)).y > 0f ? field.InFrom(new Vector2(p.x, p.z)) : 0f;
            float sky = hollow ? CaveMesh.Daylight(into) * 0.45f : 1f;
            var grass = Vector3.Lerp(new Vector3(0.2f, 0.32f, 0.1f), new Vector3(0.3f, 0.27f, 0.23f), Mathf.Clamp01((0.75f - n.y) * 5f)) * (0.8f + 0.4f * Grain(p, 0.5f));
            var c = hollow ? Skin(p, n) : grass;
            float light = 0.75f * sky * (0.6f + 0.4f * n.y) + (Vector3.Dot(n, Sun) > 0f ? 1.3f * Vector3.Dot(n, Sun) * Shade(p + n * 0.06f, Sun, 25f) : 0f);
            return c * light;
        }, new Vector3(0.45f, 0.62f, 0.85f));
    }

    static (Vector3 ahead, Vector3 right, Vector3 up) Frame(Vector3 eye, Vector3 at)
    {
        var ahead = (at - eye).normalized;
        var right = Vector3.Cross(Vector3.up, ahead).normalized;
        return (ahead, right, Vector3.Cross(ahead, right));
    }

    Picture Draw(Vector3 eye, Vector3 ahead, Vector3 right, Vector3 up, int width, int height, Func<Vector3, Vector3> shade, Vector3 beyond)
    {
        var picture = new Picture(width, height);
        float half = Mathf.Tan(Field * 0.5f * Mathf.Deg2Rad);
        Parallel.For(0, height, y =>
        {
            for (int x = 0; x < width; x++)
            {
                float u = (x + 0.5f - width * 0.5f) / (width * 0.5f) * half, v = (height * 0.5f - y - 0.5f) / (width * 0.5f) * half;
                var way = (ahead + right * u + up * v).normalized;
                float t = 0.05f;
                bool hit = false;
                for (int k = 0; k < 260 && t < Far; k++)
                {
                    float d = Scene(eye + way * t);
                    if (d < 0.002f + 0.0007f * t)
                    {
                        hit = true;
                        break;
                    }
                    t += d;
                }
                var c = hit ? shade(eye + way * t) : beyond;
                picture.Set(x, y, Tone(c.x), Tone(c.y), Tone(c.z));
            }
        });
        return picture;
    }

    static float Tone(float v) => Mathf.Pow(1f - Mathf.Exp(-Mathf.Max(0f, v) * 1.6f), 1f / 2.2f);

    float Shade(Vector3 from, Vector3 way, float far)
    {
        float light = 1f;
        for (float t = 0.03f; t < far;)
        {
            float d = Scene(from + way * t);
            if (d < 0.001f) return 0f;
            light = Mathf.Min(light, d * 30f / t);
            t += Mathf.Max(d, 0.01f);
        }
        return light;
    }

    Vector3 Normal(Vector3 p)
    {
        const float e = 0.012f;
        return new Vector3(
            Scene(p + new Vector3(e, 0f, 0f)) - Scene(p - new Vector3(e, 0f, 0f)),
            Scene(p + new Vector3(0f, e, 0f)) - Scene(p - new Vector3(0f, e, 0f)),
            Scene(p + new Vector3(0f, 0f, e)) - Scene(p - new Vector3(0f, 0f, e))).normalized;
    }

    static float Grain(Vector3 p, float cell) => IslandPlan.Noise(new Vector2(p.x + p.y * 0.7f, p.z - p.y * 0.6f) / cell) + 0.5f;

    Vector3 Skin(Vector3 p, Vector3 n)
    {
        foreach (var pot in pots)
            if (Pot(pot, p) < 0.004f) return new Vector3(0.55f, 0.3f, 0.18f) * (0.8f + 0.3f * Grain(p, 0.05f));
        if (Things(p) < 0.004f) return new Vector3(0.22f, 0.2f, 0.19f);
        var paint = CaveMesh.Paint(field, p, n, 5f);
        var part = (CliffPart)Mathf.FloorToInt(paint.a * 4f);
        float grain = 0.55f * Grain(p, 0.35f) + 0.45f * Grain(p, 0.07f);
        var c = part == CliffPart.Floor ? new Vector3(0.62f, 0.5f, 0.36f) * (0.85f + 0.3f * grain)
            : Vector3.Lerp(new Vector3(0.25f, 0.23f, 0.22f), new Vector3(0.46f, 0.42f, 0.38f), grain) * (1f - 0.35f * paint.g);
        var ash = p - hearth.at;
        float fire = new Vector2(ash.x, ash.z).magnitude;
        if (Mathf.Abs(ash.y) < 0.3f) c = Vector3.Lerp(new Vector3(0.05f, 0.05f, 0.05f), c, Mathf.Clamp01((fire - hearth.size * 0.8f) / 0.35f));
        foreach (var hand in hands)
        {
            var off = p - hand.at;
            if (off.sqrMagnitude > 0.16f) continue;
            var side = Vector3.Cross(Vector3.up, hand.facing).normalized;
            float r = hand.turn * Mathf.Deg2Rad, a = Vector3.Dot(off, side), b = off.y;
            var q = new Vector2(a * Mathf.Cos(r) + b * Mathf.Sin(r), b * Mathf.Cos(r) - a * Mathf.Sin(r)) / hand.size;
            if (hand.kind == CaveThingKind.RightHand) q.x = -q.x;
            float shape = Hand(q);
            float blown = Mathf.Clamp01(1.15f - Mathf.Max(0f, shape) * 3.2f - 0.5f * Grain(p, 0.03f)) * (shape > 0f ? 1f : 0f);
            c = Vector3.Lerp(c, new Vector3(0.5f, 0.12f, 0.05f), blown);
        }
        return c;
    }

    static float Hand(Vector2 q)
    {
        float d = new Vector2(q.x, (q.y + 0.12f) * 0.9f).magnitude - 0.24f;
        for (int k = 0; k < 5; k++)
        {
            float a = (k == 0 ? -62f : -24f + 16f * (k - 1)) * Mathf.Deg2Rad, reach = k == 0 ? 0.45f : k == 4 ? 0.52f : k == 2 ? 0.68f : 0.62f;
            var tip = new Vector2(Mathf.Sin(a), Mathf.Cos(a)) * reach + new Vector2(0f, -0.1f);
            d = Mathf.Min(d, GrownHome.ToSegment(q, new Vector2(tip.x * 0.2f, -0.1f), tip) - 0.055f);
        }
        return d;
    }
}
