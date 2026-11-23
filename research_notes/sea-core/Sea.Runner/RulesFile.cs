using System;
using System.IO;
using System.Text.Json;

namespace Sea.Runner
{
    /// <summary>Reads rules/*.json into the core's rule classes.</summary>
    public static class RulesFile
    {
        static readonly JsonSerializerOptions Options = new JsonSerializerOptions
        {
            IncludeFields = true,
            PropertyNameCaseInsensitive = true,
            ReadCommentHandling = JsonCommentHandling.Skip,
        };

        /// <summary>The repo's rules/ folder: SEA_RULES if set, else found by walking up from here.</summary>
        public static string Folder()
        {
            var env = Environment.GetEnvironmentVariable("SEA_RULES");
            if (!string.IsNullOrEmpty(env)) return env;
            var dir = new DirectoryInfo(AppContext.BaseDirectory);
            while (dir != null && !File.Exists(Path.Combine(dir.FullName, "rules", "sea.json"))) dir = dir.Parent;
            if (dir == null) throw new FileNotFoundException("rules/sea.json not found above " + AppContext.BaseDirectory);
            return Path.Combine(dir.FullName, "rules");
        }

        public static SeaRules Sea() => Read<SeaRules>("sea.json");

        public static BoatsRules Boats() => Read<BoatsRules>("boats.json");

        static T Read<T>(string name) =>
            JsonSerializer.Deserialize<T>(File.ReadAllText(Path.Combine(Folder(), name)), Options);
    }
}
