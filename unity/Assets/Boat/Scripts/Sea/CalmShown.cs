using UnityEngine;

// The calm as the sea shows it. The calm is worked out anew every so often for where the eye is (CalmWater.Make): laid at once, an eye in flight saw the whole sea go from glass to ruffled in one frame, so what is shown goes over to each new one in a few seconds. Its front is a hundred metres deep, right from a deck and a ruled line across the whole sea from a mountain: to an eye well up it is laid out softer and wanders.
public sealed class CalmShown
{
    public const float GoesOver = 1.2f, LeastShown = 0.002f, HighFrom = 9f, HighWhole = 90f, SoftestSeconds = 130f;

    readonly Vector4[] by;
    Vector2 way = Vector2.right;
    long from;
    bool known;

    public CalmShown(int samples)
    {
        by = new Vector4[samples];
    }

    public Vector4[] By => by;

    public Vector2 Way => way;

    public bool On { get; private set; }

    public void Forget() => known = false;

    public void Follow(Vector4[] made, long madeFrom, Vector2 madeWay, float seconds)
    {
        if (!known || seconds < 0f)
        {
            System.Array.Copy(made, by, by.Length);
            (way, from, known) = (madeWay, madeFrom, true);
        }
        Onward(madeFrom - from);
        from = madeFrom;
        float k = 1f - Mathf.Exp(-seconds / GoesOver);
        On = false;
        for (int i = 0; i < by.Length; i++)
        {
            Vector4 a = by[i], b = made[i];
            by[i] = new Vector4(Mathf.Lerp(a.x, b.x, k), Mathf.Lerp(a.y, b.y, k), Mathf.Lerp(a.z, b.z, k), Mathf.Lerp(a.w, b.w, k));
            On |= by[i].y > LeastShown || Mathf.Abs(by[i].z - 1f) > LeastShown;
        }
        var turned = Vector2.Lerp(way, madeWay, k);
        way = turned.sqrMagnitude > 1e-4f ? turned.normalized : madeWay;
    }

    public static float FromHigh(float eyeOver) => Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(HighFrom, HighWhole, eyeOver));

    public static void Soften(Vector4[] made, Vector4[] into, float slots)
    {
        int last = made.Length - 1, reach = Mathf.CeilToInt(slots);
        for (int i = 0; i <= last; i++)
        {
            float weights = 1f, speed = made[i].x, glass = made[i].y, factor = made[i].z;
            for (int j = 1; j < reach; j++)
            {
                float weight = 1f - j / slots;
                Vector4 before = made[Mathf.Max(i - j, 0)], after = made[Mathf.Min(i + j, last)];
                speed += (before.x + after.x) * weight;
                glass += (before.y + after.y) * weight;
                factor += (before.z + after.z) * weight;
                weights += 2f * weight;
            }
            into[i] = new Vector4(speed / weights, glass / weights, factor / weights, 0f);
        }
    }

    void Onward(long slots)
    {
        if (slots == 0) return;
        int last = by.Length - 1, on = slots > last ? last : slots < -last ? -last : (int)slots;
        if (on > 0) for (int i = 0; i <= last; i++) by[i] = by[Mathf.Min(i + on, last)];
        else for (int i = last; i >= 0; i--) by[i] = by[Mathf.Max(i + on, 0)];
    }
}
