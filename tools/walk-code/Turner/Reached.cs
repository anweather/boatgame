using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;

// What the asked types need of the game's code, member by member: every method, property and field one of them calls, and no more, so that one plain sum in a file does not bring its whole file along. It also finds which places have a value changed inside them (v.Normalize(), by.y = 0), so that only those are copied as C# copies.
public sealed class Reached
{
    public readonly CSharpCompilation all;
    public readonly Refused refused;
    public readonly Dictionary<ISymbol, IOperation> bodies = new(SymbolEqualityComparer.Default);
    public readonly List<IMethodSymbol> methods = new();
    public readonly List<IFieldSymbol> fields = new();
    public readonly List<IPropertySymbol> kept = new();
    public readonly List<INamedTypeSymbol> types = new();
    public readonly HashSet<ISymbol> asked = new(SymbolEqualityComparer.Default);
    public readonly HashSet<ISymbol> changed = new(Generics.ByDefinition.Same);
    readonly HashSet<ISymbol> seen = new(SymbolEqualityComparer.Default), changing = new(Generics.ByDefinition.Same);
    readonly Generics generics = new();
    readonly Dictionary<SyntaxTree, SemanticModel> models;
    readonly Queue<ISymbol> left = new();
    public bool twins;
    public Dictionary<ISymbol, HashSet<ISymbol>> follows;
    public readonly Dictionary<ISymbol, HashSet<(ISymbol own, INamedTypeSymbol by)>> answers = new(SymbolEqualityComparer.Default);
    public readonly Dictionary<INamedTypeSymbol, List<ISymbol>> roots = new(SymbolEqualityComparer.Default);
    ISymbol asking;
    public readonly HashSet<INamedTypeSymbol> questioned = new(SymbolEqualityComparer.Default);
    public readonly Dictionary<INamedTypeSymbol, HashSet<IMethodSymbol>> lentBy = new(SymbolEqualityComparer.Default);
    readonly HashSet<IMethodSymbol> promised = new(SymbolEqualityComparer.Default), open = new(SymbolEqualityComparer.Default);
    public readonly HashSet<ISymbol> lent = new(Generics.ByDefinition.Same);
    public readonly Dictionary<INamedTypeSymbol, IMethodSymbol> begins = new(SymbolEqualityComparer.Default);

    public const string Finder = "WeatherKinds.Found()";

    public readonly List<INamedTypeSymbol> found = new();

    static IEnumerable<INamedTypeSymbol> Every(INamespaceOrTypeSymbol of) => of.GetMembers().OfType<INamespaceOrTypeSymbol>().SelectMany(m => m is INamedTypeSymbol t ? Every(t).Prepend(t) : Every(m));

    void Finds(IMethodSymbol m)
    {
        var kind = ((INamedTypeSymbol)m.ReturnType).TypeArguments[0];
        bool Is(INamedTypeSymbol t) => t != null && (Same(t, kind) || Is(t.BaseType));
        foreach (var t in Every(all.Assembly.GlobalNamespace).Where(t => t.TypeKind == TypeKind.Class && !t.IsAbstract && Is(t) && t.InstanceConstructors.Any(c => c.Parameters.Length == 0 && c.DeclaredAccessibility == Accessibility.Public)))
        {
            Add(t);
            if (Begins(t) is { } own) Add(own);
            found.Add(t);
        }
    }

    public static bool Uncounted(ISymbol s)
    {
        var t = s as INamedTypeSymbol ?? s?.ContainingType;
        while (t?.ContainingType != null) t = t.ContainingType;
        return t is { Name: "Cost", ContainingNamespace.IsGlobalNamespace: true };
    }

    public Reached(CSharpCompilation all, Refused refused, Dictionary<SyntaxTree, SemanticModel> models = null)
    {
        (this.all, this.refused, this.models) = (all, refused, models ?? new());
        Generics.Now = generics;
    }

    public static bool Queue(ISymbol s) => (s is INamedTypeSymbol t ? t : s?.ContainingType) is { Name: "LowWork", ContainingType: null, ContainingNamespace.IsGlobalNamespace: true };

    public static bool Ours(ISymbol s) => s != null && s.OriginalDefinition.DeclaringSyntaxReferences.Length > 0;

