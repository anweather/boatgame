using System.Collections.Generic;
using UnityEngine;

// The chart drawn (H10, H12), in ink on a wide (4 by 3) bark cloth: the bare cloth where nothing is known, the sea sailed over as a pale wash with wave marks fading into a soft fog at its edge, each island side by side as it was charted (glimpsed sides faint and rough, sides seen from aloft firmer, landed and walked sides exact with hatching for heights, contours, reef stipple and a shore line), small islands drawn larger than true with their own outline, never under the least size unless a neighbour's water forbids it, never overlapping, each boat's way in red, told apart by the boat (#1665): the raft's in dots, a canoe's in short strokes, the ship's in long ones, a second of a kind's in twos (a third's in threes), her own small picture beside the end of it, clear of the islands, a person's who is aboard none in footprints, and an arrowhead at the end of the one line that is the chart holder's the way they go (B369, for the navigator), huts for the settlements visited, the names learned, a wind rose with the pole star at north, and a knotted cord along the sheet's southern edge, a knot each day's sail of the crew's slowest boat, tied again at each redraw. Rows run from the top (north) down; Unity's texture rows run up.
public sealed class ChartPicture
{
    public int width, height;
    public byte[] rgb;
    public float metresAPixel, spanWidth, centreX, centreY;
    public int cordKnots;
    public float cordMetres, knotMetres, cordPixels, leastIslandPixels;
}

public static class ChartDrawing
{
    struct Box
    {
        public int x, y, w, h;

        public Box(int x, int y, int w, int h)
        {
            this.x = x;
            this.y = y;
            this.w = w;
            this.h = h;
        }

        public int xMin => x;
        public int yMin => y;
        public int xMax => x + w;
        public int yMax => y + h;

        public bool Overlaps(Box o) => x < o.x + o.w && o.x < x + w && y < o.y + o.h && o.y < y + h;
    }

    static readonly Dictionary<char, string> Letters = new()
    {
        ['A'] = "062046 1333",
        ['E'] = "40000646 0333",
        ['I'] = "2026 0040 0646",
        ['O'] = "103041453616050110",
        ['U'] = "000516364540",
        ['K'] = "0006 400346",
        ['M'] = "0600234046",
        ['N'] = "06004640",
        ['P'] = "06003041423303",
        ['R'] = "06003041423303 2346",
        ['T'] = "0040 2026",
        ['V'] = "002640",
        ['H'] = "0006 4046 0343",
        ['L'] = "000646",
        ['F'] = "400006 0333",
        ['G'] = "41301001051636454323",
        ['W'] = "0016233640",
        ['S'] = "4030100102334445363606",
        ['B'] = "0006 003041423303 3344453606",
        ['C'] = "4130100105163645",
        ['D'] = "0006 003041453606",
        ['J'] = "4045361605",
        ['Q'] = "103041453616050110 3346",
        ['X'] = "0046 4006",
        ['Y'] = "0023 4023 2326",
        ['Z'] = "00400646",
    };

    sealed class Canvas
    {
        public int w, h;
        public float[] c;
        public ChartLook look;

        public void Blend(int x, int y, float r, float g, float b, float a)
        {
            if (x < 0 || y < 0 || x >= w || y >= h || a <= 0f) return;
            a = Mathf.Min(a, 1f);
            int k = (y * w + x) * 3;
            c[k] += (r - c[k]) * a;
            c[k + 1] += (g - c[k + 1]) * a;
            c[k + 2] += (b - c[k + 2]) * a;
        }

        public void Ink(int x, int y, float a) => Blend(x, y, look.inkR, look.inkG, look.inkB, a);

        public void Dot(float x, float y, float radius, float a, bool red = false)
        {
            int r = Mathf.CeilToInt(radius);
            for (int dy = -r; dy <= r; dy++)
                for (int dx = -r; dx <= r; dx++)
                {
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    if (d > radius + 0.5f) continue;
                    float edge = Mathf.Clamp01(radius + 0.5f - d);
                    int px = Mathf.RoundToInt(x) + dx, py = Mathf.RoundToInt(y) + dy;
                    if (red) Blend(px, py, look.redR, look.redG, look.redB, a * edge);
                    else Ink(px, py, a * edge);
                }
        }

        public void Line(float x0, float y0, float x1, float y1, float thick, float a, bool red = false)
        {
            float len = Mathf.Sqrt((x1 - x0) * (x1 - x0) + (y1 - y0) * (y1 - y0));
            int n = Mathf.Max(1, Mathf.CeilToInt(len * 2f));
            for (int k = 0; k <= n; k++)
            {
                float t = k / (float)n;
                Dot(x0 + (x1 - x0) * t, y0 + (y1 - y0) * t, thick * 0.5f, a * 0.5f, red);
            }
        }

        public void Triangle(Vector2 a, Vector2 b, Vector2 c2, float alpha, bool red = false)
        {
            int x0 = Mathf.FloorToInt(Mathf.Min(a.x, Mathf.Min(b.x, c2.x))), x1 = Mathf.CeilToInt(Mathf.Max(a.x, Mathf.Max(b.x, c2.x)));
            int y0 = Mathf.FloorToInt(Mathf.Min(a.y, Mathf.Min(b.y, c2.y))), y1 = Mathf.CeilToInt(Mathf.Max(a.y, Mathf.Max(b.y, c2.y)));
            float area = (b.x - a.x) * (c2.y - a.y) - (b.y - a.y) * (c2.x - a.x);
            if (Mathf.Abs(area) < 1e-4f) return;
            for (int y = y0; y <= y1; y++)
                for (int x = x0; x <= x1; x++)
                {
                    var p = new Vector2(x, y);
                    float u = ((b.x - p.x) * (c2.y - p.y) - (b.y - p.y) * (c2.x - p.x)) / area;
                    float v = ((c2.x - p.x) * (a.y - p.y) - (c2.y - p.y) * (a.x - p.x)) / area;
                    if (u < 0f || v < 0f || u + v > 1f) continue;
                    if (red) Blend(x, y, look.redR, look.redG, look.redB, alpha);
                    else Ink(x, y, alpha);
                }
        }
    }

