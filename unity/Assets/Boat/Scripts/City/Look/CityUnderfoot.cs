using System.Collections.Generic;
using UnityEngine;

// What feet stand on in a great city (#1790, brief 503): the ground, and over it every level thing laid to be walked on: a bay of a boardwalk and its steps, a hulk city's planks and its market's decks. Whoever places a person, a bench, a sign or a stall asks At, so none stands inside the boards or on the sea's floor beneath them.
public sealed class CityUnderfoot
{
    const float Cell = 8f, Edge = 0.04f;

    readonly struct Deck
    {
        public readonly Vector2 from, along;
        public readonly float length, half, y, rise;

        public Deck(Vector2 from, Vector2 to, float half, float y, float to_)
        {
            this.from = from;
            length = (to - from).magnitude;
            along = length > 1e-4f ? (to - from) / length : Vector2.up;
            this.half = half;
            this.y = y;
            rise = to_ - y;
        }

        public Off Beside(Vector2 p)
        {
            var d = p - from;
            float t = Vector2.Dot(d, along), on = Mathf.Clamp(t, 0f, length), side = Mathf.Max(0f, Mathf.Abs(d.x * along.y - d.y * along.x) - half), past = t - on;
            return new Off(Mathf.Sqrt(side * side + past * past), y + rise * on / Mathf.Max(length, 1e-4f));
        }

        public bool Holds(Vector2 p, out float top)
        {
            var d = p - from;
            float t = Vector2.Dot(d, along);
            top = y + rise * Mathf.Clamp01(t / Mathf.Max(length, 1e-4f));
            return t >= -Edge && t <= length + Edge && Mathf.Abs(d.x * along.y - d.y * along.x) <= half + Edge;
        }
    }

    readonly struct Off
    {
        public readonly float far, y;

        public Off(float far, float y) => (this.far, this.y) = (far, y);
    }

    readonly System.Func<Vector2, float> ground;
    readonly Dictionary<(int, int), List<Deck>> cells = new();

    public CityUnderfoot(System.Func<Vector2, float> ground) => this.ground = ground;

    public int Count { get; private set; }

    PavedStreets paved;

    public void Paved(PavedStreets with) => paved = with;

    public void Add(Vector2 from, Vector2 to, float half, float y) => Add(from, to, half, y, y);

    public void Add(Vector2 from, Vector2 to, float half, float y, float yTo)
    {
        var deck = new Deck(from, to, half, y, yTo);
        var reach = Vector2.one * (half + Edge);
        Vector2 lo = Vector2.Min(from, to) - reach, hi = Vector2.Max(from, to) + reach;
        for (int j = Mathf.FloorToInt(lo.y / Cell); j <= Mathf.FloorToInt(hi.y / Cell); j++)
            for (int i = Mathf.FloorToInt(lo.x / Cell); i <= Mathf.FloorToInt(hi.x / Cell); i++)
            {
                if (!cells.TryGetValue((i, j), out var list)) cells[(i, j)] = list = new List<Deck>();
                list.Add(deck);
            }
        Count++;
    }

    public bool On(Vector2 p, out float top)
    {
        top = float.MinValue;
        if (paved != null && paved.Top(p, out float flags)) top = flags;
        if (!cells.TryGetValue((Mathf.FloorToInt(p.x / Cell), Mathf.FloorToInt(p.y / Cell)), out var list)) return top > float.MinValue;
        foreach (var d in list)
            if (d.Holds(p, out float y)) top = Mathf.Max(top, y);
        return top > float.MinValue;
    }

    public float? OnBoards(Vector2 p)
    {
        float top = float.MinValue;
        if (cells.TryGetValue((Mathf.FloorToInt(p.x / Cell), Mathf.FloorToInt(p.y / Cell)), out var list))
            foreach (var d in list)
                if (d.Holds(p, out float y)) top = Mathf.Max(top, y);
        return top > float.MinValue ? top : null;
    }

    public const float AGap = 3f;

    static Off Nearer(List<Deck> decks, Vector2 p, Off least)
    {
        foreach (var d in decks)
            if (d.Beside(p) is var off && off.far < least.far) least = off;
        return least;
    }

    public float? OverAGap(Vector2 p)
    {
        var least = new Off(AGap, float.NaN);
        int i = Mathf.FloorToInt(p.x / Cell), j = Mathf.FloorToInt(p.y / Cell);
        for (int k = 0; k < 9; k++)
            if (cells.TryGetValue((i + k % 3 - 1, j + k / 3 - 1), out var list)) least = Nearer(list, p, least);
        return float.IsNaN(least.y) ? null : least.y;
    }

    public float Feet(Vector2 p, float bare, float sea) => On(p, out float top) ? Mathf.Max(top, bare) : bare < sea ? OverAGap(p) ?? bare : bare;

    public float At(Vector2 p) => On(p, out float top) ? Mathf.Max(top, ground(p)) : ground(p);
}
