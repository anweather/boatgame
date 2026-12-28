using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;

// The statements: blocks, choices, loops, returns.
public sealed partial class Writer
{
    string Hoisted(IEnumerable<ILocalSymbol> locals)
    {
        var names = locals.Where(l => !l.IsConst && l.DeclaringSyntaxReferences.Length > 0 && l.DeclaringSyntaxReferences[0].GetSyntax() is SingleVariableDesignationSyntax).Select(l => Local(l.Name)).ToArray();
        return names.Length == 0 ? "" : $"let {string.Join(", ", names)}; ";
    }

    static bool Counts(IOperation held) => held.DescendantsAndSelf().OfType<IInvocationOperation>().Any(i => Reached.Uncounted(i.TargetMethod));

    static bool Mine(IOperation o)
    {
        for (o = o.Parent; o != null; o = o.Parent) if (o is IAnonymousFunctionOperation or ILocalFunctionOperation) return false;
        return true;
    }

    string Block(IOperation o) => o is IBlockOperation ? Statement(o) : o == null ? "{}" : $"{{ {Statement(o)}}}";

    string Statement(IOperation o)
    {
        switch (o)
        {
            case null: return "";
            case IBlockOperation b:
                return $"{{ {Hoisted(b.Locals)}{string.Concat(b.Operations.OfType<ILocalFunctionOperation>().Select(Statement))}{string.Concat(b.Operations.Where(s => s is not ILocalFunctionOperation).Select(Statement))}}}\n";
            case IExpressionStatementOperation e: return Bare(e.Operation) + ";\n";
            case IVariableDeclarationGroupOperation g: return string.Concat(g.Declarations.Select(Statement));
            case IVariableDeclarationOperation d: return string.Concat(d.Declarators.Select(v => Declared(v, d)));
            case ILocalFunctionOperation f:
                if (f.Symbol.IsGenericMethod || f.Symbol.IsAsync) return Say(f, "a local function of an odd kind");
                return $"const {Local(f.Symbol.Name)} = {(Yields(f.Body) ? Walked(f.Symbol, f.Body) : Arrow(f.Symbol, f.Body))};\n";
            case IReturnOperation { Kind: OperationKind.YieldReturn } y: return $"yield {Value(y.ReturnedValue, null)};\n";
            case IReturnOperation { Kind: OperationKind.YieldBreak }: return "return;\n";
            case IReturnOperation { ReturnedValue: { } gives } own when within != null && Mine(own): return Gives(gives);
            case IReturnOperation r: return r.ReturnedValue == null ? "return;\n" : r.ReturnedValue.Syntax.Parent is RefExpressionSyntax ? $"return {Expression(r.ReturnedValue)};\n" : $"return {Returned(r.ReturnedValue)};\n";
            case IConditionalOperation c: return $"if ({Expression(c.Condition)}) {Block(c.WhenTrue)}{(c.WhenFalse == null ? "" : " else " + Block(c.WhenFalse))}";
            case IForLoopOperation l:
                Captured(l, l.Syntax, l.Locals.Where(v => v.DeclaringSyntaxReferences[0].GetSyntax() is not VariableDeclaratorSyntax));
                return $"{{ {Hoisted(l.Locals)}{string.Concat(l.Before.Select(Statement))}for (; {(l.Condition == null ? "" : Expression(l.Condition))}; {string.Join(", ", l.AtLoopBottom.Select(b => Bare(((IExpressionStatementOperation)b).Operation)))}) {Block(l.Body)}}}\n";
            case IWhileLoopOperation w:
                Captured(w, w.Syntax, w.Locals);
                string asks = (w.ConditionIsUntil ? "!" : "") + $"({Expression(w.Condition)})";
                return $"{{ {Hoisted(w.Locals)}{(w.ConditionIsTop ? $"while ({asks}) {Block(w.Body)}" : $"do {Block(w.Body)} while ({asks});")}}}\n";
            case IForEachLoopOperation e: return Each(e);
            case IBranchOperation { BranchKind: BranchKind.Break or BranchKind.Continue } b: return b.BranchKind == BranchKind.Break ? "break;\n" : "continue;\n";
            case IEmptyOperation: return "";
            case IUsingOperation u when Counts(u.Resources): return Block(u.Body);
            case IUsingDeclarationOperation u when Counts(u.DeclarationGroup): return "";
            case ILockOperation l: return $"{Expression(l.LockedValue)};\n{Block(l.Body)}";
            case ITryOperation { Catches.Length: 0, Finally: { } last } t: return $"try {Block(t.Body)} finally {Block(last)}";
            case ISwitchOperation s: return Switch(s);
            case IThrowOperation t: return Expression(t) + ";\n";
            case IFieldInitializerOperation or IPropertyInitializerOperation: return "";
            default: return Say(o, $"a statement of the kind {o.Kind}");
        }
    }