    public static ChartPicture Draw(Chart chart, string arrowOf = null, bool afoot = false)
    {
        var s = chart.settings;
        var look = s.look;
        chart.span.yardstick = chart.Yardstick;
        chart.span.Drawn(s, out float spanW, out float cx, out float cy);
        int w = look.width, h = Mathf.RoundToInt(w / s.aspect);
        float mpp = spanW / w;
        float x0 = cx - spanW * 0.5f, y1 = cy + h * mpp * 0.5f;
        var cv = new Canvas { w = w, h = h, c = new float[w * h * 3], look = look };
        float WX(float px) => x0 + (px + 0.5f) * mpp;
        float WY(float py) => y1 - (py + 0.5f) * mpp;
        float PX(float x) => (chart.span.joined ? World.Near(x, cx) - x0 : x - x0) / mpp - 0.5f;
        float PY(float y) => (y1 - y) / mpp - 0.5f;

        Cloth(cv);
        var known = SeaKnown(chart, cv, mpp, WX, WY);
        Sea(cv, known);
        var drawnBoxes = new List<Box>();
        var grown = Growth(chart, mpp, w);
        Islands(chart, cv, mpp, PX, PY, drawnBoxes, grown);
        Edges(chart, cv, PY);
        Tracks(chart, cv, mpp, PX, PY, drawnBoxes, arrowOf != null ? chart.TrackOf(arrowOf, afoot) : null);
        Places(chart, cv, PX, PY, drawnBoxes);
        Seen(chart, cv, PX, PY);
        Names(chart, cv, mpp, PX, PY, grown);
        Border(cv);
        Rose(cv);
        var picture = new ChartPicture { width = w, height = h, metresAPixel = mpp, spanWidth = spanW, centreX = cx, centreY = cy, leastIslandPixels = look.leastIslandShare * w };
        Cord(chart, cv, mpp, picture);
        if (chart.span.joined) Joins(cv);
        picture.rgb = new byte[w * h * 3];
        for (int k = 0; k < picture.rgb.Length; k++) picture.rgb[k] = (byte)Mathf.Clamp(Mathf.RoundToInt(cv.c[k] * 255f), 0, 255);
        return picture;
    }

    static float Noise(float x, float y) => IslandPlan.Noise(new Vector2(x, y));

    static float Grain(int x, int y) => Seeded.Grain(97, x, y);

    static readonly object kept = new();
    static float[] keptCloth, keptWobble;
    static int clothW, clothH, wobbleW, wobbleH;
    static float clothR, clothG, clothB, clothFibre;

    static void Cloth(Canvas cv)
    {
        var look = cv.look;
        float[] cloth;
        lock (kept)
        {
            if (keptCloth == null || clothW != cv.w || clothH != cv.h || clothR != look.clothR || clothG != look.clothG || clothB != look.clothB || clothFibre != look.fibre)
            {
                keptCloth = ClothOf(cv.w, cv.h, look);
                (clothW, clothH, clothR, clothG, clothB, clothFibre) = (cv.w, cv.h, look.clothR, look.clothG, look.clothB, look.fibre);
            }
            cloth = keptCloth;
        }
        System.Array.Copy(cloth, cv.c, cloth.Length);
    }

    static float[] ClothOf(int w, int h, ChartLook look)
    {
        var c = new float[w * h * 3];
        LowWork.For(0, h, y =>
        {
            for (int x = 0; x < w; x++)
            {
                float n = Noise(x * 0.012f, y * 0.012f) + 0.5f * Noise(x * 0.05f + 31f, y * 0.05f);
                float fibre = Noise(x * 0.004f + 7f, y * 0.3f) + 0.5f * Noise(x * 0.01f, y * 0.9f + 3f);
                float shade = 1f + 0.07f * n + look.fibre * fibre + 0.035f * (Grain(x, y) - 0.5f);
                if ((x + Mathf.RoundToInt(6f * Noise(y * 0.01f, x * 0.001f))) % 13 == 0) shade -= 0.025f;
                float edge = Mathf.Min(Mathf.Min(x, w - 1 - x), Mathf.Min(y, h - 1 - y));
                shade *= 0.86f + 0.14f * Mathf.Clamp01(edge / 70f);
                int k = (y * w + x) * 3;
                c[k] = look.clothR * shade;
                c[k + 1] = look.clothG * shade;
                c[k + 2] = look.clothB * shade;
            }
        });
        return c;
    }

    static float[] Wobble(int w, int h)
    {
        lock (kept)
        {
            if (keptWobble != null && wobbleW == w && wobbleH == h) return keptWobble;
            var o = new float[w * h];
            LowWork.For(0, h, y =>
            {
                for (int x = 0; x < w; x++) o[y * w + x] = Noise(x * 0.02f + 11f, y * 0.02f) + 0.5f * Noise(x * 0.06f, y * 0.06f + 5f);
            });
            (keptWobble, wobbleW, wobbleH) = (o, w, h);
            return o;
        }
    }

    static bool SeaAt(Chart chart, int i, int j)
    {
        if (chart.whole) return j * chart.settings.seaCell >= World.South && (j + 1) * chart.settings.seaCell <= World.North;
        if (chart.sea.Contains(Chart.CellKey(i, j))) return true;
        if (!chart.span.joined) return false;
        int around = Mathf.RoundToInt(World.Around / chart.settings.seaCell);
        return chart.sea.Contains(Chart.CellKey(i + around, j)) || chart.sea.Contains(Chart.CellKey(i - around, j));
    }

