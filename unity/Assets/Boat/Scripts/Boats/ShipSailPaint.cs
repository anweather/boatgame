using System;
using System.Collections.Generic;
using UnityEngine;

// What is painted, patched and pieced on the ship's sails (ShipMade), as a picture for the game's own cloth: each mast's one cloth (SailShape.ShipHang, a course and a topsail in one) laid flat, u from its port edge to its starboard, v from its foot to its head at full sail, with the older bolts among the new, the tan course of the mizzen, the seam between course and topsail, the patches where ShipMadeRig sews them and the greylag crossing the sun on the fore course and the mizzen topsail. Its alpha is how much of the cloth's own look it covers. Share says how the picture lies on the cloth as it is set and swung: the cloth taken up at its foot, and turned about when the yard goes over so nothing painted changes sides.
public static class ShipSailPaint
{
    public const int Texels = 1024;
    public const float OldBolt = 0.5f, TanBolt = 0.85f, Seam = 0.4f, SeamHalf = 0.07f, Sewn = 0.92f, Painted = 0.95f;

    public readonly struct Face
    {
        public readonly string look;
        public readonly float covers, order;
        public readonly Vector2 a, b, c;

        public Face(string look, float covers, float order, Vector2 a, Vector2 b, Vector2 c)
        {
            this.look = look;
            this.covers = covers;
            this.order = order;
            this.a = a;
            this.b = b;
            this.c = c;
        }
    }

    public static float Share(float set, float braced) => (braced < 0f ? -1f : 1f) * Mathf.Clamp(set, 0.02f, 1f);

    public static Vector2 PictureAt(Vector2 cloth, float share) => new(share < 0f ? 1f - cloth.x : cloth.x, 1f - (1f - cloth.y) * Mathf.Abs(share));

    public static Func<float, float, Vector2> Flat(ShipPlan.Mast m)
    {
        var h = SailShape.ShipHang(new SailShape.Hang(), m, 1f, m.diameter * 0.225f);
        float foot = h.y[0], head = h.y[SailShape.Up];
        return (x, y) =>
        {
            float v = Mathf.InverseLerp(foot, head, y), row = v * SailShape.Up;
            int j = Mathf.Min(SailShape.Up - 1, (int)row);
            return new Vector2(0.5f + x / Mathf.Lerp(h.wide[j], h.wide[j + 1], row - j), v);
        };
    }

    public static List<Face> Faces(ShipDress d, ShipPlan.Mast m)
    {
        var all = new List<Face>();
        var on = Flat(m);
        void Quad(string look, float covers, float order, float x0, float y0, float x1, float y1, float x2, float y2, float x3, float y3)
        {
            Vector2 a = on(x0, y0), b = on(x1, y1), c = on(x2, y2), e = on(x3, y3);
            all.Add(new Face(look, covers, order, a, b, c));
            all.Add(new Face(look, covers, order, a, c, e));
        }
        var cloths = ShipMadeRig.Cloths(m);
        for (int s = 0; s < cloths.Length; s++)
        {
            var c = cloths[s];
            for (int p = 0; p < c.Panels; p++)
            {
                string look = ShipMadeRig.Tone(d, m, s, p);
                if (look == CityLooks.ShipCanvas) continue;
                float covers = look == CityLooks.TanSail ? TanBolt : OldBolt;
                const int rows = 6;
                for (int j = 0; j < rows; j++)
                {
                    float t0 = j / (float)rows, t1 = (j + 1f) / rows, y0 = Mathf.Lerp(c.top, c.foot, t0), y1 = Mathf.Lerp(c.top, c.foot, t1);
                    float X(int panel, float t) => (2f * panel / c.Panels - 1f) * Mathf.Lerp(c.headHalf, c.footHalf, t);
                    Quad(look, covers, -2f, X(p, t0), y0, X(p + 1, t0), y0, X(p + 1, t1), y1, X(p, t1), y1);
                }
            }
        }
        float half = cloths[0].headHalf * 1.05f, at = m.yards[0].high;
        Quad(CityLooks.OldRope, Seam, -1f, -half, at - SeamHalf, half, at - SeamHalf, half, at + SeamHalf, -half, at + SeamHalf);
        for (int s = 0; s < cloths.Length; s++)
        {
            var c = cloths[s];
            var flat = new ShipWright("a sail laid flat");
            Vector3 Laid(float x, float down) => new(x, -down, 0f);
            if (d.Worn) ShipMadeRig.Patches(flat, m, s, c, Laid);
            Sew(all, flat.r, on, c.top, Sewn);
            var (cloth, middle, round) = ShipMadeRig.MarkAt(m.index);
            if (cloth != s) continue;
            var mark = new ShipWright("the crew's mark laid flat");
            ShipMadeRig.Mark(mark, Laid, middle, round);
            Sew(all, mark.r, on, c.top, Painted);
        }
        var order = new List<(Face face, int i)>();
        for (int i = 0; i < all.Count; i++) order.Add((all[i], i));
        order.Sort((p, q) => p.face.order != q.face.order ? p.face.order.CompareTo(q.face.order) : p.i.CompareTo(q.i));
        return order.ConvertAll(o => o.face);
    }

