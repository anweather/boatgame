// The process that compiles the shaders for unity-compile (shaders.mjs): it holds Microsoft's compiler open as Unity ships it, takes a variant a line, expands its includes from the project and the packages, compiles each different text once, and answers a line of JSON with its errors and the seconds it took. Asked for the older compiler (d3dcompiler_47.dll, a part of Windows and what Unity itself uses), it gives that the same expanded text; on Linux by a process of Wine's a variant (OlderHost.c).
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading;

static unsafe class Shaders
{
    sealed class Asked
    {
        public string call { get; set; }
        public string file { get; set; }
        public string text { get; set; }
        public string entry { get; set; }
        public string profile { get; set; }
        public string[] defines { get; set; }
        public string[] options { get; set; }
        public string older { get; set; }
        public bool again { get; set; }
    }

    [StructLayout(LayoutKind.Sequential)]
    struct Buffer
    {
        public void* Data;
        public nuint Size;
        public uint Encoding;
    }

    [StructLayout(LayoutKind.Sequential)]
    struct Handler
    {
        public void** Table;
    }

    const uint Utf8 = 65001;
    const int NotFound = unchecked((int)0x80070002);
    static readonly Guid CompilerClass = new("73e22d93-e6ce-47f3-b5bf-f0664f39c1b0"), CompilerFace = new("228B4687-5A6A-4730-900C-9702B2203F54");
    static readonly Guid UtilsClass = new("6245D6AF-66E0-48FD-80B4-4D271796748C"), UtilsFace = new("4605C4CB-2019-492A-ADA4-65F20BB7D67F");
    static readonly Guid ResultFace = new("58346CDA-DDE7-4497-9461-6F87AF5E0659"), UnknownFace = new("00000000-0000-0000-C000-000000000046"), HandlerFace = new("7f61fc7d-950d-467f-b3e3-3c02fb49187c");
    static readonly ConcurrentDictionary<string, byte[]> Files = new();
    static readonly ConcurrentDictionary<string, Lazy<(string[] errors, double seconds)>> Compiled = new();
    const uint AsUnityAsks = 0x9000;
    static delegate* unmanaged<void*, nuint, byte*, void*, void*, byte*, byte*, uint, uint, void**, void**, int> olderCompile;
    static double longest;
    static string olderDll, wine, olderHost, winePrefix;
    static readonly Regex WithPragmas = new(@"^([ \t]*#[ \t]*)include_with_pragmas\b", RegexOptions.Multiline | RegexOptions.Compiled);
    static readonly Regex Joined = new(@"\b(\w+)##Array\b", RegexOptions.Compiled);
    static Dictionary<string, string> packages;
    static string project, kept, made;
    static delegate* unmanaged[Cdecl]<Guid*, Guid*, void**, int> create;
    static Handler* handler;
    static void* utils;
    static int compiledHere;

    static void* Slot(void* face, int at) => (*(void***)face)[at];
    static void Release(void* face) { if (face != null) ((delegate* unmanaged<void*, uint>)Slot(face, 2))(face); }

    static byte[] Wide(string text) => (OperatingSystem.IsWindows() ? Encoding.Unicode : Encoding.UTF32).GetBytes(text + "\0");

    static string FromWide(void* text)
    {
        if (OperatingSystem.IsWindows()) return new string((char*)text);
        int length = 0;
        while (((int*)text)[length] != 0) length++;
        return Encoding.UTF32.GetString((byte*)text, length * 4);
    }

    static string Placed(string asked)
    {
        string name = asked.Replace('\\', '/');
        int at = name.LastIndexOf("Packages/com.", StringComparison.Ordinal);
        if (at >= 0)
        {
            string inside = name.Substring(at + 9), package = inside.Substring(0, inside.IndexOf('/') is var slash && slash > 0 ? slash : inside.Length);
            return packages.TryGetValue(package, out string folder) ? folder + inside.Substring(package.Length) : null;
        }
        if (File.Exists(name)) return name;
        at = name.LastIndexOf("Assets/", StringComparison.Ordinal);
        return at >= 0 && File.Exists(project + "/" + name.Substring(at)) ? project + "/" + name.Substring(at) : null;
    }

