// The houses of the city under the sea as pieces to draw (brief 316): each one's skin at three finenesses with its ribs, cords and panes, its cloths apart, and what is laid between the houses in squares of 32 m.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class DeepHomesMade
{
    static readonly (DeepPart part, string name, float step, float hull, float thicker, int round)[] Levels = { (DeepPart.Home, "home", 0.165f, 0.162f, 0f, 8), (DeepPart.HomeMid, "homemid", 0.28f, 0.21f, 0.085f, 6), (DeepPart.HomeFar, "homefar", 0.46f, 0.32f, 0.13f, 4) };

    public static List<DeepMesh> Of(DeepField field, DeepGrowth growth)
    {
        var town = field.town;
        var made = new DeepMesh[town.homes.Count * 4];
        var grown = new DeepSkin[town.homes.Count];
        LowWork.For(0, made.Length, n =>
        {
            var o = town.homes[n / 4];
            if (n % 4 == 3) made[n] = Draped(o, n / 4);
            else if (n % 4 > 0 || !o.away)
            {
                made[n] = Skin(field, o, n / 4, n % 4, out var skin);
                if (n % 4 == (o.away ? 1 : 0)) grown[n / 4] = skin;
            }
        });
        for (int h = 0; h < town.homes.Count; h++)
        {
            var o = town.homes[h];
            if (o.kind is DeepKind.Stall or DeepKind.Bell) continue;
            for (int i = 0; i < grown[h].at.Count; i++) growth.OnHome(o, grown[h].at[i], grown[h].out_[i]);
        }
        var all = made.Where(m => m != null).ToList();
        foreach (var cell in town.rods.GroupBy(r => (Mathf.FloorToInt(r.at[0].x / 32f), Mathf.FloorToInt(r.at[0].z / 32f), r.at[0].y < -20f)))
        {
            var m = new DeepMesh { part = DeepPart.Rods, name = $"rods-{cell.Key}" };
            Rods(m, cell, p => p);
            all.Add(m);
        }
        foreach (var cell in town.cloths.GroupBy(r => (Mathf.FloorToInt(r.a.x / 32f), Mathf.FloorToInt(r.a.z / 32f), r.a.y < -20f)))
        {
            var m = new DeepMesh { part = DeepPart.Cloth, name = $"cloth-{cell.Key}" };
            Cloths(m, cell, p => p, p => p);
            all.Add(m);
        }
        return all;
    }

    static DeepSkin SkinOf(DeepHome o, int level)
    {
        var (_, _, plain, hull, thicker, _) = Levels[level];
        float step = o.hull != null ? hull : plain;
        var size = o.hi - o.lo;
        return DeepSkin.Of(thicker == 0f ? o.Off : p => o.Off(p) - thicker, o.lo, new Vector3Int32(Mathf.CeilToInt(size.x / step), Mathf.CeilToInt(size.y / step), Mathf.CeilToInt(size.z / step)), step);
    }

    static DeepMesh Draped(DeepHome o, int h)
    {
        var cloth = new DeepMesh { part = DeepPart.Cloth, home = h, name = $"cloth-{h:00}" };
        Cloths(cloth, o.cloths, o.World, o.Turned);
        return cloth.at.Count > 0 ? cloth : null;
    }

    static DeepMesh Skin(DeepField field, DeepHome o, int h, int level, out DeepSkin skin)
    {
        var (part, name, _, _, _, round) = Levels[level];
        skin = SkinOf(o, level);
        var m = new DeepMesh { part = part, home = h, alone = o.away, name = $"{name}-{h:00}" };
        for (int i = 0; i < skin.at.Count; i++)
        {
            var stuff = o.Stuff(skin.at[i], out var c);
            m.at.Add(o.World(skin.at[i]));
            m.out_.Add(o.Turned(skin.out_[i]));
            m.colour.Add(c);
            m.stuff.Add(((byte)stuff, 0));
        }
        for (int i = 0; i < skin.faces.Count; i += 3)
        {
            if (field.Rock(m.at[skin.faces[i]]) < -0.5f && field.Rock(m.at[skin.faces[i + 1]]) < -0.5f) continue;
            for (int k = 0; k < 3; k++) m.faces.Add(skin.faces[i + k]);
        }
        m.met = m.faces.Count;
        Rods(m, level < 2 ? o.rods : o.rods.Where(r => r.thick > 0.08f), o.World, round);
        Panes(m, o);
        return m;
    }

    static void Rods(DeepMesh m, IEnumerable<DeepHome.Rod_> rods, Func<Vector3, Vector3> to, int round = 10)
    {
        foreach (var r in rods)
        {
            var s = new DeepShape();
            var line = r.at.Where((_, i) => round > 4 || i % 2 == 0 || i == r.at.Length - 1).Select(to).ToArray();
            s.Tube(line, t => Mathf.Lerp(r.thick, r.tip, t) * (r.stuff == DeepStuff.Bone && r.thick > 0.08f ? (0.9f + 0.22f * Mathf.Abs(t - 0.5f)) * (1f + 0.16f * GorgeNoise.Along(t * 11f + line[0].x * 3f, 32511)) : 1f), r.thick < 0.03f ? 3 : r.thick < 0.08f ? Mathf.Min(round, 6) : r.thick > 0.4f ? round + 2 : round, 1f, 0f, t => r.gives * t);
            int first = m.at.Count;
            for (int i = 0; i < s.at.Count; i++)
            {
                m.at.Add(s.at[i]);
                m.out_.Add(s.out_[i]);
                float n = DeepSums.Mottle(s.at[i], 0.5f, 32510);
                var c = r.colour * (0.84f + 0.18f * n);
                float crust = r.stuff == DeepStuff.Bone && r.thick > 0.08f ? DeepSums.Eased(0.12f, 0.42f, DeepSums.Mottle(s.at[i], 0.9f, 32512) + 0.4f * n) : 0f;
                m.colour.Add(Color.Lerp(c, DeepSums.Mottle(s.at[i], 2.3f, 32513) > 0f ? new Color(0.6f, 0.42f, 0.44f) : new Color(0.5f, 0.5f, 0.3f), crust * 0.8f));
                m.stuff.Add(((byte)r.stuff, DeepMesh.Small(s.tint[i].b)));
            }
            m.faces.AddRange(s.faces.Select(f => f + first));
        }
    }

    static void Panes(DeepMesh m, DeepHome h)
    {
        const int round = 14;
        foreach (var (at, way, wide, lit) in h.panes)
        {
            var side = Vector3.Cross(Vector3.up, way).normalized;
            var up = Vector3.Cross(way, side);
            int first = m.at.Count;
            for (int i = 0; i <= round; i++)
            {
                float a = i * 2f * Mathf.PI / round;
                m.at.Add(h.World(at + (i == round ? Vector3.zero : (side * Mathf.Cos(a) + up * Mathf.Sin(a)) * wide)));
                m.out_.Add(h.Turned(way));
                m.colour.Add(lit ? new Color(0.46f, 0.3f, 0.13f) * (i == round ? 1.12f : 0.86f) : new Color(0.1f, 0.16f, 0.17f));
                m.stuff.Add(((byte)DeepStuff.Glow, 0));
            }
            for (int i = 0; i < round; i++) m.faces.AddRange(new[] { first + round, first + i, first + (i + 1) % round });
        }
    }

    static void Cloths(DeepMesh m, IEnumerable<DeepHome.Cloth> cloths, Func<Vector3, Vector3> to, Func<Vector3, Vector3> turned)
    {
        foreach (var c in cloths)
        {
            Vector3 a = to(c.a), b = to(c.b), fall = turned(c.fall);
            float wide = (b - a).magnitude, long_ = fall.magnitude;
            int nx = Mathf.Clamp(Mathf.CeilToInt(wide / 0.24f), 2, 12), ny = Mathf.Clamp(Mathf.CeilToInt(long_ / 0.24f), 2, 11), first = m.at.Count;
            var n = Vector3.Cross(b - a, fall).normalized;
            bool leaf = c.stuff == DeepStuff.Kelp;
            for (int j = 0; j <= ny; j++)
                for (int i = 0; i <= nx; i++)
                {
                    float u = i / (float)nx, v = j / (float)ny, thin = leaf ? Mathf.Min(1f, 0.5f + 2f * v) * Mathf.Min(1f, 0.12f + (1f - v) * 2.4f) : 1f;
                    var p = Vector3.Lerp(a, b, 0.5f + (u - 0.5f) * thin) + fall * v + n * ((leaf ? 0.16f * Mathf.Sin(v * 6f + a.x * 9f + a.z * 7f) : 0.1f * Mathf.Sin(u * 5f + v * 4f + a.x * 5f) + 0.045f * Mathf.Sin(u * 13f - v * 5f)) * Mathf.Min(1f, v * 1.6f) * (c.stuff == DeepStuff.Net ? Mathf.Sin(Mathf.PI * u) : 1f));
                    m.at.Add(p);
                    m.out_.Add(n);
                    var hue = c.colour * (0.85f + 0.15f * Mathf.Sin(u * 9f + a.z * 3f)) * (leaf ? 1.1f - 0.35f * Mathf.Abs(u - 0.5f) * 2f : 1f);
                    hue.a = Mathf.Clamp01(Mathf.Min(Mathf.Min(u, 1f - u) * wide * (leaf ? 26f : 5f), (1f - v) * long_ * 3f));
                    if (c.stuff == DeepStuff.Net) hue = new Color(u * Mathf.Round(wide * 3.2f) / 3.2f / 6f, v * long_ / 6f, 0f, hue.a);
                    m.colour.Add(hue);
                    m.stuff.Add(((byte)c.stuff, DeepMesh.Small(c.gives * v)));
                }
            for (int j = 0; j < ny; j++)
                for (int i = 0; i < nx; i++)
                {
                    int k = first + j * (nx + 1) + i;
                    m.faces.AddRange(new[] { k, k + 1, k + nx + 1, k + 1, k + nx + 2, k + nx + 1 });
                }
        }
    }
}
