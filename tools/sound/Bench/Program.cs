using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

// The bench to listen on (brief 221), without Unity: "serve <root> <town folder> <port>" answers the page on this machine only (which places there are, what the ears hear now by the game's rules, the clips, a level kept into EarLevels.cs), "render <root> <town folder> <out folder> <versions> <places> <seconds> [only a group]" writes the places as WAVs with a list of how loud each kind of sound is in them.
public static class Program
{
    static readonly object turn = new();
    static readonly Dictionary<string, Hearing> hearings = new();
    static readonly JsonSerializerOptions plain = new() { IncludeFields = true, Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping };
    static string levels;

    public static int Main(string[] args)
    {
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        Clips.Root = Path.GetFullPath(args[1]);
        Hearing.TownFolder = Path.GetFullPath(args[2]);
        levels = Path.Combine(Clips.Root, "unity/Assets/Boat/Scripts/Sound/EarLevels.cs");
        if (args[0] == "render") return Render(args[3], args[4].Split(','), args[5] == "all" ? Place.All.Select(p => p.id).ToArray() : args[5].Split(','), double.Parse(args[6]), args.Length > 7 ? args[7] : null);
        return Serve(int.Parse(args[3]));
    }

    static int Render(string folder, string[] versions, string[] places, double seconds, string only)
    {
        Directory.CreateDirectory(folder);
        var said = new Dictionary<string, Dictionary<string, float>>();
        foreach (string version in versions)
            foreach (string id in places)
            {
                var levels = new Dictionary<string, float>();
                var clock = System.Diagnostics.Stopwatch.StartNew();
                var mix = Mix.Of(Place.Of(id), version, seconds, 0.0, only, (group, db) => levels[group] = MathF.Round(db, 1));
                string name = $"{id}-{version}" + (only == null ? "" : "-" + only.ToLowerInvariant());
                File.WriteAllBytes(Path.Combine(folder, name + ".wav"), Clips.Wav(mix, 2));
                said[name] = levels;
                Console.WriteLine($"{name}: {seconds:0} s in {clock.Elapsed.TotalSeconds:0.0} s; {string.Join(", ", levels.OrderByDescending(l => l.Value).Select(l => $"{l.Key} {l.Value:0.0} dB"))}");
            }
        string list = Path.Combine(folder, "levels.json");
        var before = File.Exists(list) ? JsonSerializer.Deserialize<Dictionary<string, Dictionary<string, float>>>(File.ReadAllText(list)) : new();
        foreach (var (name, l) in said) before[name] = l;
        File.WriteAllText(list, JsonSerializer.Serialize(before, new JsonSerializerOptions { WriteIndented = true }) + "\n");
        return 0;
    }

    static int Serve(int port)
    {
        var server = new HttpListener();
        server.Prefixes.Add($"http://localhost:{port}/");
        server.Start();
        Console.WriteLine($"the bench: http://localhost:{port}/");
        while (true)
        {
            var c = server.GetContext();
            System.Threading.Tasks.Task.Run(() =>
            {
                try { Answer(c); }
                catch (Exception e) when (e is ArgumentException or FormatException or IOException or InvalidDataException or KeyNotFoundException) { Send(c, 400, "text/plain", Encoding.UTF8.GetBytes(e.Message)); }
                catch (HttpListenerException) { }
            });
        }
    }

    static void Send(HttpListenerContext c, int status, string type, byte[] body)
    {
        c.Response.StatusCode = status;
        c.Response.ContentType = type;
        c.Response.Headers["Cache-Control"] = "no-store";
        c.Response.ContentLength64 = body.Length;
        c.Response.OutputStream.Write(body);
        c.Response.Close();
    }

    static void Json(HttpListenerContext c, object o) => Send(c, 200, "application/json", JsonSerializer.SerializeToUtf8Bytes(o, plain));

    static float N(HttpListenerContext c, string name, float usual) => float.TryParse(c.Request.QueryString[name], NumberStyles.Float, CultureInfo.InvariantCulture, out float v) && float.IsFinite(v) ? v : usual;

