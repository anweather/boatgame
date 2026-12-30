using System.Text;
using System.Text.RegularExpressions;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;

// Writes what was reached as JavaScript: a struct or a class as a class, a static method as a function, every float sum rounded as the game rounds it (Math.fround), whole numbers held to 32 bits. The types asked for are handed out by name.
public sealed partial class Writer
{
    readonly Reached reached;
    ILookup<ISymbol, IMethodSymbol> methodsOf;
    ILookup<ISymbol, IFieldSymbol> fieldsOf;
    ILookup<ISymbol, IPropertySymbol> keptOf;
    readonly Refused refused;
    readonly StringBuilder into = new();
    readonly Stack<List<string>> temps = new();
    int temp;
    readonly HashSet<ISymbol> handed;

    public Writer(Reached reached, Refused refused) => (this.reached, this.refused, Row.Now, handed) = (reached, refused, reached, reached.roots.Values.SelectMany(r => r).ToHashSet<ISymbol>(SymbolEqualityComparer.Default));

    static readonly HashSet<string> taken = new("let function delete export import with yield await var arguments eval typeof super debugger instanceof package implements extends of async enum void Math Map Set Array Number String Object Error Infinity NaN undefined window document".Split(' '));

    public static bool Shortly;

    static readonly Dictionary<string, string> shorts = new();

    static string Local(string name)
    {
        if (!Shortly) return taken.Contains(name) ? name + "_" : name;
        if (shorts.TryGetValue(name, out var had)) return had;
        const string all = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ";
        int n = shorts.Count;
        string made = n < all.Length ? all[n].ToString() : $"{all[n / all.Length - 1]}{all[n % all.Length]}";
        return shorts[name] = made is "do" or "if" or "in" or "of" or "as" ? made + "_" : made;
    }

    static string TypeName(INamedTypeSymbol t) => (t.ContainingType == null ? "" : TypeName(t.ContainingType) + "_") + t.Name + (t.Arity == 0 ? "" : "_of" + t.Arity);

    static string Short(ITypeSymbol t, bool whole = false) => t switch
    {
        IArrayTypeSymbol a => Short(a.ElementType, whole) + "s",
        INamedTypeSymbol { TypeArguments.Length: > 0 } g => g.Name + "Of" + string.Concat(g.TypeArguments.Select(a => Short(a, whole))),
        INamedTypeSymbol n when whole => TypeName(n),
        _ => t.Name,
    };

    static string Takes(IMethodSymbol m, bool whole) => string.Concat(m.Parameters.Select(p => "_" + Short(p.Type, whole)));

    static string Kinds(IMethodSymbol m)
    {
        var others = new List<IMethodSymbol>();
        for (var t = m.ContainingType; t != null && Reached.Ours(t); t = m.MethodKind == MethodKind.Constructor || m.IsStatic ? null : t.BaseType) others.AddRange(t.GetMembers(m.Name).OfType<IMethodSymbol>().Where(o => !o.IsImplicitlyDeclared && !(o.IsOverride && !t.IsValueType)));
        if (others.Count <= 1) return "";
        bool alike = m.MethodKind != MethodKind.Conversion && others.Any(o => !Same(o, m) && o.Arity == m.Arity && Takes(o, false) == Takes(m, false) && Takes(o, true) != Takes(m, true));
        return Takes(m, alike) + (m.Arity == 0 ? "" : "_of" + m.Arity) + (m.MethodKind == MethodKind.Conversion ? "_to_" + Short(m.ReturnType) : "");
    }

    public static string MethodName(IMethodSymbol m) => (m = m.OriginalDefinition).MethodKind == MethodKind.Constructor ? "$new" + Kinds(m) : (m.IsStatic ? TypeName(m.ContainingType) + "_" : "") + m.Name + Kinds(m.IsOverride && Reached.Ours(Reached.First(m)) ? Reached.First(m) : m);

    static string StaticField(ISymbol f) => TypeName(f.ContainingType) + "_" + f.Name;

    static IEnumerable<T> InOrder<T>(IEnumerable<T> all) where T : ISymbol => all.OrderBy(s => s.ToDisplayString(), StringComparer.Ordinal);

