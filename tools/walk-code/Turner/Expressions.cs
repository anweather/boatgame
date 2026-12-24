using System.Globalization;
using System.Text.Json;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;

// The expressions: sums at C#'s own widths, calls, patterns, tuples as arrays, and a value copied where C# copies it and it could be seen.
public sealed partial class Writer
{
    readonly Stack<string> made = new(), asked = new();

    static SpecialType Kind(ITypeSymbol t) => t == null ? SpecialType.None : t.TypeKind == TypeKind.Enum ? ((INamedTypeSymbol)t).EnumUnderlyingType.SpecialType : t.SpecialType;

    static bool Small(SpecialType k) => k is SpecialType.System_Byte or SpecialType.System_SByte or SpecialType.System_Int16 or SpecialType.System_UInt16 or SpecialType.System_Char or SpecialType.System_Int32;

    string Constant(object v, ITypeSymbol type, SyntaxNode at)
    {
        string Number(double d) => double.IsNaN(d) ? "NaN" : double.IsPositiveInfinity(d) ? "Infinity" : double.IsNegativeInfinity(d) ? "(-Infinity)" : d < 0 || d == 0 && double.IsNegative(d) ? $"(-{(-d).ToString("R", CultureInfo.InvariantCulture)})" : d.ToString("R", CultureInfo.InvariantCulture);
        switch (v)
        {
            case null: return type is { IsValueType: true } and not INamedTypeSymbol { OriginalDefinition.SpecialType: SpecialType.System_Nullable_T } ? Default(type, at) : "null";
            case float f: return Number(f);
            case double d: return Number(d);
            case bool b: return b ? "true" : "false";
            case string s: return JsonSerializer.Serialize(s);
            case char c: return ((int)c).ToString();
            case long or ulong: return v is < 0L ? $"({v}n)" : $"{v}n";
            case int or uint or byte or sbyte or short or ushort: return Number(Convert.ToDouble(v));
            default:
                refused.Say(at, $"a {v.GetType().Name} number");
                return "0";
        }
    }

    string Default(ITypeSymbol t, SyntaxNode at)
    {
        if (t is ITypeParameterSymbol)
        {
            var each = Generics.Now.Of(t).Select(g => Default(g, at)).Distinct().ToArray();
            if (each.Length == 1) return each[0];
            refused.Say(at, each.Length == 0 ? "a generic nothing here gives a type" : "an empty one of a generic given things that are empty in more ways than one");
            return "null";
        }
        if (!t.IsValueType || t is INamedTypeSymbol { OriginalDefinition.SpecialType: SpecialType.System_Nullable_T }) return "null";
        if (t is INamedTypeSymbol { IsTupleType: true } tuple) return $"[{string.Join(", ", tuple.TupleElements.Select(e => Default(e.Type, at)))}]";
        var k = Kind(t);
        if (k == SpecialType.System_Boolean) return "false";
        if (Long(k)) return "0n";
        if (k is SpecialType.System_Single or SpecialType.System_Double or SpecialType.System_UInt32 || Small(k)) return "0";
        if (Reached.Ours(t) && t is INamedTypeSymbol { IsGenericType: false } n) return $"new {TypeName(n)}()";
        if (Reached.Ours(t) && t is INamedTypeSymbol { IsGenericType: true } g2) return $"new {TypeName(g2)}()";
        refused.Say(at, $"a {t.ToDisplayString()}");
        return "null";
    }

    readonly Dictionary<IMethodSymbol, bool> hands = new(SymbolEqualityComparer.Default);

    bool HandsNew(IMethodSymbol m)
    {
        if (m == null) return false;
        if (hands.TryGetValue(m, out bool known)) return known;
        hands[m] = false;
        if (m.ReturnsByRefReadonly || !reached.bodies.TryGetValue(m, out var body) || body.DescendantsAndSelf().Any(o => o is IAnonymousFunctionOperation or ILocalFunctionOperation)) return false;
        var back = body.DescendantsAndSelf().OfType<IReturnOperation>().Where(r => r.ReturnedValue != null).ToArray();
        return hands[m] = back.Length > 0 && back.All(r => r.ReturnedValue is ILocalReferenceOperation { Local.IsRef: false } || Fresh(r.ReturnedValue));
    }

