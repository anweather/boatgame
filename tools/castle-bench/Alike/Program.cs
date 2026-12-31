// Everything the castle island's branch could have changed for other islands (#1823), as one number a part: the leaves' eight sheets, what the raising steps make of the made islands nearest home, a far shape with its rock, and where the other new kinds of island stand. Built against two checkouts of the game by others-alike.mjs, which sets their numbers side by side.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using UnityEngine;

public static class Program
{
    sealed class Hashed
    {
        public ulong sum = 14695981039346656037UL;
        public long numbers;
        readonly Dictionary<object, int> seen = new(ReferenceEqualityComparer.Instance);

        void Byte(byte b) => sum = (sum ^ b) * 1099511628211UL;

        void Of(ReadOnlySpan<byte> bytes)
        {
            foreach (byte b in bytes) Byte(b);
        }

        static bool Plain(Type t) => t.IsPrimitive || t.IsEnum || t.IsValueType && !t.IsGenericType && t.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic).All(f => Plain(f.FieldType));

        public void Any(object v)
        {
            if (v == null) return;
            var t = v.GetType();
            if (v is string s) { Of(MemoryMarshal.AsBytes(s.AsSpan())); return; }
            if (v is Delegate or IslandPlan or MemberInfo or System.Threading.Tasks.Task || t.Namespace?.StartsWith("System.Threading") == true) return;
            if (v is bool or char or byte or sbyte or short or ushort or int or uint or long or ulong or float or double) { numbers++; Of(BitConverter.GetBytes(v is float f ? BitConverter.SingleToInt32Bits(f) : v is double d ? BitConverter.DoubleToInt64Bits(d) : Convert.ToInt64(v))); return; }
            if (t.IsEnum) { Any(Convert.ToInt64(v)); return; }
            if (!t.IsValueType && !seen.TryAdd(v, seen.Count)) { Any(seen[v]); return; }
            if (v is Array { Rank: 1 } a && Fast(a)) return;
            if (v is IEnumerable many) { foreach (object one in many) Any(one); return; }
            for (var at = t; at != null && at != typeof(object); at = at.BaseType)
                foreach (var field in at.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly).OrderBy(f => f.Name, StringComparer.Ordinal)) Any(field.GetValue(v));
        }

        bool Fast(Array a)
        {
            void Run<T>(T[] all) where T : struct
            {
                numbers += all.Length;
                Of(MemoryMarshal.AsBytes<T>(all));
            }
            if (a is float[] f) Run(f);
            else if (a is int[] i) Run(i);
            else if (a is byte[] b) Run(b);
            else if (a is Vector3[] v3) Run(v3);
            else if (a is Vector2[] v2) Run(v2);
            else if (a is Vector4[] v4) Run(v4);
            else if (a is Color[] c) Run(c);
            else return false;
            return true;
        }
    }

    static void Said(string what, Action<Hashed> of)
    {
        var h = new Hashed();
        of(h);
        Console.WriteLine($"{what}\t{h.sum:x16}\t{h.numbers}");
    }

    static RaisedIsland Raised(int world, PlacedIsland placed)
    {
        var source = MadeIslands.Use();
        source.Only = placed.key;
        var into = new List<IslandPlan>();
        source.In(world, placed.i, placed.j, into);
        var island = new RaisedIsland(into[0], world);
        foreach (var step in RaisingStep.ByMake) step.Make(island);
        return island;
    }

    public static int Main(string[] args)
    {
        IslandPlantsSwitch.On = true;
        UnderfootLook.On = true;
        CliffsAnswered.Fill();
        foreach (LeafSheet sheet in Enum.GetValues(typeof(LeafSheet))) Said($"the leaves of {sheet}", h => h.Any(IslandSprayPaint.Sheet(sheet)));
        for (int world = 1; world <= 2; world++)
        {
            int w = world;
            Said($"world {w}: where every made island stands", h => h.Any(IslandLayout.All(w, IslandWorld.Current.HandMade(w)).SelectMany(p => new[] { p.key, p.centre.x, p.centre.y, p.recipe.radius, p.recipe.peak }).ToArray()));
            var others = KindsApart.Of(w, NewKinds.Hills | NewKinds.Spires | NewKinds.Stems | NewKinds.Cuts | NewKinds.Pools, KindsApart.HillLines);
            Said($"world {w}: where the other new kinds stand", h => h.Any(others.Stood.ToArray()));
            foreach (var placed in IslandLayout.All(w, IslandWorld.Current.HandMade(w)).Where(p => p.recipe.radius < 420f).OrderBy(p => (p.centre - World.HomeCentre).magnitude).Take(3))
            {
                var island = Raised(w, placed);
                Said($"world {w}: {placed.key}, {placed.recipe.biome.id}, its ground", h => { h.Any(island.verts); h.Any(island.normals); h.Any(island.colors); h.Any(island.heights); });
                Said($"world {w}: {placed.key}, {placed.recipe.biome.id}, its plants", h => h.Any(island.Of<IslandPlantsStep.Made>()));
                Said($"world {w}: {placed.key}, {placed.recipe.biome.id}, its rocks", h => h.Any(island.Of<RocksStep.Made>().rocks));
                Said($"world {w}: {placed.key}, {placed.recipe.biome.id}, what lies underfoot", h => { foreach (var at in new[] { Vector3.zero, new Vector3(60f, 0f, 40f), new Vector3(-90f, 0f, 70f) }) h.Any(island.Of<UnderfootStep.Made>().bits?.Round(at)); });
            }
        }
        Said("a far shape with its rock", h =>
        {
            float U(int k, int salt) => Seeded.Unit(1823, k, salt);
            Vector3 V(int k, int salt) => new(U(k, salt) * 400f - 200f, U(k, salt + 1) * 90f - 20f, U(k, salt + 2) * 400f - 200f);
            var ground = new ForestFar.Shape { n = 9, step = 50f, verts = Enumerable.Range(0, 81).Select(k => V(k, 1)).ToArray(), normals = Enumerable.Range(0, 81).Select(k => V(k, 4)).ToArray(), colors = Enumerable.Range(0, 81).Select(k => new Color(U(k, 7), U(k, 8), U(k, 9), U(k, 10))).ToArray(), tris = Enumerable.Range(0, 78).ToArray() };
            var rock = new FarRock { at = Enumerable.Range(0, 60).Select(k => V(k, 11)).ToArray(), ways = Enumerable.Range(0, 60).Select(k => V(k, 14)).ToArray(), colours = Enumerable.Range(0, 60).Select(k => new Color(U(k, 17), U(k, 18), U(k, 19), 0f)).ToArray(), tris = Enumerable.Range(0, 60).ToArray(), bare = p => 0.1f * p.x + 12f };
            h.Any(RockFar.With(rock, ground));
        });
        return 0;
    }
}
