using System.Diagnostics;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

// Turns every plain file of the game (those core/World compiles) into JavaScript, all together (Still.cs), and says which cannot and where; for each that can, thinks up what to hand its public functions, asks .NET, and writes the same questions in one JavaScript file with .NET's answers beside them, for tools/crossing/crossing.mjs to hold together. .NET is asked as a page would be, with no ship whose deck people walk round (PassengerDecks). Usage: tried <repository> <folder> [file ...], a file as Life/Schooling.cs; with none, every one.
string root = Path.GetFullPath(args[0]), to = Path.GetFullPath(args[1]);
var wanted = (args.Length == 3 && args[2] == "-" ? Console.In.ReadToEnd().Split('\n', StringSplitOptions.RemoveEmptyEntries).Select(f => f.Trim()) : args.Skip(2)).ToHashSet();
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

const int Few = 12;
var asked = trees.Where(t => t.FilePath.StartsWith(scripts)).Select(t => (tree: t, name: t.FilePath[scripts.Length..].Replace('\\', '/')))
    .Where(t => wanted.Count == 0 || wanted.Contains(t.name)).Select(t => (t.name, types: Still.TypesOf(all, t.tree))).ToArray();
var found = asked.ToDictionary(a => a.name, a => new Found { types = a.types.Select(t => t.MetadataName).ToArray() });
if (asked.Length <= Few)
    asked.AsParallel().ForAll(a =>
    {
        try { if (a.types.Length > 0) found[a.name].refused = new Still(all, a.types.Select(t => (t, Array.Empty<string>()))).refused.all.Select(r => $"{r.at} {r.what}").ToArray(); }
        catch (Exception e) { found[a.name].refused = new[] { "the turner fell over: " + e.Message.Split('\n')[0] }; }
    });
else foreach (var (name, wrong) in Still.Fallen(all, asked, types => Still.Alone(all, types))) found[name].refused = new[] { wrong };
Console.Error.WriteLine($"{found.Count} files read and turned in {clock.Elapsed.TotalSeconds:F1} s");

Directory.CreateDirectory(to);
foreach (string old in Directory.GetFiles(to)) File.Delete(old);
var game = typeof(UnityEngine.Vector3).Assembly;
var trials = new Dictionary<string, Trial>();
PassengerWays.Round = (from, to) => new[] { from, to };
foreach (var (name, it) in found.OrderBy(f => f.Key, StringComparer.Ordinal))
{
    if (it.refused.Length > 0 || it.types.Length == 0) continue;
    var trial = Trial.Of($"Trial_{trials.Count}", it.types.Select(t => game.GetType(t)).Where(t => t != null));
    if (trial.asked.Count > 0) trials[name] = trial;
}
Console.Error.WriteLine($"{trials.Count} of them asked in .NET by {clock.Elapsed.TotalSeconds:F1} s");
if (trials.Count > 0)
{
    var with = all.AddSyntaxTrees(trials.Values.Select(t => CSharpSyntaxTree.ParseText(t.Source(), reads, t.name + ".cs", Encoding.UTF8)));
    var left = trials.ToDictionary(t => t.Key, t => t.Value.asked.Select(a => a.name).ToHashSet());
    ISymbol Question(string file, string q) => with.GetTypeByMetadataName(trials[file].name).GetMembers(q)[0];
    Still Asked() => new(with, left.Where(l => l.Value.Count > 0).Select(l => (with.GetTypeByMetadataName(trials[l.Key].name), l.Value.ToArray())));
    var turned = Asked();
    if (turned.refused.all.Count > 0)
    {
        foreach (var (file, names) in left)
            foreach (string n in names.ToArray())
                if (turned.Refused(turned.AllAskedBy(new[] { Question(file, n) })) is var by && (by.sure != null || by.perhaps) && names.Remove(n)) found[file].left.Add($"{trials[file].asked.First(a => a.name == n).of}: {by.sure ?? "a generic given more here than in the game"}");
        turned = Asked();
        if (turned.refused.all.Count > 0) throw new Exception("the questions are not turned: " + string.Join("; ", turned.refused.all.Take(5)));
    }
    File.WriteAllText(Path.Combine(to, "questions.mjs"), turned.text);
    foreach (var (file, names) in left)
        if (names.Count > 0 && turned.LeansOnTheMachine(turned.AllAskedBy(names.Select(n => Question(file, n)))) is var library) found[file].asked = trials[file].asked.Where(a => names.Contains(a.name)).Select(a => (object)new { trial = trials[file].name, a.name, a.of, library, bits = a.answers.Select(BitConverter.SingleToInt32Bits) }).ToArray();
}
File.WriteAllText(Path.Combine(to, "found.json"), JsonSerializer.Serialize(found.OrderBy(f => f.Key, StringComparer.Ordinal).ToDictionary(f => f.Key, f => new { f.Value.refused, f.Value.asked, f.Value.left, types = f.Value.types.Length })));
Console.Error.WriteLine($"done in {clock.Elapsed.TotalSeconds:F1} s");
Environment.Exit(0);

sealed class Found
{
    public string[] types, refused = Array.Empty<string>();
    public object[] asked = Array.Empty<object>();
    public readonly List<string> left = new();
}
