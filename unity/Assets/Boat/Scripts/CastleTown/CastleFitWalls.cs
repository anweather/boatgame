using System;
using System.Collections.Generic;
using UnityEngine;

// The walls, ceilings and windows of the castle town's rooms (#1824): panelling as at Haddon Hall, cloth hung in folds and gilt bands as in the king's chamber at Chambord, pictures woven from letters, painted joists as at Blois, coffers, and windows set in the thickness of the wall with a seat on either side. A gap is a door or a window a wall's fitting leaves free, by its middle along the room.
public readonly struct CastleGap
{
    public readonly int wall;
    public readonly float from, to, top;

    public CastleGap(int wall, float middle, float wide, float top) => (this.wall, from, to, this.top) = (wall, middle - wide * 0.5f, middle + wide * 0.5f, top);
}

public sealed partial class CastleFit
{
    public readonly List<CastleGap> gaps = new();

    const CastleMason.Side Hung = CastleMason.Side.Back, Footed = CastleMason.Side.Under;

    public void Runs(int wall, float low, Action<float, float> lay)
    {
        var cuts = new List<(float a, float b)>();
        foreach (var g in gaps)
        {
            if (g.wall != wall || g.top <= low) continue;
            float a = Along(wall, g.from), b = Along(wall, g.to);
            cuts.Add((Mathf.Min(a, b), Mathf.Max(a, b)));
        }
        cuts.Sort((a, b) => a.a.CompareTo(b.a));
        Before(wall, length =>
        {
            float at = 0f;
            foreach (var (a, b) in cuts)
            {
                if (a - at > 0.12f) lay(at, a);
                at = Mathf.Max(at, b);
            }
            if (length - at > 0.12f) lay(at, length);
        });
    }

    public void Sheet(float u0, float u1, float y0, float y1, float z = 0.02f) => m.Quad(P(u0, y0, z), P(u1, y0, z), P(u1, y1, z), P(u0, y1, z));

    public void Toward(Vector3 way, Vector3 a, Vector3 b, Vector3 c, Vector3 d)
    {
        if (Vector3.Dot(Vector3.Cross(c - a, d - b), way) < 0f) m.Quad(d, c, b, a);
        else m.Quad(a, b, c, d);
    }

    public void Toward(Vector3 way, Vector3 a, Vector3 b, Vector3 c)
    {
        if (Vector3.Dot(Vector3.Cross(b - a, c - a), way) < 0f) m.Three(c, b, a);
        else m.Three(a, b, c);
    }

    static readonly Vector3 Up = Vector3.up, Down = Vector3.down, Inward = Vector3.forward;

    public void Painted(int wall, float low, float high, CastleStuff stuff, Color32 tint) => Runs(wall, low + 0.01f, (a, b) =>
    {
        Use(stuff, tint);
        Sheet(a, b, low, high, 0.012f);
    });

    public void Over(int wall, float low, float high, CastleStuff stuff, Color32 tint)
    {
        foreach (var g in gaps)
        {
            if (g.wall != wall || g.top >= high) continue;
            Before(wall, _ =>
            {
                float a = Along(wall, g.from), b = Along(wall, g.to);
                Use(stuff, tint);
                Sheet(Mathf.Min(a, b), Mathf.Max(a, b), Mathf.Max(low, g.top), high, 0.012f);
            });
        }
    }

    public void Finish(float low, float high, CastleStuff stuff, Color32 tint, params int[] walls)
    {
        foreach (int w in walls)
        {
            Painted(w, low, high, stuff, tint);
            Over(w, low, high, stuff, tint);
        }
    }

