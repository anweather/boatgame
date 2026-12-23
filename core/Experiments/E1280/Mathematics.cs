// Just enough of Unity.Mathematics and Unity.Collections for the game's ShoreField.cs and Surf.cs to build in this console program (#1280), so it reads the surf's own shore way and Lee, not a copy.
using System;

namespace Unity.Collections
{
    [AttributeUsage(AttributeTargets.Field)]
    public sealed class ReadOnlyAttribute : Attribute
    {
    }

    public struct NativeArray<T>
    {
        readonly T[] items;

        public NativeArray(T[] items) => this.items = items;

        public T this[int k] => items[k];

        public int Length => items.Length;
    }
}

namespace Unity.Mathematics
{
    public struct float2
    {
        public float x, y;

        public float2(float x, float y)
        {
            this.x = x;
            this.y = y;
        }

        public static implicit operator float2(float v) => new float2(v, v);
        public static float2 operator +(float2 a, float2 b) => new float2(a.x + b.x, a.y + b.y);
        public static float2 operator -(float2 a, float2 b) => new float2(a.x - b.x, a.y - b.y);
        public static float2 operator -(float2 a) => new float2(-a.x, -a.y);
        public static float2 operator *(float2 a, float b) => new float2(a.x * b, a.y * b);
        public static float2 operator *(float b, float2 a) => new float2(a.x * b, a.y * b);
        public static float2 operator /(float2 a, float b) => new float2(a.x / b, a.y / b);
    }

    public struct int2
    {
        public int x, y;

        public int2(int x, int y)
        {
            this.x = x;
            this.y = y;
        }

        public static explicit operator int2(float2 v) => new int2((int)v.x, (int)v.y);
        public static implicit operator float2(int2 v) => new float2(v.x, v.y);
    }

    public struct float4
    {
        public float x, y, z, w;

        public float4(float x, float y, float z, float w)
        {
            this.x = x;
            this.y = y;
            this.z = z;
            this.w = w;
        }

        public float4(float2 xy, float z, float w) : this(xy.x, xy.y, z, w)
        {
        }

        public float2 xy => new float2(x, y);
    }

    public static class math
    {
        public const float SQRT2 = 1.41421356f;

        public static float sqrt(float v) => MathF.Sqrt(v);
        public static float exp(float v) => MathF.Exp(v);
        public static float abs(float v) => MathF.Abs(v);
        public static float ceil(float v) => MathF.Ceiling(v);
        public static float sin(float v) => MathF.Sin(v);
        public static float cos(float v) => MathF.Cos(v);
        public static float frac(float v) => v - MathF.Floor(v);
        public static float min(float a, float b) => a < b ? a : b;
        public static float max(float a, float b) => a > b ? a : b;
        public static int min(int a, int b) => a < b ? a : b;
        public static int max(int a, int b) => a > b ? a : b;
        public static int2 min(int2 a, int b) => new int2(min(a.x, b), min(a.y, b));
        public static float clamp(float v, float lo, float hi) => min(max(v, lo), hi);
        public static float2 clamp(float2 v, float lo, float hi) => new float2(clamp(v.x, lo, hi), clamp(v.y, lo, hi));
        public static float2 floor(float2 v) => new float2(MathF.Floor(v.x), MathF.Floor(v.y));
        public static float length(float2 v) => MathF.Sqrt(v.x * v.x + v.y * v.y);
        public static float dot(float2 a, float2 b) => a.x * b.x + a.y * b.y;
        public static float lerp(float a, float b, float t) => a + (b - a) * t;
        public static float2 lerp(float2 a, float2 b, float t) => new float2(lerp(a.x, b.x, t), lerp(a.y, b.y, t));
        public static float4 lerp(float4 a, float4 b, float t) => new float4(lerp(a.x, b.x, t), lerp(a.y, b.y, t), lerp(a.z, b.z, t), lerp(a.w, b.w, t));

        public static float smoothstep(float a, float b, float x)
        {
            float t = clamp((x - a) / (b - a), 0f, 1f);
            return t * t * (3f - 2f * t);
        }
    }
}
