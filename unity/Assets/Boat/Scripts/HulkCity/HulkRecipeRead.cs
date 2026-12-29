using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;

// Reads a hulk city's recipe (#1794) from plain JSON (RecipeText): what it says laid over the defaults, a mistake told with its line and what may stand there. A reader of its own beside RecipeRead, which knows only the land cities' recipe.
public static class HulkRecipeRead
{
    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    public static HulkRecipe Of(string text, string file, Action<HulkRecipe, List<string>> held)
    {
        var wrong = new List<string>();
        var recipe = new HulkRecipe();
        try
        {
            if (new RecipeText(text).Whole().of is Dictionary<string, RecipeText.Node> said) Laid(recipe, said, "", wrong);
            else wrong.Add("line 1: a recipe begins with {");
        }
        catch (FormatException broken)
        {
            wrong.Add(broken.Message);
        }
        if (wrong.Count == 0) held(recipe, wrong);
        return wrong.Count == 0 ? recipe : throw new RecipeMistake(file, wrong);
    }

    static void Laid(object onto, Dictionary<string, RecipeText.Node> said, string where, List<string> wrong)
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
