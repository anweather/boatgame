// The process that reads the health of the code from the compiler's own understanding (tools/work/health-slow.mjs): the web of types, the circles in it, classes that do several jobs, copied code, methods hard to follow, what is made or looked up every frame, what the game throws away as it is played (Litter.cs), and tests that assert nothing.
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

static class Health
{
    sealed class Asked { public string[] calls { get; set; } public Dictionary<string, string> modules { get; set; } public string[] tests { get; set; } }
    sealed class Edge { public int Uses; public string Path; public int Line; public string Names; }
    sealed class Spot { public string What, Kind, Path; public int Line; }
    sealed class Method { public string Name, Path; public int Line; public bool Root; public List<(string to, bool steady)> Calls = new(); public List<Spot> Spots = new(); }

    const int Window = 50, LeastCopied = 100, LeastLines = 10, Deepest = 6;
    static readonly ConcurrentDictionary<string, string> Homes = new(), TypeNames = new();
    static readonly ConcurrentDictionary<(string from, string to), Edge> Web = new();
    static readonly ConcurrentDictionary<string, Method> Methods = new();
    static readonly ConcurrentBag<object> Jobs = new(), Hard = new();
    static readonly ConcurrentDictionary<string, byte> Read = new();
    static readonly ConcurrentDictionary<string, Lazy<SourceText>> Texts = new();
    static readonly ConcurrentDictionary<string, Lazy<MetadataReference>> References = new();
    static Dictionary<string, string> modules;

    static readonly HashSet<string> EveryFrame = new("Update LateUpdate FixedUpdate OnGUI OnRenderObject OnPreRender OnPostRender".Split(' '));
    static readonly HashSet<string> Joining = new("Awake Start OnEnable OnDisable OnDestroy Update LateUpdate FixedUpdate OnGUI OnValidate Reset OnNetworkSpawn OnNetworkDespawn Dispose ToString".Split(' '));
    static readonly HashSet<string> LookedUp = new("Find FindWithTag FindGameObjectWithTag FindObjectOfType FindFirstObjectByType FindAnyObjectByType FindObjectsByType FindObjectsOfType GetComponent GetComponentInChildren GetComponentInParent Load LoadAll PropertyToID RecalculateNormals RecalculateTangents".Split(' '));
    static readonly HashSet<string> FreshArrays = new("GetComponents GetComponentsInChildren GetComponentsInParent FindObjectsByType FindObjectsOfType FindGameObjectsWithTag".Split(' '));
    static readonly HashSet<string> FreshReads = new("vertices normals triangles uv uv2 colors colors32 tangents material materials sharedMaterials name tag touches".Split(' '));

    internal static string Key(ISymbol symbol)
    {
        symbol = symbol.OriginalDefinition;
        if (symbol is IMethodSymbol { ReducedFrom: { } full }) symbol = full.OriginalDefinition;
        return symbol.GetDocumentationCommentId();
    }

    static INamedTypeSymbol Outermost(INamedTypeSymbol type)
    {
        while (type?.ContainingType != null) type = type.ContainingType;
        return type?.OriginalDefinition;
    }

    static bool OfUnity(ITypeSymbol type)
    {
        for (var t = type; t != null; t = t.BaseType) if (t.Name == "Object" && t.ContainingNamespace?.Name == "UnityEngine") return true;
        return false;
    }

    static bool FromUnity(ISymbol symbol) => (symbol.ContainingNamespace?.ToString() ?? "").StartsWith("UnityEngine", StringComparison.Ordinal);

    internal static int LineOf(SyntaxNode node) => node.SyntaxTree.GetLineSpan(node.Span).StartLinePosition.Line + 1;

    static bool Waits(StatementSyntax statement, bool root) => statement is IfStatementSyntax { Else: null } guard && Leaves(guard.Statement)
        && (!root || Last(guard.Statement) is not ReturnStatementSyntax || guard.Condition.DescendantNodesAndSelf().Any(n => n.Kind() is SyntaxKind.LessThanExpression or SyntaxKind.GreaterThanExpression or SyntaxKind.LessThanOrEqualExpression or SyntaxKind.GreaterThanOrEqualExpression or SyntaxKind.EqualsExpression));

