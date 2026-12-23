using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;

// Calls: the game's own by name, and the few of .NET's that are known. A call that is not in these lists is refused.
public sealed partial class Writer
{
    static readonly HashSet<string> sums = new("Sqrt Sin Cos Tan Asin Acos Atan Atan2 Exp Log10 Pow Abs Floor Min Max Sign".Split(' '));

    string Given(IInvocationOperation i, IMethodSymbol m, List<string> after)
    {
        int last = -1;
        var all = new List<string>();
        foreach (var a in i.Arguments)
        {
            if (a.Parameter.Ordinal < last) return Say(i, "arguments out of their order");
            last = a.Parameter.Ordinal;
            all.Add(Argument(a, after));
        }
        return string.Join(", ", all);
    }

    string Argument(IArgumentOperation a, List<string> after)
    {
        if (a.Parameter.RefKind != RefKind.Out) return Value(a.Value, null);
        string box = Temp();
        if (a.Value is not IDiscardOperation) after.Add(Assign(a.Value, box + ".v"));
        return $"({box} = {{ v: null }})";
    }

    string After(string call, List<string> after, ITypeSymbol gives)
    {
        if (after.Count == 0) return call;
        if (gives.SpecialType == SpecialType.System_Void) return $"({call}, {string.Join(", ", after)})";
        string t = Temp();
        return $"({t} = {call}, {string.Join(", ", after)}, {t})";
    }

    string Receiver(IOperation at, IMethodSymbol m)
    {
        string said = Expression(at);
        if (!at.Type.IsValueType || !reached.ChangesItself(m)) return said;
        bool place = at is ILocalReferenceOperation or IParameterReferenceOperation or IArrayElementReferenceOperation or IInstanceReferenceOperation || at is IFieldReferenceOperation { Field.IsReadOnly: false };
        return place ? said : $"$copy({said})";
    }

    string Called(IInvocationOperation i)
    {
        var m = i.TargetMethod;
        var after = new List<string>();
        if (m.MethodKind == MethodKind.DelegateInvoke) return After($"{Expression(i.Instance)}({Given(i, m, after)})", after, m.ReturnType);
        if (m.MethodKind == MethodKind.LocalFunction) return After($"{Local(m.Name)}({Given(i, m, after)})", after, m.ReturnType);
        if (!Reached.Ours(m)) return Known(i, m);
        string given = Given(i, m, after);
        if (m.IsStatic) return After($"{MethodName(m)}({given})", after, m.ReturnType);
        bool up = m.MethodKind == MethodKind.Constructor && !Same(m.ContainingType, i.Instance?.Type) || i.Instance?.Syntax is Microsoft.CodeAnalysis.CSharp.Syntax.BaseExpressionSyntax;
        return After($"{(up ? "super" : Receiver(i.Instance, m))}.{MethodName(m)}({given})", after, m.ReturnType);
    }

    string Created(IObjectCreationOperation c)
    {
        string type = c.Type.OriginalDefinition.ToDisplayString(), made0;
        var given = c.Arguments.Select(a => Value(a.Value, null)).ToArray();
        if (Reached.Ours(c.Type))
            made0 = $"new {TypeName((INamedTypeSymbol)c.Type)}(){(c.Constructor is { IsImplicitlyDeclared: false } own ? $".{MethodName(own)}({string.Join(", ", given)})" : "")}";
        else if (type == "System.Collections.Generic.List<T>" && (given.Length == 0 || c.Arguments[0].Parameter.Type.SpecialType == SpecialType.System_Int32)) made0 = "[]";
        else if (type is "System.Collections.Generic.Dictionary<TKey, TValue>" or "System.Collections.Generic.HashSet<T>" && given.Length == 0 && KeyFine((INamedTypeSymbol)c.Type)) made0 = "new $Table()";
        else if (type == "string" && c.Arguments.Length == 1 && c.Arguments[0].Value.Type is IArrayTypeSymbol) made0 = $"$text({given[0]})";
        else return Say(c, $"new {c.Constructor?.ToDisplayString() ?? type}");
        if (c.Initializer == null) return made0;
        string held = Temp();
        made.Push(held);
        string each = string.Join(", ", c.Initializer.Initializers.Select(Expression));
        made.Pop();
        return each == "" ? made0 : $"({held} = {made0}, {each}, {held})";
    }