    IEnumerable<string> Laid(IOperation to, string held) => to is IDiscardOperation ? System.Array.Empty<string>() : to is ITupleOperation inner ? inner.Elements.SelectMany((x, k) => Laid(x, $"{held}[{k}]")) : new[] { Assign(to, held) };

    static bool Yields(IOperation body) => body != null && Deep(body).Any(o => o is IReturnOperation { Kind: OperationKind.YieldReturn or OperationKind.YieldBreak });

    static IEnumerable<IOperation> Deep(IOperation o)
    {
        yield return o;
        foreach (var c in o.ChildOperations)
            if (c is not (IAnonymousFunctionOperation or ILocalFunctionOperation)) foreach (var d in Deep(c)) yield return d;
    }

    string Walked(IMethodSymbol m, IOperation body)
    {
        if (m.ReturnType.OriginalDefinition.SpecialType != SpecialType.System_Collections_Generic_IEnumerable_T || m.Parameters.Any(p => p.RefKind != RefKind.None)) return Say(body, "a yield that hands back a walker");
        temps.Push(new());
        string inside = Statement(body), named = Parameters(m.Parameters);
        return $"({named}) => $seq((function* ({named}) {{ {Copied(m.Parameters)}{Temps(temps.Pop())}{inside}}}).bind(this{(named == "" ? "" : ", " + named)}))";
    }

    void Captured(IOperation loop, SyntaxNode at, IEnumerable<ILocalSymbol> locals)
    {
        if (!at.DescendantNodes().Any(n => n is AnonymousFunctionExpressionSyntax or LocalFunctionStatementSyntax)) return;
        var held = loop.SemanticModel.AnalyzeDataFlow((StatementSyntax)at).Captured;
        if (locals.Any(l => held.Contains(l, SymbolEqualityComparer.Default))) refused.Say(at, "a loop's own variable kept by a lambda");
    }

    string Loan(IOperation from)
    {
        if (from is ILocalReferenceOperation { Local.IsRef: true } or IParameterReferenceOperation { Parameter.RefKind: RefKind.Ref } && !Lent(from.Type)) return Expression(from)[..^2];
        if (from is IInvocationOperation { TargetMethod.ReturnsByRefReadonly: true } || from is IPropertyReferenceOperation { Property.IsIndexer: true, Instance: { } seen } && IsSpan(seen.Type) && Lent(from.Type)) return Expression(from);
        if (from is IPropertyReferenceOperation { Property.IsIndexer: true, Arguments.Length: 1 } span && Spans(span.Instance.Type) is { } of && Plain(of)) return $"$lends({Expression(span.Instance)}, {Expression(span.Arguments[0].Value)})";
        if (from is not (IArrayElementReferenceOperation or ILocalReferenceOperation or IParameterReferenceOperation or IFieldReferenceOperation)) return Say(from, $"a ref to {from.Kind}");
        if (Lent(from.Type)) return Expression(from);
        if (from is IArrayElementReferenceOperation grid && InGrid(grid)) return $"$gridLends({Place(grid)})";
        if (from is IArrayElementReferenceOperation { Indices.Length: 1 } e) return $"$lends({Expression(e.ArrayReference)}, {Expression(e.Indices[0])})";
        if (from is IFieldReferenceOperation { Field.IsStatic: false } f) return $"$lends({Expression(f.Instance)}, '{Part(f.Field)[1..]}', true)";
        return $"{{ get v() {{ return {Expression(from)}; }}, set v($q) {{ {Assign(from, "$q")}; }} }}";
    }

    string Returned(IOperation v)
    {
        bool own = v is ILocalReferenceOperation && !Whole(v).DescendantsAndSelf().Any(o => o is IAnonymousFunctionOperation or ILocalFunctionOperation);
        return own && Flat(v.Type) == null ? Expression(v) : Value(v, null);
    }

    static IOperation Whole(IOperation o)
    {
        while (o.Parent != null) o = o.Parent;
        return o;
    }

    string Declared(IVariableDeclaratorOperation v, IVariableDeclarationOperation d)
    {
        if (v.Symbol.IsConst) return "";
        var first = v.Initializer ?? d.Initializer;
        if (spread.ContainsKey(v.Symbol)) return Declares(v.Symbol, first?.Value);
        if (v.Symbol.IsRef) return $"let {Local(v.Symbol.Name)} = {Loan(first.Value)};\n";
        return $"let {Local(v.Symbol.Name)} = {(first == null ? Default(v.Symbol.Type, v.Syntax) : Value(first.Value, v.Symbol))};\n";
    }

