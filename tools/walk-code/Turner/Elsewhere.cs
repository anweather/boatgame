using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;

// Calls: the game's own by name, and the few of .NET's that are known. A call that is not in these lists is refused.
public sealed partial class Writer
{
    static readonly HashSet<string> sums = new("Sqrt Sin Cos Tan Asin Acos Atan Atan2 Exp Log10 Pow Abs Floor Min Max Sign".Split(' '));

    static readonly Dictionary<string, string> heart = new()
    {
        ["SureTrig.Sin(float)"] = "$sin", ["SureTrig.Cos(float)"] = "$cos", ["SureTrig.SinCos(float)"] = "$sinCos",
        ["Seeded.Storm(int, long, long, long, int)"] = "$storm", ["Seeded.Calm(int, long, long, long, int)"] = "$calm", ["Seeded.Fog(int, long, long, long, long, int)"] = "$fog",
    };

    static readonly Dictionary<string, string> parts = new() { ["SeaWaves.SampleSideBySide"] = "$sampleSideBySide" };

    static readonly Dictionary<string, (string by, string more)> quick = new() { ["SeaWaves.Sample"] = ("$sampleOne", "Vector3"), ["OpenSea.BreakingEach"] = ("$breakingMany", "Breakers_FoldAt_Single") };

    public static bool ByHeart(IMethodSymbol m) => heart.ContainsKey(m.ToDisplayString());

    public static bool NeverSaid(IMethodSymbol m) => m.IsPartialDefinition && m.PartialImplementationPart == null;

    public static bool IsSpan(ITypeSymbol t) => t?.OriginalDefinition.ToDisplayString() == "System.ReadOnlySpan<T>";

    public static bool IsLaidOut(ITypeSymbol t) => t?.OriginalDefinition.ToDisplayString() == "System.Span<T>";

    string KeyTold(ITypeSymbol t, string k, IOperation at)
    {
        if (t.SpecialType == SpecialType.System_String) return $"JSON.stringify({k})";
        if (t.SpecialType != SpecialType.None && t.IsValueType && !NotHeld(t) || t.TypeKind == TypeKind.Enum) return k;
        if (t is INamedTypeSymbol { IsTupleType: true } pair) return string.Join(" + \",\" + ", pair.TupleElements.Select((e, n) => KeyTold(e.Type, $"{k}[{n}]", at)));
        if (!t.IsValueType || !Reached.Ours(t)) return Say(at, $"a table by {t.ToDisplayString()}");
        var parts = t.GetMembers().OfType<IFieldSymbol>().Where(f => !f.IsStatic && !f.IsConst).ToArray();
        var same = t.GetMembers("Equals").OfType<IMethodSymbol>().FirstOrDefault(m => Same(m.Parameters[0].Type, t))?.DeclaringSyntaxReferences[0].GetSyntax().DescendantTokens().Select(w => w.ValueText).ToHashSet();
        if (same != null && !same.Contains("this") && parts.Any(f => !same.Contains(f.Name))) return Say(at, $"a table by {t.ToDisplayString()}, which are the same by a rule of their own");
        return string.Join(" + \",\" + ", parts.Where(f => reached.fields.Contains(f, SymbolEqualityComparer.Default)).Select(f => KeyTold(f.Type, $"{k}.{f.Name}", at)));
    }

    string Keeps(string v, ITypeSymbol promise)
    {
        var all = InOrder(reached.types.Where(t => t.TypeKind == TypeKind.Class && t.AllInterfaces.Contains(promise, SymbolEqualityComparer.Default))).Select(t => $"{v} instanceof {TypeName(t)}").ToArray();
        return all.Length == 0 ? "false" : $"({string.Join(" || ", all)})";
    }

    string Given(IInvocationOperation i, IMethodSymbol m, List<string> after)
    {
        var all = new List<string>();
        var given = i.Arguments.OrderBy(a => a.Parameter.Ordinal).ToArray();
        if (!given.SequenceEqual(i.Arguments) && !given.All(a => Simple(a.Value)) && given.Count(a => !Still(a.Value)) > 1) return Say(i, "arguments out of their order, with something worked out among them");
        foreach (var a in given)
        {
            all.Add(Argument(a, after));
        }
        return string.Join(", ", all);
    }

