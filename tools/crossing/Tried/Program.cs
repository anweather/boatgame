using System.Collections.Concurrent;
using System.Diagnostics;
using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

// Turns every plain file of the game (those core/World compiles) into JavaScript, each alone, and says which cannot and where; for each that can, thinks up what to hand its public functions, asks .NET, and writes the same questions in JavaScript with .NET's answers beside them, for tools/crossing/crossing.mjs to hold together. Usage: tried <repository> <folder> [file ...], a file as Life/Schooling.cs; with none, every one.
string root = Path.GetFullPath(args[0]), to = Path.GetFullPath(args[1]);
var wanted = args.Skip(2).ToHashSet();
var clock = Stopwatch.StartNew();
string scripts = Path.GetFullPath(Path.Combine(root, "unity/Assets/Boat/Scripts/")), core = Path.GetFullPath(Path.Combine(root, "core/"));
var files = Regex.Matches(File.ReadAllText(Path.Combine(core, "GameModules.props")), "Include=\"\\$\\((Game|MSBuildThisFileDirectory)\\)([^\"]+)\"")
    .Select(m => Path.GetFullPath(Path.Combine(m.Groups[1].Value == "Game" ? scripts : core, m.Groups[2].Value))).Where(File.Exists).Distinct().ToArray();
var reads = new CSharpParseOptions(LanguageVersion.CSharp9, DocumentationMode.None);
var trees = files.AsParallel().AsOrdered().Select(f => CSharpSyntaxTree.ParseText(Microsoft.CodeAnalysis.Text.SourceText.From(File.ReadAllText(f), Encoding.UTF8), reads, f)).ToArray();
var place = Path.GetDirectoryName(typeof(object).Assembly.Location);
var known = new[] { "System.Private.CoreLib", "System.Runtime", "System.Collections", "System.Linq", "System.Threading", "System.Threading.Thread", "System.Threading.Tasks.Parallel", "System.Collections.Concurrent", "System.Runtime.InteropServices", "System.Memory", "System.Console", "System.Diagnostics.StackTrace", "System.Text.RegularExpressions" }
    .Select(n => Path.Combine(place, n + ".dll")).Where(File.Exists).Select(f => MetadataReference.CreateFromFile(f)).ToArray();
var options = new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary, allowUnsafe: true, concurrentBuild: true);
var all = CSharpCompilation.Create("game", trees, known, options);

const BindingFlags Inner = BindingFlags.NonPublic | BindingFlags.Instance;
var sharedModels = typeof(Reached).GetField("models", Inner) ?? throw new Exception("Reached (tools/walk-code/Turner) has no field models any more");
var leftToRead = typeof(Reached).GetField("left", Inner) ?? throw new Exception("Reached (tools/walk-code/Turner) has no field left any more");
var readOne = typeof(Reached).GetMethod("One", Inner) ?? throw new Exception("Reached (tools/walk-code/Turner) has no method One any more");

(string text, string[] refused) Turned(CSharpCompilation from, IEnumerable<(string type, string[] only)> asked, bool toTheEnd = true)
{
    try
    {
        var refused = new Refused();
        var reached = new Reached(from, refused);
        sharedModels.SetValue(reached, Models.Of(from));
        var types = asked.Select(a => (type: from.GetTypeByMetadataName(a.type), a.only)).ToArray();
        foreach (var (type, only) in types) reached.Ask(type, only);
        var left = (Queue<ISymbol>)leftToRead.GetValue(reached);
        var one = readOne.CreateDelegate<Action<ISymbol>>(reached);
        while (!toTheEnd && left.Count > 0 && refused.all.Count == 0) one(left.Dequeue());
        if (refused.all.Count > 0 && !toTheEnd) return (null, refused.all.Select(r => $"{r.at} {r.what}").ToArray());
        reached.Run();
        string text = new Writer(reached, refused).Whole(types.Select(t => t.type).ToArray(), asked.Select(a => a.only.Length > 0 ? $"{a.type}:{string.Join(",", a.only)}" : a.type).ToArray());
        return (text, refused.all.Select(r => $"{r.at} {r.what}").ToArray());
    }
    catch (Exception e) { return (null, new[] { "the turner fell over: " + e.Message.Split('\n')[0] }); }
}