    static StatementSyntax Last(StatementSyntax s) => s is BlockSyntax { Statements: { Count: > 0 } } b ? b.Statements[^1] : s;

    static bool Leaves(StatementSyntax s) => Last(s) is ReturnStatementSyntax or ContinueStatementSyntax or BreakStatementSyntax;

    static bool Steady(SyntaxNode node, SyntaxNode body, bool root)
    {
        for (var at = node; at != body && at?.Parent != null; at = at.Parent)
        {
            switch (at.Parent)
            {
                case IfStatementSyntax branch when at != branch.Condition:
                case ElseClauseSyntax or SwitchSectionSyntax or SwitchExpressionArmSyntax or CatchClauseSyntax or AnonymousFunctionExpressionSyntax or LocalFunctionStatementSyntax or ThrowStatementSyntax or ThrowExpressionSyntax:
                case ConditionalExpressionSyntax either when at != either.Condition:
                case BinaryExpressionSyntax both when at == both.Right && both.Kind() is SyntaxKind.LogicalAndExpression or SyntaxKind.LogicalOrExpression or SyntaxKind.CoalesceExpression && at != ((BinaryExpressionSyntax)at.Parent).Left:
                case AssignmentExpressionSyntax lazy when lazy.IsKind(SyntaxKind.CoalesceAssignmentExpression) && at == lazy.Right:
                    return false;
                case BlockSyntax block when at is StatementSyntax mine:
                    foreach (var s in block.Statements) { if (s == mine) break; if (Waits(s, root)) return false; }
                    break;
            }
        }
        return true;
    }

    static bool Holds(AnonymousFunctionExpressionSyntax lambda, SemanticModel model)
    {
        if (lambda.Modifiers.Any(SyntaxKind.StaticKeyword)) return false;
        foreach (var n in lambda.DescendantNodes())
        {
            if (n is ThisExpressionSyntax) return true;
            if (n is not IdentifierNameSyntax || n.Parent is MemberAccessExpressionSyntax up && up.Name == n) continue;
            var s = model.GetSymbolInfo(n).Symbol;
            if (s is ILocalSymbol { IsConst: false } or IParameterSymbol && !lambda.Span.Contains(s.Locations[0].SourceSpan)) return true;
            if (s is IFieldSymbol { IsStatic: false } or IPropertySymbol { IsStatic: false } or IMethodSymbol { IsStatic: false, MethodKind: MethodKind.Ordinary } && n.Parent is not NameColonSyntax and not AssignmentExpressionSyntax { Parent: InitializerExpressionSyntax }) return true;
        }
        return false;
    }

    static bool WrittenElsewhere(InvocationExpressionSyntax call) => call.Ancestors().OfType<BaseTypeDeclarationSyntax>().Last().DescendantNodes().OfType<InvocationExpressionSyntax>()
        .Any(c => c != call && c.ArgumentList.Arguments.Count == 2 && c.ArgumentList.Arguments[0].ToString() == call.ArgumentList.Arguments[0].ToString());

