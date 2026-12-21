// The weather maps the clouds read (Sky's regional weather and its sheets), shown as a blend from what was shown to each new bake over the time between bakes, so no bake makes the clouds jump (B129).
using System;

public class WeatherMapBlend
{
    public readonly int size;
    public readonly float over;
    readonly uint[] fromWeather, fromSheets, toWeather, toSheets, shownWeather, shownSheets;
    float began;
    bool any;

    public WeatherMapBlend(int size, float over)
    {
        this.size = size;
        this.over = over;
        int n = size * size;
        fromWeather = new uint[n];
        fromSheets = new uint[n];
        toWeather = new uint[n];
        toSheets = new uint[n];
        shownWeather = new uint[n];
        shownSheets = new uint[n];
    }

    public int CornerX { get; private set; }
    public int CornerZ { get; private set; }
    public bool Settled { get; private set; } = true;
    public bool FromShown { get; private set; }
    public uint[] Weather => shownWeather;
    public uint[] Sheets => shownSheets;
    public uint[] FromWeather => fromWeather;
    public uint[] FromSheets => fromSheets;

    public void Begin(ReadOnlySpan<uint> weather, ReadOnlySpan<uint> sheets, int cornerX, int cornerZ, float now, bool smooth)
    {
        int dx = cornerX - CornerX, dz = cornerZ - CornerZ;
        bool blended = smooth && any && Math.Abs(dx) < size && Math.Abs(dz) < size;
        if (blended)
        {
            Shifted(shownWeather, fromWeather, dx, dz);
            Shifted(shownSheets, fromSheets, dx, dz);
        }
        else
        {
            weather.CopyTo(fromWeather);
            sheets.CopyTo(fromSheets);
        }
        weather.CopyTo(toWeather);
        sheets.CopyTo(toSheets);
        CornerX = cornerX;
        CornerZ = cornerZ;
        began = blended ? now : float.NegativeInfinity;
        FromShown = blended;
        any = true;
        Settled = false;
    }

    public bool Show(float now)
    {
        if (Settled) return false;
        float f = over > 0f ? (now - began) / over : 1f;
        uint t = f >= 1f ? 256u : f <= 0f ? 0u : (uint)(f * 256f);
        Mixed(fromWeather, toWeather, shownWeather, t);
        Mixed(fromSheets, toSheets, shownSheets, t);
        Settled = t >= 256u;
        return true;
    }

    public static uint Mix(uint a, uint b, uint t)
    {
        uint s = 256u - t;
        uint redBlue = (((a & 0x00FF00FFu) * s + (b & 0x00FF00FFu) * t) >> 8) & 0x00FF00FFu;
        uint greenAlpha = (((a >> 8) & 0x00FF00FFu) * s + ((b >> 8) & 0x00FF00FFu) * t) & 0xFF00FF00u;
        return redBlue | greenAlpha;
    }

    void Mixed(uint[] a, uint[] b, uint[] into, uint t)
    {
        for (int i = 0; i < into.Length; i++) into[i] = Mix(a[i], b[i], t);
    }

    void Shifted(uint[] was, uint[] into, int dx, int dz)
    {
        int last = size - 1;
        for (int j = 0; j < size; j++)
        {
            int row = Math.Clamp(j + dz, 0, last) * size;
            for (int i = 0; i < size; i++) into[j * size + i] = was[row + Math.Clamp(i + dx, 0, last)];
        }
    }
}
