using System.Collections.Generic;
using UnityEngine;

// The lamps of a town under great caps laid in a grid of cells (CanopyLight's plain half): each lamp's place, reach, colour and the room it burns in (0 out of doors), and for each cell the lamps that reach into it, the strongest there first and at most PerCell, so the shader reads only those near a place.
public enum CanopyLampKind { Outdoors, Window, Small }

public readonly struct CanopyLamp
{
    public readonly Vector3 at, colour;
    public readonly float reach;
    public readonly int room;
    public readonly CanopyLampKind kind;

    public CanopyLamp(Vector3 at, float reach, Vector3 colour, int room = 0, CanopyLampKind kind = CanopyLampKind.Outdoors)
    {
        this.at = at;
        this.reach = reach;
        this.colour = colour;
        this.room = room;
        this.kind = kind;
    }

    public float Code => 4f * room + (int)kind;
}

public sealed class CanopyLampGrid
{
    public const float Cell = 5f;
    public const int PerCell = 48;

    public readonly Vector2 corner;
    public readonly int across, along;
    public readonly float[] cells;
    public readonly int crowded;

    public CanopyLampGrid(Vector2 corner, int across, int along, float[] cells)
    {
        this.corner = corner;
        this.across = across;
        this.along = along;
        this.cells = cells;
    }

    public CanopyLampGrid(IReadOnlyList<CanopyLamp> lamps)
    {
        Vector2 lo = Vector2.zero, hi = Vector2.zero;
        for (int i = 0; i < lamps.Count; i++)
        {
            var l = lamps[i];
            Vector2 a = new(l.at.x - l.reach, l.at.z - l.reach), b = new(l.at.x + l.reach, l.at.z + l.reach);
            lo = i == 0 ? a : Vector2.Min(lo, a);
            hi = i == 0 ? b : Vector2.Max(hi, b);
        }
        corner = lo;
        across = Mathf.Max(1, Mathf.CeilToInt((hi.x - lo.x) / Cell));
        along = Mathf.Max(1, Mathf.CeilToInt((hi.y - lo.y) / Cell));
        cells = new float[across * PerCell * along];
        var near = new List<(float worth, int lamp)>();
        for (int j = 0; j < along; j++)
            for (int i = 0; i < across; i++)
            {
                near.Clear();
                Vector2 a = lo + new Vector2(i, j) * Cell, b = a + Vector2.one * Cell;
                for (int k = 0; k < lamps.Count; k++)
                {
                    var l = lamps[k];
                    float x = Mathf.Max(0f, a.x - l.at.x, l.at.x - b.x), z = Mathf.Max(0f, a.y - l.at.z, l.at.z - b.y), far = Mathf.Sqrt(x * x + z * z);
                    if (far >= l.reach) continue;
                    float edge = 1f - Mathf.Pow(far / l.reach, 4f);
                    near.Add(((l.colour.x + l.colour.y + l.colour.z) * edge * edge / (far * far + 0.35f), k));
                }
                near.Sort((p, q) => q.worth.CompareTo(p.worth));
                if (near.Count > PerCell) crowded++;
                for (int k = 0; k < Mathf.Min(PerCell, near.Count); k++) cells[(j * across + i) * PerCell + k] = near[k].lamp + 1;
            }
    }

    public IEnumerable<int> At(Vector3 p)
    {
        int i = Mathf.FloorToInt((p.x - corner.x) / Cell), j = Mathf.FloorToInt((p.z - corner.y) / Cell);
        if (i < 0 || j < 0 || i >= across || j >= along) yield break;
        for (int k = 0; k < PerCell; k++)
        {
            float which = cells[(j * across + i) * PerCell + k];
            if (which < 0.5f) yield break;
            yield return (int)which - 1;
        }
    }
}
