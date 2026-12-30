using System.Collections.Generic;
using UnityEngine;
using static CastleShape;

// The animals of the castle island as they stand on its page (#1823): deer at the wood's edge and by the shrine, whose messengers they are, in the game's own deer (AshoreShapes), grazing and with the head up; herons in the shallows of the rice, at the streams' mouths, and before there was rice only there, standing, stooping and beating their wings. An animal that moves is a few whole bodies with the same corners (`Frames`), and the page mixes them as CastleWild says. A koi for CastleKoi to swim.
public static class CastleAnimals
{
    public static CastleShape Deer(CastleIsleRaised land, float[] ground, bool people)
    {
        var s = new CastleShape();
        var spots = people
            ? new[] { (-214f, 50f, 0.4f, 1f), (-211f, 72f, 2.2f, 0f), (-190f, 74f, 4.1f, 0.3f), (-146f, 22f, 1.2f, 1f), (-141f, 25f, 2f, 0f), (-6f, 58f, 3.4f, 1f), (2f, 54f, 0.2f, 0.4f) }
            : new[] { (-122f, -196f, 0.5f, 1f), (-117f, -192f, 1.8f, 0f), (-60f, -190f, 4.4f, 1f), (-52f, -186f, 5.2f, 0.2f), (-214f, 50f, 0.4f, 1f), (-146f, 22f, 1.2f, 0.6f), (-6f, 58f, 3.4f, 0f) };
        foreach (var (x, z, facing, bow) in spots)
        {
            var body = new AshoreBody();
            var p = new Vector2(x, z);
            AshoreShapes.Put(body, new AshorePose { kind = AshoreKind.Deer, at = new Vector3(x, CastleIsleRaised.Read(ground, p) - 0.02f, z), up = Vector3.up, facing = facing, size = bow > 0.5f ? 1f : 1.08f, tint = 0.3f + 0.4f * bow, bow = bow, look = 0.3f - 0.5f * bow }, new Vector3(x, 0f, z));
            int first = s.at.Count;
            for (int k = 0; k < body.corners; k++) s.Corner(body.verts[k], body.normals[k], Vector2.zero, CastleIsleStuff.Earth, body.colours[k].gamma);
            for (int k = 0; k + 2 < body.indices; k += 3) s.Tri(first + body.tris[k], first + body.tris[k + 1], first + body.tris[k + 2]);
        }
        return s;
    }

    public static readonly (float x, float z, float facing)[] DeerAt = { (-214f, 50f, 0.4f), (-211f, 72f, 2.2f), (-190f, 74f, 4.1f), (-146f, 22f, 1.2f), (-141f, 25f, 2f), (-6f, 58f, 3.4f), (2f, 54f, 0.2f) };

    public static CastleShape[] DeerFrames()
    {
        var all = new List<CastleShape>();
        foreach (float bow in new[] { 1f, 0.85f, -0.4f })
        {
            var body = new AshoreBody();
            AshoreShapes.Put(body, new AshorePose { kind = AshoreKind.Deer, at = Vector3.zero, up = Vector3.up, facing = 0f, size = 1.05f, tint = 0.5f, bow = bow, look = bow > 0.5f ? 0f : 0.25f }, Vector3.zero);
            var s = new CastleShape();
            for (int k = 0; k < body.corners; k++) s.Corner(body.verts[k], body.normals[k], Vector2.zero, CastleIsleStuff.Earth, body.colours[k].gamma);
            for (int k = 0; k + 2 < body.indices; k += 3) s.tris.AddRange(new[] { body.tris[k], body.tris[k + 1], body.tris[k + 2] });
            all.Add(s);
        }
        return all.ToArray();
    }

    public static CastleShape[] HeronFrames()
    {
        var all = new CastleShape[4];
        for (int k = 0; k < 4; k++) Heron(all[k] = new CastleShape(), Vector3.zero, -90f, k == 1 ? 1f : 0f, k < 2 ? 0f : 1f, k == 2 ? 1f : -0.7f);
        return all;
    }

