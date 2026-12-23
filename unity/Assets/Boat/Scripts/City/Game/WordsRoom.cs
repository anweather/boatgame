using System.Collections.Generic;
using UnityEngine;

// Where a line of words stands in the picture (D50), as plain sums: beside the head of whoever says it, on the side and at the height where there is room; on no face, on no other line, all of it a little inside the picture; near to, beside or below the chin and never over the head; on a cloth, with room round them for its hem. The place is kept for the whole line and moved only as far as a face that comes into it asks; when the speaker goes out of view it waits at the edge on their side. A picture is measured in its own height from its middle, x to the right and y up.
public struct WordsBox
{
    public float x, y, w, h, ahead, far, much;

    public readonly bool In(float aspect) => Mathf.Abs(x) - w < aspect * 0.5f && Mathf.Abs(y) - h < 0.5f;

    public readonly float Over(in WordsBox o) => Mathf.Max(0f, Mathf.Min(x + w, o.x + o.w) - Mathf.Max(x - w, o.x - o.w)) * Mathf.Max(0f, Mathf.Min(y + h, o.y + o.h) - Mathf.Max(y - h, o.y - o.h));

    public readonly float Apart(in WordsBox o)
    {
        float a = Mathf.Max(0f, Mathf.Abs(x - o.x) - w - o.w), b = Mathf.Max(0f, Mathf.Abs(y - o.y) - h - o.h);
        return Mathf.Sqrt(a * a + b * b);
    }
}

public readonly struct WordsView
{
    public readonly Vector3 eye, ahead, right, up;
    public readonly float tall, aspect;

    public WordsView(Vector3 eye, Quaternion look, float degrees, float aspect)
    {
        this.eye = eye;
        (ahead, right, up) = (look * Vector3.forward, look * Vector3.right, look * Vector3.up);
        tall = Mathf.Tan(degrees * 0.5f * Mathf.Deg2Rad);
        this.aspect = aspect;
    }

    public WordsView(Vector3 eye, Vector3 ahead, Vector3 right, Vector3 up, float tall, float aspect) => (this.eye, this.ahead, this.right, this.up, this.tall, this.aspect) = (eye, ahead, right, up, tall, aspect);

    public WordsBox Box(Vector3 at, Vector2 half, float size)
    {
        var d = at - eye;
        float on = Vector3.Dot(d, ahead), x = Vector3.Dot(d, right), y = Vector3.Dot(d, up), k = size / (2f * tall * Mathf.Max(on - 0.09f, 0.1f));
        var b = new WordsBox { w = half.x * k, h = half.y * k, ahead = on, far = d.magnitude, much = 1f };
        if (on > 0.12f) (b.x, b.y) = (x / (on * 2f * tall), y / (on * 2f * tall));
        else (b.x, b.y) = (x < 0f ? -9f : 9f, Mathf.Clamp(y / (Mathf.Max(Mathf.Abs(x), 0.3f) * 2f * tall), -0.4f, 0.4f));
        return b;
    }
}

public sealed class WordsRoom
{
    public const float NearTo = 1.7f, Gap = 0.012f, FaceMore = 1.12f, ClothEases = 5f;
    public static readonly Vector2 Face = new(0.1f, 0.13f), Skull = new(0.13f, 0.17f);

    struct Kept
    {
        public int s;
        public float gap;

        public static Kept Of(float a, float w, float b, float hw) => a - w >= b + hw - 1e-5f ? new Kept { s = 1, gap = Mathf.Max(0f, a - w - b - hw) } : a + w <= b - hw + 1e-5f ? new Kept { s = -1, gap = Mathf.Max(0f, b - hw - a - w) } : new Kept { gap = (a - b) / hw };

        public readonly float At(float half, float b, float hw) => s != 0 ? b + s * (hw + half + gap) : b + gap * hw;
    }

    public WordsLaid.Block block;
    public int side;
    public float em, hem;
    Kept x, y;
    Vector3 head;
    Vector2 pos;
    float share, aspect;
    int size = -1;
    bool placed;
    WordsLaid.Line line;
    string lineOf;

    public int Sides => x.s * 3 + y.s;

    static float Hides(in WordsBox a, List<WordsBox> taken)
    {
        float s = 0f;
        foreach (var b in taken)
            if (Mathf.Abs(a.x - b.x) < a.w + b.w - 1e-6f && Mathf.Abs(a.y - b.y) < a.h + b.h - 1e-6f) s += a.Over(b) * b.much + 1e-6f;
        return s;
    }