    static byte[] Read(string asked) => Files.GetOrAdd(asked, name =>
    {
        string file = Placed(name);
        return file == null || !File.Exists(file) ? null : Encoding.UTF8.GetBytes(Joined.Replace(WithPragmas.Replace(File.ReadAllText(file), "$1include"), "BOAT_JOINED($1, Array)"));
    });

    [UnmanagedCallersOnly]
    static int Query(void* self, Guid* face, void** given)
    {
        bool known = *face == UnknownFace || *face == HandlerFace;
        *given = known ? self : null;
        return known ? 0 : unchecked((int)0x80004002);
    }

    [UnmanagedCallersOnly]
    static uint Count(void* self) => 1;

    [UnmanagedCallersOnly]
    static int Load(void* self, void* name, void** blob)
    {
        *blob = null;
        try
        {
            byte[] text = Read(FromWide(name));
            if (text == null) return NotFound;
            fixed (byte* data = text.Length == 0 ? new byte[1] : text) return ((delegate* unmanaged<void*, void*, uint, uint, void**, int>)Slot(utils, 6))(utils, data, (uint)text.Length, Utf8, blob);
        }
        catch { return NotFound; }
    }

    static void* Made(Guid type, Guid face)
    {
        void* made = null;
        int code = create(&type, &face, &made);
        if (code != 0) throw new InvalidOperationException($"DxcCreateInstance: {code:x8}");
        return made;
    }

    static string TextOf(void* blob)
    {
        if (blob == null) return "";
        byte* data = (byte*)((delegate* unmanaged<void*, void*>)Slot(blob, 3))(blob);
        int size = (int)((delegate* unmanaged<void*, nuint>)Slot(blob, 4))(blob);
        while (size > 0 && data[size - 1] == 0) size--;
        string text = data == null ? "" : Encoding.UTF8.GetString(data, size);
        Release(blob);
        return text;
    }

    static (bool fine, string said, string made) Run(string text, IEnumerable<string> arguments, bool wantsText)
    {
        void* compiler = Made(CompilerClass, CompilerFace), result = null;
        var pins = arguments.Select(a => GCHandle.Alloc(Wide(a), GCHandleType.Pinned)).ToArray();
        try
        {
            byte[] bytes = Encoding.UTF8.GetBytes(text);
            void** list = stackalloc void*[pins.Length];
            for (int i = 0; i < pins.Length; i++) list[i] = (void*)pins[i].AddrOfPinnedObject();
            Guid face = ResultFace;
            fixed (byte* data = bytes)
            {
                var source = new Buffer { Data = data, Size = (nuint)bytes.Length, Encoding = Utf8 };
                int code = ((delegate* unmanaged<void*, Buffer*, void**, uint, void*, Guid*, void**, int>)Slot(compiler, 3))(compiler, &source, list, (uint)pins.Length, handler, &face, &result);
                if (code != 0) return (false, $"error: the shader compiler gave {code:x8}", "");
            }
            int status = 0;
            ((delegate* unmanaged<void*, int*, int>)Slot(result, 3))(result, &status);
            void* blob = null;
            ((delegate* unmanaged<void*, void**, int>)Slot(result, 5))(result, &blob);
            string said = TextOf(blob), made = "";
            if (wantsText && status == 0)
            {
                blob = null;
                ((delegate* unmanaged<void*, void**, int>)Slot(result, 4))(result, &blob);
                made = TextOf(blob);
            }
            return (status == 0, said, made);
        }
        finally
        {
            foreach (var pin in pins) pin.Free();
            Release(result);
            Release(compiler);
        }
    }

    static string[] ErrorsIn(string said, bool fine) => said.Split('\n').Where(l => l.Contains("error:") && !l.Contains("error: validation errors")).DefaultIfEmpty(fine ? null : "error: " + said.Trim()).Where(l => l != null).Distinct().ToArray();