    static (string kind, string what)? EachFrame(SyntaxNode node, SemanticModel model)
    {
        if (node.FirstAncestorOrSelf<ThrowStatementSyntax>() != null || node.FirstAncestorOrSelf<AttributeSyntax>() != null) return null;
        switch (node)
        {
            case BaseObjectCreationExpressionSyntax made when model.GetTypeInfo(made).Type is { IsReferenceType: true } type:
                return OfUnity(type) ? ("lookup", $"makes a new {type.Name}") : ("garbage", $"makes a new {type.Name}");
            case ArrayCreationExpressionSyntax or ImplicitArrayCreationExpressionSyntax:
                return ("garbage", "makes a new array");
            case AnonymousFunctionExpressionSyntax lambda when Holds(lambda, model):
                return ("garbage", "makes a function that holds what is round it");
            case InterpolatedStringExpressionSyntax said when !model.GetConstantValue(said).HasValue:
                return ("garbage", "makes a string");
            case BinaryExpressionSyntax sum when sum.IsKind(SyntaxKind.AddExpression) && sum.Parent is not BinaryExpressionSyntax && model.GetTypeInfo(sum).Type?.SpecialType == SpecialType.System_String && !model.GetConstantValue(sum).HasValue:
                return ("garbage", "makes a string");
            case InvocationExpressionSyntax call when model.GetSymbolInfo(call).Symbol is IMethodSymbol method:
                if (method.ContainingType?.ToString() == "System.Linq.Enumerable") return ("garbage", $"asks Linq ({method.Name})");
                if (!FromUnity(method)) return null;
                if (FreshArrays.Contains(method.Name) && method.ReturnType is IArrayTypeSymbol) return ("garbage", $"{method.Name} hands a new array");
                if (LookedUp.Contains(method.Name)) return ("lookup", $"{method.ContainingType.Name}.{method.Name}");
                if (method.Name.StartsWith("SetGlobal", StringComparison.Ordinal) && call.ArgumentList.Arguments.Count == 2 && model.GetConstantValue(call.ArgumentList.Arguments[1].Expression).HasValue && !WrittenElsewhere(call)) return ("lookup", $"{method.Name} writes the same number again");
                return null;
            case MemberAccessExpressionSyntax read when model.GetSymbolInfo(read).Symbol is IPropertySymbol property && FromUnity(property):
                if (property.Name == "main" && property.ContainingType.Name == "Camera") return ("lookup", "Camera.main");
                return FreshReads.Contains(property.Name) && !(read.Parent is AssignmentExpressionSyntax set && set.Left == read) && (property.Type is IArrayTypeSymbol || property.Name is "material" or "name" or "tag") ? ("garbage", $"reads {property.ContainingType.Name}.{property.Name}, which is made afresh") : null;
            default: return null;
        }
    }

    static int Followed(SyntaxNode at, int nested)
    {
        int sum = 0;
        foreach (var child in at.ChildNodes())
        {
            bool turns = child is IfStatementSyntax or ForStatementSyntax or CommonForEachStatementSyntax or WhileStatementSyntax or DoStatementSyntax or SwitchStatementSyntax or CatchClauseSyntax or ConditionalExpressionSyntax or SwitchExpressionSyntax;
            bool chained = child is IfStatementSyntax && at is ElseClauseSyntax;
            if (turns) sum += chained ? 1 : 1 + nested;
            else if (child is ElseClauseSyntax { Statement: not IfStatementSyntax } or GotoStatementSyntax) sum += 1;
            else if (child is BinaryExpressionSyntax b && b.Kind() is SyntaxKind.LogicalAndExpression or SyntaxKind.LogicalOrExpression && at.Kind() != child.Kind()) sum += 1;
            sum += Followed(child, nested + (turns && !chained || child is AnonymousFunctionExpressionSyntax or LocalFunctionStatementSyntax ? 1 : 0));
        }
        return sum;
    }

    static void ReadMethod(SyntaxNode node, IMethodSymbol symbol, SyntaxNode body, SemanticModel model, string path)
    {
        var made = new Method { Name = $"{symbol.ContainingType.Name}.{(symbol.AssociatedSymbol ?? symbol).Name}", Path = path, Line = LineOf(node), Root = EveryFrame.Contains(symbol.Name) && OfUnity(symbol.ContainingType) };
        foreach (var n in body.DescendantNodesAndSelf())
        {
            if (n is not ExpressionSyntax) continue;
            var spot = EachFrame(n, model);
            if (spot is { } s && Steady(n, body, made.Root)) made.Spots.Add(new Spot { Kind = s.kind, What = s.what, Path = path, Line = LineOf(n) });
            if (n is not (InvocationExpressionSyntax or IdentifierNameSyntax or MemberAccessExpressionSyntax)) continue;
            var to = model.GetSymbolInfo(n).Symbol;
            if (n is InvocationExpressionSyntax && to is IMethodSymbol { IsAbstract: false } called) made.Calls.Add((Key(called), Steady(n, body, made.Root)));
            else if (n is IdentifierNameSyntax && to is IPropertySymbol { GetMethod: { } get } && !(n.Parent is AssignmentExpressionSyntax set && set.Left == n)) made.Calls.Add((Key(get), Steady(n, body, made.Root)));
        }
        string key = Key(symbol);
        if (key != null) Methods.TryAdd(key, made);
        if (symbol.AssociatedSymbol != null) return;
        int hard = Followed(body, 0), lines = node.SyntaxTree.GetLineSpan(node.Span).EndLinePosition.Line + 2 - LineOf(node);
        if (hard >= 25) Hard.Add(new { path, line = LineOf(node), name = made.Name, hard, lines });
    }

