using UnityEngine;

// How much of a view a thing far off fills (B168), as sums that ask nothing of the islands: its share of the picture's height, and how many of the picture's rows of it stand over the curve of the world.
public static class ViewSums
{
    public static float Share(float size, float distance, float fieldOfView) => Mathf.Clamp(size / (distance * 2f * Mathf.Tan(fieldOfView * 0.5f * Mathf.Deg2Rad)), 0.0005f, 0.99f);

    public static float PixelsOver(IWorldShape shape, float top, float nearest, float eye, float fieldOfView, float rows)
    {
        float hidden = shape.Drop(Mathf.Max(0f, nearest - shape.Horizon(eye)), 0f);
        float over = top - hidden;
        if (over <= 0f) return 0f;
        return over / (Mathf.Max(nearest, 1f) * 2f * Mathf.Tan(fieldOfView * 0.5f * Mathf.Deg2Rad)) * rows;
    }
}
