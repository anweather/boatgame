using System.Text.RegularExpressions;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Operations;

// Small structs of a few numbers (Vector3 and its like) taken apart where nobody sees them whole: a local is written as its numbers, a sum of vectors as its three sums, and a small method that only gives back a sum is written where it is called. The same sums in the same order, but no object made for each step on the way: JavaScript has no structs, and forty thousand small objects a step of the raft were most of her cost.
public sealed partial class Writer
{
    sealed class Bound
    {
        public string one;
        public string[] parts;
    }

    public static bool TakesApart;

    readonly Stack<Dictionary<ISymbol, Bound>> bound = new();
    readonly Dictionary<ISymbol, string[]> spread = new(SymbolEqualityComparer.Default);
    readonly Dictionary<ITypeSymbol, string[]> flats = new(SymbolEqualityComparer.Default);
    readonly Dictionary<IMethodSymbol, bool> small = new(SymbolEqualityComparer.Default);
    readonly HashSet<IMethodSymbol> inside = new(SymbolEqualityComparer.Default);

    static readonly Regex plainly = new(@"^(?:[A-Za-z_$][\w$]*|\d[\w.+-]*|\(-\d[\w.+-]*\))$");

    string[] Flat(ITypeSymbol t)
    {
        if (!TakesApart || t == null || t.TypeKind != TypeKind.Struct || t.IsTupleType || !Reached.Ours(t) || t is INamedTypeSymbol { IsGenericType: true }) return null;
        if (flats.TryGetValue(t, out var had)) return had;
        var all = t.GetMembers().OfType<IFieldSymbol>().Where(f => !f.IsStatic && !f.IsConst).ToArray();
        bool fine = all.Length is >= 2 and <= 4 && all.All(f => f.AssociatedSymbol == null && f.Type.SpecialType is SpecialType.System_Single or SpecialType.System_Double && !reached.bodies.ContainsKey(f)) && all.All(f => reached.fields.Contains(f, SymbolEqualityComparer.Default));
        return flats[t] = fine ? InOrder(all).Select(f => f.Name).ToArray() : null;
    }

    static string Joined(List<string> first, string last) => first.Count == 0 ? last : $"({string.Join(", ", first)}, {last})";

    string Whole(ITypeSymbol t, string[] parts) => $"new {TypeName((INamedTypeSymbol)t)}({string.Join(", ", parts)})";

    static Dictionary<string, IOperation> Laid(IMethodSymbol ctor, IOperation body)
    {
        if (body is not IConstructorBodyOperation { Initializer: null, BlockBody: { } block }) return null;
        var by = new Dictionary<string, IOperation>();
        foreach (var o in block.Operations)
        {
            if (o is IReturnOperation { ReturnedValue: null }) continue;
            if (o is not IExpressionStatementOperation { Operation: ISimpleAssignmentOperation { Target: IFieldReferenceOperation { Instance: IInstanceReferenceOperation } f } a } || !by.TryAdd(f.Field.Name, a.Value)) return null;
            if (a.Value is not IParameterReferenceOperation && !a.Value.ConstantValue.HasValue) return null;
        }
        return by;
    }

    bool Pure(IOperation o) => o.DescendantsAndSelf().All(x => x switch
    {
        IInvocationOperation i => i.TargetMethod.ContainingType.ToDisplayString() is "System.Math" or "System.MathF" || heart.ContainsKey(i.TargetMethod.ToDisplayString()) || Small(i.TargetMethod),
        IPropertyReferenceOperation p => !Reached.Ours(p.Property) || Reached.Auto(p.Property) || Small(p.Property.GetMethod),
        IObjectCreationOperation c => Flat(c.Type) != null,
        IConversionOperation { IsImplicit: false, IsTryCast: false, OperatorMethod: null, Type: { IsReferenceType: true } } => false,
        IAssignmentOperation or IIncrementOrDecrementOperation or IAnonymousFunctionOperation or IArrayCreationOperation or IThrowOperation or IIsPatternOperation or IDeclarationExpressionOperation => false,
        _ => true,
    });

