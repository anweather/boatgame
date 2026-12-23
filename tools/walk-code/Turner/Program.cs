using System.Diagnostics;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Text;

// Turns the game's plain C# into one JavaScript module for the page. Usage: turner <repository> <out.js> <type[:member,member]>... [--with <file.cs>]... [--stay] [--small (names of one or two letters)] [--apart (small structs of numbers taken apart: longer, and several times as fast)]. It reads the very files under unity/Assets/Boat/Scripts and core/UnityMath, writes only what the asked types reach, and refuses, by file and line, whatever it does not know. With --stay it keeps everything read, and turns again for each path of a changed file it is told, a line each.
var stay = args.Contains("--stay");
var with = args.Select((a, i) => a == "--with" ? Path.GetFullPath(args[i + 1]) : null).Where(f => f != null).ToArray();
var rest = args.Where((a, i) => !a.StartsWith("--") && (i == 0 || args[i - 1] != "--with")).ToArray();
string root = Path.GetFullPath(rest[0]), to = Path.GetFullPath(rest[1]);
var asked = rest.Skip(2).ToArray();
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
var known = new[] { "System.Private.CoreLib", "System.Runtime", "System.Collections", "System.Linq", "System.Threading", "System.Threading.Thread", "System.Collections.Concurrent", "System.Runtime.InteropServices", "System.Memory", "System.Console", "System.Diagnostics.StackTrace", "System.Text.RegularExpressions" }
    .Select(n => Path.Combine(place, n + ".dll")).Where(File.Exists).Select(f => MetadataReference.CreateFromFile(f));
var all = CSharpCompilation.Create("game", trees, known, new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary, allowUnsafe: true, concurrentBuild: true));

string Turn()
{
    var refused = new Refused();
    var reached = new Reached(all, refused);
    var types = asked.Select(a => all.GetTypeByMetadataName(a.Split(':')[0]) ?? throw new Exception($"no type {a} in the files read")).ToArray();
    for (int i = 0; i < types.Length; i++) reached.Ask(types[i], asked[i].Contains(':') ? asked[i].Split(':')[1].Split(',') : Array.Empty<string>());
    reached.Run();
    string text = new Writer(reached, refused).Whole(types, asked);
    bool fine = refused.all.Count == 0;
    if (fine)
    {
        File.WriteAllText(to + ".new", text);
        File.Move(to + ".new", to, true);
    }
    return JsonSerializer.Serialize(new { fine, ms = clock.ElapsedMilliseconds, files = trees.Length, methods = reached.methods.Count, bytes = Encoding.UTF8.GetByteCount(text), refused = refused.all.Select(r => $"{r.at} {r.what}") });
}

string Tried()
{
    try { return Turn(); }
    catch (Exception e) { return JsonSerializer.Serialize(new { fine = false, ms = clock.ElapsedMilliseconds, refused = new[] { e.ToString() } }); }
}

string first = Tried();
Console.WriteLine(first);
if (!stay) return first.StartsWith("{\"fine\":true") ? 0 : 1;
while (Console.ReadLine() is { } line)
{
    clock.Restart();
    string changed = Path.GetFullPath(line.Trim());
    if (all.SyntaxTrees.FirstOrDefault(t => t.FilePath == changed) is { } was) all = all.ReplaceSyntaxTree(was, Tree(changed));
    Console.WriteLine(Tried());
}
return 0;
