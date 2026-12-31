using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;

// Lays what a recipe's plain JSON says (RecipeText) on an object's public fields by their names, each held to its bounds (Held), a mistake told with its line. The ships' and the castle town's recipes are read by it.
public static class RecipeFields
{
    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    public static void Laid(object onto, Dictionary<string, RecipeText.Node> said, string where, List<string> wrong)
    {
        var fields = onto.GetType().GetFields(BindingFlags.Instance | BindingFlags.Public);
        foreach (var pair in said)
        {
            var field = Array.Find(fields, f => f.Name == pair.Key);
            if (field == null)
            {
                wrong.Add($"line {pair.Value.line}: {(where == "" ? "a recipe" : $"\"{where}\"")} has no \"{pair.Key}\"; it may have {string.Join(", ", fields.Select(f => f.Name))}");
                continue;
            }
            string name = where == "" ? pair.Key : $"{where}.{pair.Key}";
            if (Value(pair.Value, field.FieldType, field.GetCustomAttribute<HeldAttribute>(), name, wrong) is { } value) field.SetValue(onto, value);
        }
    }

    static object Value(RecipeText.Node node, Type type, HeldAttribute held, string where, List<string> wrong)
    {
        object Wants(string what)
        {
            wrong.Add($"line {node.line}: \"{where}\" ({held?.what}) wants {what}, not {node.Said}");
            return null;
        }
        if (type == typeof(string)) return node.of as string ?? Wants("words in quotes");
        if (type == typeof(bool)) return node.of is bool ? node.of : Wants("true or false");
        if (type.IsEnum)
        {
            var names = Enum.GetNames(type);
            string found = node.of is string word ? Array.Find(names, n => string.Equals(n, word, StringComparison.OrdinalIgnoreCase)) : null;
            return found != null ? Enum.Parse(type, found) : Wants("one of " + string.Join(", ", names.Select(n => n.ToLowerInvariant())));
        }
        if (type == typeof(float) || type == typeof(int))
        {
            if (node.of is not double number || type == typeof(int) && number != Math.Floor(number)) return Wants(type == typeof(int) ? "a whole number" : "a number");
            if (number < held.least || number > held.most) return Wants($"a number from {held.least.ToString(Inv)} to {held.most.ToString(Inv)}");
            return type == typeof(int) ? (int)number : (object)(float)number;
        }
        if (type.IsArray)
        {
            if (node.of is not List<RecipeText.Node> list) return Wants("a list in [ ]");
            var all = Array.CreateInstance(type.GetElementType(), list.Count);
            for (int k = 0; k < list.Count; k++)
                if (Value(list[k], type.GetElementType(), held, $"{where}[{k + 1}]", wrong) is { } one) all.SetValue(one, k);
            return all;
        }
        if (node.of is not Dictionary<string, RecipeText.Node> said) return Wants("more values in { }");
        var made = Activator.CreateInstance(type);
        Laid(made, said, where, wrong);
        return made;
    }
}