    bool Fresh(IOperation o) => o switch
    {
        IInvocationOperation i when !i.Type.IsTupleType => HandsNew(i.TargetMethod),
        IBinaryOperation b => HandsNew(b.OperatorMethod),
        IUnaryOperation u => HandsNew(u.OperatorMethod),
        IPropertyReferenceOperation p when Reached.Ours(p.Property) && !Reached.Auto(p.Property) && !p.Type.IsTupleType => HandsNew(p.Property.GetMethod),
        IConditionalOperation c => c.WhenFalse != null && Fresh(c.WhenTrue) && Fresh(c.WhenFalse),
        IObjectCreationOperation or IDefaultValueOperation or ITupleOperation => true,
        IConversionOperation { OperatorMethod: null } c => Fresh(c.Operand),
        _ => o.ConstantValue.HasValue,
    };

    string Value(IOperation v, ISymbol to)
    {
        string said = Expression(v);
        if (v.Type != null && Flat(v.Type) != null) return Apart(v) || Fresh(v) ? said : $"{said}.$copy()";
        if (v.Type == null || Plain(v.Type) || Fresh(v)) return said;
        bool kept = to != null && reached.changed.Contains(to is IFieldSymbol { CorrespondingTupleField: { } f } ? f : to);
        if (!kept && !reached.IsChanged(v)) return said;
        return v.Type.IsTupleType ? $"{said}.slice()" : v.Type is INamedTypeSymbol { IsGenericType: false } && Reached.Ours(v.Type) ? $"{said}.$copy()" : $"$copy({said})";
    }

    string Laid(IOperation v, ISymbol to, bool changes)
    {
        string said = Value(v, to);
        return !changes || v.Type == null || Plain(v.Type) || Fresh(v) || said.StartsWith("$copy(") ? said : $"$copy({said})";
    }

    string Bare(IOperation o) => o switch
    {
        IIncrementOrDecrementOperation i => Step(i, true),
        _ => Expression(o),
    };

    string Arrow(IMethodSymbol m, IOperation body)
    {
        temps.Push(new());
        string inside = Statement(body);
        return $"({Parameters(m.Parameters)}) => {{ {Copied(m.Parameters)}{Temps(temps.Pop())}{inside}}}";
    }

