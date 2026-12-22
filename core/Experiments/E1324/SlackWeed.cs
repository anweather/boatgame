// The weed and drift lying in a wind belts' slack (E1324): mats of floating weed and a little drift (fronds, coconuts, planks), laid by the seed in square cells, thickest over the belts' edge and fading to none a kilometre into each belt past the slack; each piece a flat shape on the sea with its length, width, turn and how high it stands above the water.
using System.Collections.Generic;
using UnityEngine;

public sealed class DriftKind
{
    public string name;
    public float perKm2, shortest, longest, wide, top, contrast;
    public Color colour;
    public bool rows;
}

public struct Piece
{
    public Vector2 at;
    public float length, width, turn;
    public DriftKind kind;
}

public sealed class SlackWeed
{
    public const float Cell = 200f, Fades = 1000f, SaltOf = 1324f;
    public const int Tries = 8;

    public static readonly DriftKind Mat = new() { name = "weed mat", perKm2 = 80f, shortest = 2f, longest = 8f, wide = 0.45f, top = 0.06f, contrast = 0.4f, colour = new Color(0.66f, 0.5f, 0.16f) };
    public static readonly DriftKind Frond = new() { name = "frond", perKm2 = 10f, shortest = 1f, longest = 3f, wide = 0.3f, top = 0.08f, contrast = 0.5f, colour = new Color(0.72f, 0.66f, 0.38f) };
    public static readonly DriftKind Coconut = new() { name = "coconut", perKm2 = 5f, shortest = 0.28f, longest = 0.28f, wide = 1f, top = 0.12f, contrast = 0.5f, colour = new Color(0.32f, 0.22f, 0.12f) };
    public static readonly DriftKind Plank = new() { name = "plank", perKm2 = 3f, shortest = 1.5f, longest = 4f, wide = 0.08f, top = 0.1f, contrast = 0.5f, colour = new Color(0.45f, 0.36f, 0.26f) };
    public static readonly DriftKind Row = new() { name = "weed row", perKm2 = 8f, shortest = 20f, longest = 60f, wide = 0.06f, top = 0.06f, contrast = 0.4f, colour = new Color(0.66f, 0.5f, 0.16f), rows = true };

    public static readonly DriftKind[] Scattered = { Mat, Frond, Coconut, Plank };
    public static readonly DriftKind[] InRows = { Row, Frond, Coconut, Plank };

    public readonly int seed;
    public readonly WindBelts belts;
    public readonly bool held;
    public readonly float rate;
    public readonly DriftKind[] kinds;

    public SlackWeed(int seed, WindBelts belts, DriftKind[] kinds, float rate = 1f, bool held = false)
    {
        this.seed = seed;
        this.belts = belts;
        this.kinds = kinds;
        this.rate = rate;
        this.held = held;
    }

    public static float Profile(float fromEdge, bool held) => held
        ? 1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(WindBelts.Slack, WindBelts.Slack + Fades, fromEdge))
        : 1f - Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(fromEdge / (WindBelts.Slack + Fades)));

    public float Thickness(Vector2 at) => Profile(belts.FromEdge(at), held) * (1f - WindBelts.EdgeShare(at));

    float U(int i, int j, int k) => Seeded.Unit(seed + 7919 * (int)SaltOf, i, j, k);

    public List<Piece> Lay(Vector2 from, Vector2 to)
    {
        var all = new List<Piece>();
        int i0 = Mathf.FloorToInt(from.x / Cell), i1 = Mathf.FloorToInt(to.x / Cell), j0 = Mathf.FloorToInt(from.y / Cell), j1 = Mathf.FloorToInt(to.y / Cell);
        for (int i = i0; i <= i1; i++)
            for (int j = j0; j <= j1; j++)
                for (int k = 0; k < kinds.Length; k++)
                {
                    var kind = kinds[k];
                    float each = kind.perKm2 * rate * Cell * Cell / 1e6f / Tries;
                    for (int n = 0; n < Tries; n++)
                    {
                        int salt = k * 100 + n * 10;
                        var at = new Vector2((i + U(i, j, salt + 1)) * Cell, (j + U(i, j, salt + 2)) * Cell);
                        if (U(i, j, salt) >= each * Thickness(at)) continue;
                        float length = Mathf.Lerp(kind.shortest, kind.longest, U(i, j, salt + 3));
                        float turn = kind.rows ? RowTurn(at) + (U(i, j, salt + 4) - 0.5f) * 30f : U(i, j, salt + 4) * 180f;
                        float width = kind.rows ? Mathf.Lerp(1.5f, 3f, U(i, j, salt + 5)) : length * kind.wide * Mathf.Lerp(0.7f, 1.3f, U(i, j, salt + 5));
                        all.Add(new Piece { at = at, length = length, width = width, turn = turn, kind = kind });
                    }
                }
        return all;
    }

    float RowTurn(Vector2 at)
    {
        var w = belts.BeltWind(at);
        return w.sqrMagnitude > 1e-4f ? Bearing(w) : 90f;
    }

    public static float Bearing(Vector2 v) => (Mathf.Atan2(v.x, v.y) * Mathf.Rad2Deg + 360f) % 360f;

    public static Vector2 Compass(float bearing) => new(Mathf.Sin(bearing * Mathf.Deg2Rad), Mathf.Cos(bearing * Mathf.Deg2Rad));

    public static float Area(Piece p) => Mathf.PI * 0.25f * p.length * p.width;

    public static void Extents(Piece p, float sightBearing, out float along, out float across)
    {
        float a = (p.turn - sightBearing) * Mathf.Deg2Rad;
        along = Mathf.Sqrt(Sq(p.length * Mathf.Cos(a)) + Sq(p.width * Mathf.Sin(a)));
        across = Mathf.Sqrt(Sq(p.length * Mathf.Sin(a)) + Sq(p.width * Mathf.Cos(a)));
    }

    static float Sq(float x) => x * x;
}
