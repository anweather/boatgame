using System.Text.RegularExpressions;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;

// Many things at once: rows, sequences that are worked out only as they are walked (Linq, yield), tables, sets, queues and stacks, each walked in .NET's own order. A sequence is walked afresh each time it is asked, as in C#.
public sealed partial class Writer
{
    static readonly HashSet<string> rows = new() { "System.Collections.Generic.SortedSet<T>", "System.Collections.Generic.IEnumerable<T>", "System.Collections.Generic.IReadOnlyCollection<T>", "System.Collections.Generic.IList<T>", "System.Collections.Generic.ICollection<T>", "System.Linq.IOrderedEnumerable<TElement>", "System.Collections.Generic.Queue<T>", "System.Collections.Generic.Stack<T>" };

    static ITypeSymbol OfRow(ITypeSymbol t)
    {
        if (t is IArrayTypeSymbol a) return a.ElementType;
        if (t is not INamedTypeSymbol n) return null;
        static bool Row(INamedTypeSymbol i) => i.OriginalDefinition.SpecialType == SpecialType.System_Collections_Generic_IEnumerable_T;
        return Row(n) ? n.TypeArguments[0] : n.AllInterfaces.FirstOrDefault(Row)?.TypeArguments[0];
    }

    ITypeSymbol Of(IOperation list) => Plainly(list).Type is IArrayTypeSymbol { Rank: > 1 } ? null : OfRow(Plainly(list).Type);

    static ITypeSymbol Spans(ITypeSymbol t) => t is INamedTypeSymbol { OriginalDefinition: var d } n && d.ToDisplayString() is "System.Span<T>" ? ((INamedTypeSymbol)t).TypeArguments[0] : null;

    static bool ByItself(ITypeSymbol k) => k.IsReferenceType && Reached.Ours(k) && k.TypeKind == TypeKind.Class && !k.GetMembers("Equals").OfType<IMethodSymbol>().Any(m => m.IsOverride);

    static bool InPair(ITypeSymbol e) => e is INamedTypeSymbol { IsTupleType: true } t ? t.TupleElements.All(x => InPair(x.Type)) : Small(Kind(e)) || Long(Kind(e)) || Kind(e) is SpecialType.System_Boolean or SpecialType.System_UInt32 or SpecialType.System_String || ByItself(e);

    static bool Ranks(ITypeSymbol t) => t is INamedTypeSymbol { IsTupleType: true } pair ? pair.TupleElements.All(e => Ranks(e.Type)) : t.TypeKind != TypeKind.Enum && (Small(Kind(t)) || Long(Kind(t)) || Kind(t) is SpecialType.System_UInt32 or SpecialType.System_Single or SpecialType.System_Double);

    static string Alike(ITypeSymbol of, string a, string b)
    {
        if (Kind(of) is SpecialType.System_Single or SpecialType.System_Double || InPair(of) && of is not INamedTypeSymbol { IsTupleType: true }) return $"$alikeOne({a}, {b})";
        if (of is not INamedTypeSymbol { TypeKind: TypeKind.Struct, IsTupleType: false, IsGenericType: false } own || !Reached.Ours(own)) return null;
        bool sums = own.Name is "Vector2" or "Vector3";
        if (!sums && own.GetMembers("Equals").Any()) return null;
        var all = own.GetMembers().OfType<IFieldSymbol>().Where(f => !f.IsStatic && !f.IsConst).Select(f => f.AssociatedSymbol != null ? null : sums ? $"{a}.{f.Name} === {b}.{f.Name}" : Alike(f.Type, $"{a}.{f.Name}", $"{b}.{f.Name}")).ToArray();
        return all.Length == 0 || all.Contains(null) ? null : string.Join(" && ", all);
    }

