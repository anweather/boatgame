// What the chair in the Light needs that the town in the cave has not (-the-chair, brief 373), as the kit's skins in the hollow's own looks: the old one's chair, the brass line of the day with its studs in the market's floor, and at its end the last seat: a hollowed white stone polished by backs, up which the line goes on, a low wall to either side. As the chair's page laid them (tools/hollow-page/Maker/Loose.cs, chair/laid.js).
using System;
using System.Collections.Generic;
using UnityEngine;

public static class ChairShapes
{
    public const float LineFrom = -18f, LineTo = 24.9f, LineZ = 22.1f, StudsEvery = 1.65f, SeatHigh = 0.45f;
    public const int Studs = 21;

    static string Look(string name) => HollowLookPaint.Id(HollowLook.All[HollowLook.Of(name)]);

    static KitMesh.Skin Of(List<KitMesh.Skin> all, string name)
    {
        string look = Look(name);
        var known = all.Find(s => s.look == look);
        if (known == null) all.Add(known = new KitMesh.Skin(look));
        return known;
    }

    static void Four(KitMesh.Skin s, Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 toward) => Smooth(s, a, b, c, d, toward, toward, toward, toward);

    static void Smooth(KitMesh.Skin s, Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 na, Vector3 nb, Vector3 nc, Vector3 nd)
    {
        int first = s.vertices.Count;
        s.vertices.AddRange(new[] { a, b, c, d });
        s.normals.AddRange(new[] { na.normalized, nb.normalized, nc.normalized, nd.normalized });
        bool turned = Vector3.Dot(Vector3.Cross(b - a, c - a) + Vector3.Cross(c - a, d - a), na + nb + nc + nd) < 0f;
        s.triangles.AddRange(turned ? new[] { first, first + 2, first + 1, first, first + 3, first + 2 } : new[] { first, first + 1, first + 2, first, first + 2, first + 3 });
    }

    static void Box(KitMesh.Skin s, Vector3 middle, Vector3 x, Vector3 y, Vector3 z)
    {
        foreach (var (n, u, v) in new[] { (x, y, z), (y, z, x), (z, x, y) })
            for (int side = -1; side <= 1; side += 2)
                Four(s, middle + n * side - u - v, middle + n * side + u - v, middle + n * side + u + v, middle + n * side - u + v, n * side);
    }

    static void Beam(KitMesh.Skin s, Vector3 a, Vector3 b, float wide, float high)
    {
        var along = (b - a).normalized;
        var x = Vector3.Cross(Mathf.Abs(along.y) > 0.9f ? Vector3.forward : Vector3.up, along).normalized;
        Box(s, (a + b) * 0.5f, x * (wide * 0.5f), Vector3.Cross(along, x) * (high * 0.5f), (b - a) * 0.5f);
    }

    public static List<KitMesh.Skin> Chair()
    {
        var all = new List<KitMesh.Skin>();
        KitMesh.Skin plank = Of(all, "plank"), pole = Of(all, "pole");
        Box(plank, new Vector3(0f, 0.4f, 0f), Vector3.right * 0.24f, Vector3.up * 0.02f, Vector3.forward * 0.22f);
        foreach (float a in new[] { -0.21f, 0.21f })
        {
            Beam(pole, new Vector3(a, 0f, 0.2f), new Vector3(a, 0.4f, 0.2f), 0.04f, 0.04f);
            Beam(pole, new Vector3(a, 0f, -0.2f), new Vector3(a * 0.95f, 1f, -0.3f), 0.04f, 0.04f);
        }
        for (int i = 0; i < 3; i++) Beam(plank, new Vector3(-0.21f, 0.6f + i * 0.16f, -0.24f - i * 0.024f), new Vector3(0.21f, 0.6f + i * 0.16f, -0.24f - i * 0.024f), 0.02f, 0.09f);
        Box(Of(all, "rust"), new Vector3(0f, 0.435f, 0f), Vector3.right * 0.22f, Vector3.up * 0.015f, Vector3.forward * 0.2f);
        return all;
    }

    static void Stud(KitMesh.Skin s, Vector3 at, float r, Vector3 up, Vector3 right)
    {
        var on = Vector3.Cross(up, right);
        Vector3 Way(float a) => right * Mathf.Cos(a) + on * Mathf.Sin(a);
        for (int i = 0; i < 12; i++)
        {
            Vector3 a = Way(i / 12f * Mathf.PI * 2f), b = Way((i + 1) / 12f * Mathf.PI * 2f), high = at + up * (r * 0.28f);
            Vector3 low = a + up * 0.6f, lowb = b + up * 0.6f, over = a * 0.4f + up, overb = b * 0.4f + up;
            Smooth(s, at + a * r, at + b * r, high + b * (r * 0.8f), high + a * (r * 0.8f), low, lowb, overb, over);
            Smooth(s, high + a * (r * 0.8f), high + b * (r * 0.8f), at + up * (r * 0.36f), at + up * (r * 0.36f), over, overb, up, up);
        }
    }

    public static List<KitMesh.Skin> Line(Func<float, float, float> ground)
    {
        var all = new List<KitMesh.Skin>();
        var brass = Of(all, "brass");
        Vector3 At(float x, float up, float z) => new(x, ground(x, LineZ) + up, LineZ + z);
        for (float x = LineFrom; x < LineTo - 1e-3f; x += 0.5f)
        {
            float to = Mathf.Min(LineTo, x + 0.5f);
            Four(brass, At(x, 0.022f, -0.035f), At(to, 0.022f, -0.035f), At(to, 0.022f, 0.035f), At(x, 0.022f, 0.035f), Vector3.up);
        }
        for (int i = 0; i < Studs; i++)
        {
            float x = HollowChair.NoonX - StudsEvery * 10f + i * StudsEvery;
            if (x >= LineFrom && x < LineTo) Stud(brass, At(x, 0.012f, 0f), i % 5 == 0 ? 0.15f : 0.085f, Vector3.up, Vector3.right);
        }
        return all;
    }