    static bool Number(ITypeSymbol t) => Kind(t) is SpecialType.System_Single or SpecialType.System_Double or SpecialType.System_Boolean || Small(Kind(t));

    static IEnumerable<IOperation> Said(IOperation body)
    {
        var block = body switch { IMethodBodyOperation b => b.BlockBody ?? b.ExpressionBody, IBlockOperation b => b, _ => null };
        return block?.Operations;
    }

    bool Small(IMethodSymbol m)
    {
        if (m == null) return false;
        if (small.TryGetValue(m, out bool known)) return known;
        small[m] = false;
        if (!Reached.Ours(m) || m.ContainingType.TypeKind == TypeKind.Interface || m.MethodKind is MethodKind.Constructor or MethodKind.LocalFunction or MethodKind.PropertySet || m.IsVirtual || m.IsOverride || m.IsAbstract || m.IsPartialDefinition || !reached.bodies.TryGetValue(m, out var body)) return false;
        if (heart.ContainsKey(m.ToDisplayString()) || reached.ChangesItself(m) || !(Number(m.ReturnType) || Flat(m.ReturnType) != null)) return false;
        if (m.Parameters.Any(p => p.RefKind is not (RefKind.None or RefKind.In) || p.IsParams || !(Number(p.Type) || Flat(p.Type) != null) || reached.IsChangedPart(p))) return false;
        if (!m.IsStatic && reached.changed.Contains(m.ContainingType) && Flat(m.ContainingType) == null) return false;
        var said = Said(body)?.ToArray();
        if (said == null || said.Length == 0 || body.DescendantsAndSelf().Count() > 240) return false;
        for (int i = 0; i < said.Length; i++)
        {
            bool last = i == said.Length - 1;
            if (last != said[i] is IReturnOperation { ReturnedValue: not null }) return false;
            if (last) continue;
            if (said[i] is IVariableDeclarationGroupOperation g && g.Declarations.All(d => d.Declarators.All(v => !v.Symbol.IsRef && (v.Initializer ?? d.Initializer) != null && (Number(v.Symbol.Type) || Flat(v.Symbol.Type) != null)))) continue;
            if (said[i] is IExpressionStatementOperation { Operation: ISimpleAssignmentOperation { Target: IParameterReferenceOperation p } } && Number(p.Type)) continue;
            return false;
        }
        var target = new HashSet<IOperation>(said.OfType<IExpressionStatementOperation>().Select(e => e.Operation));
        if (body.DescendantsAndSelf().Any(o => o is IAssignmentOperation && !target.Contains(o) || o is IIncrementOrDecrementOperation or IAnonymousFunctionOperation or ILocalFunctionOperation or IThrowOperation or IIsPatternOperation or ISwitchExpressionOperation or IDeclarationExpressionOperation or IArrayCreationOperation or IArgumentOperation { Parameter.RefKind: not (RefKind.None or RefKind.In) } or IInvocationOperation { TargetMethod.MethodKind: MethodKind.DelegateInvoke })) return false;
        return small[m] = true;
    }

    string[] Settled(string[] parts, List<string> first) => parts.Select(p => Settled(p, first)).ToArray();

    string Settled(string part, List<string> first)
    {
        if (plainly.IsMatch(part)) return part;
        string t = Temp();
        first.Add($"{t} = {part}");
        return t;
    }