    static bool Still(IOperation o) => o.ConstantValue.HasValue || o is IDefaultValueOperation || o is IConversionOperation { OperatorMethod: null } v && Still(v.Operand) || o is IArrayCreationOperation y && y.DimensionSizes.All(Still) && (y.Initializer?.ElementValues.All(Still) ?? true);

    string Argument(IArgumentOperation a, List<string> after)
    {
        if (a.Parameter.RefKind == RefKind.Ref) return Loan(a.Value);
        if (a.Parameter.RefKind == RefKind.In && a.Value is ILocalReferenceOperation or IParameterReferenceOperation or IFieldReferenceOperation or IArrayElementReferenceOperation or IInstanceReferenceOperation) return Expression(a.Value);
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
        if (Reached.Queue(m)) return m.Name == "For" ? $"$turns({Given(i, m, after)})" : m.Name == "Run" ? $"$ran({Given(i, m, after)})" : Say(i, m.ToDisplayString());
        if (parts.TryGetValue(m.ToDisplayString().Split('(')[0], out var part)) return $"{part}({Expression(i.Instance)}, {string.Join(", ", i.Arguments.Select(a => a.Parameter.RefKind == RefKind.Ref ? Loan(a.Value) : Expression(a.Value)))})";
        if (NeverSaid(m)) return "null";
        if (heart.TryGetValue(m.ToDisplayString(), out var known)) return $"{known}({string.Join(", ", i.Arguments.Select(a => Expression(a.Value)))})";
        if (!Reached.Ours(m)) return Known(i, m);
        if (i.Instance?.Type is ITypeParameterSymbol && !Plain(i.Instance.Type)) return Say(i, "a value of a generic asked by what it promises");
        string given = Given(i, m, after);
        if (m.IsStatic) return After($"{MethodName(m)}({given})", after, m.ReturnType);
        bool up = m.MethodKind == MethodKind.Constructor && !Same(m.ContainingType, i.Instance?.Type) || i.Instance?.Syntax is Microsoft.CodeAnalysis.CSharp.Syntax.BaseExpressionSyntax;
        return After($"{(up ? "super" : Receiver(i.Instance, m))}.{MethodName(m)}({given})", after, m.ReturnType);
    }