    public void Panels(int wall, float high, Color32 tint, int rows = 3, float each = 0.62f) => Runs(wall, 0.5f, (a, b) =>
    {
        Soft(() =>
        {
            Wood(Shade(tint, 0.82f));
            Sheet(a, b, 0f, high, 0.025f);
            Wood(tint);
            m.Box(a, b, 0f, 0.2f, 0f, 0.075f, Footed | Hung);
            m.Box(a, b, high - 0.07f, high + 0.06f, 0f, 0.12f, Hung);
            m.Box(a, b, high - 0.17f, high - 0.07f, 0f, 0.07f, Hung | CastleMason.Side.Top);
            int many = Mathf.Max(1, Mathf.RoundToInt((b - a) / each));
            for (int k = 0; k <= many; k++)
            {
                float u = Mathf.Clamp(Mathf.Lerp(a, b, k / (float)many), a + 0.05f, b - 0.05f);
                m.Box(u - 0.05f, u + 0.05f, 0.2f, high - 0.17f, 0f, 0.058f, Footed | Hung | CastleMason.Side.Top);
            }
            for (int r = 1; r < rows; r++)
            {
                float y = Mathf.Lerp(0.2f, high - 0.17f, r / (float)rows);
                m.Box(a, b, y - 0.045f, y + 0.045f, 0f, 0.052f, Hung | CastleMason.Side.Ends);
            }
        });
    });

    public void Folds(float a, float b, float low, float high, Color32 tint, float deep = 0.05f, float each = 0.16f, float z = 0.07f)
    {
        Soft(() =>
        {
            Use(CastleStuff.Cloth, tint);
            int many = Mathf.Max(2, Mathf.RoundToInt((b - a) / each));
            Vector3 On(int k, float y) => P(Mathf.Lerp(a, b, k / (float)many), y, z + deep * Mathf.Sin(k * 1.9f) * (y > high - 0.01f ? 0.5f : 1f));
            Vector3 Way(int k) => (P(0f, 0f, 1f) - P(deep / each * Mathf.Cos(k * 1.9f) * 1.6f, 0f, 0f)).normalized;
            for (int k = 0; k < many; k++) m.Soft(On(k, low), On(k, high), On(k + 1, high), On(k + 1, low), Way(k), Way(k), Way(k + 1), Way(k + 1));
        });
    }

    public void Banded(int wall, float low, float high, Color32 cloth, float each = 1.5f) => Runs(wall, low + 0.1f, (a, b) =>
    {
        Folds(a, b, low, high, cloth, 0.012f, 0.4f, 0.045f);
        int many = Mathf.Max(1, Mathf.RoundToInt((b - a) / each));
        for (int k = 0; k < many; k++) Band(Mathf.Lerp(a, b, (k + 0.5f) / many), low, high, 0.21f);
    });

    void Band(float u, float low, float high, float half) => Soft(() =>
    {
        Use(CastleStuff.Cloth, new Color32(176, 138, 66, 255));
        Sheet(u - half, u + half, low, high, 0.075f);
        Use(CastleStuff.Cloth, new Color32(88, 40, 28, 255));
        for (float y = low + 0.3f; y < high - 0.2f; y += 0.42f)
        {
            Toward(Inward, P(u, y - 0.17f, 0.08f), P(u - half * 0.62f, y, 0.08f), P(u, y + 0.17f, 0.08f), P(u + half * 0.62f, y, 0.08f));
            foreach (float s in new[] { -1f, 1f }) Toward(Inward, P(u + s * half * 0.9f, y + 0.1f, 0.08f), P(u + s * half * 0.9f, y + 0.32f, 0.08f), P(u + s * half * 0.3f, y + 0.21f, 0.08f));
        }
        Use(CastleStuff.Cloth, new Color32(214, 178, 100, 255));
        for (float y = low + 0.3f; y < high - 0.2f; y += 0.42f) Toward(Inward, P(u, y - 0.08f, 0.085f), P(u - half * 0.28f, y, 0.085f), P(u, y + 0.08f, 0.085f), P(u + half * 0.28f, y, 0.085f));
    });

