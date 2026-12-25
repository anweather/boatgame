// The sail's cloth as drawn, in plain sums (R28, from Boat's ShapeSail): a grid of points across and up the sail, bellied full by the wind's push, hanging in folds slack, rippling while it shivers, a square sail held off its mast when aback; between its seams each cloth panel bellies a little on its own (PanelBulge), the canvas's bolts along a square sail and a mat's strips across a fore-and-aft one. Each row hung by a Hang (its height, width and offset before the mast; C181): a square sail before its mast and yard, flat on it aback, a ship's from her topsail yard down tapering, its foot drawn up in the middle over the eye at her wheel (FootArch); the brace drawn held short of the shrouds (Braced, YardTurn); and a raft's square sail tucked up at the middle of its foot by a line from the yard (Hang.tuck, -sail-tucked), as a crew does to see ahead under it, the clews staying where the sheets hold them.
using UnityEngine;

public static class SailShape
{
    public const int Across = 24, Up = 18;
    public const string TuckedFlag = "-sail-tucked";
    public const float TuckedUp = 1.7f, TuckPleats = 0.045f;
    public const float PanelBulge = 0.012f, Belly = 0.22f;

    public static int Points => (Across + 1) * (Up + 1);

    public static float Eased(float was, float want, float dt, float over) => Mathf.Lerp(was, want, dt <= 0f ? 1f : 1f - Mathf.Exp(-dt / over));

    public static float Wanted(float across, float area, float set, bool still)
    {
        float pressure = across / Mathf.Max(area * set, 0.1f);
        return still ? 0f : Mathf.Sign(pressure) * Mathf.Sqrt(Mathf.Clamp01(Mathf.Abs(pressure) / 22f));
    }

    public sealed class Hang
    {
        public readonly float[] y = new float[Up + 1], wide = new float[Up + 1], clear = new float[Up + 1];
        public float luff, back = float.PositiveInfinity, arch, tuck;

        public float Widest
        {
            get
            {
                float most = 0f;
                foreach (float w in wide) most = Mathf.Max(most, w);
                return most;
            }
        }

        public Hang Even(float wide, float tall, float foot, float clear, float luff = 0f, float back = float.PositiveInfinity)
        {
            for (int j = 0; j <= Up; j++)
            {
                y[j] = foot + tall * j / Up;
                this.wide[j] = wide;
                this.clear[j] = clear;
            }
            this.luff = luff;
            this.back = back;
            arch = 0f;
            return this;
        }
    }

    public const float SquareHeldOff = 37f, ClothGap = 0.08f;

    public static float Braced(float boom, bool square, float heldOff = SquareHeldOff)
    {
        if (!square) return boom;
        float most = 90f - heldOff;
        return Mathf.Abs(boom) >= most ? boom : boom < 0f ? -most : most;
    }

    public static float YardTurn(float braced)
    {
        float t = Mathf.DeltaAngle(0f, 90f - braced);
        return t > 90f ? t - 180f : t <= -90f ? t + 180f : t;
    }

    public static Hang ShipHang(Hang h, ShipPlan.Mast m, float set, float yardRound)
    {
        var (courseHigh, course) = m.yards[0];
        var (topHigh, top) = m.yards[1];
        float foot = ShipFoot(m), tall = (topHigh - foot) * Mathf.Clamp01(set);
        float mast = m.diameter * 0.5f, onYard = mast + yardRound + ClothGap;
        for (int j = 0; j <= Up; j++)
        {
            float y = topHigh - tall * (1f - j / (float)Up);
            h.y[j] = y;
            float along = Mathf.Clamp01((y - courseHigh) / (topHigh - courseHigh));
            h.wide[j] = 0.96f * (y <= courseHigh ? course : Mathf.Lerp(course, top, along));
            h.clear[j] = onYard;
        }
        h.luff = 0f;
        h.back = ClothGap * 0.5f;
        h.arch = FootArch(m) * Mathf.Clamp01(set);
        return h;
    }

    public const float OverTheRail = 0.3f, DrawnFoot = 3.6f, OverTheHelmsEye = 0.35f;

    public static float ShipFoot(ShipPlan.Mast m)
    {
        float foot = ShipPlan.MainDeck + DrawnFoot, reach = m.yards[0].length * 0.5f * Mathf.Sin(m.bracedShort * Mathf.Deg2Rad) + m.diameter * 2f;
        if (m.z + reach > ShipPlan.Forecastle) foot = Mathf.Max(foot, ShipPlan.ForeDeck + ShipPlan.Rail + OverTheRail);
        if (m.z - reach < ShipPlan.Break) foot = Mathf.Max(foot, ShipPlan.WheelDeck + ShipPlan.Rail + OverTheRail);
        return foot;
    }

    public static float FootArch(ShipPlan.Mast m) => Mathf.Max(0f, ShipPlan.HelmEye.y + OverTheHelmsEye - ShipFoot(m));

    public static float Arched(float arch, float out_, float v) => arch * (1f - v) * (1f - v) * (1f - out_ * out_ * out_ * out_);

    static readonly Hang even = new();

