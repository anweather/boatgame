// An eye-height drawing for the graded quarter experiment (#1319): a plain z-buffered rasteriser that lays the worked ground, the water, and boxes with gable roofs from an eye toward a point, so the quarter can be looked at from the landing, the road, a hill lane and a boat without Unity's light; flat shading, a sun and distance haze only.
using System;
using UnityEngine;

public sealed class E1319Eye
{
    public readonly E1319Sheet sheet;
    readonly float[] depth;
    readonly Vector3 eye, forward, right, up;
    readonly float focal;
    static readonly Vector3 Sun = new Vector3(-0.45f, 0.75f, -0.5f).normalized;
    public static readonly Color Haze = new(0.74f, 0.8f, 0.86f);

    public E1319Eye(Vector3 eye, Vector3 at, int width, int height, float fovDegrees)
    {
        this.eye = eye;
        forward = (at - eye).normalized;
        right = Vector3.Cross(Vector3.up, forward).normalized;
        up = Vector3.Cross(forward, right);
        focal = width * 0.5f / Mathf.Tan(fovDegrees * 0.5f * Mathf.Deg2Rad);
        sheet = new E1319Sheet(width, height);
        depth = new float[width * height];
        for (int y = 0; y < height; y++)
        {
            var sky = Color.Lerp(new Color(0.45f, 0.62f, 0.85f), Haze, y / (float)height);
            for (int x = 0; x < width; x++)
            {
                sheet.Set(x, y, sky);
                depth[y * width + x] = float.MaxValue;
            }
        }
    }

    Vector3 Project(Vector3 p)
    {
        var d = p - eye;
        float z = Vector3.Dot(d, forward);
        return new Vector3(sheet.width * 0.5f + focal * Vector3.Dot(d, right) / z, sheet.height * 0.5f - focal * Vector3.Dot(d, up) / z, z);
    }

    public bool Seen(Vector3 p, out Vector2 at)
    {
        var s = Project(p);
        at = new Vector2(s.x, s.y);
        if (s.z < 0.3f || s.x < 0 || s.y < 0 || s.x >= sheet.width || s.y >= sheet.height) return false;
        return s.z <= depth[(int)s.y * sheet.width + (int)s.x] + 0.3f;
    }

    public void Triangle(Vector3 a, Vector3 b, Vector3 c, Color colour, bool lit = true)
    {
        var n = Vector3.Cross(b - a, c - a);
        if (n.sqrMagnitude < 1e-12f) return;
        n = n.normalized;
        if (Vector3.Dot(n, eye - a) < 0f) n = -n;
        float light = lit ? 0.45f + 0.55f * Mathf.Max(0f, Vector3.Dot(n, Sun)) : 1f;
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
        float far = (pa.z + pb.z + pc.z) / 3f;
        float haze = 1f - Mathf.Exp(-far / 700f);
        var shaded = Color.Lerp(new Color(colour.r * light, colour.g * light, colour.b * light), Haze, haze);
        for (int y = y0; y <= y1; y++)
            for (int x = x0; x <= x1; x++)
            {
                float px = x + 0.5f, py = y + 0.5f;
                float wa = ((pb.x - px) * (pc.y - py) - (pc.x - px) * (pb.y - py)) / area;
                float wb = ((pc.x - px) * (pa.y - py) - (pa.x - px) * (pc.y - py)) / area;
                float wc = 1f - wa - wb;
                if (wa < -1e-4f || wb < -1e-4f || wc < -1e-4f) continue;
                float inv = wa / pa.z + wb / pb.z + wc / pc.z;
                float z = 1f / inv;
                int k = y * sheet.width + x;
                if (z >= depth[k]) continue;
                depth[k] = z;
                sheet.Set(x, y, shaded);
            }
    }

