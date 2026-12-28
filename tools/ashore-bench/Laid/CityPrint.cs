// A fresh city's fingerprint (#1794): `ashorelaid.dll fresh-print <seed> ...` lays each seed's chalk city and says a short sum of every bit of its land, its ground, its ways, its walls, its plots and its plan, so that a planner changed inside can be held to the city it gave before; a plan's field that says nothing is left out, so a new one does not count as a change (tools/cities/alike.mjs).
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using UnityEngine;

public static class CityPrint
{
    public static void Said(IEnumerable<int> seeds)
    {
        foreach (int seed in seeds)
        {
            var (shape, _, city) = FreshScene.Laid(seed, "fresh");
            Console.WriteLine($"{seed}\t{string.Join("\t", Parts(city, shape).Select(p => $"{p.name} {p.sum}"))}");
        }
    }

    public static IEnumerable<(string name, string sum)> Parts(FreshCity city, IslandShape shape)
    {
        yield return ("land", Sum(w => Floats(w, city.land.worn.v)));
        yield return ("ground", Sum(w => Floats(w, city.level.ground.v)));
        yield return ("owner", Sum(w => w.Write(MemoryMarshal.AsBytes(city.level.owner.AsSpan()))));
        yield return ("ways", Sum(w => Whole(w, city.level.ways.Select(o => (object)new object[] { o.name, o.why, o.half, o.line }).ToList())));
        yield return ("corners", Sum(w => Whole(w, city.streets.corners.Select(o => (object)new object[] { o.at, o.y, o.arms, o.reason }).ToList())));
        yield return ("plots", Sum(w => Whole(w, city.plots.all.Concat(city.plots.greens).Select(o => (object)new object[] { o.type, o.at, o.front, o.wide, o.deep, o.y }).ToList())));
        yield return ("runs", Sum(w => Whole(w, shape.beds.runs.Select(r => (object)new object[] { r.name, r.line, r.outward }).ToList())));
        yield return ("plan", Sum(w => Whole(w, city.Plan)));
    }

    static string Sum(Action<BinaryWriter> write)
    {
        using var to = new MemoryStream();
        using (var w = new BinaryWriter(to, System.Text.Encoding.UTF8, true)) write(w);
        return Convert.ToHexString(SHA256.HashData(to.ToArray()))[..12];
    }

    static void Floats(BinaryWriter w, float[] v) => w.Write(MemoryMarshal.AsBytes(v.AsSpan()));

    static void Whole(BinaryWriter w, object of) => Walked(w, of, new HashSet<object>(ReferenceEqualityComparer.Instance));

    static void Named(BinaryWriter w, FieldInfo field, object of, HashSet<object> seen)
    {
        w.Write(field.Name);
        Walked(w, field.GetValue(of), seen);
    }

    static void Walked(BinaryWriter w, object of, HashSet<object> seen)
    {
        if (of is null or Delegate or false)
        {
            w.Write((byte)0);
            return;
        }
        if (of is string s) w.Write(s);
        else if (of is float f) w.Write(f);
        else if (of.GetType().IsPrimitive || of is Enum) w.Write(Convert.ToInt64(of));
        else if (of is CityTheme t) w.Write(t.id);
        else if (of is BuildingType b) w.Write(b.name);
        else if (!of.GetType().IsValueType && !seen.Add(of)) w.Write((byte)1);
        else if (of is IEnumerable all)
            foreach (object one in all) Walked(w, one, seen);
        else
            foreach (var field in of.GetType().GetFields(BindingFlags.Instance | BindingFlags.Public))
                if (field.GetValue(of) is not (null or false)) Named(w, field, of, seen);
    }
}