    static string Keyer(ITypeSymbol of)
    {
        if (KeyFine(of)) return "";
        if (of is INamedTypeSymbol { IsValueType: true, IsTupleType: false, IsGenericType: false } own && Reached.Ours(own) && (own.Name is "Vector2Int" or "Vector3Int" || !own.GetMembers("Equals").Any()))
        {
            var parts = own.GetMembers().OfType<IFieldSymbol>().Where(f => !f.IsStatic).ToArray();
            return parts.Length > 0 && parts.All(f => f.AssociatedSymbol == null && InPair(f.Type)) ? $"(k) => $together([{string.Join(", ", parts.Select(f => "k." + f.Name))}])" : null;
        }
        if (of is not INamedTypeSymbol { IsTupleType: true } pair) return KeyParts(of, "k") is { } held ? $"(k) => $together([{held}])" : null;
        return pair.TupleElements.All(e => e.Type.SpecialType is SpecialType.System_Int32 or SpecialType.System_String) ? "JSON.stringify" : InPair(pair) ? "$together" : pair.TupleElements.Select((e, k) => KeyParts(e.Type, $"k[{k}]")).ToArray() is var each && !each.Contains(null) ? $"(k) => $together([{string.Join(", ", each)}])" : null;
    }

    static string KeyParts(ITypeSymbol of, string at)
    {
        if (InPair(of) || Kind(of) is SpecialType.System_Single or SpecialType.System_Double) return at;
        if (of is not INamedTypeSymbol { TypeKind: TypeKind.Struct, IsTupleType: false, IsGenericType: false } own || !Reached.Ours(own)) return null;
        var parts = own.GetMembers().OfType<IFieldSymbol>().Where(f => !f.IsStatic && !f.IsConst).ToArray();
        if (parts.Length == 0 || parts.Any(f => f.AssociatedSymbol != null) || !SameByEveryPart(own, parts)) return null;
        var each = parts.Select(f => KeyParts(f.Type, $"{at}?.{f.Name}")).ToArray();
        return each.Contains(null) ? null : string.Join(", ", each);
    }

    static bool SameByEveryPart(INamedTypeSymbol of, IFieldSymbol[] parts)
    {
        var own = of.GetMembers("Equals").OfType<IMethodSymbol>().ToArray();
        if (own.Length == 0) return true;
        if (own.FirstOrDefault(m => m.Parameters.Length == 1 && Same(m.Parameters[0].Type, of))?.DeclaringSyntaxReferences[0].GetSyntax() is not MethodDeclarationSyntax said) return false;
        string other = said.ParameterList.Parameters[0].Identifier.Text;
        if (said.Body is { } walks) return Regex.IsMatch(Regex.Replace(walks.ToString(), @"\s+", " "), $@"^\{{ for \(int (\w+) = 0; \1 < Count; \1\+\+\) if \(this\[\1\] != {other}\[\1\]\) return false; return true; \}}$");
        var asked = new HashSet<string>();
        bool Each(ExpressionSyntax e)
        {
            if (e is BinaryExpressionSyntax and && and.IsKind(SyntaxKind.LogicalAndExpression)) return Each(and.Left) && Each(and.Right);
            var found = Regex.Match(e.NormalizeWhitespace().ToString(), $@"^(?:(\w+) == {other}\.\1|(\w+)\.Equals\({other}\.\2\)|ReferenceEquals\((\w+), {other}\.\3\))$");
            if (found.Success) asked.Add(found.Groups.Cast<Group>().Skip(1).First(g => g.Success).Value);
            return found.Success;
        }
        return said.ExpressionBody is { } arrow && Each(arrow.Expression) && asked.SetEquals(parts.Select(f => f.Name));
    }

    string Shared(string row, ITypeSymbol of) => Plain(of) ? row : $"{row}.map($copy)";

    string One(string thing, ITypeSymbol of) => Plain(of) ? thing : $"$copy({thing})";

    string Table(IObjectCreationOperation c, string type)
    {
        var of = ((INamedTypeSymbol)c.Type).TypeArguments;
        bool set = type == "System.Collections.Generic.HashSet<T>";
        IOperation from = null;
        foreach (var a in c.Arguments)
            if (Ordinal(a.Value) || a.Parameter.Type.SpecialType == SpecialType.System_Int32 || a.IsImplicit && a.Value.ConstantValue is { HasValue: true, Value: null }) continue;
            else if (!set && Whose(Plainly(a.Value).Type) == "Dictionary" && Plainly(a.Value).Type is INamedTypeSymbol { TypeArguments: { Length: 2 } had } && Same(had[0], of[0]) && Same(had[1], of[1])) from = a.Value;
            else if (set && Of(a.Value) is { } one && Same(one, of[0])) from = a.Value;
            else return null;
        if (Keyer(of[0]) is not { } by) return null;
        return set ? from == null ? $"new $Set({by})" : $"$joined(new $Set({by}), {Expression(from)})" : from != null ? $"$tabled(new $Table({by}), {Expression(from)}, (e) => e.Key, (e) => {One("e.Value", of[1])})" : $"new $Table({by})";
    }

