using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;

// Many files turned at once, so that what they share is read and written one time: which of them asks for something refused (each such file is turned by itself to be sure, and named with its first refusal), and which leans on the machine's own sine. With it "does every file on the list still run in the browser" is answered in seconds; no number is asked here, tools/crossing/ does that.
public sealed class Still
{
    public readonly Reached reached;
    public readonly Refused refused = new();
    public readonly string text;
    ILookup<SyntaxTree, ISymbol> homes;
    ILookup<ISymbol, int> where;
    HashSet<ISymbol> machine;

    public Still(CSharpCompilation all, IEnumerable<(INamedTypeSymbol type, string[] only)> asked, bool every = false)
    {
        var each = asked.ToArray();
        reached = new Reached(all, refused, Reached.ReadAhead(all, each.SelectMany(a => a.type.DeclaringSyntaxReferences).Select(r => r.SyntaxTree))) { follows = new(SymbolEqualityComparer.Default) };
        foreach (var (type, only) in each) reached.Ask(type, only, every);
        reached.Run();
        text = new Writer(reached, refused).Whole(each.Select(a => a.type).ToArray(), each.Select(a => a.only.Length > 0 ? $"{a.type.MetadataName}:{string.Join(",", a.only)}" : a.type.MetadataName).ToArray());
    }

    public static INamedTypeSymbol[] TypesOf(CSharpCompilation all, SyntaxTree tree)
    {
        var model = all.GetSemanticModel(tree);
        return tree.GetRoot().DescendantNodes(n => n is not TypeDeclarationSyntax).OfType<TypeDeclarationSyntax>().Select(d => (INamedTypeSymbol)model.GetDeclaredSymbol(d)).Where(t => t.TypeKind is TypeKind.Class or TypeKind.Struct).Distinct<INamedTypeSymbol>(SymbolEqualityComparer.Default).ToArray();
    }

    HashSet<ISymbol> AllAskedBy(INamedTypeSymbol[] types) => AllAskedBy(types.SelectMany(t => reached.roots[t]));

    public HashSet<ISymbol> AllAskedBy(IEnumerable<ISymbol> roots)
    {
        var all = new HashSet<ISymbol>(SymbolEqualityComparer.Default);
        var left = new Queue<ISymbol>();
        var waits = new List<(ISymbol own, INamedTypeSymbol by)>();
        void Adds(ISymbol s) { if (all.Add(s)) left.Enqueue(s); }
        foreach (var s in roots) Adds(Generics.Defined(s));
        while (left.Count > 0)
        {
            while (left.Count > 0)
            {
                var s = left.Dequeue();
                if (reached.follows.TryGetValue(s, out var them)) foreach (var t in them) Adds(t);
                if (reached.answers.TryGetValue(s, out var own)) waits.AddRange(own);
            }
            foreach (var (own, by) in waits) if (all.Contains(by)) Adds(own);
        }
        return all;
    }

    IEnumerable<ISymbol> At(SyntaxNode place)
    {
        homes ??= reached.bodies.Keys.Concat(reached.types).Concat(reached.follows.Values.SelectMany(v => v)).Distinct(SymbolEqualityComparer.Default).SelectMany(s => s.DeclaringSyntaxReferences.Select(r => (r.SyntaxTree, s))).ToLookup(p => p.SyntaxTree, p => p.s);
        var held = homes[place.SyntaxTree].Where(s => s.DeclaringSyntaxReferences.Any(r => r.SyntaxTree == place.SyntaxTree && r.Span.Contains(place.Span))).ToArray();
        var within = held.Where(s => s is not INamedTypeSymbol).ToArray();
        return within.Length > 0 ? within : held;
    }

    static bool ByWhatElseIsThere(string what) => what.Contains("generic") || what.StartsWith("statics that wait") || what.StartsWith("the same name");

    public (string sure, bool perhaps) Refused(HashSet<ISymbol> asked)
    {
        where ??= refused.places.SelectMany((p, k) => At(p).Select(s => (s, k))).ToLookup(p => p.s, p => p.k, SymbolEqualityComparer.Default);
        string sure = null;
        bool perhaps = false;
        foreach (var by in where)
            if (asked.Contains(by.Key)) foreach (int k in by) if (ByWhatElseIsThere(refused.all[k].what)) perhaps = true; else sure ??= $"{refused.all[k].at} {refused.all[k].what}";
        return (sure, perhaps);
    }