    static float[] SeaKnown(Chart chart, Canvas cv, float mpp, System.Func<float, float> WX, System.Func<float, float> WY)
    {
        float cell = chart.settings.seaCell;
        int sub = Mathf.Clamp(Mathf.CeilToInt(mpp / cell), 1, 4);
        var known = new float[cv.w * cv.h];
        LowWork.For(0, cv.h, y =>
        {
            for (int x = 0; x < cv.w; x++)
            {
                float sum = 0f;
                for (int sy = 0; sy < sub; sy++)
                    for (int sx = 0; sx < sub; sx++)
                    {
                        float wx = WX(x - 0.5f + (sx + 0.5f) / sub), wy = WY(y - 0.5f + (sy + 0.5f) / sub);
                        if (chart.span.joined) wx = World.Wrap(wx);
                        float fx = wx / cell - 0.5f, fy = wy / cell - 0.5f;
                        int i = Mathf.FloorToInt(fx), j = Mathf.FloorToInt(fy);
                        float tx = fx - i, ty = fy - j;
                        float a = SeaAt(chart, i, j) ? 1f : 0f, b = SeaAt(chart, i + 1, j) ? 1f : 0f, c = SeaAt(chart, i, j + 1) ? 1f : 0f, d = SeaAt(chart, i + 1, j + 1) ? 1f : 0f;
                        sum += Mathf.Lerp(Mathf.Lerp(a, b, tx), Mathf.Lerp(c, d, tx), ty);
                    }
                known[y * cv.w + x] = sum / (sub * sub);
            }
        });
        int radius = Mathf.Max(4, cv.w / 90);
        Blur(known, cv.w, cv.h, radius);
        Blur(known, cv.w, cv.h, radius);
        var wobble = Wobble(cv.w, cv.h);
        for (int y = 0; y < cv.h; y++)
            for (int x = 0; x < cv.w; x++)
            {
                int k = y * cv.w + x;
                float v = known[k] + cv.look.wobble * wobble[k];
                v = Mathf.Clamp01((v - 0.2f) / 0.6f);
                known[k] = v * v * (3f - 2f * v);
            }
        return known;
    }

    static void Blur(float[] v, int w, int h, int r)
    {
        var tmp = new float[v.Length];
        for (int y = 0; y < h; y++)
        {
            float sum = 0f;
            int count = 0;
            for (int x = -r; x < w + r; x++)
            {
                int add = x + r, drop = x - r - 1;
                if (add < w)
                {
                    sum += v[y * w + add];
                    count++;
                }
                if (drop >= 0)
                {
                    sum -= v[y * w + drop];
                    count--;
                }
                if (x >= 0 && x < w) tmp[y * w + x] = sum / Mathf.Max(count, 1);
            }
        }
        for (int x = 0; x < w; x++)
        {
            float sum = 0f;
            int count = 0;
            for (int y = -r; y < h + r; y++)
            {
                int add = y + r, drop = y - r - 1;
                if (add < h)
                {
                    sum += tmp[add * w + x];
                    count++;
                }
                if (drop >= 0)
                {
                    sum -= tmp[drop * w + x];
                    count--;
                }
                if (y >= 0 && y < h) v[y * w + x] = sum / Mathf.Max(count, 1);
            }
        }
    }

    static void Sea(Canvas cv, float[] known)
    {
        var look = cv.look;
        for (int y = 0; y < cv.h; y++)
            for (int x = 0; x < cv.w; x++)
            {
                float s = known[y * cv.w + x];
                if (s <= 0f) continue;
                cv.Blend(x, y, look.seaR, look.seaG, look.seaB, look.seaWash * s);
                float fog = 4f * s * (1f - s) * (0.55f + 0.9f * (Noise(x * 0.015f + 40f, y * 0.015f) + 0.5f));
                cv.Blend(x, y, look.fogR, look.fogG, look.fogB, look.fogWash * Mathf.Clamp01(fog));
                if (s > 0.55f)
                {
                    float wave = (y + 2.5f * Mathf.Sin(x * 0.09f + 3f * Noise(x * 0.01f, y * 0.01f))) / 9f;
                    float f = wave - Mathf.Floor(wave);
                    if (f < 0.11f && Noise(x * 0.05f, y * 0.5f) > -0.05f) cv.Ink(x, y, 0.16f * (s - 0.55f) / 0.45f);
                }
            }
    }

    static IslandPlan PlanOf(Chart chart, ChartedIsland island, List<IslandPlan> found)
    {
        IslandPlan.Near(chart.worldSeed, island.Centre, 10f, found);
        IslandPlan best = null;
        float nearest = 60f;
        foreach (var p in found)
        {
            float d = World.Distance(p.centre, island.Centre);
            if (d < nearest)
            {
                nearest = d;
                best = p;
            }
        }
        return best;
    }

    static float LevelAt(ChartedIsland island, Vector2 rel)
    {
        float a = Mathf.Atan2(rel.x, rel.y);
        if (a < 0f) a += 2f * Mathf.PI;
        float f = a / (2f * Mathf.PI) * ChartedIsland.Sides - 0.5f;
        int s0 = Mathf.FloorToInt(f);
        float t = f - s0;
        int n = ChartedIsland.Sides;
        float l0 = (float)island.sides[((s0 % n) + n) % n], l1 = (float)island.sides[(((s0 + 1) % n) + n) % n];
        if (l0 == 0f || l1 == 0f) return t < 0.5f ? (l0 == 0f ? Mathf.Lerp(0f, l1, Mathf.Clamp01((t - 0.25f) * 4f)) : l0 * Mathf.Clamp01((0.75f - t) * 4f)) : (l1 == 0f ? l0 * Mathf.Clamp01((0.75f - t) * 4f) : l1 * Mathf.Clamp01((t - 0.25f) * 4f));
        return Mathf.Lerp(l0, l1, t);
    }