    string Each(IForEachLoopOperation e)
    {
        var over = e.Collection;
        while (over is IConversionOperation { IsImplicit: true, OperatorMethod: null } c) over = c.Operand;
        string from = Expression(over), name, first = "";
        string type = over.Type is IArrayTypeSymbol { Rank: 1 } ? "[]" : over.Type is IArrayTypeSymbol ? "[,]" : over.Type.OriginalDefinition.ToDisplayString();
        ITypeSymbol of = OfRow(over.Type);
        switch (type)
        {
            case "[]" or "System.Collections.Generic.List<T>" or "System.Collections.Generic.IReadOnlyList<T>": break;
            case "[,]": from += ".all"; break;
            case "System.Array" when Valued(over) != null: break;
            case var other when rows.Contains(other) && !(over is IPropertyReferenceOperation { Property.Name: "Keys" or "Values", Instance: { } table } && Whose(table.Type) == "Dictionary"): from = $"$each({from})"; break;
            case "string": from = $"$chars({from})"; break;
            case "System.Collections.Generic.HashSet<T>": from += ".keys()"; break;
            case "System.Collections.Generic.IReadOnlyDictionary<TKey, TValue>" or "System.Collections.Generic.SortedDictionary<TKey, TValue>" or "System.Collections.Generic.Dictionary<TKey, TValue>" or "System.Collections.Generic.Dictionary<TKey, TValue>.ValueCollection" or "System.Collections.Generic.Dictionary<TKey, TValue>.KeyCollection" or "System.Collections.Generic.SortedDictionary<TKey, TValue>.ValueCollection" or "System.Collections.Generic.SortedDictionary<TKey, TValue>.KeyCollection": break;
            case "System.Collections.Generic.IEnumerable<T>": break;
            default: return Say(over, $"foreach over {type}");
        }
        string one = null;
        if (e.LoopControlVariable is IVariableDeclaratorOperation v)
        {
            name = Local(v.Symbol.Name);
            if ((type is "[]" or "[,]" || rows.Contains(type)) && !Plain(of) && reached.RowChanged(of)) first = $"{name} = $copy({name}); ";
        }
        else if ((e.LoopControlVariable is IDeclarationExpressionOperation d ? d.Expression : e.LoopControlVariable) is ITupleOperation t)
        {
            one = Temp();
            name = "$it";
            string many = of is INamedTypeSymbol { Name: "KeyValuePair" } ? "KeyValuePair" : "";
            first = $"{one} = $it; {string.Join("; ", t.Elements.SelectMany((x, k) => Laid(x, many == "" ? $"{one}[{k}]" : $"{one}.{(k == 0 ? "Key" : "Value")}")))}; ";
        }
        else return Say(e, "a foreach of an odd kind");
        string inside = Block(e.Body);
        return $"for (let {name} of {from}) {{ {Hoisted(e.Locals)}{first}{inside}}}\n";
    }

    string Switch(ISwitchOperation s)
    {
        if (s.Cases.Any(c => c.Clauses.Any(k => k is IPatternCaseClauseOperation))) return Chosen(s);
        var all = new StringBuilder($"switch ({Expression(s.Value)}) {{ {Hoisted(s.Locals)}\n");
        foreach (var c in s.Cases)
        {
            foreach (var k in c.Clauses)
                all.Append(k switch
                {
                    ISingleValueCaseClauseOperation v => $"case {Expression(v.Value)}: ",
                    IDefaultCaseClauseOperation => "default: ",
                    _ => Say(k, "a switch by pattern"),
                });
            all.Append($"{{ {Hoisted(c.Locals)}{string.Concat(c.Body.Select(Statement))}}}\n");
        }
        return all.Append("}\n").ToString();
    }

    string Chosen(ISwitchOperation s)
    {
        string held = Temp(), names = string.Join(", ", s.Cases.SelectMany(c => c.Locals).Where(l => !l.IsConst).Select(l => Local(l.Name)).Distinct());
        var all = new StringBuilder($"{{ {(names == "" ? "" : $"let {names}; ")}{held} = {Expression(s.Value)}; switch (true) {{ {Hoisted(s.Locals)}\n");
        foreach (var c in s.Cases)
        {
            foreach (var k in c.Clauses)
                all.Append(k switch
                {
                    IPatternCaseClauseOperation p => $"case !!({Pattern(p.Pattern, held)}{(p.Guard == null ? "" : $" && {Expression(p.Guard)}")}): ",
                    ISingleValueCaseClauseOperation v => $"case {held} === {Expression(v.Value)}: ",
                    IDefaultCaseClauseOperation => "default: ",
                    _ => Say(k, "a switch of an odd kind"),
                });
            all.Append($"{{ {string.Concat(c.Body.Select(Statement))}}}\n");
        }
        return all.Append("} }\n").ToString();
    }
}
