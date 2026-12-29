using System.Collections.Generic;
using UnityEngine;

// All that is built on the castle island cut into what the game draws (#1823): each built shape parted by what it wears (CastleWear), a mesh's numbers each, with the distances between which it is drawn (CastleIsle.SeenFrom, SeenTo); the waters apart, still ones and running ones, as the game's own water asks for them; and which pieces feet stand on that no box stands for, the terraces' banks. Worked out on a worker.
public sealed class CastlePieces
{
    public sealed class Piece
    {
        public string name;
        public CastleWear wear;
        public float from, to;
        public bool solid;
        public readonly List<Vector3> at = new(), up = new();
        public readonly List<int> tris = new();
        public Vector3 low, high;
    }

    public sealed class Water
    {
        public string name;
        public bool runs;
        public readonly List<Vector3> at = new(), up = new();
        public readonly List<Vector2> uv = new();
        public readonly List<int> tris = new();
        public Vector3 low, high;
    }

    public readonly List<Piece> pieces = new();
    public readonly List<Water> waters = new();

    public CastlePieces(ICastleBuilt isle)
    {
        foreach (var (name, shape) in isle.Built) Part(name, shape);
        foreach (var (name, shape) in isle.Waters) Wet(name, shape);
        foreach (var p in pieces) (p.low, p.high) = Box(p.at);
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
        var by = new Dictionary<int, Piece>();
        for (int t = 0; t < s.tris.Count; t += 3)
        {
            int a = s.tris[t];
            var wear = CastleWear.Of(s.stuff[a], Color.Lerp(s.colour[a], s.colour[s.tris[t + 2]], 0.5f));
            if (!by.TryGetValue(wear.Key, out var piece))
            {
                by[wear.Key] = piece = new Piece { name = name, wear = wear, from = CastleIsle.SeenFrom(name), to = CastleIsle.SeenTo(name), solid = Solid(name) };
                pieces.Add(piece);
            }
            for (int k = 0; k < 3; k++)
            {
                int c = s.tris[t + k];
                piece.tris.Add(piece.at.Count);
                piece.at.Add(s.at[c]);
                piece.up.Add(s.up[c]);
            }
        }
    }

    void Wet(string name, CastleShape s)
    {
        foreach (bool runs in new[] { false, true })
        {
            var water = new Water { name = name, runs = runs };
            var now = new Dictionary<int, int>();
            foreach (int c in s.tris)
            {
                if (s.stuff[c] == CastleStuff.Fall != runs) continue;
                if (!now.TryGetValue(c, out int k))
                {
                    now[c] = k = water.at.Count;
                    water.at.Add(s.at[c]);
                    water.up.Add(s.up[c]);
                    water.uv.Add(s.on[c]);
                }
                water.tris.Add(k);
            }
            if (water.tris.Count > 0) waters.Add(water);
        }
    }
}