    static void Answer(HttpListenerContext c)
    {
        var q = c.Request.QueryString;
        switch (c.Request.Url.AbsolutePath)
        {
            case "/":
                Send(c, 200, "text/html; charset=utf-8", File.ReadAllBytes(Path.Combine(Clips.Root, "tools/sound/Bench/hear.html")));
                return;
            case "/places":
                Json(c, new { places = Place.All.Select(p => new { p.id, p.title, p.stands, p.hour, p.wind, p.waves, p.rain, p.turn, p.reach, p.shoreAhead, fires = p.fires.Select(f => new { f.at.x, z = f.at.y, f.size }), plants = p.plants.Select(t => new { t.at.x, t.at.z }) }), versions = Clips.Versions, levels = Levels() });
                return;
            case "/now":
                {
                    var place = Place.Of(q["place"]);
                    var s = Standing(c, place);
                    List<VoiceHeard> loops, shots;
                    (float loud, float pitch, string clip)[] steps = null;
                    lock (turn)
                    {
                        Clips.Turn(s.version);
                        if (!hearings.TryGetValue(place.id, out var hearing)) hearings[place.id] = hearing = new Hearing(place);
                        loops = hearing.Now(s);
                        shots = hearing.Struck(s, s.clock + N(c, "ahead", 0.6f));
                        if (q["steps"] != null) steps = hearing.Steps(s.version);
                    }
                    Json(c, new { loops, shots, steps = steps?.Select(t => new { t.loud, t.pitch, t.clip }) });
                    return;
                }
            case "/clip":
                {
                    var clip = Clips.Known(q["version"], q["name"]) ?? Clips.Known("town", q["name"]);
                    if (clip == null) Send(c, 404, "text/plain", "no such clip yet"u8.ToArray());
                    else Send(c, 200, "audio/wav", Clips.Wav(clip));
                    return;
                }
            case "/keep" when c.Request.HttpMethod == "POST" && c.Request.Headers["X-Bench"] == "keep":
                Json(c, new { said = Keep(q["group"], N(c, "value", 1f)), levels = Levels() });
                return;
        }
        Send(c, 404, "text/plain", "nothing here"u8.ToArray());
    }

    static Standing Standing(HttpListenerContext c, Place p) => new()
    {
        version = Array.IndexOf(Clips.Versions, c.Request.QueryString["version"]) >= 0 ? c.Request.QueryString["version"] : throw new ArgumentException("no such version"),
        x = N(c, "x", 0f), z = N(c, "z", 0f), turn = N(c, "turn", p.turn), clock = Math.Max(0f, N(c, "clock", 0f)),
        hour = Mathf(N(c, "hour", p.hour), 0f, 24f), wind = Mathf(N(c, "wind", p.wind), 0f, 40f), waves = Mathf(N(c, "waves", p.waves), 0f, 12f), rain = Mathf(N(c, "rain", p.rain), 0f, 1f),
    };

    static float Mathf(float v, float low, float high) => Math.Clamp(v, low, high);

    static readonly Regex number = new(@"public const float (\w+) = ([0-9.]+)f;");

    static Dictionary<string, object> Levels() => number.Matches(File.ReadAllText(levels)).ToDictionary(m => m.Groups[1].Value, m => (object)new { kept = float.Parse(m.Groups[2].Value, CultureInfo.InvariantCulture), built = typeof(EarLevels).GetField(m.Groups[1].Value)?.GetRawConstantValue() });

    static string Keep(string group, float value)
    {
        string text = File.ReadAllText(levels);
        var line = number.Matches(text).FirstOrDefault(m => m.Groups[1].Value == group) ?? throw new ArgumentException($"EarLevels.cs has no {group}");
        string said = Math.Clamp(value, 0f, 4f).ToString("0.###", CultureInfo.InvariantCulture);
        var at = line.Groups[2];
        File.WriteAllText(levels, text[..at.Index] + said + text[(at.Index + at.Length)..]);
        return $"EarLevels.{group} = {said}f";
    }
}