    string Expression(IOperation o)
    {
        if (o.ConstantValue.HasValue) return Constant(o.ConstantValue.Value, o.Type, o.Syntax);
        if (once.TryGetValue(o, out var had)) return had;
        if ((Reassigned(o) ?? TakenApart(o)) is { } apart) return apart;
        switch (o)
        {
            case ITupleBinaryOperation t: return Compared(t);
            case ILocalReferenceOperation l: return Local(l.Local.Name) + (l.Local.IsRef && !Lent(l.Type) ? ".v" : "");
            case IParameterReferenceOperation p: return Local(p.Parameter.Name) + (p.Parameter.RefKind == RefKind.Out || p.Parameter.RefKind == RefKind.Ref && !Lent(p.Type) ? ".v" : "");
            case IImplicitIndexerReferenceOperation { Argument: IUnaryOperation { OperatorKind: UnaryOperatorKind.Hat } back } x when Whose(x.Instance.Type) is "List" or "string": return $"$back({Expression(x.Instance)}, {Expression(back.Operand)}, {(Whose(x.Instance.Type) == "string" ? "$code" : "$at")})";
            case IArrayElementReferenceOperation { Indices.Length: 1 } e when e.Indices[0] is IUnaryOperation { OperatorKind: UnaryOperatorKind.Hat } back: return $"$back({Expression(e.ArrayReference)}, {Expression(back.Operand)}, $at)";
            case ICoalesceAssignmentOperation c: 
                {
                    var first = new List<string>();
                    return Twice(c.Target, first) ? Led(first, $"({Expression(c.Target)} ?? {Assign(c.Target, Value(c.Value, Target(c.Target)))})") : "null";
                }
            case IInstanceReferenceOperation i: return i.ReferenceKind == InstanceReferenceKind.PatternInput && matched.Count > 0 ? matched.Peek() : i.ReferenceKind == InstanceReferenceKind.ImplicitReceiver ? made.Peek() : i.ReferenceKind == InstanceReferenceKind.ContainingTypeInstance ? "this" : Say(o, "a pattern of an odd kind");
            case IFieldReferenceOperation f: return Field(f);
            case IPropertyReferenceOperation p: return Property(p);
            case IImplicitIndexerReferenceOperation { Argument: IRangeOperation part } x when x.Instance.Type.SpecialType == SpecialType.System_String: return Cut(x.Instance, part, null);
            case IArrayElementReferenceOperation { Indices.Length: 1 } e when Plainly(e.Indices[0]) is IRangeOperation part: return Cut(e.ArrayReference, part, ((IArrayTypeSymbol)e.ArrayReference.Type).ElementType);
            case IIsTypeOperation t: return $"({Question(Expression(t.ValueOperand), t.TypeOperand, o)}) === {(t.IsNegated ? "false" : "true")}";
            case IArrayElementReferenceOperation e when InGrid(e): return $"$gridAt({Place(e)})";
            case IArrayElementReferenceOperation e: return e.Indices.Length == 1 ? $"$at({Expression(e.ArrayReference)}, {Expression(e.Indices[0])})" : Say(o, "an array of more than one way");
            case IBinaryOperation b:
                if (b.IsLifted) return Lifted(b);
                if (b.OperatorMethod is { } own && Reached.Ours(own)) return $"{MethodName(own)}({Value(b.LeftOperand, null)}, {Value(b.RightOperand, null)})";
                if (b.Type.SpecialType == SpecialType.System_String && b.OperatorKind == BinaryOperatorKind.Add) return $"({Text(b.LeftOperand)} + {Text(b.RightOperand)})";
                return Sum(b.OperatorKind, b.Type, Expression(b.LeftOperand), Expression(b.RightOperand), b.LeftOperand, b.RightOperand, b.IsChecked, o);
            case IUnaryOperation u: return Unary(u);
            case IConversionOperation c: return Converted(c);
            case IConditionalOperation c: return $"({Expression(c.Condition)} ? {Value(c.WhenTrue, null)} : {Value(c.WhenFalse, null)})";
            case ICoalesceOperation c: return $"({Expression(c.Value)} ?? {Expression(c.WhenNull)})";
            case IConditionalAccessOperation a:
                {
                    string t = Temp(), held = Expression(a.Operation);
                    asked.Push(t);
                    string then = Expression(a.WhenNotNull);
                    asked.Pop();
                    return $"(({t} = {held}) == null ? null : {then})";
                }
            case IConditionalAccessInstanceOperation: return asked.Peek();
            case IInvocationOperation i: return Called(i);
            case IObjectCreationOperation c: return Created(c);
            case ISimpleAssignmentOperation a: return a.IsRef ? Say(o, "a ref") : Assign(a.Target, Laid(a.Value, Target(a.Target), a.Target is IArrayElementReferenceOperation row && reached.RowChanged(row.Type)));
            case ICompoundAssignmentOperation a: return Compound(a);
            case IIncrementOrDecrementOperation i: return Step(i, false);
            case IDeconstructionAssignmentOperation d: return Taken(d);
            case ITupleOperation t: return $"[{string.Join(", ", t.Elements.Select((e, k) => Laid(e, null, t.Type is INamedTypeSymbol { IsTupleType: true } n && reached.changed.Contains(n.TupleElements[k].CorrespondingTupleField ?? n.TupleElements[k]))))}]";
            case IDefaultValueOperation d: return Default(d.Type, d.Syntax);
            case IIsPatternOperation p:
                {
                    string t = Temp();
                    return $"({t} = {Expression(p.Value)}, {Pattern(p.Pattern, t)})";
                }
            case ISwitchExpressionOperation s:
                {
                    string t = Temp(), all = "";
                    foreach (var arm in s.Arms) all += $"{Pattern(arm.Pattern, t)}{(arm.Guard == null ? "" : $" && {Expression(arm.Guard)}")} ? {Value(arm.Value, null)} : ";
                    if (s.Arms.Any(a => a.Locals.Any())) temps.Peek().AddRange(s.Arms.SelectMany(a => a.Locals).Select(l => Local(l.Name)).Distinct());
                    return $"({t} = {Expression(s.Value)}, {all}$throw('SwitchExpressionException'))";
                }
            case IDelegateCreationOperation d: return Expression(d.Target);
            case IAnonymousFunctionOperation f: return f.Symbol.IsAsync ? Say(o, "async") : $"({Arrow(f.Symbol, f.Body)})";
            case IMethodReferenceOperation r: return Handed(r);
            case IArrayCreationOperation a: return Array(a);
            case IInterpolatedStringOperation s: return Interpolated(s);
            case IThrowOperation t:
                {
                    var what = t.Exception;
                    while (what is IConversionOperation c) what = c.Operand;
                    return what is IObjectCreationOperation e ? $"$throw({JsonSerializer.Serialize(e.Type.Name)})" : Say(o, "a throw of something kept");
                }
            case IDeclarationExpressionOperation d: return Expression(d.Expression);
            case IDiscardOperation: return "$0";
            default: return o.Syntax is StackAllocArrayCreationExpressionSyntax { Initializer: null } && o.ChildOperations.Count == 1 && Spans(o.Type) is { } of && Plain(of) ? $"$made({Expression(o.ChildOperations.First())}, () => {Default(of, o.Syntax)})" : Say(o, $"an expression of the kind {o.Kind}");
        }
    }

