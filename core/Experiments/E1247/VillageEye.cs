// An eye on the water for the village experiments (#1247, #1153, #1154): a plain z-buffered drawer at the game's own pixel scale (a 60 degree view on a 1080 line screen, times a zoom), which lays the ground, the sea, houses, huts, boats and boxes in flat light with haze, and keeps for every pixel the number of the thing it shows, so what a crew could see of a thing is a count of pixels.
using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class VillageEye
{
    public const float GameFocal = 935.3f, HazeFar = 2500f;
    public readonly VillageSheet sheet;
    public readonly int[] shows;
    public int thing;
    public bool lit = true;
    readonly float[] depth;
    readonly Vector3 eye, forward, right, up;
    readonly float focal;
    static readonly Vector3 Sun = new Vector3(-0.45f, 0.75f, -0.5f).normalized;
    static readonly Color Haze = new(0.74f, 0.8f, 0.86f), Sea = new(0.2f, 0.36f, 0.45f);

    public VillageEye(Vector3 eye, Vector3 at, int width, int height, float zoom)
    {
        this.eye = eye;
        forward = (at - eye).normalized;
        right = Vector3.Cross(Vector3.up, forward).normalized;
        up = Vector3.Cross(forward, right);
        focal = GameFocal * zoom;
        sheet = new VillageSheet(width, height);
        depth = new float[width * height];
        shows = new int[width * height];
        for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++)
            {
                var ray = forward + right * ((x + 0.5f - width * 0.5f) / focal) - up * ((y + 0.5f - height * 0.5f) / focal);
                bool sea = ray.y < -1e-5f;
                float far = sea ? eye.y / -ray.y : float.MaxValue;
                sheet.Set(x, y, sea ? Color.Lerp(Sea, Haze, 1f - Mathf.Exp(-far / HazeFar)) : Color.Lerp(Haze, new Color(0.45f, 0.62f, 0.85f), Mathf.Clamp01(ray.y * 3f)));
                depth[y * width + x] = far;
            }
    }

    Vector3 Project(Vector3 p)
    {
        var d = p - eye;
        float z = Vector3.Dot(d, forward);
        return new Vector3(sheet.width * 0.5f + focal * Vector3.Dot(d, right) / z, sheet.height * 0.5f - focal * Vector3.Dot(d, up) / z, z);
    }

    public Dictionary<int, int> Counted()
    {
        var count = new Dictionary<int, int>();
        foreach (int k in shows) count[k] = count.TryGetValue(k, out int n) ? n + 1 : 1;
        return count;
    }

    public void Triangle(Vector3 a, Vector3 b, Vector3 c, Color colour)
    {
        var n = Vector3.Cross(b - a, c - a);
        if (n.sqrMagnitude < 1e-12f) return;
        n = n.normalized;
        if (Vector3.Dot(n, eye - a) < 0f) n = -n;
        float light = lit ? 0.5f + 0.5f * Mathf.Max(0f, Vector3.Dot(n, Sun)) : 1f;
        var pa = Project(a);
        var pb = Project(b);
        var pc = Project(c);
        if (pa.z < 0.3f || pb.z < 0.3f || pc.z < 0.3f) return;
        int x0 = Mathf.Max(0, Mathf.FloorToInt(Mathf.Min(pa.x, Mathf.Min(pb.x, pc.x))));
        int x1 = Mathf.Min(sheet.width - 1, Mathf.CeilToInt(Mathf.Max(pa.x, Mathf.Max(pb.x, pc.x))));
        int y0 = Mathf.Max(0, Mathf.FloorToInt(Mathf.Min(pa.y, Mathf.Min(pb.y, pc.y))));
        int y1 = Mathf.Min(sheet.height - 1, Mathf.CeilToInt(Mathf.Max(pa.y, Mathf.Max(pb.y, pc.y))));
        if (x0 > x1 || y0 > y1) return;
        float area = (pb.x - pa.x) * (pc.y - pa.y) - (pc.x - pa.x) * (pb.y - pa.y);
        if (Mathf.Abs(area) < 1e-6f) return;
        float haze = 1f - Mathf.Exp(-(pa.z + pb.z + pc.z) / 3f / HazeFar);
        var shaded = Color.Lerp(new Color(colour.r * light, colour.g * light, colour.b * light), Haze, haze);
        for (int y = y0; y <= y1; y++)
            for (int x = x0; x <= x1; x++)
            {
                float px = x + 0.5f, py = y + 0.5f;
                float wa = ((pb.x - px) * (pc.y - py) - (pc.x - px) * (pb.y - py)) / area;
                float wb = ((pc.x - px) * (pa.y - py) - (pa.x - px) * (pc.y - py)) / area;
                float wc = 1f - wa - wb;
                if (wa < -1e-4f || wb < -1e-4f || wc < -1e-4f) continue;
                float z = 1f / (wa / pa.z + wb / pb.z + wc / pc.z);
                int k = y * sheet.width + x;
                if (z >= depth[k]) continue;
                depth[k] = z;
                shows[k] = thing;
                sheet.Set(x, y, shaded);
            }
    }

    public void Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Color colour)
    {
        Triangle(a, b, c, colour);
        Triangle(a, c, d, colour);
    }

    public void Ground(VillageLand land, Func<Vector2, float, Color> look)
    {
        for (int j = 0; j + 1 < land.deep; j++)
            for (int i = 0; i + 1 < land.wide; i++)
            {
                Vector3 a = land.Point(i, j), b = land.Point(i + 1, j), c = land.Point(i + 1, j + 1), d = land.Point(i, j + 1);
                if (Mathf.Max(Mathf.Max(a.y, b.y), Mathf.Max(c.y, d.y)) < 0f) continue;
                Quad(a, b, c, d, look(new Vector2((a.x + c.x) * 0.5f, (a.z + c.z) * 0.5f), (a.y + c.y) * 0.5f));
            }
    }

    static Vector3 V(Vector2 p, float y) => new(p.x, y, p.y);

    public void House(Vector2 at, Vector2 front, float wide, float deep, float foot, float eaves, float ridge, Color walls, Color roof, bool lean = false)
    {
        var side = new Vector2(front.y, -front.x) * (wide * 0.5f);
        var ahead = front * (deep * 0.5f);
        Vector2 fl = at + ahead - side, fr = at + ahead + side, bl = at - ahead - side, br = at - ahead + side;
        Quad(V(fl, foot), V(fr, foot), V(fr, eaves), V(fl, eaves), walls);
        float back = lean ? ridge : eaves;
        Quad(V(bl, foot), V(br, foot), V(br, back), V(bl, back), walls);
        Quad(V(fl, foot), V(bl, foot), V(bl, back), V(fl, eaves), walls);
        Quad(V(fr, foot), V(br, foot), V(br, back), V(fr, eaves), walls);
        var over = front * 0.35f;
        var past = side.normalized * 0.25f;
        if (lean)
        {
            Quad(V(fl + over - past, eaves), V(fr + over + past, eaves), V(br + past, ridge + 0.1f), V(bl - past, ridge + 0.1f), roof);
            return;
        }
        Triangle(V(fl, eaves), V(bl, eaves), V(at - side, ridge), walls);
        Triangle(V(fr, eaves), V(br, eaves), V(at + side, ridge), walls);
        Quad(V(fl + over - past, eaves - 0.15f), V(fr + over + past, eaves - 0.15f), V(at + side + past, ridge + 0.05f), V(at - side - past, ridge + 0.05f), roof);
        Quad(V(bl - over - past, eaves - 0.15f), V(br - over + past, eaves - 0.15f), V(at + side + past, ridge + 0.05f), V(at - side - past, ridge + 0.05f), roof);
    }

    public void Hut(Vector2 at, float radius, float foot, float eaves, float peak, Color walls, Color roof)
    {
        const int Sides = 18;
        for (int k = 0; k < Sides; k++)
        {
            float a = k * 2f * Mathf.PI / Sides, b = (k + 1) * 2f * Mathf.PI / Sides;
            Vector2 p = new(Mathf.Sin(a), Mathf.Cos(a)), q = new(Mathf.Sin(b), Mathf.Cos(b));
            Quad(V(at + p * radius, foot), V(at + q * radius, foot), V(at + q * radius, eaves), V(at + p * radius, eaves), walls);
            Triangle(V(at + p * (radius + 0.5f), eaves), V(at + q * (radius + 0.5f), eaves), V(at, peak), roof);
        }
    }

    public void Upright(Vector2 middle, Vector2 facing, float wide, float bottom, float top, Color colour)
    {
        var side = new Vector2(facing.y, -facing.x) * (wide * 0.5f);
        Quad(V(middle - side, bottom), V(middle + side, bottom), V(middle + side, top), V(middle - side, top), colour);
    }

    public void Box(Vector2 at, Vector2 front, float wide, float deep, float bottom, float top, Color colour)
    {
        var side = new Vector2(front.y, -front.x) * (wide * 0.5f);
        var ahead = front * (deep * 0.5f);
        Vector2 fl = at + ahead - side, fr = at + ahead + side, bl = at - ahead - side, br = at - ahead + side;
        Quad(V(fl, bottom), V(fr, bottom), V(fr, top), V(fl, top), colour);
        Quad(V(bl, bottom), V(br, bottom), V(br, top), V(bl, top), colour);
        Quad(V(fl, bottom), V(bl, bottom), V(bl, top), V(fl, top), colour);
        Quad(V(fr, bottom), V(br, bottom), V(br, top), V(fr, top), colour);
        Quad(V(fl, top), V(fr, top), V(br, top), V(bl, top), colour);
    }

    public void Boat(Vector2 at, Vector2 along, float length, float beam, float ground, float high, bool keelUp, Color colour, Color inside)
    {
        var side = new Vector2(along.y, -along.x);
        const int Parts = 8;
        for (int k = 0; k < Parts; k++)
        {
            float s = -1f + 2f * k / Parts, t = -1f + 2f * (k + 1) / Parts;
            float ws = beam * 0.5f * Mathf.Sqrt(Mathf.Max(0.03f, 1f - s * s)), wt = beam * 0.5f * Mathf.Sqrt(Mathf.Max(0.03f, 1f - t * t));
            Vector2 ps = at + along * (s * length * 0.5f), pt = at + along * (t * length * 0.5f);
            float gunwale = keelUp ? ground + 0.12f : ground + high, keel = keelUp ? ground + high : ground;
            for (int w = -1; w <= 1; w += 2) Quad(V(ps + side * (ws * w), gunwale), V(pt + side * (wt * w), gunwale), V(pt, keel), V(ps, keel), colour);
            if (!keelUp) Quad(V(ps - side * ws, gunwale - 0.12f), V(pt - side * wt, gunwale - 0.12f), V(pt + side * wt, gunwale - 0.12f), V(ps + side * ws, gunwale - 0.12f), inside);
        }
    }

    public void Palm(Vector2 foot, Vector2 crown, float ground, float high, float reach)
    {
        var way = new Vector2(eye.x - foot.x, eye.z - foot.y).normalized;
        var side = new Vector2(way.y, -way.x) * 0.13f;
        var bark = new Color(0.42f, 0.35f, 0.26f);
        Quad(V(foot - side, ground), V(foot + side, ground), V(crown + side, ground + high), V(crown - side, ground + high), bark);
        for (int k = 0; k < 11; k++)
        {
            float a = k * 2f * Mathf.PI / 11f;
            Vector2 d = new(Mathf.Sin(a), Mathf.Cos(a)), w = new(d.y * 0.32f, -d.x * 0.32f);
            var mid = crown + d * (reach * 0.55f);
            Quad(V(crown, ground + high), V(mid - w, ground + high + 0.35f), V(crown + d * reach, ground + high - reach * 0.4f), V(mid + w, ground + high + 0.35f), new Color(0.22f, 0.4f, 0.16f));
        }
    }
}

public sealed class VillageLand
{
    public readonly int wide, deep;
    readonly Vector2 from;
    readonly float step;
    readonly float[] heights;

    public VillageLand(Vector2 from, Vector2 to, float step, Func<float, float, float> height, bool alone = false)
    {
        this.from = from;
        this.step = step;
        wide = Mathf.CeilToInt((to.x - from.x) / step) + 1;
        deep = Mathf.CeilToInt((to.y - from.y) / step) + 1;
        heights = new float[wide * deep];
        void Row(int j)
        {
            for (int i = 0; i < wide; i++) heights[j * wide + i] = height(from.x + i * step, from.y + j * step);
        }
        if (alone) for (int j = 0; j < deep; j++) Row(j);
        else System.Threading.Tasks.Parallel.For(0, deep, Row);
    }

    public Vector3 Point(int i, int j) => new(from.x + i * step, heights[j * wide + i], from.y + j * step);
}
