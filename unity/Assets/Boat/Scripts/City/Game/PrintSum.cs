using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using UnityEngine;

// A sum (SHA-256, its first 16 figures) over every number an object holds and those its fields hold, to the last bit, whole and a part at a time (WorldPrint): public fields in their order, lists gone through, a thing met twice named once; what is only how a drawing is cut, and a field added since the prints were kept that is empty, are left out. With a trace, every number is written too (<trace>.bytes), and where each thing begins among them and its name (<trace>.names), so that the first number two machines differ in is found (tools/measure/land/world-prints.mjs --trace).
public sealed class PrintSum
{
    const int NamedDeep = 7;

    static readonly (Type of, string field)[] OnlyHowItIsCut = { (typeof(GroundStep.Made), "squares"), (typeof(RocksStep.Made), "cut"), (typeof(PathStonesStep.Made), "pieces") };

    static readonly Dictionary<Type, FieldInfo[]> fields = new();
    readonly IncrementalHash whole = IncrementalHash.CreateHash(HashAlgorithmName.SHA256), part = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
    readonly List<(string name, string print)> parts = new();
    readonly Stream bytes;
    readonly StreamWriter names;
    readonly List<string> way = new();
    string said;
    readonly byte[] four = new byte[4];
    readonly HashSet<object> seen = new(new TheSameThing());

    static readonly (Type of, string field)[] AddedSince =
    {
        (typeof(RaisedIsland), nameof(RaisedIsland.raisedSteps)),
        (typeof(ForestTrees.Tree), nameof(ForestTrees.Tree.blown)), (typeof(ForestTrees.Tree), nameof(ForestTrees.Tree.kept)), (typeof(ForestTrees.Tree), nameof(ForestTrees.Tree.sunk)),
        (typeof(ForestTrees.Tree), nameof(ForestTrees.Tree.broad)), (typeof(ForestTrees.Tree), nameof(ForestTrees.Tree.tilt)), (typeof(ForestTrees.Tree), nameof(ForestTrees.Tree.roofed)),
        (typeof(PlantedPiece), nameof(PlantedPiece.blown)), (typeof(PlantedPiece), nameof(PlantedPiece.sunk)), (typeof(PlantedPiece), nameof(PlantedPiece.tilt)),
        (typeof(FieldPatch), nameof(FieldPatch.whole)), (typeof(FloraPiece), nameof(FloraPiece.lean)), (typeof(PlantedIsland), nameof(PlantedIsland.wind)),
        (typeof(IslandPlan), nameof(IslandPlan.cityGround)), (typeof(IslandPlan), nameof(IslandPlan.streetsByTheMetre)), (typeof(IslandPlan), nameof(IslandPlan.living)),
        (typeof(IslandRecipe), nameof(IslandRecipe.body)), (typeof(IslandRecipe), nameof(IslandRecipe.face)), (typeof(IslandRecipe), nameof(IslandRecipe.brow)), (typeof(IslandRecipe), nameof(IslandRecipe.foot)), (typeof(CityPlan), nameof(CityPlan.lashed)), (typeof(CityPlot), nameof(CityPlot.onPoles)),
        (typeof(IslandPlan), nameof(IslandPlan.taken)), (typeof(IslandPlan), nameof(IslandPlan.woodsAfar)), (typeof(IslandPlan), nameof(IslandPlan.rockAfar)), (typeof(IslandPlan), nameof(IslandPlan.spared)), (typeof(CityPlan), nameof(CityPlan.ships)), (typeof(CityPlot), nameof(CityPlot.doorAside)), (typeof(CityPlot), nameof(CityPlot.filled)), (typeof(CityPlot), nameof(CityPlot.underACap)), (typeof(CityPlan), nameof(CityPlan.uncut)), (typeof(CityPlan), nameof(CityPlan.above)),
        (typeof(CityPlan), nameof(CityPlan.rock)), (typeof(CityPlan), nameof(CityPlan.planted)), (typeof(CityPlan), nameof(CityPlan.oldTrees)), (typeof(IslandShape), nameof(IslandShape.lived)), (typeof(PlantedIsland), nameof(PlantedIsland.living)), (typeof(CityPlan), nameof(CityPlan.marketForm)), (typeof(CityPlan), nameof(CityPlan.pans)), (typeof(CityPlan), nameof(CityPlan.hards)), (typeof(CityPlan), nameof(CityPlan.bones)), (typeof(CityArea), nameof(CityArea.form)),
        (typeof(GroundStep.Made), nameof(GroundStep.Made.skinLooks)), (typeof(GroundStep.Made), nameof(GroundStep.Made.skinOvers)), (typeof(StreetBeds), nameof(StreetBeds.byTheMetre)), (typeof(StreetBeds), nameof(StreetBeds.planned)), (typeof(StreetBeds), nameof(StreetBeds.runs)),
    };