    string Compared(ITupleBinaryOperation t)
    {
        bool same = t.OperatorKind == BinaryOperatorKind.Equals;
        if (t.LeftOperand.Type is not INamedTypeSymbol { IsTupleType: true } a || t.RightOperand.Type is not INamedTypeSymbol { IsTupleType: true } b || a.TupleElements.Zip(b.TupleElements).Any(p => !Same(p.First.Type, p.Second.Type) || !Plain(p.First.Type) || !InPair(p.First.Type) || ByItself(p.First.Type) || p.First.Type is INamedTypeSymbol { IsTupleType: true })) return Say(t, "pairs compared that are not plain");
        string one = Temp(), two = Temp();
        return $"({one} = {Expression(t.LeftOperand)}, {two} = {Expression(t.RightOperand)}, {(same ? "" : "!")}$alike({one}, {two}))";
    }

    string Lifted(IBinaryOperation b)
    {
        if (b.LeftOperand.ConstantValue is { HasValue: true, Value: null } || b.RightOperand.ConstantValue is { HasValue: true, Value: null }) return Sum(b.OperatorKind, b.Type, Expression(b.LeftOperand), Expression(b.RightOperand), b.LeftOperand, b.RightOperand, false, b);
        static ITypeSymbol Held(ITypeSymbol t) => t is INamedTypeSymbol { OriginalDefinition.SpecialType: SpecialType.System_Nullable_T } n ? n.TypeArguments[0] : t;
        string one = Temp(), two = Temp(), begin = $"{one} = {Value(b.LeftOperand, null)}, {two} = {Value(b.RightOperand, null)}";
        bool compares = b.Type.SpecialType == SpecialType.System_Boolean;
        var of = Held(b.LeftOperand.Type);
        if (compares && of.SpecialType == SpecialType.System_Boolean && b.OperatorKind is not (BinaryOperatorKind.Equals or BinaryOperatorKind.NotEquals)) return Say(b, "a yes and a no that may be missing");
        if (!compares && Held(b.Type).SpecialType == SpecialType.System_Boolean) return Say(b, "a yes and a no that may be missing");
        bool same = b.OperatorKind == BinaryOperatorKind.Equals, other = b.OperatorKind == BinaryOperatorKind.NotEquals;
        string missing = same ? $"({one} ?? null) === ({two} ?? null)" : other ? $"({one} ?? null) !== ({two} ?? null)" : compares ? "false" : "null";
        string now = b.OperatorMethod is { } own ? Reached.Ours(own) ? $"{MethodName(own)}({one}, {two})" : Say(b, own.ToDisplayString())
            : same || other ? Plain(of) ? $"{one} {(same ? "===" : "!==")} {two}" : Say(b, $"{of} compared")
            : Sum(b.OperatorKind, Held(b.Type), one, two, b.LeftOperand, null, b.IsChecked, b);
        return $"({begin}, {one} == null || {two} == null ? {missing} : {now})";
    }

