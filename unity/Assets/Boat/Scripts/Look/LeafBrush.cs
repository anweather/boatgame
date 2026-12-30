using System;
using UnityEngine;

// The strokes of a plant whose leaves have a drawn edge (#1709, -cut-leaves), over a PlantBrush: a card holding a picture of the island's leaf sheet, bent across its middle and lit by the crown it is part of; a pad, a clump of foliage out of a few cards, some standing and some lying so it has a shape from the side and from below; a bough with a rib, its two halves hanging from it (Ridged); and a trunk or a bough wrapped in the sheet's bark. Every corner has its place on the sheet; a whole plant is one mesh of one look.
public sealed class LeafBrush
{
    public readonly PlantBrush b;
    public readonly LeafSheet sheet;
    public Color tint = Color.white, dye = Color.white;

    public LeafBrush(int seed, LeafSheet sheet)
    {
        b = new PlantBrush(seed);
        this.sheet = sheet;
    }

    public delegate (Vector3 n, float open) Lit(Vector3 at);

    public static Lit Under(Vector3 middle, Vector3 size, float low = 0.25f, float up = 0.45f) => p =>
    {
        var round = new Vector3((p.x - middle.x) / size.x, (p.y - middle.y) / size.y, (p.z - middle.z) / size.z);
        return ((round + Vector3.up * up).normalized, Mathf.Clamp01(low + (1f - low) * Mathf.Clamp01(0.45f + 0.5f * round.y + 0.12f * round.sqrMagnitude)));
    };

    public int Corner(LeafPicture picture, Vector3 at, float u, float v, float loose, float beat, Vector3 n, float open)
    {
        int k = b.Corner(at, n, tint * dye, loose, 0.4f, beat);
        b.shape.cut.Add(IslandLeaves.Corner(sheet, picture, u, v, open, loose));
        return k;
    }

    static readonly float[] whole = { 0f, 0.5f, 1f }, plain = { 0f, 1f };

    public void Card(LeafPicture picture, Vector3 foot, Vector3 way, Vector3 face, float length, float wide, Lit lit, float fold = 0.1f, float loose = 0.5f, bool bent = true, float held = 0.2f)
    {
        way = way.normalized;
        var side = Vector3.Cross(way, face);
        side = side.sqrMagnitude > 1e-6f ? side.normalized : Vector3.Cross(way, Mathf.Abs(way.x) < 0.8f ? Vector3.right : Vector3.forward).normalized;
        var up = Vector3.Cross(side, way);
        float beat = b.U() * 6.28f, turned = b.U() < 0.5f ? -1f : 1f;
        var rows = bent ? whole : plain;
        int last = -1;
        foreach (float v in rows)
        {
            float half = bent ? IslandLeaves.HalfAt(picture, v) : Mathf.Max(IslandLeaves.HalfAt(picture, v), Mathf.Min(0.5f, IslandLeaves.HalfAt(picture, 0.5f)));
            var middle = foot + way * (length * v) + up * (fold * length * (1f - (2f * v - 1f) * (2f * v - 1f)));
            int first = b.shape.verts.Count;
            foreach (float s in new[] { -1f, 1f })
            {
                var at = middle + side * (s * half * wide);
                var (n, open) = lit(at);
                Corner(picture, at, 0.5f + s * half * turned, v, loose * (held + (1f - held) * v), beat, n, open);
            }
            if (last >= 0)
            {
                b.Tri(last, last + 1, first + 1);
                b.Tri(last, first + 1, first);
            }
            last = first;
        }
    }

    public void Ridged(LeafPicture picture, Vector3[] rib, float wide, float hang, Lit lit, float loose)
    {
        float beat = b.U() * 6.28f, turned = b.U() < 0.5f ? -1f : 1f;
        int first = b.shape.verts.Count, rows = rib.Length;
        for (int k = 0; k < rows; k++)
        {
            float v = k / (rows - 1f), half = rows > 2 ? IslandLeaves.HalfAt(picture, v) : Mathf.Lerp(0.48f, 0.3f, v);
            var way = (rib[Mathf.Min(k + 1, rows - 1)] - rib[Mathf.Max(k - 1, 0)]).normalized;
            var side = Vector3.Cross(Vector3.up, way);
            side = side.sqrMagnitude > 1e-4f ? side.normalized : Vector3.right;
            var over = Vector3.Cross(way, side);
            for (int s = -1; s <= 1; s++)
            {
                var at = rib[k] + (side * (s * Mathf.Cos(hang)) - over * (Mathf.Abs(s) * Mathf.Sin(hang))) * (half * wide);
                var (n, open) = lit(at);
                Corner(picture, at, 0.5f + s * half * turned, v, loose * (0.15f + 0.85f * v), beat, (n + side * (s * 0.5f)).normalized, open);
            }
        }
        for (int k = 0; k + 1 < rows; k++)
            for (int s = 0; s < 2; s++)
            {
                int p = first + k * 3 + s;
                b.Tri(p, p + 1, p + 4);
                b.Tri(p, p + 4, p + 3);
            }
    }

