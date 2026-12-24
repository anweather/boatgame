// The process that finds what nobody uses (tools/work/inside.mjs): it reads the compiler's call files of the game's assemblies, joins what each member names, walks from what is used from outside (Unity, the scenes, the tests, the tools) and answers with the members, parameters and values the walk never reaches.
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.Immutable;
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

static class Unused
{
    sealed class Call { public string file { get; set; } public bool tests { get; set; } }
    sealed class Asked { public Call[] calls { get; set; } public string[] said { get; set; } public string[] saidByTests { get; set; } public string[] rootFiles { get; set; } }

    sealed class Member
    {
        public string Kind, Name, Type, Path;
        public int Line, Lines, FromChar, ToChar;
        public bool Root, WithType, Shape;
        public string[] Bases = Array.Empty<string>();
        public string[] Parameters = Array.Empty<string>();
        public string[] Optional = Array.Empty<string>();
    }

    static readonly ConcurrentDictionary<string, Member> Members = new();
    static readonly ConcurrentDictionary<string, ConcurrentDictionary<string, byte>> Uses = new();
    static readonly ConcurrentDictionary<string, byte> RootUses = new(), TestUses = new(), Reads = new(), Writes = new(), Passed = new(), AskedByType = new();
    static readonly ConcurrentDictionary<string, ConcurrentDictionary<string, byte>> Given = new();
    static readonly ConcurrentDictionary<string, Lazy<SourceText>> Texts = new();
    static readonly ConcurrentDictionary<string, Lazy<MetadataReference>> References = new();

    static readonly HashSet<string> Messages = new("Awake Start Update LateUpdate FixedUpdate OnEnable OnDisable OnDestroy OnGUI OnValidate Reset OnApplicationQuit OnApplicationFocus OnApplicationPause OnPreRender OnPostRender OnPreCull OnRenderObject OnRenderImage OnWillRenderObject OnBecameVisible OnBecameInvisible OnDrawGizmos OnDrawGizmosSelected OnCollisionEnter OnCollisionStay OnCollisionExit OnTriggerEnter OnTriggerStay OnTriggerExit OnControllerColliderHit OnJointBreak OnAudioFilterRead OnAnimatorIK OnAnimatorMove OnTransformParentChanged OnTransformChildrenChanged OnParticleCollision OnInspectorGUI OnSceneGUI".Split(' '));
    static readonly HashSet<string> ByShape = new("GetEnumerator MoveNext Current Dispose DisposeAsync Deconstruct Add GetAwaiter GetPinnableReference IsExternalInit Slice Count Length".Split(' '));
    static readonly HashSet<string> Quiet = new("MethodImplAttribute ObsoleteAttribute TooltipAttribute HeaderAttribute RangeAttribute SpaceAttribute ThreadStaticAttribute NonSerializedAttribute HideInInspectorAttribute BurstCompileAttribute".Split(' '));

    static string Key(ISymbol symbol)
    {
        symbol = symbol.OriginalDefinition;
        if (symbol is IMethodSymbol { ReducedFrom: { } full }) symbol = full.OriginalDefinition;
        if (symbol is IMethodSymbol { AssociatedSymbol: { } owner }) symbol = owner.OriginalDefinition;
        if (symbol is IMethodSymbol { PartialDefinitionPart: { } first }) symbol = first;
        return symbol.GetDocumentationCommentId();
    }

    static bool IsUnity(INamedTypeSymbol type)
    {
        for (var t = type; t != null; t = t.BaseType) if (t.Name == "Object" && t.ContainingNamespace?.Name == "UnityEngine") return true;
        return false;
    }

    static bool Attributed(ISymbol symbol) => symbol.GetAttributes().Any(a => a.AttributeClass != null && !Quiet.Contains(a.AttributeClass.Name));

    static bool Implements(ISymbol member)
    {
        if (member.IsOverride) return true;
        if (member is IMethodSymbol { ExplicitInterfaceImplementations.Length: > 0 } or IPropertySymbol { ExplicitInterfaceImplementations.Length: > 0 } or IEventSymbol { ExplicitInterfaceImplementations.Length: > 0 }) return true;
        var type = member.ContainingType;
        if (type == null || type.TypeKind == TypeKind.Interface) return false;
        foreach (var face in type.AllInterfaces)
            foreach (var asked in face.GetMembers(member.Name))
                if (SymbolEqualityComparer.Default.Equals(type.FindImplementationForInterfaceMember(asked), member)) return true;
        return false;
    }

