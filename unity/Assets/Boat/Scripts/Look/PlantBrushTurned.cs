using UnityEngine;

// The strokes the strange islands' things are made of besides a plant's (#202, PlantBrush): anything round turned from its outline (a cap, a bowl, a barnacle, a drum of bone), with a piece left out if asked; a crystal with flat sides and a point; a broken slab; an arc drawn on the ground; and a rib, a tube that may bend past upright without a twist.
public sealed partial class PlantBrush
{
    public void Turned(Vector3 at, Quaternion stand, Vector2[] outline, Color[] colours, int round, float rough = 0f, int leftOut = 0, float patchy = 0.1f, float scallop = 0f)
    {
        int first = shape.verts.Count, last = outline.Length - 1;
        for (int k = 0; k <= last; k++)
        {
            var on = outline[Mathf.Min(k + 1, last)] - outline[Mathf.Max(k - 1, 0)];
            var n2 = new Vector2(on.y, -on.x);
            n2 = n2.sqrMagnitude > 1e-8f ? n2.normalized : Vector2.up;
            for (int i = 0; i <= round; i++)
            {
                float a = 2f * Mathf.PI * i / round, r = outline[k].x * (1f + rough * (Seeded.Short(seed + 911, k * 64 + i % round) - 0.5f)) * (1f + scallop * (i % 2 == 0 ? 1f : -1f));
                var side = new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a));
                Corner(at + stand * (side * r + Vector3.up * outline[k].y), stand * (side * n2.x + Vector3.up * n2.y), colours[Mathf.Min(k, colours.Length - 1)] * (1f + patchy * 2f * (Seeded.Short(seed + 577, k * 64 + i % round) - 0.5f)));
            }
        }
        for (int k = 0; k < last; k++)
            for (int i = leftOut; i < round; i++)
            {
                int a = first + k * (round + 1) + i, b = a + 1, c = a + round + 1, d = c + 1;
                if (outline[k].x > 1e-4f) Tri(a, b, d);
                if (outline[k + 1].x > 1e-4f) Tri(a, d, c);
            }
    }

    public void Rope(Vector3[] line, float[] radius, int sides, Color foot, Color top, float rough = 0f)
    {
        int first = shape.verts.Count, last = line.Length - 1;
        var a = Across((line[1] - line[0]).normalized);
        for (int k = 0; k <= last; k++)
        {
            var way = (line[Mathf.Min(k + 1, last)] - line[Mathf.Max(k - 1, 0)]).normalized;
            a = (a - way * Vector3.Dot(a, way)).normalized;
            var b = Vector3.Cross(a, way);
            for (int s = 0; s < sides; s++)
            {
                float t = s * 2f * Mathf.PI / sides;
                var n = a * Mathf.Cos(t) + b * Mathf.Sin(t);
                Corner(line[k] + n * (radius[k] * (1f + rough * (U() - 0.5f))), n, Color.Lerp(foot, top, k / (float)last) * U(0.9f, 1.1f));
            }
        }
        for (int k = 0; k < last; k++)
            for (int s = 0; s < sides; s++)
            {
                int c = first + k * sides + s, d = first + k * sides + (s + 1) % sides;
                Tri(c, c + sides, d);
                Tri(d, c + sides, d + sides);
            }
    }

    public void Crystal(Vector3 foot, Vector3 way, float length, float radius, int sides, Color low, Color high, float point = 0.28f, float flat = 1f)
    {
        way = way.normalized;
        var a = Across(way);
        var b = Vector3.Cross(a, way) * flat;
        float off = U() * 6.28f;
        var tip = foot + way * length;
        var neck = foot + way * (length * (1f - point));
        for (int s = 0; s < sides; s++)
        {
            float u = off + s * 2f * Mathf.PI / sides, v = off + (s + 1) * 2f * Mathf.PI / sides;
            Vector3 p = (a * Mathf.Cos(u) + b * Mathf.Sin(u)) * radius, q = (a * Mathf.Cos(v) + b * Mathf.Sin(v)) * radius;
            var n = Vector3.Cross(way, q - p).normalized;
            if (Vector3.Dot(n, p + q) < 0f) n = -n;
            float bright = U(0.8f, 1.2f);
            Color foots = low * bright, necks = Color.Lerp(low, high, 0.75f) * bright;
            int i = Corner(foot + p, n, foots), j = Corner(foot + q, n, foots), k = Corner(neck + q * 0.92f, n, necks), l = Corner(neck + p * 0.92f, n, necks);
            Tri(i, j, k);
            Tri(i, k, l);
            var m = (n + way * 0.8f).normalized;
            Tri(Corner(neck + p * 0.92f, m, necks), Corner(neck + q * 0.92f, m, necks), Corner(tip, m, high * U(0.95f, 1.15f)));
        }
    }

    public void Slab(Vector3 at, float wide, float deep, float thick, float turned, Vector3 up, int round, Color side, Color top, float rough = 0.25f)
    {
        var stand = Quaternion.FromToRotation(Vector3.up, up.normalized) * Quaternion.Euler(0f, turned * Mathf.Rad2Deg, 0f);
        var edge = new Vector3[round];
        for (int k = 0; k < round; k++)
        {
            float a = 2f * Mathf.PI * (k + 0.35f * (U() - 0.5f)) / round, r = 1f + rough * (U() - 0.5f);
            edge[k] = new Vector3(Mathf.Sin(a) * wide * r, 0f, Mathf.Cos(a) * deep * r);
        }
        var n = stand * Vector3.up;
        int m = Corner(at + n * thick, n, top);
        for (int k = 0; k < round; k++)
        {
            Vector3 p = edge[k], q = edge[(k + 1) % round];
            Vector3 lowP = at + stand * p, lowQ = at + stand * q, highP = at + stand * (p * 0.96f + Vector3.up * thick), highQ = at + stand * (q * 0.96f + Vector3.up * thick);
            Tri(m, Corner(highP, n, top), Corner(highQ, n, top));
            var o = stand * (p + q).normalized;
            float bright = U(0.85f, 1.1f);
            int a = Corner(lowP, o, side * bright), b = Corner(lowQ, o, side * bright), c = Corner(highQ, o, side * bright), d = Corner(highP, o, side * bright);
            Tri(a, b, c);
            Tri(a, c, d);
        }
    }

    public void Scratch(float radius, float wide, float from, float to, int parts, float high, Color c, Color end)
    {
        int first = shape.verts.Count;
        for (int k = 0; k <= parts; k++)
        {
            float t = k / (float)parts, a = Mathf.Lerp(from, to, t), w = wide * (0.25f + 0.75f * Mathf.Sin(Mathf.PI * Mathf.Clamp(t, 0.08f, 0.92f)));
            var side = new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a));
            var col = Color.Lerp(c, end, Mathf.Abs(t - 0.5f) * 1.4f);
            Corner(side * (radius - w * 0.5f) + Vector3.up * high, Vector3.up, col);
            Corner(side * (radius + w * 0.5f) + Vector3.up * high, Vector3.up, col);
        }
        for (int k = 0; k < parts; k++)
        {
            int a = first + k * 2;
            Tri(a, a + 1, a + 3);
            Tri(a, a + 3, a + 2);
        }
    }

    public Vector3 Bent(Vector3 foot, Vector3 way, float length, float from, float to, float droop, int sides, int parts, Color low, Color high, float rough = 0f)
    {
        var line = new Vector3[parts + 1];
        var radius = new float[parts + 1];
        var on = way.normalized;
        line[0] = foot;
        radius[0] = from;
        for (int k = 1; k <= parts; k++)
        {
            line[k] = line[k - 1] + on * (length / parts);
            radius[k] = Mathf.Lerp(from, to, k / (float)parts);
            on = (on + Vector3.down * (droop / parts)).normalized;
        }
        Tube(line, radius, sides, low, high, rough);
        return line[parts];
    }
}
