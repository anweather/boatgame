using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The insides of the hulk landing's ships as rooms (docs/design/studies/city-from-ground/quarters/hulks/insides.md): a room between a hull's sides as a tight dark shell with no slit of daylight in it, and before the shell its painted lining, its floor, its beams, and its windows seen from within; the hatch a companion stair climbs through, lined from the ceiling to the deck over it; and the room of a deckhouse, a box within its boards. A room is in the hull's own terms: from bow (0) to stern along her, up from her waterline, across from her middle.
public sealed class HullRoom
{
    public HullForm h;
    public float from, to, low, high;
    public Func<int, int, string> side, end;
    public IReadOnlyList<HullHole> holes;
    public HullHatch? up, down;
    public bool bow = true, stern = true, floored = true;
    public float beams = 1.1f;

    public float Wide(float s, float y) => h.Wide(s, y);
}

public static class HulkCabins
{
    const string Dark = HulkShapes.OldTar, OldPlank = HulkShapes.OldPlank, Plank = HulkShapes.Plank, Lamp = HulkShapes.Lamp;
    public const string Shell = Dark;
    public const float Thick = 0.2f;

    public static Func<int, int, string> Paint(string name, int strakes, int seed) => (j, k) =>
    {
        bool worn = HulkShapes.U(seed + 7 * j, k, 9901) < 0.3f, lower = j < strakes / 2 - 1;
        return name switch
        {
            "lime" => worn ? CityLooks.OldLimewash : CityLooks.Limewash,
            "ochre" => lower ? worn ? OldPlank : CityLooks.OchreBoard : worn ? CityLooks.OldLimewash : CityLooks.Limewash,
            "brown" => lower ? HulkShapes.Brown : worn ? CityLooks.Lining : CityLooks.OldLimewash,
            "cob" => worn ? CityLooks.Lining : CityLooks.Cob,
            "bleached" => worn ? Plank : HulkShapes.Bleached,
            "blue" => lower ? worn ? OldPlank : CityLooks.Slate : CityLooks.OldLimewash,
            _ => worn ? OldPlank : Plank,
        };
    };

    public static void Room(Grown g, HullRoom o)
    {
        var h = o.h;
        bool was = g.within;
        g.shown = GrownShown.Whole;
        HulkShapes.Strakes(g, h, o.from - 0.12f, o.to + 0.12f, _ => o.low - 0.12f, _ => o.high + 0.14f, 1, (_, _) => Shell, o.holes, 1f, false, 0.1f);
        Sheet(g, o, o.low - 0.035f, true, o.down);
        Sheet(g, o, o.high + 0.05f, false, o.up);
        foreach (var (s, bow) in new[] { (o.from - 0.05f, true), (o.to + 0.05f, false) })
        {
            if (bow ? !o.bow : !o.stern) continue;
            var skin = g.Of(Shell);
            const int rows = 5;
            for (int j = 0; j < rows; j++)
            {
                float y0 = Mathf.Lerp(o.low - 0.14f, o.high + 0.16f, j / (float)rows), y1 = Mathf.Lerp(o.low - 0.14f, o.high + 0.16f, (j + 1f) / rows), w0 = h.Wide(s, y0) - 0.03f, w1 = h.Wide(s, y1) - 0.03f;
                HulkShapes.Flat(skin, h.On(s, y0, -w0), h.On(s, y0, w0), h.On(s, y1, w1), h.On(s, y1, -w1), bow ? -h.fore : h.fore);
            }
            Boards(g, h, bow ? o.from : o.to, o.low, o.high, o.end ?? o.side);
        }
        HulkShapes.Strakes(g, h, o.from, o.to, _ => o.low - 0.02f, _ => o.high + 0.05f, 6, o.side, o.holes, 1.4f, false, Thick);
        if (o.floored) HulkShapes.Deck(g, h, o.from, o.to, _ => o.low + 0.005f, 0.24f, (k, _) => k % 5 == 2 ? OldPlank : Plank, 0.15f, 0.9f, true, o.down, 0.003f);
        HulkShapes.Deck(g, h, o.from, o.to, _ => o.high, 0.3f, (k, _) => k % 4 == 1 ? OldPlank : Plank, 0.15f, 2f, false, o.up, 0.004f);
        for (float s = o.from + 0.6f; s < o.to - 0.1f; s += o.beams)
        {
            float w = h.Wide(s, o.high) - 0.17f, y = o.high - 0.08f;
            void Beam(float a, float b)
            {
                if (b - a > 0.15f) HulkShapes.Beam(g, OldPlank, h.On(s, y, a), h.On(s, y, b), 0.14f, 0.16f);
            }
            if (o.up is { } cut && s > cut.s0 - 0.12f && s < cut.s1 + 0.12f)
            {
                Beam(-w, cut.a0 - 0.05f);
                Beam(cut.a1 + 0.05f, w);
            }
            else Beam(-w, w);
        }
        foreach (float hand in new[] { -1f, 1f })
            for (float s = o.from + 0.6f; s < o.to - 0.1f; s += o.beams)
            {
                bool cut = false;
                if (o.holes != null) foreach (var hole in o.holes) cut |= (hole.hand == hand || hole.hand == 0f) && Mathf.Abs(hole.at - s) < hole.half + 0.2f;
                if (!cut) HulkShapes.Beam(g, OldPlank, h.Skin(s, o.high - 0.55f, hand, -Thick - 0.03f), h.On(s, o.high - 0.12f, hand * (h.Wide(s, o.high) - Thick - 0.42f)), 0.1f, 0.12f);
            }
        g.within = was;
        g.shown = GrownShown.Always;
    }

