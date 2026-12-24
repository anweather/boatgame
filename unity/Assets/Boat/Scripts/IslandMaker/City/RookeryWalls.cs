using System;
using System.Collections.Generic;
using UnityEngine;

// The bird cliffs' walls as their painting reads them: the cliff's face in stretches and each white stack, every wall unrolled to its run (metres along) and its height, with its beds' ledges, how thickly birds sit on each, where water runs, where people live and dig, its dark foot and its turf, all from the sums its shape is made by (RookeryFace, RookeryShelf); and where on the painting each wall lies (Uv), the town's own cliff finer than the wild one.
public sealed class RookeryWall
{
    public const float Step = 0.5f;
    public readonly int band;
    public readonly float left, across, from, to;
    public readonly int beds;
    public readonly List<RookeryFace.Room> fronts;
    public readonly Func<float, float, float> cheek;
    readonly int columns;
    readonly float[] lines, birds, soft, wet, lived, colony, ledge, foot, lip;
    readonly Dictionary<(int, int), List<Vector2>> seats = new();

    public RookeryWall(int band, float left, float across, float from, float to, int beds, Func<float, int, (float low, float birds, float soft, float ledge)> bed, Func<float, float, float> wet, Func<float, float, float> lived, Func<float, float, float> colony, Func<float, float> foot, Func<float, float> lip, IEnumerable<Vector2> seats, List<RookeryFace.Room> fronts = null, Func<float, float, float> cheek = null)
    {
        this.fronts = fronts ?? new List<RookeryFace.Room>();
        this.cheek = cheek;
        (this.band, this.left, this.across, this.from, this.to, this.beds) = (band, left, across, from, to, beds);
        columns = Mathf.CeilToInt((to - from) / Step) + 1;
        lines = new float[columns * (beds + 1)];
        birds = new float[lines.Length];
        soft = new float[lines.Length];
        ledge = new float[lines.Length];
        this.wet = new float[lines.Length];
        this.lived = new float[lines.Length];
        this.colony = new float[lines.Length];
        this.foot = new float[columns];
        this.lip = new float[columns];
        for (int c = 0; c < columns; c++)
        {
            float s = Mathf.Min(to, from + c * Step);
            this.foot[c] = foot(s);
            this.lip[c] = lip(s);
            for (int b = 0; b <= beds; b++)
            {
                int i = c * (beds + 1) + b;
                (lines[i], birds[i], soft[i], ledge[i]) = bed(s, b);
                this.wet[i] = wet(s, lines[i]);
                this.lived[i] = lived(s, lines[i]);
                this.colony[i] = colony(s, lines[i]);
            }
        }
        foreach (var at in seats)
        {
            var cell = (Mathf.FloorToInt(at.x), Mathf.FloorToInt(at.y));
            if (!this.seats.TryGetValue(cell, out var here)) this.seats[cell] = here = new List<Vector2>();
            here.Add(at);
        }
    }

    public Vector2 Uv(float s, float y) => new(left + across * (s - from) / (to - from), (band + (y - RookeryFacePaint.Low) / RookeryFacePaint.High) / RookeryFacePaint.Bands);

    public readonly struct Here
    {
        readonly RookeryWall w;
        readonly int c;
        readonly float f;

        public Here(RookeryWall w, float s)
        {
            this.w = w;
            float x = Mathf.Clamp((s - w.from) / Step, 0f, w.columns - 1.001f);
            c = (int)x;
            f = x - c;
        }

        float Of(float[] a, int b) => Mathf.Lerp(a[c * (w.beds + 1) + b], a[(c + 1) * (w.beds + 1) + b], f);

        public float Line(int b) => Of(w.lines, b);
        public float Ledge(int b) => Of(w.ledge, b);
        public float Birds(int b) => Of(w.birds, b);
        public float Soft(int b) => Of(w.soft, b);
        public float Wet(int b) => Of(w.wet, b);
        public float Lived(int b) => Of(w.lived, b);
        public float Colony(int b) => Of(w.colony, b);
        public float Foot => Mathf.Lerp(w.foot[c], w.foot[c + 1], f);
        public float Lip => Mathf.Lerp(w.lip[c], w.lip[c + 1], f);

        public int BedAt(float y)
        {
            int lo = 0, hi = w.beds;
            while (hi - lo > 1)
            {
                int mid = (lo + hi) / 2;
                if (Line(mid) <= y) lo = mid;
                else hi = mid;
            }
            return lo;
        }
    }

    public Vector2? SeatNear(float s, float y)
    {
        int i = Mathf.FloorToInt(s), j = Mathf.FloorToInt(y);
        for (int a = -1; a <= 1; a++)
            for (int b = -1; b <= 0; b++)
                if (seats.TryGetValue((i + a, j + b), out var here))
                    foreach (var at in here)
                        if (Mathf.Abs(s - at.x) < 0.26f && y > at.y - 0.05f && y < at.y + 0.75f) return new Vector2(s - at.x, y - at.y);
        return null;
    }
}
