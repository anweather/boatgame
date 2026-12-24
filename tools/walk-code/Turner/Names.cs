using System.Text.RegularExpressions;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;

// What a thing is called and what kind of thing it is: an enum's names said and read, a number written to a format in words that are the same in every land (InvariantCulture; a number written the reader's own way is refused), and the question whether something is of one of the game's own types.
public sealed partial class Writer
{
    readonly SortedDictionary<string, string> named = new(StringComparer.Ordinal);

    string Names(ITypeSymbol t, IOperation at)
    {
        var all = t.GetMembers().OfType<IFieldSymbol>().Where(f => f.IsConst).Select(f => (f.Name, value: Convert.ToInt64(f.ConstantValue))).ToArray();
        if (!Small(Kind(t)) || t.GetAttributes().Any(a => a.AttributeClass?.Name == "FlagsAttribute") || all.Select(a => a.value).Distinct().Count() < all.Length) return Say(at, $"the names of {t.Name}, some of them for one number or several at once");
        string own = $"$names_{TypeName((INamedTypeSymbol)t)}";
        named[own] = $"const {own} = [{string.Join(", ", all.OrderBy(a => (ulong)a.value).Select(a => $"['{a.Name}', {a.value}]"))}];\n";
        return own;
    }

    static ITypeSymbol Valued(IOperation o) => Plainly(o) is IInvocationOperation { TargetMethod: { Name: "GetValues", ContainingType.SpecialType: SpecialType.System_Enum }, Arguments: { Length: 1 } a } && a[0].Value is ITypeOfOperation t ? t.TypeOperand : null;

    static ITypeSymbol Boxed(IOperation o) => Plainly(o) switch
    {
        IInvocationOperation { TargetMethod: { Name: "Parse", ContainingType.SpecialType: SpecialType.System_Enum }, Arguments: { Length: 2 } a } when a[0].Value is ITypeOfOperation t => t.TypeOperand,
        IInvocationOperation { TargetMethod: { Name: "MemberwiseClone", ContainingType.SpecialType: SpecialType.System_Object } } i => i.Instance.Type,
        IInvocationOperation { TargetMethod: { Name: "Clone", ContainingType.SpecialType: SpecialType.System_Array }, Instance: { } row } => row.Type,
        var other => Valued(other) is { } of ? new Row(of).type : null,
    };

    readonly struct Row
    {
        public readonly ITypeSymbol type;
        public Row(ITypeSymbol of) => type = Now.all.CreateArrayTypeSymbol(of);
        [ThreadStatic] public static Reached Now;
    }

    string OfEnum(IInvocationOperation i, IMethodSymbol m)
    {
        var given = i.Arguments.OrderBy(a => a.Parameter.Ordinal).Select(a => a.Value).ToArray();
        if (m.Name == "ToString" && given.Length == 0 && Plainly(i.Instance) is var own && Unboxed(own).Type is { TypeKind: TypeKind.Enum } kind) return $"$called({Names(kind, i)}, {Expression(Unboxed(own))})";
        if (m.Name == "Parse" && given.Length == 2 && given[0] is ITypeOfOperation t) return $"$calls({Names(t.TypeOperand, i)}, {Expression(given[1])})";
        if (m.Name == "Parse" && given.Length == 1 && m.TypeArguments.Length == 1) return $"$calls({Names(m.TypeArguments[0], i)}, {Expression(given[0])})";
        if (Valued(i) is { } of) return $"{Names(of, i)}.map((n) => n[1])";
        if (m.Name == "GetNames" && given.Length == 1 && given[0] is ITypeOfOperation named) return $"{Names(named.TypeOperand, i)}.map((n) => n[0])";
        return Say(i, m.ToDisplayString());
    }

    static IOperation Unboxed(IOperation o) => o is IConversionOperation c && c.Operand.Type is { TypeKind: TypeKind.Enum } ? c.Operand : o;

    static bool Everywhere(IOperation o) => Plainly(o) switch
    {
        IPropertyReferenceOperation { Property: { Name: "InvariantCulture", ContainingType.Name: "CultureInfo" } } => true,
        ILocalReferenceOperation l => Whole(o).DescendantsAndSelf().All(a => a is not ISimpleAssignmentOperation { Target: ILocalReferenceOperation t } || !Same(t.Local, l.Local)) && Whole(o).DescendantsAndSelf().OfType<IVariableDeclaratorOperation>().Any(d => Same(d.Symbol, l.Local) && d.Initializer?.Value is { } first && Everywhere(first)),
        _ => false,
    };