    string Created(IObjectCreationOperation c)
    {
        string type = c.Type.OriginalDefinition.ToDisplayString(), made0;
        var given = c.Arguments.Select(a => Ordinal(a.Value) ? "null" : Value(a.Value, null)).ToArray();
        if (Reached.Ours(c.Type))
            made0 = $"new {TypeName((INamedTypeSymbol)c.Type)}(){((c.Constructor is { IsImplicitlyDeclared: false } said ? said : Reached.Begins((INamedTypeSymbol)c.Type)) is { } own ? $".{MethodName(own)}({string.Join(", ", given)})" : "")}";
        else if (type == "System.Collections.Generic.List<T>" && (given.Length == 0 || c.Arguments[0].Parameter.Type.SpecialType == SpecialType.System_Int32)) made0 = "[]";
        else if (type == "System.Collections.Generic.List<T>" && given.Length == 1 && Whose(Plainly(c.Arguments[0].Value).Type) is "List" or "Array") made0 = $"{given[0]}.slice(){(Plain(((INamedTypeSymbol)c.Type).TypeArguments[0]) ? "" : ".map($copy)")}";
        else if (type is "System.Collections.Generic.Dictionary<TKey, TValue>" or "System.Collections.Concurrent.ConcurrentDictionary<TKey, TValue>" or "System.Collections.Generic.HashSet<T>" && given.Length == 0 && KeyFine((INamedTypeSymbol)c.Type)) made0 = "new $Table()";
        else if (type is "System.Collections.Generic.Dictionary<TKey, TValue>" or "System.Collections.Concurrent.ConcurrentDictionary<TKey, TValue>" or "System.Collections.Generic.HashSet<T>" && given.Length == 0 && ((INamedTypeSymbol)c.Type).TypeArguments[0] is INamedTypeSymbol { IsTupleType: true } pair && pair.TupleElements.All(e => e.Type.SpecialType is SpecialType.System_Int32 or SpecialType.System_String)) made0 = "new $Table(JSON.stringify)";
        else if (type is "System.Collections.Concurrent.ConcurrentDictionary<TKey, TValue>" or "System.Collections.Generic.Dictionary<TKey, TValue>" or "System.Collections.Generic.HashSet<T>" && given.Length == 0) made0 = KeyFine((INamedTypeSymbol)c.Type) ? "new $Table()" : $"new $Table(($k) => \"\" + {KeyTold(((INamedTypeSymbol)c.Type).TypeArguments[0], "$k", c)})";
        else if (type == "System.Lazy<T>" && c.Arguments.Length is 1 or 2 && c.Arguments[0].Parameter.Type.TypeKind == TypeKind.Delegate) made0 = $"$lazy({Value(c.Arguments[0].Value, null)})";
        else if (type == "System.Collections.Generic.SortedDictionary<TKey, TValue>" && c.Arguments.Length == 1 && c.Arguments[0].Value is var by && Ordinal(by) && ((INamedTypeSymbol)c.Type).TypeArguments[0].SpecialType == SpecialType.System_String) made0 = "new $Sorted()";
        else if (c.Type.SpecialType == SpecialType.System_Object) made0 = "{}";
        else if (IsSpan(c.Type) && given.Length is 1 or 3 && c.Arguments[0].Value.Type is IArrayTypeSymbol) made0 = $"$span({string.Join(", ", given)})";
        else if (type == "string" && c.Arguments.Length == 1 && c.Arguments[0].Value.Type is IArrayTypeSymbol) made0 = $"$text({given[0]})";
        else return Say(c, $"new {c.Constructor?.ToDisplayString() ?? type}");
        if (c.Initializer == null) return made0;
        string held = Temp();
        made.Push(held);
        string each = string.Join(", ", c.Initializer.Initializers.Select(Expression));
        made.Pop();
        return each == "" ? made0 : $"({held} = {made0}, {each}, {held})";
    }

    static IOperation Plainly(IOperation o)
    {
        while (o is IConversionOperation { IsImplicit: true } c) o = c.Operand;
        return o;
    }

    static bool Ordinal(IOperation o)
    {
        return Plainly(o) is IPropertyReferenceOperation p && p.Property.ToDisplayString() == "System.StringComparer.Ordinal";
    }

    static bool KeyFine(INamedTypeSymbol t) => Generics.All(t.TypeArguments[0], k => Plain(k) && !NotHeld(k) && Kind(k) is not (SpecialType.System_Single or SpecialType.System_Double) && !(k.IsReferenceType && k.GetMembers("Equals").OfType<IMethodSymbol>().Any(m => m.IsOverride) && k.SpecialType != SpecialType.System_String));

    static string Whose(ITypeSymbol t) => t is IArrayTypeSymbol || IsLaidOut(t) ? "Array" : t.OriginalDefinition.ToDisplayString() switch
    {
        "System.Collections.Generic.List<T>" or "System.Collections.Generic.IReadOnlyList<T>" or "System.Collections.Generic.IReadOnlyCollection<T>" => "List",
        "System.Collections.Generic.Dictionary<TKey, TValue>" or "System.Collections.Concurrent.ConcurrentDictionary<TKey, TValue>" or "System.Collections.Generic.IReadOnlyDictionary<TKey, TValue>" or "System.Collections.Generic.SortedDictionary<TKey, TValue>" => "Dictionary",
        "System.Collections.Generic.HashSet<T>" => "HashSet",
        "System.Collections.Generic.KeyValuePair<TKey, TValue>" => "Pair",
        "System.Collections.Generic.Dictionary<TKey, TValue>.ValueCollection" or "System.Collections.Generic.Dictionary<TKey, TValue>.KeyCollection" => "Collection",
        "System.ReadOnlySpan<T>" => "Span",
        var s => s,
    };