    static (bool fine, string said) RunOlder(string text, string entry, string profile)
    {
        byte[] bytes = Encoding.UTF8.GetBytes(text), name = Encoding.UTF8.GetBytes("expanded.hlsl\0"), main = Encoding.UTF8.GetBytes(entry + "\0"), target = Encoding.UTF8.GetBytes(profile + "\0");
        void* code = null, said = null;
        fixed (byte* data = bytes, file = name, begin = main, model = target)
        {
            int got = olderCompile(data, (nuint)bytes.Length, file, null, null, begin, model, AsUnityAsks, 0, &code, &said);
            Release(code);
            string words = TextOf(said);
            return (got == 0, got == 0 ? "" : words == "" ? $"error: the older compiler gave {got:x8}" : words);
        }
    }

    static string[] OlderErrorsIn(string said) => said.Split('\n').Select(l => l.Trim()).Where(l => l.Contains("error ") || l.StartsWith("error:")).Select(l => Regex.Replace(l, @"^(.*?)\((\d+),(\d+)[^)]*\): error (.*)$", "$1:$2:$3: error: $4")).DefaultIfEmpty("error: " + said.Trim()).Distinct().ToArray();

    static (bool ended, bool fine, string said) RunOlderWithin(string text, string entry, string profile)
    {
        (bool fine, string said) got = default;
        var thread = new Thread(() => { got = RunOlder(text, entry, profile); }, 256 << 20) { IsBackground = true };
        thread.Start();
        return thread.Join(TimeSpan.FromSeconds(longest)) ? (true, got.fine, got.said) : (false, false, "");
    }

    static (bool ended, bool fine, string said, double seconds) RunOlderByWine(string key, string text, string entry, string profile)
    {
        string file = Path.Combine(winePrefix, key + ".hlsl"), answer = Path.Combine(winePrefix, key + ".answer");
        File.WriteAllText(file, text, new UTF8Encoding(false));
        File.Delete(answer);
        var start = new ProcessStartInfo("/bin/sh") { UseShellExecute = false };
        foreach (string word in new[] { "-c", "exec \"$0\" \"$@\" < /dev/null > /dev/null 2>&1", wine, olderHost, olderDll, file, entry, profile, "0x" + AsUnityAsks.ToString("x"), answer }) start.ArgumentList.Add(word);
        start.Environment.Clear();
        foreach (var (name, value) in new[] { ("HOME", winePrefix), ("PATH", "/usr/bin:/bin"), ("WINEPREFIX", winePrefix), ("WINEDEBUG", "-all"), ("WINEDLLOVERRIDES", "mscoree,mshtml=") }) start.Environment[name] = value;
        try
        {
            using var process = Process.Start(start);
            if (!process.WaitForExit((int)(longest * 1000.0))) { process.Kill(true); return (false, false, "", longest); }
            if (!File.Exists(answer)) return (true, false, $"error: the older compiler stopped ({process.ExitCode})", 0.0);
            string[] lines = File.ReadAllText(answer).Split('\n', 2), first = lines[0].Split(' ');
            return (true, first[0] == "1", lines[1], double.Parse(first[1], System.Globalization.CultureInfo.InvariantCulture));
        }
        finally { File.Delete(file); File.Delete(answer); }
    }

