// A village's eye-height views checked against its drawing (C145): for each view of a views file, the eye's nearest house and wall or fence and whether it stands inside either, and the first house, wall or rack the line of sight meets within 8 m; village-views <key> <views file>.
using System;
using System.Globalization;
using System.IO;
using UnityEngine;

public static class VillageViewsTool
{
    public static int Run(string[] args)
    {
        if (args.Length < 3) { Console.WriteLine("village-views <fjord|coastal|mountain|field|forest> <views file>"); return 1; }
        var v = args[1] switch
        {
            "fjord" => TestGroundVillages.Plan(FjordVillage.Key),
            "coastal" => TestGroundVillages.Plan(CoastalVillage.Key),
            "mountain" => TestGroundVillages.Plan(MountainVillage.Key),
            "field" => TestGroundVillages.Plan(FieldVillage.Key),
            _ => TestGroundVillages.Plan(ForestVillage.Key),
        };
        foreach (var raw in File.ReadAllLines(args[2]))
        {
            var line = raw.Trim();
            if (line.Length == 0 || line.StartsWith("#") || line.StartsWith("walk")) continue;
            var w = line.Split((char[])null, StringSplitOptions.RemoveEmptyEntries);
            float F(int i) => float.Parse(w[i], CultureInfo.InvariantCulture);
            var eye = new Vector2(F(1), F(2));
            var at = new Vector2(F(4), F(5));
            float house = float.MaxValue, bound = float.MaxValue;
            string houseIs = "", boundIs = "";
            foreach (var h in v.buildings)
            {
                float d = HouseDistance(h, eye);
                if (d < house) { house = d; houseIs = $"{h.walling} {h.wide:0}x{h.deep:0}"; }
            }
            foreach (var (l, kind) in v.bounds)
                for (int i = 1; i < l.Length; i++)
                {
                    float d = Segment(eye, l[i - 1], l[i]);
                    if (d < bound) { bound = d; boundIs = kind.ToString(); }
                }
            foreach (var (a, b) in v.racks)
            {
                float d = Segment(eye, a, b);
                if (d < bound) { bound = d; boundIs = "rack"; }
            }
            string blocked = "clear";
            var dir = (at - eye).normalized;
            for (float s = 0.5f; s < 8f && blocked == "clear"; s += 0.25f)
            {
                var p = eye + dir * s;
                foreach (var h in v.buildings) if (HouseDistance(h, p) < 0.05f) { blocked = $"a house at {s:0.0} m"; break; }
                foreach (var (l, kind) in v.bounds)
                    for (int i = 1; i < l.Length && blocked == "clear"; i++)
                        if (Segment(p, l[i - 1], l[i]) < 0.3f) blocked = $"a {kind} at {s:0.0} m";
                foreach (var (a, b) in v.racks) if (blocked == "clear" && Segment(p, a, b) < 0.4f) blocked = $"a rack at {s:0.0} m";
            }
            string better = "";
            if (house < 3f || bound < 2.5f || blocked != "clear")
            {
                for (float r = 0.5f; r <= 10f && better == ""; r += 0.5f)
                    for (int k = 0; k < 24 && better == ""; k++)
                    {
                        var q = eye + new Vector2(Mathf.Cos(k * Mathf.PI / 12f), Mathf.Sin(k * Mathf.PI / 12f)) * r;
                        if (Clear(v, q, at)) better = $" -> try {q.x:0} {q.y:0}";
                    }
            }
            Console.WriteLine($"{w[0],-12} house {house,5:0.0} m ({houseIs}){(house <= 0f ? " INSIDE" : "")}, bound {bound,5:0.0} m ({boundIs}); sight {blocked}{better}");
        }
        return 0;
    }

    static bool Clear(SettlementPlan v, Vector2 eye, Vector2 at)
    {
        foreach (var h in v.buildings) if (HouseDistance(h, eye) < 3f) return false;
        foreach (var (l, kind) in v.bounds)
            for (int i = 1; i < l.Length; i++)
                if (Segment(eye, l[i - 1], l[i]) < 2.5f) return false;
        foreach (var (a, b) in v.racks) if (Segment(eye, a, b) < 2.5f) return false;
        var dir = (at - eye).normalized;
        for (float s = 0.5f; s < 8f; s += 0.25f)
        {
            var p = eye + dir * s;
            foreach (var h in v.buildings) if (HouseDistance(h, p) < 0.05f) return false;
            foreach (var (l, kind) in v.bounds)
                for (int i = 1; i < l.Length; i++)
                    if (Segment(p, l[i - 1], l[i]) < 0.3f) return false;
        }
        return true;
    }

    static float HouseDistance(SettlementBuilding h, Vector2 p)
    {
        var d = p - h.at;
        float x = Mathf.Abs(Vector2.Dot(d, h.Across)) - h.wide * 0.5f, z = Mathf.Abs(Vector2.Dot(d, h.front)) - h.deep * 0.5f;
        return x <= 0f && z <= 0f ? Mathf.Max(x, z) : new Vector2(Mathf.Max(x, 0f), Mathf.Max(z, 0f)).magnitude;
    }

    static float Segment(Vector2 p, Vector2 a, Vector2 b)
    {
        var ab = b - a;
        float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / Mathf.Max(ab.sqrMagnitude, 1e-6f));
        return Vector2.Distance(p, a + ab * t);
    }
}
