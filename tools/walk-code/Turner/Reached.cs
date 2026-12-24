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
    public readonly HashSet<ISymbol> changed = new(SymbolEqualityComparer.Default);
    readonly HashSet<ISymbol> seen = new(SymbolEqualityComparer.Default), changing = new(SymbolEqualityComparer.Default);
    readonly Dictionary<SyntaxTree, SemanticModel> models = new();
    readonly Queue<ISymbol> left = new();
    readonly HashSet<IMethodSymbol> promised = new(SymbolEqualityComparer.Default);
    public readonly HashSet<ISymbol> lent = new(SymbolEqualityComparer.Default);
    public readonly Dictionary<INamedTypeSymbol, IMethodSymbol> begins = new(SymbolEqualityComparer.Default);

    public Reached(CSharpCompilation all, Refused refused) => (this.all, this.refused) = (all, refused);

    public static bool Ours(ISymbol s) => s != null && s.OriginalDefinition.DeclaringSyntaxReferences.Length > 0;

    public void Ask(INamedTypeSymbol type, string[] only)
    {
        foreach (string name in only) if (!name.StartsWith("new") && type.GetMembers(name).Length == 0) throw new Exception($"{type.Name} has no {name}");
        foreach (var m in type.GetMembers())
        {
            if (only.Length > 0 && !only.Contains(m.Name) && !(m is IMethodSymbol { MethodKind: MethodKind.Constructor } c && only.Contains("new" + c.Parameters.Length))) continue;
            if (m.DeclaredAccessibility != Accessibility.Public || m.IsImplicitlyDeclared) continue;
            if (m is IMethodSymbol { MethodKind: MethodKind.Ordinary or MethodKind.Constructor } or IPropertySymbol or IFieldSymbol) Add(m);
        }
        Add(type);
    }

    public void Add(ISymbol s)
    {
        if (!Ours(s)) return;
        if (s is IMethodSymbol { MethodKind: MethodKind.LocalFunction or MethodKind.AnonymousFunction or MethodKind.DelegateInvoke }) return;
        if (s is IMethodSymbol own && (Writer.NeverSaid(own) || Writer.ByHeart(own))) return;
        if (seen.Add(s)) left.Enqueue(s);
    }

    public void Run()
    {
        do
        {
            while (left.Count > 0) One(left.Dequeue());
            foreach (var m in promised)
                foreach (var t in types.ToArray())
                    if (t.TypeKind != TypeKind.Interface && t.FindImplementationForInterfaceMember(m) is IMethodSymbol own)
                    {
                        if (Writer.MethodName(own) != Writer.MethodName(m)) refused.Say(own, "an interface's method under another name");
                        Add(own.AssociatedSymbol ?? own);
                    }
        } while (left.Count > 0);
        for (int was = -1; was != changed.Count + changing.Count;)
        {
            was = changed.Count + changing.Count;
            foreach (var (owner, body) in bodies)
                foreach (var o in body.DescendantsAndSelf()) Changes(owner, o);
        }
    }

    public SemanticModel Model(SyntaxTree tree) => models.TryGetValue(tree, out var m) ? m : models[tree] = all.GetSemanticModel(tree);

    void Holds(ITypeSymbol t)
    {
        if (t is INamedTypeSymbol n && n.TypeKind is TypeKind.Class or TypeKind.Struct && !t.IsTupleType) Add(t);
        else if (t is INamedTypeSymbol { IsTupleType: true } tuple) foreach (var e in tuple.TupleElements) Holds(e.Type);
    }

    void One(ISymbol s)
    {
        if (s is INamedTypeSymbol { IsGenericType: true } || s is IMethodSymbol { IsGenericMethod: true }) { refused.Say(s, "a generic of its own"); return; }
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
                types.Add(t);
                break;
            case IFieldSymbol f:
                if (f.IsConst || f.ContainingType.IsTupleType) return;
                fields.Add(f);
                if (f.Type.IsValueType) Holds(f.Type);
                if (f.DeclaringSyntaxReferences[0].GetSyntax() is VariableDeclaratorSyntax { Initializer: { } first }) Read(f, first);
                break;
            case IPropertySymbol p:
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
                    if (m.IsStatic || !m.IsAbstract) refused.Say(m, "an interface's method with a body");
                    promised.Add(m);
                    return;
                }
                if (m.IsAbstract || m.IsVirtual || m.IsOverride && m.ContainingType.IsReferenceType) { refused.Say(m, "a virtual or abstract method"); return; }
                if (m.IsAsync) refused.Say(m, "async");
                if (m.RefKind == RefKind.Ref || m.RefKind == RefKind.RefReadOnly && !Writer.Lent(m.ReturnType)) { refused.Say(m, "a ref handed back"); return; }
                methods.Add(m);
                if (m.ReturnType.IsValueType) Holds(m.ReturnType);
                Read(m, m.DeclaringSyntaxReferences[0].GetSyntax());
                break;
        }
    }

    public static bool Auto(IPropertySymbol p) => p.ContainingType.GetMembers().OfType<IFieldSymbol>().Any(f => SymbolEqualityComparer.Default.Equals(f.AssociatedSymbol, p));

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
            case IInvocationOperation i: Add(i.TargetMethod); break;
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
            case IConversionOperation v: Add(v.OperatorMethod); break;
            case IDefaultValueOperation d: Holds(d.Type); break;
            case ICoalesceAssignmentOperation: break;
            case IVariableDeclaratorOperation l when l.Symbol.Type.IsValueType: Holds(l.Symbol.Type); break;
            case IArrayCreationOperation y when y.Type is IArrayTypeSymbol { ElementType: { IsValueType: true } e }: Holds(e); break;
        }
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

    public bool ChangesItself(IMethodSymbol m) => changing.Contains(m);

    public bool IsChangedPart(IParameterSymbol p) => changed.Contains(p) && p.Type.IsValueType && p.Type.SpecialType == SpecialType.None;

    public bool IsChanged(IOperation at) => at switch
    {
        ILocalReferenceOperation l => changed.Contains(l.Local),
        IParameterReferenceOperation p => changed.Contains(p.Parameter),
        IFieldReferenceOperation f => changed.Contains(f.Field.CorrespondingTupleField ?? f.Field) || f.Instance is { Type.IsValueType: true } && IsChanged(f.Instance),
        IArrayElementReferenceOperation e => changed.Contains(all.CreateArrayTypeSymbol(e.Type)),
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
    readonly HashSet<(string, string)> had = new();

    public void Say(ISymbol s, string what) => Say(s.DeclaringSyntaxReferences[0].GetSyntax(), $"{what} ({s.Name})");

    public void Say(SyntaxNode at, string what)
    {
        var place = at.GetLocation().GetLineSpan();
        string where = $"{Path.GetFileName(place.Path)}:{place.StartLinePosition.Line + 1}";
        if (had.Add((where, what))) all.Add((where, what));
    }
}
