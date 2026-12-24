using UnityEngine;

// A hull's lines as a city's kit draws them: her length, beam, depth and sheer, and at nine stations from stern to bow her half width and her height, as shares; sampled from the boats' own HullPlan, which CityBuildingsTests holds them to.
public sealed class KitHullLines
{
    public readonly string name;
    public readonly float length, beam, depth, sheer;
    public readonly float[] half, height;

    public KitHullLines(string name, float length, float beam, float depth, float sheer, float[] half, float[] height)
    {
        this.name = name;
        this.length = length;
        this.beam = beam;
        this.depth = depth;
        this.sheer = sheer;
        this.half = half;
        this.height = height;
    }

    public const int Stations = 9;

    public static float U(int i) => i / 4f - 1f;

    public float Z(int i) => U(i) * length * 0.5f;

    public float Top(int i) => sheer * U(i) * U(i);

    public float Bottom(int i) => Top(i) - height[i];

    public float HalfWidth(int i) => half[i] * beam * 0.5f;
}
