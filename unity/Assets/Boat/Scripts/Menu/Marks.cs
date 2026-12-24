using System.Collections.Generic;
using UnityEngine;

/// <summary>What the ring holds inside it (B08): a mark for the kind of thing a hand is about to take.</summary>
public enum Mark { None, Tiller, Oar, Sheet, Halyard, Bucket, Spar, Horn, Anchor, Side, Hand, Plus, Painter, Peg, Rowing, Hatch, HarpoonGun, Mouse, MouseLeft, MouseRight, TriggerLeft, TriggerRight }

public static class Marks
{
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
        Grip.Hatch => Mark.Hatch,
        Grip.Rowing => Mark.Rowing,
        Grip.HarpoonGun => Mark.HarpoonGun,
        _ => Mark.None,
    };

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

    public static Mark Button(HandShown hand, bool byPad) => hand switch
    {
        HandShown.Left => byPad ? Mark.TriggerLeft : Mark.MouseLeft,
        HandShown.Right => byPad ? Mark.TriggerRight : Mark.MouseRight,
        _ => Mark.None,
    };

    public static bool Takes(Sailor s) => s != null && !s.TieAt.HasValue && s.Carrying == 0 && (s.LookingAt != null || s.CouldHelp != null || s.LooseAt.HasValue && !s.LoosePuts || s.CouldBoard != null);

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

    public static Texture2D Texture(Mark m)
    {
        if (m == Mark.None) return null;
        if (made.TryGetValue(m, out var t) && t != null) return t;
        t = Draw(Strokes(m));
        made[m] = t;
        return t;
    }

    public static Texture2D Arrow()
    {
        if (arrow == null) arrow = Draw(new List<(Vector2 a, Vector2 b, float w)> { (new(-0.6f, -0.3f), new(0f, 0.4f), 0.13f), (new(0.6f, -0.3f), new(0f, 0.4f), 0.13f) });
        return arrow;
    }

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
            case Mark.Tiller:
                Line(-0.46f, -0.32f, 0.16f, 0.16f, 0.14f);
                Line(0.28f, 0.26f, 0.28f, 0.26f, 0.34f);
                break;
            case Mark.Oar:
                Line(-0.5f, 0.5f, 0.02f, -0.02f, 0.11f);
                Line(0.1f, -0.1f, 0.38f, -0.38f, 0.34f);
                break;
            case Mark.Rowing:
                Line(-0.12f, 0.46f, -0.3f, -0.08f, 0.1f);
                Line(-0.32f, -0.16f, -0.42f, -0.46f, 0.26f);
                Line(0.12f, 0.46f, 0.3f, -0.08f, 0.1f);
                Line(0.32f, -0.16f, 0.42f, -0.46f, 0.26f);
                break;
            case Mark.Halyard:
                Line(0f, -0.48f, 0f, 0.48f);
                ArrowHead(new Vector2(0f, 0.5f), new Vector2(0f, 0f));
                ArrowHead(new Vector2(0f, -0.5f), new Vector2(0f, 0f));
                break;
            case Mark.Sheet:
                Line(-0.48f, 0f, 0.48f, 0f);
                ArrowHead(new Vector2(0.5f, 0f), new Vector2(0f, 0f));
                ArrowHead(new Vector2(-0.5f, 0f), new Vector2(0f, 0f));
                break;
            case Mark.Anchor:
                Line(0f, 0.48f, 0f, 0.48f, 0.2f);
                Line(0f, 0.38f, 0f, -0.44f);
                Line(-0.22f, 0.24f, 0.22f, 0.24f);
                Line(-0.46f, -0.06f, -0.34f, -0.34f);
                Line(-0.34f, -0.34f, 0f, -0.46f);
                Line(0f, -0.46f, 0.34f, -0.34f);
                Line(0.34f, -0.34f, 0.46f, -0.06f);
                Line(-0.46f, -0.06f, -0.3f, -0.1f, 0.12f);
                Line(0.46f, -0.06f, 0.3f, -0.1f, 0.12f);
                break;
            case Mark.Bucket:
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
            case Mark.Hatch:
                Line(-0.42f, -0.42f, 0.42f, -0.42f);
                Line(0.42f, -0.42f, 0.42f, 0.42f);
                Line(0.42f, 0.42f, -0.42f, 0.42f);
                Line(-0.42f, 0.42f, -0.42f, -0.42f);
                Line(-0.42f, -0.14f, 0.42f, -0.14f, 0.12f);
                Line(-0.42f, 0.14f, 0.42f, 0.14f, 0.12f);
                break;
            case Mark.HarpoonGun:
                Line(0f, -0.48f, 0f, 0.46f, 0.1f);
                Line(-0.46f, 0.08f, 0f, 0.24f);
                Line(0f, 0.24f, 0.46f, 0.08f);
                Line(-0.46f, 0.08f, 0f, -0.16f);
                Line(0f, -0.16f, 0.46f, 0.08f);
                ArrowHead(new Vector2(0f, 0.5f), new Vector2(0f, 0f));
                break;
            case Mark.Mouse:
                Line(-0.26f, 0.14f, -0.26f, -0.2f, 0.08f);
                Line(0.26f, 0.14f, 0.26f, -0.2f, 0.08f);
                for (int i = 0; i < 12; i++)
                {
                    float a0 = i / 6f * Mathf.PI, a1 = (i + 1) / 6f * Mathf.PI, mid = i < 6 ? 0.14f : -0.2f;
                    Line(Mathf.Cos(a0) * 0.26f, mid + Mathf.Sin(a0) * 0.26f, Mathf.Cos(a1) * 0.26f, mid + Mathf.Sin(a1) * 0.26f, 0.08f);
                }
                Line(0f, 0.4f, 0f, 0.06f, 0.06f);
                Line(-0.26f, 0.06f, 0.26f, 0.06f, 0.06f);
                Line(-0.13f, 0.15f, -0.13f, 0.24f, 0.2f);
                break;
            case Mark.Spar:
                Line(-0.5f, 0f, 0.5f, 0f, 0.22f);
                break;
            case Mark.Horn:
                Line(-0.44f, 0.06f, 0.42f, 0.36f);
                Line(-0.44f, -0.06f, 0.42f, -0.36f);
                Line(0.42f, 0.36f, 0.42f, -0.36f);
                Line(-0.44f, 0.06f, -0.44f, -0.06f);
                break;
            case Mark.Side:
                Line(-0.45f, -0.38f, 0.45f, -0.38f);
                Line(0f, -0.22f, 0f, 0.46f);
                ArrowHead(new Vector2(0f, 0.48f), new Vector2(0f, 0f));
                break;
            case Mark.Hand:
                Line(0.02f, -0.22f, 0.02f, -0.22f, 0.4f);
                for (int i = 0; i < 4; i++) { float x = -0.2f + i * 0.14f; Line(x, -0.05f, x, 0.44f - Mathf.Abs(i - 1.5f) * 0.1f, 0.1f); }
                Line(-0.2f, -0.24f, -0.46f, 0.0f, 0.1f);
                break;
            case Mark.Painter:
                for (int i = 0; i < 10; i++)
                {
                    float a0 = (0.15f + i * 0.17f) * Mathf.PI, a1 = (0.15f + (i + 1) * 0.17f) * Mathf.PI;
                    Line(Mathf.Cos(a0) * 0.28f, 0.12f + Mathf.Sin(a0) * 0.28f, Mathf.Cos(a1) * 0.28f, 0.12f + Mathf.Sin(a1) * 0.28f, 0.12f);
                }
                Line(0.24f, -0.02f, 0.3f, -0.48f, 0.12f);
                break;
            case Mark.MouseLeft:
            case Mark.MouseRight:
            {
                float side = m == Mark.MouseLeft ? -1f : 1f;
                Line(-0.34f, 0.2f, -0.34f, -0.2f, 0.09f);
                Line(0.34f, 0.2f, 0.34f, -0.2f, 0.09f);
                for (int i = 0; i < 8; i++)
                {
                    float a0 = i / 8f * Mathf.PI, a1 = (i + 1) / 8f * Mathf.PI;
                    Line(Mathf.Cos(a0) * 0.34f, 0.2f + Mathf.Sin(a0) * 0.32f, Mathf.Cos(a1) * 0.34f, 0.2f + Mathf.Sin(a1) * 0.32f, 0.09f);
                    Line(Mathf.Cos(a0) * 0.34f, -0.2f - Mathf.Sin(a0) * 0.32f, Mathf.Cos(a1) * 0.34f, -0.2f - Mathf.Sin(a1) * 0.32f, 0.09f);
                }
                Line(-0.34f, 0.06f, 0.34f, 0.06f, 0.07f);
                Line(0f, 0.06f, 0f, 0.5f, 0.07f);
                Line(side * 0.17f, 0.2f, side * 0.17f, 0.27f, 0.32f);
                break;
            }
            case Mark.TriggerLeft:
            case Mark.TriggerRight:
            {
                float side = m == Mark.TriggerLeft ? -1f : 1f;
                Line(-0.36f, 0f, 0.36f, 0f, 0.09f);
                Line(-0.36f, 0f, -0.5f, -0.4f, 0.09f);
                Line(0.36f, 0f, 0.5f, -0.4f, 0.09f);
                Line(-0.5f, -0.4f, -0.22f, -0.22f, 0.09f);
                Line(0.5f, -0.4f, 0.22f, -0.22f, 0.09f);
                Line(-0.22f, -0.22f, 0.22f, -0.22f, 0.09f);
                Line(side * 0.32f, 0.2f, side * 0.32f, 0.36f, 0.3f);
                Line(-side * 0.42f, 0.16f, -side * 0.24f, 0.16f, 0.07f);
                break;
            }
            case Mark.Plus:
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
        t.Apply(false, false);
        return t;
    }
}
