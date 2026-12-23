using System;
using UnityEngine;

// A northern timber town's surfaces as paintings (docs/design/studies/city-from-ground/painted/): walls of lapped boards and of standing ones in each of the town's paints, every board its own age, the shadow under each lap, nails and what runs from them, paint worn to the wood; walls of round logs with the moss in their joints and their drying cracks; a roof of slates in courses; dry stone, each stone its own grey, dark between; a quay's planks; and the sawn ends of a pile of split logs. Each is evened to the colour of the look it stands for, so a wall is the same colour painted as boarded.
public static class TimberPaint
{
    public const float Across = 10.24f, Lap = 0.2f, LapsHigh = 2.4f, StandHigh = 2.56f, LogHigh = 0.26f, SlateHigh = 2.88f, StoneHigh = 2.4f, EndsAcross = 5.12f, EndsHigh = 1.28f;
    public const int Laps = 12, Boards = 48, Logs = 8, Slates = 8, Stones = 11;

    public static readonly KitLaying Lapping = new(Across, LapsHigh, 32), Stand = new(Across, StandHigh, Boards), Logged = new(Across, Logs * LogHigh, 32), Slated = new(Across, SlateHigh, 32), Stoned = new(Across, StoneHigh, 32), Ended = new(EndsAcross, EndsHigh, 16);

    static float U(int a, int b, int salt) => 0.5f + 0.5f * KitNoise.Hash(a, b, salt);

    static Color Of(string look) => KitMesh.ColourOf(look);

    static Color Times(Color c, float by) => new(c.r * by, c.g * by, c.b * by, 1f);

    static float Ease(float from, float to, float x) => HullPaint.Ease(from, to, x);

    static float Weave(float x, float y, int around, int up, int salt) => HullPaint.Woven(x * around, y * up, around, up, salt);

    static bool Bare(string look) => look is CityLooks.WornPlank or CityLooks.OldPlank;

    static Color Boarded(Color own, Color wood, string look, float grain, float streak, float patch, float fine)
    {
        var c = Times(own, 0.9f + 0.12f * grain + 0.1f * streak);
        if (Bare(look)) return Times(c, 0.88f + 0.24f * patch);
        float worn = Ease(0.66f, 0.8f, 0.55f * patch + 0.25f * streak + 0.2f * fine) * (look == CityLooks.WhiteBoard ? 0.16f : look == CityLooks.Tarred ? 0.3f : 0.34f);
        return Color.Lerp(c, Times(wood, 0.8f + 0.3f * grain), worn);
    }

    public static KitPainting Lapped(string name, string look)
    {
        var tones = new Lazy<Color[]>(() => new[] { Of(look), Of(CityLooks.OldPlank) });
        Color At(float u, float v)
        {
            var t = tones.Value;
            int row = Mathf.Min((int)(v * Laps), Laps - 1);
            float f = v * Laps - row, low = f * Lap, high = (1f - f) * Lap;
            float shift = U(row, 0, 9711), x = Mathf.Repeat(u + shift, 1f) * 3f;
            int board = Mathf.Min((int)x, 2);
            float butt = Mathf.Min(x - board, 1f - x + board) * Across / 3f;
            float grain = Weave(u, v, 70, Laps * 14, 9712), streak = Weave(u, v, 22, Laps * 5, 9713), patch = Weave(u, v, 17, 9, 9714), fine = Weave(u, v, 190, 90, 9715);
            var own = Times(t[0], 0.92f + 0.16f * U(row, board, 9716));
            var c = Boarded(own, t[1], look, grain, streak, patch, fine);
            float frame = Mathf.Abs(Mathf.Repeat(u * Across + 0.32f, 0.64f) - 0.32f), up = low - 0.035f, nail = Mathf.Sqrt(frame * frame + up * up);
            c = Color.Lerp(c, new Color(0.3f, 0.2f, 0.14f, 1f), 0.3f * Ease(0.01f, 0.003f, frame) * Ease(0.036f, 0.02f, low) * U(row, (int)(u * 16f), 9717));
            c = Color.Lerp(c, new Color(0.13f, 0.11f, 0.1f, 1f), 0.65f * Ease(0.009f, 0.005f, nail));
            c = Times(c, 1f + 0.1f * Ease(0.03f, 0.012f, low));
            c = Times(c, 1f - 0.5f * Ease(0.034f, 0.006f, high) - 0.32f * Ease(0.012f, 0.004f, high));
            c = Times(c, 1f - 0.4f * Ease(0.007f, 0.002f, low));
            return Times(c, 1f - 0.6f * Ease(0.007f, 0.003f, butt));
        }
        return new KitPainting(name, 2048, 512, At, laying: Lapping, like: look);
    }