    public void Ask(INamedTypeSymbol type, string[] only, bool every = false)
    {
        if (Queue(type)) refused.Say(type, "the queue of threads; the page has none and does the work at once");
        asking = null;
        var first = new List<ISymbol> { type };
        roots[type] = first;
        foreach (string name in only) if (!name.StartsWith("new") && type.GetMembers(name).Length == 0) throw new Exception($"{type.Name} has no {name}");
        foreach (var m in type.GetMembers())
        {
            if (only.Length > 0 && !only.Contains(m.Name) && !(m is IMethodSymbol { MethodKind: MethodKind.Constructor } c && only.Contains("new" + c.Parameters.Length))) continue;
            if (m.DeclaredAccessibility != Accessibility.Public && !every || m.IsImplicitlyDeclared) continue;
            if (m is IMethodSymbol { MethodKind: MethodKind.Ordinary or MethodKind.Constructor } or IPropertySymbol or IFieldSymbol)
            {
                first.Add(m);
                Add(m);
            }
        }
        Add(type);
    }

    public void Add(ISymbol s)
    {
        if (!Ours(s) || Queue(s) || Uncounted(s) || s is ITypeParameterSymbol) return;
        foreach (var by in generics.Learn(s)) Holds(by);
        if (s is IMethodSymbol { ContainingType.TypeKind: TypeKind.Interface } asks && !SymbolEqualityComparer.Default.Equals(asks, asks.OriginalDefinition)) promised.Add(asks.OriginalDefinition);
        s = Generics.Defined(s);
        if (s is IMethodSymbol { MethodKind: MethodKind.LocalFunction or MethodKind.AnonymousFunction or MethodKind.DelegateInvoke }) return;
        if (s is IMethodSymbol own && (Writer.NeverSaid(own) || Writer.ByHeart(own))) return;
        if (follows != null && asking != null)
        {
            if (!follows.TryGetValue(asking, out var them)) follows[asking] = them = new(SymbolEqualityComparer.Default);
            them.Add(s);
        }
        if (seen.Add(s)) left.Enqueue(s);
    }

    public void Run() => RunUnless(() => false);

    public bool RunUnless(Func<bool> enough)
    {
        do
        {
            while (left.Count > 0)
            {
                if (enough()) return false;
                One(left.Dequeue());
            }
            foreach (var m in promised.ToArray())
                foreach (var t in types.ToArray())
                    foreach (var promise in t.TypeKind == TypeKind.Interface ? Enumerable.Empty<IMethodSymbol>() : t.AllInterfaces.Where(i => Same(i.OriginalDefinition, m.ContainingType.OriginalDefinition)).SelectMany(i => i.GetMembers(m.Name).OfType<IMethodSymbol>()).Where(o => Same(o.OriginalDefinition, m.OriginalDefinition)))
                    {
                        asking = null;
                        if (t.FindImplementationForInterfaceMember(promise) is not IMethodSymbol own) continue;
                        Answers(m, own, t);
                        if (own.ContainingType.TypeKind == TypeKind.Interface)
                        {
                            for (var up = t; up != null && Ours(up); up = up.BaseType)
                                if (up.GetMembers().OfType<IMethodSymbol>().FirstOrDefault(o => !o.IsStatic && Writer.MethodName(o) == Writer.MethodName(own)) is { } same) refused.Say(same, "the same name as a method its interface has of its own");
                            if (!lentBy.TryGetValue(t, out var lends)) lentBy[t] = lends = new(SymbolEqualityComparer.Default);
                            lends.Add(own.OriginalDefinition);
                            Add(own);
                            continue;
                        }
                        if (Writer.MethodName(own) != Writer.MethodName(m)) refused.Say(own, "an interface's method under another name");
                        Add(own.AssociatedSymbol ?? own);
                    }
            foreach (var t in types.ToArray())
                foreach (var own in t.GetMembers().OfType<IMethodSymbol>())
                    if (own.IsOverride && InPlaceOf(own).Any(open.Contains))
                    {
                        asking = null;
                        foreach (var first in InPlaceOf(own)) Answers(first, own, t);
                        Add(own.AssociatedSymbol ?? own);
                    }
        } while (left.Count > 0);
        foreach (var t in types) Hides(t);
        generics.Mixed(refused);
        for (int was = -1; was != changed.Count + changing.Count;)
        {
            was = changed.Count + changing.Count;
            foreach (var (owner, body) in bodies)
                foreach (var o in body.DescendantsAndSelf()) Changes(owner, o);
        }
        return true;
    }

