// The process that compiles the C# for unity-compile (scripts.mjs): it holds Unity's own compiler open, takes a compiler's call file a line, and answers a line of JSON with its errors; the assembly it writes holds what others may see and no bodies.
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Emit;
using Microsoft.CodeAnalysis.Text;

static class Scripts
{
    sealed class Loader : IAnalyzerAssemblyLoader
    {
        public void AddDependencyLocation(string fullPath) { }
        public Assembly LoadFromPath(string fullPath) => Assembly.LoadFrom(fullPath);
    }

    static readonly ConcurrentDictionary<string, Lazy<SyntaxTree>> Trees = new();
    static readonly ConcurrentDictionary<string, Lazy<SourceText>> Texts = new();
    static readonly ConcurrentDictionary<string, Lazy<MetadataReference>> References = new();
    static readonly ConcurrentDictionary<string, Lazy<AnalyzerFileReference>> Analyzers = new();
    static readonly Loader AnalyzerLoader = new();

    static T Kept<T>(ConcurrentDictionary<string, Lazy<T>> kept, string key, Func<T> make) => kept.GetOrAdd(key, _ => new Lazy<T>(make)).Value;

    static SourceText Read(string file) => Kept(Texts, file, () => { using var stream = File.OpenRead(file); return SourceText.From(stream, Encoding.UTF8); });

    static SyntaxTree Parse(string file, CSharpParseOptions options, string symbols)
    {
        var text = Read(file);
        bool asks = text.ToString().Contains("#if", StringComparison.Ordinal) || text.ToString().Contains("# if", StringComparison.Ordinal);
        return Kept(Trees, asks ? file + "|" + symbols : file, () => CSharpSyntaxTree.ParseText(text, asks ? options : options.WithPreprocessorSymbols(), file));
    }

    static async Task<string[]> Compile(string call)
    {
        var asked = CSharpCommandLineParser.Default.Parse(new[] { "/noconfig", "@" + call }, Path.GetDirectoryName(call), null);
        if (asked.Errors.Any(e => e.Severity == DiagnosticSeverity.Error)) return asked.Errors.Select(e => e.ToString()).ToArray();
        var parse = asked.ParseOptions.WithDocumentationMode(DocumentationMode.None);
        string symbols = string.Join(",", parse.PreprocessorSymbolNames);
        var trees = new SyntaxTree[asked.SourceFiles.Length];
        Parallel.For(0, trees.Length, i => trees[i] = Parse(asked.SourceFiles[i].Path, parse, symbols));
        var references = asked.MetadataReferences.Select(r => Kept(References, r.Reference, () => (MetadataReference)MetadataReference.CreateFromFile(r.Reference)));
        var options = asked.CompilationOptions.WithAssemblyIdentityComparer(DesktopAssemblyIdentityComparer.Default);
        Compilation compilation = CSharpCompilation.Create(asked.CompilationName, trees, references, options);
        var checks = asked.AnalyzerReferences.Select(a => Kept(Analyzers, a.FilePath, () => new AnalyzerFileReference(a.FilePath, AnalyzerLoader))).ToArray();
        var generators = checks.SelectMany(c => c.GetGenerators(LanguageNames.CSharp)).ToArray();
        IEnumerable<Diagnostic> found = Array.Empty<Diagnostic>();
        if (generators.Length > 0)
        {
            CSharpGeneratorDriver.Create(generators, parseOptions: parse).RunGeneratorsAndUpdateCompilation(compilation, out compilation, out var said);
            found = said;
        }
        var analyzers = checks.SelectMany(c => c.GetAnalyzers(LanguageNames.CSharp)).ToImmutableArray();
        found = found.Concat(analyzers.Length == 0 ? compilation.GetDiagnostics() : await compilation.WithAnalyzers(analyzers, new CompilationWithAnalyzersOptions(null, null, true, false, false)).GetAllDiagnosticsAsync());
        var errors = found.Where(Counts).ToArray();
        if (errors.Length == 0)
        {
            using var written = File.Create(asked.OutputRefFilePath);
            errors = compilation.Emit(written, options: new EmitOptions(metadataOnly: true, includePrivateMembers: false)).Diagnostics.Where(Counts).ToArray();
        }
        return errors.OrderBy(e => e.Location.SourceTree?.FilePath, StringComparer.Ordinal).ThenBy(e => e.Location.SourceSpan.Start).Select(e => CSharpDiagnosticFormatter.Instance.Format(e)).Distinct().ToArray();
    }

    static bool Counts(Diagnostic found) => (found.Severity == DiagnosticSeverity.Error && !found.IsSuppressed) || found.Id == "AD0001" || found.Id == "CS8032" || found.Id == "CS8785";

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
        var running = new List<Task>();
        for (string line; (line = Console.In.ReadLine()) != null;)
        {
            string call = line;
            running.Add(Task.Run(async () =>
            {
                string[] errors;
                try { errors = await Compile(call); }
                catch (Exception e) { errors = new[] { "error HOST: the compiler stopped: " + e.Message.Replace('\n', ' ') }; }
                string answer = JsonSerializer.Serialize(new { call, errors });
                lock (output) output.WriteLine(answer);
            }));
        }
        Task.WaitAll(running.ToArray());
    }
}
