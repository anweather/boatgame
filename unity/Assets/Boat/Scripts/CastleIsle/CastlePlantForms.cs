using System.Collections.Generic;
using UnityEngine;
using static CastlePlant;

// Where a tree's boughs and clouds of leaves lie on the castle island (#1823). A pine by its form: how its trunk leans and bends from the sea wind (which blows toward +x), and its flat clouds, each at the end of its own bough, more of them and further out on the lee side; seven forms of black pine (leaning, flagged, crooked, twin, upright in layers, crouching on a cliff, an old one propped wide) and four of red. A broad-leaved tree by clouds heaped round, tall, two-headed or leaning.
public static class CastlePlantForms
{
    readonly struct Shape
    {
        public readonly float high, wide, lean, crook, bare, flagged, flat;
        public readonly int clouds, trunks;
        public Shape(float high, float wide, float lean, float crook, float bare, float flagged, float flat, int clouds, int trunks = 1) => (this.high, this.wide, this.lean, this.crook, this.bare, this.flagged, this.flat, this.clouds, this.trunks) = (high, wide, lean, crook, bare, flagged, flat, clouds, trunks);
    }

    static readonly Shape[] pines =
    {
        new(0.95f, 0.85f, 0.34f, 0.10f, 0.34f, 0.45f, 0.36f, 11), new(0.78f, 1.05f, 0.50f, 0.06f, 0.30f, 0.95f, 0.30f, 10), new(0.72f, 0.95f, 0.16f, 0.30f, 0.24f, 0.25f, 0.38f, 11), new(0.88f, 1f, 0.22f, 0.12f, 0.30f, 0.30f, 0.36f, 13, 2),
        new(1.15f, 0.72f, 0.06f, 0.07f, 0.20f, 0.12f, 0.34f, 15), new(0.40f, 0.85f, 0.62f, 0.22f, 0.16f, 0.80f, 0.42f, 8), new(0.62f, 1.3f, 0.10f, 0.20f, 0.30f, 0.20f, 0.34f, 14),
        new(1f, 0.95f, 0.08f, 0.08f, 0.52f, 0.15f, 0.50f, 9), new(1.12f, 0.85f, -0.10f, 0.12f, 0.58f, 0.10f, 0.55f, 9), new(0.86f, 1.1f, 0.18f, 0.18f, 0.44f, 0.30f, 0.45f, 10), new(0.7f, 1f, -0.14f, 0.10f, 0.32f, 0.10f, 0.50f, 10),
    };

    public static void Pine(CastlePlant p, int form, int level, float high, float wide, Cell cell, Color wood, Color needles)
    {
        var f = pines[form];
        high *= f.high;
        wide *= f.wide;
        float side = p.U(-0.5f, 0.5f);
        Vector3 At(float t, float turned) => V(f.lean * high * Mathf.Pow(t, 1.35f) + f.crook * high * 0.32f * Mathf.Sin(t * 5.6f + side), high * t * (1f - 0.1f * f.lean) - (t <= 0f ? 0.7f : 0f), f.crook * high * 0.3f * Mathf.Sin(t * 4.3f + 2f * side) + turned * t * wide * 0.7f);
        var whole = new Cloud(At(0.72f, 0f) + V(0.1f * wide, 0f, 0f), V(wide * 1.1f, high * 0.42f, wide * 1.05f));
        var clouds = new List<Cloud>();
        for (int n = 0; n < f.trunks; n++)
        {
            float turned = f.trunks == 1 ? 0f : n * 1.5f - 0.75f;
            var line = new Vector3[7];
            for (int k = 0; k < line.Length; k++) line[k] = At(k / 6.3f, turned);
            float thick = Mathf.Clamp(0.030f * high + 0.05f, 0.16f, 0.36f) * (f.trunks > 1 ? 0.8f : 1f);
            if (level < 4) p.Trunk(line, thick, thick * 0.22f, CastlePlants.By(level, 11, 6, 3, 2, 1), CastlePlants.By(level, 8, 5, 3, 3, 3), true, wood, level < 2 ? 0.5f : 0f);
            Clouds(p, f, level, line, wide, thick, wood, f.clouds / f.trunks, n, clouds);
        }
        if (level == 4)
        {
            p.Puffs(cell, new List<Cloud> { new(whole.at, V(wide * 0.9f, high * 0.2f, wide * 0.9f)) }, 4, wide * 1.25f, 0.1f, whole, needles, 0f, 0.3f);
            return;
        }
        p.Puffs(cell, clouds, CastlePlants.By(level, 34, 11, 3, 1, 1), CastlePlants.By(level, 78, 132, 230, 360, 400) * 0.01f * Mathf.Lerp(0.8f, 1f, f.high), -0.18f, whole, needles, 0.25f, level < 2 ? 0.42f : 0.25f);
    }

