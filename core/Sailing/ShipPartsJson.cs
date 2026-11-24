// The ship's parts as JSON for their drawing (B268; `sailing.dll parts`, read by tools/measure/boats/ship-plan.py parts): every part's kind, look, shape, middle, size and its three axes, the floors' outlines, the walls and the openings, the count by kind and the triangle estimate, all from ShipParts.
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using UnityEngine;

public static class ShipPartsJson
{
    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    static string N(float v) => float.IsInfinity(v) || float.IsNaN(v) ? "null" : v.ToString("0.####", Inv);
    static string V(Vector3 v) => $"[{N(v.x)},{N(v.y)},{N(v.z)}]";
    static string S(string s) => "\"" + s.Replace("\"", "'") + "\"";
    static string L(IEnumerable<string> items) => "[" + string.Join(",", items) + "]";

    public static string Of()
    {
        var j = new StringBuilder("{");
        j.Append("\"parts\":" + L(ShipParts.All.Select(p => $"[{S(p.kind.ToString())},{S(p.look.ToString())},{S(p.shape.ToString())},{V(p.at)},{V(p.size)},{V(p.Right)},{V(p.Up)},{V(p.Forward)}]")) + ",");
        j.Append("\"floors\":" + L(ShipParts.Floors.Select(f =>
        {
            var outline = new List<string>();
            for (float z = f.aft; z <= f.fore + 1e-3f; z += 0.25f) outline.Add($"[{N(f.HalfAt(Mathf.Min(z, f.fore)))},{N(Mathf.Min(z, f.fore))}]");
            return $"{{\"name\":{S(f.name)},\"y\":{N(f.y)},\"outline\":{L(outline)}}}";
        })) + ",");
        j.Append("\"walls\":" + L(ShipParts.Walls.Select(w => $"[{S(w.name)},{N(w.a.x)},{N(w.a.y)},{N(w.b.x)},{N(w.b.y)},{N(w.bottom)},{N(w.top)},{(w.rail ? 1 : 0)}]")) + ",");
        j.Append("\"openings\":" + L(ShipParts.Openings.Select(o => $"[{S(o.name)},{S(o.kind.ToString())},{V(o.middle)},{N(o.wide)},{N(o.high)}]")) + ",");
        j.Append("\"kinds\":{" + string.Join(",", ShipParts.CountByKind().Select(k => $"{S(k.Key.ToString())}:{k.Value}")) + "},");
        j.Append($"\"triangles\":{ShipParts.TrianglesAll},\"budget\":{ShipParts.BudgetTriangles},\"count\":{ShipParts.All.Count},");
        j.Append($"\"waterline\":{N(ShipPlan.Waterline)},\"length\":{N(ShipPlan.Length)}");
        j.Append("}");
        return j.ToString();
    }
}
