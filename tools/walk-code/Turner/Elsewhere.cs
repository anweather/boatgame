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

    public static bool NeverSaid(IMethodSymbol m) => m.IsPartialDefinition && (m.PartialImplementationPart is not { } said || said.DeclaringSyntaxReferences[0].SyntaxTree.FilePath.Replace('\\', '/').Contains("/core/World/"));

    public static bool IsSpan(ITypeSymbol t) => t?.OriginalDefinition.ToDisplayString() == "System.ReadOnlySpan<T>";

    string Given(IOperation i, IReadOnlyList<IArgumentOperation> arguments, List<string> after)
    {
        var all = new List<string>();
        var given = arguments.OrderBy(a => a.Parameter.Ordinal).ToArray();
        if (!given.SequenceEqual(arguments) && !given.All(a => Simple(a.Value)) && given.Count(a => !Still(a.Value)) > 1)
        {
            if (given.Any(a => a.Parameter.RefKind != RefKind.None)) return Say(i, "arguments out of their order, with something worked out among them");
            var named = arguments.ToDictionary(a => a, _ => Temp());
            string first = string.Join(", ", arguments.Select(a => $"{named[a]} = {Argument(a, after)}"));
            return string.Join(", ", given.Select((a, k) => k == 0 ? $"({first}, {named[a]})" : named[a]));
        }
        foreach (var a in given)
        {
            all.Add(Argument(a, after));
        }
        return string.Join(", ", all);
    }

    static bool Still(IOperation o) => o.ConstantValue.HasValue || o is IDelegateCreationOperation { Target: IAnonymousFunctionOperation } || o is IDefaultValueOperation || o is IConversionOperation { OperatorMethod: null } v && Still(v.Operand) || o is IArrayCreationOperation y && y.DimensionSizes.All(Still) && (y.Initializer?.ElementValues.All(Still) ?? true);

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
        if (m.MethodKind == MethodKind.DelegateInvoke) return After($"{Expression(i.Instance)}({Given(i, i.Arguments, after)})", after, m.ReturnType);
        if (m.MethodKind == MethodKind.LocalFunction) return After($"{Local(m.Name)}({Given(i, i.Arguments, after)})", after, m.ReturnType);
        if (Reached.Queue(m)) return m.Name == "For" ? $"$turns({Given(i, i.Arguments, after)})" : m.Name == "Run" ? $"$ran({Given(i, i.Arguments, after)})" : Say(i, m.ToDisplayString());
        if (parts.TryGetValue(m.ToDisplayString().Split('(')[0], out var part)) return $"{part}({Expression(i.Instance)}, {string.Join(", ", i.Arguments.Select(a => a.Parameter.RefKind == RefKind.Ref ? Loan(a.Value) : Expression(a.Value)))})";
        if (NeverSaid(m)) return "null";
        if (heart.TryGetValue(m.ToDisplayString(), out var known)) return $"{known}({Given(i, i.Arguments, after)})";
        if (!Reached.Ours(m)) return Known(i, m);
        if (i.Instance?.Type is ITypeParameterSymbol && !Plain(i.Instance.Type)) return Say(i, "a value of a generic asked by what it promises");
        string given = Given(i, i.Arguments, after);
        if (m.IsStatic) return After($"{MethodName(m)}({given})", after, m.ReturnType);
        bool up = m.MethodKind == MethodKind.Constructor && !Same(m.ContainingType, i.Instance?.Type) || i.Instance?.Syntax is Microsoft.CodeAnalysis.CSharp.Syntax.BaseExpressionSyntax;
        return After($"{(up ? "super" : Receiver(i.Instance, m))}.{MethodName(m)}({given})", after, m.ReturnType);
    }

    string Created(IObjectCreationOperation c)
    {
        string type = c.Type.OriginalDefinition.ToDisplayString(), made0;
        var given = Reached.Ours(c.Type) ? System.Array.Empty<string>() : c.Arguments.Select(a => Ordinal(a.Value) ? "null" : Value(a.Value, null)).ToArray();
        if (Reached.Ours(c.Type))
        {
            var after = new List<string>();
            made0 = After($"new {TypeName((INamedTypeSymbol)c.Type)}(){((c.Constructor is { IsImplicitlyDeclared: false } said ? said : Reached.Begins((INamedTypeSymbol)c.Type)) is { } own ? $".{MethodName(own)}({Given(c, c.Arguments, after)})" : "")}", after, c.Type);
        }
        else if (type == "System.Collections.Generic.List<T>" && (given.Length == 0 || c.Arguments[0].Parameter.Type.SpecialType == SpecialType.System_Int32)) made0 = "[]";
        else if (type == "System.Collections.Generic.List<T>" && given.Length == 1 && Of(c.Arguments[0].Value) is { } each0) made0 = Shared(Whose(Plainly(c.Arguments[0].Value).Type) is "List" or "Array" ? $"{given[0]}.slice()" : $"$list({given[0]}).slice()", each0);
        else if (type is "System.Collections.Generic.Dictionary<TKey, TValue>" or "System.Collections.Concurrent.ConcurrentDictionary<TKey, TValue>" or "System.Collections.Generic.HashSet<T>" && Table(c, type) is { } table) made0 = table;
        else if (type is "System.Collections.Generic.Queue<T>" or "System.Collections.Generic.Stack<T>" && (given.Length == 0 || c.Arguments[0].Parameter.Type.SpecialType == SpecialType.System_Int32)) made0 = $"new ${c.Type.Name}()";
        else if (type == "System.Text.StringBuilder" && (given.Length == 0 || given.Length == 1 && c.Arguments[0].Parameter.Type.SpecialType is SpecialType.System_Int32 or SpecialType.System_String)) made0 = $"new $Builder({(given.Length == 1 && c.Arguments[0].Parameter.Type.SpecialType == SpecialType.System_String ? given[0] : "")})";
        else if (type == "System.Collections.Generic.SortedSet<T>" && (given.Length == 0 && Ranks(((INamedTypeSymbol)c.Type).TypeArguments[0]) || given.Length == 1 && Ordinal(c.Arguments[0].Value) && ((INamedTypeSymbol)c.Type).TypeArguments[0].SpecialType == SpecialType.System_String)) made0 = "new $Ranked()";
        else if (type == "System.Runtime.CompilerServices.ConditionalWeakTable<TKey, TValue>" && given.Length == 0) made0 = "new $Weak()";
        else if (type == "System.WeakReference<T>" && given.Length == 1) made0 = $"new WeakRef({given[0]})";
        else if (type is "System.Lazy<T>" or "System.Threading.ThreadLocal<T>" && c.Arguments.Length > 0 && c.Arguments[0].Parameter.Type.Name == "Func") made0 = $"new $Lazy({given[0]})";
        else if (type == "System.Collections.Generic.SortedDictionary<TKey, TValue>" && c.Arguments.Length == 2 && Ordinal(c.Arguments[1].Value) && Whose(Plainly(c.Arguments[0].Value).Type) == "Dictionary" && ((INamedTypeSymbol)c.Type).TypeArguments is { } two && two[0].SpecialType == SpecialType.System_String) made0 = $"$tabled(new $Sorted(), {Expression(c.Arguments[0].Value)}, (e) => e.Key, (e) => {One("e.Value", two[1])})";
        else if (type == "System.Collections.Generic.KeyValuePair<TKey, TValue>" && given.Length == 2) made0 = $"{{ Key: {given[0]}, Value: {given[1]} }}";
        else if (type == "System.Collections.Generic.SortedDictionary<TKey, TValue>" && c.Arguments.Length == 1 && c.Arguments[0].Value is var by && Ordinal(by) && ((INamedTypeSymbol)c.Type).TypeArguments[0].SpecialType == SpecialType.System_String) made0 = "new $Sorted()";
        else if (type == "System.Collections.Generic.SortedDictionary<TKey, TValue>" && given.Length == 0 && ((INamedTypeSymbol)c.Type).TypeArguments[0] is var key && (Small(Kind(key)) || Long(Kind(key)))) made0 = "new $Sorted()";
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

    static bool KeyFine(ITypeSymbol of) => Generics.All(of, k => Plain(k) && !NotHeld(k) && Kind(k) is not (SpecialType.System_Single or SpecialType.System_Double) && !(k.IsReferenceType && k.GetMembers("Equals").OfType<IMethodSymbol>().Any(m => m.IsOverride) && k.SpecialType != SpecialType.System_String));

    static string Whose(ITypeSymbol t) => t is IArrayTypeSymbol || Spans(t) != null ? "Array" : t.OriginalDefinition.ToDisplayString() switch
    {
        "System.Collections.Generic.List<T>" or "System.Collections.Generic.IList<T>" or "System.Collections.Generic.IReadOnlyList<T>" or "System.Collections.Generic.IReadOnlyCollection<T>" => "List",
        "System.Collections.Generic.Dictionary<TKey, TValue>" or "System.Collections.Concurrent.ConcurrentDictionary<TKey, TValue>" or "System.Collections.Generic.IReadOnlyDictionary<TKey, TValue>" or "System.Collections.Generic.SortedDictionary<TKey, TValue>" => "Dictionary",
        "System.Collections.Generic.HashSet<T>" => "HashSet",
        "System.Collections.Generic.SortedSet<T>" => "Ranked",
        "System.Collections.Generic.KeyValuePair<TKey, TValue>" => "Pair",
        "System.Collections.Generic.Queue<T>" => "Queue",
        "System.Collections.Generic.Stack<T>" => "Stack",
        "System.Text.StringBuilder" => "Builder",
        "System.Lazy<T>" or "System.Threading.ThreadLocal<T>" => "Lazy",
        "System.Runtime.CompilerServices.ConditionalWeakTable<TKey, TValue>" => "Weak",
        "System.WeakReference<T>" => "WeakRef",
        "System.Collections.Generic.Dictionary<TKey, TValue>.ValueCollection" or "System.Collections.Generic.Dictionary<TKey, TValue>.KeyCollection" or "System.Collections.Generic.SortedDictionary<TKey, TValue>.ValueCollection" or "System.Collections.Generic.SortedDictionary<TKey, TValue>.KeyCollection" => "Collection",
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
        if (Everywhere(p)) return "null";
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
            ("string", "this[]") => $"$code({at}, {by})",
            ("Dictionary", "this[]") => $"{at}.get({by})",
            ("Dictionary" or "HashSet" or "Ranked" or "Queue" or "Stack" or "Collection", "Count") => $"{at}.size",
            ("Ranked", "Min") => $"{at}.first(() => {Default(p.Type, p.Syntax)})",
            ("Ranked", "Max") => $"{at}.last(() => {Default(p.Type, p.Syntax)})",
            ("Lazy", "Value") => $"{at}.value",
            ("Lazy", "IsValueCreated") => $"{at}.done",
            ("Builder", "Length") => $"{at}.said.length",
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
        if (p.Instance != null && p.Property.Name == "Capacity" && Whose(p.Instance.Type) == "List") return Simple(p.Instance) ? value : $"({Expression(p.Instance)}, {value})";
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
            if (name == "Clamp" && Long(k)) return $"$clamp({string.Join(", ", given)})";
            if (name is "Max" or "Min" && Long(k)) return $"${(name == "Max" ? "larger" : "smaller")}({given[0]}, {given[1]})";
            if (k is not (SpecialType.System_Double or SpecialType.System_Single or SpecialType.System_Int32) && !(name is "Max" or "Min" && (Small(k) || k == SpecialType.System_UInt32))) return Say(i, m.ToDisplayString());
            if (name == "Clamp") return $"$clamp({string.Join(", ", given)})";
            if (name is "Max" or "Min" or "Clamp" && i.Arguments.Any(a => Long(Kind(a.Value.Type)))) return Say(i, m.ToDisplayString());
            string call = name == "Ceiling" ? $"Math.ceil({given[0]})" : name == "Round" && given.Length == 1 ? $"$round({given[0]})" : name == "Log" && given.Length == 1 ? $"Math.log({given[0]})" : sums.Contains(name) ? $"Math.{char.ToLowerInvariant(name[0])}{name[1..]}({string.Join(", ", given)})" : null;
            if (call == null) return Say(i, m.ToDisplayString());
            return m.ContainingType.Name == "MathF" ? $"$f({call})" : call;
        }
        if (whose == "System.Threading.Tasks.Task" && name == "Run" && i.Arguments.Length == 1 && !(m.TypeArguments.Length == 0 && m.Parameters[0].Type.Name == "Func") && !m.TypeArguments.Any(t => t.Name == "Task")) return $"$ran({Value(i.Arguments[0].Value, null)})";
        if (whose == "System.Threading.Tasks.Task" && name == "Wait" && i.Arguments.Length == 0) return $"$result({Expression(i.Instance)})";
        if (whose == "System.Threading.Tasks.Parallel" && name == "For" && i.Arguments.Length == 3 && m.Parameters[0].Type.SpecialType == SpecialType.System_Int32 && m.Parameters[2].Type is INamedTypeSymbol { Name: "Action", TypeArguments.Length: 1 }) return $"$turns({string.Join(", ", i.Arguments.OrderBy(a => a.Parameter.Ordinal).Select(a => Value(a.Value, null)))})";
        if (whose == "System.Enum") return OfEnum(i, m);
        if (whose == "System.FormattableString" && name == "Invariant" && Plainly(i.Arguments[0].Value) is IInterpolatedStringOperation words) return Interpolated(words, true);
        if (whose == "System.Array" && i.Instance is { Type: IArrayTypeSymbol row })
        {
            if (name == "Clone") return row.Rank > 1 ? $"{Expression(i.Instance)}.$twin({(Plain(row.ElementType) ? "" : "$copy")})" : Shared($"{Expression(i.Instance)}.slice()", row.ElementType);
            if (name == "CopyTo" && row.Rank == 1 && i.Arguments[1].Value.Type.SpecialType == SpecialType.System_Int32) { string t = Temp(); return $"$copies({t} = {Expression(i.Instance)}, 0, {Expression(i.Arguments[0].Value)}, {Expression(i.Arguments[1].Value)}, {t}.length, {(Plain(row.ElementType) ? "false" : "true")})"; }
            if (name == "GetLength") return row.Rank > 1 ? $"$at({Expression(i.Instance)}.sizes, {Expression(i.Arguments[0].Value)})" : $"{Expression(i.Instance)}.length";
            return Say(i, m.ToDisplayString());
        }
        if (whose == "System.Array" || whose == "System.Linq.Enumerable") return OfMany(i, m, whose == "System.Array");
        if (whose == "string" && m.IsStatic && name == "IsNullOrEmpty") return $"!{Expression(i.Arguments[0].Value)}";
        if (whose == "char" && name == "IsLetter" && i.Arguments.Length == 1) return $"$letter({Expression(i.Arguments[0].Value)})";
        if (whose == "char" && i.Arguments.Length == 1 && name is "IsDigit" or "ToUpperInvariant" or "ToLowerInvariant") return name == "IsDigit" ? $"$digit({Expression(i.Arguments[0].Value)})" : $"${(name == "ToUpperInvariant" ? "upperOne" : "lowerOne")}({Expression(i.Arguments[0].Value)})";
        if (whose == "string" && name == "Join" && i.Arguments.Length == 2 && m.Parameters[0].Type.SpecialType == SpecialType.System_String && Of(i.Arguments[1].Value)?.SpecialType == SpecialType.System_String) return $"$list({Expression(i.Arguments[1].Value)}).map((s) => s ?? '').join({Expression(i.Arguments[0].Value)} ?? '')";
        if (name == "ToString" && i.Instance?.Type is { IsValueType: true } && i.Arguments.Length > 0 && Everywhere(i.Arguments[^1].Value) && (i.Arguments.Length == 1 || i.Arguments.Length == 2 && i.Arguments[0].Value.ConstantValue is { HasValue: true, Value: string }))
            return Written(i.Instance, i.Arguments.Length == 1 ? null : (string)i.Arguments[0].Value.ConstantValue.Value, i);
        if (whose == "System.BitConverter" && name is "SingleToInt32Bits" or "Int32BitsToSingle") return $"{(name[0] == 'S' ? "$bitsOf" : "$ofBits")}({Expression(i.Arguments[0].Value)})";
        if (whose == "System.Environment" && name == "GetCommandLineArgs") return "['boat']";
        if (whose == "object" && name == "MemberwiseClone") return $"{Expression(i.Instance)}.$twin()";
        if (whose == "System.Threading.Volatile" && name is "Read" or "Write") return name == "Read" ? Value(i.Arguments[0].Value, null) : Twice(i.Arguments[0].Value) ? Assign(i.Arguments[0].Value, Value(i.Arguments[1].Value, null)) : "null";
        if (whose == "char" && i.Arguments.Length == 1 && name == "IsWhiteSpace") return $"$blank({Expression(i.Arguments[0].Value)})";
        if (whose == "string" && name == "IsNullOrWhiteSpace") return $"!$trim({Expression(i.Arguments[0].Value)} ?? '', null)";
        if (whose is "float" or "double" && name is "IsPositiveInfinity" or "IsNegativeInfinity") return $"({Expression(i.Arguments[0].Value)} === {(name[2] == 'P' ? "" : "-")}Infinity)";
        if (whose == "string" && name == "CompareOrdinal" && m.Parameters.Length == 2) return $"$ordinal({Value(i.Arguments[0].Value, null)}, {Value(i.Arguments[1].Value, null)})";
        if (whose == "System.Collections.Generic.CollectionExtensions" && name is "TryAdd" or "GetValueOrDefault" && Whose(Plainly(i.Arguments[0].Value).Type) == "Dictionary")
        {
            string table = Expression(i.Arguments[0].Value), key = Value(i.Arguments[1].Value, null), last = i.Arguments.Length > 2 ? Value(i.Arguments[2].Value, null) : Default(m.ReturnType, i.Syntax);
            return $"{(name == "TryAdd" ? "$tryAdd" : "$orElse")}({table}, {key}, {last})";
        }
        if (whose == "System.Threading.Interlocked" && name is "Increment" or "Decrement" && Kind(m.ReturnType) == SpecialType.System_Int32) return Twice(i.Arguments[0].Value) ? Assign(i.Arguments[0].Value, $"({Expression(i.Arguments[0].Value)} {(name == "Increment" ? "+" : "-")} 1 | 0)") : "null";
        if (whose == "System.Threading.Interlocked" && name is "Exchange" or "CompareExchange" && Plain(m.ReturnType) && !Long(Kind(m.ReturnType)))
        {
            if (!Twice(i.Arguments[0].Value)) return "null";
            string was = Temp(), now = Temp();
            string put = Assign(i.Arguments[0].Value, now);
            return name == "Exchange" ? $"({now} = {Expression(i.Arguments[1].Value)}, {was} = {Expression(i.Arguments[0].Value)}, {put}, {was})" : $"({now} = {Expression(i.Arguments[1].Value)}, {was} = {Expression(i.Arguments[0].Value)}, {was} === {Expression(i.Arguments[2].Value)} && ({put}), {was})";
        }
        if (whose is "float" or "double" or "int" && name is "Parse" or "TryParse") return Read(i, m, whose);
        if (whose == "System.Convert" && name == "ToInt32" && i.Arguments.Length == 2) return $"$based({Expression(i.Arguments[0].Value)}, {Expression(i.Arguments[1].Value)})";
        if (whose is "float" or "double" && name is "IsNaN") return $"Number.isNaN({Expression(i.Arguments[0].Value)})";
        if (whose is "float" or "double" && name is "IsInfinity") return $"(Math.abs({Expression(i.Arguments[0].Value)}) === Infinity)";
        if (i.Instance == null) return Say(i, m.ToDisplayString());
        string at = Expression(i.Instance);
        if (whose is "Dictionary" or "Weak" && name == "TryGetValue")
        {
            var after = new List<string>();
            string key = Expression(i.Arguments[0].Value), box = Argument(i.Arguments[1], after);
            return After($"{at}.read({key}, {box}, {Default(((INamedTypeSymbol)i.Instance.Type).TypeArguments[1], i.Syntax)})", after, m.ReturnType);
        }
        if (whose == "WeakRef" && name == "TryGetTarget")
        {
            var after = new List<string>();
            string box = Argument(i.Arguments[0], after);
            return After($"$target({at}, {box})", after, m.ReturnType);
        }
        if (whose is "Queue" or "Stack" && name is "TryDequeue" or "TryPop" or "TryPeek")
        {
            var after = new List<string>();
            string box = Argument(i.Arguments[0], after);
            return After($"{at}.{(name == "TryPeek" ? "sees" : "gives")}({box}, {Default(((INamedTypeSymbol)i.Instance.Type).TypeArguments[0], i.Syntax)})", after, m.ReturnType);
        }
        var by = i.Arguments.Select(a => Value(a.Value, null)).ToArray();
        string kinds = string.Join(" ", m.Parameters.Select(p => p.Type.SpecialType switch { SpecialType.System_Char => "char", SpecialType.System_String => "string", SpecialType.System_Int32 => "int", _ => "other" }));
        bool plain = i.Instance.Type is INamedTypeSymbol { TypeArguments.Length: > 0 } g && Plain(g.TypeArguments[0]);
        return (whose, name, kinds) switch
        {
            ("List", "Add", _) => $"{at}.push({by[0]})",
            ("List", "AddRange", _) when Whose(i.Arguments[0].Value is IConversionOperation c ? c.Operand.Type : i.Arguments[0].Value.Type) is "List" or "Array" => $"$addAll({at}, {by[0]}{(plain ? "" : ".map($copy)")})",
            ("List", "AddRange", _) => $"$addAll({at}, $list({by[0]}){(plain ? "" : ".map($copy)")})",
            ("List", "Sort", "") when i.Instance.Type is INamedTypeSymbol sorted && Numbered(sorted.TypeArguments[0]) => $"$sorts({at}, $less)",
            ("List", "Remove", _) when plain && Generics.All(((INamedTypeSymbol)i.Instance.Type).TypeArguments[0], KeyFine) => $"$removes({at}, {by[0]})",
            ("List", "IndexOf", _) when plain && by.Length == 1 && Generics.All(((INamedTypeSymbol)i.Instance.Type).TypeArguments[0], KeyFine) => $"{at}.indexOf({by[0]})",
            ("List", "IndexOf", _) when !plain && by.Length == 1 && Alike(((INamedTypeSymbol)i.Instance.Type).TypeArguments[0], "v", "$w") is { } alike => $"(($w) => {at}.findIndex((v) => {alike}))({by[0]})",
            ("Collection", "CopyTo", _) when Of(i.Instance) is { } side => $"$copies($list({at}), 0, {by[0]}, {by[1]}, {at}.size, {(Plain(side) ? "false" : "true")})",
            ("List", "GetRange", _) => $"$ranged({at}, {by[0]}, {by[1]}){(plain ? "" : ".map($copy)")}",
            ("string", "TrimEnd" or "TrimStart", "char" or "other" or "") => $"$trim({at}, {(by.Length == 0 ? "null" : kinds == "char" ? $"[{by[0]}]" : by[0])}, {(name == "TrimEnd" ? "false, true" : "true, false")})",
            ("string", "IndexOf", "char int") => $"$indexFrom({at}, $char({by[0]}), {by[1]})",
            ("Builder", "Append", "string int int") => $"{at}.adds($sub({by[0]}, {by[1]}, {by[2]}))",
            ("List", "Reverse", "") => $"{at}.reverse()",
            ("List", "FindAll", _) => $"{at}.filter((v) => {by[0]}(v))",
            ("List", "ConvertAll", _) => $"{at}.map((v) => {by[0]}(v))",
            ("List", "FindIndex", "other") => $"{at}.findIndex((v) => {by[0]}(v))",
            ("List", "TrueForAll", _) => $"{at}.every((v) => {by[0]}(v))",
            ("List", "ForEach", _) => $"{at}.forEach((v) => {by[0]}(v))",
            ("Queue", "Enqueue", _) or ("Stack", "Push", _) => $"{at}.push({by[0]})",
            ("Queue", "Dequeue", "") or ("Stack", "Pop", "") => $"{at}.take()",
            ("Queue" or "Stack", "Peek", "") => $"{at}.next()",
            ("Queue" or "Stack", "Clear", "") => $"{at}.clear()",
            ("Builder", "Append", "string") => $"{at}.adds({by[0]})",
            ("Builder", "Append", "char") => $"{at}.adds($char({by[0]}))",
            ("Builder", "Append", "int") => $"{at}.adds(String({by[0]}))",
            ("Builder", "Clear", "") => $"{at}.clears()",
            ("Builder", "ToString", "") => $"{at}.said",
            ("int" or "float" or "double" or "long", "Equals", "int" or "other") when Same(m.Parameters[0].Type, i.Instance.Type) => $"$alikeOne({at}, {by[0]})",
            ("int" or "long", "CompareTo", "int" or "other") when Same(m.Parameters[0].Type, i.Instance.Type) => $"$less({at}, {by[0]})",
            ("string", "Contains", "string") => $"{at}.includes({by[0]})",
            ("string", "Replace", "string string") => $"{at}.replaceAll({by[0]}, () => {by[1]} ?? '')",
            ("string", "Replace", "char char") => $"{at}.replaceAll($char({by[0]}), $char({by[1]}))",
            ("string", "ToUpperInvariant", _) => $"$text($chars({at}).map($upperOne))",
            ("string", "EndsWith" or "StartsWith", "string other") when i.Arguments[1].Value.ConstantValue is { HasValue: true, Value: 4 } => $"{at}.{(name[0] == 'E' ? "endsWith" : "startsWith")}({by[0]})",
            ("string", "IndexOf" or "LastIndexOf", "string other") when i.Arguments[1].Value.ConstantValue is { HasValue: true, Value: 4 } && name[0] == 'I' => $"{at}.indexOf({by[0]})",
            ("List", "Find", _) => $"$find({at}, {by[0]}, () => {Default(((INamedTypeSymbol)i.Instance.Type).TypeArguments[0], i.Syntax)})",
            ("List", "Sort", "other") when m.Parameters[0].Type.Name == "Comparison" => $"$sorts({at}, {by[0]})",
            ("List", "RemoveRange", _) => $"$cut({at}, {by[0]}, {by[1]})",
            ("float" or "double", "CompareTo", "other") => $"$less({at}, {by[0]})",
            ("string", "Trim", _) => $"$trim({at}, {(by.Length == 0 ? "null" : by[0])})",
            ("List", "Clear", _) => $"({at}.length = 0)",
            ("List", "RemoveAt", _) => $"$removeAt({at}, {by[0]})",
            ("List", "RemoveAll", _) => $"$removeAll({at}, {by[0]})",
            ("List", "Insert", _) => $"{at}.splice({by[0]}, 0, {by[1]})",
            ("long" or "int", "ToString", "") => $"String({at})",
            ("List", "Exists", _) => $"{at}.some((v) => {by[0]}(v))",
            ("List", "ToArray", _) => $"{at}.slice(){(plain ? "" : ".map($copy)")}",
            ("List", "Contains", _) when plain => $"{at}.includes({by[0]})",
            ("List", "IndexOf", _) when plain => $"{at}.indexOf({by[0]})",
            ("Dictionary", "ContainsKey", _) or ("HashSet" or "Ranked", "Contains", _) => $"{at}.has({by[0]})",
            ("Dictionary", "Add", _) => $"{at}.add({by[0]}, {by[1]})",
            ("Dictionary", "TryRemove", _) when i.Arguments.Length == 2 && i.Arguments[1].Value is IDiscardOperation or IDeclarationExpressionOperation { Expression: IDiscardOperation } => $"{at}.delete({by[0]})",
            ("Dictionary", "GetOrAdd", _) when m.OriginalDefinition.Parameters[1].Type is ITypeParameterSymbol => $"$orAdds({at}, {by[0]}, {by[1]})",
            ("Dictionary", "GetOrAdd", "other other") when m.Parameters[1].Type.Name == "Func" => $"$getOrAdd({at}, {by[0]}, {by[1]})",
            ("List" or "Dictionary" or "HashSet", "TrimExcess", "") => "null",
            ("Dictionary", "TryAdd", _) => $"$tryAdd({at}, {by[0]}, {by[1]})",
            ("Weak", "GetValue", _) => $"{at}.makes({by[0]}, {by[1]})",
            ("Weak", "Add", _) => $"{at}.add({by[0]}, {by[1]})",
            ("Weak", "Remove", _) => $"{at}.delete({by[0]})",
            ("Ranked", "RemoveWhere", _) => $"$dropped({at}, {by[0]})",
            ("Ranked", "Remove", _) => $"{at}.delete({by[0]})",
            ("HashSet" or "Ranked", "Add", _) => $"{at}.joins({by[0]})",
            ("Dictionary" or "HashSet", "Remove", "other" or "int" or "string") => $"{at}.delete({by[0]})",
            ("Dictionary" or "HashSet" or "Ranked", "Clear", _) => $"{at}.clear()",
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

    string Read(IInvocationOperation i, IMethodSymbol m, string whose)
    {
        var given = i.Arguments.OrderBy(a => a.Parameter.Ordinal).ToArray();
        bool tries = m.Name == "TryParse";
        var land = given.FirstOrDefault(a => a.Parameter.Type.Name == "IFormatProvider");
        var style = given.FirstOrDefault(a => a.Parameter.Type.Name == "NumberStyles");
        int asks = style == null ? whose == "int" ? 7 : 231 : style.Value.ConstantValue is { HasValue: true, Value: int s } ? s : -1;
        if (given[0].Parameter.Type.SpecialType != SpecialType.System_String || (land == null ? whose != "int" : !Everywhere(land.Value)) || asks is not (7 or 167 or 231) || whose == "int" != (asks == 7)) return Say(i, m.ToDisplayString());
        string read = $"$reads({Expression(given[0].Value)}, '{whose}', {(asks == 231 ? "true" : "false")})";
        if (!tries) return $"({read} ?? $throw('FormatException'))";
        var after = new List<string>();
        string box = Argument(given[^1], after), t = Temp();
        return After($"({box}, {t} = {read}, {box[1..box.IndexOf(' ')]}.v = {t} ?? 0, {t} != null)", after, m.ReturnType);
    }
}