    static void ReadClass(ClassDeclarationSyntax node, INamedTypeSymbol type, SemanticModel model, string path)
    {
        if (type.IsStatic || type.DeclaringSyntaxReferences.Length > 1) return;
        var kept = new HashSet<ISymbol>(type.GetMembers().Where(m => !m.IsStatic && (m is IFieldSymbol { AssociatedSymbol: null, IsConst: false } || m is IPropertySymbol p && type.GetMembers().OfType<IFieldSymbol>().Any(f => SymbolEqualityComparer.Default.Equals(f.AssociatedSymbol, p)))), SymbolEqualityComparer.Default);
        if (kept.Count < 4) return;
        var own = node.Members.OfType<MethodDeclarationSyntax>().Select(m => (node: m, symbol: model.GetDeclaredSymbol(m))).Where(m => m.symbol is { IsStatic: false, IsOverride: false } && !Joining.Contains(m.symbol.Name)).ToArray();
        if (own.Length < 6) return;
        var parent = new Dictionary<ISymbol, ISymbol>(SymbolEqualityComparer.Default);
        ISymbol Top(ISymbol s) { if (!parent.TryGetValue(s, out var up)) return parent[s] = s; return SymbolEqualityComparer.Default.Equals(up, s) ? s : parent[s] = Top(up); }
        foreach (var (method, symbol) in own)
        {
            Top(symbol);
            foreach (var name in method.DescendantNodes().OfType<SimpleNameSyntax>())
            {
                var used = model.GetSymbolInfo(name).Symbol?.OriginalDefinition;
                if (used != null && (kept.Contains(used) || own.Any(o => SymbolEqualityComparer.Default.Equals(o.symbol, used)))) parent[Top(used)] = Top(symbol);
            }
        }
        var groups = parent.Keys.ToArray().GroupBy(Top, SymbolEqualityComparer.Default).Select(g => (methods: g.OfType<IMethodSymbol>().Select(m => m.Name).ToArray(), fields: g.Count(s => s is not IMethodSymbol))).Where(g => g.methods.Length >= 2 && g.fields >= 2).OrderByDescending(g => g.methods.Length).ToArray();
        if (groups.Length >= 2) Jobs.Add(new { path, line = LineOf(node), name = type.Name, jobs = groups.Select(g => $"{string.Join(", ", g.methods.Take(3))} ({g.methods.Length} methods, {g.fields} fields)").ToArray(), smaller = groups.Skip(1).Sum(g => g.methods.Length) });
    }

    static string Slashed(string path) => path.Replace('\\', '/');

    static void ReadTree(SyntaxTree tree, SemanticModel model)
    {
        string path = Slashed(tree.FilePath);
        if (!modules.TryGetValue(path, out string module) || !Read.TryAdd(path, 0)) return;
        Litter.Read(tree, model, path);
        foreach (var node in tree.GetRoot().DescendantNodes())
        {
            if (node is BaseTypeDeclarationSyntax or DelegateDeclarationSyntax && model.GetDeclaredSymbol(node) is INamedTypeSymbol type)
            {
                if (type.ContainingType == null) { Homes[Key(type)] = module; TypeNames[Key(type)] = type.Name; }
                if (node is ClassDeclarationSyntax whole) ReadClass(whole, type, model, path);
            }
            else if (node is BaseMethodDeclarationSyntax method && (SyntaxNode)method.Body is var block && (block ?? method.ExpressionBody) is { } body && model.GetDeclaredSymbol(method) is IMethodSymbol symbol) ReadMethod(method, symbol, body, model, path);
            else if (node is AccessorDeclarationSyntax { Keyword: var word } part && word.IsKind(SyntaxKind.GetKeyword) && ((SyntaxNode)part.Body ?? part.ExpressionBody) is { } got && model.GetDeclaredSymbol(part) is IMethodSymbol getter) ReadMethod(part, getter, got, model, path);
            else if (node is PropertyDeclarationSyntax { ExpressionBody: { } said } property && model.GetDeclaredSymbol(property) is IPropertySymbol { GetMethod: { } arrow }) ReadMethod(property, arrow, said, model, path);
            if (node is not SimpleNameSyntax) continue;
            var found = model.GetSymbolInfo(node).Symbol;
            var to = Outermost(found as INamedTypeSymbol ?? found?.ContainingType);
            if (to == null || found is INamespaceSymbol or ITypeParameterSymbol) continue;
            var from = node.Ancestors().OfType<BaseTypeDeclarationSyntax>().LastOrDefault();
            if (from == null || model.GetDeclaredSymbol(from) is not INamedTypeSymbol mine || SymbolEqualityComparer.Default.Equals(mine, to)) continue;
            var edge = Web.GetOrAdd((Key(mine), Key(to)), _ => new Edge { Path = path, Line = LineOf(node), Names = found.Name });
            lock (edge) edge.Uses++;
        }
    }

