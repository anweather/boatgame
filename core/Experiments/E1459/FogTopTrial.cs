using UnityEngine;

// The trial fog with a top (#1459): as thick as the game's up to two thirds of its top, falling smoothly to nothing at the top; how much of it lies along a line from the eye to a shape comes from a closed form of the two heights, cut to the bank's disc on the water, and a shape is lost by the game's own rule (SkyFog's Told, a gaussian) over that length.
public readonly struct FogTopTrial
{
    public const float Told = 1.7308f, FallsFrom = 2f / 3f, SkyDepthInFog = 3f, LowestRise = 0.02f;

    public readonly float top, see, bank;
    public readonly Vector2 middle;

    public FogTopTrial(float top, float see, Vector2 middle, float bank)
    {
        this.top = top;
        this.see = see;
        this.middle = middle;
        this.bank = bank;
    }

    float From => top * FallsFrom;

    float Falls => top - From;

    public float Thickness(float height)
    {
        if (float.IsInfinity(top)) return 1f;
        float u = Mathf.Clamp01((height - From) / Falls);
        return 1f - u * u * (3f - 2f * u);
    }

    public float Under(float height)
    {
        float u = Mathf.Clamp01((height - From) / Falls);
        return Mathf.Min(height, From) + Falls * (u - u * u * u + 0.5f * u * u * u * u);
    }

    public float SkyShare(float eye) => float.IsInfinity(top) ? 1f : 1f - Under(Mathf.Max(eye, 0f)) / Under(top);

    public float Along(float eyeHeight, float endHeight, float length)
    {
        if (float.IsInfinity(top)) return length;
        float rise = endHeight - eyeHeight;
        return Mathf.Abs(rise) < 0.01f ? length * Thickness(0.5f * (eyeHeight + endHeight)) : length * (Under(endHeight) - Under(eyeHeight)) / rise;
    }

    public float Along(Vector3 eye, Vector3 end)
    {
        float length = (end - eye).magnitude;
        if (float.IsInfinity(bank)) return Along(eye.y, end.y, length);
        var from = new Vector2(eye.x, eye.z) - middle;
        var way = new Vector2(end.x - eye.x, end.z - eye.z);
        float a = way.sqrMagnitude, c = from.sqrMagnitude - bank * bank;
        if (a < 1e-6f) return c < 0f ? Along(eye.y, end.y, length) : 0f;
        float b = Vector2.Dot(from, way), disc = b * b - a * c;
        if (disc <= 0f) return 0f;
        float root = Mathf.Sqrt(disc), enters = Mathf.Clamp01((-b - root) / a), leaves = Mathf.Clamp01((-b + root) / a);
        if (leaves <= enters) return 0f;
        return Along(Mathf.Lerp(eye.y, end.y, enters), Mathf.Lerp(eye.y, end.y, leaves), length * (leaves - enters));
    }

    public float Left(float along)
    {
        float t = Told * along / see;
        return Mathf.Exp(-t * t);
    }

    public float SkyLeft(float eye, float up) => Mathf.Exp(-SkyDepthInFog * SkyShare(eye) / Mathf.Max(up, LowestRise));

    public float ToldAt(float eyeHeight, float shapeHeight)
    {
        float lo = 0f, hi = 100000f;
        if (Left(Along(eyeHeight, shapeHeight, hi)) > 0.05f) return float.PositiveInfinity;
        for (int i = 0; i < 60; i++)
        {
            float mid = 0.5f * (lo + hi);
            if (Left(Along(eyeHeight, shapeHeight, Mathf.Max(mid, Mathf.Abs(shapeHeight - eyeHeight)))) > 0.05f) lo = mid;
            else hi = mid;
        }
        return lo;
    }
}