    public static Dictionary<SyntaxTree, SemanticModel> ReadAhead(CSharpCompilation all, IEnumerable<SyntaxTree> trees) => trees.Distinct().AsParallel().Select(tree =>
    {
        var model = all.GetSemanticModel(tree);
        foreach (var n in tree.GetRoot().DescendantNodes())
            if (n is BaseMethodDeclarationSyntax or AccessorDeclarationSyntax or ArrowExpressionClauseSyntax { Parent: BasePropertyDeclarationSyntax } or EqualsValueClauseSyntax { Parent: PropertyDeclarationSyntax or VariableDeclaratorSyntax { Parent.Parent: FieldDeclarationSyntax } })
                foreach (var o in model.GetOperation(n)?.DescendantsAndSelf() ?? Enumerable.Empty<IOperation>()) _ = o.Type;
        return (tree, model);
    }).ToDictionary(p => p.tree, p => p.model);

    public SemanticModel Model(SyntaxTree tree) => models.TryGetValue(tree, out var m) ? m : models[tree] = all.GetSemanticModel(tree);

    static bool Same(ISymbol a, ISymbol b) => SymbolEqualityComparer.Default.Equals(a, b);

    public static IMethodSymbol First(IMethodSymbol m)
    {
        while (m.OverriddenMethod != null) m = m.OverriddenMethod;
        return m.OriginalDefinition;
    }

    void Answers(IMethodSymbol asked, IMethodSymbol own, INamedTypeSymbol by)
    {
        if (follows == null) return;
        if (!answers.TryGetValue(asked, out var them)) answers[asked] = them = new();
        them.Add((Generics.Defined(own.AssociatedSymbol ?? own), by));
        them.Add((Generics.Defined(own), by));
    }

    static IEnumerable<IMethodSymbol> InPlaceOf(IMethodSymbol m)
    {
        for (m = m.OverriddenMethod; m != null; m = m.OverriddenMethod) yield return m.OriginalDefinition;
    }

    public static IMethodSymbol Begins(INamedTypeSymbol t)
    {
        for (var up = t; up != null && Ours(up); up = up.BaseType)
            if (up.InstanceConstructors.FirstOrDefault(c => c.Parameters.Length == 0) is { IsImplicitlyDeclared: false } own) return own;
            else if (up.InstanceConstructors.All(c => c.Parameters.Length > 0)) return null;
        return null;
    }

    void Hides(INamedTypeSymbol t)
    {
        if (t.TypeKind != TypeKind.Class || t.BaseType == null || !Ours(t.BaseType)) return;
        static bool Named(ISymbol m) => !m.IsStatic && !m.IsImplicitlyDeclared && !m.IsOverride && m is IFieldSymbol or IPropertySymbol or IMethodSymbol { MethodKind: MethodKind.Ordinary } && !m.IsStatic && !m.IsOverride;
        static string Called(ISymbol m) => m is IMethodSymbol f ? Writer.MethodName(f) : m.Name;
        bool Here(ISymbol m) => seen.Contains(m) || m is IPropertySymbol p && (p.GetMethod != null && seen.Contains(p.GetMethod) || p.SetMethod != null && seen.Contains(p.SetMethod));
        var mine = t.GetMembers().Where(m => Named(m) && Here(m)).ToArray();
        if (mine.Length == 0) return;
        for (var up = t.BaseType; up != null && Ours(up); up = up.BaseType)
            foreach (var m in up.GetMembers().Where(m => !m.IsStatic && !m.IsImplicitlyDeclared && m is IFieldSymbol or IPropertySymbol or IMethodSymbol { MethodKind: MethodKind.Ordinary }))
                if (Here(m) && mine.FirstOrDefault(o => Called(o) == Called(m)) is { } same) refused.Say(same, $"the same name as {up.Name}'s own");
    }

    void Holds(ITypeSymbol t)
    {
        if (t is INamedTypeSymbol n && n.TypeKind is TypeKind.Class or TypeKind.Struct && !t.IsTupleType) Add(t);
        else if (t is INamedTypeSymbol { IsTupleType: true } tuple) foreach (var e in tuple.TupleElements) Holds(e.Type);
    }