    public void Pad(LeafPicture side, LeafPicture under, Vector3 at, Vector3 size, int standing, int lying, bool bent, float turn, float loose = 0.4f, float low = 0.25f, float picked = 0f)
    {
        var lit = Under(at + Vector3.up * (size.y * 0.35f), size, low);
        for (int k = 0; k < standing; k++)
        {
            float a = turn + (k + b.U(-0.16f, 0.16f)) * Mathf.PI / standing;
            var across = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
            var face = Vector3.Cross(across, Vector3.up);
            float wide = Mathf.Lerp(size.x, size.z, Mathf.Abs(Mathf.Sin(a))) * 2f * b.U(0.9f, 1.08f);
            Card(b.U() < picked ? under : side, at - Vector3.up * (size.y * 0.8f) + face * (b.U(-0.12f, 0.12f) * size.x), Vector3.up + across * b.U(-0.12f, 0.12f), face, size.y * 2f * b.U(0.92f, 1.1f), wide, lit, bent ? 0.05f : 0f, loose, bent);
        }
        for (int k = 0; k < lying; k++)
        {
            float a = turn + 0.5f + (k + b.U(-0.2f, 0.2f)) * 2f * Mathf.PI / lying, rise = b.U(0.12f, 0.5f), reach = Mathf.Lerp(size.x, size.z, Mathf.Abs(Mathf.Cos(a))) * b.U(0.96f, 1.12f);
            var way = new Vector3(Mathf.Sin(a), rise, Mathf.Cos(a));
            var face = Vector3.up + new Vector3(b.U(-0.5f, 0.5f), 0f, b.U(-0.5f, 0.5f));
            Card(under, at - way * (reach * 0.12f) - Vector3.up * (size.y * b.U(0f, 0.35f)), way, face, reach * 1.12f, reach * 1.15f, lit, bent ? 0.07f : 0f, loose, bent);
        }
    }