    static void Sheet(Grown g, HullRoom o, float y, bool facingUp, HullHatch? hatch)
    {
        var h = o.h;
        var skin = g.Of(Shell);
        var at = HulkShapes.Stations(h, o.from - 0.1f, o.to + 0.1f, 1f, hatch is { } cut ? new[] { new HullHole(0f, (cut.s0 + cut.s1) * 0.5f, (cut.s1 - cut.s0) * 0.5f, 0f, 0f) } : null);
        for (int i = 1; i < at.Count; i++)
        {
            float a = at[i - 1], b = at[i], wa = h.Wide(a, y) - 0.03f, wb = h.Wide(b, y) - 0.03f;
            void Laid(float a0, float a1, float b0, float b1) => HulkShapes.Flat(skin, h.On(a, y, a0), h.On(b, y, b0), h.On(b, y, b1), h.On(a, y, a1), facingUp ? h.up : -h.up);
            if (hatch is { } k && k.At((a + b) * 0.5f))
            {
                Laid(-wa, k.a0, -wb, k.a0);
                Laid(k.a1, wa, k.a1, wb);
            }
            else Laid(-wa, wa, -wb, wb);
        }
    }

    static void Boards(Grown g, HullForm h, float s, float low, float high, Func<int, int, string> look)
    {
        float w = h.Wide(s, low + 0.7f * (high - low)) - Thick + 0.02f;
        int n = Mathf.Max(4, Mathf.RoundToInt(2f * w / 0.34f));
        for (int k = 0; k < n; k++)
            HulkShapes.Slab(g, look(5, k), h.On(s, (low + high) * 0.5f, -w + 2f * w * (k + 0.5f) / n), new Vector3(2f * w / n - 0.008f, high - low, 0.05f), Quaternion.LookRotation(h.fore, Vector3.up));
    }

    public static void Pane(KitRecipe r, Grown g, Vector3 at, Vector3 into, float wide, float high, string frame, float glow = 0f)
    {
        var shown = g.shown;
        g.shown = GrownShown.Whole;
        var turn = Quaternion.LookRotation(into, Vector3.up);
        Vector3 across = turn * Vector3.right, up = turn * Vector3.up;
        HulkShapes.Slab(g, Lamp, at + into * 0.02f, new Vector3(wide, high, 0.04f), turn);
        foreach (float d in new[] { -0.5f, 0.5f })
        {
            HulkShapes.Slab(g, frame, at + across * d * (wide + 0.08f) + into * 0.05f, new Vector3(0.09f, high + 0.17f, 0.14f), turn);
            HulkShapes.Slab(g, frame, at + up * d * (high + 0.08f) + into * 0.06f, new Vector3(wide + 0.17f, 0.09f, d < 0f ? 0.2f : 0.14f), turn);
        }
        HulkShapes.Slab(g, frame, at + into * 0.045f, new Vector3(0.04f, high, 0.04f), turn);
        HulkShapes.Slab(g, frame, at + into * 0.045f, new Vector3(wide, 0.04f, 0.04f), turn);
        g.shown = shown;
        if (glow > 0f) r.Glow(SolidShape.Box, Lamp, at + into * 0.35f, new Vector3(glow, high, glow), Quaternion.identity);
    }

    public static void SidePane(KitRecipe r, Grown g, HullForm h, float s, float y, float hand, float wide, float high, string frame, float glow = 0f)
    {
        var n = -h.Out(s, y, hand);
        n.y = 0f;
        Pane(r, g, h.Skin(s, y, hand, -Thick - 0.01f), n.normalized, wide, high, frame, glow);
    }

    public static void Companion(Grown g, Vector3 foot, Vector3 head, float wide)
    {
        bool was = g.within;
        g.within = true;
        g.shown = GrownShown.Whole;
        int n = Mathf.Max(3, Mathf.RoundToInt((head.y - foot.y) / 0.23f));
        var run = new Vector3(head.x - foot.x, 0f, head.z - foot.z);
        var way = run.normalized;
        var side = Vector3.Cross(Vector3.up, way);
        var turn = Quaternion.LookRotation(way, Vector3.up);
        for (int k = 1; k < n; k++) HulkShapes.Slab(g, k % 4 == 2 ? OldPlank : CityLooks.TroddenPlank, Vector3.Lerp(foot, head, k / (float)n), new Vector3(wide - 0.06f, 0.05f, 0.25f), turn);
        foreach (float s in new[] { -0.5f, 0.5f })
        {
            HulkShapes.Beam(g, OldPlank, foot + side * s * wide, head + side * s * wide, 0.05f, 0.24f);
            HulkShapes.Line(g, foot + side * s * wide + Vector3.up * 0.85f, head + side * s * wide + Vector3.up * 0.75f, 0.05f, 0.035f, 4);
            HulkShapes.Spar(g, foot + side * s * wide, foot + side * s * wide + Vector3.up * 0.95f, 0.07f, 0.06f, OldPlank, 6);
        }
        g.within = was;
        g.shown = GrownShown.Always;
    }

