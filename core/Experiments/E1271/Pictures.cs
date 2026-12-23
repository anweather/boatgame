// Draws one alarm three ways side by side: from above and from the side, each bird an arrow coloured by the way it flies with a second of its path behind it, the hawk in red and the island's own ground cut through the roost; and as from a deck 240 m from the roost, each bird with the game's own wings (BirdShape's cut, drawn 1.7 times life size), banked as Birds banks it. A guide to the shapes and the motion, not the game's light.
using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public static class Pictures
{
    public const float PixelsAMetre = 2.8f, DeckAway = 240f, DeckEye = 3f, FieldOfView = 60f, From = -1f, To = 20f;
    public const int PanelW = 364, TopH = 320, SideH = 150, DeckH = 190, Pad = 8, Head = 24, ScreenHigh = 1080, Birds = 40, StoopShown = 100;

    static readonly Vector3 Sun = new Vector3(-0.95f, 0.28f, -0.12f).normalized;
    static readonly Vector3 HawkColour = new(255f, 70f, 50f);

    static Vector3 roost, middle, eye;
    static IslandPlan island;

    static void Fill(Png png, int x0, int y0, int w, int h, byte r, byte g, byte b)
    {
        for (int y = y0; y < y0 + h; y++)
            for (int x = x0; x < x0 + w; x++) png.Set(x, y, r, g, b);
    }

    readonly struct Panel
    {
        public readonly Png png;
        public readonly int x, y, w, h;

        public Panel(Png png, int x, int y, int w, int h)
        {
            this.png = png;
            this.x = x;
            this.y = y;
            this.w = w;
            this.h = h;
        }

        public void Blend(int px, int py, Vector3 c, float a)
        {
            if (px < 0 || py < 0 || px >= w || py >= h || a <= 0f) return;
            var now = Vector3.Lerp(png.Get(x + px, y + py), c, a);
            png.Set(x + px, y + py, (byte)now.x, (byte)now.y, (byte)now.z);
        }

        public void Triangle(Vector2 a, Vector2 b, Vector2 c, Vector3 colour)
        {
            int x0 = Mathf.FloorToInt(Mathf.Min(a.x, Mathf.Min(b.x, c.x))), x1 = Mathf.CeilToInt(Mathf.Max(a.x, Mathf.Max(b.x, c.x)));
            int y0 = Mathf.FloorToInt(Mathf.Min(a.y, Mathf.Min(b.y, c.y))), y1 = Mathf.CeilToInt(Mathf.Max(a.y, Mathf.Max(b.y, c.y)));
            float area = (b.x - a.x) * (c.y - a.y) - (b.y - a.y) * (c.x - a.x);
            if (x1 < 0 || y1 < 0 || x0 >= w || y0 >= h || Mathf.Abs(area) < 1e-6f) return;
            const int N = 4;
            for (int py = Math.Max(y0, 0); py < Math.Min(y1, h); py++)
                for (int px = Math.Max(x0, 0); px < Math.Min(x1, w); px++)
                {
                    int inside = 0;
                    for (int k = 0; k < N * N; k++)
                    {
                        float qx = px + (k % N + 0.5f) / N, qy = py + (k / N + 0.5f) / N;
                        float u = ((b.x - qx) * (c.y - qy) - (b.y - qy) * (c.x - qx)) / area;
                        float v = ((c.x - qx) * (a.y - qy) - (c.y - qy) * (a.x - qx)) / area;
                        if (u >= 0f && v >= 0f && u + v <= 1f) inside++;
                    }
                    Blend(px, py, colour, inside / (float)(N * N));
                }
        }

        public void Line(Vector2 a, Vector2 b, Vector3 colour, float alpha)
        {
            var d = b - a;
            int steps = Math.Max(Mathf.CeilToInt(Mathf.Max(Mathf.Abs(d.x), Mathf.Abs(d.y))), 1);
            if (steps > 300) return;
            for (int k = 0; k < steps; k++) Blend(Mathf.FloorToInt(a.x + d.x * k / steps), Mathf.FloorToInt(a.y + d.y * k / steps), colour, alpha);
        }
    }

    static Vector3 WayColour(Vector3 going)
    {
        float turn = Mathf.Repeat(Mathf.Atan2(going.x, going.z) / (Mathf.PI * 2f), 1f) * 6f, part = turn - Mathf.Floor(turn);
        var c = (int)turn switch
        {
            0 => new Vector3(1f, part, 0f),
            1 => new Vector3(1f - part, 1f, 0f),
            2 => new Vector3(0f, 1f, part),
            3 => new Vector3(0f, 1f - part, 1f),
            4 => new Vector3(part, 0f, 1f),
            _ => new Vector3(1f, 0f, 1f - part),
        };
        return (c * 0.72f + Vector3.one * 0.28f) * 255f;
    }

    static float Ground(float x, float z) => Mathf.Max(island.Height(new Vector2(x, z)), 0f);

    static void Above(Panel panel, List<Shot> shots, int k)
    {
        Fill(panel.png, panel.x, panel.y, panel.w, panel.h, 20, 25, 34);
        for (int py = 0; py < panel.h; py += 2)
            for (int px = 0; px < panel.w; px += 2)
                if (island.Height(new Vector2(middle.x + (px - panel.w / 2f) / PixelsAMetre, middle.z - (py - panel.h / 2f) / PixelsAMetre)) > 0f) Fill(panel.png, panel.x + px, panel.y + py, 2, 2, 27, 35, 38);
        Birds2(panel, shots, k, p => new Vector2(panel.w / 2f + (p.x - middle.x) * PixelsAMetre, panel.h / 2f - (p.z - middle.z) * PixelsAMetre), v => new Vector2(v.x, -v.z));
    }

    static void Side(Panel panel, List<Shot> shots, int k)
    {
        Fill(panel.png, panel.x, panel.y, panel.w, panel.h, 20, 25, 34);
        float level = panel.h - 14f;
        for (int px = 0; px < panel.w; px++)
        {
            float ground = Ground(middle.x + (px - panel.w / 2f) / PixelsAMetre, roost.z);
            int top = (int)(level - ground * PixelsAMetre);
            if (ground > 0f) Fill(panel.png, panel.x + px, panel.y + Math.Max(top, 0), 1, panel.h - Math.Max(top, 0), 45, 58, 48);
            else Fill(panel.png, panel.x + px, panel.y + (int)level, 1, panel.h - (int)level, 26, 46, 66);
        }
        Birds2(panel, shots, k, p => new Vector2(panel.w / 2f + (p.x - middle.x) * PixelsAMetre, level - p.y * PixelsAMetre), v => new Vector2(v.x, -v.y));
    }

    static void Birds2(Panel panel, List<Shot> shots, int k, Func<Vector3, Vector2> to, Func<Vector3, Vector2> way)
    {
        const int Trail = 30;
        var shot = shots[k];
        for (int t = Math.Max(1, k - Trail); t <= k; t++)
        {
            float fade = 0.5f * (t - k + Trail) / Trail;
            for (int i = 0; i < shot.at.Length; i++)
                if (shots[t].up[i] && shots[t - 1].up[i]) panel.Line(to(shots[t - 1].at[i]), to(shots[t].at[i]), WayColour(shots[t].going[i]), fade);
            panel.Line(to(shots[t - 1].hawk), to(shots[t].hawk), HawkColour, fade * 1.4f);
        }
        for (int i = 0; i < shot.at.Length; i++)
        {
            var p = to(shot.at[i]);
            if (shot.up[i]) Arrow(panel, p, way(shot.going[i]), 5f, WayColour(shot.going[i]));
            else if (shot.sits[i]) panel.Triangle(p + new Vector2(-2f, 1f), p + new Vector2(2f, 1f), p + new Vector2(0f, -2.5f), new Vector3(170f, 175f, 185f));
        }
        Arrow(panel, to(shot.hawk), way(shot.hawkGoing), 9f, HawkColour);
        Fill(panel.png, panel.x + 8, panel.y + 18, (int)(20f * PixelsAMetre), 2, 210, 210, 210);
        Font.Write(panel.png, panel.x + 8, panel.y + 6, "20 M", 2, 210, 210, 210);
    }

    static void Arrow(Panel panel, Vector2 p, Vector2 going, float size, Vector3 colour)
    {
        float speed = going.magnitude, shown = size * Mathf.Clamp(speed / 8f, 0.45f, 1f);
        var d = speed > 0.3f ? going / speed : new Vector2(0f, -1f);
        var side = new Vector2(-d.y, d.x);
        panel.Triangle(p + d * shown, p - d * (shown * 0.6f) + side * (size * 0.5f), p - d * (shown * 0.6f) - side * (size * 0.5f), colour);
    }

    static readonly Vector3[] Wing =
    {
        new(0.03f, 0.01f, 0.1f), new(0.26f, 0.01f, 0.12f), new(0.03f, 0.01f, -0.03f),
        new(0.03f, 0.01f, -0.03f), new(0.26f, 0.01f, 0.12f), new(0.26f, 0.01f, 0.016f),
        new(0.26f, 0.01f, 0.12f), new(0.5f, 0.01f, -0.019f), new(0.26f, 0.01f, 0.016f),
    };

    static readonly Vector3[] Body =
    {
        new(0f, 0f, 0.22f), new(0.045f, 0f, 0.05f), new(0f, 0f, -0.185f),
        new(0f, 0f, 0.22f), new(0f, 0f, -0.185f), new(-0.045f, 0f, 0.05f),
        new(0f, 0f, 0.22f), new(0f, 0.045f, 0.05f), new(0f, 0f, -0.185f),
        new(0.02f, 0f, -0.132f), new(0.045f, 0f, -0.262f), new(0f, 0f, -0.177f),
        new(-0.02f, 0f, -0.132f), new(0f, 0f, -0.177f), new(-0.045f, 0f, -0.262f),
    };

    static void Bird(Panel panel, Func<Vector3, Vector2> to, Vector3 at, Vector3 going, Vector3 push, float beat, BirdKind kind, float folded)
    {
        var ahead = going.sqrMagnitude > 1f ? going.normalized : Vector3.right;
        var right = Vector3.Cross(Vector3.up, ahead).normalized;
        var up = Vector3.Cross(ahead, right);
        float bank = Mathf.Clamp(Vector3.Dot(push, right) * -0.05f, -0.9f, 0.9f), span = kind.span * 1.7f;
        var r = right * Mathf.Cos(bank) + up * Mathf.Sin(bank);
        var u = up * Mathf.Cos(bank) - right * Mathf.Sin(bank);
        void Faces(Vector3[] mesh, float flip, bool wing)
        {
            Vector3 World(Vector3 v)
            {
                float along = Mathf.Abs(v.x), lift = wing ? Mathf.Sin(beat - along * 1.8f) * 0.62f * (1f - folded) : 0f;
                float x = v.x * flip * (wing ? Mathf.Lerp(1f, 0.16f, folded * Mathf.Clamp01(along * 6f)) : 1f);
                return at + (r * x + u * (v.y + along * lift) + ahead * v.z) * span;
            }
            for (int k = 0; k < mesh.Length; k += 3)
            {
                Vector3 a = World(mesh[k]), b = World(mesh[k + 1]), c = World(mesh[k + 2]);
                var normal = Vector3.Cross(b - a, c - a).normalized;
                if (Vector3.Dot(normal, eye - a) < 0f) normal = -normal;
                var paint = Vector3.Dot(normal, u) > 0f ? kind.top : kind.under;
                float lit = (0.74f + 0.4f * Mathf.Clamp01(Vector3.Dot(normal, Sun))) * 255f;
                panel.Triangle(to(a), to(b), to(c), Vector3.Min(new Vector3(paint.r, paint.g, paint.b) * lit, Vector3.one * 255f));
            }
        }
        Faces(Wing, 1f, true);
        Faces(Wing, -1f, true);
        Faces(Body, 1f, false);
    }

    static float[] skyline;

    static void Deck(Panel panel, Shot shot)
    {
        float focal = ScreenHigh / 2f / Mathf.Tan(FieldOfView * 0.5f * Mathf.Deg2Rad), sea = panel.h - 8f;
        eye = new Vector3(roost.x - DeckAway, DeckEye, middle.z);
        Vector2 To(Vector3 p)
        {
            var d = p - eye;
            float z = Mathf.Max(d.x, 1f);
            return new Vector2(panel.w / 2f - d.z / z * focal, sea - d.y / z * focal);
        }
        if (skyline == null)
        {
            skyline = new float[panel.w];
            for (int px = 0; px < panel.w; px++)
                for (float z = 120f; z < 560f; z += 6f)
                    skyline[px] = Mathf.Max(skyline[px], (Ground(eye.x + z, eye.z - (px - panel.w / 2f) / focal * z) - eye.y) / z * focal);
        }
        for (int px = 0; px < panel.w; px++)
            for (int py = 0; py < panel.h; py++)
            {
                var c = py > sea ? new Vector3(44f, 84f, 118f) : py > sea - skyline[px] ? new Vector3(62f, 88f, 58f) : Vector3.Lerp(new Vector3(84f, 124f, 176f), new Vector3(142f, 176f, 206f), py / (float)panel.h);
                panel.png.Set(panel.x + px, panel.y + py, (byte)c.x, (byte)c.y, (byte)c.z);
            }
        for (int i = 0; i < shot.at.Length; i++)
            if (shot.up[i]) Bird(panel, To, shot.at[i], shot.going[i], shot.push[i], shot.s * 26f * (0.85f + 0.03f * (i * 37 % 10)), BirdKind.Tern, 0f);
        Bird(panel, To, shot.hawk, shot.hawkGoing, Vector3.zero, shot.s * 9f, BirdKind.Hawk, 0.4f);
    }

    static List<(string name, List<Shot> shots)> Three()
    {
        var c = Roost.Of(Program.Terns(), Birds);
        double stoop = Program.Stoop(c, StoopShown);
        roost = c.roost;
        island = c.island;
        middle = roost + new Vector3(roost.x - island.centre.x, 0f, roost.z - island.centre.y).normalized * 16f;
        return new()
        {
            ("TODAY", Film.Of(new Roost(c, Steered.Today), stoop, From, To)),
            ("NEAREST SEVEN", Film.Of(new Roost(c, Steered.NearestSeven, Table.Seven), stoop, From, To)),
            ("ONE LAP", Film.Of(new Roost(c, Steered.OneLap), stoop, From, To)),
        };
    }

    static int At(float s) => (int)Math.Round((s - From) / (Program.Dt * Film.Every));

    static Png Blank(int columns, int high)
    {
        var png = new Png(Pad + columns * (PanelW + Pad), high);
        Fill(png, 0, 0, png.width, png.height, 8, 10, 14);
        return png;
    }

    static void Heads(Png png, List<(string name, List<Shot> shots)> runs)
    {
        for (int c = 0; c < runs.Count; c++) Font.Write(png, Pad + c * (PanelW + Pad), 7, runs[c].name, 2, 235, 235, 235);
    }

    public static void Sheets(string folder)
    {
        var runs = Three();
        var times = new[] { 3.5f, 5f, 6.5f, 8f, 11f, 15f };
        var above = Blank(runs.Count, Head + times.Length * (TopH + Pad));
        Heads(above, runs);
        for (int t = 0; t < times.Length; t++)
            for (int c = 0; c < runs.Count; c++)
            {
                var panel = new Panel(above, Pad + c * (PanelW + Pad), Head + t * (TopH + Pad), PanelW, TopH);
                Above(panel, runs[c].shots, At(times[t]));
                Font.Write(above, panel.x + panel.w - 70, panel.y + 6, $"{times[t],4:0.0} S", 2, 255, 210, 90);
            }
        above.Save(Path.Combine(folder, "from-above.png"));
        var few = new[] { 3.5f, 5f, 8f };
        var side = Blank(runs.Count, Head + few.Length * (SideH + DeckH + 2 * Pad));
        Heads(side, runs);
        for (int t = 0; t < few.Length; t++)
            for (int c = 0; c < runs.Count; c++)
            {
                int x = Pad + c * (PanelW + Pad), y = Head + t * (SideH + DeckH + 2 * Pad);
                Side(new Panel(side, x, y, PanelW, SideH), runs[c].shots, At(few[t]));
                Font.Write(side, x + PanelW - 70, y + 6, $"{few[t],4:0.0} S", 2, 255, 210, 90);
                Deck(new Panel(side, x, y + SideH + Pad, PanelW, DeckH), runs[c].shots[At(few[t])]);
            }
        side.Save(Path.Combine(folder, "from-the-side-and-a-deck.png"));
    }

    public static void Frames(string folder)
    {
        Directory.CreateDirectory(folder);
        var runs = Three();
        for (int k = 0; k < runs[0].shots.Count; k++)
        {
            var png = Blank(runs.Count, Head + TopH + SideH + DeckH + 3 * Pad);
            Heads(png, runs);
            Font.Write(png, png.width - 74, 7, $"{runs[0].shots[k].s,5:0.0} S", 2, 255, 210, 90);
            for (int c = 0; c < runs.Count; c++)
            {
                int x = Pad + c * (PanelW + Pad);
                Above(new Panel(png, x, Head, PanelW, TopH), runs[c].shots, k);
                Side(new Panel(png, x, Head + TopH + Pad, PanelW, SideH), runs[c].shots, k);
                Deck(new Panel(png, x, Head + TopH + SideH + 2 * Pad, PanelW, DeckH), runs[c].shots[k]);
            }
            png.Save(Path.Combine(folder, $"f{k:000}.png"));
        }
    }
}