    void One(ISymbol s)
    {
        asking = s;
        if (s.ContainingType is { } home) Holds(home);
        switch (s)
        {
            case INamedTypeSymbol t:
                if (t.IsRecord) refused.Say(t, "a record");
                if (t.BaseType != null && Ours(t.BaseType)) Holds(t.BaseType);
                if (t.BaseType != null && !Ours(t.BaseType) && t.BaseType.SpecialType is not (SpecialType.System_Object or SpecialType.System_ValueType)) refused.Say(t, $"built on {t.BaseType.ToDisplayString()}");
                if (t.StaticConstructors.FirstOrDefault(c => !c.IsImplicitlyDeclared) is { } begin)
                {
                    begins[t] = begin;
                    Read(begin, begin.DeclaringSyntaxReferences[0].GetSyntax());
                }
                if (t.TypeKind == TypeKind.Class && !t.IsStatic && !t.IsAbstract && Begins(t) is { } begins0) Add(begins0);
                types.Add(t);
                break;
            case IFieldSymbol f:
                if (f.IsConst || f.ContainingType.IsTupleType) return;
                if (f.IsStatic && f.ContainingType.IsGenericType && f.ContainingType.TypeParameters.Any(p => generics.Of(p).Length > 1)) refused.Say(f, "a generic's own static, one for each it is given");
                fields.Add(f);
                if (f.Type.IsValueType) Holds(f.Type);
                if (f.DeclaringSyntaxReferences[0].GetSyntax() is VariableDeclaratorSyntax { Initializer: { } first }) Read(f, first);
                break;
            case IPropertySymbol p:
                if (p.OverriddenProperty is { } was)
                {
                    if (!was.IsAbstract && (Auto(p) || Auto(was))) { refused.Say(p, "a kept property in place of another's"); return; }
                    if (p.GetMethod == null != (was.GetMethod == null) || p.SetMethod == null != (was.SetMethod == null)) { refused.Say(p, "half a property in place of another's"); return; }
                }
                if ((p.IsVirtual || p.IsAbstract || p.IsOverride) && p.ContainingType.TypeKind != TypeKind.Interface)
                    foreach (var half in new[] { p.GetMethod, p.SetMethod }) if (half != null) open.Add(First(half));
                if (p.IsAbstract && p.ContainingType.TypeKind != TypeKind.Interface) return;
                if (p.ContainingType.TypeKind != TypeKind.Interface && Auto(p))
                {
                    kept.Add(p);
                    if (p.Type.IsValueType) Holds(p.Type);
                    if (p.DeclaringSyntaxReferences[0].GetSyntax() is PropertyDeclarationSyntax { Initializer: { } first2 }) Read(p, first2);
                }
                else
                {
                    if (p.GetMethod != null) Add(p.GetMethod);
                    if (p.SetMethod != null) Add(p.SetMethod);
                }
                break;
            case IMethodSymbol m:
                if (m.AssociatedSymbol is IPropertySymbol own && Auto(own)) { Add(own); return; }
                if (m.ContainingType.TypeKind == TypeKind.Interface)
                {
                    if (m.IsStatic || m.ContainingType.IsGenericType && !m.IsAbstract) refused.Say(m, "an interface's method with a body");
                    promised.Add(m);
                    if (!m.IsAbstract && !m.IsStatic) Read(m, m.DeclaringSyntaxReferences[0].GetSyntax());
                    return;
                }
                if (m.IsAbstract || m.IsVirtual || m.IsOverride && m.ContainingType.IsReferenceType)
                {
                    var root = First(m);
                    if (!Ours(root) && !(root.ContainingType.SpecialType is SpecialType.System_Object or SpecialType.System_ValueType && root.Name is "ToString" or "Equals" or "GetHashCode")) { refused.Say(m, "a method of .NET's own in other words"); return; }
                    open.Add(Ours(root) ? root : m);
                    if (m.IsAbstract) return;
                }
                if (m.MethodKind == MethodKind.Constructor && m.ContainingType is { TypeKind: TypeKind.Class, BaseType: { } above } && Ours(above) && Begins(above) is { } before) Add(before);
                if (m.IsAsync) refused.Say(m, "async");
                if (m.RefKind == RefKind.Ref || m.RefKind == RefKind.RefReadOnly && !Writer.Lent(m.ReturnType)) { refused.Say(m, "a ref handed back"); return; }
                methods.Add(m);
                if (m.ReturnType.IsValueType) Holds(m.ReturnType);
                if (m.ToDisplayString() == Finder)
                {
                    Finds(m);
                    break;
                }
                Read(m, m.DeclaringSyntaxReferences[0].GetSyntax());
                break;
        }
    }