    Bound Written(IMethodSymbol m, IOperation instance, IReadOnlyList<IOperation> given, List<string> first)
    {
        var body = reached.bodies[m];
        var by = new Dictionary<ISymbol, Bound>(SymbolEqualityComparer.Default);
        bool pure = given.All(Pure) && (instance == null || Pure(instance));
        var reads = body.DescendantsAndSelf().ToArray();
        bool Once(ISymbol of, bool flat)
        {
            var at = reads.Where(o => of is INamedTypeSymbol ? o is IInstanceReferenceOperation : o is IParameterReferenceOperation p && Same(p.Parameter, of)).ToArray();
            if (!flat) return at.Length <= 1;
            return at.All(o => o.Parent is IFieldReferenceOperation) && at.GroupBy(o => ((IFieldReferenceOperation)o.Parent).Field.Name).All(g => g.Count() == 1);
        }
        Bound Taken(IOperation v, ISymbol of)
        {
            if (Flat(v.Type) != null)
            {
                var parts = Parts(v, first);
                return new Bound { parts = pure && Once(of, true) ? parts : Settled(parts, first) };
            }
            string one = Expression(v);
            return new Bound { one = pure && Once(of, false) || one == "this" ? one : Settled(one, first) };
        }
        if (instance != null) by[m.ContainingType] = Taken(instance, m.ContainingType);
        for (int k = 0; k < given.Count; k++) by[m.Parameters[k]] = Taken(given[k], m.Parameters[k]);
        bound.Push(by);
        inside.Add(m);
        Bound back = null;
        foreach (var s in Said(body))
            if (s is IVariableDeclarationGroupOperation g)
            {
                foreach (var d in g.Declarations)
                    foreach (var v in d.Declarators)
                    {
                        var from = (v.Initializer ?? d.Initializer).Value;
                        by[v.Symbol] = Flat(v.Symbol.Type) != null ? new Bound { parts = Settled(Parts(from, first), first) } : new Bound { one = Settled(Expression(from), first) };
                    }
            }
            else if (s is IExpressionStatementOperation { Operation: ISimpleAssignmentOperation a }) by[((IParameterReferenceOperation)a.Target).Parameter] = new Bound { one = Settled(Expression(a.Value), first) };
            else if (s is IReturnOperation r) back = Flat(m.ReturnType) != null ? new Bound { parts = Parts(r.ReturnedValue, first) } : new Bound { one = Expression(r.ReturnedValue) };
        inside.Remove(m);
        bound.Pop();
        return back;
    }

    bool Called(IOperation o, out IMethodSymbol m, out IOperation instance, out IReadOnlyList<IOperation> given)
    {
        (m, instance, given) = o switch
        {
            IInvocationOperation i when i.Arguments.Select(a => a.Parameter.Ordinal).SequenceEqual(Enumerable.Range(0, i.Arguments.Length)) => (i.TargetMethod, i.Instance, i.Arguments.Select(a => a.Value).ToArray()),
            IBinaryOperation { OperatorMethod: { } own, IsLifted: false } b => (own, null, new[] { b.LeftOperand, b.RightOperand }),
            IUnaryOperation { OperatorMethod: { } own, IsLifted: false } u => (own, null, new[] { u.Operand }),
            IConversionOperation { OperatorMethod: { } own } c when Same(own.Parameters[0].Type, c.Operand.Type) => (own, null, new[] { c.Operand }),
            IPropertyReferenceOperation { Property: { IsIndexer: false, GetMethod: { } get } } p when Reached.Ours(p.Property) && !Reached.Auto(p.Property) => (get, p.Instance, System.Array.Empty<IOperation>()),
            _ => (null, null, System.Array.Empty<IOperation>()),
        };
        return m != null && Small(m) && !inside.Contains(m) && (instance == null || !instance.Type.IsValueType || Same(instance.Type, m.ContainingType));
    }

    static bool Alone(IOperation o) => o.Parent is IExpressionStatementOperation;

    static IOperation Bared(IOperation o)
    {
        while (o is IConversionOperation { OperatorMethod: null } c && Same(c.Type, c.Operand.Type) || o is IParenthesizedOperation) o = o is IParenthesizedOperation p ? p.Operand : ((IConversionOperation)o).Operand;
        return o;
    }

    Bound Given(IOperation o)
    {
        if (bound.Count > 0)
        {
            ISymbol of = o switch { IParameterReferenceOperation p => p.Parameter, ILocalReferenceOperation l => l.Local, IInstanceReferenceOperation { ReferenceKind: InstanceReferenceKind.ContainingTypeInstance } i => i.Type, _ => null };
            if (of != null && bound.Peek().TryGetValue(of, out var b)) return b;
        }
        return (o is ILocalReferenceOperation own ? own.Local : o is IParameterReferenceOperation q ? q.Parameter : (ISymbol)null) is { } whose && spread.TryGetValue(whose, out var parts) ? new Bound { parts = parts } : null;
    }

