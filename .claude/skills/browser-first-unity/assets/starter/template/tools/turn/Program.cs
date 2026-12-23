using System.Diagnostics;
using System.Text;
using System.Text.Json;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Text;

// Turns the rules (plain C#) into one JavaScript module. Usage: turner <out.js> --rules <folder> --math <folder> [--runs <folder>]... [--stay]. Every public type under --rules is turned with all it calls, and under --runs every type whose name ends in Run. What C# itself would not compile, or this does not know, it refuses by file and line, and writes nothing. With --stay it keeps everything read, and turns again for each line it is given: {"texts": {"<path>": "<the file's new text, or null when it is gone>"}}.
var clock = Stopwatch.StartNew();
string[] After(string flag) => args.Select((a, i) => i > 0 && args[i - 1] == flag ? Path.GetFullPath(a) : null).Where(f => f != null).ToArray();
string to = Path.GetFullPath(args[0]);
string[] rules = After("--rules"), math = After("--math"), runs = After("--runs");
var reads = new CSharpParseOptions(LanguageVersion.CSharp9, DocumentationMode.None);
SyntaxTree Tree(string path, string text) => CSharpSyntaxTree.ParseText(SourceText.From(text, Encoding.UTF8), reads, path);
bool Under(string path, string[] folders) => folders.Any(f => path.StartsWith(f + Path.DirectorySeparatorChar));
var files = rules.Concat(math).Concat(runs).Where(Directory.Exists).SelectMany(f => Directory.GetFiles(f, "*.cs", SearchOption.AllDirectories)).Where(f => !f.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}")).ToArray();
var trees = files.AsParallel().AsOrdered().Select(f => Tree(f, File.ReadAllText(f))).ToArray();
var place = Path.GetDirectoryName(typeof(object).Assembly.Location);
var known = new[] { "System.Private.CoreLib", "System.Runtime", "System.Collections", "System.Linq", "System.Memory", "System.Runtime.InteropServices" }
    .Select(n => MetadataReference.CreateFromFile(Path.Combine(place, n + ".dll")));
var all = CSharpCompilation.Create("rules", trees, known, new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary, concurrentBuild: true));

IEnumerable<INamedTypeSymbol> Types(INamespaceSymbol space) => space.GetMembers().SelectMany(m => m is INamespaceSymbol s ? Types(s) : new[] { (INamedTypeSymbol)m });
IEnumerable<INamedTypeSymbol> Within(INamedTypeSymbol t) => t.GetTypeMembers().SelectMany(Within).Prepend(t);

string Turn()
{
    var refused = new Refused();
    foreach (var tree in all.SyntaxTrees.Where(t => Under(t.FilePath, rules)))
        foreach (var d in all.GetSemanticModel(tree).GetDiagnostics())
            if (d.Severity == DiagnosticSeverity.Error) refused.Say(d.Location, $"{d.Id}: {d.GetMessage(System.Globalization.CultureInfo.InvariantCulture)}");
    if (refused.all.Count > 0) return Told(refused, 0);
    var reached = new Reached(all, refused);
    var ours = Types(all.Assembly.GlobalNamespace).Where(t => t.DeclaringSyntaxReferences.Length > 0).ToArray();
    bool From(INamedTypeSymbol t, string[] folders) => Under(t.DeclaringSyntaxReferences[0].SyntaxTree.FilePath, folders);
    var open = ours.Where(t => t.DeclaredAccessibility == Accessibility.Public && From(t, rules)).ToArray();
    var asked = open.SelectMany(Within).Where(t => t.DeclaredAccessibility == Accessibility.Public).Where(t => t.TypeKind is TypeKind.Class or TypeKind.Struct).Concat(ours.Where(t => t.Name.EndsWith("Run") && From(t, runs))).ToArray();
    foreach (var t in asked) reached.Ask(t, Array.Empty<string>());
    var point = all.GetTypeByMetadataName("UnityEngine.Vector3");
    reached.Ask(point, new[] { ".ctor" });
    reached.Run();
    var enums = open.SelectMany(Within).Where(t => t.TypeKind == TypeKind.Enum && t.DeclaredAccessibility == Accessibility.Public).ToArray();
    string text = new Writer(reached, refused).Whole(asked.Append(point).ToArray(), enums);
    if (refused.all.Count == 0)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(to));
        File.WriteAllText(to + ".new", text);
        File.Move(to + ".new", to, true);
    }
    return Told(refused, reached.methods.Count);
}

string Told(Refused refused, int methods) => JsonSerializer.Serialize(new { fine = refused.all.Count == 0, ms = clock.ElapsedMilliseconds, methods, refused = refused.all.Select(r => $"{r.at} {r.what}") });

string Tried()
{
    try { return Turn(); }
    catch (Exception e) { return JsonSerializer.Serialize(new { fine = false, ms = clock.ElapsedMilliseconds, refused = new[] { $"tools/turn:1 the turner itself stumbled: {e}" } }); }
}

string first = Tried();
Console.WriteLine(first);
if (!args.Contains("--stay")) return first.StartsWith("{\"fine\":true") ? 0 : 1;
while (Console.ReadLine() is { } line)
{
    clock.Restart();
    foreach (var given in JsonDocument.Parse(line).RootElement.GetProperty("texts").EnumerateObject())
    {
        string path = Path.GetFullPath(given.Name), text = given.Value.GetString();
        var was = all.SyntaxTrees.FirstOrDefault(t => t.FilePath == path);
        if (text == null) all = was == null ? all : all.RemoveSyntaxTrees(was);
        else all = was == null ? all.AddSyntaxTrees(Tree(path, text)) : all.ReplaceSyntaxTree(was, Tree(path, text));
    }
    Console.WriteLine(Tried());
}
return 0;