    static void Sew(List<Face> all, KitRecipe r, Func<float, float, Vector2> on, float top, float covers)
    {
        foreach (var g in r.grown)
            for (int t = 0; t < g.triangles.Count; t += 3)
            {
                Vector3 a = g.vertices[g.triangles[t]], b = g.vertices[g.triangles[t + 1]], c = g.vertices[g.triangles[t + 2]];
                float lift = (a.z + b.z + c.z) / 3f;
                if (lift <= 0f) continue;
                all.Add(new Face(g.look, covers, lift, on(a.x, top + a.y), on(b.x, top + b.y), on(c.x, top + c.y)));
            }
    }

    public static Color32[] Picture(ShipDress d, ShipPlan.Mast m, int wide = Texels, int high = Texels)
    {
        var picture = new Color32[wide * high];
        Color32 bare = KitMesh.ColourOf(CityLooks.ShipCanvas);
        bare.a = 0;
        Array.Fill(picture, bare);
        foreach (var f in Faces(d, m)) Fill(picture, wide, high, f);
        return picture;
    }

    static void Fill(Color32[] picture, int wide, int high, Face f)
    {
        var size = new Vector2(wide, high);
        Vector2 a = Vector2.Scale(f.a, size), b = Vector2.Scale(f.b, size), c = Vector2.Scale(f.c, size);
        float area = Cross(b - a, c - a);
        if (Mathf.Abs(area) < 1e-6f) return;
        Color32 paint = KitMesh.ColourOf(f.look);
        paint.a = (byte)Mathf.RoundToInt(255f * f.covers);
        int x0 = Mathf.Max(0, Mathf.FloorToInt(Mathf.Min(a.x, Mathf.Min(b.x, c.x)) - 0.5f)), x1 = Mathf.Min(wide - 1, Mathf.CeilToInt(Mathf.Max(a.x, Mathf.Max(b.x, c.x))));
        int y0 = Mathf.Max(0, Mathf.FloorToInt(Mathf.Min(a.y, Mathf.Min(b.y, c.y)) - 0.5f)), y1 = Mathf.Min(high - 1, Mathf.CeilToInt(Mathf.Max(a.y, Mathf.Max(b.y, c.y))));
        for (int y = y0; y <= y1; y++)
            for (int x = x0; x <= x1; x++)
            {
                var p = new Vector2(x + 0.5f, y + 0.5f);
                float u = Cross(b - a, p - a) / area, v = Cross(c - b, p - b) / area, w = Cross(a - c, p - c) / area;
                if (u >= 0f && v >= 0f && w >= 0f) picture[y * wide + x] = paint;
            }
    }

    static float Cross(Vector2 a, Vector2 b) => a.x * b.y - a.y * b.x;
}