    string OfMany(IInvocationOperation i, IMethodSymbol m, bool array)
    {
        if (m.Name == "Empty") return "[]";
        var given = i.Arguments.OrderBy(a => a.Parameter.Ordinal).Select(a => a.Value).ToArray();
        string Said(int k) => Value(given[k], null);
        if (!array && m.Name == "Range") return $"$range({Said(0)}, {Said(1)})";
        if (!array && m.Name == "Repeat") return $"$repeat({Said(0)}, {Said(1)})";
        if (!array && m.Name == "Cast" && Valued(given[0]) is { } named && Same(named, m.TypeArguments[0])) return Expression(given[0]);
        if (!array && m.Name == "Cast" && Of(given[0]) is { IsValueType: true } bare && m.TypeArguments[0] is INamedTypeSymbol { OriginalDefinition.SpecialType: SpecialType.System_Nullable_T } may && Same(may.TypeArguments[0], bare)) return $"$select({Said(0)}, {(Plain(bare) ? "(v) => v" : "$copy")})";
        if (given.Length == 0) return Say(i, m.ToDisplayString());
        var of = Of(given[0]);
        if (of == null && m.Name != "Resize") return Say(i, m.ToDisplayString());
        string None() => $"() => {Default(of, i.Syntax)}";
        bool shares = of != null && !Plain(of), exact = of != null && Plain(of) && Generics.All(of, t => Kind(t) is not (SpecialType.System_Single or SpecialType.System_Double or SpecialType.System_Decimal));
        bool Asks(int k) => m.Parameters.Length > k && m.Parameters[k].Type.Name is "Func" or "Predicate" or "Comparison" or "Converter";
        if (array)
            switch (m.Name, given.Length)
            {
                case ("FindAll", 2): return $"{Said(0)}.filter((v) => {Said(1)}(v)){(shares && reached.RowChanged(of) ? ".map($copy)" : "")}";
                case ("ConvertAll", 2): return $"{Said(0)}.map((v) => {Said(1)}(v))";
                case ("Find", 2): return One($"$find({Said(0)}, {Said(1)}, {None()})", of);
                case ("Exists", 2): return $"{Said(0)}.some((v) => {Said(1)}(v))";
                case ("TrueForAll", 2): return $"{Said(0)}.every((v) => {Said(1)}(v))";
                case ("FindIndex", 2): return $"{Said(0)}.findIndex((v) => {Said(1)}(v))";
                case ("IndexOf", 2) when exact: return $"{Said(0)}.indexOf({Said(1)})";
                case ("Reverse", 1): return $"{Said(0)}.reverse()";
                case ("Clear", 1): return $"$clear({Said(0)}, {None()})";
                case ("Clear", 3): return $"$clear({Said(0)}, {None()}, {Said(1)}, {Said(2)})";
                case ("Fill", 2): return $"$clear({Said(0)}, () => {Said(1)})";
                case ("Copy", 3) when Same(of, Of(given[1])): return $"$copies({Said(0)}, 0, {Said(1)}, 0, {Said(2)}, {(shares ? "true" : "false")})";
                case ("Copy", 5) when Same(of, Of(given[2])): return $"$copies({string.Join(", ", given.Select((_, k) => Said(k)))}, {(shares ? "true" : "false")})";
                case ("Resize", 2):
                    of = ((IArrayTypeSymbol)given[0].Type).ElementType;
                    return Twice(given[0]) ? Assign(given[0], $"$sized({Expression(given[0])}, {Said(1)}, {None()}, {(Plain(of) ? "false" : "true")})") : "null";
                case ("Sort", 1) when Numbered(of): return $"$sorts({Said(0)}, $less)";
                case ("Sort", 2) when Asks(1): return $"$sorts({Said(0)}, {Said(1)})";
                case ("Sort", 2) when Numbered(of) && m.Parameters[1].Type is IArrayTypeSymbol: return $"$sorts({Said(0)}, $less, {Said(1)})";
                case ("Sort", 3) when Kind(of) is SpecialType.System_Single or SpecialType.System_Double or SpecialType.System_Int32 && Kind(m.Parameters[1].Type) == SpecialType.System_Int32: return $"$sorts({Said(0)}, $less, null, {Said(1)}, {Said(2)})";
                case ("Sort", 4) when Numbered(of) && m.Parameters[1].Type is IArrayTypeSymbol: return $"$sorts({Said(0)}, $less, {Said(1)}, {Said(2)}, {Said(3)})";
            }
        else
        {
            var gives = Kind(m.ReturnType);
            bool number = gives is SpecialType.System_Double or SpecialType.System_Single or SpecialType.System_Int32 && Generics.All(m.ReturnType, t => t.TypeKind != TypeKind.Enum), whole = given.Length == 1 || given.Length == 2 && Asks(1);
            string By() => given.Length == 1 ? "(v) => v" : Said(1);
            switch (m.Name, given.Length)
            {
                case ("Any", 1): return $"$any({Said(0)}, () => true)";
                case ("Any", 2): return $"$any({Said(0)}, {Said(1)})";
                case ("All", 2): return $"!$any({Said(0)}, (v) => !{Said(1)}(v))";
                case ("Count", 1): return $"$list({Said(0)}).length";
                case ("Count", 2): return $"$list({Said(0)}).filter((v) => {Said(1)}(v)).length";
                case ("Sum", _) when number && whole: return gives == SpecialType.System_Int32 ? $"$whole($sum({Said(0)}, {By()}))" : gives == SpecialType.System_Single ? $"$f($sum({Said(0)}, {By()}))" : $"$sum({Said(0)}, {By()})";
                case ("Max", _) when number && whole: return $"$most($list({Said(0)}), {By()})";
                case ("Min", _) when number && whole: return $"$most($list({Said(0)}), {By()}, -1)";
                case ("First", _) when whole: return One($"$first({Said(0)}, {(given.Length == 1 ? "() => true" : Said(1))})", of);
                case ("FirstOrDefault", _) when whole: return One($"$first({Said(0)}, {(given.Length == 1 ? "() => true" : Said(1))}, {None()})", of);
                case ("Last", _) when whole: return One($"$first($list({Said(0)}).slice().reverse(), {(given.Length == 1 ? "() => true" : Said(1))})", of);
                case ("LastOrDefault", _) when whole: return One($"$first($list({Said(0)}).slice().reverse(), {(given.Length == 1 ? "() => true" : Said(1))}, {None()})", of);
                case ("Average", _) when whole && gives is SpecialType.System_Double or SpecialType.System_Single: return gives == SpecialType.System_Single ? $"$f($mean({Said(0)}, {By()}))" : $"$mean({Said(0)}, {By()})";
                case ("Aggregate", 3): return $"$folds({Said(0)}, {Said(1)}, {Said(2)})";
                case ("Aggregate", 2): return $"$folds({Said(0)}, null, {Said(1)}, true)";
                case ("SkipWhile", 2) when m.Parameters[1].Type is INamedTypeSymbol { TypeArguments.Length: 2 }: return $"$after({Said(0)}, {Said(1)})";
                case ("TakeWhile", 2) when m.Parameters[1].Type is INamedTypeSymbol { TypeArguments.Length: 2 }: return $"$until({Said(0)}, {Said(1)})";
                case ("SkipLast", 2): return $"$butLast({Said(0)}, {Said(1)})";
                case ("Zip", 2): return $"$zipped({Said(0)}, {Said(1)}, (a, b) => [a, b])";
                case ("Zip", 3) when Asks(2): return $"$zipped({Said(0)}, {Said(1)}, {Said(2)})";
                case ("Contains", 2) when exact: return $"$list({Said(0)}).includes({Said(1)})";
                case ("SequenceEqual", 2) when exact: return $"$alike($list({Said(0)}), $list({Said(1)}))";
                case ("Select", 2): return $"$select({Said(0)}, {Said(1)})";
                case ("Where", 2): return $"$where({Said(0)}, {Said(1)})";
                case ("SelectMany", 2) when m.TypeArguments.Length == 2: return $"$through({Said(0)}, {Said(1)})";
                case ("Concat", 2): return $"$chained({Said(0)}, {Said(1)})";
                case ("Append", 2): return $"$chained({Said(0)}, [{Said(1)}])";
                case ("Prepend", 2): return $"$chained([{Said(1)}], {Said(0)})";
                case ("Reverse", 1): return $"$backward({Said(0)})";
                case ("Distinct", 1) when (Kind(of) is SpecialType.System_Single or SpecialType.System_Double ? "" : Keyer(of)) is { } by: return $"$distinct({Said(0)}, () => new $Set({by}))";
                case ("ToHashSet", 1) when Keyer(of) is { } by: return $"$joined(new $Set({by}), {Said(0)})";
                case ("ToDictionary", 2 or 3) when Asks(1) && (given.Length == 2 || Asks(2)) && Keyer(m.TypeArguments[1]) is { } by: return $"$tabled(new $Table({by}), {Said(0)}, {Said(1)}, {(given.Length == 3 ? Said(2) : shares ? "$copy" : "(v) => v")})";
                case ("OrderBy" or "OrderByDescending" or "ThenBy" or "ThenByDescending", 2 or 3) when Orders(m.TypeArguments[1], given): return $"${(m.Name[0] == 'O' ? "order" : "then")}({Said(0)}, {Said(1)}, {(m.Name.EndsWith("Descending") ? -1 : 1)})";
                case ("Take", 2) when given[1].Type.SpecialType == SpecialType.System_Int32: return $"$part({Said(0)}, 0, {Said(1)})";
                case ("Skip", 2): return $"$part({Said(0)}, {Said(1)})";
                case ("ToList" or "ToArray", 1): return Shared($"$list({Said(0)}).slice()", of);
            }
        }
        return Say(i, m.ToDisplayString());
    }

