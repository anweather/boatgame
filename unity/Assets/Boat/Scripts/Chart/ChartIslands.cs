using System.Collections.Generic;
using UnityEngine;

// The chart's islands (H10): each side by side as it was charted, glimpsed sides faint and rough, sides seen from aloft firmer, landed and walked sides exact with hatching for heights, contours, reef stipple and a shore line; small ones drawn larger than true (Growth), never under the least size unless a neighbour's water forbids it, never overlapping; a peak for one far off the sheet.
public static class ChartIslands
{
    internal static IslandPlan PlanOf(Chart chart, ChartedIsland island, List<IslandPlan> found)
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

    internal static void Islands(Chart chart, ChartCanvas cv, float mpp, System.Func<float, float> PX, System.Func<float, float> PY, List<SheetBox> boxes, Dictionary<long, float> grown)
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
                boxes.Add(new SheetBox(Mathf.RoundToInt(px) - 2, Mathf.RoundToInt(py) - 2, 5, 5));
                continue;
            }
            var patch = new Patch(cv, px, py, halfPx);
            patch.Measure(island, plan, look, px, py, mpp, grow);
            var (top, topX, topY) = Drawn(cv, patch, Mathf.Max(plan.Extent.peak, 4f), plan.reefAt > 0f);
            if (top > 0f && best <= 2f && island.top >= 20 && patch.wide > 10) Peak(cv, topX, topY, look.glyph, inkBest);
            if (top > 0f && island.Best == Charted.Walked && World.Distance(plan.centre, wreck.centre) < 1f) Wreck(cv, topX + look.glyph, topY, look.glyph);
            boxes.Add(new SheetBox(patch.x0, patch.y0, patch.wide, patch.high));
        }
    }

    const float Uncharted = -99f, Lowest = -98f, Ships = -97.5f;

    sealed class Patch
    {
        public readonly int x0, y0, wide, high;
        public readonly float[] heights, levels;

        public Patch(ChartCanvas cv, float px, float py, float half)
        {
            x0 = Mathf.Max(0, Mathf.FloorToInt(px - half));
            y0 = Mathf.Max(0, Mathf.FloorToInt(py - half));
            wide = Mathf.Min(cv.w - 1, Mathf.CeilToInt(px + half)) - x0 + 1;
            high = Mathf.Min(cv.h - 1, Mathf.CeilToInt(py + half)) - y0 + 1;
            heights = ChartRoom.AtLeast(ref cv.room.heights, wide * high);
            levels = ChartRoom.AtLeast(ref cv.room.levels, wide * high);
        }

        public void Measure(ChartedIsland island, IslandPlan plan, ChartLook look, float px, float py, float mpp, float grow)
        {
            float rough = Mathf.Min(look.roughMetres, look.roughShare * island.width);
            LowWork.For(0, high, y =>
            {
                for (int x = 0; x < wide; x++)
                {
                    var rel = new Vector2((x0 + x - px) * mpp, -(y0 + y - py) * mpp) / grow;
                    float level = LevelAt(island, rel);
                    levels[y * wide + x] = level;
                    if (level < 0.5f)
                    {
                        heights[y * wide + x] = Uncharted;
                        continue;
                    }
                    float amp = rough * Mathf.Clamp01((3f - level) * 0.5f);
                    var q = rel / (island.width * 0.2f + 1f);
                    var wob = new Vector2(ChartDrawing.Noise(q.x + 3.1f, q.y), ChartDrawing.Noise(q.x, q.y + 7.7f)) * (2f * amp);
                    heights[y * wide + x] = plan.Taken(plan.centre + rel) ? Ships : plan.Height(plan.centre + rel + wob);
                }
            });
        }

        public float Right(int x, int y) => heights[y * wide + (x + 1 < wide ? x + 1 : x)];
        public float Left(int x, int y) => heights[y * wide + (x > 0 ? x - 1 : x)];
        public float Down(int x, int y) => heights[(y + 1 < high ? y + 1 : y) * wide + x];
        public float Up(int x, int y) => heights[(y > 0 ? y - 1 : y) * wide + x];
    }

    static (float top, int x, int y) Drawn(ChartCanvas cv, Patch patch, float peak, bool reef)
    {
        float top = float.MinValue;
        int topX = 0, topY = 0;
        for (int y = 0; y < patch.high; y++)
            for (int x = 0; x < patch.wide; x++)
            {
                int k = y * patch.wide + x;
                float level = patch.levels[k], z = patch.heights[k];
                if (level < 0.5f) continue;
                float sure = Mathf.Clamp01((level - 1f) / 3f);
                float ink = Mathf.Lerp(cv.look.farInk, 1f, sure) * Mathf.Clamp01(level * 2f - 1f);
                if (z > 0f)
                {
                    if (z > top) (top, topX, topY) = (z, patch.x0 + x, patch.y0 + y);
                    Land(cv, patch, x, y, z, level, sure, ink, peak);
                }
                else if (z == Ships) Moored(cv, patch, x, y, ink);
                else if (z > Lowest) Shallows(cv, patch, x, y, z, level, ink, reef);
            }
        return (top, topX, topY);
    }

    static void Land(ChartCanvas cv, Patch patch, int x, int y, float z, float level, float sure, float ink, float peak)
    {
        var look = cv.look;
        int gx = patch.x0 + x, gy = patch.y0 + y;
        float right = patch.Right(x, y), down = patch.Down(x, y);
        cv.Blend(gx, gy, look.landR, look.landG, look.landB, look.landWash * (0.45f + 0.55f * sure) * Mathf.Clamp01(level));
        bool coast = Water(right) || Water(down) || Water(patch.Left(x, y)) || Water(patch.Up(x, y));
        if (coast && (level >= 2f || ChartDrawing.Grain(gx, gy) < 0.75f)) cv.Ink(gx, gy, ink);
        if (level >= 1.8f)
        {
            float rel = z / peak;
            float hatch = (gx + gy * 0.6f + 2f * ChartDrawing.Noise(gx * 0.05f, gy * 0.05f)) / look.hatchSpacing;
            if (rel > 0.2f && hatch - Mathf.Floor(hatch) < 0.1f + 0.35f * rel) cv.Ink(gx, gy, 0.5f * ink * Mathf.Clamp01((level - 1.8f) / 1.2f));
        }
        bool contour = Mathf.Floor(z / look.contourMetres) != Mathf.Floor(right / look.contourMetres) || Mathf.Floor(z / look.contourMetres) != Mathf.Floor(down / look.contourMetres);
        if (level >= 2.5f && contour && right > 0f && down > 0f) cv.Ink(gx, gy, 0.4f * ink);
    }

    static bool Water(float height) => height <= 0f && height > Lowest;

    static void Moored(ChartCanvas cv, Patch patch, int x, int y, float ink)
    {
        bool rim = patch.Right(x, y) != Ships || patch.Down(x, y) != Ships || patch.Left(x, y) != Ships || patch.Up(x, y) != Ships;
        int gx = patch.x0 + x, gy = patch.y0 + y;
        if (rim) cv.Ink(gx, gy, 0.7f * ink);
        else if ((gx + 2 * gy) % 5 == 0) cv.Ink(gx, gy, 0.45f * ink);
    }

    static void Shallows(ChartCanvas cv, Patch patch, int x, int y, float z, float level, float ink, bool reef)
    {
        var look = cv.look;
        int gx = patch.x0 + x, gy = patch.y0 + y;
        float right = patch.Right(x, y), down = patch.Down(x, y);
        if (level >= 1.8f && reef && z > look.reefFrom && ChartDrawing.Grain(gx, gy) < 0.14f) cv.Ink(gx, gy, 0.55f * ink);
        bool echo = (z < look.shoreEcho) != (right < look.shoreEcho) || (z < look.shoreEcho) != (down < look.shoreEcho);
        if (level >= 2.5f && echo && right > Lowest && down > Lowest) cv.Ink(gx, gy, 0.3f * ink);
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

    static void Beyond(ChartCanvas cv, float px, float py, int top)
    {
        float inset = cv.look.border + cv.look.glyph * 2.5f;
        float mx = cv.w * 0.5f, my = cv.h * 0.5f, dx = px - mx, dy = py - my;
        float t = Mathf.Min(Mathf.Abs(dx) > 0f ? (mx - inset) / Mathf.Abs(dx) : float.MaxValue, Mathf.Abs(dy) > 0f ? (my - inset) / Mathf.Abs(dy) : float.MaxValue);
        Peak(cv, Mathf.RoundToInt(mx + dx * t), Mathf.RoundToInt(my + dy * t), top >= 60 ? cv.look.glyph : cv.look.glyph * 2 / 3, cv.look.farInk);
    }

    static void Peak(ChartCanvas cv, int x, int y, int size, float a)
    {
        cv.Line(x - size, y + size * 0.5f, x, y - size * 0.6f, 1.4f, a);
        cv.Line(x, y - size * 0.6f, x + size, y + size * 0.5f, 1.4f, a);
    }

    static void Wreck(ChartCanvas cv, int x, int y, int size)
    {
        cv.Line(x, y + size, x + size * 0.4f, y - size, 1.6f, 0.9f);
        cv.Line(x - size * 0.6f, y - size * 0.2f, x + size, y + size * 0.1f, 1.4f, 0.9f);
    }
}