    public string Whole(INamedTypeSymbol[] asked, string[] said)
    {
        shorts.Clear();
        methodsOf = reached.methods.ToLookup(m => (ISymbol)m.ContainingType, Generics.ByDefinition.Same);
        fieldsOf = reached.fields.ToLookup(f => (ISymbol)f.ContainingType, Generics.ByDefinition.Same);
        keptOf = reached.kept.ToLookup(p => (ISymbol)p.ContainingType, Generics.ByDefinition.Same);
        var classes = new List<INamedTypeSymbol>();
        var had = new HashSet<INamedTypeSymbol>(SymbolEqualityComparer.Default);
        void Class(INamedTypeSymbol t)
        {
            if (!had.Add(t)) return;
            if (t.BaseType != null && Reached.Ours(t.BaseType)) Class(t.BaseType.OriginalDefinition);
            classes.Add(t);
        }
        foreach (var t in InOrder(reached.types)) if (!t.IsStatic && t.TypeKind != TypeKind.Interface) Class(t);
        foreach (var t in classes) Body(t);
        foreach (var m in InOrder(reached.methods.Where(m => m.IsStatic))) Function("function " + MethodName(m), m, "");
        Statics();
        for (int i = 0; i < asked.Length; i++) Handed(asked[i], said[i].Contains(':') ? said[i].Split(':')[1].Split(',') : null);
        foreach (var t in InOrder(reached.types)) if (!t.IsStatic && t.TypeKind != TypeKind.Interface && !handed.Contains(t)) Handed(t, null);
        if (!Shortly) into.Append($"export const $classes = {{ {string.Join(", ", classes.Select(TypeName))} }};\n");
        string text = string.Concat(named.Values) + into;
        return Needed(text) + text;
    }

    static string Needed(string text)
    {
        using var said = new StreamReader(typeof(Writer).Assembly.GetManifestResourceStream("runtime.js"));
        using var waves = new StreamReader(typeof(Writer).Assembly.GetManifestResourceStream("waves.js"));
        var parts = Regex.Split(waves.ReadToEnd().Trim() + "\n" + said.ReadToEnd().Trim(), @"\n+(?=(?:const|class) \$)").Select(p => (name: Regex.Match(p, @"\$\w+").Value, text: p)).ToArray();
        var wanted = new HashSet<string>();
        void Read(string from)
        {
            foreach (var p in parts) if (!wanted.Contains(p.name) && Regex.IsMatch(from, Regex.Escape(p.name) + @"(?!\w)") && wanted.Add(p.name)) Read(p.text);
        }
        Read(text);
        return string.Concat(parts.Where(p => wanted.Contains(p.name)).Select(p => p.text + "\n"));
    }

    void Handed(INamedTypeSymbol t, string[] only)
    {
        var parts = new List<string>();
        foreach (var f in t.GetMembers().OfType<IFieldSymbol>())
            if (f.IsConst && f.DeclaredAccessibility == Accessibility.Public && (only == null || only.Contains(f.Name)) && !NotHeld(f.Type)) parts.Add($"{f.Name}: {Constant(f.ConstantValue, f.Type, f.DeclaringSyntaxReferences[0].GetSyntax())}");
        foreach (var f in fieldsOf[t])
            if (f.IsStatic && f.DeclaredAccessibility == Accessibility.Public) parts.Add($"get {f.Name}() {{ return {StaticField(f)}; }}");
        foreach (var p in keptOf[t])
            if (p.IsStatic) parts.Add($"get {p.Name}() {{ return {StaticField(p)}; }}");
        foreach (var m in methodsOf[t])
        {
            if ((m.MethodKind == MethodKind.Constructor ? m.DeclaredAccessibility : (m.AssociatedSymbol ?? m).DeclaredAccessibility) != Accessibility.Public) continue;
            if (only != null && !only.Contains(m.MethodKind == MethodKind.Constructor ? "new" + m.Parameters.Length : (m.AssociatedSymbol ?? m).Name)) continue;
            if (m.MethodKind == MethodKind.Constructor) parts.Add($"make{Kinds(m)}: (...a) => new {TypeName(t)}().{MethodName(m)}(...a)");
            else if (m.MethodKind == MethodKind.PropertyGet && m.IsStatic) parts.Add($"get {m.AssociatedSymbol.Name}() {{ return {MethodName(m)}(); }}");
            else if (m.IsStatic && m.MethodKind == MethodKind.Ordinary) parts.Add($"{m.Name + Kinds(m)}: {MethodName(m)}");
        }
        if (!t.IsStatic) parts.Add($"fresh: () => new {TypeName(t)}()");
        into.Append($"export const {TypeName(t)}$ = {{ {string.Join(", ", parts)} }};\n");
    }

