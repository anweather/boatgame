using System.Diagnostics;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Text;

// Turns the game's plain C# into one JavaScript module for the page. Usage: turner <repository> <out.js> <type[:member,member]>... [--with <file.cs>]... [--stay] [--small (names of one or two letters)] [--apart (small structs of numbers taken apart: longer, and several times as fast)]. It reads the very files under unity/Assets/Boat/Scripts and core/UnityMath, writes only what the asked types reach, and refuses, by file and line, whatever it does not know, or with --still says which of the files listed in <out.js> are no longer turned whole (Still.cs), in a few seconds when the files changed are named in place of the types and nothing in them is refused that was not before (--was: a folder of them as they were). With --stay it keeps everything read, says which numbers may be turned (Numbers.cs), and turns again for each line it is told: {"read": [files changed on disk], "tries": [{"file", "at", "was", "now"}]}, the numbers tried in place of those in the files, which it never writes.
var stay = args.Contains("--stay");
var with = args.Select((a, i) => a == "--with" ? Path.GetFullPath(args[i + 1]) : null).Where(f => f != null).ToArray();
var rest = args.Where((a, i) => !a.StartsWith("--") && (i == 0 || args[i - 1] is not ("--with" or "--was"))).ToArray();
string root = Path.GetFullPath(rest[0]), to = Path.GetFullPath(rest[1]);
var asked = rest.Skip(2).ToArray();
var still = args.Contains("--still");
Writer.Shortly = args.Contains("--small");
Writer.TakesApart = args.Contains("--apart");
var clock = Stopwatch.StartNew();
string scripts = Path.Combine(root, "unity/Assets/Boat/Scripts/"), math = Path.Combine(root, "core/UnityMath/");
var files = args.Contains("--everything")
    ? Directory.GetFiles(scripts, "*.cs", SearchOption.AllDirectories).Where(f => !f.Contains("/Editor/")).Concat(Directory.GetFiles(math, "*.cs")).ToArray()
    : Regex.Matches(File.ReadAllText(Path.Combine(root, "core/GameModules.props")), "Include=\"\\$\\((Game|MSBuildThisFileDirectory)\\)([^\"]+)\"")
        .Select(m => Path.Combine(m.Groups[1].Value == "Game" ? scripts : Path.Combine(root, "core/"), m.Groups[2].Value)).Where(File.Exists).Distinct().Where(f => !OnlyNet(f)).ToArray();
bool OnlyNet(string f) => f.StartsWith(Path.Combine(root, "core/World/")) && File.ReadAllText(f).Contains("using System.Numerics;");
var reads = new CSharpParseOptions(LanguageVersion.CSharp9, DocumentationMode.None);
SyntaxTree Tree(string f) => CSharpSyntaxTree.ParseText(SourceText.From(File.ReadAllText(f), Encoding.UTF8), reads, f);
var trees = files.Concat(with).ToArray().AsParallel().AsOrdered().Select(Tree).ToArray();
var place = Path.GetDirectoryName(typeof(object).Assembly.Location);
var known = new[] { "System.Private.CoreLib", "System.Runtime", "System.Collections", "System.Linq", "System.Threading", "System.Threading.Thread", "System.Threading.Tasks.Parallel", "System.Collections.Concurrent", "System.Runtime.InteropServices", "System.Memory", "System.Console", "System.Diagnostics.StackTrace", "System.Text.RegularExpressions" }
    .Select(n => Path.Combine(place, n + ".dll")).Where(File.Exists).Select(f => MetadataReference.CreateFromFile(f));
var all = CSharpCompilation.Create("game", trees, known, new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary, allowUnsafe: true, concurrentBuild: true));

