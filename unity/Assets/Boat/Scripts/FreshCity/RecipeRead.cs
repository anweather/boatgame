using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;

// Reads a city's recipe (#1794) from its file's text, plain JSON: what it says is laid over the defaults, and every mistake is told in plain words with its line and what may stand there instead, all of them at once. What a recipe names must be there: its theme, its buildings in that theme's kit, its districts, its places.
public sealed class RecipeMistake : Exception
{
    public readonly IReadOnlyList<string> all;

    public RecipeMistake(string file, IReadOnlyList<string> all) : base($"{file}: " + string.Join("\n" + file + ": ", all)) => this.all = all;
}

public static class RecipeRead
{
    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    public static CityRecipe Of(string text, string file = "the recipe") => Whole(new CityRecipe(), text, file);

    public static CityRecipe Town(string city, string town, string file)
    {
        var recipe = Of(city, "the city of " + file);
        recipe.high = null;
        return Whole(recipe, town, file);
    }

    static CityRecipe Whole(CityRecipe recipe, string text, string file)
    {
        var wrong = new List<string>();
        try
        {
            var whole = new RecipeText(text).Whole();
            if (whole.of is Dictionary<string, RecipeText.Node> said) Laid(recipe, said, "", wrong);
            else wrong.Add("line 1: a recipe begins with {");
        }
        catch (FormatException broken)
        {
            wrong.Add(broken.Message);
        }
        if (wrong.Count == 0) Checked(recipe, wrong);
        if (wrong.Count == 0) Sized(recipe);
        return wrong.Count == 0 ? recipe : throw new RecipeMistake(file, wrong);
    }

