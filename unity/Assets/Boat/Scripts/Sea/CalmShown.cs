using UnityEngine;

// The calm as the sea shows it. The calm is worked out anew every so often for where the eye is (CalmWater.Make): laid at once, an eye in flight saw the whole sea go from glass to ruffled in one frame, so what is shown goes over to each new one in a few seconds.
public sealed class CalmShown
{
    public const float GoesOver = 1.2f, LeastShown = 0.002f;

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

    void Onward(long slots)
    {
        if (slots == 0) return;
        int last = by.Length - 1, on = slots > last ? last : slots < -last ? -last : (int)slots;
        if (on > 0) for (int i = 0; i <= last; i++) by[i] = by[Mathf.Min(i + on, last)];
        else for (int i = last; i >= 0; i--) by[i] = by[Mathf.Max(i + on, 0)];
    }
}
