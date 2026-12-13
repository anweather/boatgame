// The sail's cloth as drawn, in plain sums (R28, from Boat's ShapeSail): a grid of points across and up the sail, bellied full by the wind's push, hanging in folds slack, rippling while it shivers, a square sail held off its mast when aback; between its seams each cloth panel bellies a little on its own (PanelBulge), the canvas's bolts along a square sail and a mat's strips across a fore-and-aft one.
using UnityEngine;

public static class SailShape
{
    public const int Across = 24, Up = 18;
    public const float PanelBulge = 0.012f;

    public static int Points => (Across + 1) * (Up + 1);

    public static float Eased(float was, float want, float dt, float over) => Mathf.Lerp(was, want, dt <= 0f ? 1f : 1f - Mathf.Exp(-dt / over));

    public static float Wanted(float across, float area, float set, bool still)
    {
        float pressure = across / Mathf.Max(area * set, 0.1f);
        return still ? 0f : Mathf.Sign(pressure) * Mathf.Clamp01(Mathf.Abs(pressure) / 22f);
    }

    public static void Shape(Vector3[] points, bool square, float fill, float shiver, float wind, float time, float wide, float tall, float foot, float clear, bool aback, float panel = 0f)
    {
        float full = Mathf.Abs(fill), side = fill >= 0f ? 1f : -1f;
        float slack = 1f - full;
        float looseFoot = square ? 1f : 0.08f;
        for (int j = 0; j <= Up; j++)
            for (int i = 0; i <= Across; i++)
            {
                float u = i / (float)Across, v = j / (float)Up;
                float hold, up, free, along;
                if (square)
                {
                    float out_ = Mathf.Abs(2f * u - 1f);
                    float corner = Mathf.Pow(out_, 3f) * Mathf.Pow(1f - v, 3f);
                    hold = (0.4f + 0.6f * Mathf.Cos(out_ * Mathf.PI * 0.5f)) * (1f - corner);
                    up = Mathf.Sin(Mathf.PI * 0.5f * Mathf.Pow(1f - v, 0.7f));
                    free = hold * up;
                    along = u - 0.5f;
                }
                else
                {
                    hold = Mathf.Sin(Mathf.PI * Mathf.Pow(u, 0.8f)) * (0.25f + 0.75f * u);
                    up = Mathf.Sin(Mathf.PI * Mathf.Lerp(looseFoot * 0.5f, 1f, v));
                    free = Mathf.Max(hold * up, u * (1f - v) * looseFoot);
                    along = u;
                }
                float x = side * full * wide * 0.19f * hold * (square ? up : 0.35f + 0.65f * up);
                x += slack * 0.035f * wide * free * Mathf.Sin(u * 9f + v * 1.3f + 0.9f * Mathf.Sin(time * 0.9f + v * 2f));
                x += shiver * wide * 0.07f * (0.3f + 0.7f * wind) * free * (Mathf.Sin(u * 11f - time * 17f + v * 2.5f) + 0.5f * Mathf.Sin(u * 19f - time * 29f - v * 4f));
                float edge = square ? (1f - v) * (1f - v) : u * u * (1f - Mathf.Abs(2f * v - 1f) * 0.5f);
                x += full * wind * wide * 0.012f * edge * Mathf.Sin((square ? u : v) * 14f - time * 21f + (square ? v : u) * 5f);
                if (panel > 0f)
                {
                    float across = square ? u * wide : v * tall;
                    float inPanel = across / panel - Mathf.Floor(across / panel);
                    x += side * full * PanelBulge * Mathf.Min(panel, 1f) * Mathf.Sin(Mathf.PI * inPanel) * (square ? hold * up : free);
                }
                float drawn = 1f - 0.035f * full * Mathf.Abs(along) * (square ? 2f : 1f) - 0.02f * slack * Mathf.Abs(along);
                float lift = square ? full * 0.05f * tall * (1f - v) * hold : 0f;
                float droop = square ? 0f : slack * looseFoot * 0.12f * tall * u * (1f - v) * (1f - v);
                if (aback)
                {
                    float off = Mathf.Abs(2f * u - 1f);
                    x *= Mathf.Clamp01(off * 2.4f) * (0.6f + 0.4f * off);
                }
                points[j * (Across + 1) + i] = new Vector3(x + clear, foot + tall * v - droop + lift, -wide * along * drawn);
            }
    }
}