    static void ReadCall(string call)
    {
        var asked = CSharpCommandLineParser.Default.Parse(new[] { "/noconfig", "@" + call }, Path.GetDirectoryName(call), null);
        if (!asked.SourceFiles.Any(f => modules.ContainsKey(Slashed(f.Path)) && !Read.ContainsKey(Slashed(f.Path)))) return;
        var parse = asked.ParseOptions.WithDocumentationMode(DocumentationMode.None);
        var trees = asked.SourceFiles.AsParallel().AsOrdered().Select(f => CSharpSyntaxTree.ParseText(Texts.GetOrAdd(Slashed(f.Path), p => new Lazy<SourceText>(() => SourceText.From(File.ReadAllText(p), Encoding.UTF8))).Value, parse, f.Path)).ToArray();
        var references = asked.MetadataReferences.Select(r => References.GetOrAdd(r.Reference, p => new Lazy<MetadataReference>(() => MetadataReference.CreateFromFile(p))).Value);
        var compilation = CSharpCompilation.Create(asked.CompilationName, trees, references, asked.CompilationOptions.WithAssemblyIdentityComparer(DesktopAssemblyIdentityComparer.Default));
        Parallel.ForEach(trees, tree => ReadTree(tree, compilation.GetSemanticModel(tree)));
    }

    static List<object> Circles()
    {
        var next = new Dictionary<string, List<string>>();
        foreach (var ((from, to), _) in Web) if (Homes.TryGetValue(from, out var a) && Homes.TryGetValue(to, out var b) && a == b) { if (!next.TryGetValue(from, out var list)) next[from] = list = new(); list.Add(to); }
        var index = new Dictionary<string, int>();
        var low = new Dictionary<string, int>();
        var on = new HashSet<string>();
        var stack = new Stack<string>();
        var found = new List<object>();
        void Visit(string v)
        {
            index[v] = low[v] = index.Count; stack.Push(v); on.Add(v);
            foreach (string w in next.TryGetValue(v, out var list) ? list : new List<string>())
            {
                if (!index.ContainsKey(w)) { Visit(w); low[v] = Math.Min(low[v], low[w]); }
                else if (on.Contains(w)) low[v] = Math.Min(low[v], index[w]);
            }
            if (low[v] != index[v]) return;
            var part = new HashSet<string>();
            string popped;
            do { popped = stack.Pop(); on.Remove(popped); part.Add(popped); } while (popped != v);
            if (part.Count < 3) return;
            var weakest = Web.Where(e => part.Contains(e.Key.from) && part.Contains(e.Key.to) && Web.ContainsKey((e.Key.to, e.Key.from))).OrderBy(e => e.Value.Uses).ThenBy(e => e.Value.Path, StringComparer.Ordinal).ThenBy(e => e.Value.Line).Select(e => (e.Key, e.Value)).FirstOrDefault();
            if (weakest.Value == null) weakest = Web.Where(e => part.Contains(e.Key.from) && part.Contains(e.Key.to)).OrderBy(e => e.Value.Uses).ThenBy(e => e.Value.Path, StringComparer.Ordinal).Select(e => (e.Key, e.Value)).First();
            found.Add(new { module = Homes[v], size = part.Count, types = part.Select(p => TypeNames[p]).OrderBy(n => n, StringComparer.Ordinal).Take(6).ToArray(), path = weakest.Value.Path, line = weakest.Value.Line, from = TypeNames[weakest.Key.Item1], to = TypeNames[weakest.Key.Item2], uses = weakest.Value.Uses });
        }
        foreach (string v in next.Keys.OrderBy(k => k, StringComparer.Ordinal)) if (!index.ContainsKey(v)) Visit(v);
        return found;
    }