    public void Woven(float u, float low, float cell, string[] rows, Func<char, Color32> dye, bool rod = true, CastleStuff stuff = CastleStuff.Cloth, float z = 0.06f) => Soft(() =>
    {
        float high = low + rows.Length * cell, wide = rows[0].Length * cell, from = u - wide * 0.5f, small = cell / CastleStitch.Finer;
        foreach (var (x, y, w, h, c) in CastleStitch.Of(rows))
        {
            Use(stuff, dye(c));
            Sheet(from + wide - (x + w) * small, from + wide - x * small, high - (y + h) * small, high - y * small, z);
        }
        if (!rod) return;
        Wood(Walnut);
        m.Beam(P(from - 0.15f, high + 0.03f, z), P(from + wide + 0.15f, high + 0.03f, z), 0.06f, 0.06f);
        Use(CastleStuff.Gilt, Gold);
        foreach (float x in new[] { from - 0.19f, from + wide + 0.19f }) m.Drum(x, z, 0.05f, 0.05f, high - 0.02f, high + 0.08f, 6);
    });

    public void Joists(float at, bool alongU, float each, float deep, Color32 main, Color32 between, bool painted = false)
    {
        Soft(() =>
        {
            Wood(between);
            Toward(Down, P(0f, at, 0f), P(U, at, 0f), P(U, at, V), P(0f, at, V));
            float run = alongU ? V : U, wide = alongU ? U : V;
            int many = Mathf.RoundToInt(run / each), beams = Mathf.Max(1, Mathf.RoundToInt(wide / 4.2f));
            for (int k = 0; k < many; k++)
            {
                float c = (k + 0.5f) * run / many;
                Use(CastleStuff.Timber, painted ? k % 2 == 0 ? new Color32(122, 44, 36, 255) : new Color32(52, 74, 96, 255) : main);
                if (alongU) m.Box(0f, U, at - deep * 0.5f, at, c - 0.06f, c + 0.06f, CastleMason.Side.Top | CastleMason.Side.Ends);
                else m.Box(c - 0.06f, c + 0.06f, at - deep * 0.5f, at, 0f, V, CastleMason.Side.Top | CastleMason.Side.Back | CastleMason.Side.Front);
            }
            for (int k = 1; k < beams; k++)
            {
                float c = k * wide / beams;
                Use(CastleStuff.Timber, painted ? new Color32(96, 66, 42, 255) : main);
                if (alongU) m.Box(c - 0.16f, c + 0.16f, at - deep, at, 0f, V, CastleMason.Side.Top | CastleMason.Side.Back | CastleMason.Side.Front);
                else m.Box(0f, U, at - deep, at, c - 0.16f, c + 0.16f, CastleMason.Side.Top | CastleMason.Side.Ends);
                if (!painted) continue;
                Use(CastleStuff.Gilt, new Color32(178, 142, 72, 255));
                for (float t = 0.3f; t < run; t += 0.6f)
                    if (alongU) m.Box(c - 0.1f, c + 0.1f, at - deep - 0.006f, at - deep, t, t + 0.2f, CastleMason.Side.Top);
                    else m.Box(t, t + 0.2f, at - deep - 0.006f, at - deep, c - 0.1f, c + 0.1f, CastleMason.Side.Top);
            }
        });
    }

    public void Coffers(float at, int across, int deep, Color32 frame, Color32 field, Color32 boss)
    {
        Soft(() =>
        {
            Wood(field);
            Toward(Down, P(0f, at, 0f), P(U, at, 0f), P(U, at, V), P(0f, at, V));
            Wood(frame);
            for (int k = 0; k <= across; k++) m.Box(k * U / across - 0.12f, k * U / across + 0.12f, at - 0.24f, at, 0f, V, CastleMason.Side.Top | CastleMason.Side.Back | CastleMason.Side.Front);
            for (int k = 0; k <= deep; k++) m.Box(0f, U, at - 0.24f, at, k * V / deep - 0.12f, k * V / deep + 0.12f, CastleMason.Side.Top | CastleMason.Side.Ends);
            Use(CastleStuff.Gilt, boss);
            for (int i = 0; i < across; i++)
                for (int j = 0; j < deep; j++) m.Drum((i + 0.5f) * U / across, (j + 0.5f) * V / deep, 0.07f, 0.24f, at - 0.1f, at - 0.01f, 8, 0f, false, true);
        });
    }

