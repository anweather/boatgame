using System.Collections.Generic;
using UnityEngine;
using static SaltParts;
using static SaltWalls;

// One wall of the white salt city as it is drawn: its two faces cut round its holes with their reveals, its cap and ends, the panes in its windows, the blocks that stand proud of it, and the stain and the crust of salt along its foot.
public sealed class SaltWallLaid
{
    readonly KitRecipe r;
    readonly Shape s;
    readonly Vector3 a, way, outward;
    readonly float length, y0, y1;
    readonly SaltWalling f;

    public SaltWallLaid(KitRecipe r, Vector3 a, Vector3 b, float y0, float y1, Vector3 outward, SaltWalling f)
    {
        this.r = r;
        this.a = a;
        this.y0 = y0;
        this.y1 = y1;
        this.outward = outward;
        this.f = f;
        s = new Shape(r);
        way = b - a;
        way.y = 0f;
        length = way.magnitude;
        way /= length;
    }

    public void Lay()
    {
        Side(true);
        Side(false);
        CapAndEnds();
        Panes();
        ProudBlocks();
        if (f.stain > 0f) Band(Rose, y0, f.stain, 0.014f, 3, 0.7f, GrownShown.Always);
        if (f.crust > 0f) Band(Pillar, y0, f.crust, 0.02f + f.crust * 0.6f, 5, 0.32f, GrownShown.Whole);
    }

    Vector3 Out(float u, float y) => new Vector3(a.x, 0f, a.z) + way * u + Vector3.up * y - outward * (f.batter * (y - y0));

    Vector3 In(float u, float y) => new Vector3(a.x, 0f, a.z) + way * u + Vector3.up * y - outward * f.thick;

    Vector3 Back(float u, float y) => In(u, y) + outward * NicheDeep;

    void Side(bool outer)
    {
        var cuts = new SortedSet<float> { 0f, length };
        foreach (var h in f.holes)
        {
            if (outer && h.kind == HoleKind.Niche) continue;
            int n = !h.Arched ? 1 : h.wide > 2.4f ? 12 : h.wide > 0.9f ? 8 : 4;
            for (int i = 0; i <= n; i++) cuts.Add(Mathf.Clamp(Mathf.Lerp(h.From, h.To, (float)i / n), 0f, length));
        }
        float u0 = -1f;
        foreach (float u1 in cuts)
        {
            if (u0 >= 0f && u1 - u0 > 1e-4f)
            {
                float m = (u0 + u1) * 0.5f;
                var over = f.holes.FindAll(h => m > h.From && m < h.To && !(outer && h.kind == HoleKind.Niche));
                over.Sort((p, q) => p.y.CompareTo(q.y));
                float ya = y0, yb = y0;
                void Solid(float ta, float tb)
                {
                    if (ta - ya < 1e-3f && tb - yb < 1e-3f) return;
                    if (outer) s.Quad(f.outside, Out(u0, ya), Out(u1, yb), Out(u1, tb), Out(u0, ta), outward);
                    else s.Quad(f.inside, In(u0, ya), In(u1, yb), In(u1, tb), In(u0, ta), -outward);
                }
                foreach (var h in over)
                {
                    Solid(Mathf.Max(y0, h.y), Mathf.Max(y0, h.y));
                    ya = Mathf.Min(y1, h.Top(u0));
                    yb = Mathf.Min(y1, h.Top(u1));
                    if (!outer) Reveal(h, u0, u1);
                }
                Solid(y1, y1);
            }
            u0 = u1;
        }
    }

    void Reveal(Hole h, float u0, float u1)
    {
        bool niche = h.kind == HoleKind.Niche;
        Vector3 Far(float u, float y) => niche ? Back(u, y) : Out(u, y);
        float ta = h.Top(u0), tb = h.Top(u1);
        s.Quad(f.reveal, In(u0, ta), In(u1, tb), Far(u1, tb), Far(u0, ta), Vector3.down);
        if (h.y > y0 + 0.01f) s.Quad(f.reveal, In(u0, h.y), In(u1, h.y), Far(u1, h.y), Far(u0, h.y), Vector3.up);
        if (niche) s.Quad(f.reveal, Back(u0, h.y), Back(u1, h.y), Back(u1, tb), Back(u0, ta), -outward);
        if (u0 < h.From + 0.001f) s.Quad(f.reveal, In(u0, h.y), Far(u0, h.y), Far(u0, ta), In(u0, ta), way);
        if (u1 > h.To - 0.001f) s.Quad(f.reveal, In(u1, h.y), Far(u1, h.y), Far(u1, tb), In(u1, tb), -way);
        if (h.kind != HoleKind.Pane) return;
        Vector3 P(float u, float y) => In(u, y) + outward * (f.thick * 0.55f);
        s.Quad(Gypsum, P(u0, h.y), P(u1, h.y), P(u1, tb), P(u0, ta), outward);
        s.Quad(Gypsum, P(u0, h.y) - outward * 0.02f, P(u1, h.y) - outward * 0.02f, P(u1, tb) - outward * 0.02f, P(u0, ta) - outward * 0.02f, -outward);
    }