    static void Heron(CastleShape s, Vector3 foot, float degrees, float bowed, float flies = 0f, float wing = 0f)
    {
        s.Frame(foot, degrees);
        Color grey = new(0.60f, 0.64f, 0.68f), pale = new(0.90f, 0.90f, 0.88f), dark = new(0.16f, 0.18f, 0.22f), leg = new(0.42f, 0.38f, 0.26f);
        Vector3 F(float x, float y, float z, float fx, float fy, float fz) => Vector3.Lerp(V(x, y, z), V(fx, fy, fz), flies);
        foreach (float z in new[] { -0.045f, 0.045f }) s.Tube(new[] { F(0.02f, -0.05f, z, -0.98f, 0.56f, z), F(0.045f, 0.26f, z, -0.62f, 0.55f, z), F(0f, 0.52f, z, -0.24f, 0.57f, z) }, new[] { 0.011f, 0.014f, 0.02f }, 4, CastleIsleStuff.Earth, leg);
        s.Tube(new[] { V(-0.42f, 0.5f + 0.08f * flies, 0f), V(-0.26f, 0.55f + 0.05f * flies, 0f), V(-0.02f, 0.62f, 0f), F(0.17f, 0.7f, 0f, 0.17f, 0.64f, 0f), F(0.24f, 0.76f, 0f, 0.27f, 0.66f, 0f) }, new[] { 0.02f, 0.085f, 0.125f, 0.09f, 0.045f }, 8, CastleIsleStuff.Earth, grey, true);
        foreach (float z in new[] { -1f, 1f })
        {
            Vector3 root = F(0.10f, 0.68f, 0.08f * z, 0.12f, 0.68f, 0.09f * z), mid = F(-0.12f, 0.64f, 0.13f * z, 0.06f, 0.68f + 0.30f * wing, 0.48f * z), tip = F(-0.44f, 0.50f, 0.05f * z, -0.16f, 0.68f + 0.42f * wing - 0.10f * (1f - wing), 0.98f * z);
            Vector3 low = F(-0.10f, 0.54f, 0.12f * z, -0.22f, 0.64f, 0.10f * z), end = F(-0.30f, 0.50f, 0.10f * z, -0.26f, 0.66f + 0.26f * wing, 0.46f * z), look = V(0f, 1f, 0.2f * z);
            foreach (float up in new[] { 1f, -1f })
            {
                var lift = Vector3.up * (0.004f * up);
                s.Quad(root + lift, mid + lift, end + lift, low + lift, CastleIsleStuff.Earth, up > 0f ? grey : grey * 0.85f, look * up);
                s.Quad(mid + lift, tip + lift, tip + V(-0.10f, 0f, -0.04f * z) + lift, end + lift, CastleIsleStuff.Earth, dark, look * up);
            }
        }
        Vector3 head = F(0.33f + 0.3f * bowed, 1.18f - 0.45f * bowed, 0f, 0.44f, 0.76f, 0f), way = Vector3.Lerp(V(1f, -0.12f - 0.7f * bowed, 0f), V(1f, -0.05f, 0f), flies).normalized;
        s.Tube(new[] { F(0.22f, 0.74f, 0f, 0.24f, 0.65f, 0f), F(0.33f, 0.88f - 0.1f * bowed, 0f, 0.37f, 0.60f, 0f), F(0.22f + 0.22f * bowed, 1.02f - 0.28f * bowed, 0f, 0.32f, 0.71f, 0f), head }, new[] { 0.05f, 0.036f, 0.03f, 0.036f }, 6, CastleIsleStuff.Earth, pale);
        s.Tube(new[] { head - way * 0.05f, head + way * 0.05f, head + way * 0.1f }, new[] { 0.028f, 0.038f, 0.02f }, 6, CastleIsleStuff.Earth, pale, true);
        s.Tube(new[] { head + way * 0.09f, head + way * 0.27f }, new[] { 0.016f, 0.002f }, 5, CastleIsleStuff.Earth, new Color(0.72f, 0.55f, 0.20f));
        s.Tube(new[] { head + V(0.02f, 0.03f, 0f), head - way * 0.17f + V(0f, 0.01f, 0f) }, new[] { 0.014f, 0.002f }, 4, CastleIsleStuff.Earth, dark);
    }

    public static List<Vector3> HeronsAt(CastleIsleRaised land)
    {
        var all = new List<Vector3> { new(-116f, Mathf.Max(-0.12f, land.Height(new Vector2(-116f, -240f))), -240f), new(-126f, Mathf.Max(-0.15f, land.Height(new Vector2(-126f, -243f))), -243f) };
        var water = land.fields.water;
        for (int k = 0; k < water.at.Count && all.Count < 9; k += 37)
        {
            var p = water.at[k];
            if (Seeded.Unit(CastleIsleRock.Seed, k, 261) < 0.02f && all.TrueForAll(q => (q - p).magnitude > 16f)) all.Add(p - V(0f, 0.12f, 0f));
        }
        return all;
    }