    static bool NotHeld(ITypeSymbol t) => t.SpecialType is SpecialType.System_Decimal;

    static bool Same(ISymbol a, ISymbol b) => Generics.ByDefinition.Same.Equals(a, b);

    void Body(INamedTypeSymbol t)
    {
        string name = TypeName(t), up = t.BaseType != null && Reached.Ours(t.BaseType) ? TypeName(t.BaseType) : null;
        var held = InOrder(fieldsOf[t].Where(f => !f.IsStatic).Cast<ISymbol>().Concat(keptOf[t].Where(p => !p.IsStatic))).ToArray();
        into.Append($"class {name}{(up == null ? "" : " extends " + up)} {{\n");
        temps.Push(new());
        var first = new StringBuilder();
        foreach (var f in held)
        {
            var type = f is IFieldSymbol a ? a.Type : ((IPropertySymbol)f).Type;
            first.Append($"this.{f.Name} = {(reached.bodies.TryGetValue(f, out var body) ? Value(((ISymbolInitializerOperation)body).Value, f) : Default(type, f.DeclaringSyntaxReferences[0].GetSyntax()))}; ");
        }
        if (Flat(t) is { } flat)
        {
            into.Append($"  constructor({string.Join(", ", flat.Select(n => n + " = 0"))}) {{ {string.Concat(flat.Select(n => $"this.{n} = {n}; "))}}}\n");
            into.Append($"  $copy() {{ return new {name}({string.Join(", ", flat.Select(n => "this." + n))}); }}\n  $set(o) {{ {string.Concat(flat.Select(n => $"this.{n} = o.{n}; "))}}}\n");
            temps.Pop();
        }
        else into.Append($"  constructor() {{ {(up == null ? "" : "super(); ")}{Temps(temps.Pop())}{first}}}\n");
        if (t.IsValueType && Flat(t) == null)
        {
            string Each(string from, string o) => string.Concat(held.Select(f => $"{o}.{f.Name} = {(Plain(f is IFieldSymbol a ? a.Type : ((IPropertySymbol)f).Type) ? $"{from}.{f.Name}" : $"$copy({from}.{f.Name})")}; "));
            into.Append($"  $copy() {{ const o = new {name}(); {Each("this", "o")}return o; }}\n  $set(o) {{ {Each("o", "this")}}}\n");
        }
        if (reached.twins && !t.IsValueType) into.Append($"  $twin() {{ const o = {(up == null ? "Object.assign(Object.create(Object.getPrototypeOf(this)), this)" : "super.$twin()")}; {string.Concat(held.Where(f => !Plain(f is IFieldSymbol a ? a.Type : ((IPropertySymbol)f).Type)).Select(f => $"o.{f.Name} = $copy(this.{f.Name}); "))}return o; }}\n");
        foreach (var asked in InOrder(reached.questioned.Where(q => q.TypeKind == TypeKind.Interface && t.AllInterfaces.Contains(q, SymbolEqualityComparer.Default)))) into.Append($"  get $is_{TypeName(asked)}() {{ return true; }}\n");
        foreach (var m in InOrder(methodsOf[t].Where(m => !m.IsStatic).Concat(reached.lentBy.TryGetValue(t, out var lent) ? lent : Enumerable.Empty<IMethodSymbol>())))
        {
            bool whole = m.AssociatedSymbol is IPropertySymbol { IsIndexer: false };
            if (m.MethodKind == MethodKind.Constructor) Function("  " + MethodName(m), m, "return this; ");
            else if (whole) Function($"  {(m.MethodKind == MethodKind.PropertyGet ? "get" : "set")} {m.AssociatedSymbol.Name}", m, "");
            else Function("  " + MethodName(m), m, "");
        }
        into.Append("}\n");
    }

