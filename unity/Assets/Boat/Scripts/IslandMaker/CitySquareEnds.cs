using System.Collections.Generic;
using UnityEngine;

// One street's end brought square onto another's edge (C84): by a stub off its last metres, or laid across from farther back. Each only where the line is clear of plots and water.
public static class CitySquareEnds
{
    public const float Sample = 0.25f, StubPast = 0.5f, Least = 2f, AcrossClear = 1f, AcrossMost = 30f, NearSquare = 30f;

    internal static bool Blocked(List<Vector2> la, List<Vector2> lb, float ha, float hb) => Onto(la, lb, ha, hb, (_, _, _) => true, out _) != null;

    internal static bool Already(List<Vector2> la, List<Vector2> lb, float hb)
    {
        var e = la[la.Count - 1];
        var dA = (e - la[la.Count - 2]).normalized;
        if ((lb[0] - e).magnitude < 0.05f && Vector2.Angle(dA, lb[1] - lb[0]) < 1f) return true;
        if ((lb[lb.Count - 1] - e).magnitude < 0.05f && Vector2.Angle(dA, lb[lb.Count - 2] - lb[lb.Count - 1]) < 1f) return true;
        float d = CityStreetLines.Off(lb, e, out _, out var n);
        return Mathf.Abs(d - hb) < 0.05f && Vector2.Angle(dA, -n) < 1f;
    }

    internal static List<Vector2> Onto(List<Vector2> la, List<Vector2> lb, float ha, float hb, System.Func<List<Vector2>, float, float, bool> clear, out bool across)
    {
        across = false;
        var made = Stub(la, lb, ha, hb, clear);
        if (made != null) return made;
        across = true;
        return Across(la, lb, ha, hb, clear);
    }

    static List<Vector2> Stub(List<Vector2> la, List<Vector2> lb, float ha, float hb, System.Func<List<Vector2>, float, float, bool> clear)
    {
        var e = la[la.Count - 1];
        float d = CityStreetLines.Off(lb, e, out _, out _);
        List<Vector2> line;
        if (d > hb)
        {
            var dir = (la[la.Count - 1] - la[la.Count - 2]).normalized;
            line = new List<Vector2>(la);
            var p = e;
            for (float t = Sample; t <= CityStreetSurface.GapReach + ha * 2f; t += Sample)
            {
                p = e + dir * t;
                if (CityStreetLines.Off(lb, p, out _, out _) <= hb) break;
            }
            if (CityStreetLines.Off(lb, p, out _, out _) > hb + Sample) return null;
            line.Add(p);
        }
        else
        {
            float back = 0f, total = CityStreetLines.Length(la);
            while (back < total && CityStreetLines.Off(lb, CityStreetLines.AtFromEnd(la, back, out _), out _, out _) < hb) back += Sample;
            if (back >= total) return null;
            line = CityStreetLines.CutFromEnd(la, back);
            if (line.Count < 2) return null;
        }
        var x = line[line.Count - 1];
        CityStreetLines.Off(lb, x, out var fx, out var n);
        var into = (line[line.Count - 1] - line[line.Count - 2]).normalized;
        float off = Vector2.Angle(into, -n);
        if (off > NearSquare) return null;
        x = fx + n * hb;
        line[line.Count - 1] = x;
        float stub = ha * Mathf.Tan(off * Mathf.Deg2Rad) + StubPast;
        if (off < 1f) return CityStreetLines.Length(line) >= ha + Least && clear(line, CityStreetLines.Length(line) - stub * 2f - ha, ha) ? line : null;
        var cutBack = CityStreetLines.CutFromEnd(line, stub * 2f + StubPast);
        cutBack.Add(x + n * stub);
        cutBack.Add(x);
        if (CityStreetLines.Length(cutBack) < ha + Least) return null;
        return clear(cutBack, CityStreetLines.Length(cutBack) - stub * 3f - StubPast * 2f, ha) ? cutBack : null;
    }

    static List<Vector2> Across(List<Vector2> la, List<Vector2> lb, float ha, float hb, System.Func<List<Vector2>, float, float, bool> clear)
    {
        float need = hb + ha + AcrossClear, back = 0f, most = Mathf.Min(CityStreetLines.Length(la), AcrossMost);
        while (back < most && CityStreetLines.Off(lb, CityStreetLines.AtFromEnd(la, back, out _), out _, out _) < need) back += Sample;
        if (back >= most - Sample) return null;
        var kept = CityStreetLines.CutFromEnd(la, back);
        var pk = kept[kept.Count - 1];
        CityStreetLines.Off(lb, pk, out var fp, out var np);
        var x = fp + np * hb;
        kept.Add(x);
        if (CityStreetLines.Length(kept) < ha + Least) return null;
        return clear(kept, CityStreetLines.Length(kept) - (pk - x).magnitude - ha * 2f, ha) ? kept : null;
    }
}