    public const float Lining = 1.05f, PaneBack = 0.94f;

    public void Window(float from, float to, float paneFrom, float paneTo, float sill, float head, Func<int, int, Color32> glass, int across = 6, bool seats = true)
    {
        gaps.Add(new CastleGap(1, (from + to) * 0.5f, to - from, head));
        room.panes.Add(new CastlePane { at = m.At(U + PaneBack - 0.05f, (sill + head) * 0.5f, (paneFrom + paneTo) * 0.5f), across = (m.At(0f, 0f, 1f) - m.At(0f, 0f, 0f)) * ((paneTo - paneFrom) * 0.5f), along = Vector3.up * ((head - sill) * 0.5f) });
        Before(1, _ =>
        {
            Use(CastleStuff.Ashlar, new Color32(216, 206, 184, 255));
            Toward(Vector3.right, P(from, 0f, 0f), P(paneFrom, 0f, -PaneBack), P(paneFrom, head, -PaneBack), P(from, head, 0f));
            Toward(Vector3.left, P(to, 0f, 0f), P(to, head, 0f), P(paneTo, head, -PaneBack), P(paneTo, 0f, -PaneBack));
            Toward(Down, P(from, head, 0f), P(paneFrom, head, -PaneBack), P(paneTo, head, -PaneBack), P(to, head, 0f));
            Toward(Inward, P(paneFrom, 0f, -PaneBack), P(paneFrom, sill, -PaneBack), P(paneTo, sill, -PaneBack), P(paneTo, 0f, -PaneBack));
            Use(CastleStuff.Flags, PaleStone);
            Toward(Up, P(from, 0.012f, 0f), P(to, 0.012f, 0f), P(paneTo, 0.012f, -PaneBack), P(paneFrom, 0.012f, -PaneBack));
            Glazed(paneFrom, paneTo, sill, head, glass, across);
            if (!seats) return;
            for (int s = -1; s <= 1; s += 2)
            {
                float wall = s < 0 ? from : to, inner = wall - s * 0.46f;
                Use(CastleStuff.Ashlar, new Color32(222, 212, 192, 255));
                m.Box(Mathf.Min(wall, inner), Mathf.Max(wall, inner), 0f, 0.42f, -PaneBack + 0.04f, -0.03f, Footed);
                Soft(() =>
                {
                    Use(CastleStuff.Cloth, Dyes[(room.number + (int)from) % 4]);
                    m.Box(Mathf.Min(wall, inner) + 0.03f, Mathf.Max(wall, inner) - 0.03f, 0.42f, 0.5f, -PaneBack + 0.07f, -0.06f, Footed);
                });
            }
        });
    }

    void Glazed(float from, float to, float sill, float head, Func<int, int, Color32> glass, int across, float deep = PaneBack) => Soft(() =>
    {
        Use(CastleStuff.Iron, new Color32(26, 30, 40, 255));
        Toward(Inward, P(from, sill, -deep + 0.01f), P(from, head, -deep + 0.01f), P(to, head, -deep + 0.01f), P(to, sill, -deep + 0.01f));
        int up = Mathf.Max(3, Mathf.RoundToInt((head - sill) / ((to - from) / across) / 1.35f));
        for (int j = 0; j < up; j++)
            for (int i = 0; i < across; i++)
            {
                m.Use(CastleStuff.Lamp, glass(i, j), CastleSeen.Day);
                float a = Mathf.Lerp(from, to, i / (float)across) + 0.012f, b = Mathf.Lerp(from, to, (i + 1f) / across) - 0.012f, c = Mathf.Lerp(sill, head, j / (float)up) + 0.012f, d = Mathf.Lerp(sill, head, (j + 1f) / up) - 0.012f;
                Toward(Inward, P(a, c, -deep + 0.02f), P(a, d, -deep + 0.02f), P(b, d, -deep + 0.02f), P(b, c, -deep + 0.02f));
            }
        Use(CastleStuff.Ashlar, new Color32(214, 204, 182, 255));
        float mid = (from + to) * 0.5f, bar = Mathf.Lerp(sill, head, 0.62f);
        m.Box(mid - 0.055f, mid + 0.055f, sill, head, -deep, -deep + 0.1f, Footed | Hung | CastleMason.Side.Top);
        m.Box(from, to, bar - 0.055f, bar + 0.055f, -deep, -deep + 0.1f, Hung | CastleMason.Side.Ends);
    });