    static readonly Dictionary<string, string> handed = new() { ["char.IsLetter(char)"] = "$letter", ["string.CompareOrdinal(string, string)"] = "$ordinal", ["float.IsNaN(float)"] = "Number.isNaN", ["double.IsNaN(double)"] = "Number.isNaN" };

    string Handed(IMethodReferenceOperation r)
    {
        if (r.Method.MethodKind == MethodKind.LocalFunction) return Local(r.Method.Name);
        if (!Reached.Ours(r.Method)) return handed.TryGetValue(r.Method.ToDisplayString().Replace("?", ""), out var ready) ? ready : r.Method.ContainingType.ToDisplayString() == "System.MathF" && r.Method.Parameters.Length == 1 && sums.Contains(r.Method.Name) ? $"((v) => $f(Math.{r.Method.Name.ToLowerInvariant()}(v)))" : Say(r, $"{r.Method.ToDisplayString()} handed on");
        if (r.Method.IsStatic) return MethodName(r.Method);
        string t = Temp();
        return $"({t} = {Expression(r.Instance)}, {t}.{MethodName(r.Method)}.bind({t}))";
    }

    string Field(IFieldReferenceOperation f)
    {
        if (f.Field.IsStatic) return Reached.Ours(f.Field) && !Reached.Queue(f.Field) ? StaticField(f.Field) : Say(f, f.Field.ToDisplayString());
        return Expression(f.Instance) + Part(f.Field);
    }

    static string Part(IFieldSymbol f) => f.ContainingType.IsTupleType ? $"[{int.Parse((f.CorrespondingTupleField ?? f).Name[4..]) - 1}]" : "." + f.Name;

    static ISymbol Target(IOperation t) => t switch
    {
        ILocalReferenceOperation l => l.Local,
        IParameterReferenceOperation p => p.Parameter,
        IFieldReferenceOperation f => f.Field,
        IDeclarationExpressionOperation d => Target(d.Expression),
        _ => null,
    };

    string Assign(IOperation to, string value)
    {
        if (Lent(to.Type) && reached.IsLent(to)) return $"{Expression(to)}.$set({value})";
        switch (to)
        {
            case ILocalReferenceOperation or IParameterReferenceOperation or IFieldReferenceOperation: return $"({Expression(to)} = {value})";
            case IInstanceReferenceOperation: return $"this.$set({value})";
            case IDeclarationExpressionOperation d: return Assign(d.Expression, value);
            case IDiscardOperation: return value;
            case IArrayElementReferenceOperation e when InGrid(e): return $"$gridPut({Place(e)}, {value})";
            case IImplicitIndexerReferenceOperation { Argument: IUnaryOperation { OperatorKind: UnaryOperatorKind.Hat } behind } x when Whose(x.Instance.Type) == "List" && to.Parent is ISimpleAssignmentOperation: return $"$back({Expression(x.Instance)}, {Expression(behind.Operand)}, (a, i) => $put(a, i, {value}))";
            case IArrayElementReferenceOperation { Type: ITypeParameterSymbol } g when Generics.Now.Of(g.Type).Any(t => reached.lent.Contains(reached.all.CreateArrayTypeSymbol(t))): return Say(to, "a generic's row of things lent elsewhere");
            case IArrayElementReferenceOperation { Indices.Length: 1 } e when e.Indices[0] is IUnaryOperation { OperatorKind: UnaryOperatorKind.Hat } back && to.Parent is ISimpleAssignmentOperation: return $"$back({Expression(e.ArrayReference)}, {Expression(back.Operand)}, (a, i) => $put(a, i, {value}))";
            case IArrayElementReferenceOperation { Indices.Length: 1 } e when e.Indices[0].Type.SpecialType == SpecialType.System_Int32: return $"$put({Expression(e.ArrayReference)}, {Expression(e.Indices[0])}, {value})";
            case IPropertyReferenceOperation p:
                if (!Reached.Ours(p.Property)) return PutElsewhere(p, value);
                if (Reached.Auto(p.Property)) return p.Property.IsStatic ? $"({StaticField(p.Property)} = {value})" : $"({Expression(p.Instance)}.{p.Property.Name} = {value})";
                if (p.Property.IsIndexer) return to.Parent is IAssignmentOperation or IIncrementOrDecrementOperation && to.Parent.Parent is IExpressionStatementOperation && (to.Parent is ISimpleAssignmentOperation || p.Arguments.All(a => Simple(a.Value))) ? $"{Expression(p.Instance)}.{MethodName(p.Property.SetMethod)}({string.Join(", ", p.Arguments.Select(a => Value(a.Value, null)))}, {value})" : Say(to, "an indexer of its own written to");
                return p.Property.IsStatic ? $"{MethodName(p.Property.SetMethod)}({value})" : $"({Expression(p.Instance)}.{p.Property.Name} = {value})";
            default: return Say(to, $"written to: {to.Kind}");
        }
    }