    static List<object> FrameWork()
    {
        var found = new Dictionary<string, object>();
        foreach (var root in Methods.Values.Where(m => m.Root).OrderBy(m => m.Name, StringComparer.Ordinal))
        {
            var seen = new HashSet<Method>();
            var todo = new Queue<(Method at, int deep, string way)>();
            todo.Enqueue((root, 0, root.Name));
            while (todo.Count > 0)
            {
                var (at, deep, way) = todo.Dequeue();
                if (!seen.Add(at)) continue;
                foreach (var spot in at.Spots) found.TryAdd($"{spot.Path}:{spot.Line} {spot.What}", new { kind = spot.Kind, path = spot.Path, line = spot.Line, what = spot.What, deep, way });
                if (deep >= Deepest) continue;
                foreach (var (to, steady) in at.Calls) if (steady && to != null && Methods.TryGetValue(to, out var called)) todo.Enqueue((called, deep + 1, $"{way} > {called.Name}"));
            }
        }
        return found.Values.ToList();
    }

    sealed class Written { public string Path, Module; public ulong[] Words; public int[] Lines; public bool[] Plain; }

    static List<object> Copies()
    {
        var files = modules.Keys.Where(Texts.ContainsKey).OrderBy(p => p, StringComparer.Ordinal).AsParallel().AsOrdered().Select(p =>
        {
            var tree = CSharpSyntaxTree.ParseText(Texts[p].Value);
            var tokens = tree.GetRoot().DescendantTokens(n => n is not (UsingDirectiveSyntax or AttributeListSyntax)).ToArray();
            ulong Of(SyntaxToken t) { ulong h = 14695981039346656037; foreach (char c in t.IsKind(SyntaxKind.NumericLiteralToken) ? "0" : t.Text) h = (h ^ c) * 1099511628211; return h; }
            return new Written { Path = p, Module = modules[p], Words = tokens.Select(Of).ToArray(), Lines = tokens.Select(t => tree.GetLineSpan(t.Span).StartLinePosition.Line + 1).ToArray(), Plain = tokens.Select(t => t.Kind() is SyntaxKind.NumericLiteralToken or SyntaxKind.StringLiteralToken or SyntaxKind.CommaToken or SyntaxKind.MinusToken).ToArray() };
        }).ToArray();
        var at = new Dictionary<ulong, List<(int file, int from)>>();
        for (int f = 0; f < files.Length; f++)
            for (int i = 0; i + Window <= files[f].Words.Length; i += 5)
            {
                ulong h = 17;
                for (int k = 0; k < Window; k++) h = h * 1000003 ^ files[f].Words[i + k];
                if (!at.TryGetValue(h, out var list)) at[h] = list = new();
                if (list.Count < 12) list.Add((f, i));
            }
        var found = new List<object>();
        for (int f = 0; f < files.Length; f++)
        {
            var mine = files[f];
            for (int i = 0; i + Window <= mine.Words.Length; i++)
            {
                ulong h = 17;
                for (int k = 0; k < Window; k++) h = h * 1000003 ^ mine.Words[i + k];
                if (!at.TryGetValue(h, out var list)) continue;
                int most = 0, other = -1, start = 0;
                foreach (var (g, j) in list)
                {
                    if (g > f || g == f && j + Window > i) continue;
                    int n = 0;
                    while (i + n < mine.Words.Length && j + n < files[g].Words.Length && (g != f || j + n < i) && mine.Words[i + n] == files[g].Words[j + n]) n++;
                    if (n > most) { most = n; other = g; start = j; }
                }
                if (most < LeastCopied) continue;
                int lines = mine.Lines[i + most - 1] - mine.Lines[i] + 1, plain = 0;
                for (int k = 0; k < most; k++) if (mine.Plain[i + k]) plain++;
                if (lines >= LeastLines && plain * 5 < most * 2) found.Add(new { path = mine.Path, line = mine.Lines[i], lines, words = most, other = files[other].Path, otherLine = files[other].Lines[start], across = mine.Module != files[other].Module });
                i += most - 1;
            }
        }
        return found;
    }