    static bool Plain(ITypeSymbol t) => t is ITypeParameterSymbol ? Generics.Now.Of(t) is { Length: > 0 } all && all.All(Plain) : !t.IsValueType || IsSpan(t) || Spans(t) != null || t.SpecialType != SpecialType.None || t.TypeKind == TypeKind.Enum || t is INamedTypeSymbol { OriginalDefinition.SpecialType: SpecialType.System_Nullable_T } n && Plain(n.TypeArguments[0]);

    public static bool Lent(ITypeSymbol t) => t is { IsValueType: true, IsTupleType: false } && !Plain(t) && Reached.Ours(t);

    static string Temps(List<string> all) => all.Count == 0 ? "" : $"let {string.Join(", ", all)}; ";

    string Temp()
    {
        string t = "$" + ++temp;
        temps.Peek().Add(t);
        return t;
    }

    string Parameters(IEnumerable<IParameterSymbol> all) => string.Join(", ", all.Select(p => p.IsDiscard ? $"_${p.Ordinal}" : Local(p.Name)));

    string Taken(IMethodSymbol m) => handed.Contains(m) ? string.Join(", ", m.Parameters.Select(p => $"{Parameters(new[] { p })}{(p.HasExplicitDefaultValue ? $" = {Constant(p.ExplicitDefaultValue, p.Type, p.DeclaringSyntaxReferences[0].GetSyntax())}" : "")}")) : Parameters(m.Parameters);

    string Copied(IEnumerable<IParameterSymbol> all) => string.Concat(all.Where(p => p.RefKind == RefKind.None && reached.changed.Contains(p) && !Plain(p.Type)).Select(p => $"{Local(p.Name)} = $copy({Local(p.Name)}); "));

    void Function(string head, IMethodSymbol m, string end)
    {
        if (m.ToDisplayString() == Reached.Finder) into.Append($"{head}() {{ return [{string.Join(", ", InOrder(reached.found).Select(t => $"new {TypeName(t)}(){(Reached.Begins(t) is { } own ? $".{MethodName(own)}()" : "")}"))}]; }}\n");
        if (!reached.bodies.TryGetValue(m, out var body)) return;
        if (Loose(m))
        {
            into.Append($"{head}({Taken(m)}) {{ {Shim(m)}}}\n");
            Written(head.StartsWith("function ") ? "function " + LooseName(m) : "  " + LooseName(m), m, end, body, true);
        }
        else Written(head, m, end, body, false);
    }

    void Written(string head, IMethodSymbol m, string end, IOperation body, bool loose)
    {
        temp = 0;
        Spread(body);
        string opens = "", given = loose ? LooseHead(m, out opens) : Taken(m);
        within = loose && Flat(m.ReturnType) != null ? m : null;
        temps.Push(new());
        string before = "", inside = "";
        switch (body)
        {
            case IMethodBodyOperation b: inside = Statement(b.BlockBody ?? b.ExpressionBody); break;
            case IConstructorBodyOperation c:
                if (c.Initializer is IExpressionStatementOperation { Operation: IInvocationOperation { TargetMethod: { IsImplicitlyDeclared: false } first } } && Reached.Ours(first)) before = Statement(c.Initializer);
                else if (c.Initializer is null or IExpressionStatementOperation { IsImplicit: true } && m.ContainingType.BaseType is { } up && Reached.Ours(up) && Reached.Begins(up) is { } begins) before = $"super.{MethodName(begins)}();\n";
                inside = Statement(c.BlockBody ?? c.ExpressionBody);
                break;
            case IBlockOperation b: inside = Statement(b); break;
            default: refused.Say(m, $"a body of the kind {body.Kind}"); break;
        }
        if (quick.TryGetValue(m.ToDisplayString().Split('(')[0], out var known)) before = $"const $quick = {known.by}(this, {Parameters(m.Parameters)}, {known.more}); if ($quick !== undefined) return $quick; {before}";
        within = null;
        if (Yields(body))
        {
            string named = Parameters(m.Parameters), own = Temps(temps.Pop());
            if (m.ReturnType.OriginalDefinition.SpecialType != SpecialType.System_Collections_Generic_IEnumerable_T || m.Parameters.Any(p => p.RefKind != RefKind.None)) refused.Say(m, "a yield that hands back a walker");
            into.Append($"{head}({given}) {{ return $seq((function* ({named}) {{ {Copied(m.Parameters)}{own}{inside}}}).bind({(m.IsStatic ? "null" : "this")}{(named == "" ? "" : ", " + named)})); }}\n");
            return;
        }
        into.Append($"{head}({given}) {{ {opens}{(loose ? "" : Copied(m.Parameters))}{Temps(temps.Pop())}{before}{inside}{end}}}\n");
    }