    public void Clump(LeafPicture outer, LeafPicture inner, Vector3 at, Vector3 size, int cards, float length, bool bent, float turn, Lit lit, float loose = 0.55f)
    {
        for (int k = 0; k < cards; k++)
        {
            float a = turn + k * 2.39996f + b.U(-0.3f, 0.3f), up = cards < 4 ? 0.1f : Mathf.Lerp(-0.5f, 0.95f, (k + 0.5f) / cards), round = Mathf.Sqrt(Mathf.Max(0f, 1f - up * up)), deep = k % 4 == 1 ? 0.1f : b.U(0.32f, 0.6f);
            var out_ = new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a));
            var from = at + new Vector3(out_.x * round * size.x * deep, up * size.y * 0.62f, out_.z * round * size.z * deep);
            var way = out_ + Vector3.up * (b.U(0.02f, 1.1f) - (up < 0f ? 0.45f : 0f)) + new Vector3(b.U(-0.35f, 0.35f), 0f, b.U(-0.35f, 0.35f));
            var face = Vector3.up + out_ * 0.45f + new Vector3(b.U(-0.75f, 0.75f), 0f, b.U(-0.75f, 0.75f));
            float l = length * b.U(0.82f, 1.18f), tone = b.U(0.84f, 1.1f);
            tint = new Color(tone * b.U(0.95f, 1.1f), tone, tone * 0.96f, 1f);
            Card(up < -0.15f || b.U() < 0.16f ? inner : outer, from - way.normalized * (l * 0.2f), way, face, l, l, lit, bent ? 0.09f : 0.04f, loose, bent);
        }
        tint = Color.white;
    }

    public static Lit Both(Lit whole, Lit own) => p =>
    {
        var (n, open) = whole(p);
        var (m, near) = own(p);
        return ((n + m).normalized, open * 0.45f + near * 0.55f);
    };

    public static Vector3 On(Vector3[] line, float t)
    {
        float x = Mathf.Clamp01(t) * (line.Length - 1);
        int i = Mathf.Min((int)x, line.Length - 2);
        float f = x - i;
        Vector3 p0 = line[Mathf.Max(i - 1, 0)], p1 = line[i], p2 = line[i + 1], p3 = line[Mathf.Min(i + 2, line.Length - 1)];
        return 0.5f * (2f * p1 + (p2 - p0) * f + (2f * p0 - 5f * p1 + 4f * p2 - p3) * (f * f) + (3f * p1 - p0 - 3f * p2 + p3) * (f * f * f));
    }

    public static float On(float[] sizes, float t)
    {
        float x = Mathf.Clamp01(t) * (sizes.Length - 1);
        int i = Mathf.Min((int)x, sizes.Length - 2);
        return Mathf.Lerp(sizes[i], sizes[i + 1], x - i);
    }

    public void Trunk(LeafPicture bark, Vector3[] line, float[] thick, int rings, int sides, float from = 0f, float to = 0.61f, float open = 0.75f, float ridged = 0f, int ridges = 0, float shade = 0f)
    {
        int first = b.shape.verts.Count;
        var a = Vector3.right;
        for (int k = 0; k <= rings; k++)
        {
            float t = k / (float)rings;
            var at = On(line, t);
            var way = (On(line, Mathf.Min(1f, t + 0.02f)) - On(line, Mathf.Max(0f, t - 0.02f))).normalized;
            a = (a - way * Vector3.Dot(a, way)).normalized;
            var c = Vector3.Cross(a, way);
            float r = On(thick, t), ridge = ridged * (1f - t) * (1f - t);
            for (int s = 0; s <= sides; s++)
            {
                float u = s / (float)sides, g = u * 2f * Mathf.PI, bulge = 1f + (ridges > 0 ? ridge * Mathf.Max(0f, Mathf.Cos(g * ridges)) : 0f);
                var n = (a * Mathf.Cos(g) + c * Mathf.Sin(g)).normalized;
                Corner(bark, at + n * (r * bulge), Mathf.Lerp(from + 0.008f, to - 0.008f, u), rings < 4 ? k % 2 : 0.5f * Mathf.Abs(2f - k % 4), 0f, 0f, (n + Vector3.up * 0.12f).normalized, Mathf.Clamp01(open - shade * t));
            }
        }
        int wide = sides + 1;
        for (int k = 0; k < rings; k++)
            for (int s = 0; s < sides; s++)
            {
                int p = first + k * wide + s;
                b.Tri(p, p + wide, p + 1);
                b.Tri(p + 1, p + wide, p + wide + 1);
            }
    }

    public void Flat(LeafPicture picture, Vector3 middle, Vector3 face, float wide, float open, float loose)
    {
        face = face.normalized;
        float turned = b.U() * 6.28f, beat = b.U() * 6.28f;
        var a = Vector3.Cross(face, new Vector3(Mathf.Sin(turned), 0.01f, Mathf.Cos(turned))).normalized * (wide * 0.5f);
        var c = Vector3.Cross(a, face);
        int k = Corner(picture, middle - a - c, 0f, 0f, loose, beat, face, open), l = Corner(picture, middle + a - c, 1f, 0f, loose, beat, face, open), m = Corner(picture, middle - a + c, 0f, 1f, loose, beat, face, open), r = Corner(picture, middle + a + c, 1f, 1f, loose, beat, face, open);
        b.Tri(k, l, r);
        b.Tri(k, r, m);
    }

    public void Strip(LeafPicture picture, Vector3 foot, Vector3 top, Vector3 side, float from, float to, Vector3 n, float open, float loose)
    {
        float beat = b.U() * 6.28f;
        int k = Corner(picture, foot - side, from, 0f, 0f, beat, n, open), l = Corner(picture, foot + side, to, 0f, 0f, beat, n, open), m = Corner(picture, top - side, from, 1f, loose, beat, n, open), r = Corner(picture, top + side, to, 1f, loose, beat, n, open);
        b.Tri(k, l, r);
        b.Tri(k, r, m);
    }

    public void Bough(LeafPicture bark, Vector3 from, Vector3 to, float thick, float thin, int sides, float sag = 0f, float strip = 0f, float till = 0.61f, float open = 0.55f, int rings = 2)
    {
        var mid = Vector3.Lerp(from, to, 0.5f) + Vector3.up * sag;
        Trunk(bark, new[] { from, mid, to }, new[] { thick, Mathf.Lerp(thick, thin, 0.55f), thin }, sag == 0f ? 1 : rings, sides, strip, till, open);
    }

    public void Fin(LeafPicture bark, Vector3 way, float reach, float high, float thick, float open = 0.6f, float deep = 0.9f)
    {
        var side = new Vector3(way.z, 0f, -way.x);
        foreach (float d in new[] { 1f, -1f })
        {
            var n = (side * d + Vector3.up * 0.3f).normalized;
            Vector3 At(float along, float up, float out_) => way * along + Vector3.up * up + side * (d * out_);
            int Put(float along, float up, float out_, float o) => Corner(bark, At(along, up, out_), Mathf.Lerp(0.03f, 0.58f, Mathf.Clamp01(along / reach)), Mathf.Clamp01(0.06f + 0.86f * up / high), 0f, 0f, n, o);
            int foot = Put(thick * 0.4f, -deep, thick * 0.55f, 0.3f), toe = Put(reach, -deep, 0.05f, 0.35f), top = Put(thick * 0.55f, high, 0.03f, open), low = Put(reach * 0.62f, high * 0.17f, 0.06f, open), mid = Put(reach * 0.34f, high * 0.46f, 0.07f, open);
            foreach (var (p, q, r) in new[] { (foot, toe, low), (foot, low, mid), (foot, mid, top) }) b.Tri(p, q, r);
        }
    }

    public ForestShapes.Shape Done(float stiff) => b.Done(stiff);
}
