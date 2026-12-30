using System.Collections.Generic;
using UnityEngine;

// What a crowd holds, works at and eats from, in one mesh (#607): each thing's corners put where it is this frame, those that throw a shade first, so that one draw shows them all and one more throws every shade. A thing that has not moved since the last frame is not laid again, so a supper on its cloth costs nothing. Places are from Middle, a corner of a wide square of the world near the eye, for a hand's thing is finer than a number that far out can say. Plain sums; HeldTogetherDrawn hands them over.
public sealed class HeldTogether
{
    public const float Square = 64f;

    readonly struct Lies
    {
        public readonly int shape;
        public readonly Vector3 at;
        public readonly Quaternion turn;
        public readonly float size;

        public Lies(int shape, Vector3 at, Quaternion turn, float size) => (this.shape, this.at, this.turn, this.size) = (shape, at, turn, size);

        public bool Is(in Lies o) => shape == o.shape && size == o.size && at.x == o.at.x && at.y == o.at.y && at.z == o.at.z && turn.x == o.turn.x && turn.y == o.turn.y && turn.z == o.turn.z && turn.w == o.turn.w;
    }

    readonly List<HeldCorner[]> shapes = new();
    readonly List<float> round = new();
    readonly List<Lies> casts = new(), only = new(), was = new();
    Vector3 castLo, castHi;

    public HeldCorner[] corners = new HeldCorner[0];
    public Vector3 Middle { get; private set; }
    public int Count { get; private set; }
    public int Casting { get; private set; }
    public int DirtyFrom { get; private set; }
    public int DirtyTo { get; private set; }
    public Vector3 Lo { get; private set; }
    public Vector3 Hi { get; private set; }
    public (Vector3 lo, Vector3 hi) CastBounds => (castLo, castHi);

    public int Add(HeldShape s)
    {
        var all = new HeldCorner[s.points.Count];
        float far = 0f;
        for (int i = 0; i < all.Length; i++)
        {
            all[i] = new HeldCorner { at = s.points[i], way = s.normals[i], square = new Vector2((System.Array.IndexOf(PersonThings.Colours, s.colours[i]) + 0.5f) / PersonThings.Colours.Length, 0.5f) };
            far = Mathf.Max(far, s.points[i].magnitude);
        }
        shapes.Add(all);
        round.Add(far);
        return shapes.Count - 1;
    }

    public float Round(int shape) => round[shape];

    public void Begin(Vector3 eye)
    {
        casts.Clear();
        only.Clear();
        var middle = new Vector3(Mathf.Round(eye.x / Square), Mathf.Round(eye.y / Square), Mathf.Round(eye.z / Square)) * Square;
        if ((middle - Middle).sqrMagnitude < 1f) return;
        Middle = middle;
        was.Clear();
    }

    public void Put(int shape, Vector3 at, Quaternion turn, float size, bool shades) => (shades ? casts : only).Add(new Lies(shape, at, turn, size));

    public void End()
    {
        (DirtyFrom, DirtyTo, Count) = (int.MaxValue, 0, 0);
        Lo = castLo = Vector3.one * float.MaxValue;
        Hi = castHi = Vector3.one * float.MinValue;
        int need = 0, nth = 0;
        foreach (var l in casts) need += shapes[l.shape].Length;
        Casting = need;
        foreach (var l in only) need += shapes[l.shape].Length;
        if (corners.Length < need)
        {
            corners = new HeldCorner[Mathf.Max(need, corners.Length * 2)];
            was.Clear();
        }
        bool same = true;
        foreach (var l in casts) Lay(l, nth++, ref same);
        (castLo, castHi) = (Lo, Hi);
        foreach (var l in only) Lay(l, nth++, ref same);
        if (was.Count > nth) was.RemoveRange(nth, was.Count - nth);
    }

    void Lay(in Lies l, int nth, ref bool same)
    {
        var shape = shapes[l.shape];
        var reach = Vector3.one * (round[l.shape] * l.size);
        Lo = Vector3.Min(Lo, l.at - reach);
        Hi = Vector3.Max(Hi, l.at + reach);
        int from = Count;
        Count += shape.Length;
        bool known = nth < was.Count;
        if (same && known && was[nth].Is(l)) return;
        same &= known && shapes[was[nth].shape].Length == shape.Length;
        if (known) was[nth] = l;
        else was.Add(l);
        Vector3 at = l.at - Middle, x = l.turn * Vector3.right, y = l.turn * Vector3.up, z = l.turn * Vector3.forward;
        for (int i = 0; i < shape.Length; i++)
        {
            ref readonly var c = ref shape[i];
            float px = c.at.x * l.size, py = c.at.y * l.size, pz = c.at.z * l.size;
            corners[from + i] = new HeldCorner
            {
                at = new Vector3(at.x + x.x * px + y.x * py + z.x * pz, at.y + x.y * px + y.y * py + z.y * pz, at.z + x.z * px + y.z * py + z.z * pz),
                way = new Vector3(x.x * c.way.x + y.x * c.way.y + z.x * c.way.z, x.y * c.way.x + y.y * c.way.y + z.y * c.way.z, x.z * c.way.x + y.z * c.way.y + z.z * c.way.z),
                square = c.square,
            };
        }
        DirtyFrom = Mathf.Min(DirtyFrom, from);
        DirtyTo = Mathf.Max(DirtyTo, from + shape.Length);
    }
}