    static void Use(string from, ISymbol to, bool tests)
    {
        if (to == null || to.Kind is SymbolKind.Namespace or SymbolKind.Local or SymbolKind.Parameter or SymbolKind.Label or SymbolKind.RangeVariable) return;
        string key = Key(to);
        if (key == null) return;
        if (tests) TestUses.TryAdd(key, 0);
        else if (from == null) RootUses.TryAdd(key, 0);
        else if (from != key) Uses.GetOrAdd(from, _ => new()).TryAdd(key, 0);
    }

    static ISymbol OwnerOf(SyntaxNode node, SemanticModel model)
    {
        for (var at = node; at != null; at = at.Parent)
        {
            if (at is VariableDeclaratorSyntax { Parent.Parent: BaseFieldDeclarationSyntax } or BaseFieldDeclarationSyntax)
                return model.GetDeclaredSymbol(at.FirstAncestorOrSelf<BaseTypeDeclarationSyntax>());
            if (at is LocalFunctionStatementSyntax) continue;
            if (at is BaseMethodDeclarationSyntax or BasePropertyDeclarationSyntax or BaseTypeDeclarationSyntax or DelegateDeclarationSyntax) return model.GetDeclaredSymbol(at);
        }
        return null;
    }

    static (bool reads, bool writes) Way(ExpressionSyntax node)
    {
        ExpressionSyntax at = node;
        while (at.Parent is MemberAccessExpressionSyntax up && up.Name == at || at.Parent is ParenthesizedExpressionSyntax) at = (ExpressionSyntax)at.Parent;
        if (at.Parent is AssignmentExpressionSyntax set && set.Left == at) return (set.Parent is not ExpressionStatementSyntax, true);
        if (at.Parent is PostfixUnaryExpressionSyntax or PrefixUnaryExpressionSyntax && at.Parent.Kind() is SyntaxKind.PostIncrementExpression or SyntaxKind.PostDecrementExpression or SyntaxKind.PreIncrementExpression or SyntaxKind.PreDecrementExpression) return (at.Parent.Parent is not ExpressionStatementSyntax, true);
        if (at.Parent is ArgumentSyntax { RefKindKeyword: { RawKind: (int)SyntaxKind.OutKeyword } }) return (false, true);
        return (true, false);
    }

    static void Declare(ISymbol symbol, SyntaxNode node, SemanticModel model, HashSet<string> rootFiles)
    {
        string key = Key(symbol);
        if (key == null) return;
        var span = node.SyntaxTree.GetLineSpan(node.Span);
        var whole = node is VariableDeclaratorSyntax { Parent.Parent: BaseFieldDeclarationSyntax { Declaration.Variables.Count: 1 } field } ? field : node;
        var wide = node.SyntaxTree.GetLineSpan(whole.Span);
        var type = symbol as INamedTypeSymbol ?? symbol.ContainingType;
        bool unity = type != null && IsUnity(type);
        var made = new Member
        {
            Kind = symbol.Kind == SymbolKind.NamedType ? "type" : symbol.Kind == SymbolKind.Method ? "method" : symbol.Kind == SymbolKind.Field ? "field" : symbol.Kind == SymbolKind.Event ? "event" : "property",
            Name = (symbol is INamedTypeSymbol ? "" : symbol.ContainingType.Name + ".") + symbol.Name, Type = symbol.ContainingType == null ? null : Key(symbol.ContainingType),
            Path = node.SyntaxTree.FilePath, Line = wide.StartLinePosition.Line + 1, Lines = wide.EndLinePosition.Line - wide.StartLinePosition.Line + 1,
        };
        if (symbol is INamedTypeSymbol named)
        {
            var above = new List<string>();
            for (var b = named.BaseType; b != null; b = b.BaseType) above.Add(Key(b));
            made.Bases = above.Concat(named.AllInterfaces.Select(Key)).ToArray();
            made.Root = rootFiles.Contains(node.SyntaxTree.FilePath) && unity || Attributed(symbol) && named.GetAttributes().Any(a => a.AttributeClass.Name is "InitializeOnLoadAttribute" or "CustomEditor" or "PreserveAttribute");
        }
        else
        {
            made.WithType = Implements(symbol) || symbol is IMethodSymbol { Parameters: { Length: 1 } } heard && heard.Parameters[0].Type.Name == "AnimationEvent" || Attributed(symbol) && !symbol.IsStatic || unity && Messages.Contains(symbol.Name) || ByShape.Contains(symbol.Name)
                || symbol is IMethodSymbol { MethodKind: MethodKind.StaticConstructor or MethodKind.Destructor or MethodKind.UserDefinedOperator or MethodKind.Conversion } || symbol is IMethodSymbol { MethodKind: MethodKind.Constructor, Parameters.Length: 0 }
                || symbol is IPropertySymbol { IsIndexer: true } || symbol.ContainingType.TypeKind == TypeKind.Enum;
            made.Root = Attributed(symbol) && symbol.IsStatic;
            made.Shape = symbol is IFieldSymbol && (type.GetAttributes().Any(a => a.AttributeClass?.Name is "StructLayoutAttribute" or "SerializableAttribute") || Attributed(symbol) || symbol is IFieldSymbol { IsConst: true });
        }
        if (symbol is IMethodSymbol method && !made.WithType && !made.Root && !method.IsVirtual && !method.IsAbstract && method.ContainingType.TypeKind != TypeKind.Interface && node is BaseMethodDeclarationSyntax written && (written.Body != null || written.ExpressionBody != null))
        {
            var said = new HashSet<string>(written.DescendantNodes().OfType<IdentifierNameSyntax>().Where(n => n.Parent is not NameColonSyntax).Select(n => n.Identifier.ValueText));
            made.Parameters = method.Parameters.Where(p => !said.Contains(p.Name) && p.Name.Trim('_') != "").Select(p => p.Name).ToArray();
            made.Optional = method.Parameters.Where(p => p.IsOptional).Select(p => p.Name).ToArray();
        }
        Members.TryAdd(key, made);
    }

