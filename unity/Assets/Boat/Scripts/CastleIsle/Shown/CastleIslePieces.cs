using System.Collections.Generic;
using UnityEngine;

// All that is built on the castle island cut into what the game draws (#1823): each built shape one mesh's numbers, a corner with its colour, how open to the sky it is, its place on its own face in metres and its stuff by number (CastleBuilt.shader), with the distances between which it is drawn (CastleIsle.SeenFrom, SeenTo); the waters apart, still ones and running ones, each with its bed's colour and how clear it is; and which shapes are walked on as they are drawn (Solid).
public sealed class CastleIslePieces
{
    public sealed class Piece
    {
        public string name;
        public float from, to;
        public bool solid;
        public readonly List<Vector3> at = new(), up = new();
        public readonly List<Color> colour = new();
        public readonly List<Vector3> laid = new();
        public readonly List<int> tris = new();
        public Vector3 low, high;
    }

    public sealed class Water
    {
        public string name;
        public bool runs;
        public readonly List<Vector3> at = new(), up = new();
        public readonly List<Vector2> uv = new();
        public readonly List<Color> colour = new();
        public readonly List<int> tris = new();
        public Vector3 low, high;
    }

    public readonly List<Piece> pieces = new();
    public readonly List<Water> waters = new();

    public CastleIslePieces(ICastleBuilt isle)
    {
        foreach (var (name, shape) in isle.Built) Part(name, shape);
        foreach (var (name, shape) in isle.Waters) Wet(name, shape);
        foreach (var w in waters) (w.low, w.high) = Box(w.at);
    }

    public static bool Solid(string name) => name.StartsWith("terraces");

    static (Vector3, Vector3) Box(List<Vector3> at)
    {
        Vector3 low = at[0], high = at[0];
        foreach (var p in at) (low, high) = (Vector3.Min(low, p), Vector3.Max(high, p));
        return (low, high);
    }

    void Part(string name, CastleShape s)
    {
        if (s.tris.Count > 0) pieces.Add(Cut(name, s));
    }

    public static Piece Cut(string name, CastleShape s)
    {
        var piece = new Piece { name = name, from = CastleIsle.SeenFrom(name), to = CastleIsle.SeenTo(name), solid = Solid(name) };
        piece.at.AddRange(s.at);
        piece.up.AddRange(s.up);
        piece.tris.AddRange(s.tris);
        for (int k = 0; k < s.at.Count; k++)
        {
            var c = s.colour[k];
            piece.colour.Add(new Color(Mathf.Clamp01(c.r), Mathf.Clamp01(c.g), Mathf.Clamp01(c.b), s.Open(k)));
            piece.laid.Add(new Vector3(s.on[k].x, s.on[k].y, (int)s.stuff[k]));
        }
        (piece.low, piece.high) = Box(piece.at);
        return piece;
    }

    static readonly Color PaddyBed = new(0.25f, 0.22f, 0.15f, 0.62f), Gravel = new(0.34f, 0.33f, 0.28f, 0.92f);

    static Color Bed(string name, Color own) => name switch
    {
        "paddies" => PaddyBed,
        "notches" => new Color(Gravel.r, Gravel.g, Gravel.b, 0.5f),
        "streams" when own.r < 0.5f => new Color(own.r, own.g, own.b, 0.9f),
        _ => Gravel,
    };

    void Wet(string name, CastleShape s)
    {
        foreach (bool runs in new[] { false, true })
        {
            var water = new Water { name = name, runs = runs };
            var now = new Dictionary<int, int>();
            foreach (int c in s.tris)
            {
                if (s.stuff[c] == CastleIsleStuff.Fall != runs) continue;
                if (!now.TryGetValue(c, out int k))
                {
                    now[c] = k = water.at.Count;
                    water.at.Add(s.at[c]);
                    water.up.Add(s.up[c]);
                    water.uv.Add(s.on[c]);
                    water.colour.Add(Bed(name, s.colour[c]));
                }
                water.tris.Add(k);
            }
            if (water.tris.Count > 0) waters.Add(water);
        }
    }
}