    static bool KeyFine(INamedTypeSymbol t) => t.TypeArguments[0] is var k && (Plain(k) && !NotHeld(k) && Kind(k) is not (SpecialType.System_Single or SpecialType.System_Double) && !(k.IsReferenceType && k.GetMembers("Equals").OfType<IMethodSymbol>().Any(m => m.IsOverride) && k.SpecialType != SpecialType.System_String));

    static string Whose(ITypeSymbol t) => t is IArrayTypeSymbol ? "Array" : t.OriginalDefinition.ToDisplayString() switch
    {
        "System.Collections.Generic.List<T>" or "System.Collections.Generic.IReadOnlyList<T>" or "System.Collections.Generic.IReadOnlyCollection<T>" => "List",
        "System.Collections.Generic.Dictionary<TKey, TValue>" => "Dictionary",
        "System.Collections.Generic.HashSet<T>" => "HashSet",
        "System.Collections.Generic.KeyValuePair<TKey, TValue>" => "Pair",
        "System.Collections.Generic.Dictionary<TKey, TValue>.ValueCollection" or "System.Collections.Generic.Dictionary<TKey, TValue>.KeyCollection" => "Collection",
        var s => s,
    };

    string Property(IPropertyReferenceOperation p)
    {
        if (!Reached.Ours(p.Property)) return ReadElsewhere(p);
        if (p.Property.IsIndexer) return $"{Expression(p.Instance)}.{MethodName(p.Property.GetMethod)}({string.Join(", ", p.Arguments.Select(a => Value(a.Value, null)))})";
        if (!p.Property.IsStatic) return $"{Expression(p.Instance)}.{p.Property.Name}";
        return Reached.Auto(p.Property) ? StaticField(p.Property) : $"{MethodName(p.Property.GetMethod)}()";
    }

    string ReadElsewhere(IPropertyReferenceOperation p)
    {
        if (p.Instance == null) return Say(p, p.Property.ToDisplayString());
        string at = Expression(p.Instance), by = p.Arguments.Length == 1 ? Expression(p.Arguments[0].Value) : null;
        if (p.Property.ContainingType.OriginalDefinition.SpecialType == SpecialType.System_Nullable_T) return p.Property.Name == "Value" ? $"$val({at})" : $"({at} != null)";
        return (Whose(p.Instance.Type), p.Property.Name) switch
        {
            ("List", "Count") or ("Array", "Length") or ("string", "Length") => $"{at}.length",
            ("List", "this[]") => $"$at({at}, {by})",
            ("string", "this[]") => $"$code({at}, {by})",
            ("Dictionary", "this[]") => $"{at}.get({by})",
            ("Dictionary" or "HashSet", "Count") => $"{at}.size",
            ("Dictionary", "Values") => $"{at}.values()",
            ("Dictionary", "Keys") => $"{at}.keys()",
            ("Pair", "Key" or "Value") => $"{at}.{p.Property.Name}",
            _ => Say(p, p.Property.ToDisplayString()),
        };
    }

    string PutElsewhere(IPropertyReferenceOperation p, string value)
    {
        if (p.Arguments.Length != 1) return Say(p, p.Property.ToDisplayString());
        string at = Expression(p.Instance), by = Expression(p.Arguments[0].Value);
        return Whose(p.Instance.Type) switch
        {
            "List" => $"$put({at}, {by}, {value})",
            "Dictionary" => $"{at}.set({by}, {value})",
            _ => Say(p, p.Property.ToDisplayString()),
        };
    }