    string Property(IPropertyReferenceOperation p)
    {
        if (Reached.Queue(p.Property)) return Say(p, p.Property.ToDisplayString());
        if (!Reached.Ours(p.Property)) return ReadElsewhere(p);
        if (p.Property.IsIndexer) return $"{Expression(p.Instance)}.{MethodName(p.Property.GetMethod)}({string.Join(", ", p.Arguments.Select(a => Value(a.Value, null)))})";
        if (!p.Property.IsStatic) return $"{(p.Instance.Syntax is Microsoft.CodeAnalysis.CSharp.Syntax.BaseExpressionSyntax && !Reached.Auto(p.Property) ? "super" : Expression(p.Instance))}.{p.Property.Name}";
        return Reached.Auto(p.Property) ? StaticField(p.Property) : $"{MethodName(p.Property.GetMethod)}()";
    }

    string ReadElsewhere(IPropertyReferenceOperation p)
    {
        if (p.Instance == null) return Say(p, p.Property.ToDisplayString());
        if (p.Property.Name == "Length" && p.Instance is IInvocationOperation { TargetMethod: { Name: "GetValues", ContainingType.SpecialType: SpecialType.System_Enum } } all && all.Arguments[0].Value is ITypeOfOperation named) return named.TypeOperand.GetMembers().OfType<IFieldSymbol>().Count(f => f.IsConst).ToString();
        string at = Expression(p.Instance), by = p.Arguments.Length == 1 ? Expression(p.Arguments[0].Value) : null;
        if (p.Property.ContainingType.OriginalDefinition.SpecialType == SpecialType.System_Nullable_T) return p.Property.Name == "Value" ? $"$val({at})" : $"({at} != null)";
        return (Whose(p.Instance.Type), p.Property.Name) switch
        {
            ("Span", "Length") => $"{at}.length",
            ("Span", "this[]") => $"$seen({at}, {by})",
            ("List", "Count") or ("Array", "Length") or ("string", "Length") => $"{at}.length",
            ("List" or "Array", "this[]") => $"$at({at}, {by})",
            ("System.Lazy<T>", "Value") => $"{at}.value()",
            ("string", "this[]") => $"$code({at}, {by})",
            ("Dictionary", "this[]") => $"{at}.get({by})",
            ("Dictionary" or "HashSet", "Count") => $"{at}.size",
            ("Dictionary", "Values") => $"{at}.values()",
            ("Dictionary", "Keys") => $"{at}.keys()",
            ("Pair", "Key" or "Value") => $"{at}.{p.Property.Name}",
            ("System.Threading.Tasks.Task<TResult>", "Result") => $"$result({at})",
            ("System.Threading.Tasks.Task<TResult>" or "System.Threading.Tasks.Task", "IsCompleted") => $"$val({at}).done",
            ("System.Threading.Tasks.Task<TResult>" or "System.Threading.Tasks.Task", "IsFaulted") => $"$val({at}).wrong",
            _ => Say(p, p.Property.ToDisplayString()),
        };
    }