    static void Laid(object onto, Dictionary<string, RecipeText.Node> said, string where, List<string> wrong)
    {
        var fields = onto.GetType().GetFields(BindingFlags.Instance | BindingFlags.Public);
        foreach (var (name, node) in said.Select(p => (p.Key, p.Value)))
        {
            var field = Array.Find(fields, f => f.Name == name);
            if (field == null) wrong.Add($"line {node.line}: {(where == "" ? "a recipe" : $"\"{where}\"")} has no \"{name}\"{Near(name, fields.Select(f => f.Name))}");
            else if (Read(node, field.FieldType, field.GetValue(onto), field.GetCustomAttribute<HeldAttribute>(), where == "" ? name : where + "." + name, wrong, out var value)) field.SetValue(onto, value);
        }
    }

    static bool Read(RecipeText.Node node, Type type, object was, HeldAttribute held, string where, List<string> wrong, out object value)
    {
        value = null;
        bool Wrong(string wanted)
        {
            wrong.Add($"line {node.line}: \"{where}\" ({held?.what}) wants {wanted}, not {node.Said}");
            return false;
        }
        if (type == typeof(string)) return node.of is string s ? (value = s) != null : Wrong("words in quotes");
        if (type == typeof(bool)) return node.of is bool b ? (value = b) != null : Wrong("true or false");
        if (type.IsEnum)
        {
            string found = node.of is string word ? Array.Find(Enum.GetNames(type), n => string.Equals(n, word, StringComparison.OrdinalIgnoreCase)) : null;
            return found != null ? (value = Enum.Parse(type, found)) != null : Wrong("one of " + string.Join(", ", Enum.GetNames(type).Select(n => n.ToLowerInvariant())));
        }
        if (type == typeof(float) || type == typeof(int))
        {
            if (node.of is not double number) return Wrong("a number");
            if (type == typeof(int) && number != Math.Floor(number)) return Wrong("a whole number");
            if (number < held.least || number > held.most) return Wrong($"a number from {held.least.ToString(Inv)} to {held.most.ToString(Inv)}");
            value = type == typeof(int) ? (object)(int)number : (float)number;
            return true;
        }
        if (type.IsArray)
        {
            if (node.of is not List<RecipeText.Node> list) return Wrong("a list in [ ]");
            var to = Array.CreateInstance(type.GetElementType(), list.Count);
            bool all = true;
            for (int k = 0; k < list.Count; k++)
            {
                all &= Read(list[k], type.GetElementType(), null, held, $"{where}[{k + 1}]", wrong, out var one);
                if (one != null) to.SetValue(one, k);
            }
            value = to;
            return all;
        }
        if (node.of is not Dictionary<string, RecipeText.Node> said) return Wrong("more values in { }");
        int before = wrong.Count;
        value = was ?? Activator.CreateInstance(type);
        Laid(value, said, where, wrong);
        return wrong.Count == before;
    }

    static string Near(string name, IEnumerable<string> known)
    {
        var all = known.ToList();
        string close = all.OrderBy(k => Apart(k, name)).First();
        return Apart(close, name) <= 2 ? $"; is it \"{close}\"?" : "; it may have " + string.Join(", ", all);
    }

    static int Apart(string a, string b)
    {
        var row = Enumerable.Range(0, b.Length + 1).ToArray();
        for (int i = 1; i <= a.Length; i++)
        {
            int corner = row[0];
            row[0] = i;
            for (int j = 1; j <= b.Length; j++)
            {
                int up = row[j];
                row[j] = Math.Min(Math.Min(row[j], row[j - 1]) + 1, corner + (char.ToLowerInvariant(a[i - 1]) == char.ToLowerInvariant(b[j - 1]) ? 0 : 1));
                corner = up;
            }
        }
        return row[b.Length];
    }

    static void Sized(CityRecipe r)
    {
        foreach (var t in r.trades)
        {
            var type = CityRecipes.ThemeOf(r).buildings.First(b => b.name == t.type);
            t.Role = type.role;
            if (t.wide <= 0f) t.wide = type.width;
            if (t.deep <= 0f) t.deep = type.depth;
        }
    }

    static void Checked(CityRecipe r, List<string> wrong)
    {
        foreach (var (which, square) in new[] { ("landing", r.landing), ("market.square", r.market.square), ("great.square", r.great.square) })
            if (Array.IndexOf(SquareForm.Shapes, square.shape) < 0) wrong.Add($"{which}: no shape \"{square.shape}\"; it may be {string.Join(", ", SquareForm.Shapes)}");
        void Must(string name, object value, string what)
        {
            if (value == null || value is ICollection { Count: 0 }) wrong.Add($"\"{name}\" is not said: {what}");
        }
        Must("kind", r.kind, "the recipe's own short name");
        Must("theme", r.theme, "the city theme whose kit it uses");
        Must("great.type", r.great.type, "the great building");
        Must("districts", r.districts, "a city needs its districts, each with its reason");
        Must("ways", r.ways, "a city needs its main ways");
        Must("houses.kinds", r.houses.kinds, "a city needs a house to live in");
        Must("rowNames", r.rowNames, "names for its rows and lanes");
        if (wrong.Count > 0) return;
        if (Biomes.All.All(b => b.id != r.land.biome)) wrong.Add($"\"land.biome\": no kind of island is called \"{r.land.biome}\"{Near(r.land.biome, Biomes.All.Select(b => b.id))}");
        if (r.land.leastPeak > r.land.mostPeak) wrong.Add($"\"land\": its highest hill is to be at least {r.land.leastPeak.ToString(Inv)} m and at most {r.land.mostPeak.ToString(Inv)} m");
        var theme = CityThemes.Find(r.theme);
        if (theme == null) wrong.Add($"\"theme\": no city theme is called \"{r.theme}\"{Near(r.theme, CityThemes.All.Select(t => t.id))}");
        else
            foreach (string type in r.TypesNamed().Distinct())
                if (theme.buildings.All(b => b.name != type)) wrong.Add($"the kit of \"{r.theme}\" has no building called \"{type}\"{Near(type ?? "", theme.buildings.Select(b => b.name))}");
        if (theme != null)
            foreach (string kind in r.things.poor.Concat(r.things.doors).Concat(r.things.shore).Concat(r.things.pans).Append(r.things.shrine).Append(r.things.afloat ?? r.things.shrine).Append(r.things.empty ?? r.things.shrine).Append(r.things.edge ?? r.things.shrine).Append(r.things.end ?? r.things.shrine).Distinct())
                if (!CityRecipes.HasThing(theme, kind)) wrong.Add($"\"things\": the kit of \"{r.theme}\" has no \"{kind}\"; it has {string.Join(", ", CityThemes.KitOf(theme).furniture.Select(f => f.name))}");
        foreach (var d in r.districts)
        {
            if (!Districts.Kinds.Contains(d.kind)) wrong.Add($"\"districts\": no part of a city is called \"{d.kind}\"{Near(d.kind ?? "", Districts.Kinds)}");
            if (string.IsNullOrWhiteSpace(d.why)) wrong.Add($"\"districts\": the {d.kind} does not say why it lies there");
            if (d.paint.Length != 3) wrong.Add($"\"districts\": the paint of the {d.kind} is three numbers");
        }
        foreach (string needed in r.town != null ? new[] { Districts.MarketPlace, Districts.Core } : new[] { Districts.Quay, Districts.MarketPlace, Districts.Great, Districts.Works })
            if (r.District(needed) == null) wrong.Add($"\"districts\": every {(r.town != null ? "town" : "city")} has its {needed}, and this one says none");
        if (r.town?.thing != null && theme != null && !CityRecipes.HasThing(theme, r.town.thing)) wrong.Add($"\"town.thing\": the kit of \"{r.theme}\" has no \"{r.town.thing}\"");
        foreach (var (near, by) in r.trades.Select(t => (t.near, $"the {t.type}")).Concat(r.high == null ? Array.Empty<(string, string)>() : new[] { (r.high.near, $"the {r.high.type}") }).Concat(r.houses.greens.Select(g => (g, "a green"))).Concat(r.houses.poorIn.Select(p => (p, "the poor"))))
            if (r.District(near) == null) wrong.Add($"{by} is to lie by \"{near}\", which is none of its districts{Near(near ?? "", r.districts.Select(d => d.kind ?? ""))}");
        foreach (var w in r.ways)
            foreach (string place in new[] { w.from, w.to })
                if (!MainWays.Places.Contains(place)) wrong.Add($"\"ways\": {w.name} goes by \"{place}\"{Near(place ?? "", MainWays.Places)}");
        if (r.ground.by == LevelledBy.Boards && r.things.afloat == null) wrong.Add("\"things.afloat\" is not said: what lies in the channels between the flats");
        if (r.ground.by is LevelledBy.Boards or LevelledBy.Dikes && r.land.flats <= 0f) wrong.Add("\"ground.by\" says boards or dikes, and \"land.flats\" says there is no water to lay them over");
        if (r.Homes == 0) wrong.Add("\"districts\": none says how many homes it has");
        if (!SideStreets.CornerReasons.Contains(r.streets.unevenCorner)) wrong.Add($"\"streets.unevenCorner\": nothing called \"{r.streets.unevenCorner}\" can stand at a corner");
        if (r.great.deeps.Length == 0) wrong.Add("\"great.deeps\": the great building has no depth");
        foreach (string c in r.streets.corners)
            if (!SideStreets.CornerReasons.Contains(c)) wrong.Add($"\"streets.corners\": nothing called \"{c}\" can stand at a corner{Near(c ?? "", SideStreets.CornerReasons)}");
        if (r.streets.corners.Length == 0) wrong.Add("\"streets.corners\": a corner needs something to stand at it");
    }
}
