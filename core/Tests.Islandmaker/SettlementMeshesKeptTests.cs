// Every test-ground village's and the fishing quarter's drawn kit and scatter kept by a digest taken before their plans became one type (C163): the meshes built from a settlement plan are the meshes built from each village's own plan, vertex for vertex. The quarter's was retaken when its hill ways were worn (#1616). All seven were retaken when round pieces got the normals of what is round and leaves stood 2 mm off what they lie on (463: with those two off, every number was the one before). All seven were retaken when round poles over five times as long as thick got five or six sides for more (9131379ba, #1794): with the mesh maker of before put back every number was the one before, and the coast's village drawn both ways at full size differs in under one dot of a thousand. Where a picture lies on a skin (its uvs) is not part of the number: the shapes are held here, the paint in its own tests.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using NUnit.Framework;
using UnityEngine;

public class SettlementMeshesKeptTests
{
    static IEnumerable<TestCaseData> Kept()
    {
        yield return new TestCaseData("fjord-village", "BFB46E13DEB6090F");
        yield return new TestCaseData("coastal-village", "0756D233A4A20E62");
        yield return new TestCaseData("field-village", "184364FD5FD7EC05");
        yield return new TestCaseData("forest-village", "BCEA089C29EA769D");
        yield return new TestCaseData("mountain-village", "2B318CC28128D7BB");
        yield return new TestCaseData("tundra-village", "7DA09920F7CA6071");
        yield return new TestCaseData(FishingQuarter.Key, "47658CF61C915267");
    }

    [TestCaseSource(nameof(Kept)), Category("Long")]
    public void EveryVillagesDrawnMeshIsTheOneKept(string key, string kept)
    {
        var g = (WorkedGround)TestGrounds.Of(key);
        string now = MeshDigest.Of(g.Built(), g.Scatter(), g.Feet, g.Works);
        TestContext.Out?.WriteLine($"{key} {now}");
        Assert.AreEqual(kept, now, $"the {key}'s drawn mesh moved");
    }
}

public static class MeshDigest
{
    const BindingFlags Fields = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

    public static string Of(params object[] parts)
    {
        using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        var seen = new Dictionary<object, int>(ReferenceEqualityComparer.Instance);
        foreach (var part in parts) Walk(part, hash, seen, 0);
        return Convert.ToHexString(hash.GetHashAndReset())[..16];
    }

    static void Int(IncrementalHash h, int v) => h.AppendData(BitConverter.GetBytes(v));

    static void Float(IncrementalHash h, float v) => Int(h, BitConverter.SingleToInt32Bits(v));

    static void Text(IncrementalHash h, string s)
    {
        Int(h, s.Length);
        h.AppendData(System.Text.Encoding.UTF8.GetBytes(s));
    }

    static bool AddedSinceOrPaint(FieldInfo f, object held) =>
        held == null && (f.FieldType == typeof(List<KitStorey>) || f.Name is nameof(KitMesh.gathered) or "followed" or "grain") ||
        held is false && (f.Name is nameof(KitMesh.grownWhole) or nameof(KitMesh.slim) or "underLids" or "soft") ||
        held is System.Collections.ICollection { Count: 0 } && f.Name is nameof(KitMesh.Skin.soft) or "rails" ||
        f.Name == "sown" && f.DeclaringType == typeof(KitMesh) ||
        held is List<Vector2> && f.Name == "uvs" && (f.DeclaringType == typeof(KitMesh.Skin) || f.DeclaringType == typeof(GrownSkin));

    static void Walk(object o, IncrementalHash h, Dictionary<object, int> seen, int depth)
    {
        if (depth > 40) throw new InvalidOperationException("deeper than a mesh should be");
        if (o == null)
        {
            Int(h, -1);
            return;
        }
        switch (o)
        {
            case float f: Float(h, f); return;
            case double d: h.AppendData(BitConverter.GetBytes(BitConverter.DoubleToInt64Bits(d))); return;
            case int i: Int(h, i); return;
            case bool b: Int(h, b ? 1 : 0); return;
            case string s: Text(h, s); return;
            case Vector2 v: Float(h, v.x); Float(h, v.y); return;
            case Vector3 v: Float(h, v.x); Float(h, v.y); Float(h, v.z); return;
            case List<Vector3> list: Int(h, list.Count); foreach (var v in list) { Float(h, v.x); Float(h, v.y); Float(h, v.z); } return;
            case List<Vector2> list: Int(h, list.Count); foreach (var v in list) { Float(h, v.x); Float(h, v.y); } return;
            case List<int> list: Int(h, list.Count); foreach (var v in list) Int(h, v); return;
            case Delegate: return;
        }
        var t = o.GetType();
        if (t.IsPrimitive || t.IsEnum || t == typeof(decimal))
        {
            Text(h, o.ToString());
            return;
        }
        if (!t.IsValueType)
        {
            if (seen.TryGetValue(o, out int at))
            {
                Int(h, -2);
                Int(h, at);
                return;
            }
            seen[o] = seen.Count;
        }
        if (o is IEnumerable many && !(t.Namespace == null && !t.IsGenericType))
        {
            int n = 0;
            foreach (var item in many)
            {
                Walk(item, h, seen, depth + 1);
                n++;
            }
            Int(h, n);
            return;
        }
        foreach (var f in t.GetFields(Fields).Where(f => !typeof(Delegate).IsAssignableFrom(f.FieldType) && !f.FieldType.IsInterface && !AddedSinceOrPaint(f, f.GetValue(o))).OrderBy(f => f.Name, StringComparer.Ordinal))
            Walk(f.GetValue(o), h, seen, depth + 1);
    }
}
