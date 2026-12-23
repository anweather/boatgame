// The game's own surf (ShoreField, Surf) read over a trial beach (#1685): how white a wave's front is as Sea.shader works it out, along a line from the sand out, and how much of the gap's width stays dark where the bar's line is white.
using System.Text;
using Unity.Mathematics;
using UnityEngine;

public sealed class SurfRead
{
    public const float White = 0.5f, Dark = 0.2f;
    static readonly float2 Toward = new(RipBeach.Inland.x, RipBeach.Inland.y);

    readonly SurfBed field;
    readonly RipBeach beach;

    public SurfRead(RipBeach beach)
    {
        this.beach = beach;
        var (cells, ways) = ShoreField.Make(beach.Grid(), RipBeach.Cells, RipBeach.Cell, false);
        field = new SurfBed { cells = new Unity.Collections.NativeArray<float4>(cells), ways = new Unity.Collections.NativeArray<float4>(ways), n = RipBeach.Cells, corner = new float2(-RipBeach.HalfSide, -RipBeach.HalfSide), step = RipBeach.Cell, present = true };
    }

    public float Front(float along, float inland, float sea, out float presence)
    {
        var p = RipBeach.World(along, inland);
        var at = new float2(p.x, p.y);
        Surf.Envelope(field.At(at), 0f, Surf.Height0Here(field, at, Surf.Height0(sea, 1f), Toward), out float high, out presence, out float broken);
        return broken * presence * Mathf.Clamp01(high / 0.05f);
    }

    public float WhiteMetres(float along, float sea)
    {
        float sum = 0f, edge = beach.Edge(along);
        for (float off = 0.25f; off < 160f; off += 0.5f)
            if (Front(along, edge - off, sea, out _) > White) sum += 0.5f;
        return sum;
    }

    public float DarkAcross(float off, float sea, float from, float to)
    {
        float dark = 0f;
        for (float s = from; s < to; s += 0.5f)
            if (Front(s, beach.Edge(s) - off, sea, out _) < Dark) dark += 0.5f;
        return dark;
    }

    public float Breaks(float sea) => sea * Surf.BreakDepthPerHeight / RipBeach.Slope;

    public string Line(float along, float sea)
    {
        var line = new StringBuilder();
        float edge = beach.Edge(along);
        for (float off = 1f; off < 120f; off += 2f)
        {
            float front = Front(along, edge - off, sea, out float presence);
            line.Append(front > White ? '#' : front > Dark ? '+' : presence > 0.05f ? '~' : '.');
        }
        return line.ToString();
    }
}
