using System;
using System.Collections.Generic;
using UnityEngine;

// The points of a fresh city's way (#1792), kept so that how far a place is from the way is known without walking all of it: its stretches lie ready as plain numbers in parts of Each, every part with the box round it, and a part whose box is farther off than what is found already is passed over. The answer is that of the whole walk to the bit, the first of two stretches as near as each other too: a box is passed over only when it is farther by more than Slack, and that is more than single precision loses here. A point put in or moved makes the numbers again at the next question.
public sealed class WayLine
{
    public const int Each = 8;
    public const float Slack = 0.02f;

    Vector3[] at = new Vector3[16];
    float[] fromX, fromY, alongX, alongY, under, boxes;
    float lowX, lowY, highX, highY;
    bool ready;

    public int Count { get; private set; }

    public Vector3 this[int k]
    {
        get => k >= 0 && k < Count ? at[k] : throw new ArgumentOutOfRangeException(nameof(k));
        set
        {
            if (k < 0 || k >= Count) throw new ArgumentOutOfRangeException(nameof(k));
            at[k] = value;
            ready = false;
        }
    }

    public void Add(Vector3 p) => Insert(Count, p);

    public void Insert(int k, Vector3 p)
    {
        if (Count == at.Length) Array.Resize(ref at, Count * 2);
        Array.Copy(at, k, at, k + 1, Count - k);
        at[k] = p;
        Count++;
        ready = false;
    }

    public void Clear() => (Count, ready) = (0, false);

    public Vector2 Flat(int k) => k >= 0 && k < Count ? new Vector2(at[k].x, at[k].z) : throw new ArgumentOutOfRangeException(nameof(k));

    public IEnumerable<Vector3> Points
    {
        get
        {
            for (int k = 0; k < Count; k++) yield return at[k];
        }
    }

    void Ready()
    {
        int many = Math.Max(0, Count - 1), parts = (many + Each - 1) / Each;
        if (fromX == null || fromX.Length < many) (fromX, fromY, alongX, alongY, under) = (new float[many], new float[many], new float[many], new float[many], new float[many]);
        if (boxes == null || boxes.Length < parts * 4) boxes = new float[parts * 4];
        (lowX, lowY, highX, highY) = (float.MaxValue, float.MaxValue, float.MinValue, float.MinValue);
        for (int part = 0; part < parts; part++) Boxed(part, Math.Min(many, (part + 1) * Each));
        ready = true;
    }

    void Boxed(int part, int to)
    {
        float left = float.MaxValue, low = float.MaxValue, right = float.MinValue, high = float.MinValue;
        for (int k = part * Each; k < to; k++)
        {
            Vector2 a = new(at[k].x, at[k].z), b = new(at[k + 1].x, at[k + 1].z), ab = b - a;
            (fromX[k], fromY[k], alongX[k], alongY[k], under[k]) = (a.x, a.y, ab.x, ab.y, Mathf.Max(ab.sqrMagnitude, 1e-6f));
            (left, right) = (Math.Min(left, Math.Min(a.x, b.x)), Math.Max(right, Math.Max(a.x, b.x)));
            (low, high) = (Math.Min(low, Math.Min(a.y, b.y)), Math.Max(high, Math.Max(a.y, b.y)));
        }
        (boxes[part * 4], boxes[part * 4 + 1], boxes[part * 4 + 2], boxes[part * 4 + 3]) = (left, low, right, high);
        (lowX, lowY, highX, highY) = (Math.Min(lowX, left), Math.Min(lowY, low), Math.Max(highX, right), Math.Max(highY, high));
    }

    float ToTheBox(int part, float x, float y)
    {
        int b = part * 4;
        float dx = x < boxes[b] ? boxes[b] - x : x > boxes[b + 2] ? x - boxes[b + 2] : 0f, dy = y < boxes[b + 1] ? boxes[b + 1] - y : y > boxes[b + 3] ? y - boxes[b + 3] : 0f;
        return dx * dx + dy * dy;
    }

    float NearestIn(int part, float x, float y, float best, ref int found, ref float share)
    {
        for (int k = part * Each, to = Math.Min(Count - 1, k + Each); k < to; k++)
        {
            float ax = fromX[k], ay = fromY[k], bx = alongX[k], by = alongY[k], t = ((x - ax) * bx + (y - ay) * by) / under[k];
            if (t < 0f) t = 0f;
            else if (t > 1f) t = 1f;
            float dx = ax + bx * t - x, dy = ay + by * t - y, d = dx * dx + dy * dy;
            if (d >= best) continue;
            (best, found, share) = (d, k, t);
        }
        return best;
    }

    public float Nearest(Vector2 p, out int stretch, out float share)
    {
        if (!ready) Ready();
        (stretch, share) = (-1, 0f);
        int parts = (Count - 1 + Each - 1) / Each;
        float best = float.MaxValue;
        if (parts <= 1) return parts < 1 ? best : NearestIn(0, p.x, p.y, best, ref stretch, ref share);
        int near = 0;
        float least = float.MaxValue;
        for (int part = 0; part < parts; part++)
            if (ToTheBox(part, p.x, p.y) is var off && off < least) (near, least) = (part, off);
        int any = 0;
        float some = 0f, within = (float)Math.Sqrt(NearestIn(near, p.x, p.y, best, ref any, ref some)) + Slack;
        for (int part = 0; part < parts; part++)
            if (part == near || ToTheBox(part, p.x, p.y) <= within * within) best = NearestIn(part, p.x, p.y, best, ref stretch, ref share);
        return best;
    }

    public bool Within(Vector2 p, float reach)
    {
        if (!ready) Ready();
        float wide = reach + Slack, x = p.x, y = p.y;
        if (Count < 2 || x < lowX - wide || y < lowY - wide || x > highX + wide || y > highY + wide) return false;
        int stretch = 0;
        float share = 0f, best = float.MaxValue;
        for (int part = 0; part * Each < Count - 1; part++)
        {
            if (ToTheBox(part, x, y) > wide * wide) continue;
            best = NearestIn(part, x, y, best, ref stretch, ref share);
            if (Mathf.Sqrt(best) < reach) return true;
        }
        return false;
    }
}