    static bool AMarketHallAsEverBefore(FieldInfo f, object o) => f.DeclaringType == typeof(CityPlan) && f.Name == nameof(CityPlan.hall) && f.GetValue(o) is true;

    static bool AddedAndEmpty(FieldInfo f, object o) => AMarketHallAsEverBefore(f, o) || AddedSince.Contains((f.DeclaringType, f.Name)) && (f.GetValue(o) is null or false or 0f or 0 or ICollection { Count: 0 } || f.GetValue(o) is Vector2 v && v == Vector2.zero);

    sealed class TheSameThing : IEqualityComparer<object>
    {
        bool IEqualityComparer<object>.Equals(object a, object b) => ReferenceEquals(a, b);
        int IEqualityComparer<object>.GetHashCode(object o) => System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(o);
    }

    public PrintSum(string trace = null)
    {
        if (trace == null) return;
        bytes = File.Create(trace + ".bytes");
        names = File.CreateText(trace + ".names");
    }

    void Named(string name, object o)
    {
        if (names == null || way.Count > NamedDeep) { Object(o); return; }
        way.Add(name);
        names.WriteLine(bytes.Position + " " + string.Join(" > ", way));
        Object(o);
        way.RemoveAt(way.Count - 1);
    }

    public IReadOnlyList<(string name, string print)> Parts => parts;

    public string Said => said ??= Short(whole);

    public void Part(string name, object o)
    {
        Named(name, o);
        parts.Add((name, Short(part)));
        names?.Flush();
        bytes?.Flush();
    }

    static string Short(IncrementalHash of) => BitConverter.ToString(of.GetHashAndReset(), 0, 8).Replace("-", "").ToLowerInvariant();

    void Bytes(ReadOnlySpan<byte> all)
    {
        whole.AppendData(all);
        part.AppendData(all);
        bytes?.Write(all);
    }

    void Int(int v)
    {
        BitConverter.TryWriteBytes(four, v);
        Bytes(four);
    }

    bool Bits<T>(object o) where T : struct
    {
        if (o is not (T[] or List<T>)) return false;
        var all = o is T[] array ? array.AsSpan() : ((List<T>)o).ToArray().AsSpan();
        Int(all.Length);
        Bytes(MemoryMarshal.AsBytes(all));
        return true;
    }

    void Object(object o)
    {
        switch (o)
        {
            case null: Int(-1); return;
            case float f: Int(BitConverter.SingleToInt32Bits(f)); return;
            case int i: Int(i); return;
            case long l: Int((int)l); Int((int)(l >> 32)); return;
            case byte b: Int(b); return;
            case bool b: Int(b ? 1 : 0); return;
            case Enum e: Int(Convert.ToInt32(e)); return;
            case string s: Bits<byte>(System.Text.Encoding.UTF8.GetBytes(s)); return;
            case double d: Object(BitConverter.DoubleToInt64Bits(d)); return;
            case Vector2Int v: Int(v.x); Int(v.y); return;
            case Delegate: return;
        }
        var type = o.GetType();
        if (!type.IsValueType && !seen.Add(o)) { Int(-2); return; }
        if (Bits<float>(o) || Bits<int>(o) || Bits<byte>(o) || Bits<Vector2>(o) || Bits<Vector3>(o) || Bits<Vector4>(o) || Bits<Color>(o) || Bits<Color32>(o)) return;
        if (o is IEnumerable list)
        {
            int count = 0;
            foreach (var x in list) { Named(count.ToString(), x); count++; }
            Int(count);
            return;
        }
        bool pair = type.IsGenericType && (type.FullName.StartsWith("System.ValueTuple") || type.GetGenericTypeDefinition() == typeof(KeyValuePair<,>));
        if (!pair && type.Namespace != null && type.Namespace.StartsWith("System")) return;
        if (!fields.TryGetValue(type, out var ours))
            fields[type] = ours = type.GetFields(BindingFlags.Public | BindingFlags.Instance | (pair ? BindingFlags.NonPublic : 0)).Where(f => !f.FieldType.IsInterface && !OnlyHowItIsCut.Contains((f.DeclaringType, f.Name))).ToArray();
        foreach (var f in ours)
            if (!AddedAndEmpty(f, o)) Named(f.Name, f.GetValue(o));
    }
}