    public static void Shaft(Grown g, HullForm h, HullHatch k, float low, Func<float, float> high, bool rail, float openAt)
    {
        bool was = g.within;
        g.within = true;
        g.shown = GrownShown.Whole;
        const float over = 0.07f;
        void Wall(float s0, float a0, float s1, float a1)
        {
            Vector3 a = h.On(s0, low - 0.02f, a0), b = h.On(s1, low - 0.02f, a1);
            float up = Mathf.Max(high(s0), high(s1)) + over - low + 0.02f;
            HulkShapes.Slab(g, OldPlank, (a + b) * 0.5f + h.up * up * 0.5f, new Vector3(Vector3.Distance(a, b) + 0.05f, up, 0.05f), Quaternion.LookRotation(Vector3.Cross(b - a, h.up), h.up));
        }
        Wall(k.s0, k.a0, k.s1, k.a0);
        Wall(k.s0, k.a1, k.s1, k.a1);
        Wall(k.s0, k.a0, k.s0, k.a1);
        Wall(k.s1, k.a0, k.s1, k.a1);
        if (rail)
        {
            var corners = new[] { (s: k.s0, a: k.a0), (s: k.s1, a: k.a0), (s: k.s1, a: k.a1), (s: k.s0, a: k.a1) };
            for (int i = 0; i < 4; i++)
            {
                var (p, q) = (corners[i], corners[(i + 1) % 4]);
                bool open = openAt switch { 0f => p.s == k.s0 && q.s == k.s0, 1f => p.s == k.s1 && q.s == k.s1, 2f => p.a == k.a0 && q.a == k.a0, _ => p.a == k.a1 && q.a == k.a1 };
                Vector3 a = h.On(p.s, high(p.s), p.a), b = h.On(q.s, high(q.s), q.a);
                HulkShapes.Spar(g, a, a + h.up * 0.8f, 0.06f, 0.05f, OldPlank, 5);
                if (!open) HulkShapes.Beam(g, Plank, a + h.up * 0.78f, b + h.up * 0.78f, 0.06f, 0.05f);
            }
        }
        g.within = was;
        g.shown = GrownShown.Always;
    }

    public static void Box(Grown g, Vector3 lo, Vector3 hi, Func<int, int, string> look)
    {
        g.shown = GrownShown.Whole;
        var faces = TimberFace.Round(lo.x, lo.z, hi.x, hi.z);
        for (int f = 0; f < 4; f++)
        {
            var face = faces[f];
            float foot = lo.y - 0.04f, high = hi.y - foot;
            HulkShapes.Slab(g, Shell, face.At(face.length * 0.5f, foot + high * 0.5f, 0.075f), new Vector3(face.length, high, 0.03f), face.turn);
            int n = Mathf.Max(3, Mathf.RoundToInt(face.length / 0.3f));
            for (int k = 0; k < n; k++) HulkShapes.Slab(g, look(5, k + 11 * f), face.At(face.length * (k + 0.5f) / n, foot + high * 0.5f, 0.11f), new Vector3(face.length / n - 0.008f, high, 0.03f), face.turn);
        }
        HulkShapes.Slab(g, Shell, new Vector3((lo.x + hi.x) * 0.5f, hi.y - 0.03f, (lo.z + hi.z) * 0.5f), new Vector3(hi.x - lo.x - 0.1f, 0.04f, hi.z - lo.z - 0.1f), Quaternion.identity);
        int planks = Mathf.RoundToInt((hi.z - lo.z) / 0.3f);
        for (int k = 0; k < planks; k++) HulkShapes.Slab(g, k % 4 == 1 ? OldPlank : Plank, new Vector3((lo.x + hi.x) * 0.5f, hi.y - 0.065f, Mathf.Lerp(lo.z, hi.z, (k + 0.5f) / planks)), new Vector3(hi.x - lo.x - 0.2f, 0.03f, (hi.z - lo.z) / planks - 0.008f), Quaternion.identity);
        for (float x = lo.x + 0.7f; x < hi.x - 0.3f; x += 1.2f) HulkShapes.Slab(g, OldPlank, new Vector3(x, hi.y - 0.12f, (lo.z + hi.z) * 0.5f), new Vector3(0.1f, 0.1f, hi.z - lo.z - 0.24f), Quaternion.identity);
        g.shown = GrownShown.Always;
    }
}