    public static KitPainting Stood(string name, string look)
    {
        var tones = new Lazy<Color[]>(() => new[] { Of(look), Of(CityLooks.OldPlank) });
        Color At(float u, float v)
        {
            var t = tones.Value;
            float x = u * Boards;
            int k = Mathf.Min((int)x, Boards - 1);
            float f = x - k, off = Mathf.Min(f, 1f - f) * Across / Boards;
            float grain = Weave(u, v, Boards * 14, 6, 9721), streak = Weave(u, v, Boards * 5, 2, 9722), patch = Weave(u, v, 31, 5, 9723), fine = Weave(u, v, 200, 60, 9724);
            var c = Boarded(Times(t[0], 0.88f + 0.24f * U(k, 1, 9725)), t[1], look, grain, streak, patch, fine);
            float knot = 9f;
            if (U(k, 2, 9725) < 0.45f)
            {
                float dx = (f - 0.3f - 0.4f * U(k, 3, 9725)) * Across / Boards, dy = (v - U(k, 4, 9725) * 0.9f - 0.05f) * StandHigh * 0.6f;
                knot = Mathf.Sqrt(dx * dx + dy * dy);
            }
            c = Times(c, 1f - 0.4f * Ease(0.022f, 0.01f, knot));
            bool over = k % 2 == 0;
            c = Times(c, over ? 1f + 0.08f * Ease(0.02f, 0.008f, off) : 1f - 0.34f * Ease(0.036f, 0.006f, off));
            return Times(c, 1f - 0.7f * Ease(0.0085f, 0.003f, off));
        }
        return new KitPainting(name, 2048, 256, At, laying: Stand, like: look);
    }

    public static KitPainting LogWall(string name, string look)
    {
        var tones = new Lazy<Color[]>(() => new[] { Of(look), Of(CityLooks.Mossed), Of(CityLooks.OldPlank) });
        Color At(float u, float v)
        {
            var t = tones.Value;
            float sway = 0.12f * (Weave(u, v, 9, Logs, 9731) - 0.5f), y = Mathf.Repeat(v * Logs + sway, Logs);
            int log = Mathf.Min((int)y, Logs - 1);
            float f = y - log, side = 2f * f - 1f, round = Mathf.Sqrt(Mathf.Max(0f, 1f - side * side)), joint = Mathf.Min(f, 1f - f) * LogHigh;
            float grain = Weave(u, v, 60, Logs * 22, 9732), streak = Weave(u, v, 18, Logs * 7, 9733), patch = Weave(u, v, 23, 16, 9734), fine = Weave(u, v, 260, 60, 9735);
            var c = Times(Color.Lerp(t[0], t[2], 0.25f * U(log, 1, 9736)), (0.86f + 0.24f * U(log, 2, 9736)) * (0.84f + 0.2f * grain + 0.14f * streak));
            c = Times(c, (0.52f + 0.56f * round) * (1f + 0.16f * side));
            float crack = Mathf.Abs(f - 0.42f - 0.16f * U(log, 3, 9736) - 0.1f * (streak - 0.5f)) * LogHigh;
            c = Times(c, 1f - 0.6f * Ease(0.007f, 0.002f, crack) * Ease(0.45f, 0.6f, patch));
            c = Color.Lerp(c, Times(t[1], 0.4f + 0.5f * fine), 0.8f * Ease(0.03f, 0.014f, joint) * Ease(0.3f, 0.55f, patch));
            return Times(c, 1f - 0.72f * Ease(0.016f, 0.004f, joint));
        }
        return new KitPainting(name, 2048, 384, At, laying: Logged, like: look);
    }