    public void Pane(int wall, float middle, float wide, float sill, float high, float deep = 0.3f, bool glass = true)
    {
        gaps.Add(new CastleGap(wall, middle, wide, sill + high));
        Before(wall, _ =>
        {
            float c = Along(wall, middle), half = wide * 0.5f;
            room.panes.Add(new CastlePane { at = m.At(c, sill + high * 0.5f, 0.05f - deep), across = (m.At(1f, 0f, 0f) - m.At(0f, 0f, 0f)) * half, along = Vector3.up * (high * 0.5f) });
            if (glass) Glazed(c - half, c + half, sill, sill + high, Clear, 5, deep);
        });
    }

    public Color32 Clear(int i, int j) => Shade(Color.Lerp(new Color32(176, 188, 176, 255), new Color32(196, 212, 224, 255), Mathf.Clamp01(j / 9f)), 0.86f + 0.2f * Dice(i * 7 + j, 71));

    public void Lined(float high, CastleStuff stuff, Color32 tint)
    {
        Runs(1, 0.01f, (a, b) =>
        {
            Use(stuff, tint);
            Sheet(a, b, 0f, high, 0f);
        });
        Over(1, 0f, high, stuff, tint);
    }

    public void Drapes(int wall, float middle, float wide, float high, Color32 tint, float low = 0.03f, float open = 0.34f) => Before(wall, _ =>
    {
        float c = Along(wall, middle), h = wide * 0.5f + 0.12f, w = wide * open;
        Folds(c - h, c - h + w, low, high, tint, 0.05f, 0.09f, 0.16f);
        Folds(c + h - w, c + h, low, high, tint, 0.05f, 0.09f, 0.16f);
        Soft(() =>
        {
            Use(CastleStuff.Iron, Black);
            m.Beam(P(c - h - 0.1f, high + 0.02f, 0.16f), P(c + h + 0.1f, high + 0.02f, 0.16f), 0.035f, 0.035f);
        });
    });

    public void Doorway(int wall, float middle, float wide, float high, Color32 leaf, int hinge = -1) => Before(wall, _ =>
    {
        float c = Along(wall, middle), h = wide * 0.5f;
        Soft(() =>
        {
            Use(CastleStuff.Ashlar, new Color32(222, 212, 192, 255));
            for (int s = -1; s <= 1; s += 2) m.Box(s < 0 ? c - h - 0.2f : c + h, s < 0 ? c - h : c + h + 0.2f, 0f, high, 0f, 0.13f, Footed | Hung | CastleMason.Side.Top);
            m.Box(c - h - 0.28f, c + h + 0.28f, high, high + 0.24f, 0f, 0.18f, Hung);
            In(c + hinge * (h + 0.05f), 0f, 0.14f, hinge * 12f, () =>
            {
                float w = wide * 0.94f, a = hinge < 0 ? -w : 0f;
                Wood(leaf);
                m.Box(a, a + w, 0.03f, high - 0.05f, 0f, 0.07f);
                Use(CastleStuff.Iron, Black);
                foreach (float y in new[] { 0.4f, high * 0.55f, high - 0.5f }) m.Box(a + 0.05f, a + w - 0.12f, y, y + 0.07f, 0.07f, 0.085f, Hung);
                m.Drum(a + (hinge < 0 ? 0.1f : w - 0.1f), 0.1f, 0.05f, 0.05f, 1f, 1.1f, 6);
            });
        });
    });
}