    public static bool Auto(IPropertySymbol p) => (p = p.OriginalDefinition).ContainingType.GetMembers().OfType<IFieldSymbol>().Any(f => SymbolEqualityComparer.Default.Equals(f.AssociatedSymbol, p));

    void Read(ISymbol owner, SyntaxNode at)
    {
        var body = Model(at.SyntaxTree).GetOperation(at);
        if (body == null) { refused.Say(at, "a body that says nothing"); return; }
        bodies[owner] = body;
        foreach (var o in body.DescendantsAndSelf()) Uses(o);
    }

    void Uses(IOperation o)
    {
        switch (o)
        {
            case IInvalidOperation: refused.Say(o.Syntax, "a name this compile does not know (Unity's own, or a file not given)"); break;
            case IInvocationOperation i:
                Add(i.TargetMethod);
                twins |= i.TargetMethod.Name == "MemberwiseClone";
                break;
            case IPropertyReferenceOperation p: Add(p.Property); break;
            case IFieldReferenceOperation f:
                Add(f.Field);
                if (f.Field.IsConst) asked.Add(f.Field);
                break;
            case IMethodReferenceOperation r: Add(r.Method); break;
            case IObjectCreationOperation c: Holds(c.Type); if (c.Constructor is { IsImplicitlyDeclared: false }) Add(c.Constructor); break;
            case IBinaryOperation b: Add(b.OperatorMethod); break;
            case IUnaryOperation u: Add(u.OperatorMethod); break;
            case ICompoundAssignmentOperation a: Add(a.OperatorMethod); break;
            case IConversionOperation v:
                Add(v.OperatorMethod);
                if ((v.IsTryCast || !v.IsImplicit) && v.OperatorMethod == null && v.Type is INamedTypeSymbol { IsValueType: false }) Questions(v.Type);
                break;
            case IDefaultValueOperation d: Holds(d.Type); break;
            case IIsTypeOperation t: Questions(t.TypeOperand); break;
            case ITypePatternOperation t: Questions(t.MatchedType); break;
            case IDeclarationPatternOperation d when d.MatchedType != null && !Same(d.InputType, d.MatchedType): Questions(d.MatchedType); break;
            case IRecursivePatternOperation r when !Same(r.InputType, r.MatchedType): Questions(r.MatchedType); break;
            case ICoalesceAssignmentOperation: break;
            case IVariableDeclaratorOperation l when l.Symbol.Type.IsValueType: Holds(l.Symbol.Type); break;
            case IArrayCreationOperation y when y.Type is IArrayTypeSymbol { ElementType: { IsValueType: true } e }: Holds(e); break;
        }
    }

    void Questions(ITypeSymbol t)
    {
        if (t is not INamedTypeSymbol n || !Ours(n) || n.TypeKind is TypeKind.Enum or TypeKind.Delegate || n.IsTupleType) return;
        questioned.Add(n);
        Holds(n);
    }

    void Changes(ISymbol owner, IOperation o)
    {
        switch (o)
        {
            case ISimpleAssignmentOperation a: Inside(owner, a.Target); break;
            case ICompoundAssignmentOperation a: Inside(owner, a.Target); break;
            case ICoalesceAssignmentOperation a: Inside(owner, a.Target); break;
            case IIncrementOrDecrementOperation a: Inside(owner, a.Target); break;
            case IDeconstructionAssignmentOperation d when d.Target is ITupleOperation t: foreach (var e in t.Elements) Inside(owner, e); break;
            case IArgumentOperation { Parameter.RefKind: RefKind.Out } a: Inside(owner, a.Value); break;
            case IArgumentOperation { Parameter.RefKind: RefKind.In } a when IsChanged(a.Value): changed.Add(a.Parameter); break;
            case IArgumentOperation { Parameter.RefKind: RefKind.Ref } a: Lends(owner, a.Value); break;
            case IVariableDeclaratorOperation { Symbol.IsRef: true, Initializer.Value: { } from } r:
                Lends(owner, from);
                changed.Add(r.Symbol);
                break;
            case IInvocationOperation i when i.Instance?.Type is { IsValueType: true } && changing.Contains(i.TargetMethod): Changed(owner, i.Instance); break;
        }
    }