    static (string[] errors, double seconds) Compile(Asked asked)
    {
        string[] shape = new[] { "-T", asked.profile, "-E", asked.entry }.Concat(asked.options).ToArray();
        var expanded = Run(asked.text, new[] { asked.file }.Concat(shape).Concat(asked.defines.SelectMany(d => new[] { "-D", d })).Concat(new[] { "-P", "-Fi", "expanded.hlsl" }), true);
        if (!expanded.fine) return (ErrorsIn(expanded.said, false), 0.0);
        string key = Convert.ToHexString(SHA1.HashData(Encoding.UTF8.GetBytes(made + "\0" + string.Join("\0", shape) + "\0" + asked.older + "\0" + expanded.made)));
        string file = Path.Combine(kept, key + ".txt");
        if (asked.again) { Compiled.TryRemove(key, out var _); File.Delete(file); }
        return Compiled.GetOrAdd(key, _ => new Lazy<(string[], double)>(() =>
        {
            if (File.Exists(file)) { File.SetLastWriteTimeUtc(file, DateTime.UtcNow); string[] kept = File.ReadAllLines(file); return (kept.Skip(1).ToArray(), double.Parse(kept[0], System.Globalization.CultureInfo.InvariantCulture)); }
            Interlocked.Increment(ref compiledHere);
            var clock = Stopwatch.StartNew();
            double took = -1.0;
            string[] errors;
            if (asked.older != null)
            {
                double own = 0.0;
                bool ended, fine;
                string said;
                if (wine == null) (ended, fine, said) = RunOlderWithin(expanded.made, asked.entry, asked.older);
                else (ended, fine, said, own) = RunOlderByWine(key, expanded.made, asked.entry, asked.older);
                if (!ended) return (Array.Empty<string>(), longest);
                errors = fine ? Array.Empty<string>() : OlderErrorsIn(said);
                if (wine != null) took = own;
            }
            else
            {
                var whole = Run(expanded.made, new[] { asked.file }.Concat(shape), false);
                errors = whole.fine ? Array.Empty<string>() : ErrorsIn(whole.said, false);
            }
            double seconds = Math.Round(took >= 0.0 ? took : clock.Elapsed.TotalSeconds, 1);
            File.WriteAllLines(file, errors.Prepend(seconds.ToString(System.Globalization.CultureInfo.InvariantCulture)));
            return (errors, seconds);
        })).Value;
    }

    static void Main(string[] args)
    {
        packages = JsonSerializer.Deserialize<Dictionary<string, string>>(File.ReadAllText(args[1]));
        project = args[2];
        kept = args[3];
        made = args[4];
        if (args.Length > 9) (olderDll, wine, olderHost, winePrefix) = (args[5], args[7], args[8], args[9]);
        else if (args.Length > 5 && args[5] != "")
            olderCompile = (delegate* unmanaged<void*, nuint, byte*, void*, void*, byte*, byte*, uint, uint, void**, void**, int>)NativeLibrary.GetExport(NativeLibrary.Load(args[5]), "D3DCompile");
        longest = args.Length > 6 ? double.Parse(args[6], System.Globalization.CultureInfo.InvariantCulture) : 600.0;
        Directory.CreateDirectory(kept);
        create = (delegate* unmanaged[Cdecl]<Guid*, Guid*, void**, int>)NativeLibrary.GetExport(NativeLibrary.Load(args[0]), "DxcCreateInstance");
        utils = Made(UtilsClass, UtilsFace);
        handler = (Handler*)NativeMemory.Alloc((nuint)sizeof(Handler));
        handler->Table = (void**)NativeMemory.Alloc((nuint)(4 * sizeof(void*)));
        handler->Table[0] = (delegate* unmanaged<void*, Guid*, void**, int>)&Query;
        handler->Table[1] = (delegate* unmanaged<void*, uint>)&Count;
        handler->Table[2] = (delegate* unmanaged<void*, uint>)&Count;
        handler->Table[3] = (delegate* unmanaged<void*, void*, void**, int>)&Load;
        var output = new StreamWriter(Console.OpenStandardOutput(), new UTF8Encoding(false)) { AutoFlush = true };
        var asks = new BlockingCollection<string>();
        var workers = Enumerable.Range(0, Environment.ProcessorCount).Select(_ => new Thread(() =>
        {
            foreach (string line in asks.GetConsumingEnumerable())
            {
                var asked = JsonSerializer.Deserialize<Asked>(line);
                string[] errors;
                double seconds = 0.0;
                try { (errors, seconds) = Compile(asked); }
                catch (Exception e) { errors = new[] { "error: the shader compiler stopped: " + e.Message }; }
                string answer = JsonSerializer.Serialize(new { asked.call, errors, seconds, compiled = compiledHere });
                lock (output) output.WriteLine(answer);
            }
        }, 64 << 20)).ToArray();
        foreach (var w in workers) w.Start();
        for (string line; (line = Console.In.ReadLine()) != null;) asks.Add(line);
        asks.CompleteAdding();
        foreach (var w in workers) w.Join();
        output.Flush();
        Environment.Exit(0);
    }
}