    static bool Simple(IOperation o) => o == null || o is IConditionalOperation { WhenFalse: not null } either && Simple(either.Condition) && Simple(either.WhenTrue) && Simple(either.WhenFalse) || o.ConstantValue.HasValue || o is IDefaultValueOperation || o is IConversionOperation { OperatorMethod: null } v && Simple(v.Operand) || o is ILocalReferenceOperation or IParameterReferenceOperation or IInstanceReferenceOperation || o is IFieldReferenceOperation f && Simple(f.Instance) || o is IBinaryOperation { OperatorMethod: null } b && Simple(b.LeftOperand) && Simple(b.RightOperand);

    readonly Dictionary<IOperation, string> once = new();

    void Once(IOperation o, List<string> first)
    {
        if (o == null || Simple(o) || once.ContainsKey(o)) return;
        string t = Temp();
        first.Add($"{t} = {Expression(o)}");
        once[o] = t;
    }

    static string Led(List<string> first, string then) => first.Count == 0 ? then : $"({string.Join(", ", first)}, {then})";

    bool Twice(IOperation target, List<string> first = null)
    {
        if (first != null)
            switch (target)
            {
                case IArrayElementReferenceOperation e when e.Indices.All(x => x.Type.SpecialType == SpecialType.System_Int32):
                    Once(e.ArrayReference, first);
                    foreach (var i in e.Indices) Once(i, first);
                    return true;
                case IPropertyReferenceOperation { Property.IsIndexer: true, Instance: { Type.IsValueType: false } } p when p.Arguments.All(a => a.Parameter.RefKind == RefKind.None):
                    Once(p.Instance, first);
                    foreach (var a in p.Arguments) Once(a.Value, first);
                    return true;
                case IFieldReferenceOperation { Instance: { Type.IsValueType: true } } f when f.Instance is IArrayElementReferenceOperation or IFieldReferenceOperation: return Twice(f.Instance, first);
                case IMemberReferenceOperation { Instance: { Type.IsValueType: false } } m and not IPropertyReferenceOperation { Property.IsIndexer: true }:
                    Once(m.Instance, first);
                    return true;
            }
        bool fine = target switch
        {
            IMemberReferenceOperation m => Simple(m.Instance) && (m is not IPropertyReferenceOperation p || p.Arguments.All(a => Simple(a.Value))),
            IArrayElementReferenceOperation e => Simple(e.ArrayReference) && e.Indices.All(Simple),
            _ => Simple(target),
        };
        if (!fine && target is IMemberReferenceOperation { Instance: IArrayElementReferenceOperation or IPropertyReferenceOperation } deep) fine = Twice(deep.Instance);
        if (!fine) refused.Say(target.Syntax, "changed in place through something worked out on the way");
        return fine;
    }