    static void ReadTree(SyntaxTree tree, SemanticModel model, bool tests, HashSet<string> rootFiles)
    {
        var root = tree.GetRoot();
        foreach (var node in root.DescendantNodes())
        {
            if (!tests)
            {
                if (node is BaseTypeDeclarationSyntax or DelegateDeclarationSyntax or BaseMethodDeclarationSyntax or BasePropertyDeclarationSyntax or VariableDeclaratorSyntax { Parent.Parent: BaseFieldDeclarationSyntax })
                {
                    var symbol = model.GetDeclaredSymbol(node);
                    if (symbol != null) Declare(symbol, node, model, rootFiles);
                }
            }
            if (node is TypeOfExpressionSyntax asked && model.GetTypeInfo(asked.Type).Type is INamedTypeSymbol byType) AskedByType.TryAdd(Key(byType), 0);
            if (node is not (ExpressionSyntax or ConstructorInitializerSyntax or ForEachStatementSyntax or AttributeSyntax or PatternSyntax or QueryClauseSyntax)) continue;
            if (node is LiteralExpressionSyntax or PredefinedTypeSyntax or ParenthesizedExpressionSyntax) continue;
            var info = model.GetSymbolInfo(node);
            var found = info.Symbol != null ? ImmutableArray.Create(info.Symbol) : info.CandidateSymbols;
            if (found.Length == 0) continue;
            string from = null;
            if (!tests) { var owner = OwnerOf(node, model); from = owner == null ? null : Key(owner); }
            foreach (var symbol in found)
            {
                Use(from, symbol, tests);
                if (symbol is IFieldSymbol or IPropertySymbol or IEventSymbol && node is IdentifierNameSyntax name)
                {
                    var (reads, writes) = Way((ExpressionSyntax)node);
                    string key = Key(symbol);
                    if (reads) Reads.TryAdd(key, 0);
                    if (writes) Writes.TryAdd(key, 0);
                }
                if (symbol is IMethodSymbol { MethodKind: not MethodKind.LocalFunction } method)
                {
                    if (node is SimpleNameSyntax said)
                    {
                        SyntaxNode at = said;
                        while (at.Parent is MemberAccessExpressionSyntax up && up.Name == at || at.Parent is MemberBindingExpressionSyntax) at = at.Parent;
                        if (at.Parent is not InvocationExpressionSyntax && at.Parent is not AttributeSyntax && node.Parent is not ObjectCreationExpressionSyntax) Passed.TryAdd(Key(method), 0);
                    }
                    var list = node is InvocationExpressionSyntax call ? call.ArgumentList : node is BaseObjectCreationExpressionSyntax made ? made.ArgumentList : node is ConstructorInitializerSyntax chained ? chained.ArgumentList : null;
                    if (list == null || !method.Parameters.Any(p => p.IsOptional)) continue;
                    var given = Given.GetOrAdd(Key(method), _ => new());
                    for (int i = 0; i < list.Arguments.Count; i++)
                    {
                        string which = list.Arguments[i].NameColon?.Name.Identifier.ValueText ?? (i < method.Parameters.Length ? method.Parameters[i].Name : null);
                        if (which != null) given.TryAdd(which, 0);
                    }
                }
            }
        }
    }

