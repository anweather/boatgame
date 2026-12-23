using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The hand that draws what stands in a hull's rooms (HulkThings): boxes, spars, ropes, casks and cloths in the frame of the thing being drawn (x along the side it stands against, z into the room, y up from the floor), and what hangs, hung as a plumb line hangs in a hull that lies over: straight down in the world, askew to her beams.
public sealed class HulkCraft
{
    public readonly Grown g;
    public readonly KitRecipe r;
    public readonly KitStorey lit;
    public readonly HulkRoom room;
    public readonly int seed;
    readonly Vector3 plumb;

    public HulkCraft(Grown g, KitRecipe r, KitStorey lit, HulkRoom room, Vector3 plumb, int seed)
    {
        this.g = g;
        this.r = r;
        this.lit = lit;
        this.room = room;
        this.plumb = plumb;
        this.seed = seed;
    }

    public Vector3 Down => Quaternion.Inverse(g.turn) * plumb;

    public float Ceiling => room.high;

    public float U(int k, int salt) => RigShapes.U(seed, k, salt);

    public static Vector3 V(float x, float y, float z) => new(x, y, z);

    public Vector3 Out(Vector3 p) => g.at + g.turn * p;

    public void Box(string look, Vector3 at, Vector3 size, Quaternion? turn = null) => RigShapes.Slab(g, look, at, size, turn ?? Quaternion.identity);

    public void Spar(string look, Vector3 a, Vector3 b, float thick, int sides = 6) => RigShapes.Spar(g, a, b, thick, thick * 0.92f, look, sides);

    public void Rope(Vector3 a, Vector3 b, float sag = 0f, float thick = 0.022f, string look = null) => RigShapes.Line(g, a, b, sag, thick, sag > 0f ? 5 : 1, look, 4);

    public Vector3 Hang(Vector3 hook, float drop) => hook + Down * drop;

    public void Lamp(Vector3 hook, float drop, float size = 0.12f, bool first = false, float shine = 1.1f)
    {
        Vector3 at = Hang(hook, drop + size), way = -Down;
        if (drop > 0.02f) Rope(hook, at + way * size * 1.5f, 0f, 0.016f);
        g.Tube(new[] { at - way * size, at - way * size * 0.3f, at + way * size * 0.5f, at + way * size }, t => size * (0.62f + 0.2f * Mathf.Sin(Mathf.PI * t)), 8, (_, _) => RigShapes.Lamp);
        g.Tube(new[] { at + way * size * 0.98f, at + way * size * 1.6f }, t => size * (0.92f - 0.8f * t), 8, (_, _) => RigShapes.Iron);
        g.Tube(new[] { at - way * size * 1.12f, at - way * size * 0.98f }, _ => size * 0.8f, 8, (_, _) => RigShapes.Iron);
        for (int k = 0; k < 4; k++)
        {
            float a = RigShapes.Round * (k + 0.5f) / 4f;
            var out_ = V(Mathf.Cos(a), 0f, Mathf.Sin(a)) * size * 0.86f;
            RigShapes.Spar(g, at + out_ - way * size, at + out_ + way * size, 0.012f, 0.012f, RigShapes.Iron, 3);
        }
        if (first && lit.lamp == null) lit.lamp = Out(at);
        lit.small.Add((Out(at), shine, RigShapes.Lamp));
    }

    public void Fire(Vector3 at) => lit.fire ??= Out(at);

    public void Seat(Vector3 at, float facing = 0f, bool lying = false, int takes = 1)
    {
        var way = g.turn * (Quaternion.Euler(0f, facing, 0f) * Vector3.forward);
        r.Rest(Out(at), Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg, lying, takes);
    }

    public void Pot(Vector3 at, float high, string look) => HulkLandingKit.Crock(g, at, high, look);

    public void Bowl(Vector3 at, float round, string look, string filled = null)
    {
        g.Handled(round < HandWords.CupMost ? HandWords.Cup : null, () =>
        {
            g.Tube(new[] { at, at + Vector3.up * round * 0.25f, at + Vector3.up * round * 0.6f }, t => round * (0.5f + 0.5f * t), 9, (_, _) => look, null, false);
            g.Tube(new[] { at + Vector3.up * round * 0.44f, at + Vector3.up * round * 0.46f }, _ => round * 0.84f, 9, (_, _) => filled ?? RigShapes.OldTar);
        });
    }

    public void Roll(string look, Vector3 a, Vector3 b, float round, int sides = 7) => g.Tube(new[] { a, Vector3.Lerp(a, b, 0.06f), Vector3.Lerp(a, b, 0.94f), b }, t => round * (t < 0.02f || t > 0.98f ? 0.72f : 1f), sides, (_, _) => look);

    public void Hung(string look, Vector3 a, Vector3 b, float drop, int salt = 0)
    {
        Vector3 way = (b - a).normalized, out_ = Vector3.Cross(way, Vector3.up).normalized, down = Down;
        Vector3 At(int i, int j) => Vector3.Lerp(a, b, i / 6f) + down * (drop * j / 3f * (1f - 0.06f * U(i + salt, 9421))) + out_ * (0.035f * j / 3f * Mathf.Sin(2.3f * i + salt + seed));
        g.Leaf(6, 3, At, look);
    }

    public void Bedding(string cover, string pillow, float x0, float x1, float z0, float z1, float y, int heads)
    {
        Box(CityLooks.OldSail, V((x0 + x1) * 0.5f, y, (z0 + z1) * 0.5f), V(x1 - x0, 0.12f, z1 - z0));
        float w = z1 - z0;
        g.Sheet(8, 6, (i, j) =>
        {
            float u = i / 8f, v = j / 6f;
            return V(Mathf.Lerp(x0 + 0.42f, x1 + 0.01f, u), y + 0.075f + 0.055f * Mathf.Sin(Mathf.PI * v) * (0.7f + 0.3f * Mathf.Sin(5f * u + seed)) + 0.018f * Mathf.Sin(9f * u + 7f * v) - (j is 0 or 6 ? 0.09f : 0f), z0 - 0.01f + (w + 0.02f) * v);
        }, (i, j) => (i + j + seed) % 9 == 0 ? pillow : cover, false, true);
        for (int k = 0; k < heads; k++) g.Tube(new[] { V(x0 + 0.2f, y + 0.12f, z0 + w * (k + 0.12f) / heads), V(x0 + 0.2f, y + 0.13f, z0 + w * (k + 0.5f) / heads), V(x0 + 0.2f, y + 0.12f, z0 + w * (k + 0.88f) / heads) }, t => 0.06f + 0.05f * Mathf.Sin(Mathf.PI * t), 7, (_, _) => pillow);
    }
}