    readonly List<float> xs = new(), ys = new();

    void Rooms(float w, float h, in WordsBox by, List<WordsBox> taken, float aspect, WordsBox? more)
    {
        float mostX = aspect * 0.5f - WordsLaid.Edge - w, mostY = 0.5f - WordsLaid.Edge - h;
        xs.Clear();
        ys.Clear();
        if (mostX < 0f || mostY < 0f) return;
        void X(float v) => xs.Add(Mathf.Clamp(v, -mostX, mostX));
        void Y(float v) => ys.Add(Mathf.Clamp(v, -mostY, mostY));
        void Round(in WordsBox b)
        {
            for (int s = -1; s < 2; s += 2)
            {
                X(b.x + s * (b.w + w + Gap));
                Y(b.y + s * (b.h + h + Gap));
            }
        }
        Round(by);
        X(by.x);
        Y(by.y - 0.6f * by.h);
        Y(by.y);
        Y(by.y + 0.5f * by.h);
        foreach (var b in taken) Round(b);
        if (more is { } m)
        {
            X(m.x);
            Y(m.y);
        }
        for (int k = -2; k < 3; k++)
        {
            X(k * 0.5f * mostX);
            Y(k * 0.5f * mostY);
        }
    }

    (float w, float h, float em) Sized(WordsLaid.Block b, float capital, float k, float high, float aspect)
    {
        float e = Mathf.Max(Mathf.Min(capital * k, (aspect - 2f * WordsLaid.Edge) / (b.wide + 2f * hem) * high), WordsLaid.CapitalLeast) / high;
        return ((b.wide * 0.5f + hem) * e, (b.High * 0.5f + hem) * e, e);
    }

    static readonly float[] smaller = { 1f, 0.85f, 0.7f };

    public WordsBox? Place(string words, System.Func<char, float> advance, float high, in WordsView view, in FaceNear speaker, List<WordsBox> faces, int size, float dt, System.Func<WordsBox, float> busy = null)
    {
        if (lineOf != words) (line, lineOf) = (WordsLaid.Line.Of(words, advance), words);
        return PlaceLine(line, high, view, speaker, faces, size, dt, busy);
    }

    public WordsBox? PlaceLine(WordsLaid.Line line, float high, in WordsView view, in FaceNear speaker, List<WordsBox> faces, int size, float dt, System.Func<WordsBox, float> busy)
    {
        head = placed && (speaker.at - head).magnitude < 1f ? Vector3.Lerp(head, speaker.at, 1f - Mathf.Exp(-9f * dt)) : speaker.at;
        var by = view.Box(head, Skull, speaker.size);
        var taken = faces;
        var own = view.Box(speaker.at, Face, speaker.size * FaceMore);
        own.much = 3f;
        if (own.In(view.aspect)) taken.Add(own);
        float capital = WordsLaid.CapitalAt(by.far, view.tall, size);
        if (block == null || aspect != view.aspect || this.size != size) Choose(line, high, view, by, taken, capital, busy);
        (this.size, aspect) = (size, view.aspect);
        if (block == null) return null;
        var (w, h, e) = Sized(block, capital, share, high, view.aspect);
        em = e;
        var want = Keep(new Vector2(x.At(w, by.x, by.w), y.At(h, by.y, by.h)), w, h, by, taken, view.aspect);
        if (!placed) pos = want;
        placed = true;
        var next = (want - pos).magnitude < 0.03f ? want : Vector2.Lerp(pos, want, 1f - Mathf.Exp(-14f * dt));
        pos = Keep(next, w, h, by, taken, view.aspect);
        return new WordsBox { x = pos.x, y = pos.y, w = w, h = h, ahead = by.ahead, far = by.far, much = 1f };
    }

    public WordsBox? Hang(float w, float h, in WordsView view, in FaceNear speaker, List<WordsBox> faces, float dt)
    {
        var by = view.Box(speaker.at, Skull, speaker.size);
        if (!placed || aspect != view.aspect)
        {
            var all = new List<(float cost, WordsBox at, WordsLaid.Block block, float share, int side)>();
            Weigh(all, null, w, h, 1f, by, faces, view.aspect);
            if (all.Count == 0) return null;
            Best(all, by, null);
            aspect = view.aspect;
        }
        var want = Keep(new Vector2(x.At(w, by.x, by.w), y.At(h, by.y, by.h)), w, h, by, faces, view.aspect);
        pos = placed ? Vector2.Lerp(pos, want, 1f - Mathf.Exp(-ClothEases * dt)) : want;
        placed = true;
        var at = Keep(pos, w, h, by, faces, view.aspect);
        return new WordsBox { x = at.x, y = at.y, w = w, h = h, ahead = by.ahead, far = by.far, much = 1f };
    }