    string Known(IInvocationOperation i, IMethodSymbol m)
    {
        string whose = Whose(m.ContainingType), name = m.Name;
        if (m.ContainingType.ToDisplayString() is "System.Math" or "System.MathF")
        {
            var given = i.Arguments.Select(a => Expression(a.Value)).ToArray();
            var k = Kind(m.ReturnType);
            if (k is not (SpecialType.System_Double or SpecialType.System_Single or SpecialType.System_Int32)) return Say(i, m.ToDisplayString());
            string call = name == "Ceiling" ? $"Math.ceil({given[0]})" : name == "Round" && given.Length == 1 ? $"$round({given[0]})" : name == "Log" && given.Length == 1 ? $"Math.log({given[0]})" : sums.Contains(name) ? $"Math.{char.ToLowerInvariant(name[0])}{name[1..]}({string.Join(", ", given)})" : null;
            if (call == null) return Say(i, m.ToDisplayString());
            return m.ContainingType.Name == "MathF" ? $"$f({call})" : call;
        }
        if (whose == "string" && m.IsStatic && name == "IsNullOrEmpty") return $"!{Expression(i.Arguments[0].Value)}";
        if (whose == "char" && name == "IsLetter" && i.Arguments.Length == 1) return $"$letter({Expression(i.Arguments[0].Value)})";
        if (whose == "float" && name is "IsNaN") return $"Number.isNaN({Expression(i.Arguments[0].Value)})";
        if (m.ContainingType.ToDisplayString() == "System.Array" && name is "FindAll" or "ConvertAll") return $"{Expression(i.Arguments[0].Value)}.{(name == "FindAll" ? "filter" : "map")}((v) => {Expression(i.Arguments[1].Value)}(v))";
        if (i.Instance == null) return Say(i, m.ToDisplayString());
        string at = Expression(i.Instance);
        if (whose == "Dictionary" && name == "TryGetValue")
        {
            var after = new List<string>();
            string key = Expression(i.Arguments[0].Value), box = Argument(i.Arguments[1], after);
            return After($"{at}.read({key}, {box}, {Default(((INamedTypeSymbol)i.Instance.Type).TypeArguments[1], i.Syntax)})", after, m.ReturnType);
        }
        var by = i.Arguments.Select(a => Value(a.Value, null)).ToArray();
        string kinds = string.Join(" ", m.Parameters.Select(p => p.Type.SpecialType switch { SpecialType.System_Char => "char", SpecialType.System_String => "string", SpecialType.System_Int32 => "int", _ => "other" }));
        bool plain = i.Instance.Type is INamedTypeSymbol { TypeArguments.Length: > 0 } g && Plain(g.TypeArguments[0]);
        return (whose, name, kinds) switch
        {
            ("List", "Add", _) => $"{at}.push({by[0]})",
            ("List", "AddRange", _) when Whose(i.Arguments[0].Value is IConversionOperation c ? c.Operand.Type : i.Arguments[0].Value.Type) is "List" or "Array" => $"$addAll({at}, {by[0]})",
            ("List", "Clear", _) => $"({at}.length = 0)",
            ("List", "RemoveAt", _) => $"$removeAt({at}, {by[0]})",
            ("List", "Insert", _) => $"{at}.splice({by[0]}, 0, {by[1]})",
            ("List", "Exists", _) => $"{at}.some((v) => {by[0]}(v))",
            ("List", "ToArray", _) => $"{at}.slice()",
            ("List", "Contains", _) when plain => $"{at}.includes({by[0]})",
            ("List", "IndexOf", _) when plain => $"{at}.indexOf({by[0]})",
            ("Dictionary", "ContainsKey", _) or ("HashSet", "Contains", _) => $"{at}.has({by[0]})",
            ("Dictionary", "Add", _) => $"{at}.add({by[0]}, {by[1]})",
            ("HashSet", "Add", _) => $"{at}.joins({by[0]})",
            ("Dictionary" or "HashSet", "Remove", "other" or "int" or "string") => $"{at}.delete({by[0]})",
            ("Dictionary" or "HashSet", "Clear", _) => $"{at}.clear()",
            ("string", "Split", "char other") when i.Arguments[1].Value.ConstantValue is { HasValue: true, Value: 0 } => $"{at}.split($char({by[0]}))",
            ("string", "Substring", _) => $"$sub({at}, {string.Join(", ", by)})",
            ("string", "IndexOf" or "LastIndexOf", "char") => $"{at}.{(name[0] == 'I' ? "indexOf" : "lastIndexOf")}($char({by[0]}))",
            ("string", "Contains", "char") => $"{at}.includes($char({by[0]}))",
            ("string", "EndsWith" or "StartsWith", "char") => $"{at}.{(name[0] == 'E' ? "endsWith" : "startsWith")}($char({by[0]}))",
            ("string", "EndsWith" or "StartsWith", "string") when i.Arguments[0].Value.ConstantValue is { HasValue: true, Value: string s } && s.All(char.IsAscii) && s != "" => $"{at}.{(name[0] == 'E' ? "endsWith" : "startsWith")}({by[0]})",
            ("string", "ToLowerInvariant", _) => $"$lower({at})",
            ("string", "ToCharArray", "") => $"$chars({at})",
            _ => Say(i, m.ToDisplayString()),
        };
    }
}