    void CapAndEnds()
    {
        if (f.capped) s.Quad(f.cap, Out(0f, y1), Out(length, y1), In(length, y1), In(0f, y1), Vector3.up);
        if (f.ends)
        {
            s.Quad(f.outside, Out(0f, y0), Out(0f, y1), In(0f, y1), In(0f, y0), -way);
            s.Quad(f.outside, Out(length, y0), Out(length, y1), In(length, y1), In(length, y0), way);
        }
    }

    void Panes()
    {
        foreach (var h in f.holes)
        {
            if (h.kind != HoleKind.Pane) continue;
            var mid = In(h.mid, h.y + h.high * 0.5f) + outward * (f.thick * 0.55f);
            var half = new Vector3(Mathf.Abs(way.x) * h.wide * 0.5f + 0.03f, h.high * 0.5f, Mathf.Abs(way.z) * h.wide * 0.5f + 0.03f);
            r.Window(mid - half, mid + half);
            r.Glow(SolidShape.Box, CityLooks.Glow, mid, half * 1.84f, Quaternion.identity);
            var bars = new Shape(r, GrownShown.Whole);
            bars.Brick(GreyPalm, mid + outward * 0.02f, way, Vector3.up, outward, 0.03f, h.high, 0.02f);
            foreach (float at in new[] { -0.22f, 0.12f }) bars.Brick(GreyPalm, mid + Vector3.up * (at * h.high) + outward * 0.02f, way, Vector3.up, outward, h.wide, 0.03f, 0.02f);
        }
    }

    bool Clear(float u, float y, float wide, float high)
    {
        foreach (var h in f.holes)
            if (h.kind != HoleKind.Niche && u + wide * 0.5f > h.From - 0.1f && u - wide * 0.5f < h.To + 0.1f && y + high * 0.5f > h.y - 0.1f && y - high * 0.5f < h.y + h.high + 0.1f) return false;
        return u - wide * 0.5f > 0.02f && u + wide * 0.5f < length - 0.02f;
    }

    void ProudBlocks()
    {
        var near = new Shape(r, GrownShown.Whole);
        var upward = (Vector3.up - outward * f.batter).normalized;
        int blocks = Mathf.RoundToInt(length * (y1 - y0) * f.proud * 4f);
        for (int k = 0; k < blocks; k++)
        {
            float wide = 0.42f + 0.4f * U(f.seed, k, 8101), high = 0.3f, y = y0 + 0.15f + 0.3f * Mathf.Floor(U(f.seed, k, 8103) * (y1 - y0 - 0.3f) / 0.3f), u = U(f.seed, k, 8105) * length;
            if (!Clear(u, y, wide, high)) continue;
            string look = U(f.seed, k, 8107) < 0.45f ? Old : U(f.seed, k, 8107) < 0.8f ? Pillar : f.outside;
            near.Brick(look, Out(u, y), way, upward, outward, wide, high - 0.02f, 0.015f + 0.03f * U(f.seed, k, 8109));
        }
    }

    void Band(string look, float from, float reach, float proud, int salt, float step, GrownShown shown)
    {
        var band = new Shape(r, shown);
        float High(float u) => from + reach * (0.45f + 0.35f * TestGround.Noise(u * 1.1f + f.seed, salt, 8111) + 0.3f * TestGround.Hash(Mathf.RoundToInt(u / step), f.seed, salt));
        int n = Mathf.Max(1, Mathf.CeilToInt(length / step));
        for (int i = 0; i < n; i++)
        {
            float p = length * i / n, q = length * (i + 1f) / n, m = (p + q) * 0.5f;
            if (!Clear(m, from + 0.05f, q - p, 0.1f) && f.holes.Exists(h => h.kind != HoleKind.Niche && h.y < from + 0.3f && m > h.From - 0.05f && m < h.To + 0.05f)) continue;
            float hp = High(p), hq = High(q);
            band.Quad(look, Out(p, from) + outward * proud, Out(q, from) + outward * proud, Out(q, hq) + outward * 0.012f, Out(p, hp) + outward * 0.012f, outward);
        }
    }
}
