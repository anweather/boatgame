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
                if (f.Symbol.IsGenericMethod || f.Symbol.IsAsync || f.Symbol.Parameters.Any(p => p.RefKind == RefKind.Ref)) return Say(f, "a local function of an odd kind");
                return $"const {Local(f.Symbol.Name)} = {Arrow(f.Symbol, f.Body)};\n";
            case IReturnOperation r: return r.ReturnedValue == null ? "return;\n" : $"return {Returned(r.ReturnedValue)};\n";
            case IConditionalOperation c: return $"if ({Expression(c.Condition)}) {Block(c.WhenTrue)}{(c.WhenFalse == null ? "" : " else " + Block(c.WhenFalse))}";
            case IForLoopOperation l:
                Captured(l, l.Syntax, l.Locals);
                return $"{{ {Hoisted(l.Locals)}{string.Concat(l.Before.Select(Statement))}for (; {(l.Condition == null ? "" : Expression(l.Condition))}; {string.Join(", ", l.AtLoopBottom.Select(b => Bare(((IExpressionStatementOperation)b).Operation)))}) {Block(l.Body)}}}\n";
            case IWhileLoopOperation w:
                Captured(w, w.Syntax, w.Locals);
                string asks = (w.ConditionIsUntil ? "!" : "") + $"({Expression(w.Condition)})";
                return $"{{ {Hoisted(w.Locals)}{(w.ConditionIsTop ? $"while ({asks}) {Block(w.Body)}" : $"do {Block(w.Body)} while ({asks});")}}}\n";
            case IForEachLoopOperation e: return Each(e);
            case IBranchOperation { BranchKind: BranchKind.Break or BranchKind.Continue } b: return b.BranchKind == BranchKind.Break ? "break;\n" : "continue;\n";
            case IEmptyOperation: return "";
            case ISwitchOperation s: return Switch(s);
            case IThrowOperation t: return Expression(t) + ";\n";
            case IFieldInitializerOperation or IPropertyInitializerOperation: return "";
            default: return Say(o, $"a statement of the kind {o.Kind}");
        }
    }

    void Captured(IOperation loop, SyntaxNode at, IEnumerable<ILocalSymbol> locals)
    {
        if (!at.DescendantNodes().Any(n => n is AnonymousFunctionExpressionSyntax or LocalFunctionStatementSyntax)) return;
        var held = loop.SemanticModel.AnalyzeDataFlow((StatementSyntax)at).Captured;
        if (locals.Any(l => held.Contains(l, SymbolEqualityComparer.Default))) refused.Say(at, "a loop's own variable kept by a lambda");
    }

    string Returned(IOperation v)
    {
        bool own = v is ILocalReferenceOperation && !Whole(v).DescendantsAndSelf().Any(o => o is IAnonymousFunctionOperation or ILocalFunctionOperation);
        return own ? Expression(v) : Value(v, null);
    }

    static IOperation Whole(IOperation o)
    {
        while (o.Parent != null) o = o.Parent;
        return o;
    }

    string Declared(IVariableDeclaratorOperation v, IVariableDeclarationOperation d)
    {
        if (v.Symbol.IsConst) return "";
        if (v.Symbol.IsRef) return Say(v, "a ref local");
        var first = v.Initializer ?? d.Initializer;
        return $"let {Local(v.Symbol.Name)} = {(first == null ? Default(v.Symbol.Type, v.Syntax) : Value(first.Value, v.Symbol))};\n";
    }

    string Each(IForEachLoopOperation e)
    {
        var over = e.Collection;
        while (over is IConversionOperation { IsImplicit: true, OperatorMethod: null } c) over = c.Operand;
        string from = Expression(over), name, first = "";
        string type = over.Type is IArrayTypeSymbol { Rank: 1 } ? "[]" : over.Type.OriginalDefinition.ToDisplayString();
        ITypeSymbol of = over.Type is IArrayTypeSymbol a ? a.ElementType : over.Type is INamedTypeSymbol { TypeArguments.Length: 1 } n ? n.TypeArguments[0] : null;
        switch (type)
        {
            case "[]" or "System.Collections.Generic.List<T>" or "System.Collections.Generic.IReadOnlyList<T>": break;
            case "string": from = $"$chars({from})"; break;
            case "System.Collections.Generic.HashSet<T>": from += ".keys()"; break;
            case "System.Collections.Generic.Dictionary<TKey, TValue>" or "System.Collections.Generic.Dictionary<TKey, TValue>.ValueCollection" or "System.Collections.Generic.Dictionary<TKey, TValue>.KeyCollection": break;
            default: return Say(over, $"foreach over {type}");
        }
        string one = null;
        if (e.LoopControlVariable is IVariableDeclaratorOperation v)
        {
            name = Local(v.Symbol.Name);
            if (type == "[]" && !Plain(of) && reached.changed.Contains(reached.all.CreateArrayTypeSymbol(of))) first = $"{name} = $copy({name}); ";
        }
        else if ((e.LoopControlVariable is IDeclarationExpressionOperation d ? d.Expression : e.LoopControlVariable) is ITupleOperation t)
        {
            one = Temp();
            name = "$it";
            string many = type.EndsWith("TValue>") ? "KeyValuePair" : "";
            first = $"{one} = $it; {string.Join("; ", t.Elements.Select((x, k) => x is IDiscardOperation ? "" : Assign(x, many == "" ? $"{one}[{k}]" : $"{one}.{(k == 0 ? "Key" : "Value")}")))}; ";
        }
        else return Say(e, "a foreach of an odd kind");
        string inside = Block(e.Body);
        return $"for (let {name} of {from}) {{ {Hoisted(e.Locals)}{first}{inside}}}\n";
    }

    string Switch(ISwitchOperation s)
    {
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
}