    string Compound(ICompoundAssignmentOperation a)
    {
        var first = new List<string>();
        if (!Twice(a.Target, first)) return "null";
        if (a.Type.SpecialType == SpecialType.System_String) return Led(first, Assign(a.Target, $"({Text(a.Target)} + {Text(a.Value)})"));
        if (a.OperatorMethod is { } sum && Small(sum) && Flat(a.Type) != null)
        {
            var parts = Written(sum, null, new[] { a.Target, a.Value }, first).parts;
            return Led(first, Assign(a.Target, Whole(a.Type, parts)));
        }
        string was = Expression(a.Target), by = Expression(a.Value), now;
        if (a.OperatorMethod is { } own && Reached.Ours(own)) now = $"{MethodName(own)}({was}, {by})";
        else
        {
            var wide = a.Type;
            if (a.InConversion.IsNumeric) wide = a.OperatorKind is BinaryOperatorKind.LeftShift or BinaryOperatorKind.RightShift ? Promoted(a.Target.Type) : a.Value.Type;
            now = Sum(a.OperatorKind, wide, a.InConversion.IsNumeric ? Cast(was, a.Target.Type, wide, a) : was, by, a.Target, a.Value, a.IsChecked, a);
            if (a.OutConversion.IsNumeric) now = Cast(now, wide, a.Target.Type, a);
        }
        return Led(first, Assign(a.Target, now));
    }

    ITypeSymbol Promoted(ITypeSymbol t) => Small(Kind(t)) ? reached.all.GetSpecialType(SpecialType.System_Int32) : t;

    string Step(IIncrementOrDecrementOperation i, bool alone)
    {
        var first = new List<string>();
        if (!Twice(i.Target, first) || i.OperatorMethod != null || i.IsLifted) return Say(i, "a step of an odd kind");
        var type = i.Target.Type;
        string was = alone || !i.IsPostfix ? null : Temp(), from = was ?? Expression(i.Target);
        var wide = Promoted(type);
        string now = Cast(Sum(i.Kind == OperationKind.Increment ? BinaryOperatorKind.Add : BinaryOperatorKind.Subtract, wide, from, Long(Kind(wide)) ? "1n" : "1", i.Target, null, i.IsChecked, i), wide, type, i);
        return Led(first, was == null ? Assign(i.Target, now) : $"({was} = {Expression(i.Target)}, {Assign(i.Target, now)}, {was})");
    }

    string Taken(IDeconstructionAssignmentOperation d)
    {
        var to = d.Target as ITupleOperation ?? (d.Target as IDeclarationExpressionOperation)?.Expression as ITupleOperation;
        var from = d.Value;
        while (from is IConversionOperation { OperatorMethod: null } c) from = c.Operand;
        if (to == null || from.Type is not INamedTypeSymbol { IsTupleType: true } || d.Syntax.Parent is not (Microsoft.CodeAnalysis.CSharp.Syntax.ExpressionStatementSyntax or Microsoft.CodeAnalysis.CSharp.Syntax.ArrowExpressionClauseSyntax or Microsoft.CodeAnalysis.CSharp.Syntax.ForStatementSyntax)) return Say(d, "a taking apart of an odd kind");
        var parts = new List<string>();
        void Each(ITupleOperation t, string held, ITypeSymbol type)
        {
            var kinds = ((INamedTypeSymbol)type).TupleElements;
            for (int k = 0; k < t.Elements.Length; k++)
            {
                var one = t.Elements[k];
                if (one is IDiscardOperation) continue;
                if (one is ITupleOperation inner) { Each(inner, $"{held}[{k}]", kinds[k].Type); continue; }
                string value = Cast($"{held}[{k}]", kinds[k].Type, one.Type, d);
                if (!Plain(kinds[k].Type) && Target(one) is { } sym && reached.changed.Contains(sym)) value = $"$copy({value})";
                parts.Add(Assign(one, value));
            }
        }
        string all = Temp();
        Each(to, all, from.Type);
        return $"({all} = {Expression(from)}, {string.Join(", ", parts)})";
    }