    public static KitPainting Slate(string name)
    {
        var tones = new Lazy<Color[]>(() => new[] { Of(CityLooks.Slate), Of(CityLooks.Damp), Of(CityLooks.Spattered) });
        const int cut = 20;
        Color At(float u, float v)
        {
            var t = tones.Value;
            int row = Mathf.Min((int)(v * Slates), Slates - 1);
            float f = v * Slates - row, high = SlateHigh / Slates, x = Mathf.Repeat(u + U(row, 0, 9741), 1f) * cut;
            int k = (int)x;
            float Edge(int i) => i + 0.62f * (U(row, ((i % cut) + cut) % cut, 9742) - 0.5f);
            if (x < Edge(k)) k--;
            else if (x >= Edge(k + 1)) k++;
            int own = ((k % cut) + cut) % cut;
            float gap = Mathf.Min(x - Edge(k), Edge(k + 1) - x) * Across / cut, wob = 0.014f * (Weave(u, v, 160, Slates, 9743) - 0.5f) + 0.018f * (U(row, own, 9744) - 0.5f), low = f * high - 0.012f + wob, over = (1f - f) * high + 0.01f;
            float cleft = Weave(u, v, 60, Slates * 9, 9745), fine = Weave(u, v, 240, Slates * 30, 9746), patch = Weave(u, v, 29, 13, 9747);
            var c = Times(Color.Lerp(t[0], t[1], 0.3f * U(row, own, 9748)), (0.8f + 0.4f * U(row, own, 9749)) * (0.88f + 0.14f * cleft + 0.1f * fine));
            c = Color.Lerp(c, t[2], 0.6f * Ease(0.66f, 0.76f, 0.6f * patch + 0.4f * fine));
            c = Times(c, 1f + 0.18f * Ease(0.02f, 0.006f, low) - 0.36f * Ease(0.045f, 0.008f, over));
            c = Times(c, 1f - 0.62f * Ease(0.004f, -0.003f, low));
            return Times(c, 1f - 0.66f * Ease(0.009f, 0.004f, gap));
        }
        return new KitPainting(name, 2048, 512, At, laying: Slated, like: CityLooks.Slate);
    }

    public static Color Coursed(float u, float v, Color[] stones, Color deep, int rows, int across, float high, float wide, int salt)
    {
        float y = v * rows + 0.24f * (Weave(u, v, 23, rows, salt) - 0.5f);
        int row = Mathf.FloorToInt(y), r = (row % rows + rows) % rows;
        float f = y - row, x = Mathf.Repeat(u + U(r, 0, salt + 1), 1f) * across + 0.12f * (Weave(u, v, across * 2, rows * 2, salt + 2) - 0.5f);
        int k = Mathf.FloorToInt(x);
        float Edge(int i) => i + 0.66f * (U(r, ((i % across) + across) % across, salt + 3) - 0.5f);
        if (x < Edge(k)) k--;
        else if (x >= Edge(k + 1)) k++;
        int own = ((k % across) + across) % across;
        float left = (x - Edge(k)) * wide / across, right = (Edge(k + 1) - x) * wide / across, low = f * high / rows, top = (1f - f) * high / rows;
        float beside = Mathf.Min(left, right), under = Mathf.Min(low, top), corner = 0.045f, edge = beside < corner && under < corner ? corner - Mathf.Sqrt((corner - beside) * (corner - beside) + (corner - under) * (corner - under)) : Mathf.Min(beside, under);
        float fine = Weave(u, v, 300, 72, salt + 4), patch = Weave(u, v, 80, 20, salt + 5), joint = 0.009f + 0.01f * U(r, own, salt + 6);
        var c = Times(stones[Mathf.Min(stones.Length - 1, (int)(stones.Length * U(r, own, salt + 7)))], (0.82f + 0.34f * U(r, own, salt + 8)) * (0.86f + 0.16f * fine + 0.14f * patch));
        c = Times(c, 1f + 0.14f * Ease(0.05f, 0.015f, top) - 0.26f * Ease(0.07f, 0.01f, low) - 0.1f * Ease(0.04f, 0.01f, beside));
        return Color.Lerp(c, deep, Ease(joint + 0.006f, joint - 0.006f, edge));
    }