    bool Apart(IOperation o)
    {
        o = Bared(o);
        if (Flat(o.Type) == null) return false;
        return Given(o)?.parts != null || o is IDefaultValueOperation || o is IObjectCreationOperation c && Lays(c) || Called(o, out _, out _, out _) || Asks(o, out _, out _, out _) || o is IConditionalOperation { WhenFalse: { } no } q && (Apart(q.WhenTrue) || Apart(no));
    }

    bool Lays(IObjectCreationOperation c) => c.Initializer == null && (c.Constructor.IsImplicitlyDeclared || reached.bodies.TryGetValue(c.Constructor, out var body) && Laid(c.Constructor, body) != null && c.Arguments.Select(a => a.Parameter.Ordinal).SequenceEqual(Enumerable.Range(0, c.Arguments.Length)));

    string[] Parts(IOperation o, List<string> first)
    {
        o = Bared(o);
        var names = Flat(o.Type);
        if (Given(o) is { parts: { } known }) return known;
        if (o is IDefaultValueOperation) return names.Select(_ => "0").ToArray();
        if (o is IObjectCreationOperation c && Lays(c))
        {
            if (c.Constructor.IsImplicitlyDeclared) return names.Select(_ => "0").ToArray();
            var by = Laid(c.Constructor, reached.bodies[c.Constructor]);
            bool pure = c.Arguments.All(a => Pure(a.Value));
            var given = c.Arguments.Select(a => pure ? Expression(a.Value) : Settled(Expression(a.Value), first)).ToArray();
            return names.Select(n => !by.TryGetValue(n, out var v) ? "0" : v is IParameterReferenceOperation p ? by.Values.Count(x => x is IParameterReferenceOperation q && Same(q.Parameter, p.Parameter)) > 1 ? given[p.Parameter.Ordinal] = Settled(given[p.Parameter.Ordinal], first) : given[p.Parameter.Ordinal] : Expression(v)).ToArray();
        }
        if (Called(o, out var m, out var instance, out var args)) return Written(m, instance, args, first).parts;
        if (Asks(o, out m, out instance, out args))
        {
            first.Add(Asked(m, instance, args, first));
            return names.Select((_, k) => Settled($"$r[{k}]", first)).ToArray();
        }
        if (o is IConditionalOperation { WhenFalse: not null } q && Apart(q))
        {
            string asks = Expression(q.Condition);
            var to = names.Select(_ => Temp()).ToArray();
            string Side(IOperation side)
            {
                var own = new List<string>();
                var parts = Parts(side, own);
                own.AddRange(to.Zip(parts, (t, p) => $"{t} = {p}"));
                return string.Join(", ", own);
            }
            first.Add($"({asks} ? ({Side(q.WhenTrue)}) : ({Side(q.WhenFalse)}))");
            return to;
        }
        string at = Expression(o);
        if (at != "this" && !plainly.IsMatch(at)) at = Settled(at, first);
        return names.Select(n => $"{at}.{n}").ToArray();
    }

    string TakenApart(IOperation o)
    {
        var first = new List<string>();
        if (o is IFieldReferenceOperation { Instance: { } from } f && Flat(from.Type) is { } names && Apart(from)) return Joined(first, Parts(from, first)[System.Array.IndexOf(names, f.Field.Name)] is var part ? part : null);
        if (Given(o) is { } b) return b.one ?? Whole(o.Type, b.parts);
        if (Flat(o.Type) != null) return Apart(o) ? Joined(first, Whole(o.Type, Parts(o, first)) is var all ? all : null) : null;
        if (Called(o, out var m, out var instance, out var given)) return Written(m, instance, given, first).one is var one ? Joined(first, one) : null;
        if (!Asks(o, out m, out instance, out given)) return null;
        string call = Asked(m, instance, given, first);
        return Joined(first, call);
    }

