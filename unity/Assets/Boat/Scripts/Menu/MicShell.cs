using UnityEngine;

// The sign that this player's microphone is open, low in the left corner while it is (#413): a small scallop shell in the ring's own warm white, its two halves apart while friends can hear, closed while it is muted, not there when there is no microphone in play. It stands still and says nothing; for a few seconds after it changed it is as clear as the ring, then it fades to where one sees it on looking for it and forgets it otherwise. Plain sums: how clear it is, and how much of each dot of a small picture the shell covers.
public static class MicShell
{
    public const int Dots = 48;
    public const float Size = 34f, FromTheCorner = 22f, ClearFor = 5f, Fades = 2f, Clear = 0.85f, Rests = 0.34f, RestsMuted = 0.22f;
    const float Ribs = 5f, Spread = 0.92f, Line = 0.06f, High = 0.62f, Leans = 52f, Narrow = 0.62f;

    public static float Alpha(bool open, float sinceItChanged)
    {
        float rests = open ? Rests : RestsMuted;
        return Mathf.Lerp(Clear, rests, Mathf.Clamp01((sinceItChanged - ClearFor) / Fades));
    }

    public static float Covers(bool open, float x, float y) => open
        ? Mathf.Max(Half(x, y, Leans), Half(x, y, -Leans))
        : Half(x, y, 0f);

    static float Half(float x, float y, float leans)
    {
        float a = leans * Mathf.Deg2Rad, dx = x - 0.5f, dy = y - (leans == 0f ? 0.17f : 0.27f);
        float u = dx * Mathf.Cos(a) - dy * Mathf.Sin(a), v = dx * Mathf.Sin(a) + dy * Mathf.Cos(a);
        float narrow = leans == 0f ? 1f : Narrow, off = Mathf.Sqrt(u * u / (narrow * narrow) + v * v), turned = Mathf.Atan2(u / narrow, v);
        if (v < 0f || Mathf.Abs(turned) > Spread) return 0f;
        float rim = High * (leans == 0f ? 1f : 0.74f) + 0.03f * Mathf.Cos(turned / Spread * Mathf.PI * Ribs);
        if (off > rim) return Mathf.Clamp01(1f - (off - rim) / 0.03f);
        float edge = Mathf.Clamp01((off - rim + Line * 1.6f) / 0.03f), rib = Mathf.Abs(Mathf.Sin(turned / Spread * Mathf.PI * Ribs * 0.5f)) * off;
        return Mathf.Max(edge, Mathf.Max(0.34f, Mathf.Clamp01(1f - rib / Line)));
    }
}