    static void Islands(Chart chart, Canvas cv, float mpp, System.Func<float, float> PX, System.Func<float, float> PY, List<Box> boxes, Dictionary<long, float> grown)
    {
        var look = cv.look;
        var found = new List<IslandPlan>();
        var wreck = IslandPlan.Wreck(chart.worldSeed);
        foreach (var island in chart.islands.Values)
        {
            var plan = PlanOf(chart, island, found);
            float best = (float)island.Best;
            float px = PX(island.x), py = PY(island.y);
            float grow = grown[island.key];
            float halfPx = island.half / mpp * grow;
            if (px + halfPx < 0 || py + halfPx < 0 || px - halfPx >= cv.w || py - halfPx >= cv.h)
            {
                Beyond(cv, px, py, island.top);
                continue;
            }
            float inkBest = Mathf.Lerp(look.farInk, 1f, Mathf.Clamp01((best - 1f) / 3f));
            if (plan == null || island.width * grow / mpp < 3f)
            {
                cv.Dot(px, py, island.top > 60 ? 1.6f : 1.1f, inkBest);
                boxes.Add(new Box(Mathf.RoundToInt(px) - 2, Mathf.RoundToInt(py) - 2, 5, 5));
                continue;
            }
            int bx0 = Mathf.Max(0, Mathf.FloorToInt(px - halfPx)), bx1 = Mathf.Min(cv.w - 1, Mathf.CeilToInt(px + halfPx));
            int by0 = Mathf.Max(0, Mathf.FloorToInt(py - halfPx)), by1 = Mathf.Min(cv.h - 1, Mathf.CeilToInt(py + halfPx));
            int bw = bx1 - bx0 + 1, bh = by1 - by0 + 1;
            var heights = new float[bw * bh];
            var levels = new float[bw * bh];
            float rough = Mathf.Min(look.roughMetres, look.roughShare * island.width);
            float peak = Mathf.Max(plan.Extent.peak, 4f);
            LowWork.For(0, bh, y =>
            {
                for (int x = 0; x < bw; x++)
                {
                    var rel = new Vector2((bx0 + x - px) * mpp, -(by0 + y - py) * mpp) / grow;
                    float level = LevelAt(island, rel);
                    levels[y * bw + x] = level;
                    if (level < 0.5f)
                    {
                        heights[y * bw + x] = -99f;
                        continue;
                    }
                    float amp = rough * Mathf.Clamp01((3f - level) * 0.5f);
                    var q = rel / (island.width * 0.2f + 1f);
                    var wob = new Vector2(Noise(q.x + 3.1f, q.y), Noise(q.x, q.y + 7.7f)) * (2f * amp);
                    heights[y * bw + x] = plan.Height(plan.centre + rel + wob);
                }
            });
            float top = float.MinValue;
            int topX = 0, topY = 0;
            for (int y = 0; y < bh; y++)
                for (int x = 0; x < bw; x++)
                {
                    int k = y * bw + x;
                    float level = levels[k], z = heights[k];
                    if (level < 0.5f) continue;
                    float a = Mathf.Clamp01((level - 1f) / 3f);
                    float ink = Mathf.Lerp(look.farInk, 1f, a) * Mathf.Clamp01(level * 2f - 1f);
                    int gx = bx0 + x, gy = by0 + y;
                    float right = x + 1 < bw ? heights[k + 1] : z, down = y + 1 < bh ? heights[k + bw] : z;
                    float left = x > 0 ? heights[k - 1] : z, up = y > 0 ? heights[k - bw] : z;
                    if (z > 0f)
                    {
                        if (z > top)
                        {
                            top = z;
                            topX = gx;
                            topY = gy;
                        }
                        cv.Blend(gx, gy, look.landR, look.landG, look.landB, look.landWash * (0.45f + 0.55f * a) * Mathf.Clamp01(level));
                        bool coast = (right <= 0f && right > -98f) || (down <= 0f && down > -98f) || (left <= 0f && left > -98f) || (up <= 0f && up > -98f);
                        if (coast && (level >= 2f || Grain(gx, gy) < 0.75f)) cv.Ink(gx, gy, ink);
                        if (level >= 1.8f)
                        {
                            float rel = z / peak;
                            float hv = (gx + gy * 0.6f + 2f * Noise(gx * 0.05f, gy * 0.05f)) / look.hatchSpacing;
                            if (rel > 0.2f && hv - Mathf.Floor(hv) < 0.1f + 0.35f * rel) cv.Ink(gx, gy, 0.5f * ink * Mathf.Clamp01((level - 1.8f) / 1.2f));
                        }
                        if (level >= 2.5f && (Mathf.Floor(z / look.contourMetres) != Mathf.Floor(right / look.contourMetres) || Mathf.Floor(z / look.contourMetres) != Mathf.Floor(down / look.contourMetres)) && right > 0f && down > 0f)
                            cv.Ink(gx, gy, 0.4f * ink);
                    }
                    else if (z > -98f)
                    {
                        if (level >= 1.8f && plan.reefAt > 0f && z > look.reefFrom && Grain(gx, gy) < 0.14f) cv.Ink(gx, gy, 0.55f * ink);
                        if (level >= 2.5f && ((z < look.shoreEcho) != (right < look.shoreEcho) || (z < look.shoreEcho) != (down < look.shoreEcho)) && right > -98f && down > -98f)
                            cv.Ink(gx, gy, 0.3f * ink);
                    }
                }
            if (top > 0f && best <= 2f && island.top >= 20 && bw > 10) Peak(cv, topX, topY, look.glyph, inkBest);
            if (top > 0f && island.Best == Charted.Walked && World.Distance(plan.centre, wreck.centre) < 1f) Wreck(cv, topX + look.glyph, topY, look.glyph);
            boxes.Add(new Box(bx0, by0, bw, bh));
        }
    }