    public void Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Color colour)
    {
        Triangle(a, b, c, colour);
        Triangle(a, c, d, colour);
    }

    public void Ground(Func<float, float, float> height, Func<float, float, float> water, Func<float, float, Color> look, float reach)
    {
        Ring(height, water, look, 0f, Mathf.Min(reach, 80f), 0.5f);
        if (reach > 80f) Ring(height, water, look, 80f, reach, 2f);
    }

    void Ring(Func<float, float, float> height, Func<float, float, float> water, Func<float, float, Color> look, float from, float to, float step)
    {
        float x0 = eye.x - to, z0 = eye.z - to;
        int n = Mathf.CeilToInt(2f * to / step);
        for (int j = 0; j < n; j++)
            for (int i = 0; i < n; i++)
            {
                float x = x0 + i * step, z = z0 + j * step;
                float cx = x + step * 0.5f - eye.x, cz = z + step * 0.5f - eye.z;
                float r = Mathf.Max(Mathf.Abs(cx), Mathf.Abs(cz));
                if (r < from || r > to) continue;
                if (Vector3.Dot(new Vector3(cx, 0f, cz), forward) < -step * 2f) continue;
                var a = new Vector3(x, height(x, z), z);
                var b = new Vector3(x + step, height(x + step, z), z);
                var c = new Vector3(x + step, height(x + step, z + step), z + step);
                var d = new Vector3(x, height(x, z + step), z + step);
                var colour = look(x + step * 0.5f, z + step * 0.5f);
                Triangle(a, b, c, colour);
                Triangle(a, c, d, colour);
                float wa = water(x, z), wb = water(x + step, z), wc = water(x + step, z + step), wd = water(x, z + step);
                if (wa > a.y || wb > b.y || wc > c.y || wd > d.y)
                {
                    var blue = new Color(0.22f, 0.36f, 0.45f);
                    Triangle(new Vector3(x, wa, z), new Vector3(x + step, wb, z), new Vector3(x + step, wc, z + step), blue, false);
                    Triangle(new Vector3(x, wa, z), new Vector3(x + step, wc, z + step), new Vector3(x, wd, z + step), blue, false);
                }
            }
    }

    public void House(Vector2 centre, Vector2 front, float wide, float deep, float floor, float eaves, float rise, Color walls, Color roof)
    {
        var side = new Vector2(front.y, -front.x);
        Vector2 fl = centre + front * (deep * 0.5f) - side * (wide * 0.5f), fr = centre + front * (deep * 0.5f) + side * (wide * 0.5f);
        Vector2 bl = centre - front * (deep * 0.5f) - side * (wide * 0.5f), br = centre - front * (deep * 0.5f) + side * (wide * 0.5f);
        float top = floor + eaves, ridge = top + rise, foot = floor - 1.5f;
        Vector3 V(Vector2 p, float y) => new(p.x, y, p.y);
        Quad(V(fl, foot), V(fr, foot), V(fr, top), V(fl, top), walls);
        Quad(V(bl, foot), V(br, foot), V(br, top), V(bl, top), walls);
        Quad(V(fl, foot), V(bl, foot), V(bl, top), V(fl, top), walls);
        Quad(V(fr, foot), V(br, foot), V(br, top), V(fr, top), walls);
        var over = front * 0.35f;
        Vector2 rl = centre - side * (wide * 0.5f + 0.2f), rr = centre + side * (wide * 0.5f + 0.2f);
        Triangle(V(fl, top), V(bl, top), V(centre - side * (wide * 0.5f), ridge), walls);
        Triangle(V(fr, top), V(br, top), V(centre + side * (wide * 0.5f), ridge), walls);
        Quad(V(fl + over - side * 0.2f, top - 0.15f), V(fr + over + side * 0.2f, top - 0.15f), V(rr, ridge), V(rl, ridge), roof);
        Quad(V(bl - over - side * 0.2f, top - 0.15f), V(br - over + side * 0.2f, top - 0.15f), V(rr, ridge), V(rl, ridge), roof);
    }

    public void Box(Vector2 centre, Vector2 front, float wide, float deep, float bottom, float top, Color colour)
    {
        var side = new Vector2(front.y, -front.x);
        Vector2 fl = centre + front * (deep * 0.5f) - side * (wide * 0.5f), fr = centre + front * (deep * 0.5f) + side * (wide * 0.5f);
        Vector2 bl = centre - front * (deep * 0.5f) - side * (wide * 0.5f), br = centre - front * (deep * 0.5f) + side * (wide * 0.5f);
        Vector3 V(Vector2 p, float y) => new(p.x, y, p.y);
        Quad(V(fl, bottom), V(fr, bottom), V(fr, top), V(fl, top), colour);
        Quad(V(bl, bottom), V(br, bottom), V(br, top), V(bl, top), colour);
        Quad(V(fl, bottom), V(bl, bottom), V(bl, top), V(fl, top), colour);
        Quad(V(fr, bottom), V(br, bottom), V(br, top), V(fr, top), colour);
        Quad(V(fl, top), V(fr, top), V(br, top), V(bl, top), colour);
    }
}
