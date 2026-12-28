// Unity's Mathf as Paint.cs calls it: the core's stand-in for all but the Perlin noise, which only the paintings kept as pictures in Assets/Boat/Textures use, so asking for it here is a fault.
using Core = UnityEngine.Mathf;

public static class Mathf
{
    public static float Atan2(float y, float x) => UnityEngine.Mathf.Atan2(y, x);
    public const float Rad2Deg = UnityEngine.Mathf.Rad2Deg;
    public const float PI = Core.PI;

    public static float Abs(float v) => Core.Abs(v);
    public static float Clamp(float v, float lo, float hi) => Core.Clamp(v, lo, hi);
    public static float Clamp01(float v) => Core.Clamp01(v);
    public const float Deg2Rad = Core.Deg2Rad;
    public static int CeilToInt(float v) => Core.CeilToInt(v);
    public static float Cos(float v) => Core.Cos(v);
    public static int Clamp(int v, int lo, int hi) => Core.Clamp(v, lo, hi);
    public static int Max(int a, int b) => Core.Max(a, b);
    public static int Min(int a, int b) => Core.Min(a, b);
    public static float Floor(float v) => Core.Floor(v);
    public static int FloorToInt(float v) => Core.FloorToInt(v);
    public static float Round(float v) => Core.Round(v);
    public static int RoundToInt(float v) => Core.RoundToInt(v);
    public static float InverseLerp(float a, float b, float v) => Core.InverseLerp(a, b, v);
    public static float Lerp(float a, float b, float t) => Core.Lerp(a, b, t);
    public static float Max(float a, float b) => Core.Max(a, b);
    public static float Min(float a, float b) => Core.Min(a, b);
    public static float Max(params float[] all) => Core.Max(all);
    public static float Pow(float v, float to) => Core.Pow(v, to);
    public static float Repeat(float v, float length) => Core.Repeat(v, length);
    public static float Sin(float v) => Core.Sin(v);
    public static float SmoothStep(float from, float to, float t) => Core.SmoothStep(from, to, t);
    public static float Sqrt(float v) => Core.Sqrt(v);
    public static float PerlinNoise(float x, float y) => throw new System.NotSupportedException("the paintings with Perlin noise are read from Assets/Boat/Textures");
}