    public static Dictionary<long, float> Growth(Chart chart, float metresAPixel, int sheetPixels)
    {
        var look = chart.settings.look;
        float least = look.leastIslandShare * sheetPixels * metresAPixel, gap = look.islandGapShare * sheetPixels * metresAPixel;
        var all = new List<ChartedIsland>(chart.islands.Values);
        var grow = new Dictionary<long, float>(all.Count);
        var cells = new Dictionary<long, List<int>>();
        float cell = Mathf.Max(least * 2f, 1f);
        long Cell(int i, int j) => ((long)i << 32) ^ (uint)j;
        float most = 0f, wanted = 0f;
        for (int k = 0; k < all.Count; k++)
        {
            var c = Cell(Mathf.FloorToInt(all[k].x / cell), Mathf.FloorToInt(all[k].y / cell));
            if (!cells.TryGetValue(c, out var list)) cells[c] = list = new List<int>();
            list.Add(k);
            most = Mathf.Max(most, all[k].half);
            wanted = Mathf.Max(wanted, all[k].half * (Mathf.Max(1f, least / Mathf.Max(all[k].width, 1f)) - 1f));
        }
        int reach = Mathf.CeilToInt((2f * most + 2f * wanted + gap) / cell) + 1;
        for (int k = 0; k < all.Count; k++)
        {
            var a = all[k];
            float g = Mathf.Max(1f, least / Mathf.Max(a.width, 1f));
            int ci = Mathf.FloorToInt(a.x / cell), cj = Mathf.FloorToInt(a.y / cell);
            for (int dj = -reach; dj <= reach && g > 1f; dj++)
                for (int di = -reach; di <= reach && g > 1f; di++)
                {
                    if (!cells.TryGetValue(Cell(ci + di, cj + dj), out var list)) continue;
                    foreach (int o in list)
                    {
                        if (o == k) continue;
                        var b = all[o];
                        float apart = new Vector2(a.x - b.x, a.y - b.y).magnitude;
                        float free = apart - a.half - b.half - gap;
                        float share = Mathf.Max(free, 0f) * 0.5f;
                        g = Mathf.Max(1f, Mathf.Min(g, (a.half + share) / Mathf.Max(a.half, 1f)));
                    }
                }
            grow[a.key] = g;
        }
        return grow;
    }

    static void Beyond(Canvas cv, float px, float py, int top)
    {
        float inset = cv.look.border + cv.look.glyph * 2.5f;
        float mx = cv.w * 0.5f, my = cv.h * 0.5f, dx = px - mx, dy = py - my;
        float t = Mathf.Min(Mathf.Abs(dx) > 0f ? (mx - inset) / Mathf.Abs(dx) : float.MaxValue, Mathf.Abs(dy) > 0f ? (my - inset) / Mathf.Abs(dy) : float.MaxValue);
        Peak(cv, Mathf.RoundToInt(mx + dx * t), Mathf.RoundToInt(my + dy * t), top >= 60 ? cv.look.glyph : cv.look.glyph * 2 / 3, cv.look.farInk);
    }

    static void Peak(Canvas cv, int x, int y, int size, float a)
    {
        cv.Line(x - size, y + size * 0.5f, x, y - size * 0.6f, 1.4f, a);
        cv.Line(x, y - size * 0.6f, x + size, y + size * 0.5f, 1.4f, a);
    }

    static void Wreck(Canvas cv, int x, int y, int size)
    {
        cv.Line(x, y + size, x + size * 0.4f, y - size, 1.6f, 0.9f);
        cv.Line(x - size * 0.6f, y - size * 0.2f, x + size, y + size * 0.1f, 1.4f, 0.9f);
    }

    static void Edges(Chart chart, Canvas cv, System.Func<float, float> PY)
    {
        float reach = chart.settings.seaSeenMetres + chart.settings.seaCell;
        bool north = chart.whole, south = chart.whole;
        foreach (var k in chart.sea)
        {
            var c = Chart.CellOf(k);
            if ((c.y + 1) * chart.settings.seaCell >= World.North - reach) north = true;
            if (c.y * chart.settings.seaCell <= World.South + reach) south = true;
        }
        if (north) Wall(cv, PY(World.North), -1);
        if (south) Wall(cv, PY(World.South), 1);
    }

    static void Wall(Canvas cv, float y, int inward)
    {
        if (y < -20f || y > cv.h + 20f) return;
        var look = cv.look;
        for (int x = 0; x < cv.w; x++)
        {
            float wy = y + 3f * Mathf.Sin(x * 0.07f) + 2f * Noise(x * 0.03f, 1f);
            cv.Dot(x, wy, 1.3f, 0.85f);
            for (int d = 1; d < 26; d++)
            {
                int py = Mathf.RoundToInt(wy) - inward * d;
                cv.Blend(x, py, look.fogR, look.fogG, look.fogB, 0.7f * (1f - d / 26f));
                if ((x + d * 2) % 7 == 0) cv.Ink(x, py, 0.25f * (1f - d / 26f));
            }
        }
    }

    static void Tracks(Chart chart, Canvas cv, float mpp, System.Func<float, float> PX, System.Func<float, float> PY, List<Box> islands, ChartTrack arrow)
    {
        var taken = new List<Box>(islands);
        foreach (var track in chart.tracks)
        {
            if (track.legs.Count == 0) continue;
            int number = track.afoot ? 1 : Mathf.Clamp(chart.NumberOfHerKind(track), 1, cv.look.tallyMost);
            foreach (var leg in track.legs) Leg(cv, leg, track, number, mpp, PX, PY);
            float x = PX(track.End.x), y = PY(track.End.y);
            var way = track.Way(out var from, out var to) ? new Vector2((World.Near(to.x, from.x) - from.x) / mpp, PY(to.y) - PY(from.y)).normalized : Vector2.zero;
            if (!track.afoot) HerPicture(cv, Beside(cv, x, y, way, taken), track.kind, number);
            if (track == arrow && way != Vector2.zero) WayGoing(cv, x, y, way);
        }
    }

    static readonly float[] SidesTried = { 90f, -90f, 135f, -135f, 45f, -45f, 180f, 0f };