    void Statics()
    {
        temp = 0;
        var all = reached.fields.Where(f => f.IsStatic).Cast<ISymbol>().Concat(reached.kept.Where(p => p.IsStatic)).ToArray();
        var done = new HashSet<ISymbol>(SymbolEqualityComparer.Default);
        var doing = new HashSet<ISymbol>(SymbolEqualityComparer.Default);
        IEnumerable<ISymbol> Touched(IOperation body, HashSet<ISymbol> had)
        {
            foreach (var o in body.DescendantsAndSelf())
            {
                if (o is IFieldReferenceOperation { Field: { IsStatic: true, IsConst: false } f } && Reached.Ours(f)) yield return f.ContainingType;
                ISymbol goes = o switch { IInvocationOperation i => i.TargetMethod, IObjectCreationOperation c => c.Constructor, IBinaryOperation b => b.OperatorMethod, IPropertyReferenceOperation p => p.Property.GetMethod, IMethodReferenceOperation r => r.Method, _ => null };
                if (o is IPropertyReferenceOperation { Property.IsStatic: true } q && Reached.Ours(q.Property) && Reached.Auto(q.Property)) yield return q.Property.ContainingType;
                if (goes != null && had.Add(goes) && reached.bodies.TryGetValue(goes, out var next)) foreach (var t in Touched(next, had)) yield return t;
            }
        }
        void Type(ISymbol t)
        {
            if (done.Contains(t)) return;
            if (!doing.Add(t)) { refused.Say(t, "statics that wait for each other"); return; }
            var mine = all.Where(f => Same(f.ContainingType, t)).OrderBy(f => f.DeclaringSyntaxReferences[0].SyntaxTree.FilePath, StringComparer.Ordinal).ThenBy(f => f.DeclaringSyntaxReferences[0].Span.Start).ToArray();
            var begin = reached.begins.GetValueOrDefault((INamedTypeSymbol)t);
            foreach (var f in begin == null ? mine : mine.Append(begin)) if (reached.bodies.TryGetValue(f, out var body)) foreach (var o in Touched(body, new(SymbolEqualityComparer.Default)).ToArray()) if (!Same(o, t)) Type(o);
            foreach (var f in mine)
            {
                temps.Push(new());
                var type = f is IFieldSymbol a ? a.Type : ((IPropertySymbol)f).Type;
                string value = reached.bodies.TryGetValue(f, out var body) ? Value(((ISymbolInitializerOperation)body).Value, f) : Default(type, f.DeclaringSyntaxReferences[0].GetSyntax());
                into.Append($"{Temps(temps.Pop())}let {StaticField(f)} = {value};\n");
            }
            if (begin != null)
            {
                temps.Push(new());
                string inside = Statement(((IConstructorBodyOperation)reached.bodies[begin]).BlockBody ?? ((IConstructorBodyOperation)reached.bodies[begin]).ExpressionBody);
                into.Append($"{{ {Temps(temps.Pop())}{inside}}}\n");
            }
            done.Add(t);
        }
        foreach (var f in InOrder(all)) Type(f.ContainingType);
        foreach (var t in InOrder(reached.begins.Keys)) Type(t);
    }

    string Say(IOperation o, string what)
    {
        refused.Say(o.Syntax, what);
        return "null";
    }
}
