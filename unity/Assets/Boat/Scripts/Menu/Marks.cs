using System.Collections.Generic;
using UnityEngine;

/// <summary>What the ring holds inside it (B08): a mark for the kind of thing a hand is about to take.</summary>
public enum Mark { None, Tiller, Oar, Sheet, Halyard, Bucket, Spar, Horn, Anchor, Side, Hand, Plus, Painter, Peg, Rowing }

// The marks inside the ring (B08): no words, a few soft white strokes each, so a new player can tell the
// tiller from the halyard from the anchor before taking hold, and, once it is in hand, which way the move
// keys work it. Drawn once each into a small texture, as the ring is (HelmHud.Round).
public static class Marks
{
    /// <summary>The mark for a kind of handle.</summary>
    public static Mark Of(Grip grip) => grip switch
    {
        Grip.Tiller => Mark.Tiller,
        Grip.Oar => Mark.Oar,
        Grip.Sheet => Mark.Sheet,
        Grip.Halyard => Mark.Halyard,
        Grip.Bucket => Mark.Bucket,
        Grip.Spar => Mark.Spar,
        Grip.Horn => Mark.Horn,
        Grip.Anchor => Mark.Anchor,
        Grip.Painter => Mark.Painter,
        Grip.Peg => Mark.Peg,
        Grip.Rowing => Mark.Rowing,
        _ => Mark.None,
    };

    /// <summary>The mark in the ring for what this sailor could take now: a handle looked at, a crew mate in the
    /// water, a boat's side from the water, a loose part (none: the plain ring) or, carrying one, the frame it
    /// would be laid in (a plus).</summary>
    public static Mark For(Sailor s)
    {
        if (s == null) return Mark.None;
        if (s.TieAt.HasValue) return Mark.Painter;
        if (s.LookingAt != null) return Of(s.LookingAt.grip);
        if (s.CouldHelp != null) return Mark.Hand;
        if (s.LooseAt.HasValue) return s.Carrying != 0 || s.LoosePuts ? Mark.Plus : Mark.None;
        if (s.CouldBoard != null && (s.Swimming || s.HangingOn != null)) return Mark.Side;
        return Mark.None;
    }

    /// <summary>The mark for what is in this sailor's hands (the first fixed thing, else whatever is held).</summary>
    public static Mark Held(Sailor s)
    {
        if (s == null) return Mark.None;
        if (s.AtTheOars) return Mark.Rowing;
        Handle any = null;
        foreach (var h in s.Holding)
        {
            if (h == null) continue;
            if (!h.carried) return Of(h.grip);
            any ??= h;
        }
        return any != null ? Of(any.grip) : Mark.None;
    }

    /// <summary>Which way the move keys work what is in hand: up and down (1), left and right (2), or neither (0).</summary>
    public static int Keys(Mark m) => m switch
    {
        Mark.Tiller => 2,
        Mark.Rowing => 3,
        Mark.Oar or Mark.Halyard or Mark.Sheet or Mark.Anchor or Mark.Bucket => 1,
        _ => 0,
    };

    public static int Keys(Mark m, BoatDesign d) => m == Mark.Tiller && d != null && (WheelOrders.SailsFrom(d) || d.motorPush > 0f) ? 3 : Keys(m);

    static readonly Dictionary<Mark, Texture2D> made = new();
    static Texture2D arrow;

    /// <summary>The mark's texture (white, soft, on clear), made the first time it is asked for.</summary>
    public static Texture2D Texture(Mark m)
    {
        if (m == Mark.None) return null;
        if (made.TryGetValue(m, out var t) && t != null) return t;
        t = Draw(Strokes(m));
        made[m] = t;
        return t;
    }

    /// <summary>A small arrowhead pointing up (turned for the other sides as it is drawn).</summary>
    public static Texture2D Arrow()
    {
        if (arrow == null) arrow = Draw(new List<(Vector2 a, Vector2 b, float w)> { (new(-0.6f, -0.3f), new(0f, 0.4f), 0.13f), (new(0.6f, -0.3f), new(0f, 0.4f), 0.13f) });
        return arrow;
    }