    static Vector2 Beside(Canvas cv, float x, float y, Vector2 way, List<Box> taken)
    {
        float s = cv.look.boatMark, going = way == Vector2.zero ? 0f : Mathf.Atan2(way.y, way.x);
        int half = Mathf.CeilToInt(s * 1.2f), edge = cv.look.border + half;
        Vector2 At(float side, float off) => new Vector2(x + Mathf.Cos(going + side * Mathf.Deg2Rad) * off, y + Mathf.Sin(going + side * Mathf.Deg2Rad) * off);
        Box Round(Vector2 at) => new Box(Mathf.RoundToInt(at.x) - half, Mathf.RoundToInt(at.y) - half, half * 2, half * 2);
        var best = At(SidesTried[0], s * 1.6f);
        for (int ring = 0; ring < cv.look.markRings; ring++)
            foreach (float side in SidesTried)
            {
                var at = At(side, s * (1.6f + ring));
                if (at.x < edge || at.y < edge || at.x > cv.w - edge || at.y > cv.h - edge) continue;
                var box = Round(at);
                bool free = true;
                foreach (var t in taken) free &= !t.Overlaps(box);
                if (!free) continue;
                taken.Add(box);
                return at;
            }
        taken.Add(Round(best));
        return best;
    }

    static void Leg(Canvas cv, List<Vector2Int> leg, ChartTrack track, int number, float mpp, System.Func<float, float> PX, System.Func<float, float> PY)
    {
        var look = cv.look;
        float around = World.Around / mpp;
        float stroke = track.afoot ? look.footLong : track.kind == AskBoat.Ship ? look.shipStroke : track.kind == AskBoat.Canoe ? look.canoeStroke : 0f;
        float every = track.afoot ? look.footEvery : look.trackDots + stroke, group = number * every + (number > 1 ? look.trackDots : 0f);
        float x = PX(leg[0].x), y = PY(leg[0].y), gone = 0f, next = 0f;
        int count = 0;
        for (int k = 1; k < leg.Count; k++)
        {
            float dx = (World.Near(leg[k].x, leg[k - 1].x) - leg[k - 1].x) / mpp, dy = PY(leg[k].y) - PY(leg[k - 1].y);
            float len = Mathf.Sqrt(dx * dx + dy * dy);
            if (len <= 0f) continue;
            dx /= len;
            dy /= len;
            while (next < gone + len)
            {
                float t = next - gone, aside = track.afoot ? (count / Dabs % 2 == 0 ? look.footAside : -look.footAside) : 0f;
                float px = x + dx * t - dy * aside, py = y + dy * t + dx * aside;
                if (around < cv.w + 1f) px -= cv.w * Mathf.Floor(px / cv.w);
                if (stroke <= 0f) cv.Dot(px, py, 1.1f, 0.75f, true);
                else cv.Dot(px, py, track.afoot ? 0.7f : 0.8f, 0.55f, true);
                count++;
                next = StartOf(count, stroke, every, group, number);
            }
            gone += len;
            x += dx * len;
            y += dy * len;
        }
    }

    const int Dabs = 4;

    static float StartOf(int count, float stroke, float every, float group, int number)
    {
        int dabs = stroke <= 0f ? 1 : Dabs * Mathf.Max(1, Mathf.RoundToInt(stroke / Dabs));
        int strokes = count / dabs;
        return strokes / number * group + strokes % number * every + (dabs > 1 ? count % dabs * stroke / (dabs - 1) : 0f);
    }

    static void HerPicture(Canvas cv, Vector2 at, AskBoat kind, int number)
    {
        float x = at.x, y = at.y, s = cv.look.boatMark;
        void Line(float ax, float ay, float bx, float by) => cv.Line(x + ax * s, y + ay * s, x + bx * s, y + by * s, 1.5f, 0.95f, true);
        if (kind == AskBoat.Raft)
        {
            Line(-0.8f, 0.4f, 0.8f, 0.4f);
            Line(-0.8f, 0.62f, 0.8f, 0.62f);
            for (int k = -2; k <= 2; k++) Line(k * 0.4f, 0.4f, k * 0.4f, 0.62f);
            Line(0f, 0.4f, 0f, -0.85f);
            Line(-0.5f, -0.7f, 0.5f, -0.7f);
            Line(0.5f, -0.7f, 0.5f, 0.1f);
            Line(0.5f, 0.1f, -0.5f, 0.1f);
            Line(-0.5f, 0.1f, -0.5f, -0.7f);
        }
        else if (kind == AskBoat.Canoe)
        {
            Line(-1f, 0.15f, -0.6f, 0.5f);
            Line(-0.6f, 0.5f, 0.6f, 0.5f);
            Line(0.6f, 0.5f, 1f, 0.15f);
            Line(-0.1f, 0.5f, -0.4f, -0.8f);
            Line(-0.1f, 0.5f, 0.75f, -0.6f);
            Line(-0.4f, -0.8f, 0.2f, -0.35f);
            Line(0.2f, -0.35f, 0.75f, -0.6f);
        }
        else
        {
            Line(-1f, 0.2f, -0.75f, 0.65f);
            Line(-0.75f, 0.65f, 0.75f, 0.65f);
            Line(0.75f, 0.65f, 1f, 0.05f);
            Line(1f, 0.05f, 0.6f, 0.25f);
            Line(0.6f, 0.25f, -1f, 0.2f);
            for (int k = -1; k <= 1; k++)
            {
                float high = k == 0 ? -0.95f : -0.7f;
                Line(k * 0.55f, 0.2f, k * 0.55f, high);
                Line(k * 0.55f - 0.2f, high + 0.15f, k * 0.55f + 0.2f, high + 0.15f);
                Line(k * 0.55f - 0.22f, -0.1f, k * 0.55f + 0.22f, -0.1f);
            }
        }
        for (int k = 0; number > 1 && k < number; k++) Line((k - (number - 1) * 0.5f) * 0.4f, 0.85f, (k - (number - 1) * 0.5f) * 0.4f, 1.2f);
    }

