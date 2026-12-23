// One look of one pair of eyes: a small picture by angle, 92 degrees across and 60 up and down as the game's own view at 16 by 9 (Settings.FovDefault), a cell a degree and a quarter, each cell holding the thing it meets first and how far off: the ground of the islands near by marched over their heights, what stands on them, the far islands as low hills cut by the world's curve, the crew's own boat, its people, what a hand holds, and behind all of it the sea and the sky. Past where fog lets one see there is only fog.
using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class View
{
    public const int Wide = 74, High = 48;
    public const float Degree = 1.25f, NearTo = 30f, MiddleTo = 300f, MurkUnder = 600f;

    public readonly Thing[] things = new Thing[Wide * High];
    public readonly float[] far = new float[Wide * High];
    public readonly int[] isle = new int[Wide * High];
    readonly float[] rise = new float[High];

    public Vector2 at;
    public float up, see, aim, pitch;
    public bool foggy;
    public Thing sky;

    const float Rad = Mathf.Deg2Rad;

    public float AzimuthOf(int c) => aim + (c + 0.5f - Wide * 0.5f) * Degree;
    public float RiseOf(int r) => pitch + (High * 0.5f - r - 0.5f) * Degree;

    static float Turned(float a) => Mathf.Repeat(a + 180f, 360f) - 180f;

    public void Begin()
    {
        for (int r = 0; r < High; r++)
        {
            rise[r] = Mathf.Tan(Mathf.Clamp(RiseOf(r), -89f, 89f) * Rad);
            bool above = RiseOf(r) >= 0f;
            float d = above ? 1e6f : up / Mathf.Max(1e-4f, -rise[r]);
            for (int c = 0; c < Wide; c++)
            {
                int k = r * Wide + c;
                things[k] = above ? sky : Thing.Sea;
                far[k] = d;
                isle[k] = -1;
            }
        }
    }

    public void Land(Ground g, int key)
    {
        var eye = at - g.centre;
        if (eye.magnitude > g.half * 1.5f + 1800f) return;
        for (int c = 0; c < Wide; c++)
        {
            float a = AzimuthOf(c) * Rad;
            var way = new Vector2(Mathf.Sin(a), Mathf.Cos(a));
            int row = High - 1;
            float z = 0.6f, last = eye.magnitude + g.half * 1.5f;
            float closest = Mathf.Max(0f, eye.magnitude - g.half * 1.45f);
            z = Mathf.Max(z, closest);
            while (z < last && row >= 0)
            {
                var p = eye + way * z;
                if (Mathf.Abs(p.x) < g.half && Mathf.Abs(p.y) < g.half)
                {
                    float h = g.At(p);
                    if (h > 0f)
                    {
                        var thing = g.cover[g.Cell(p)];
                        float top = h;
                        if (z > 260f && g.wooded[g.Cell(p)])
                        {
                            top += g.biome == "palms" ? 7f : 12f;
                            thing = Thing.Tree;
                        }
                        float t = (top - up) / z;
                        while (row >= 0 && rise[row] <= t)
                        {
                            int k = row * Wide + c;
                            if (z <= far[k] * 1.02f)
                            {
                                things[k] = thing;
                                far[k] = z;
                                isle[k] = key;
                            }
                            row--;
                        }
                    }
                }
                z += Mathf.Max(g.step * 0.25f, z * 0.03f);
            }
            for (int r = 0; r < High; r++)
            {
                int k = r * Wide + c;
                if (things[k] != Thing.Sea || far[k] > last) continue;
                var p = eye + way * far[k];
                if (Mathf.Abs(p.x) >= g.half || Mathf.Abs(p.y) >= g.half || g.At(p) < -7f) continue;
                var under = g.cover[g.Cell(p)];
                things[k] = under == Thing.Reef ? Thing.Reef : Thing.Shallows;
                isle[k] = key;
            }
        }
        Stood(g, key, eye);
    }

    void Stood(Ground g, int key, Vector2 eye)
    {
        const float Look = 260f;
        int i0 = Mathf.FloorToInt((eye.x - Look) / Ground.Square), i1 = Mathf.FloorToInt((eye.x + Look) / Ground.Square), j0 = Mathf.FloorToInt((eye.y - Look) / Ground.Square), j1 = Mathf.FloorToInt((eye.y + Look) / Ground.Square);
        bool wide = g.town || g.home || g.peopled;
        if (wide)
        {
            foreach (var s in g.all)
                if (s.thing is Thing.TownHouse or Thing.HomeHut or Thing.CountryHome) Stand(s, eye, key);
        }
        for (int j = j0; j <= j1; j++)
            for (int i = i0; i <= i1; i++)
            {
                var middle = new Vector2((i + 0.5f) * Ground.Square, (j + 0.5f) * Ground.Square) - eye;
                if (middle.magnitude > 40f && Mathf.Abs(Turned(Mathf.Atan2(middle.x, middle.y) / Rad - aim)) > 46f + 23f / middle.magnitude / Rad) continue;
                var list = g.SquareOf(i, j);
                if (list == null) continue;
                foreach (var s in list)
                    if (!wide || s.thing is not (Thing.TownHouse or Thing.HomeHut or Thing.CountryHome)) Stand(s, eye, key);
            }
    }

    public void Stand(Standing s, Vector2 eye, int key)
    {
        var to = s.at - eye;
        float d = to.magnitude;
        if (d < 0.35f || d > Ground.SeenTo(s)) return;
        d = Mathf.Max(0.4f, d);
        float across = Mathf.Min(80f, Mathf.Atan(s.reach / d) / Rad), middle = Turned(Mathf.Atan2(to.x, to.y) / Rad - aim);
        if (Mathf.Abs(middle) - across > Wide * Degree * 0.5f) return;
        float foot = (s.foot - up) / d, head = (s.foot + s.high - up) / d, crown = s.stem > 0f ? (s.foot + s.stem - up) / d : foot;
        int c0 = Mathf.Max(0, Mathf.RoundToInt((middle - across) / Degree + Wide * 0.5f)), c1 = Mathf.Min(Wide - 1, Mathf.RoundToInt((middle + across) / Degree + Wide * 0.5f) - 1);
        int trunk = Mathf.Clamp(Mathf.FloorToInt(middle / Degree + Wide * 0.5f), 0, Wide - 1);
        bool thin = s.stem > 0f;
        for (int r = 0; r < High; r++)
        {
            if (rise[r] > head || rise[r] < foot) continue;
            bool leaves = rise[r] >= crown;
            int from = leaves ? c0 : trunk, to1 = leaves ? Mathf.Max(c1, c0) : trunk;
            for (int c = from; c <= to1 && c < Wide; c++)
            {
                int k = r * Wide + c;
                if (d > far[k] * 1.005f + 0.3f) continue;
                if (thin && leaves && ((c * 7 + r * 13 + (int)(d * 3f)) & 3) == 0) continue;
                things[k] = s.thing;
                far[k] = d;
                isle[k] = key;
            }
        }
    }

    public void FarIsle(Isle i, float curve)
    {
        var to = i.centre - at;
        float d = Mathf.Max(200f, to.magnitude), near = Mathf.Max(100f, d - i.land);
        if (near > see) return;
        float across = Mathf.Atan(i.land / d) / Rad, middle = Turned(Mathf.Atan2(to.x, to.y) / Rad - aim);
        if (Mathf.Abs(middle) - across > Wide * Degree * 0.5f) return;
        float dip = Mathf.Max(0f, near - Mathf.Sqrt(2f * curve * up));
        int c0 = Mathf.Max(0, Mathf.FloorToInt((middle - across) / Degree + Wide * 0.5f)), c1 = Mathf.Min(Wide - 1, Mathf.FloorToInt((middle + across) / Degree + Wide * 0.5f));
        for (int c = c0; c <= c1; c++)
        {
            float off = Mathf.Clamp01(Mathf.Abs((c + 0.5f - Wide * 0.5f) * Degree - middle) / Mathf.Max(across, 0.6f));
            float top = (i.peak * (1f - off * off) + 14f * (1f - off * 0.5f) - dip * dip / (2f * curve)) / near;
            if (top <= 0f) continue;
            float cells = Mathf.Atan(top) / Rad / Degree;
            for (int r = High - 1; r >= 0; r--)
            {
                float over = RiseOf(r) / Degree;
                if (over < 0f || over - 0.5f > cells) continue;
                int k = r * Wide + c;
                if (near > far[k]) continue;
                things[k] = Thing.FarIsland;
                far[k] = near;
                isle[k] = i.key;
            }
        }
    }

    public void Boat(BoatSeen b, Vector3 eye, float heading)
    {
        for (int c = 0; c < Wide; c++)
        {
            float a = (AzimuthOf(c) - heading) * Rad;
            for (int r = 0; r < High; r++)
            {
                float e = RiseOf(r) * Rad, flat = Mathf.Cos(e);
                float d = b.Meets(eye, new Vector3(Mathf.Sin(a) * flat, Mathf.Sin(e), Mathf.Cos(a) * flat), out var thing);
                int k = r * Wide + c;
                if (d >= far[k]) continue;
                things[k] = thing;
                far[k] = d;
                isle[k] = -1;
            }
        }
    }

    public void InHand(Thing thing, float wide, float high, float middle)
    {
        int c0 = Mathf.RoundToInt(Wide * (middle - wide * 0.5f)), c1 = Mathf.RoundToInt(Wide * (middle + wide * 0.5f));
        for (int r = Mathf.RoundToInt(High * (1f - high)); r < High; r++)
            for (int c = Mathf.Max(0, c0); c < Mathf.Min(Wide, c1); c++)
            {
                int k = r * Wide + c;
                things[k] = thing;
                far[k] = 0.6f;
                isle[k] = -1;
            }
    }

    public void Fogged()
    {
        for (int k = 0; k < things.Length; k++)
        {
            if (far[k] <= see) continue;
            if (foggy || see < MurkUnder) things[k] = Thing.Fog;
            else if (far[k] < 1e5f && things[k] != Thing.Sea) things[k] = sky;
        }
    }
}
