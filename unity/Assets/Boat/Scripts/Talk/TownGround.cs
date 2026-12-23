using System.Collections.Generic;
using UnityEngine;

// The ground a town's people stand and walk on (K33), plain data the game (or a tool, from the island maker's plan) fills beside the TalkTown: each building's footprint (a box on the ground, its door on its front) and the floors of its rooms as the city drew them (C59: inside, and every one in indoors; no one is stood there yet) and the places at the pieces furnishing them (C64: uses, each where a person sits, lies, kneels or stands at a piece, facing its way, named by the piece and the pose), the play greens and open plots (C50) children play on, the landward wall's lines and their gates (C52), the benches, the market's stalls and the well-head, and where the land is dry on a lattice of LatticeMetres (the sea and the lakes wet; a street, a quay or a bridge always dry). For a village (#1556): a round hut's footprint is round, the things people walk round (things), the ground they cross but never stand or sit on (clear: before a door, a mat laid out), and the mats laid round its fire of an evening (mats). The crowd (CityCrowd) keeps everyone out of the buildings, the wall and the water by it.
public sealed class TalkBox
{
    public Vector2 at, front = Vector2.up;
    public float width, depth;
    public string what;
    public bool round;
    public readonly List<TalkBox> inside = new();

    public Vector2 Front => front.sqrMagnitude > 1e-6f ? front.normalized : Vector2.up;

    public Vector2 Side
    {
        get
        {
            var f = Front;
            return new Vector2(f.y, -f.x);
        }
    }

    public Vector2 Door => at + Front * (depth * 0.5f);

    public float Outside(Vector2 p)
    {
        var d = p - at;
        if (round) return Mathf.Max(0f, d.magnitude - width * 0.5f);
        float x = Mathf.Max(0f, Mathf.Abs(Vector2.Dot(d, Side)) - width * 0.5f), y = Mathf.Max(0f, Mathf.Abs(Vector2.Dot(d, Front)) - depth * 0.5f);
        return Mathf.Sqrt(x * x + y * y);
    }

    public bool Holds(Vector2 p, float pad = 0f)
    {
        var d = p - at;
        if (round) return d.magnitude < width * 0.5f + pad;
        return Mathf.Abs(Vector2.Dot(d, Side)) < width * 0.5f + pad && Mathf.Abs(Vector2.Dot(d, Front)) < depth * 0.5f + pad;
    }

    public Vector2 Within(float u, float v, float margin)
    {
        float hw = Mathf.Max(0f, width * 0.5f - margin), hd = Mathf.Max(0f, depth * 0.5f - margin);
        return at + Side * ((u * 2f - 1f) * hw) + Front * ((v * 2f - 1f) * hd);
    }
}

public sealed class TalkGate
{
    public Vector2 at, along = Vector2.right;
    public float width;

    public float Along(Vector2 p) => Mathf.Abs(Vector2.Dot(p - at, along.sqrMagnitude > 1e-6f ? along.normalized : Vector2.right));
}

public sealed class TalkWall
{
    public readonly List<Vector2> line = new();
    public bool closed;
    public float inner, outer;

    public IEnumerable<(Vector2 a, Vector2 b)> Segments()
    {
        for (int k = 1; k < line.Count; k++) yield return (line[k - 1], line[k]);
        if (closed && line.Count > 2) yield return (line[line.Count - 1], line[0]);
    }

    public float Distance(Vector2 p)
    {
        float best = float.PositiveInfinity;
        foreach (var (a, b) in Segments()) best = Mathf.Min(best, TalkStreet.Segment(p, a, b));
        return best;
    }
}

public sealed class TalkThing
{
    public Vector2 at, facing = Vector2.up;
    public string what;
}

public sealed class TownGround
{
    public const float LatticeMetres = 1f;

    public readonly List<TalkBox> buildings = new(), greens = new(), open = new(), indoors = new(), things = new(), clear = new();
    public readonly List<TalkWall> walls = new();
    public readonly List<TalkGate> gates = new();
    public readonly List<TalkThing> benches = new(), stalls = new(), wells = new(), tables = new(), tableBenches = new(), innLights = new(), uses = new(), mats = new();
    public float marketRadius = 30f;
    public Vector2 origin;
    public int across, up;
    public bool[] dry;

    public void Lattice(Vector2 lo, Vector2 hi)
    {
        origin = lo;
        across = Mathf.CeilToInt((hi.x - lo.x) / LatticeMetres) + 1;
        up = Mathf.CeilToInt((hi.y - lo.y) / LatticeMetres) + 1;
        dry = new bool[across * up];
    }

    public Vector2 Point(int i, int j) => origin + new Vector2(i, j) * LatticeMetres;

    bool DryAt(int i, int j) => i >= 0 && j >= 0 && i < across && j < up && dry[j * across + i];

    public bool Dry(Vector2 p)
    {
        if (dry == null) return true;
        float x = (p.x - origin.x) / LatticeMetres, y = (p.y - origin.y) / LatticeMetres;
        int i = Mathf.FloorToInt(x), j = Mathf.FloorToInt(y);
        return DryAt(i, j) && DryAt(i + 1, j) && DryAt(i, j + 1) && DryAt(i + 1, j + 1);
    }

    public bool InGate(Vector2 p, float pad = 0f)
    {
        foreach (var g in gates)
            if ((p - g.at).magnitude < g.width + 20f && g.Along(p) <= g.width * 0.5f - pad) return true;
        return false;
    }

    public bool InWall(Vector2 p, float pad = 0f, bool ditch = false)
    {
        foreach (var w in walls)
            if (w.Distance(p) < (ditch ? w.outer : w.inner) + pad && !InGate(p, pad)) return true;
        return false;
    }

    public TalkBox BuildingAt(Vector2 p, float pad = 0f)
    {
        foreach (var b in buildings)
            if (b.Holds(p, pad)) return b;
        return null;
    }

    public TalkBox PlayNear(Vector2 p, float within)
    {
        TalkBox best = null;
        float d = within;
        foreach (var list in new[] { greens, open })
        {
            foreach (var b in list)
            {
                float e = (b.at - p).magnitude * (list == open ? 1.25f : 1f);
                if (e < d)
                {
                    d = e;
                    best = b;
                }
            }
        }
        return best;
    }
}