    static void WayGoing(Canvas cv, float x, float y, Vector2 way)
    {
        float head = cv.look.glyph * 1.6f;
        for (int side = -1; side <= 1; side += 2)
        {
            float wx = -way.x * 0.8f - side * way.y * 0.6f, wy = -way.y * 0.8f + side * way.x * 0.6f;
            for (float t = 0f; t <= head; t += 0.5f) cv.Dot(x + wx * t, y + wy * t, 1.3f, 0.9f, true);
        }
    }

    static void Places(Chart chart, Canvas cv, System.Func<float, float> PX, System.Func<float, float> PY, List<Box> boxes)
    {
        int g = cv.look.glyph;
        foreach (var p in chart.visited.Values)
        {
            float x = PX(p.x), y = PY(p.y);
            int huts = p.city ? 5 : 3;
            for (int k = 0; k < huts; k++)
            {
                float hx = x + (k - (huts - 1) * 0.5f) * g * 1.1f, hy = y + (k % 2 == 0 ? 0f : -g * 0.5f);
                cv.Triangle(new Vector2(hx - g * 0.55f, hy), new Vector2(hx + g * 0.55f, hy), new Vector2(hx, hy - g), 0.85f);
                cv.Line(hx - g * 0.4f, hy, hx - g * 0.4f, hy + g * 0.5f, 1.2f, 0.85f);
                cv.Line(hx + g * 0.4f, hy, hx + g * 0.4f, hy + g * 0.5f, 1.2f, 0.85f);
            }
            if (p.city)
                for (int k = 0; k < 48; k++)
                {
                    float a = k / 48f * 2f * Mathf.PI;
                    cv.Dot(x + Mathf.Cos(a) * g * 3.6f, y - g * 0.2f + Mathf.Sin(a) * g * 2.2f, 0.9f, 0.8f);
                }
            boxes.Add(new Box(Mathf.RoundToInt(x - g * 3), Mathf.RoundToInt(y - g * 1.5f), g * 6, g * 3));
        }
    }

    static void Seen(Chart chart, Canvas cv, System.Func<float, float> PX, System.Func<float, float> PY)
    {
        int g = cv.look.glyph;
        foreach (var s in chart.seen.Values)
        {
            float x = PX(s.x), y = PY(s.y);
            if (s.what == SeenFar.Mast)
            {
                cv.Line(x - g * 1.1f, y + g * 0.3f, x + g * 1.1f, y + g * 0.6f, 1.8f, 0.9f);
                cv.Line(x - g * 0.5f, y + g * 0.4f, x + g * 0.15f, y - g * 2f, 1.5f, 0.9f);
                cv.Line(x + g * 0.6f, y + g * 0.45f, x + g * 0.15f, y - g * 2f, 1.5f, 0.9f);
                cv.Line(x + g * 0.15f, y - g * 2f, x + g * 1.3f, y - g * 1.6f, 1.8f, 0.9f);
            }
            else if (s.what == SeenFar.Smoke)
                for (int k = 0; k < 18; k++) cv.Dot(x + g * 0.35f * Mathf.Sin(k * 0.55f) + 0.02f * g * k, y - g * (0.6f + 0.16f * k), 0.9f + 0.05f * k, 0.75f);
            else if (s.what == SeenFar.Whirl)
                for (int k = 0; k < 40; k++)
                {
                    float a = k * 0.36f, b = a + 0.36f, near = g * (0.25f + 0.055f * k), far = g * (0.25f + 0.055f * (k + 1));
                    cv.Line(x + near * Mathf.Cos(a), y + near * Mathf.Sin(a) * 0.8f, x + far * Mathf.Cos(b), y + far * Mathf.Sin(b) * 0.8f, 1.6f, 0.9f);
                }
            else
                for (int k = 0; k < 3; k++) cv.Line(x + g * (k - 1f) * 0.8f, y - g * 1.4f, x + g * (k - 1f) * 1.2f, y - g * 2.1f, 1.3f, 0.8f);
        }
    }

    static void Names(Chart chart, Canvas cv, float mpp, System.Func<float, float> PX, System.Func<float, float> PY, Dictionary<long, float> grown)
    {
        var taken = new List<Box>();
        int size = cv.look.letter;
        foreach (var p in chart.visited.Values)
        {
            float below = size * 1.2f;
            foreach (var island in chart.islands.Values)
                if (Mathf.Abs(p.x - island.x) < island.half && Mathf.Abs(p.y - island.y) < island.half)
                    below = Mathf.Max(below, (island.y - p.y + island.width * 0.5f * grown[island.key]) / mpp + size * 0.6f);
            Label(cv, chart.NameOf(p).ToUpperInvariant(), PX(p.x), PY(p.y) + below, size + 2, taken, true);
        }
        foreach (var island in chart.islands.Values)
        {
            if (!island.named || chart.Settled(island)) continue;
            float below = Mathf.Max(island.width * 0.5f * grown[island.key] / mpp, 3f) + size * 0.6f;
            Label(cv, chart.NameOf(island).ToUpperInvariant(), PX(island.x), PY(island.y) + below, size, taken, false);
        }
    }

    static void Label(Canvas cv, string text, float x, float y, int size, List<Box> taken, bool red)
    {
        float scale = size / 6f, advance = 5.2f * scale;
        float width = text.Length * advance - scale;
        var box = new Box(Mathf.RoundToInt(x - width * 0.5f) - 4, Mathf.RoundToInt(y) - 3, Mathf.RoundToInt(width) + 8, size + 6);
        if (box.xMin < cv.look.border || box.xMax > cv.w - cv.look.border || box.yMin < cv.look.border || box.yMax > cv.h - cv.look.border) return;
        foreach (var t in taken)
            if (t.Overlaps(box)) return;
        taken.Add(box);
        float left = x - width * 0.5f;
        for (int c = 0; c < text.Length; c++)
        {
            if (!Letters.TryGetValue(text[c], out var strokes)) continue;
            float ox = left + c * advance, oy = y + 0.6f * Noise(c * 0.7f, x * 0.01f);
            foreach (var stroke in strokes.Split(' '))
                for (int k = 2; k + 1 < stroke.Length; k += 2)
                    cv.Line(ox + (stroke[k - 2] - '0') * scale, oy + (stroke[k - 1] - '0') * scale, ox + (stroke[k] - '0') * scale, oy + (stroke[k + 1] - '0') * scale, Mathf.Max(1.2f, scale * 0.55f), 0.95f, red);
        }
    }