    void Lends(ISymbol owner, IOperation from)
    {
        Inside(owner, from);
        Changed(owner, from);
        if (from is IArrayElementReferenceOperation e) lent.Add(all.CreateArrayTypeSymbol(e.Type));
        else if (from is IFieldReferenceOperation f) lent.Add(f.Field);
        else if (from is ILocalReferenceOperation l) lent.Add(l.Local);
        else if (from is IParameterReferenceOperation p) lent.Add(p.Parameter);
    }

    public bool IsLent(IOperation at) => at switch
    {
        IArrayElementReferenceOperation e => lent.Contains(all.CreateArrayTypeSymbol(e.Type)),
        IFieldReferenceOperation f => lent.Contains(f.Field),
        ILocalReferenceOperation l => l.Local.IsRef || lent.Contains(l.Local),
        IParameterReferenceOperation p => p.Parameter.RefKind == RefKind.Ref || lent.Contains(p.Parameter),
        _ => false,
    };

    void Inside(ISymbol owner, IOperation target)
    {
        if (target is IInstanceReferenceOperation) Changed(owner, target);
        else if (target is IMemberReferenceOperation { Instance: { Type.IsValueType: true } at } and not IPropertyReferenceOperation { Property.IsIndexer: true, Instance.Type.IsValueType: false }) Changed(owner, at);
    }

    void Changed(ISymbol owner, IOperation at)
    {
        switch (at)
        {
            case IInstanceReferenceOperation { ReferenceKind: InstanceReferenceKind.ContainingTypeInstance } when at.Type.IsValueType && owner is IMethodSymbol { MethodKind: not MethodKind.Constructor } m:
                changing.Add(m);
                changed.Add(at.Type);
                break;
            case ILocalReferenceOperation l: changed.Add(l.Local); break;
            case IParameterReferenceOperation p: changed.Add(p.Parameter); break;
            case IInvocationOperation { TargetMethod.ReturnsByRefReadonly: true } i: changed.Add(i.TargetMethod); break;
            case IFieldReferenceOperation f: changed.Add(f.Field.CorrespondingTupleField ?? f.Field); if (f.Instance is { Type.IsValueType: true }) Changed(owner, f.Instance); break;
            case IArrayElementReferenceOperation e: changed.Add(all.CreateArrayTypeSymbol(e.Type)); break;
        }
    }

    public bool RowChanged(ITypeSymbol of) => changed.Contains(all.CreateArrayTypeSymbol(of)) || of is ITypeParameterSymbol && generics.Of(of).Any(t => changed.Contains(all.CreateArrayTypeSymbol(t)));

    public bool ChangesItself(IMethodSymbol m) => changing.Contains(m);

    public bool IsChangedPart(IParameterSymbol p) => changed.Contains(p) && p.Type.IsValueType && p.Type.SpecialType == SpecialType.None;

    public bool IsChanged(IOperation at) => at switch
    {
        ILocalReferenceOperation l => changed.Contains(l.Local),
        IParameterReferenceOperation p => changed.Contains(p.Parameter),
        IFieldReferenceOperation f => changed.Contains(f.Field.CorrespondingTupleField ?? f.Field) || f.Instance is { Type.IsValueType: true } && IsChanged(f.Instance),
        IArrayElementReferenceOperation e => RowChanged(e.Type),
        IInstanceReferenceOperation i => changed.Contains(i.Type),
        IInvocationOperation { TargetMethod.ReturnsByRefReadonly: true } => true,
        IPropertyReferenceOperation { Property.IsIndexer: true, Instance: { } span } when Writer.IsSpan(span.Type) => true,
        IConversionOperation c => IsChanged(c.Operand),
        _ => false,
    };
}

public sealed class Refused
{
    public readonly List<(string at, string what)> all = new();
    public readonly List<SyntaxNode> places = new();
    readonly HashSet<(string, string)> had = new();

    public void Say(ISymbol s, string what) => Say(s.DeclaringSyntaxReferences[0].GetSyntax(), $"{what} ({s.Name})");

    public void Say(SyntaxNode at, string what)
    {
        var place = at.GetLocation().GetLineSpan();
        string where = $"{Path.GetFileName(place.Path)}:{place.StartLinePosition.Line + 1}";
        if (!had.Add((where, what))) return;
        all.Add((where, what));
        places.Add(at);
    }
}