    public static void Shape(Vector3[] points, bool square, float fill, float shiver, float wind, float time, float wide, float tall, float foot, float clear, bool aback, float panel = 0f) =>
        Shape(points, square, fill, shiver, wind, time, even.Even(wide, tall, foot, clear), aback, panel);

    sealed class Spots
    {
        public readonly float[] hold = new float[Points], up = new float[Points], free = new float[Points], along = new float[Points];

        public Spots(bool square)
        {
            float looseFoot = LooseFoot(square);
            for (int j = 0, k = 0; j <= Up; j++)
                for (int i = 0; i <= Across; i++, k++)
                {
                    float u = i / (float)Across, v = j / (float)Up;
                    if (square)
                    {
                        float out_ = Mathf.Abs(2f * u - 1f);
                        float corner = Mathf.Pow(out_, 3f) * Mathf.Pow(1f - v, 3f);
                        hold[k] = (0.4f + 0.6f * Mathf.Cos(out_ * Mathf.PI * 0.5f)) * (1f - corner);
                        up[k] = Mathf.Sin(Mathf.PI * 0.5f * Mathf.Pow(1f - v, 0.7f));
                        free[k] = hold[k] * up[k];
                        along[k] = u - 0.5f;
                    }
                    else
                    {
                        hold[k] = Mathf.Sin(Mathf.PI * Mathf.Pow(u, 0.8f)) * (0.25f + 0.75f * u);
                        up[k] = Mathf.Sin(Mathf.PI * Mathf.Lerp(looseFoot * 0.5f, 1f, v));
                        free[k] = Mathf.Max(hold[k] * up[k], u * (1f - v) * looseFoot);
                        along[k] = u;
                    }
                }
        }
    }

    static readonly Spots squareSpots = new(true), foreAndAftSpots = new(false);

    static float LooseFoot(bool square) => square ? 1f : 0.08f;

    public static void Shape(Vector3[] points, bool square, float fill, float shiver, float wind, float time, Hang hang, bool aback, float panel = 0f)
    {
        var spots = square ? squareSpots : foreAndAftSpots;
        float full = Mathf.Abs(fill), side = fill >= 0f ? 1f : -1f;
        float slack = 1f - full;
        float looseFoot = LooseFoot(square);
        float wide = hang.Widest, tall = hang.y[Up] - hang.y[0];
        for (int j = 0, k = 0; j <= Up; j++)
        {
            float rowWide = hang.wide[j], clear = hang.clear[j], ahead = clear < 0f ? -1f : 1f, v = j / (float)Up;
            float sways = 0.9f * Mathf.Sin(time * 0.9f + v * 2f);
            for (int i = 0; i <= Across; i++, k++)
            {
                float u = i / (float)Across;
                float hold = spots.hold[k], up = spots.up[k], free = spots.free[k], along = spots.along[k];
                float x = side * full * rowWide * Belly * hold * (square ? up : 0.35f + 0.65f * up);
                x += slack * 0.035f * wide * free * Mathf.Sin(u * 9f + v * 1.3f + sways);
                if (shiver != 0f) x += shiver * wide * 0.07f * (0.3f + 0.7f * wind) * free * (Mathf.Sin(u * 11f - time * 17f + v * 2.5f) + 0.5f * Mathf.Sin(u * 19f - time * 29f - v * 4f));
                float edge = square ? (1f - v) * (1f - v) : u * u * (1f - Mathf.Abs(2f * v - 1f) * 0.5f);
                if (full != 0f) x += full * wind * wide * 0.012f * edge * Mathf.Sin((square ? u : v) * 14f - time * 21f + (square ? v : u) * 5f);
                if (panel > 0f && full != 0f)
                {
                    float across = square ? u * rowWide : v * tall;
                    float inPanel = across / panel - Mathf.Floor(across / panel);
                    x += side * full * PanelBulge * Mathf.Min(panel, 1f) * Mathf.Sin(Mathf.PI * inPanel) * (square ? hold * up : free);
                }
                float drawn = 1f - 0.035f * full * Mathf.Abs(along) * (square ? 2f : 1f) - 0.02f * slack * Mathf.Abs(along);
                float lift = square ? full * 0.05f * tall * (1f - v) * hold + Arched(hang.arch, 2f * u - 1f, v) : 0f;
                float droop = square ? 0f : slack * looseFoot * 0.12f * tall * u * (1f - v) * (1f - v);
                if (aback)
                {
                    float off = Mathf.Abs(2f * u - 1f);
                    x *= Mathf.Clamp01(off * 2.4f) * (0.6f + 0.4f * off);
                }
                if (square && clear != 0f) x = ahead * Mathf.Max(ahead * x, -hang.back);
                if (square && hang.tuck > 0f)
                {
                    float off = 2f * u - 1f, tucked = (1f - off * off) * (1f - v) * Mathf.Sqrt(1f - v);
                    lift += hang.tuck * tucked;
                    x += ahead * TuckPleats * hang.tuck * tucked * (1f + Mathf.Sin(u * Across * Mathf.PI * 0.5f));
                }
                points[k] = new Vector3(x + clear, hang.y[j] - droop + lift, -hang.luff - rowWide * along * drawn);
            }
        }
    }
}