    bool Loose(IMethodSymbol m)
    {
        if (m == null || !Reached.Ours(m) || m.IsStatic && m.MethodKind == MethodKind.Constructor || m.MethodKind is MethodKind.Constructor or MethodKind.LocalFunction or MethodKind.AnonymousFunction or MethodKind.DelegateInvoke or MethodKind.PropertySet || m.IsGenericMethod || m.IsPartialDefinition || m.ReturnsByRefReadonly || m.ReturnsByRef) return false;
        if (heart.ContainsKey(m.ToDisplayString()) || quick.ContainsKey(m.ToDisplayString().Split('(')[0]) || reached.ChangesItself(m) || reached.bodies.TryGetValue(m, out var body) && Yields(body)) return false;
        if (m.AssociatedSymbol is IPropertySymbol p && (p.IsIndexer || Kept(p))) return false;
        return Flat(m.ReturnType) != null || m.Parameters.Any(Falls);
    }

    bool Falls(IParameterSymbol p) => p.RefKind is RefKind.None or RefKind.In && Flat(p.Type) != null;

    bool Kept(IPropertySymbol p) => p.ContainingType.TypeKind == TypeKind.Interface
        ? reached.types.Any(t => t.TypeKind != TypeKind.Interface && t.FindImplementationForInterfaceMember(p) is IPropertySymbol own && Reached.Auto(own))
        : Reached.Auto(p);

    bool Asks(IOperation o, out IMethodSymbol m, out IOperation instance, out IReadOnlyList<IOperation> given)
    {
        (m, instance, given) = o switch
        {
            IInvocationOperation i when i.Arguments.Select(a => a.Parameter.Ordinal).SequenceEqual(Enumerable.Range(0, i.Arguments.Length)) && i.Arguments.All(a => a.Parameter.RefKind is RefKind.None or RefKind.In) => (i.TargetMethod, i.Instance, i.Arguments.Select(a => a.Value).ToArray()),
            IBinaryOperation { OperatorMethod: { } own, IsLifted: false } b => (own, null, new[] { b.LeftOperand, b.RightOperand }),
            IUnaryOperation { OperatorMethod: { } own, IsLifted: false } u => (own, null, new[] { u.Operand }),
            IConversionOperation { OperatorMethod: { } own } c when Same(own.Parameters[0].Type, c.Operand.Type) => (own, null, new[] { c.Operand }),
            IPropertyReferenceOperation { Property: { IsIndexer: false, GetMethod: { } get } } p when Reached.Ours(p.Property) => (get, p.Instance, System.Array.Empty<IOperation>()),
            _ => (null, null, System.Array.Empty<IOperation>()),
        };
        return Loose(m) && instance?.Syntax is not Microsoft.CodeAnalysis.CSharp.Syntax.BaseExpressionSyntax;
    }

    static string LooseName(IMethodSymbol m) => (m.MethodKind == MethodKind.PropertyGet ? (m.IsStatic ? MethodName(m) : m.AssociatedSymbol.Name) : MethodName(m)) + "$";

    string Asked(IMethodSymbol m, IOperation instance, IReadOnlyList<IOperation> given, List<string> first)
    {
        string on = instance == null ? "" : Expression(instance);
        bool pure = given.Count(v => !Still(v)) <= 1 && given.All(v => Flat(v.Type) == null || Pure(v)) || given.All(Pure);
        if (on != "" && !pure && !plainly.IsMatch(on)) on = Settled(on, first);
        var all = new List<string>();
        for (int k = 0; k < given.Count; k++)
        {
            if (Falls(m.Parameters[k]))
            {
                var parts = Parts(given[k], first);
                all.AddRange(pure ? parts : Settled(parts, first));
            }
            else all.Add(pure ? Value(given[k], null) : Settled(Value(given[k], null), first));
        }
        return $"{(on == "" ? "" : on + ".")}{LooseName(m)}({string.Join(", ", all)})";
    }