    void Choose(WordsLaid.Line line, float high, in WordsView view, in WordsBox by, List<WordsBox> taken, float capital, System.Func<WordsBox, float> busy)
    {
        var all = new List<(float cost, WordsBox at, WordsLaid.Block block, float share, int side)>();
        foreach (var b in WordsLaid.Several(line, (view.aspect - 2f * WordsLaid.Edge) * high / WordsLaid.CapitalLeast - 2f * hem))
            foreach (float k in smaller)
            {
                if (k < 1f && capital * k < WordsLaid.CapitalLeast * 0.999f) continue;
                var (w, h, _) = Sized(b, capital, k, high, view.aspect);
                Weigh(all, b, w, h, k, by, taken, view.aspect);
            }
        Best(all, by, busy);
    }

    void Weigh(List<(float cost, WordsBox at, WordsLaid.Block block, float share, int side)> all, WordsLaid.Block b, float w, float h, float k, in WordsBox by, List<WordsBox> taken, float aspect)
    {
        Rooms(w, h, by, taken, aspect, null);
        foreach (float px in xs)
            foreach (float py in ys)
            {
                var at = new WordsBox { x = px, y = py, w = w, h = h, ahead = by.ahead, far = by.far };
                float hides = Hides(at, taken);
                int s = px - w >= by.x + by.w ? 1 : px + w <= by.x - by.w ? -1 : 0;
                bool below = py + h <= by.y - by.h * 0.5f, near = by.far < NearTo;
                float cost = hides * 4000f + (hides > 0f ? 60f : 0f) + at.Apart(by) * 7f + Mathf.Max(0f, 2f * w - aspect * 0.62f) * 1.5f + (b == null ? 0f : Mathf.Max(0, b.lines - 3) * 0.12f + b.uneven * 0.3f) + (1f - k) * 3f
                    + (s != 0 ? Mathf.Abs(py - by.y) * 0.8f : below ? 0.16f : 0.1f) + (near && s == 0 && !below ? 6f : 0f) + (near && s != 0 && py - h > by.y ? 2f : 0f) - (s != 0 && (by.x > 0f ? -1 : 1) == s ? 0.05f : 0f) + Mathf.Abs(px) * 0.05f;
                all.Add((cost, at, b, k, s));
            }
    }

    void Best(List<(float cost, WordsBox at, WordsLaid.Block block, float share, int side)> all, in WordsBox by, System.Func<WordsBox, float> busy)
    {
        all.Sort((a, b) => a.cost.CompareTo(b.cost));
        float least = float.PositiveInfinity;
        for (int i = 0; i < all.Count && i < 10; i++)
        {
            float cost = all[i].cost + (busy?.Invoke(all[i].at) ?? 0f);
            if (cost >= least) continue;
            least = cost;
            var (_, at, b, k, s) = all[i];
            (block, share, side) = (b, k, s);
            (x, y) = (Kept.Of(at.x, at.w, by.x, by.w), Kept.Of(at.y, at.h, by.y, by.h));
        }
        placed = false;
    }

    Vector2 Keep(Vector2 want, float w, float h, in WordsBox by, List<WordsBox> taken, float aspect)
    {
        float mostX = Mathf.Max(0f, aspect * 0.5f - WordsLaid.Edge - w), mostY = Mathf.Max(0f, 0.5f - WordsLaid.Edge - h);
        var near = new WordsBox { x = Mathf.Clamp(want.x, -mostX, mostX), y = Mathf.Clamp(want.y, -mostY, mostY), w = w, h = h };
        if (Hides(near, taken) <= 0f) return new Vector2(near.x, near.y);
        Rooms(w, h, by, taken, aspect, near);
        float least = float.PositiveInfinity;
        var best = new Vector2(near.x, near.y);
        foreach (float px in xs)
            foreach (float py in ys)
            {
                float hides = Hides(new WordsBox { x = px, y = py, w = w, h = h }, taken), cost = hides * 4000f + (hides > 0f ? 60f : 0f) + new Vector2(px - near.x, py - near.y).magnitude;
                if (cost < least) (least, best) = (cost, new Vector2(px, py));
            }
        return best;
    }
}