    static void ReadCall(Call call, HashSet<string> rootFiles)
    {
        var asked = CSharpCommandLineParser.Default.Parse(new[] { "/noconfig", "@" + call.file }, Path.GetDirectoryName(call.file), null);
        var parse = asked.ParseOptions.WithDocumentationMode(DocumentationMode.None);
        var trees = asked.SourceFiles.AsParallel().AsOrdered().Select(f => CSharpSyntaxTree.ParseText(Texts.GetOrAdd(f.Path, p => new Lazy<SourceText>(() => SourceText.From(File.ReadAllText(p), Encoding.UTF8))).Value, parse, f.Path)).ToArray();
        var references = asked.MetadataReferences.Select(r => References.GetOrAdd(r.Reference, p => new Lazy<MetadataReference>(() => MetadataReference.CreateFromFile(p))).Value);
        var compilation = CSharpCompilation.Create(asked.CompilationName, trees, references, asked.CompilationOptions.WithAssemblyIdentityComparer(DesktopAssemblyIdentityComparer.Default));
        Parallel.ForEach(trees, tree => ReadTree(tree, compilation.GetSemanticModel(tree), call.tests, rootFiles));
    }

    static HashSet<string> Reached(IEnumerable<string> roots, ILookup<string, string> withType)
    {
        var reached = new HashSet<string>();
        var next = new Stack<string>(roots);
        while (next.Count > 0)
        {
            string at = next.Pop();
            if (!reached.Add(at)) continue;
            if (Uses.TryGetValue(at, out var named)) foreach (string n in named.Keys) next.Push(n);
            if (Members.TryGetValue(at, out var member) && member.Type != null) next.Push(member.Type);
            foreach (string n in withType[at]) next.Push(n);
        }
        return reached;
    }

    static string Answer(Asked asked)
    {
        var rootFiles = new HashSet<string>(asked.rootFiles);
        foreach (var call in asked.calls) ReadCall(call, rootFiles);
        var said = new HashSet<string>(asked.said);
        var saidByTests = new HashSet<string>(asked.saidByTests);
        string Short(Member m) => m.Name.Substring(m.Name.LastIndexOf('.') + 1) is "ctor" ? ".ctor" : m.Name.Substring(m.Name.LastIndexOf('.') + 1);
        bool IsMade(Member m) => m.Name.EndsWith("..ctor", StringComparison.Ordinal);
        string OwnName(Member m) => IsMade(m) ? m.Name.Substring(0, m.Name.Length - "..ctor".Length) : Short(m);
        ILookup<string, string> Hung(Func<Member, bool> named) => Members.Where(m => m.Value.Type != null && (m.Value.WithType || named(m.Value))).Select(m => (over: m.Value.Type, m.Key))
            .Concat(Members.SelectMany(m => m.Value.Bases.Where(AskedByType.ContainsKey).Select(b => (over: b, m.Key)))).ToLookup(m => m.over, m => m.Key);
        bool Top(Member m, Func<Member, bool> named) => m.Root || m.Kind == "type" && named(m);
        bool SaidInGame(Member m) => said.Contains(OwnName(m)) && !IsMade(m);
        bool SaidAnywhere(Member m) => said.Contains(OwnName(m)) || saidByTests.Contains(OwnName(m));
        var inGame = Reached(Members.Where(m => Top(m.Value, SaidInGame)).Select(m => m.Key).Concat(RootUses.Keys), Hung(SaidInGame));
        var withTests = Reached(Members.Where(m => Top(m.Value, SaidAnywhere)).Select(m => m.Key).Concat(RootUses.Keys).Concat(TestUses.Keys), Hung(SaidAnywhere));
        var found = new List<object>();
        void Say(Member m, string what, string name = null) => found.Add(new { what, kind = m.Kind, name = name ?? m.Name, path = m.Path, line = m.Line, lines = m.Lines });
        foreach (var (key, m) in Members)
        {
            if (!withTests.Contains(key))
            {
                if (m.Type != null && !withTests.Contains(m.Type)) continue;
                Say(m, "unused");
                continue;
            }
            if (!inGame.Contains(key)) { if (m.Type == null || inGame.Contains(m.Type)) Say(m, "only tests"); }
            if (m.Kind is "field" or "property" && !m.Shape && !m.WithType && Writes.ContainsKey(key) && !Reads.ContainsKey(key) && !said.Contains(OwnName(m)) && !saidByTests.Contains(OwnName(m))) Say(m, "never read");
            if (m.Kind != "method" || Passed.ContainsKey(key)) continue;
            foreach (string p in m.Parameters) Say(m, "unused parameter", $"{m.Name}({p})");
            if (m.Optional.Length > 0 && !said.Contains(OwnName(m)) && !saidByTests.Contains(OwnName(m)))
                foreach (string p in m.Optional) if (!m.Parameters.Contains(p) && !(Given.TryGetValue(key, out var given) && given.ContainsKey(p))) Say(m, "never given", $"{m.Name}({p})");
        }
        return JsonSerializer.Serialize(new { call = "unused", members = Members.Count, found });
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