    IMethodSymbol within;

    string LooseHead(IMethodSymbol m, out string opens)
    {
        opens = "";
        var all = new List<string>();
        foreach (var p in m.Parameters)
        {
            if (!Falls(p)) { all.Add(Local(p.Name)); continue; }
            var names = Flat(p.Type).Select(n => $"{Local(p.Name)}${n}").ToArray();
            all.AddRange(names);
            if (Loosens(reached.bodies[m], p)) spread[p] = names;
            else opens += $"let {Local(p.Name)} = {Whole(p.Type, names)}; ";
        }
        return string.Join(", ", all);
    }

    bool Loosens(IOperation body, IParameterSymbol p) => !reached.lent.Contains(p) && !body.DescendantsAndSelf().OfType<IParameterReferenceOperation>().Where(o => Same(o.Parameter, p)).Any(u => u.Parent is IArgumentOperation { Parameter.RefKind: RefKind.Ref or RefKind.Out } || u.Parent is IInvocationOperation i && i.Instance == u && reached.ChangesItself(i.TargetMethod) || u.Parent is ITupleOperation { Parent: IDeconstructionAssignmentOperation or ITupleOperation } || u.Parent is IPropertyReferenceOperation { Property.IsIndexer: true });

    string Shim(IMethodSymbol m)
    {
        string on = m.IsStatic ? "" : "this.", call = $"{on}{LooseName(m)}({string.Join(", ", m.Parameters.SelectMany(p => Falls(p) ? Flat(p.Type).Select(n => $"{Local(p.Name)}.{n}") : new[] { Local(p.Name) }))})";
        return Flat(m.ReturnType) is { } back ? $"{call}; return {Whole(m.ReturnType, back.Select((_, k) => $"$r[{k}]").ToArray())}; " : $"return {call}; ";
    }

    static readonly Regex calls = new(@"(?<!\$f|Math\.[a-z0-9]+)(?<=[\w$])\(|\$r");

    string Gives(IOperation v)
    {
        var first = new List<string>();
        var parts = Parts(v, first);
        if (parts.Any(calls.IsMatch)) parts = Settled(parts, first);
        first.AddRange(parts.Select((p, k) => $"$r[{k}] = {p}"));
        return $"{string.Join(", ", first)};\nreturn;\n";
    }

    bool Places(IOperation t) => Flat(t.Type) != null && !(Lent(t.Type) && reached.IsLent(t)) && t switch
    {
        IFieldReferenceOperation f => Reached.Ours(f.Field) && !f.Field.ContainingType.IsTupleType,
        IArrayElementReferenceOperation { Indices.Length: 1 } e => e.Indices[0].Type.SpecialType == SpecialType.System_Int32,
        IPropertyReferenceOperation p => Reached.Ours(p.Property) && Reached.Auto(p.Property) || p.Property.IsIndexer && Whose(p.Instance.Type) == "List",
        _ => false,
    };

    string PutInPlace(IOperation to, string[] parts, List<string> first, bool alone)
    {
        var names = Flat(to.Type);
        for (int k = 1; k < names.Length; k++) if (names.Take(k).Any(n => parts[k].Contains("." + n))) { parts = Settled(parts, first); break; }
        if (parts.Any(calls.IsMatch)) parts = Settled(parts, first);
        string at = Settled(Expression(to), first);
        first.AddRange(names.Zip(parts, (n, p) => $"{at}.{n} = {p}"));
        return alone ? string.Join(", ", first) : $"({string.Join(", ", first)}, {at})";
    }