    static List<object> Silent(string[] tests)
    {
        var read = tests.AsParallel().AsOrdered().SelectMany(p => CSharpSyntaxTree.ParseText(File.ReadAllText(p), path: p).GetRoot().DescendantNodes().OfType<MethodDeclarationSyntax>().Select(m => (path: p, method: m))).ToArray();
        static IEnumerable<string> Asks(SyntaxNode at) => at.DescendantNodes().OfType<SimpleNameSyntax>().Where(s => { SyntaxNode n = s.Parent is MemberAccessExpressionSyntax m && m.Name == s ? m : s; return n.Parent is InvocationExpressionSyntax or ArgumentSyntax || s.Parent is MemberBindingExpressionSyntax; }).Select(s => s.Identifier.Text);
        static bool Asserts(SyntaxNode at) => at.DescendantNodes().Any(n => n is SimpleNameSyntax s && (s.Identifier.Text.EndsWith("Assert", StringComparison.Ordinal) || s.Identifier.Text.EndsWith("AssertionException", StringComparison.Ordinal)) || n is ThrowStatementSyntax or ThrowExpressionSyntax);
        static IEnumerable<string> Marks(MethodDeclarationSyntax m) => m.AttributeLists.SelectMany(l => l.Attributes).Select(a => a.Name.ToString().Split('.').Last());
        var asserting = new HashSet<string>(read.Where(m => Asserts(m.method)).Select(m => m.method.Identifier.Text));
        for (bool grew = true; grew;)
        {
            grew = false;
            foreach (var (_, m) in read) if (!asserting.Contains(m.Identifier.Text) && Asks(m).Any(asserting.Contains)) grew |= asserting.Add(m.Identifier.Text);
        }
        return read.Where(m => Marks(m.method).Any(a => a is "Test" or "TestCase" or "TestCaseSource" or "UnityTest") && !m.method.AttributeLists.ToString().Contains("ExpectedResult") && !Marks(m.method).Any(a => a is "Explicit" or "Ignore")
            && !Asserts(m.method) && !Asks(m.method).Any(asserting.Contains)).Select(m => (object)new { path = m.path, line = LineOf(m.method), name = m.method.Identifier.Text }).ToList();
    }

    static string Answer(Asked asked)
    {
        modules = asked.modules.ToDictionary(m => Slashed(m.Key), m => m.Value);
        foreach (string call in asked.calls) ReadCall(call);
        var web = Web.Where(e => Homes.ContainsKey(e.Key.from) && Homes.ContainsKey(e.Key.to) && Homes[e.Key.from] != Homes[e.Key.to]).GroupBy(e => (from: Homes[e.Key.from], to: Homes[e.Key.to]))
            .Select(g => new { g.Key.from, g.Key.to, uses = g.Sum(e => e.Value.Uses), types = g.Select(e => e.Key.to).Distinct().Count(), most = g.GroupBy(e => TypeNames[e.Key.to]).OrderByDescending(t => t.Sum(e => e.Value.Uses)).First().Key });
        return JsonSerializer.Serialize(new { call = "health", read = Read.Count, unread = modules.Keys.Where(p => !Read.ContainsKey(p)).ToArray(), web, circles = Circles(), jobs = Jobs, hard = Hard, frames = FrameWork(), litter = Litter.Found(), copies = Copies(), silent = Silent(asked.tests) });
    }

    static void Main()
    {
        string roslyn = Environment.GetEnvironmentVariable("BOAT_ROSLYN");
        AppDomain.CurrentDomain.AssemblyResolve += (_, wanted) =>
        {
            string file = Path.Combine(roslyn, new AssemblyName(wanted.Name).Name + ".dll");
            return File.Exists(file) ? Assembly.LoadFrom(file) : null;
        };
        Serve();
    }

    static void Serve()
    {
        var output = new StreamWriter(Console.OpenStandardOutput(), new UTF8Encoding(false)) { AutoFlush = true };
        for (string line; (line = Console.In.ReadLine()) != null;) output.WriteLine(Answer(JsonSerializer.Deserialize<Asked>(File.ReadAllText(line))));
    }
}
