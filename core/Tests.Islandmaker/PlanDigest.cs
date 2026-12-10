// A plan's digest: every field and every plain property of the game's own types walked in a fixed order, a float by its bits, so two plans have the same digest only when they are the same value for value (C162).
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;

public static class PlanDigest
{
    const BindingFlags Fields = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

    public static string Of(params object[] parts)
    {
        var text = new StringBuilder();
        var seen = new Dictionary<object, int>(ReferenceEqualityComparer.Instance);
        foreach (var part in parts) Walk(part, text, seen, 0);
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(text.ToString())))[..16];
    }

    static bool Plain(Type t) => t.IsPrimitive || t.IsEnum || t == typeof(string) || t == typeof(decimal);

    static bool Skipped(Type t) => typeof(Delegate).IsAssignableFrom(t) || t.IsInterface && !typeof(IEnumerable).IsAssignableFrom(t) || t.GetInterfaces().Any(i => i.Name.EndsWith("Ground", StringComparison.Ordinal));

    static bool Ours(Type t) => t.Namespace == null && !t.IsGenericType;

    static bool Unitys(Type t) => t.Namespace == "UnityEngine" && t.IsValueType;

    static void Walk(object o, StringBuilder text, Dictionary<object, int> seen, int depth)
    {
        if (depth > 40) throw new InvalidOperationException("the plan is deeper than a plan should be");
        if (o == null)
        {
            text.Append("~;");
            return;
        }
        var t = o.GetType();
        if (Skipped(t)) return;
        switch (o)
        {
            case float f:
                text.Append(BitConverter.SingleToInt32Bits(f)).Append(';');
                return;
            case double d:
                text.Append(BitConverter.DoubleToInt64Bits(d)).Append(';');
                return;
        }
        if (Plain(t))
        {
            text.Append(o).Append(';');
            return;
        }
        if (!t.IsValueType)
        {
            if (seen.TryGetValue(o, out int at))
            {
                text.Append('@').Append(at).Append(';');
                return;
            }
            seen[o] = seen.Count;
        }
        text.Append(t.Name).Append('{');
        if (o is IEnumerable many && !Ours(t))
        {
            foreach (var item in many) Walk(item, text, seen, depth + 1);
        }
        else
        {
            foreach (var f in t.GetFields(Fields).Where(f => !Skipped(f.FieldType)).OrderBy(f => f.Name, StringComparer.Ordinal))
            {
                text.Append(f.Name).Append('=');
                Walk(f.GetValue(o), text, seen, depth + 1);
            }
            if (Ours(t))
                foreach (var p in t.GetProperties(BindingFlags.Instance | BindingFlags.Public).Where(p => p.GetIndexParameters().Length == 0 && p.CanRead && (Plain(p.PropertyType) || Unitys(p.PropertyType))).OrderBy(p => p.Name, StringComparer.Ordinal))
                {
                    text.Append(p.Name).Append(':');
                    object value;
                    try
                    {
                        value = p.GetValue(o);
                    }
                    catch (TargetInvocationException)
                    {
                        text.Append("!;");
                        continue;
                    }
                    Walk(value, text, seen, depth + 1);
                }
        }
        text.Append('}');
    }
}