    static void Clouds(CastlePlant p, Shape f, int level, Vector3[] line, float wide, float thick, Color wood, int many, int trunk, List<Cloud> clouds)
    {
        for (int k = 0; k < many; k++)
        {
            float t = many > 1 ? k / (many - 1f) : 1f, on = Mathf.Lerp(f.bare, 0.98f, Mathf.Pow(t, 0.85f)), a = k * 2.39996f + 0.9f + trunk * 1.3f + p.U(-0.35f, 0.35f);
            var way = Round(a);
            float lee = way.x, reach = wide * Mathf.Lerp(0.86f, 0.12f, Mathf.Pow(t, 1.7f)) * p.U(0.72f, 1.1f) * Mathf.Lerp(1f, 0.62f + 0.6f * lee, f.flagged), r = wide * Mathf.Lerp(0.42f, 0.30f, t) * p.U(0.85f, 1.2f);
            if (k == many - 1) reach = 0f;
            way = (way + V(f.flagged * 0.8f, 0f, 0f)).normalized;
            Vector3 root = On(line, on), end = root + way * reach + V(0f, 0.10f * reach * p.U(-0.6f, 1.2f), 0f);
            clouds.Add(new Cloud(end + V(0f, r * f.flat * 0.35f, 0f), V(r, r * f.flat, r)));
            if (level > 1 || reach < 0.3f) continue;
            var knee = Vector3.Lerp(root, end, 0.5f) + V(0f, -0.05f * reach, 0f) + Round(a + 1.57f) * (reach * p.U(-0.16f, 0.16f));
            p.Trunk(new[] { root, knee, end }, thick * 0.42f, 0.03f, level == 0 ? 4 : 2, level == 0 ? 5 : 3, true, wood * 0.9f, 0f, 0.5f);
            for (int i = 0; i < 4 && level == 0; i++) p.Trunk(new[] { Vector3.Lerp(knee, end, 0.35f + 0.2f * i), end + Round(a + (i - 1.5f) * 0.9f) * (r * 0.72f) + V(0f, r * f.flat * 0.2f, 0f) }, 0.03f, 0.01f, 1, 3, true, wood * 0.8f, 0f, 0.45f);
        }
    }

    public static List<Cloud> Heaped(CastlePlant p, Cloud whole, int many, int form)
    {
        var all = new List<Cloud>();
        float lean = form == 2 ? 0.35f : 0f, two = form == 1 ? 0.42f : 0f;
        for (int k = 0; k < many; k++)
        {
            float up = Mathf.Lerp(-0.78f, 0.84f, (k + 0.5f) / many), out_ = Mathf.Sqrt(1f - up * up) * p.U(0.5f, 0.72f), a = k * 2.39996f + form + p.U(-0.3f, 0.3f), r = p.U(0.34f, 0.5f) * (up > 0.6f ? 0.86f : 1f);
            var d = Round(a) * out_ + V(lean * up + (up > 0.1f ? two * Mathf.Sign(Mathf.Sin(a)) : 0f) * 0.7f, up * 0.8f, 0f);
            all.Add(new Cloud(whole.at + V(d.x * whole.size.x, d.y * whole.size.y, d.z * whole.size.z), V(r * whole.size.x, r * whole.size.x * 0.82f, r * whole.size.x)));
        }
        all.Add(new Cloud(whole.at, whole.size * 0.5f));
        return all;
    }
}