    static bool OfTheMachine(IOperation o) => (o as IInvocationOperation)?.TargetMethod is { ContainingType: { Name: "Math" or "MathF", ContainingNamespace.Name: "System" }, Name: "Sin" or "Cos" or "Tan" or "Asin" or "Acos" or "Atan" or "Atan2" or "Exp" or "Pow" or "Log" or "Log10" or "Log2" or "Sinh" or "Cosh" or "Tanh" }
        || o is IMethodReferenceOperation { Method.ContainingType: { Name: "Math" or "MathF", ContainingNamespace.Name: "System" } };

    public bool LeansOnTheMachine(HashSet<ISymbol> asked) => (machine ??= reached.bodies.Where(b => b.Value.DescendantsAndSelf().Any(OfTheMachine)).Select(b => b.Key).ToHashSet<ISymbol>(SymbolEqualityComparer.Default)).Overlaps(asked);

    public static Dictionary<string, string> Fallen(CSharpCompilation all, (string name, INamedTypeSymbol[] types)[] files, Func<INamedTypeSymbol[], string> alone)
    {
        var whole = new Still(all, files.SelectMany(f => f.types).Select(t => (t, Array.Empty<string>())));
        if (whole.refused.all.Count == 0) return new();
        whole.Refused(new());
        var each = files.AsParallel().Select(f => (f.name, f.types, by: whole.Refused(whole.AllAskedBy(f.types)))).ToArray();
        return each.AsParallel().Select(f => (f.name, wrong: f.by.sure ?? (f.by.perhaps ? alone(f.types) : null))).Where(f => f.wrong != null).ToDictionary(f => f.name, f => f.wrong);
    }

    public static Dictionary<string, bool> MembersIn(CSharpCompilation all, HashSet<string> files) => Members(all, files).GroupBy(m => m.name).ToDictionary(g => g.Key, g => g.Any(m => m.refused));

    public static Dictionary<string, string> RefusedIn(CSharpCompilation all, HashSet<string> files) => Members(all, files).Where(m => m.refused).GroupBy(m => m.name).ToDictionary(g => g.Key, g => g.First().file);

    static IEnumerable<(string name, string file, bool refused)> Members(CSharpCompilation all, HashSet<string> files)
    {
        var types = all.SyntaxTrees.Where(t => files.Contains(t.FilePath)).SelectMany(t => t.GetRoot().DescendantNodes().OfType<TypeDeclarationSyntax>().Select(d => (INamedTypeSymbol)all.GetSemanticModel(t).GetDeclaredSymbol(d))).Distinct<INamedTypeSymbol>(SymbolEqualityComparer.Default).Where(t => !Reached.Queue(t)).ToArray();
        var whole = new Still(all, types.Select(t => (t, Array.Empty<string>())), true);
        if (whole.refused.all.Count == 0) return types.SelectMany(t => whole.reached.roots[t].Select(m => (Named(m), FileOf(m), false)));
        return types.SelectMany(t => whole.reached.roots[t]).Select(m => (Named(m), FileOf(m), whole.Refused(whole.AllAskedBy(new[] { m })) is var r && (r.sure != null || r.perhaps)));
    }

    static string Named(ISymbol m) => $"{m.Kind} {m.ToDisplayString()}";

    static string FileOf(ISymbol m) => m.DeclaringSyntaxReferences[0].SyntaxTree.FilePath;

    public static string Alone(CSharpCompilation all, INamedTypeSymbol[] types)
    {
        var refused = new Refused();
        try
        {
            var reached = new Reached(all, refused);
            foreach (var t in types) reached.Ask(t, Array.Empty<string>());
            if (!reached.RunUnless(() => refused.all.Count > 0)) return Said(refused);
            new Writer(reached, refused).Whole(types, types.Select(t => t.MetadataName).ToArray());
        }
        catch (Exception e) { return "the turner fell over: " + e.Message.Split('\n')[0]; }
        return refused.all.Count == 0 ? null : Said(refused);
    }

    static string Said(Refused r) => $"{r.all[0].at} {r.all[0].what}";
}