if (still)
{
    var listed = File.ReadAllLines(to).Where(l => l != "" && l[0] != '#').Select(l => Path.Combine(scripts, l)).ToHashSet();
    var changed = asked.Select(a => Path.Combine(scripts, a)).ToHashSet();
    string was = args.SkipWhile(a => a != "--was").Skip(1).FirstOrDefault();
    CSharpCompilation Before()
    {
        var before = all;
        foreach (var t in all.SyntaxTrees.Where(t => changed.Contains(t.FilePath)).ToArray())
        {
            string old = Path.Combine(was, t.FilePath[scripts.Length..]);
            before = File.Exists(old) ? before.ReplaceSyntaxTree(t, CSharpSyntaxTree.ParseText(SourceText.From(File.ReadAllText(old), Encoding.UTF8), reads, t.FilePath)) : before.RemoveSyntaxTrees(t);
        }
        return before;
    }
    bool Stands()
    {
        var now = Still.RefusedIn(all, changed);
        if (now.Count == 0) return true;
        if (was == null || now.Any(m => listed.Contains(m.Value))) return false;
        var before = Still.MembersIn(Before(), changed);
        return now.Keys.All(m => !before.TryGetValue(m, out bool refused) || refused);
    }
    var fallen = changed.Count > 0 && Stands() ? new()
        : Still.Fallen(all, all.SyntaxTrees.Where(t => listed.Contains(t.FilePath)).Select(t => (t.FilePath[scripts.Length..].Replace('\\', '/'), Still.TypesOf(all, t))).ToArray(), types => Still.Alone(all, types));
    Console.WriteLine(JsonSerializer.Serialize(new { ms = clock.ElapsedMilliseconds, fallen }));
    return 0;
}

var fresh = new HashSet<string>();

string Turn()
{
    var refused = new Refused();
    var reached = new Reached(all, refused);
    var types = asked.Select(a => all.GetTypeByMetadataName(a.Split(':')[0]) ?? throw new Exception($"no type {a} in the files read")).ToArray();
    for (int i = 0; i < types.Length; i++) reached.Ask(types[i], asked[i].Contains(':') ? asked[i].Split(':')[1].Split(',') : Array.Empty<string>());
    reached.Run();
    foreach (var t in all.SyntaxTrees.Where(t => fresh.Contains(t.FilePath)))
        foreach (var d in t.GetDiagnostics().Concat(reached.bodies.Keys.Any(s => s.DeclaringSyntaxReferences.Any(r => r.SyntaxTree == t)) ? reached.Model(t).GetDiagnostics() : Enumerable.Empty<Diagnostic>()))
            if (d.Severity == DiagnosticSeverity.Error) refused.Say(t.GetRoot().FindNode(d.Location.SourceSpan), d.GetMessage());
    string text = new Writer(reached, refused).Whole(types, asked);
    bool fine = refused.all.Count == 0;
    if (fine)
    {
        File.WriteAllText(to + ".new", text);
        File.Move(to + ".new", to, true);
    }
    return JsonSerializer.Serialize(new { fine, ms = clock.ElapsedMilliseconds, files = trees.Length, methods = reached.methods.Count, bytes = Encoding.UTF8.GetByteCount(text), refused = refused.all.Select(r => $"{r.at} {r.what}"), numbers = stay ? Numbers.Of(reached, types.SelectMany((t, i) => asked[i].Contains(':') ? asked[i].Split(':')[1].Split(',').SelectMany(n => t.GetMembers(n)) : t.GetMembers())) : null });
}

string Tried()
{
    try { return Turn(); }
    catch (Exception e) { return JsonSerializer.Serialize(new { fine = false, ms = clock.ElapsedMilliseconds, refused = new[] { e.ToString() } }); }
}

string first = Tried();
Console.WriteLine(first);
var tried = new HashSet<string>();
if (!stay) return first.StartsWith("{\"fine\":true") ? 0 : 1;
while (Console.ReadLine() is { } line)
{
    clock.Restart();
    var told = JsonSerializer.Deserialize<Told>(line, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
    var tries = (told.Tries ?? Array.Empty<Try>()).ToLookup(t => Path.GetFullPath(t.File));
    var again = (told.Read ?? Array.Empty<string>()).Select(Path.GetFullPath).Concat(tried).Concat(tries.Select(t => t.Key)).ToHashSet();
    tried = tries.Select(t => t.Key).ToHashSet();
    fresh.Clear();
    foreach (var was in all.SyntaxTrees.Where(t => again.Contains(Path.GetFullPath(t.FilePath))).ToArray())
    {
        string text = File.ReadAllText(was.FilePath);
        foreach (var t in tries[Path.GetFullPath(was.FilePath)].OrderByDescending(t => t.At))
            if (t.At + t.Was.Length <= text.Length && text.Substring(t.At, t.Was.Length) == t.Was) text = text[..t.At] + t.Now + text[(t.At + t.Was.Length)..];
        fresh.Add(was.FilePath);
        all = all.ReplaceSyntaxTree(was, CSharpSyntaxTree.ParseText(SourceText.From(text, Encoding.UTF8), reads, was.FilePath));
    }
    Console.WriteLine(Tried());
}
return 0;

sealed record Try(string File, int At, string Was, string Now);
sealed record Told(string[] Read, Try[] Tries);