    static void Border(Canvas cv)
    {
        int b = cv.look.border;
        for (int y = 0; y < cv.h; y++)
            for (int x = 0; x < cv.w; x++)
            {
                int d = Mathf.Min(Mathf.Min(x, cv.w - 1 - x), Mathf.Min(y, cv.h - 1 - y));
                if (d > b) continue;
                if (d == 7 || d == 8 || d == b || d == b - 1) cv.Ink(x, y, 0.8f);
                else if (d > 9 && d < b - 1)
                {
                    int along = d == Mathf.Min(y, cv.h - 1 - y) ? x : y;
                    float f = (along % 16) / 16f;
                    float tooth = (1f - Mathf.Abs(2f * f - 1f)) * (b - 11);
                    if (d - 10 < tooth) cv.Ink(x, y, 0.55f);
                }
            }
    }

    static void Rose(Canvas cv)
    {
        int r = cv.look.roseRadius;
        float cx = cv.w - cv.look.border - r - 24, cy = cv.look.border + r + 40;
        for (int k = 0; k < 64; k++)
        {
            float a = k / 64f * 2f * Mathf.PI;
            cv.Dot(cx + Mathf.Cos(a) * r * 0.32f, cy + Mathf.Sin(a) * r * 0.32f, 0.8f, 0.8f);
        }
        for (int k = 15; k >= 0; k--)
        {
            float a = k * Mathf.PI / 8f;
            float len = k % 4 == 0 ? r : k % 2 == 0 ? r * 0.62f : r * 0.42f;
            var tip = new Vector2(cx + Mathf.Sin(a) * len, cy - Mathf.Cos(a) * len);
            float side = k % 4 == 0 ? 0.13f : 0.1f;
            var left = new Vector2(cx + Mathf.Sin(a - Mathf.PI / 2f) * r * side, cy - Mathf.Cos(a - Mathf.PI / 2f) * r * side);
            var right = new Vector2(cx + Mathf.Sin(a + Mathf.PI / 2f) * r * side, cy - Mathf.Cos(a + Mathf.PI / 2f) * r * side);
            var mid = new Vector2(cx, cy);
            cv.Triangle(left, tip, mid, k % 2 == 0 ? 0.85f : 0.5f, k == 0);
            cv.Triangle(mid, tip, right, k % 4 == 0 ? 0.25f : 0.2f);
            cv.Line(left.x, left.y, tip.x, tip.y, 1.1f, 0.9f);
            cv.Line(right.x, right.y, tip.x, tip.y, 1.1f, 0.9f);
        }
        float sx = cx, sy = cy - r - 12f;
        for (int k = 0; k < 4; k++)
        {
            float a = k * Mathf.PI / 4f;
            cv.Line(sx - Mathf.Cos(a) * 7f, sy - Mathf.Sin(a) * 7f, sx + Mathf.Cos(a) * 7f, sy + Mathf.Sin(a) * 7f, 1.3f, 0.9f, true);
        }
        cv.Dot(sx, sy, 2.2f, 0.95f, true);
    }

    static void Cord(Chart chart, Canvas cv, float mpp, ChartPicture picture)
    {
        var look = cv.look;
        float day = chart.span.daySail > 0f ? chart.span.daySail : chart.DaySail;
        float x0 = look.border + look.cordInset, x1 = cv.w - look.border - look.cordInset, y0 = cv.h - look.border - look.cordInset;
        float length = x1 - x0, spacing = day / mpp;
        for (float t = -10f; t <= length + 10f; t += 0.5f)
            cv.Dot(x0 + t, y0 + 1.2f * Mathf.Sin(t * 0.3f), 0.7f, 0.5f);
        cv.Line(x0 - 10f, y0, x0 - 16f, y0 - 6f, 1.2f, 0.7f);
        cv.Line(x1 + 10f, y0, x1 + 16f, y0 - 6f, 1.2f, 0.7f);
        int knots = Mathf.FloorToInt(length / spacing + 1e-4f);
        for (int k = 0; k <= knots; k++)
        {
            float x = x0 + k * spacing;
            bool big = look.bigKnotEvery > 0 && k > 0 && k % look.bigKnotEvery == 0;
            float r = big ? look.knot * 1.4f : look.knot;
            cv.Dot(x, y0, r, 0.95f);
            cv.Line(x, y0 - r, x + 1.5f, y0 - r - 4f, 1.2f, 0.8f);
        }
        picture.cordKnots = knots;
        picture.knotMetres = day;
        picture.cordMetres = length * mpp;
        picture.cordPixels = length;
    }

    static void Joins(Canvas cv)
    {
        float y = cv.h * 0.5f;
        foreach (var (x, dir) in new[] { (cv.look.border + 14f, -1f), (cv.w - cv.look.border - 14f, 1f) })
            for (int k = 0; k < 3; k++)
            {
                float yy = y + (k - 1) * 14f;
                cv.Line(x - 8f, yy - 4f * Mathf.Sin(k), x + 8f, yy + 4f * Mathf.Sin(k), 1.6f, 0.8f);
                cv.Line(x + 8f * dir, yy, x + 2f * dir, yy - 5f, 1.4f, 0.8f);
                cv.Line(x + 8f * dir, yy, x + 2f * dir, yy + 5f, 1.4f, 0.8f);
            }
    }
}