    public static KitPainting Stone(string name)
    {
        var tones = new Lazy<Color[]>(() => new[] { Of(CityLooks.Dulled), Of(CityLooks.Damp), Of(CityLooks.Rubble), Of(CityLooks.Dulled), Times(Of(CityLooks.Mossed), 1.02f) });
        var deep = new Lazy<Color>(() => Times(Of(CityLooks.Damp), 0.3f));
        return new KitPainting(name, 2048, 512, (u, v) => Coursed(u, v, tones.Value, deep.Value, Stones, 28, StoneHigh, Across, 9751), laying: Stoned);
    }

    public static KitPainting Ends(string name)
    {
        var tones = new Lazy<Color[]>(() => new[] { Of(CityLooks.FreshPlank), Of(CityLooks.OldLog), Of(CityLooks.Log), Of(CityLooks.Tarred) });
        const int across = 40, up = 10;
        Color At(float u, float v)
        {
            var t = tones.Value;
            float x = u * across, y = v * up, least = 9f, next = 9f, turn = 0f;
            int cx = Mathf.FloorToInt(x), cy = Mathf.FloorToInt(y), own = 0;
            for (int i = -1; i <= 1; i++)
                for (int j = -1; j <= 1; j++)
                {
                    int b = ((cy + j) % up + up) % up, a = ((cx + i) % across + across) % across;
                    float dx = x - cx - i - 0.5f - (b % 2 == 0 ? 0.25f : -0.25f) - 0.24f * (U(a, b, 9761) - 0.5f), dy = y - cy - j - 0.5f - 0.2f * (U(a, b, 9762) - 0.5f), off = Mathf.Sqrt(dx * dx + dy * dy) / (0.86f + 0.24f * U(a, b, 9763));
                    if (off < least) (next, least, own, turn) = (least, off, a * 31 + b, Mathf.Atan2(dy, dx));
                    else if (off < next) next = off;
                }
            float fine = Weave(u, v, 300, 75, 9764), rings = 0.5f + 0.5f * Mathf.Sin(least * 44f + 5f * U(own, 1, 9765)), split = Mathf.Abs(Mathf.Sin(turn * 1.5f + 6f * U(own, 2, 9765))) * least;
            var c = Times(Color.Lerp(t[0], t[2], 0.2f + 0.6f * U(own, 3, 9765)), (0.82f + 0.3f * U(own, 4, 9765)) * (0.86f + 0.1f * rings + 0.12f * fine));
            c = Times(c, 1f - 0.45f * Ease(0.03f, 0.01f, split) * Ease(0.05f, 0.15f, least));
            c = Color.Lerp(c, Times(t[1], 0.8f), Ease(0.4f, 0.45f, least));
            return Color.Lerp(c, Times(t[3], 0.5f), Mathf.Max(Ease(0.5f, 0.56f, least), Ease(0.1f, 0.03f, next - least)));
        }
        return new KitPainting(name, 1024, 256, At, laying: Ended);
    }
}
