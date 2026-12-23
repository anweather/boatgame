using System;
using UnityEngine;

// What lies in a street of ships, as paintings: the boards of a raft laid across the way, pale down the middle where feet go (across it a painting is the whole street wide, along it Boards of them, then again); a cask's staves in their hoops, its heads over them; a row of lit panes in their frames, one a repeat; and a rope, three strands turned round each other, tarred and pale by turns, the shadow under it along its lower edge.
public static class StreetPaint
{
    public const int Across = 32;
    public const float Board = 0.29f, SideTo = 0.8f;
    public const int Staves = 12;

    static float U(int a, int b, int salt) => 0.5f + 0.5f * KitNoise.Hash(a, b, salt);

    static Color Times(Color c, float by) => new(c.r * by, c.g * by, c.b * by, 1f);

    public static float Along(float metres) => metres / (Across * Board);

    readonly struct Laid
    {
        public readonly Color side, middle;
        public readonly float from, to, skew;

        public Laid(int k)
        {
            float u = U(k, 0, 9441), own = 0.92f + 0.16f * U(k, 1, 9441);
            string look = u < 0.05f ? RigShapes.Fresh : u < 0.36f ? RigShapes.OldPlank : u < 0.42f ? RigShapes.OldTar : RigShapes.Plank;
            side = Times(KitMesh.ColourOf(look), own);
            middle = look is RigShapes.Fresh or RigShapes.OldTar ? side : Times(KitMesh.ColourOf(look == RigShapes.OldPlank ? RigShapes.Plank : CityLooks.TroddenPlank), own);
            from = 0.5f - 0.29f * (0.6f + 0.4f * U(k, 2, 9441));
            to = 0.5f + 0.29f * (0.6f + 0.4f * U(k, 3, 9441));
            skew = 0.05f * (U(k, 4, 9441) - 0.5f);
        }
    }

    public static KitPainting Boards(string name)
    {
        var boards = new Lazy<Laid[]>(() =>
        {
            var all = new Laid[Across];
            for (int k = 0; k < Across; k++) all[k] = new Laid(k);
            return all;
        });
        var dark = new Lazy<Color>(() => Times(KitMesh.ColourOf(RigShapes.Tar), 0.6f));
        Color At(float u, float v)
        {
            float along = v * Across;
            int k = Mathf.Min((int)along, Across - 1);
            var b = boards.Value[k];
            float f = along - k + b.skew * (u - 0.5f), off = Mathf.Min(f, 1f - f) * Board;
            float grain = HullPaint.Woven(u * 24f, v * 420f, 24, 420, 9443), patch = HullPaint.Woven(u * 9f, v * 90f, 9, 90, 9444), rough = 0.02f * (grain - 0.5f);
            float feet = HullPaint.Ease(b.from - 0.012f, b.from + 0.012f, u + rough) * HullPaint.Ease(b.to + 0.012f, b.to - 0.012f, u + rough);
            var c = Times(Color.Lerp(b.side, b.middle, feet), 0.93f + 0.14f * patch + 0.12f * (grain - 0.5f));
            return Color.Lerp(c, dark.Value, 0.94f * HullPaint.Ease(0.013f, 0.007f, off));
        }
        return new KitPainting(name, 512, 1024, At, 120f);
    }

    public static readonly float[] Hoops = { 0.12f, 0.36f, 0.64f, 0.88f };

    public static KitPainting Cask(string name, string pale, string dark)
    {
        var looks = new Lazy<Color[]>(() => new[] { KitMesh.ColourOf(pale), KitMesh.ColourOf(dark), KitMesh.ColourOf(RigShapes.Iron) });
        Color At(float u, float v)
        {
            var l = looks.Value;
            float round = u * Staves, grain = HullPaint.Woven(u * 90f, v * 9f, 90, 9, 9451);
            int k = Mathf.Min((int)round, Staves - 1);
            float seam = Mathf.Min(round - k, 1f - round + k);
            var c = Times(Color.Lerp(l[0], l[1], k % 3 == 0 ? 0.85f : 0.45f * U(k, 1, 9452)), (0.94f + 0.12f * U(k, 2, 9452)) * (0.93f + 0.14f * grain));
            c = Times(c, 1f - 0.55f * HullPaint.Ease(0.07f, 0.02f, seam));
            if (v >= SideTo) return Times(c, 0.9f);
            float up = v / SideTo;
            foreach (float at in Hoops)
            {
                float off = Mathf.Abs(up - at);
                c = Color.Lerp(c, l[2], HullPaint.Ease(0.03f, 0.022f, off));
            }
            return c;
        }
        return new KitPainting(name, 256, 256, At, 20f);
    }

    public const float PaneShare = 0.72f;

    public static KitPainting Panes(string name)
    {
        var looks = new Lazy<Color[]>(() => new[] { KitMesh.ColourOf(RigShapes.Lamp), KitMesh.ColourOf(RigShapes.OldTar) });
        Color At(float u, float v)
        {
            float off = Mathf.Abs(u - 0.5f) / (0.5f * PaneShare), glass = HullPaint.Ease(1f, 0.93f, off) * HullPaint.Ease(0.04f, 0.09f, off) * HullPaint.Ease(0.03f, 0.05f, Mathf.Abs(v - 0.5f));
            return Color.Lerp(looks.Value[1], looks.Value[0], glass);
        }
        return new KitPainting(name, 64, 64, At);
    }

    public static KitPainting Rope(string name)
    {
        var looks = new Lazy<Color[]>(() => new[] { KitMesh.ColourOf(RigShapes.Rope), KitMesh.ColourOf(CityLooks.OldRope) });
        Color At(float u, float v)
        {
            var l = looks.Value;
            float strand = Mathf.Repeat(u * 6f + v, 1f), round = (0.84f + 0.2f * Mathf.Sin(Mathf.PI * strand)) * (0.66f + 0.4f * Mathf.Sin(Mathf.PI * v));
            var c = Color.Lerp(l[0], l[1], HullPaint.Ease(0.48f, 0.52f, u) * HullPaint.Ease(1f, 0.97f, u));
            return Times(c, round * (1f - 0.6f * HullPaint.Ease(0.12f, 0.02f, Mathf.Min(v, 1f - v))));
        }
        return new KitPainting(name, 128, 128, At, 20f);
    }
}
