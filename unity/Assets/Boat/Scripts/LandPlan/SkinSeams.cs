// The line where two chunks of worn land's rock meet, told with fewer points (#1770): every point of it lies in a cell both chunks have, so each can leave out the same ones without asking the other (Douglas and Peucker 1973, always begun from the same end). A point stays where three chunks meet, where the rock ends against the ground, where turf ends at every eighth cell (so what only one of the two sees sways no more than a few), and where the line turns by more than the slack; along the ground's grid, whose edges are straight, only what lies on them goes. A point that cannot go without turning a face over is put on the line instead (Straighten), so the two sides never part.
using System.Collections.Generic;
using UnityEngine;

public sealed class SkinSeams
{
    const float OnTheGrid = 0.004f, OnTheGround = 0.3f;
    const int Squares = 8;

    const byte Loose = 16;

    readonly BrokenCliffs of;
    readonly Vector3[] at;
    readonly int[] after, before;
    readonly byte[] border;
    readonly bool[] stays, turf;
    readonly List<int[]> lines = new();

    public SkinSeams(BrokenCliffs of, Vector3[] at, int[] tris, Dictionary<Vector3, byte> borders, float slack, float cell)
    {
        (this.of, this.at) = (of, at);
        int n = at.Length;
        (after, before, border, stays, turf) = (new int[n], new int[n], new byte[n], new bool[n], new bool[n]);
        System.Array.Fill(after, -1);
        System.Array.Fill(before, -1);
        var open = CliffPiece.Open(tris).Keys;
        foreach (var (a, b) in open)
        {
            stays[a] |= after[a] >= 0;
            stays[b] |= before[b] >= 0;
            (after[a], before[b]) = (b, a);
        }
        for (int v = 0; v < n; v++)
        {
            if (after[v] < 0 && before[v] < 0) continue;
            border[v] = borders.GetValueOrDefault(at[v]);
            if (border[v] == 0 && cell > of.step) border[v] = Loose;
            turf[v] = Mathf.Abs(at[v].y - of.Drawn(at[v].x, at[v].z)) < OnTheGround;
        }
        for (int v = 0; v < n; v++)
            if (after[v] >= 0 || before[v] >= 0) stays[v] |= after[v] < 0 || before[v] < 0 || border[v] is not (1 or 2 or 4 or BrokenSkin.OnTheRimOf or Loose) || !Same(v, after[v]) || !Same(v, before[v]) || border[v] is 1 or 2 or 4 && WhereTheRockEnds(at[v], cell * 1.5f) || border[v] == BrokenSkin.OnTheRimOf && AtACorner(at[v]);
        float square = Squares * cell;
        for (int v = 0; v < n; v++)
            if (after[v] is var o and >= 0 && (Square(at[v].x, square) != Square(at[o].x, square) || Square(at[v].y, square) != Square(at[o].y, square) || Square(at[v].z, square) != Square(at[o].z, square))) stays[First(at[v], at[o]) ? v : o] = true;
        Follow(slack);
    }

    static int Square(float v, float wide) => Mathf.FloorToInt(v / wide);

    bool Same(int v, int o) => (border[v] & border[o]) != 0 && turf[v] == turf[o];

    bool WhereTheRockEnds(Vector3 p, float round)
    {
        for (int k = 0; k < 9; k++)
            if (!of.InHole(p.x + (k % 3 - 1) * round, p.z + (k / 3 - 1) * round)) return true;
        return false;
    }

    bool AtACorner(Vector3 p) => OnALine(p.x) && OnALine(p.z);

    bool OnALine(float v)
    {
        float across = (v + of.half) / of.step;
        return Mathf.Abs(across - Mathf.Round(across)) * of.step < OnTheGrid;
    }

    void Follow(float slack)
    {
        var line = new List<int>();
        var been = new bool[at.Length];
        void Walk(int from)
        {
            line.Clear();
            line.Add(from);
            int v = after[from];
            while (v >= 0 && !stays[v] && v != from)
            {
                been[v] = true;
                line.Add(v);
                v = after[v];
            }
            if (v < 0) return;
            line.Add(v);
            if (line.Count > 2) Take(line.ToArray(), slack);
        }
        for (int v = 0; v < at.Length; v++)
            if (stays[v] && after[v] >= 0) Walk(v);
        for (int v = 0; v < at.Length; v++)
        {
            if (stays[v] || been[v] || after[v] < 0) continue;
            int least = v;
            for (int o = after[v]; o >= 0 && o != v && !stays[o]; o = after[o])
            {
                been[o] = true;
                if (First(at[o], at[least])) least = o;
            }
            been[v] = stays[least] = true;
            Walk(least);
        }
    }

    static bool First(Vector3 a, Vector3 b) => a.x != b.x ? a.x < b.x : a.z != b.z ? a.z < b.z : a.y < b.y;

    void Take(int[] line, float slack)
    {
        bool round = line[0] == line[^1], back = round ? First(at[line[^2]], at[line[1]]) : First(at[line[^1]], at[line[0]]);
        if (back) System.Array.Reverse(line);
        Part(line, 0, line.Length - 1, border[line[1]] is BrokenSkin.OnTheRimOf or Loose ? OnTheGrid : slack);
        lines.Add(line);
    }

    void Part(int[] line, int from, int to, float slack)
    {
        if (to - from < 2) return;
        Vector3 a = at[line[from]], along = at[line[to]] - a;
        float most = 0f, wide = along.sqrMagnitude;
        int far = from + 1;
        for (int k = from + 1; k < to; k++)
        {
            var off = at[line[k]] - a;
            float away = (off - along * (wide > 0f ? Mathf.Clamp01(Vector3.Dot(off, along) / wide) : 0f)).magnitude;
            if (away > most) (most, far) = (away, k);
        }
        if (most <= slack && (from > 0 || to < line.Length - 1 || line[0] != line[^1])) return;
        stays[line[far]] = true;
        Part(line, from, far, slack);
        Part(line, far, to, slack);
    }

    IEnumerable<(int[] line, int from, int to)> Straights()
    {
        foreach (var line in lines)
            for (int from = 0, to = 1; to < line.Length; to++)
            {
                if (!stays[line[to]]) continue;
                yield return (line, from, to);
                from = to;
            }
    }

    public void Straighten(LightSkin light)
    {
        foreach (var (line, from, to) in Straights())
        {
            Vector3 a = at[line[from]], along = at[line[to]] - a;
            float wide = along.sqrMagnitude;
            for (int k = from + 1; k < to; k++)
                if (!light.Gone(line[k])) light.Put(line[k], a + along * (wide > 0f ? Mathf.Clamp01(Vector3.Dot(at[line[k]] - a, along) / wide) : 0f));
        }
    }

    public void Leave(LightSkin light)
    {
        foreach (var (line, from, to) in Straights())
        {
            int half = (from + to) / 2, end = line[from];
            for (int k = from + 1; k <= half && k < to; k++) end = Left(light, line[k], end);
            end = line[to];
            for (int k = to - 1; k > half; k--) end = Left(light, line[k], end);
        }
    }

    static int Left(LightSkin light, int v, int end) => light.Gone(v) || light.Into(v, end) ? end : v;
}