    public static CastleShape Herons(CastleIsleRaised land, bool people)
    {
        var s = new CastleShape();
        Heron(s, new Vector3(-116f, Mathf.Max(-0.12f, CastleIsleRaised.Read(people ? land.high : land.before, new Vector2(-116f, -240f))), -240f), 200f, 0.2f);
        Heron(s, new Vector3(-126f, Mathf.Max(-0.15f, CastleIsleRaised.Read(people ? land.high : land.before, new Vector2(-126f, -243f))), -243f), 330f, 0.9f);
        if (!people) return s;
        int many = 0;
        var water = land.fields.water;
        for (int k = 0; k < water.at.Count && many < 6; k += 37)
        {
            var p = water.at[k];
            if (Seeded.Unit(CastleIsleRock.Seed, k, 261) > 0.012f) continue;
            many++;
            Heron(s, p - V(0f, 0.1f, 0f), Seeded.Unit(CastleIsleRock.Seed, k, 262) * 360f, Seeded.Unit(CastleIsleRock.Seed, k, 263));
        }
        return s;
    }

    public static CastleShape[] KoiFrames(int which)
    {
        var koi = Koi(which);
        var all = new CastleShape[3];
        for (int f = 0; f < 3; f++)
        {
            var s = all[f] = new CastleShape();
            for (int k = 0; k < koi.at.Count; k++)
            {
                var p = koi.at[k];
                float back = Mathf.Clamp01((0.27f - p.x) / 0.69f);
                s.Corner(new Vector3(p.z + (f - 1) * 0.075f * back * back, p.y, p.x), new Vector3(koi.up[k].z, koi.up[k].y, koi.up[k].x), Vector2.zero, CastleIsleStuff.Earth, koi.tint[k]);
            }
            for (int k = 0; k < koi.tris.Count; k += 3) s.tris.AddRange(new[] { koi.tris[k], koi.tris[k + 2], koi.tris[k + 1] });
        }
        return all;
    }

    public static CastlePlant Koi(int which)
    {
        var p = new CastlePlant(9300 + which);
        Color white = new(0.95f, 0.90f, 0.84f), red = new(1f, 0.30f, 0.08f), gold = new(1f, 0.66f, 0.18f), black = new(0.12f, 0.12f, 0.13f);
        const int Rings = 9, Sides = 6;
        for (int k = 0; k <= Rings; k++)
        {
            float t = k / (float)Rings, x = 0.27f - 0.56f * t, wide = 0.062f * Mathf.Pow(Mathf.Sin(Mathf.PI * Mathf.Pow(Mathf.Clamp(t, 0.02f, 0.98f), 0.62f)), 0.8f) + 0.006f;
            bool spot = which == 0 ? k is 1 or 2 or 5 or 6 : which == 2 && k is 3 or 4 or 7;
            var back = which == 1 ? gold : spot ? red : white;
            if (which == 2 && k is 5 or 6) back = black;
            for (int i = 0; i <= Sides; i++)
            {
                float a = i * 2f * Mathf.PI / Sides;
                p.Plain(V(x, Mathf.Sin(a) * wide * 1.05f, Mathf.Cos(a) * wide), V(0f, Mathf.Sin(a), Mathf.Cos(a)), Mathf.Sin(a) > -0.2f ? back : white, t * t * 0.9f);
            }
        }
        for (int k = 0; k < Rings; k++)
            for (int i = 0; i < Sides; i++) p.Join(k * (Sides + 1) + i, (k + 1) * (Sides + 1) + i, k * (Sides + 1) + i + 1, (k + 1) * (Sides + 1) + i + 1);
        int f = p.at.Count;
        var fin = which == 1 ? gold : white;
        p.Plain(V(-0.27f, 0f, 0f), Vector3.up, fin, 0.8f);
        p.Plain(V(-0.42f, 0.02f, 0.075f), Vector3.up, fin, 1f);
        p.Plain(V(-0.36f, 0.01f, 0f), Vector3.up, fin, 1f);
        p.Plain(V(-0.42f, 0.02f, -0.075f), Vector3.up, fin, 1f);
        p.Join(f, f + 1, f + 2, f + 2);
        p.Join(f, f + 2, f + 3, f + 3);
        foreach (int e in new[] { -1, 1 })
        {
            int g = p.at.Count;
            p.Plain(V(0.13f, 0f, e * 0.05f), Vector3.up, fin, 0f);
            p.Plain(V(0.03f, 0f, e * 0.14f), Vector3.up, fin, 0.5f);
            p.Plain(V(0.06f, 0f, e * 0.055f), Vector3.up, fin, 0f);
            p.Join(g, g + 1, g + 2, g + 2);
        }
        return p;
    }
}
