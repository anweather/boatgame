// A stream's water as the game draws it (experiment #1151), read back from the ribbon's own mesh, today's or the stepped one: its middle line with the surface's height, its white and its half width every tenth of a metre, the stretches of it that lie calm, and the ground as drawn under and beside it (the island's grid, the fine skin where there is one).
using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class Water
{
    public const float CalmFall = 0.01f, CalmWhite = 0.1f, Every = 0.1f, EdgeAlpha = 0.02f;

    public struct Here
    {
        public Vector2 at, side;
        public float along, y, white, half, travel;
    }

    public struct Calm
    {
        public int line, from, to;
        public float Long => (to - from) * Every;
    }

    public readonly List<Here[]> lines = new();
    public readonly List<Calm> calm = new();
    public readonly RaisedIsland island;

    public Water(RaisedIsland island)
    {
        this.island = island;
        var piece = island.Of<WaterfallStep.Made>().shape.stream;
        bool stepped = piece.more.Count > 0 && piece.more[0].w > 0.5f;
        int across = stepped ? 5 : 3, rows = piece.at.Count / across;
        var linked = new bool[rows];
        for (int t = 0; t < piece.tris.Count; t += 3)
        {
            int a = piece.tris[t] / across, b = piece.tris[t + 1] / across, c = piece.tris[t + 2] / across;
            linked[Mathf.Max(a, Mathf.Max(b, c))] = true;
        }
        var row = new List<Here>();
        float along = 0f;
        for (int r = 0; r < rows; r++)
        {
            int mid = r * across + across / 2, edge = r * across + across - 1;
            var m = piece.at[mid];
            var e = piece.at[edge];
            var here = new Here
            {
                at = island.plan.centre + new Vector2(m.x, m.z), side = new Vector2(e.x - m.x, e.z - m.z).normalized, y = m.y, white = piece.more[mid].x,
                half = new Vector2(e.x - m.x, e.z - m.z).magnitude, travel = stepped ? piece.more[mid].y : piece.uv[mid].y,
            };
            if (!linked[r])
            {
                Close(row);
                along = 0f;
            }
            else along += (here.at - row[^1].at).magnitude;
            here.along = along;
            row.Add(here);
        }
        Close(row);
        Find();
    }

    void Close(List<Here> rows)
    {
        if (rows.Count > 1)
        {
            int n = Mathf.FloorToInt(rows[^1].along / Every) + 1, k = 0;
            var line = new Here[n];
            for (int i = 0; i < n; i++)
            {
                float s = i * Every;
                while (k + 2 < rows.Count && rows[k + 1].along < s) k++;
                var a = rows[k];
                var b = rows[k + 1];
                float t = Mathf.Clamp01((s - a.along) / Mathf.Max(b.along - a.along, 1e-4f));
                line[i] = new Here { at = Vector2.Lerp(a.at, b.at, t), side = Vector2.Lerp(a.side, b.side, t).normalized, along = s, y = Mathf.Lerp(a.y, b.y, t), white = Mathf.Lerp(a.white, b.white, t), half = Mathf.Lerp(a.half, b.half, t), travel = Mathf.Lerp(a.travel, b.travel, t) };
            }
            lines.Add(line);
        }
        rows.Clear();
    }

    void Find()
    {
        for (int l = 0; l < lines.Count; l++)
        {
            var line = lines[l];
            int from = -1;
            for (int i = 0; i < line.Length; i++)
            {
                bool lies = i + 1 < line.Length && line[i].y > 0f && Mathf.Abs(line[i].y - line[i + 1].y) <= CalmFall * Every + 1e-5f && line[i].white < CalmWhite;
                if (lies && from < 0) from = i;
                if (lies || from < 0) continue;
                calm.Add(new Calm { line = l, from = from, to = i });
                from = -1;
            }
        }
    }

    public float Drawn(Vector2 xz)
    {
        var local = xz - island.plan.centre;
        return SteppedStreams.Drawn(island.fine, local, WaterfallStep.Drawn(island, xz));
    }
}