    string PutElsewhere(IPropertyReferenceOperation p, string value)
    {
        if (p.Arguments.Length != 1) return Say(p, p.Property.ToDisplayString());
        string at = Expression(p.Instance), by = Expression(p.Arguments[0].Value);
        return Whose(p.Instance.Type) switch
        {
            "List" or "Array" => $"$put({at}, {by}, {value})",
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
            if (name is "Max" or "Min" && k == SpecialType.System_Int64) return $"$long{name}({given[0]}, {given[1]})";
            if (name == "Clamp" && k is SpecialType.System_Double or SpecialType.System_Single or SpecialType.System_Int32) return $"$clamped({string.Join(", ", given)})";
            if (k is not (SpecialType.System_Double or SpecialType.System_Single or SpecialType.System_Int32)) return Say(i, m.ToDisplayString());
            string call = name == "Ceiling" ? $"Math.ceil({given[0]})" : name == "Round" && given.Length == 1 ? $"$round({given[0]})" : name == "Log" && given.Length == 1 ? $"Math.log({given[0]})" : name == "Clamp" ? $"Math.min(Math.max({given[0]}, {given[1]}), {given[2]})" : sums.Contains(name) ? $"Math.{char.ToLowerInvariant(name[0])}{name[1..]}({string.Join(", ", given)})" : null;
            if (call == null) return Say(i, m.ToDisplayString());
            return m.ContainingType.Name == "MathF" ? $"$f({call})" : call;
        }
        if (whose == "System.Threading.Tasks.Task" && name == "Run" && i.Arguments.Length == 1 && !(m.TypeArguments.Length == 0 && m.Parameters[0].Type.Name == "Func") && !m.TypeArguments.Any(t => t.Name == "Task")) return $"$ran({Value(i.Arguments[0].Value, null)})";
        if (whose == "System.Threading.Tasks.Task" && name == "Wait" && i.Arguments.Length == 0) return $"$result({Expression(i.Instance)})";
        if (whose == "System.Threading.Tasks.Parallel" && name == "For" && i.Arguments.Length == 3 && Kind(m.Parameters[0].Type) == SpecialType.System_Int32 && m.TypeArguments.Length == 0) return $"$turns({string.Join(", ", i.Arguments.Select(a => Value(a.Value, null)))})";
        if (whose == "System.Threading.Interlocked" && name == "Increment" && Kind(m.ReturnType) == SpecialType.System_Int32 && Twice(i.Arguments[0].Value)) return Assign(i.Arguments[0].Value, $"({Expression(i.Arguments[0].Value)} + 1 | 0)");
        if (whose == "string" && m.IsStatic && name == "CompareOrdinal" && i.Arguments.Length == 2) return $"$less({Expression(i.Arguments[0].Value)} ?? '', {Expression(i.Arguments[1].Value)} ?? '')";
        if (whose == "System.Array" || whose == "System.Linq.Enumerable") return OfMany(i, m, whose == "System.Array");
        if (whose == "string" && m.IsStatic && name == "IsNullOrEmpty") return $"!{Expression(i.Arguments[0].Value)}";
        if (whose == "System.Threading.Tasks.Parallel" && name == "For" && i.Arguments.Length == 3) return $"$turns({string.Join(", ", i.Arguments.Select(a => Expression(a.Value)))})";
        if (whose == "char" && name == "IsLetter" && i.Arguments.Length == 1) return $"$letter({Expression(i.Arguments[0].Value)})";
        if (whose == "System.Environment" && name == "GetCommandLineArgs") return "['boat']";
        if (whose == "System.Convert" && name == "ToInt32" && i.Arguments.Length == 2) return $"$based({Expression(i.Arguments[0].Value)}, {Expression(i.Arguments[1].Value)})";
        if (whose is "float" or "double" && name is "IsNaN") return $"Number.isNaN({Expression(i.Arguments[0].Value)})";
        if (whose is "float" or "double" && name is "IsInfinity") return $"(Math.abs({Expression(i.Arguments[0].Value)}) === Infinity)";
        if (i.Instance == null) return Say(i, m.ToDisplayString());
        string at = Expression(i.Instance);
        if (whose == "Dictionary" && name == "TryGetValue")
        {
            var after = new List<string>();
            string key = Expression(i.Arguments[0].Value), box = Argument(i.Arguments[1], after);
            return After($"{at}.read({key}, {box}, {Default(((INamedTypeSymbol)i.Instance.Type).TypeArguments[1], i.Syntax)})", after, m.ReturnType);
        }
        if (whose == "Dictionary" && name == "TryRemove" && i.Arguments.Length == 2 && i.Arguments[1].Value is IDiscardOperation or IDeclarationExpressionOperation { Expression: IDiscardOperation }) return $"{at}.delete({Expression(i.Arguments[0].Value)})";
        var by = i.Arguments.Select(a => Value(a.Value, null)).ToArray();
        string kinds = string.Join(" ", m.Parameters.Select(p => p.Type.SpecialType switch { SpecialType.System_Char => "char", SpecialType.System_String => "string", SpecialType.System_Int32 => "int", _ => "other" }));
        bool plain = i.Instance.Type is INamedTypeSymbol { TypeArguments.Length: > 0 } g && Plain(g.TypeArguments[0]);
        return (whose, name, kinds) switch
        {
            ("List", "Add", _) => $"{at}.push({by[0]})",
            ("List", "AddRange", _) when Whose(i.Arguments[0].Value is IConversionOperation c ? c.Operand.Type : i.Arguments[0].Value.Type) is "List" or "Array" => $"$addAll({at}, {by[0]}{(plain ? "" : ".map($copy)")})",
            ("List", "Find", _) => $"$find({at}, {by[0]}, () => {Default(((INamedTypeSymbol)i.Instance.Type).TypeArguments[0], i.Syntax)})",
            ("List", "Sort", "other") when m.Parameters[0].Type.Name == "Comparison" => $"$sorts({at}, {by[0]})",
            ("List", "RemoveRange", _) => $"$cut({at}, {by[0]}, {by[1]})",
            ("Dictionary", "GetOrAdd", "other other") => $"$orAdds({at}, {by[0]}, {by[1]})",
            ("List", "ConvertAll", _) => $"{at}.map((v) => {by[0]}(v))",
            ("List", "RemoveAll", _) => $"$removeAll({at}, {by[0]})",
            ("float" or "double", "CompareTo", "other") or ("int", "CompareTo", "int") => $"$less({at}, {by[0]})",
            ("string", "Trim", _) => $"$trim({at}, {(by.Length == 0 ? "null" : by[0])})",
            ("List", "Clear", _) => $"({at}.length = 0)",
            ("List", "RemoveAt", _) => $"$removeAt({at}, {by[0]})",
            ("List", "Remove", _) when plain => $"$remove({at}, {by[0]})",
            ("List", "RemoveAll", _) => $"$removeAll({at}, {by[0]})",
            ("List", "Insert", _) => $"{at}.splice({by[0]}, 0, {by[1]})",
            ("long" or "int", "ToString", "") => $"String({at})",
            ("List", "Exists", _) => $"{at}.some((v) => {by[0]}(v))",
            ("List", "ToArray", _) => $"{at}.slice(){(plain ? "" : ".map($copy)")}",
            ("List", "Contains", _) when plain => $"{at}.includes({by[0]})",
            ("List", "IndexOf", _) when plain => $"{at}.indexOf({by[0]})",
            ("Dictionary", "ContainsKey", _) or ("HashSet", "Contains", _) => $"{at}.has({by[0]})",
            ("Dictionary", "Add", _) => $"{at}.add({by[0]}, {by[1]})",
            ("Dictionary", "GetOrAdd", "other other") when m.Parameters[1].Type.Name == "Func" => $"$getOrAdd({at}, {by[0]}, {by[1]})",
            ("HashSet", "Add", _) => $"{at}.joins({by[0]})",
            ("Dictionary" or "HashSet", "Remove", "other" or "int" or "string") => $"{at}.delete({by[0]})",
            ("Dictionary" or "HashSet", "Clear", _) => $"{at}.clear()",
            ("string", "Split", "string other") when i.Arguments[0].Value.ConstantValue is { HasValue: true, Value: string { Length: > 0 } } && i.Arguments[1].Value.ConstantValue is { HasValue: true, Value: 0 } => $"{at}.split({by[0]})",
            ("string", "Split", "char other") when i.Arguments[1].Value.ConstantValue is { HasValue: true, Value: 0 } => $"{at}.split($char({by[0]}))",
            ("string", "Split", "char other") when i.Arguments[1].Value.ConstantValue is { HasValue: true, Value: 1 } => $"{at}.split($char({by[0]})).filter((v) => v)",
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

    ITypeSymbol Of(IOperation list)
    {
        while (list is IConversionOperation { IsImplicit: true } c) list = c.Operand;
        return list.Type is IArrayTypeSymbol { Rank: 1 } a ? a.ElementType : list.Type is INamedTypeSymbol { TypeArguments.Length: 1 } n ? n.TypeArguments[0] : null;
    }

    string OfMany(IInvocationOperation i, IMethodSymbol m, bool array)
    {
        if (m.Name == "Empty") return "[]";
        if (i.Arguments.Length == 0) return Say(i, m.ToDisplayString());
        var given = i.Arguments.Select(a => a.Value).ToArray();
        var of = Of(given[0]);
        if (of == null && m.Name != "Resize") return Say(i, m.ToDisplayString());
        string Said(int k) => Value(given[k], null);
        string None() => $"() => {Default(of, i.Syntax)}";
        bool shares = of != null && !Plain(of), exact = of != null && Plain(of) && Generics.All(of, t => Kind(t) is not (SpecialType.System_Single or SpecialType.System_Double or SpecialType.System_Decimal));
        if (array)
            switch (m.Name, given.Length)
            {
                case ("FindAll", 2): return $"{Said(0)}.filter((v) => {Said(1)}(v))";
                case ("ConvertAll", 2): return $"{Said(0)}.map((v) => {Said(1)}(v))";
                case ("IndexOf", 2) when exact: return $"{Said(0)}.indexOf({Said(1)})";
                case ("Clear", 1): return $"$clear({Said(0)}, {None()})";
                case ("Clear", 3): return $"$clear({Said(0)}, {None()}, {Said(1)}, {Said(2)})";
                case ("Fill", 2): return $"$clear({Said(0)}, () => {Said(1)})";
                case ("Copy", 3) when Same(of, Of(given[1])): return $"$copies({Said(0)}, 0, {Said(1)}, 0, {Said(2)}, {(shares ? "true" : "false")})";
                case ("Copy", 5) when Same(of, Of(given[2])): return $"$copies({string.Join(", ", given.Select((_, k) => Said(k)))}, {(shares ? "true" : "false")})";
                case ("Resize", 2):
                    of = ((IArrayTypeSymbol)given[0].Type).ElementType;
                    return Twice(given[0]) ? Assign(given[0], $"$sized({Expression(given[0])}, {Said(1)}, {None()}, {(Plain(of) ? "false" : "true")})") : "null";
                case ("Sort", 2) when Kind(of) is SpecialType.System_Single or SpecialType.System_Double or SpecialType.System_Int32 && m.Parameters[1].Type is IArrayTypeSymbol: return $"$sorts({Said(0)}, $less, {Said(1)})";
                case ("Sort", 4) when Kind(of) is SpecialType.System_Single or SpecialType.System_Double or SpecialType.System_Int32 && m.Parameters[1].Type is IArrayTypeSymbol: return $"$sorts({Said(0)}, $less, {Said(1)}, {Said(2)}, {Said(3)})";
            }
        else
            switch (m.Name, given.Length)
            {
                case ("Any", 2): return $"$list({Said(0)}).some((v) => {Said(1)}(v))";
                case ("Max", 2) when m.ReturnType.SpecialType is SpecialType.System_Double or SpecialType.System_Single or SpecialType.System_Int32: return $"$most($list({Said(0)}), {Said(1)})";
                case ("OrderBy" or "OrderByDescending" or "ThenBy" or "ThenByDescending", 2 or 3) when Orders(m.TypeArguments[1], given): return $"${(m.Name[0] == 'O' ? "order" : "then")}({Said(0)}, {Said(1)}, {(m.Name.EndsWith("Descending") ? -1 : 1)})";
                case ("Take", 2) when given[1].Type.SpecialType == SpecialType.System_Int32: return $"$list({Said(0)}).slice(0, Math.max(0, {Said(1)}))";
                case ("ToList" or "ToArray", 1): return $"$list({Said(0)}).slice(){(shares ? ".map($copy)" : "")}";
            }
        return Say(i, m.ToDisplayString());
    }

    static bool Orders(ITypeSymbol by, IOperation[] given) => by.SpecialType == SpecialType.System_String ? given.Length == 3 && Ordinal(given[2]) : given.Length == 2 && (by.SpecialType is SpecialType.System_Double or SpecialType.System_Single || Small(by.SpecialType));
}