    void Spread(IOperation body)
    {
        spread.Clear();
        var all = body.DescendantsAndSelf().ToArray();
        IOperation Home(IOperation o)
        {
            for (o = o.Parent; o != null; o = o.Parent) if (o is IAnonymousFunctionOperation or ILocalFunctionOperation) return o;
            return null;
        }
        var uses = all.OfType<ILocalReferenceOperation>().ToLookup(l => (ISymbol)l.Local, SymbolEqualityComparer.Default);
        foreach (var v in all.OfType<IVariableDeclaratorOperation>())
        {
            if (Flat(v.Symbol.Type) is not { } names || v.Symbol.IsRef || v.Parent is not IVariableDeclarationOperation || reached.lent.Contains(v.Symbol)) continue;
            var home = Home(v);
            if (uses[v.Symbol].Any(u => Home(u) != home || u.Parent is IArgumentOperation { Parameter.RefKind: RefKind.Ref or RefKind.Out } || u.Parent is IInvocationOperation i && i.Instance == u && reached.ChangesItself(i.TargetMethod) || u.Parent is ITupleOperation { Parent: IDeconstructionAssignmentOperation or ITupleOperation } || u.Parent is IPropertyReferenceOperation { Property.IsIndexer: true } || u.Parent is IVariableInitializerOperation { Parent: IVariableDeclaratorOperation { Symbol.IsRef: true } })) continue;
            spread[v.Symbol] = names.Select(n => $"{Local(v.Symbol.Name)}${n}").ToArray();
        }
    }

    string Laid(string[] to, IOperation from, List<string> first)
    {
        var parts = Parts(from, first);
        if (parts.Any(p => to.Any(p.Contains))) parts = Settled(parts, first);
        first.AddRange(to.Zip(parts, (t, p) => $"{t} = {p}"));
        return string.Join(", ", first);
    }

    string Declares(ILocalSymbol local, IOperation from)
    {
        var to = spread[local];
        if (from == null) return $"let {string.Join(", ", to.Select(t => t + " = 0"))};\n";
        var first = new List<string>();
        var parts = Parts(from, first);
        return $"{(first.Count == 0 ? "" : string.Join(", ", first) + ";\n")}let {string.Join(", ", to.Zip(parts, (t, p) => $"{t} = {p}"))};\n";
    }

    string Reassigned(IOperation o)
    {
        if (o is ISimpleAssignmentOperation { IsRef: false, Target: ILocalReferenceOperation l } a && spread.TryGetValue(l.Local, out var to))
        {
            string said = Laid(to, a.Value, new());
            return a.Parent is IExpressionStatementOperation ? said : $"({said}, {Whole(l.Type, to)})";
        }
        if (o is ICompoundAssignmentOperation { OperatorMethod: { } own, Target: ILocalReferenceOperation or IParameterReferenceOperation } c && spread.TryGetValue(c.Target is ILocalReferenceOperation k ? k.Local : ((IParameterReferenceOperation)c.Target).Parameter, out var sum) && Small(own) && !inside.Contains(own))
        {
            var first = new List<string>();
            var parts = Written(own, null, new[] { c.Target, c.Value }, first).parts;
            if (parts.Skip(1).Where((p, n) => sum.Take(n + 1).Any(p.Contains)).Any()) parts = Settled(parts, first);
            first.AddRange(sum.Zip(parts, (t, p) => $"{t} = {p}"));
            return c.Parent is IExpressionStatementOperation ? string.Join(", ", first) : $"({string.Join(", ", first)}, {Whole(c.Target.Type, sum)})";
        }
        if (o is ISimpleAssignmentOperation { IsRef: false } put && Places(put.Target))
        {
            var first = new List<string>();
            return PutInPlace(put.Target, Parts(put.Value, first), first, Alone(o));
        }
        if (o is ICompoundAssignmentOperation { OperatorMethod: { } by } more && Places(more.Target) && Small(by) && !inside.Contains(by))
        {
            var first = new List<string>();
            if (!Twice(more.Target, first)) return "null";
            return PutInPlace(more.Target, Written(by, null, new[] { more.Target, more.Value }, first).parts, first, Alone(o));
        }
        if (o is ISimpleAssignmentOperation { IsRef: false, Target: IParameterReferenceOperation p2 } to2 && spread.TryGetValue(p2.Parameter, out var own2))
        {
            string said = Laid(own2, to2.Value, new());
            return Alone(o) ? said : $"({said}, {Whole(p2.Type, own2)})";
        }
        return null;
    }
}