    string Pattern(IPatternOperation p, string v)
    {
        switch (p)
        {
            case ITypePatternOperation t: return Surely(t.InputType, t.MatchedType) ? $"{v} != null" : Question(v, t.MatchedType, p);
            case IConstantPatternOperation c: return c.Value.ConstantValue is { HasValue: true, Value: null } ? $"{v} == null" : $"{v} === {Expression(c.Value)}";
            case IRelationalPatternOperation r: return $"{v} {(r.OperatorKind switch { BinaryOperatorKind.LessThan => "<", BinaryOperatorKind.LessThanOrEqual => "<=", BinaryOperatorKind.GreaterThan => ">", _ => ">=" })} {Expression(r.Value)}";
            case INegatedPatternOperation n: return $"!({Pattern(n.Pattern, v)})";
            case IBinaryPatternOperation b: return $"({Pattern(b.LeftPattern, v)} {(b.OperatorKind == BinaryOperatorKind.And ? "&&" : "||")} {Pattern(b.RightPattern, v)})";
            case IDiscardPatternOperation: return "true";
            case IDeclarationPatternOperation d:
                {
                    var from = d.InputType is INamedTypeSymbol { OriginalDefinition.SpecialType: SpecialType.System_Nullable_T } n ? n.TypeArguments[0] : d.InputType;
                    bool asks = !d.MatchesNull && !Same(from, d.MatchedType);
                    string set = d.DeclaredSymbol == null ? "true" : $"(({Local(d.DeclaredSymbol.Name)} = {(Plain(d.DeclaredSymbol is ILocalSymbol l ? l.Type : from) || !reached.changed.Contains(d.DeclaredSymbol) ? v : $"$copy({v})")}), true)";
                    return d.MatchesNull ? set : $"({(asks ? Question(v, d.MatchedType, p) : $"{v} != null")} && {set})";
                }
            case IRecursivePatternOperation { DeconstructionSubpatterns.Length: 0, PropertySubpatterns.Length: 0 } e when Surely(e.InputType, e.MatchedType):
                return e.DeclaredSymbol == null ? $"{v} != null" : $"({v} != null && (({Local(e.DeclaredSymbol.Name)} = {v}), true))";
            case IRecursivePatternOperation e: return Parts(e, v);
            default: return Say(p, $"a pattern of the kind {p.Kind}");
        }
    }

    string Array(IArrayCreationOperation a)
    {
        var of = ((IArrayTypeSymbol)a.Type).ElementType;
        if (a.DimensionSizes.Length != 1) return Grid(a, of);
        if (a.Initializer != null) return $"[{string.Join(", ", a.Initializer.ElementValues.Select(e => Laid(e, null, reached.RowChanged(of))))}]";
        return $"$made({Expression(a.DimensionSizes[0])}, () => {Default(of, a.Syntax)})";
    }

    string Interpolated(IInterpolatedStringOperation s, bool everywhere = false)
    {
        var parts = new List<string>();
        foreach (var p in s.Parts)
        {
            if (p is IInterpolatedStringTextOperation t) parts.Add(Expression(t.Text is IConversionOperation c ? c.Operand : t.Text));
            else if (everywhere && p is IInterpolationOperation { Alignment: null } n && Plainly(n.Expression) is { Type: { IsValueType: true, TypeKind: not TypeKind.Enum } } v && v.Type.SpecialType is not (SpecialType.System_Char or SpecialType.System_Boolean)) parts.Add(Written(v, n.FormatString?.ConstantValue.Value as string, p));
            else if (p is IInterpolationOperation { Alignment: null, FormatString: null } i) parts.Add(Text(i.Expression));
            else parts.Add(Say(p, "a number written to a format"));
        }
        return $"({(parts.Count == 0 ? "''" : "'' + " + string.Join(" + ", parts))})";
    }

    string Text(IOperation o)
    {
        while (o is IConversionOperation { IsImplicit: true, Type.SpecialType: SpecialType.System_Object } c) o = c.Operand;
        var k = o.Type == null ? SpecialType.System_String : o.Type.SpecialType;
        if (k == SpecialType.System_String) return o.ConstantValue.HasValue ? Expression(o) : $"({Expression(o)} ?? '')";
        if (k == SpecialType.System_Char) return $"$char({Expression(o)})";
        if (o.Type.TypeKind == TypeKind.Enum) return $"$called({Names(o.Type, o)}, {Expression(o)})";
        if (k == SpecialType.System_Single) return $"$said({Expression(o)})";
        return Long(k) || k is SpecialType.System_Int32 or SpecialType.System_UInt32 or SpecialType.System_Byte ? $"String({Expression(o)})" : Say(o, $"a {o.Type.ToDisplayString()} written as words");
    }
}