    static bool Numbered(ITypeSymbol of) => of.TypeKind != TypeKind.Enum && Kind(of) is SpecialType.System_Single or SpecialType.System_Double or SpecialType.System_Int32;

    static bool Orders(ITypeSymbol by, IOperation[] given) => by.SpecialType == SpecialType.System_String ? given.Length == 3 && Ordinal(given[2]) : given.Length == 2 && (by.SpecialType is SpecialType.System_Double or SpecialType.System_Single or SpecialType.System_Int64 || Small(Kind(by)));

    string Grid(IArrayCreationOperation a, ITypeSymbol of)
    {
        string sizes = string.Join(", ", a.DimensionSizes.Select(Expression));
        if (a.Initializer == null) return $"$grid([{sizes}], () => {Default(of, a.Syntax)})";
        IEnumerable<IOperation> Each(IArrayInitializerOperation all) => all.ElementValues.SelectMany(e => e is IArrayInitializerOperation inner ? Each(inner) : new[] { e });
        return $"new $Grid([{sizes}], [{string.Join(", ", Each(a.Initializer).Select(e => Laid(e, null, reached.RowChanged(of))))}])";
    }

    static bool InGrid(IArrayElementReferenceOperation e) => e.Indices.Length > 1 && e.Indices.All(x => x.Type.SpecialType == SpecialType.System_Int32);

    string Place(IArrayElementReferenceOperation e) => $"{Expression(e.ArrayReference)}, {string.Join(", ", e.Indices.Select(Expression))}";

    string Cut(IOperation at, IRangeOperation by, ITypeSymbol of)
    {
        string t = Temp();
        string End(IOperation o, string none) => o == null ? none : Plainly(o) is IUnaryOperation { OperatorKind: UnaryOperatorKind.Hat } back ? $"{t}.length - {Expression(back.Operand)}" : Expression(Plainly(o));
        string cut = $"$slice({t} = {Expression(at)}, {End(by.LeftOperand, "0")}, {End(by.RightOperand, $"{t}.length")})";
        return of == null ? cut : Shared(cut, of);
    }
}
