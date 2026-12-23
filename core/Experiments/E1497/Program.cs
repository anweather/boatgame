// Experiment #1497: reads the runtime's method-load events of a test run (EventPipe .nettrace files) and, through each assembly's portable PDB, names the source files whose methods ran, with how many methods of each, as JSON.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using System.Text.Json;
using Microsoft.Diagnostics.Tracing;

static class Program
{
    static int Main(string[] args)
    {
        var root = Path.GetFullPath(args[0]);
        var output = args[1];
        var modules = new Dictionary<long, string>();
        var ran = new HashSet<(string module, int token)>();
        foreach (var trace in args.Skip(2))
        {
            var seen = new Dictionary<long, string>();
            var pending = new List<(long module, int token)>();
            using var source = new EventPipeEventSource(trace);
            source.Clr.LoaderModuleLoad += e => seen[e.ModuleID] = e.ModuleILPath;
            source.Clr.MethodLoadVerbose += e => pending.Add((e.ModuleID, e.MethodToken));
            source.Clr.MethodLoad += e => pending.Add((e.ModuleID, e.MethodToken));
            try { source.Process(); } catch (Exception e) when (e.Message.Contains("past end")) { Console.WriteLine($"{Path.GetFileName(trace)}: cut short, read up to its end"); }
            foreach (var (module, token) in pending)
                if (seen.TryGetValue(module, out var dll) && !string.IsNullOrEmpty(dll)) ran.Add((dll, token));
        }
        var files = new SortedDictionary<string, int>(StringComparer.Ordinal);
        foreach (var group in ran.GroupBy(x => x.module))
        {
            var pdb = Path.ChangeExtension(group.Key, ".pdb");
            if (!File.Exists(pdb)) continue;
            using var stream = File.OpenRead(pdb);
            MetadataReaderProvider provider;
            try { provider = MetadataReaderProvider.FromPortablePdbStream(stream); } catch (BadImageFormatException) { continue; }
            using (provider)
            {
                var reader = provider.GetMetadataReader();
                foreach (var (_, token) in group)
                {
                    if (token >> 24 != 0x06) continue;
                    var handle = MetadataTokens.MethodDefinitionHandle(token & 0xFFFFFF);
                    if (MetadataTokens.GetRowNumber(handle) > reader.MethodDebugInformation.Count) continue;
                    var info = reader.GetMethodDebugInformation(handle);
                    var documents = new HashSet<DocumentHandle>();
                    foreach (var p in info.GetSequencePoints()) if (!p.IsHidden) documents.Add(p.Document);
                    foreach (var d in documents)
                    {
                        var name = reader.GetString(reader.GetDocument(d).Name);
                        if (!Path.IsPathRooted(name) || !name.StartsWith(root)) continue;
                        var rel = Path.GetRelativePath(root, Path.GetFullPath(name)).Replace('\\', '/');
                        if (rel.StartsWith("..")) continue;
                        files[rel] = files.TryGetValue(rel, out var n) ? n + 1 : 1;
                    }
                }
            }
        }
        File.WriteAllText(output, JsonSerializer.Serialize(files, new JsonSerializerOptions { WriteIndented = true }) + "\n");
        Console.WriteLine($"{ran.Count} methods ran, {files.Count} files of the repository");
        return 0;
    }
}