var asked = trees.Where(t => t.FilePath.StartsWith(scripts)).Select(t => (tree: t, name: t.FilePath[scripts.Length..].Replace('\\', '/')))
    .Where(t => wanted.Count == 0 || wanted.Contains(t.name)).ToArray();
var found = new ConcurrentDictionary<string, Found>();
Parallel.ForEach(Partitioner.Create(asked, true), one =>
{
    var model = all.GetSemanticModel(one.tree);
    var types = one.tree.GetRoot().DescendantNodes(n => n is not TypeDeclarationSyntax).OfType<TypeDeclarationSyntax>()
        .Select(d => (INamedTypeSymbol)model.GetDeclaredSymbol(d)).Where(t => t.TypeKind is TypeKind.Class or TypeKind.Struct).ToArray();
    var it = new Found { types = types.Select(t => t.MetadataName).Distinct().ToArray() };
    if (it.types.Length > 0) it.refused = Turned(all, it.types.Select(t => (t, Array.Empty<string>())), wanted.Count > 0).refused;
    found[one.name] = it;
});
Console.Error.WriteLine($"{found.Count} files read and turned in {clock.Elapsed.TotalSeconds:F1} s");

Directory.CreateDirectory(to);
foreach (string old in Directory.GetFiles(to)) File.Delete(old);
var game = typeof(UnityEngine.Vector3).Assembly;
var trials = new Dictionary<string, Trial>();
foreach (var (name, it) in found.OrderBy(f => f.Key, StringComparer.Ordinal))
{
    if (it.refused.Length > 0 || it.types.Length == 0) continue;
    var trial = Trial.Of($"Trial_{trials.Count}", it.types.Select(t => game.GetType(t)).Where(t => t != null));
    if (trial.asked.Count > 0) trials[name] = trial;
}
Console.Error.WriteLine($"{trials.Count} of them asked in .NET by {clock.Elapsed.TotalSeconds:F1} s");
var with = all.AddSyntaxTrees(trials.Values.Select(t => CSharpSyntaxTree.ParseText(t.Source(), reads, t.name + ".cs", Encoding.UTF8)));
Parallel.ForEach(trials, pair =>
{
    var (name, trial) = pair;
    var names = trial.asked.Select(a => a.name).ToArray();
    var (text, refused) = Turned(with, new[] { (trial.name, names) });
    if (refused.Length > 0)
    {
        names = names.Where(n => { var one = Turned(with, new[] { (trial.name, new[] { n }) }); if (one.refused.Length > 0) found[name].left.Add(one.refused[0]); return one.refused.Length == 0; }).ToArray();
        if (names.Length == 0) return;
        (text, refused) = Turned(with, new[] { (trial.name, names) });
        if (refused.Length > 0) return;
    }
    string at = trial.name.ToLowerInvariant();
    File.WriteAllText(Path.Combine(to, at + ".mjs"), text);
    var net = trial.asked.Where(a => names.Contains(a.name)).ToArray();
    File.WriteAllText(Path.Combine(to, at + ".json"), JsonSerializer.Serialize(net.Select(a => new { a.name, a.of, bits = a.answers.Select(BitConverter.SingleToInt32Bits) })));
    found[name].trial = at;
});
File.WriteAllText(Path.Combine(to, "found.json"), JsonSerializer.Serialize(found.OrderBy(f => f.Key, StringComparer.Ordinal).ToDictionary(f => f.Key, f => new { f.Value.refused, f.Value.trial, f.Value.left, types = f.Value.types.Length })));
Console.Error.WriteLine($"done in {clock.Elapsed.TotalSeconds:F1} s");
Environment.Exit(0);

sealed class Found
{
    public string[] types, refused = Array.Empty<string>();
    public string trial;
    public readonly ConcurrentBag<string> left = new();
}

static class Models
{
    [ThreadStatic] static CSharpCompilation of;
    [ThreadStatic] static Dictionary<SyntaxTree, SemanticModel> kept;

    public static Dictionary<SyntaxTree, SemanticModel> Of(CSharpCompilation from)
    {
        if (of != from) (of, kept) = (from, new Dictionary<SyntaxTree, SemanticModel>());
        return kept;
    }
}