    static float Top(float u) => HollowChair.WallHigh * (1f - 0.16f * u * u);

    static Vector3 Stone(float u, float v, bool back)
    {
        float y = Top(u) * v, x = u * 1.12f * (1f - 0.16f * v), curve = 0.5f * (Mathf.Sqrt(Mathf.Max(0f, 1f - u * u * 0.86f)) - 0.37f) * (1f - 0.35f * v), lean = -0.16f * v * v;
        float a = (y - 0.85f) / 0.45f, b = x / 0.36f, worn = 0.05f * Mathf.Exp(-a * a) * Mathf.Exp(-b * b);
        return back ? new Vector3(x * (1.12f - 0.05f * v), y + 0.02f, lean - 0.66f + 0.18f * v - 0.12f * (1f - u * u)) : new Vector3(x, y, lean - curve + 0.12f - worn);
    }

    static Vector3 Way(float u, float v, bool back)
    {
        const float e = 0.02f;
        var n = Vector3.Cross(Stone(Mathf.Min(1f, u + e), v, back) - Stone(Mathf.Max(-1f, u - e), v, back), Stone(u, Mathf.Min(1f, v + e), back) - Stone(u, Mathf.Max(0f, v - e), back)).normalized;
        return back == n.z > 0f ? -n : n;
    }

    public static List<KitMesh.Skin> LastSeat()
    {
        const int parts = 14, rows = 12, blocks = 4;
        var all = new List<KitMesh.Skin>();
        KitMesh.Skin white = Of(all, "white"), rubble = Of(all, "rubble"), brass = Of(all, "brass");
        for (int i = 0; i < parts; i++)
        {
            float a = (float)i / parts * 2f - 1f, b = (float)(i + 1) / parts * 2f - 1f;
            for (int j = 0; j < rows; j++)
            {
                float c = (float)j / rows, d = (float)(j + 1) / rows;
                foreach (bool back in new[] { false, true }) Smooth(white, Stone(a, c, back), Stone(b, c, back), Stone(b, d, back), Stone(a, d, back), Way(a, c, back), Way(b, c, back), Way(b, d, back), Way(a, d, back));
            }
            Four(white, Stone(a, 1f, false), Stone(b, 1f, false), Stone(b, 1f, true), Stone(a, 1f, true), Vector3.up);
        }
        foreach (float u in new[] { -1f, 1f })
            for (int j = 0; j < rows; j++) Four(white, Stone(u, (float)j / rows, false), Stone(u, (float)j / rows, true), Stone(u, (j + 1f) / rows, true), Stone(u, (j + 1f) / rows, false), new Vector3(u, 0f, 0f));
        for (int side = -1; side <= 1; side += 2)
            for (int i = 0; i < blocks; i++)
            {
                float a = 1.06f + i * 0.5f, b = a + 0.5f;
                float Tall(float x) => 1.12f - 0.16f * (x - 1.06f);
                Vector3 Face(float x, float y, bool front, float more) => new(side * x, y, -0.3f + 0.16f * (x - 1.06f) * (x - 1.06f) + (front ? 0.2f + more : -0.26f - more));
                foreach (bool front in new[] { true, false })
                {
                    var n = front ? Vector3.forward : Vector3.back;
                    Four(rubble, Face(a, 0f, front, 0f), Face(b, 0f, front, 0f), Face(b, Tall(b) - 0.09f, front, 0f), Face(a, Tall(a) - 0.09f, front, 0f), n);
                    Four(white, Face(a, Tall(a) - 0.09f, front, 0.05f), Face(b, Tall(b) - 0.09f, front, 0.05f), Face(b, Tall(b), front, 0.05f), Face(a, Tall(a), front, 0.05f), n);
                }
                Four(white, Face(a, Tall(a), true, 0.05f), Face(b, Tall(b), true, 0.05f), Face(b, Tall(b), false, 0.05f), Face(a, Tall(a), false, 0.05f), Vector3.up);
                if (i == blocks - 1) Four(rubble, Face(b, 0f, true, 0f), Face(b, 0f, false, 0f), Face(b, Tall(b), false, 0f), Face(b, Tall(b), true, 0f), Vector3.right * side);
            }
        for (int j = 0; j < 40; j++)
        {
            Vector3 a = Stone(0f, 0.02f + j * 0.0235f, false), b = Stone(0f, 0.02f + (j + 1) * 0.0235f, false), out_ = Vector3.forward * 0.012f, wide = Vector3.right * 0.022f;
            Four(brass, a - wide + out_, a + wide + out_, b + wide + out_, b - wide + out_, Vector3.forward);
        }
        for (int j = 0; j < 7; j++) Stud(brass, Stone(0f, 0.36f + j * 0.095f, false), j == 6 ? 0.13f : 0.07f, Way(0f, 0.36f + j * 0.095f, false), Vector3.right);
        return all;
    }

    public static (Vector3 at, float turn) SeatStands => (new Vector3(HollowChair.SeatX - Mathf.Sin(HollowChair.SeatFaces) * HollowChair.WallBehind, HollowChair.Floor, HollowChair.SeatZ - Mathf.Cos(HollowChair.SeatFaces) * HollowChair.WallBehind), HollowChair.SeatFaces * Mathf.Rad2Deg);
}