    string Written(IOperation number, string format, IOperation at)
    {
        var k = number.Type.TypeKind == TypeKind.Enum ? SpecialType.None : number.Type.SpecialType;
        string v = Expression(number);
        if (format is null or "" && (Small(k) && k != SpecialType.System_Char || Long(k) || k == SpecialType.System_UInt32)) return $"String({v})";
        if (format is null or "" && k == SpecialType.System_Single) return $"$said({v})";
        if (format == null) return Say(at, $"a {number.Type.ToDisplayString()} written as words");
        bool real = k is SpecialType.System_Single or SpecialType.System_Double;
        if (Regex.Match(format, "^(0+)(?:\\.(0*)(#*))?$") is { Success: true } own && (real || Small(k) && k != SpecialType.System_Char && own.Groups[2].Length + own.Groups[3].Length == 0))
            return $"$written({v}, {(k == SpecialType.System_Single ? 7 : 15)}, {own.Groups[1].Length}, {own.Groups[2].Length}, {own.Groups[2].Length + own.Groups[3].Length})";
        if (Regex.Match(format, "^F([0-9])$") is { Success: true } fixedTo && real) return $"$fixed({v}, {fixedTo.Groups[1].Value})";
        return Say(at, $"a number written to the format {format}");
    }

    string Question(string v, ITypeSymbol type, IOperation at)
    {
        if (type is not INamedTypeSymbol { IsGenericType: false } t || !Reached.Ours(t) || t.TypeKind is not (TypeKind.Class or TypeKind.Interface or TypeKind.Struct) || t.IsTupleType) return Say(at, "a question of what type something is");
        return t.TypeKind == TypeKind.Interface ? $"{v}?.$is_{TypeName(t)} === true" : $"{v} instanceof {TypeName(t)}";
    }

    static bool Surely(ITypeSymbol from, ITypeSymbol to)
    {
        if (from is INamedTypeSymbol { OriginalDefinition.SpecialType: SpecialType.System_Nullable_T } n) from = n.TypeArguments[0];
        return Same(from, to) || to is INamedTypeSymbol { IsTupleType: true } && Now(from, to);
        static bool Now(ITypeSymbol a, ITypeSymbol b) => a is INamedTypeSymbol { IsTupleType: true } x && b is INamedTypeSymbol { IsTupleType: true } y && x.TupleElements.Length == y.TupleElements.Length && x.TupleElements.Zip(y.TupleElements).All(p => Same(p.First.Type, p.Second.Type));
    }

    readonly Stack<string> matched = new();

    string Parts(IRecursivePatternOperation p, string v)
    {
        var all = new List<string>();
        if (!Surely(p.InputType, p.MatchedType)) all.Add(Question(v, p.MatchedType, p));
        else if (!p.InputType.IsValueType || p.InputType is INamedTypeSymbol { OriginalDefinition.SpecialType: SpecialType.System_Nullable_T }) all.Add($"{v} != null");
        if (p.DeconstructionSubpatterns.Length > 0 && p.MatchedType is not INamedTypeSymbol { IsTupleType: true }) return Say(p, "a pattern that takes a thing apart by its own method");
        for (int k = 0; k < p.DeconstructionSubpatterns.Length; k++) all.Add(Pattern(p.DeconstructionSubpatterns[k], $"{v}[{k}]"));
        foreach (var one in p.PropertySubpatterns)
        {
            matched.Push(v);
            string at = Temp(), of = Expression(one.Member);
            matched.Pop();
            all.Add($"(({at} = {of}), true)");
            all.Add(Pattern(one.Pattern, at));
        }
        if (p.DeclaredSymbol != null) all.Add($"(({Local(p.DeclaredSymbol.Name)} = {(p.DeclaredSymbol is ILocalSymbol l && !Plain(l.Type) && reached.changed.Contains(l) ? $"$copy({v})" : v)}), true)");
        return all.Count == 0 ? "true" : $"({string.Join(" && ", all.Where(a => a != "true").DefaultIfEmpty("true"))})";
    }
}