    // The strokes of each mark, in a square from -1 to 1 (the ring's inside is about 0.74 out): each a
    // segment from a to b, so thick; a dot is a segment of no length.
    static List<(Vector2 a, Vector2 b, float w)> Strokes(Mark m)
    {
        var s = new List<(Vector2 a, Vector2 b, float w)>();
        void Line(float ax, float ay, float bx, float by, float w = 0.15f) => s.Add((new Vector2(ax, ay), new Vector2(bx, by), w));
        void ArrowHead(Vector2 tip, Vector2 back)
        {
            var d = (tip - back).normalized * 0.24f;
            var side = new Vector2(-d.y, d.x);
            Line(tip.x, tip.y, tip.x - d.x + side.x, tip.y - d.y + side.y);
            Line(tip.x, tip.y, tip.x - d.x - side.x, tip.y - d.y - side.y);
        }
        switch (m)
        {
            case Mark.Tiller: // a lever: a bar rising to a big knob
                Line(-0.46f, -0.32f, 0.16f, 0.16f, 0.14f);
                Line(0.28f, 0.26f, 0.28f, 0.26f, 0.34f);
                break;
            case Mark.Oar: // a thin shaft and a broad blade
                Line(-0.5f, 0.5f, 0.02f, -0.02f, 0.11f);
                Line(0.1f, -0.1f, 0.38f, -0.38f, 0.34f);
                break;
            case Mark.Rowing:
                Line(-0.12f, 0.46f, -0.3f, -0.08f, 0.1f);
                Line(-0.32f, -0.16f, -0.42f, -0.46f, 0.26f);
                Line(0.12f, 0.46f, 0.3f, -0.08f, 0.1f);
                Line(0.32f, -0.16f, 0.42f, -0.46f, 0.26f);
                break;
            case Mark.Halyard: // up and down
                Line(0f, -0.48f, 0f, 0.48f);
                ArrowHead(new Vector2(0f, 0.5f), new Vector2(0f, 0f));
                ArrowHead(new Vector2(0f, -0.5f), new Vector2(0f, 0f));
                break;
            case Mark.Sheet: // in and out, across
                Line(-0.48f, 0f, 0.48f, 0f);
                ArrowHead(new Vector2(0.5f, 0f), new Vector2(0f, 0f));
                ArrowHead(new Vector2(-0.5f, 0f), new Vector2(0f, 0f));
                break;
            case Mark.Anchor: // a ring, a shank, a stock, and two flukes
                Line(0f, 0.48f, 0f, 0.48f, 0.2f);
                Line(0f, 0.38f, 0f, -0.44f);
                Line(-0.22f, 0.24f, 0.22f, 0.24f);
                // (The flukes a wide U, barbed at its tips: not an arrow.)
                Line(-0.46f, -0.06f, -0.34f, -0.34f);
                Line(-0.34f, -0.34f, 0f, -0.46f);
                Line(0f, -0.46f, 0.34f, -0.34f);
                Line(0.34f, -0.34f, 0.46f, -0.06f);
                Line(-0.46f, -0.06f, -0.3f, -0.1f, 0.12f);
                Line(0.46f, -0.06f, 0.3f, -0.1f, 0.12f);
                break;
            case Mark.Bucket: // an open pail with its handle
                Line(-0.32f, 0.22f, -0.22f, -0.42f);
                Line(-0.22f, -0.42f, 0.22f, -0.42f);
                Line(0.22f, -0.42f, 0.32f, 0.22f);
                Line(-0.32f, 0.22f, 0f, 0.48f, 0.1f);
                Line(0f, 0.48f, 0.32f, 0.22f, 0.1f);
                break;
            case Mark.Peg:
                Line(0f, -0.46f, 0f, 0.2f, 0.18f);
                Line(-0.42f, 0.2f, 0.42f, 0.2f, 0.1f);
                Line(-0.42f, 0.2f, -0.42f, 0.2f, 0.26f);
                break;
            case Mark.Spar: // a plain pole, lying level
                Line(-0.5f, 0f, 0.5f, 0f, 0.22f);
                break;
            case Mark.Horn: // a cone, mouth to the right
                Line(-0.44f, 0.06f, 0.42f, 0.36f);
                Line(-0.44f, -0.06f, 0.42f, -0.36f);
                Line(0.42f, 0.36f, 0.42f, -0.36f);
                Line(-0.44f, 0.06f, -0.44f, -0.06f);
                break;
            case Mark.Side: // up, over a line: climb aboard
                Line(-0.45f, -0.38f, 0.45f, -0.38f);
                Line(0f, -0.22f, 0f, 0.46f);
                ArrowHead(new Vector2(0f, 0.48f), new Vector2(0f, 0f));
                break;
            case Mark.Hand: // an open hand: a palm, four fingers and a thumb
                Line(0.02f, -0.22f, 0.02f, -0.22f, 0.4f);
                for (int i = 0; i < 4; i++) { float x = -0.2f + i * 0.14f; Line(x, -0.05f, x, 0.44f - Mathf.Abs(i - 1.5f) * 0.1f, 0.1f); }
                Line(-0.2f, -0.24f, -0.46f, 0.0f, 0.1f);
                break;
            case Mark.Painter: // a loop of line, its end hanging
                for (int i = 0; i < 10; i++)
                {
                    float a0 = (0.15f + i * 0.17f) * Mathf.PI, a1 = (0.15f + (i + 1) * 0.17f) * Mathf.PI;
                    Line(Mathf.Cos(a0) * 0.28f, 0.12f + Mathf.Sin(a0) * 0.28f, Mathf.Cos(a1) * 0.28f, 0.12f + Mathf.Sin(a1) * 0.28f, 0.12f);
                }
                Line(0.24f, -0.02f, 0.3f, -0.48f, 0.12f);
                break;
            case Mark.Plus: // into the frame
                Line(-0.42f, 0f, 0.42f, 0f, 0.17f);
                Line(0f, -0.42f, 0f, 0.42f, 0.17f);
                break;
        }
        return s;
    }

    static Texture2D Draw(List<(Vector2 a, Vector2 b, float w)> strokes, int n = 64)
    {
        var t = new Texture2D(n, n, TextureFormat.RGBA32, false) { hideFlags = HideFlags.DontSave, wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
        var px = new Color32[n * n];
        float soft = 2.5f / n;
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                var p = new Vector2((x + 0.5f) / n * 2f - 1f, (y + 0.5f) / n * 2f - 1f);
                float a = 0f;
                foreach (var (sa, sb, w) in strokes)
                {
                    var ab = sb - sa;
                    float k = ab.sqrMagnitude < 1e-6f ? 0f : Mathf.Clamp01(Vector2.Dot(p - sa, ab) / ab.sqrMagnitude);
                    float d = (p - (sa + ab * k)).magnitude;
                    a = Mathf.Max(a, Mathf.Clamp01((w * 0.5f - d) / soft + 0.5f));
                }
                px[y * n + x] = new Color(1f, 1f, 1f, a);
            }
        t.SetPixels32(px);
        t.Apply(false, false); // (kept readable: 64 by 64, and a test counts what is drawn)
        return t;
    }
}
