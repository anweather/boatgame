using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.RegularExpressions;
using UnityEngine;

// What each living person of a town of the walk page says, by the game's own rules of talk (D50): `walktalk <folder>` reads <folder>/<key>.json (the people, houses and birds of a made town, by tools/walk-page/talk.mjs) and words.json (what was written for these towns beside the cities' own voices, which lines of a voice are left out, and where its places are), gives everybody a trade, a voice, a way to two places by the town's own streets (Directions), and writes <folder>/talk-<key>.json: every line once, and for each person the numbers of theirs in the order they are said, the leave-taking last. It says every line it wrote to <folder>/said-<key>.txt, for a reader.
public static class Program
{
    sealed class One
    {
        public int n, k;
        public bool child, old;
        public float[] at;
        public Vector2 P => new(at[0], at[2]);
        public Person who;
        public string kind;
        public readonly List<(int line, int heading)> says = new();
        public int leave, sleeps = -1;
        public bool bird;
    }

    sealed class House
    {
        public string name;
        public float[] at;
        public Vector2 P => new(at[0], at[2]);
    }

    const float Square = 4.5f;
    const int Longest = 104, LongestFirst = 72;
    const float NearHouse = 42f, NearWork = 45f, Beside = 32f, BirdFrom = 5f, BirdTo = 60f;
    static readonly string[] Kinds = { "stand", "sit", "floor", "squat", "work", "play", "swim", "keep", "walk", "carry", "run" };
    static readonly Regex ByDay = new("noon|morning|dawn|heat|sun|day|light|low water|high|tide|before|bell", RegexOptions.IgnoreCase);
    static readonly JsonSerializerOptions Plain = new() { IncludeFields = true, Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping };

    public static int Main(string[] args)
    {
        HomeIslandGround.Fill();
        NearIsleGround.Fill();
        var folder = args[0];
        var words = JsonDocument.Parse(File.ReadAllText(args[1])).RootElement;
        var theirs = args.Length > 2 ? JsonDocument.Parse(File.ReadAllText(args[2])).RootElement : JsonDocument.Parse("{}").RootElement;
        int faults = 0;
        foreach (var town in words.EnumerateObject().OrderBy(t => t.Value.TryGetProperty("speaks", out _)))
        {
            string from = Path.Combine(folder, town.Name + ".json");
            if (!File.Exists(from)) continue;
            if (town.Value.TryGetProperty("speaks", out var speaks)) CityVoices.Villages[^1] = speaks.Deserialize<CityVoice>(Plain);
            faults += new Baker(town.Name, town.Value, theirs.TryGetProperty(town.Name, out var its) ? its : default, JsonDocument.Parse(File.ReadAllText(from)).RootElement).Bake(folder);
        }
        return faults > 0 ? 1 : 0;
    }

    static string[] List(JsonElement e, string name) => e.TryGetProperty(name, out var l) ? l.EnumerateArray().Select(x => x.GetString()).ToArray() : Array.Empty<string>();

    static (string name, Vector2[] line, float half)[] StreetsOf(string key)
    {
        if (PlaceList.Find(key) == null) return Array.Empty<(string, Vector2[], float)>();
        var said = PlaceList.Find(key).Ways.Where(w => w.line.Length > 0).ToArray();
        string[] names = key switch
        {
            "hulk-landing" => HulkLandingPlan().ToArray(),
            "rookery-landing" => RookeryLanding.Plan.ways.Where(w => w.kind != RookWay.Quay).Select(w => w.name).ToArray(),
            "giant-landing" => GiantLandingGround.Plan.ways.Where(w => w.kind != GiantWay.Quay).Select(w => w.name).ToArray(),
            "stilt-quarter" => StiltGround.Plan.ways.Select(w => w.name).ToArray(),
            _ => said.Select(w => w.name).ToArray(),
        };
        if (names.Length != said.Length) throw new Exception($"{key}: {names.Length} names for {said.Length} ways");
        return Joined(said.Select((w, i) => (w.half > Square && !names[i].Contains("'s ") ? names[i] : Street(names[i]), w.line, w.half)).Where(w => w.line.Length > 1).ToList());
    }

    static IEnumerable<string> HulkLandingPlan() => HulkLanding.Plan.ways.Select(w => w.name);

    static string Street(string name) => name == null || name.StartsWith("way ") || name.Contains("'s ") || name.Contains("fire") || name.Contains(" to ") && !name.StartsWith("the way to ") || Regex.IsMatch(name, "'?s? path$") && Regex.IsMatch(name, "hall|works|house|inn|mill") || Regex.IsMatch(name, "floor|yard|market$|green|basin|trough|spring|bridge|deck$|Market$") ? null : name;

    static (string, Vector2[], float)[] Joined(List<(string name, Vector2[] line, float half)> all)
    {
        for (int i = 0; i < all.Count; i++)
            for (int j = i + 1; j < all.Count; j++)
            {
                if (all[i].name == null || all[i].name != all[j].name) continue;
                var a = all[i].line;
                var b = all[j].line;
                Vector2[] whole = (a[^1] - b[0]).magnitude < 5f ? a.Concat(b).ToArray() : (b[^1] - a[0]).magnitude < 5f ? b.Concat(a).ToArray() : null;
                if (whole == null) continue;
                all[i] = (all[i].name, whole, all[i].half);
                all.RemoveAt(j);
                i = -1;
                break;
            }
        return all.ToArray();
    }

    sealed class Baker
    {
        readonly string key;
        readonly JsonElement words, theirs;
        readonly TalkTown town;
        readonly CityVoice voice;
        readonly StreetGraph graph;
        readonly House[] houses;
        readonly float[][] birds;
        readonly Dictionary<string, One[]> hours = new();
        readonly List<string> lines = new();
        readonly Dictionary<string, int> known = new();
        readonly Dictionary<string, List<Vector2>> used = new();
        readonly HashSet<string> left;
        readonly TalkSettings settings = new() { hereMetres = 14f, mostLegs = 2, reachMetres = 13f, arriveMetres = 14f, shortLegMetres = 9f, markMetres = 24f };
        readonly List<TalkSpot> places = new();

        public Baker(string key, JsonElement words, JsonElement theirs, JsonElement made)
        {
            this.theirs = theirs;
            this.key = key;
            this.words = words;
            houses = made.GetProperty("names").Deserialize<House[]>(Plain);
            birds = made.GetProperty("birds").Deserialize<float[][]>(Plain);
            left = List(words, "out").ToHashSet();
            town = new TalkTown { seed = key.Sum(c => c * 131), place = 1, name = made.GetProperty("name").GetString(), voice = words.GetProperty("voice").GetString(), waysMeetWithin = 4.2f };
            voice = town.CityVoice;
            var own = words.TryGetProperty("placeNames", out var o) ? o.EnumerateObject().ToDictionary(x => x.Name, x => x.Value.GetString()) : new Dictionary<string, string>();
            foreach (var s in words.GetProperty("spots").EnumerateObject())
            {
                var kind = Enum.Parse<TalkSpotKind>(s.Name, true);
                var p = s.Value.EnumerateArray().Select(x => x.GetSingle()).ToArray();
                bool named = own.TryGetValue(s.Name, out var name);
                var spot = new TalkSpot { kind = named ? TalkSpotKind.Shop : kind, name = named ? name : voice.Place(s.Name), building = s.Name, at = new Vector2(p[0], p[1]) };
                town.spots.Add(spot);
                places.Add(spot);
            }
            foreach (var h in houses.Where(h => !string.IsNullOrEmpty(h.name) && !h.name.Contains("hut") && places.All(s => (s.at - h.P).magnitude > 9f)))
            {
                bool works = Regex.IsMatch(h.name, "works|mill|smoke|store|barn|loft|glass|forge|tannery|yard|salting|boiling|tower|walk$|boiler|hall|shop|temple");
                var spot = new TalkSpot { kind = TalkSpotKind.Shop, name = h.name, building = Regex.Replace(h.name, "^the ", ""), at = h.P };
                town.spots.Add(spot);
                if (works) places.Add(spot);
            }
            var laid = words.TryGetProperty("streets", out var drawn) ? drawn.EnumerateArray().Select(d => (name: d.GetProperty("name").GetString(), line: d.GetProperty("points").Deserialize<float[][]>().Select(q => new Vector2(q[0], q[1])).ToArray(), half: d.GetProperty("half").GetSingle())).ToArray() : StreetsOf(key);
            foreach (var (name, line, half) in laid)
            {
                var st = new TalkStreet { name = name, word = "the path", rank = name == null ? 2 : half >= 1.5f ? 0 : 1, half = half };
                st.points.AddRange(line);
                town.streets.Add(st);
            }
            foreach (var square in town.streets.Where(s => s.half > Square).ToArray())
                foreach (var st in town.streets.Where(s => s.half <= Square).ToArray())
                    foreach (var end in new[] { st.points[0], st.points[^1] })
                    {
                        if (square.Distance(end) > square.half + 3f || square.Distance(end) < 4f) continue;
                        var middle = (square.points[0] + square.points[^1]) * 0.5f;
                        var spoke = new TalkStreet { name = square.name, word = square.word, rank = square.rank, half = 1f };
                        spoke.points.AddRange(new[] { end, middle });
                        town.streets.Add(spoke);
                    }
            graph = new StreetGraph(town, settings);
            foreach (var hour in new[] { "noon", "dusk", "night" })
                if (made.TryGetProperty(hour, out var its)) hours[hour] = its.Deserialize<One[]>(Plain);
        }

        float U(One p, int salt) => Seeded.Unit(town.seed, p.n, salt);

        int Line(string said)
        {
            if (!known.TryGetValue(said, out int i))
            {
                known[said] = i = lines.Count;
                lines.Add(said);
            }
            return i;
        }

        string Least(IEnumerable<string> from, One p, int salt)
        {
            string best = null;
            float least = float.PositiveInfinity;
            int k = 0;
            foreach (var l in from)
            {
                k++;
                if (string.IsNullOrEmpty(l) || left.Contains(l)) continue;
                float cost = U(p, salt * 64 + k);
                if (used.TryGetValue(l, out var at))
                {
                    cost += at.Count * 0.6f;
                    foreach (var q in at) cost += (q - p.P).magnitude < Beside ? 4f : 0f;
                }
                if (cost < least) (least, best) = (cost, l);
            }
            return best;
        }

        string Take(string l, One p)
        {
            if (l == null) return null;
            if (!used.TryGetValue(l, out var at)) used[l] = at = new List<Vector2>();
            at.Add(p.P);
            return l;
        }

        static bool Spoken(string l) => !l.StartsWith("(") && !TalkWords.Gesture(l);

        IEnumerable<string> At(One p, string hour)
        {
            var at = words.GetProperty("at");
            string kind = p.kind == "run" ? "walk" : p.kind;
            var own = List(at, at.TryGetProperty(kind, out _) ? kind : "stand");
            if (p.old) own = own.Concat(List(at, "old")).ToArray();
            string trade = p.who.trade;
            if (trade != null && p.kind != "sit" && p.kind != "floor" && p.kind != "swim" && p.who.work != null && (p.who.work.at - p.P).magnitude < NearWork && voice.work != null && voice.work.TryGetValue(trade, out var w)) own = own.Concat(w.Where(l => hour == "noon" ? !l.Contains("dusk") && !l.Contains("before light") : !ByDay.IsMatch(l))).ToArray();
            return own;
        }

        void Employed(One p, int index)
        {
            p.kind = Kinds[p.k];
            p.who = new Person { town = town, index = p.n, age = p.child ? AgeBand.Child : p.old ? AgeBand.Old : AgeBand.Grown };
            var jobs = p.child ? new[] { Job.Child } : p.old ? new[] { Job.Elder } : new[] { Job.Fisher, Job.Grower, Job.Weaver, Job.Boatwright, Job.Gatherer, Job.Cook };
            float least = float.PositiveInfinity;
            foreach (var job in jobs)
            {
                var one = new Person { town = town, index = p.n, job = job, age = p.who.age };
                var (trade, work) = Townsfolk.TradeOf(town, one, PeopleSettings.Default, p.P, new TownWays(null));
                float far = work == null ? 1e6f : (work.at - p.P).magnitude * (0.6f + 0.8f * U(p, 40 + (int)job));
                if (far >= least) continue;
                least = far;
                (p.who.job, p.who.trade, p.who.work) = (job, trade, work);
            }
        }

        (string said, int heading, float score)? WayTo(One p, TalkSpot to)
        {
            if (town.streets.Count == 0) return null;
            float far = (to.at - p.P).magnitude;
            if (far < 24f || far > 170f) return null;
            var r = Directions.Way(town, graph, p.P, to.at, settings);
            if (!r.found || r.here || r.legs.Count == 0) return null;
            bool on = r.legs.Count > 2;
            if (r.legs.Sum(l => l.Metres) > far * 1.75f + 12f) return null;
            if ((r.legs[0].From - p.P).magnitude > 9f) return null;
            var said = new List<string>();
            float metres = 0f;
            string ask = null;
            int told = Mathf.Min(r.legs.Count, 2);
            for (int i = 0; i < told; i++)
            {
                var leg = r.legs[i];
                metres += leg.Metres;
                if (on && i == 1)
                {
                    if (leg.mark == null || leg.mark == to) return null;
                    ask = leg.mark.TalkSaid(voice);
                    leg.mark = null;
                }
                if (leg.mark == to || i == r.legs.Count - 1) leg.mark = null;
                if (leg.mark == null && i < told - 1) return null;
                said.Add(Regex.Replace(Regex.Replace(Speech.LegWords(voice, leg), @"\balong (along|by|on)\b", "along"), @"\bround along\b", "round by"));
            }
            if (r.legs.Take(told).Any(l => l.street.name == null) && voice.id != "home") return null;
            string Bare(string name) => Regex.Replace(name.ToLowerInvariant(), "^the ", "");
            if (r.legs.Take(told).Any(l => Bare(l.street.TalkSaid) == Bare(to.TalkSaid(voice)))) return null;
            if (said.Any(l => Regex.IsMatch(l, @"\b(?:the )?([\w ]+?) to the \1$", RegexOptions.IgnoreCase))) return null;
            var last = r.LastWay.normalized;
            var off = to.at - r.End;
            float across = Mathf.Abs(last.x * off.y - last.y * off.x);
            bool aside = across > 2.5f && across > 0.35f * Mathf.Abs(Vector2.Dot(last, off));
            string side = voice.id == "cone" ? r.Side < 0 ? "left" : "right" : Speech.SideWords(voice, r), frame = words.GetProperty("way").GetString(), end = words.GetProperty("side").GetString();
            if (on)
            {
                frame = Regex.Replace(frame, @", (on your |and there she lies, )\{side\}", "").Replace(", {paces} paces", "");
                end = voice.askAgain;
            }
            else if (!aside && frame.Contains("{side}")) return null;
            string place = to.TalkSaid(voice);
            var slots = new Dictionary<string, string> { ["place"] = place, ["legs"] = string.Join(voice.then, said), ["side"] = side, ["mark"] = ask, ["paces"] = TalkWords.Number(Mathf.RoundToInt((metres + off.magnitude) / 0.75f)) };
            string whole = TalkWords.Fill(frame, slots) + ((aside || on) && end.Length > 0 ? " " + TalkWords.Fill(end, slots) : "");
            if (whole.Length > Longest || TalkWords.Sentences(whole) > 2) return null;
            var path = r.legs[0].path;
            var ahead = path.FirstOrDefault(q => (q - p.P).magnitude > 7f);
            if (ahead == default) ahead = path[^1];
            var h = ahead - p.P;
            int heading = Mathf.RoundToInt(Mathf.Atan2(h.x, h.y) * Mathf.Rad2Deg);
            float score = U(p, 90 + places.IndexOf(to)) + (r.legs[0].toward == 0 ? 0.8f : 0f) + whole.Length * 0.006f + (on ? 1.2f : 0f) + (used.TryGetValue(whole, out var at) ? at.Count(q => (q - p.P).magnitude < Beside) * 0.9f : 0f);
            return (whole, heading, score);
        }

        void Give(One p, string hour)
        {
            string late = hour == "noon" ? "Noon" : "Dusk";
            void Says(string l, int heading = -1000)
            {
                if (l != null && p.says.All(s => lines[s.line] != l)) p.says.Add((Line(Take(l, p)), heading));
            }
            p.leave = -1;
            if (theirs.ValueKind == JsonValueKind.Object && theirs.TryGetProperty(p.n.ToString(), out var they))
            {
                var hellos = List(they, "hello");
                Says(hellos[(int)(U(p, 11) * hellos.Length) % hellos.Length]);
                foreach (string l in List(they, hour)) Says(l);
                p.leave = Line(they.GetProperty("bye").GetString());
                if (p.kind == "sit" && !p.child && hour != "night") p.sleeps = Line(Take(Least(List(words, "asleep"), p, 18), p));
                return;
            }
            if (p.child)
            {
                if (words.TryGetProperty("own", out var all) && all.TryGetProperty(p.n.ToString(), out var its))
                    foreach (string l in List(its, "any").Concat(List(its, hour))) Says(l);
                for (int i = 0; i < 5 && p.says.Count < 5; i++) Says(Least(List(words, "child").Where(l => !p.says.Any(s => lines[s.line] == l)), p, 1 + i));
                p.leave = Line("No.");
                return;
            }
            string[] own = words.TryGetProperty("own", out var owns) && owns.TryGetProperty(p.n.ToString(), out var mine) ? List(mine, "any").Concat(List(mine, hour)).ToArray() : Array.Empty<string>();
            var greet = voice.greetings.Where(Spoken).Concat(List(words, "greet")).Concat(List(words, "greet" + late)).Where(l => !(hour == "dusk" && l.Contains("morning")));
            string hello = Least(greet, p, 11), at = own.Length > 0 ? own[0] : Least(At(p, hour), p, 12), first = hello + " " + at;
            bool whole = TalkWords.Sentences(first) <= 2 && first.Length <= LongestFirst;
            if (whole)
            {
                Take(hello, p);
                Take(at, p);
                p.says.Add((Line(first), -1000));
            }
            else Says(hello);
            foreach (string l in own.Skip(1)) Says(l);
            var near = words.GetProperty("near");
            var talk = houses.Where(h => (h.P - p.P).magnitude < NearHouse).OrderBy(h => (h.P - p.P).magnitude).SelectMany(h => near.TryGetProperty(h.name, out var l) ? l.EnumerateArray().Select(x => x.GetString()) : Array.Empty<string>()).Take(9).ToList();
            Says(Least(talk, p, 13));
            var ways = places.Select(s => WayTo(p, s)).Where(w => w != null).Select(w => w.Value).OrderBy(w => w.score).ToList();
            var second = ways.Count > 0 ? ways[0] : default;
            if (ways.Count > 0) Says(second.said, second.heading);
            if (!whole) Says(at);
            var sky = words.GetProperty("weather").GetProperty(hour).EnumerateArray().Select(x => x.GetString());
            Says(Least(sky, p, 14));
            if (own.Length == 0) Says(Least(talk.Where(l => !p.says.Any(s => lines[s.line] == l)), p, 15));
            Says(Least(List(words, "say").Where(l => TalkWords.Sentences(l) <= 2), p, 16));
            foreach (int salt in new[] { 26, 27 }) Says(Least(List(words, "say" + late).Concat(List(words, "say")).Where(l => TalkWords.Sentences(l) <= 2 && !p.says.Any(s => lines[s.line] == l)), p, salt));
            if (ways.Count > 1) Says(ways[1].said, ways[1].heading);
            for (int i = 0; i < 4 && p.says.Count < 6; i++) Says(Least(List(words, "say").Where(l => !p.says.Any(s => lines[s.line] == l)), p, 20 + i));
            var after = p.says.Skip(1).Select((s, i) => (s, U(p, 200 + i) + i * 0.22f)).OrderBy(x => x.Item2).Select(x => x.s).ToList();
            p.says.RemoveRange(1, p.says.Count - 1);
            p.says.AddRange(after);
            string bye = Least(voice.leaveTakings.Where(Spoken).Concat(List(words, "leave")).Concat(List(words, "leave" + late)), p, 17);
            p.leave = Line(Take(bye, p));
            if (p.kind == "sit") p.sleeps = Line(Take(Least(List(words, "asleep"), p, 18), p));
        }

        void Birds(string hour)
        {
            var taken = new HashSet<One>();
            foreach (var b in words.GetProperty("bird").EnumerateObject())
            {
                var at = birds[int.Parse(b.Name)];
                var spot = new Vector2(at[0], at[2]);
                var who = hours[hour].Where(p => !p.child && !taken.Contains(p) && p.kind is not ("walk" or "run" or "carry" or "swim")).OrderBy(p =>
                {
                    float d = (p.P - spot).magnitude;
                    return (d < BirdFrom ? 40f : 0f) + Mathf.Abs(d - 14f);
                }).First();
                taken.Add(who);
                who.bird = true;
                who.says.Insert(1, (Line(b.Value.GetString()), -1000));
            }
        }

        int Faults(StringWriter to)
        {
            int n = 0;
            void Bad(string why, string l)
            {
                n++;
                Console.WriteLine($"{key}: {why}: {l}");
            }
            foreach (var l in lines)
            {
                if (TalkWords.Sentences(l) > 2 && voice.id != "rookery" && !l.StartsWith("Mm") && !l.StartsWith("...") && !l.StartsWith("No")) Bad("more than two sentences", l);
                if (l.Length > Longest + 6) Bad($"{l.Length} letters", l);
                if (l.Contains('{') || l.Contains("  ")) Bad("a slot not filled", l);
                foreach (var w in voice.never) if (TalkWords.HasWord(l, w)) Bad($"says {w}", l);
            }
            foreach (var (hour, all) in hours)
                foreach (var p in all) if (p.says.Count < (p.child || p.who.age == AgeBand.Child || theirs.ValueKind == JsonValueKind.Object ? 4 : 5)) Bad("few lines", $"{hour} {p.n} {p.kind} {p.says.Count}");
            return n;
        }

        public int Bake(string folder)
        {
            var read = new StringWriter();
            foreach (var hour in hours.Keys.ToArray())
            {
                used.Clear();
                foreach (var p in hours[hour]) Employed(p, 0);
                foreach (var p in hours[hour]) Give(p, hour);
                Birds(hour);
                foreach (var p in hours[hour]) read.WriteLine($"{hour} {p.n} {p.kind}{(p.old ? " old" : "")}{(p.bird ? " BIRD" : "")} [{p.who.trade}] {string.Join(" | ", p.says.Select(s => lines[s.line]))} || {lines[p.leave]}");
            }
            File.WriteAllText(Path.Combine(folder, $"said-{key}.txt"), read.ToString());
            var came = List(words, "came").Select(Line).ToArray();
            int faults = Faults(read);
            var m = voice.murmur;
            object Said(One p) => new object[] { p.n, Math.Round(Murmur.PitchOf(p.who), 1), p.leave, p.sleeps, p.says.Select(s => s.heading == -1000 ? (object)s.line : new[] { s.line, s.heading }).ToArray() };
            var sample = new Person { town = town, index = 1, age = AgeBand.Grown };
            float spread = voice.murmur.spread;
            voice.murmur.spread = 0f;
            var tried = lines.Where((_, i) => i % 97 == 3).Take(4).Select(l =>
            {
                var beats = Murmur.Of(new TalkLine { who = sample, words = l, moment = 5 });
                return new object[] { known[l], Math.Round(Murmur.PitchOf(sample), 3), beats.Select(b => new[] { Math.Round(b.at, 3), Math.Round(b.seconds, 3), Math.Round(b.pitch, 3), Math.Round(b.loud, 3), b.stressed ? 1 : 0 }).ToArray() };
            }).ToArray();
            voice.murmur.spread = spread;
            var made = new Dictionary<string, object>
            {
                ["voice"] = voice.id,
                ["murmur"] = new { m.syllable, m.spread, m.wordGap, m.sentenceGap, m.before, m.pitch, m.fall, m.question, m.loud, m.second, m.lead, m.leadGap, m.afterNumber, m.stress },
                ["lines"] = lines, ["noon"] = hours["noon"].Select(Said).ToArray(), ["dusk"] = hours["dusk"].Select(Said).ToArray(), ["tried"] = tried,
            };
            if (came.Length > 0) made["came"] = came;
            if (hours.ContainsKey("night")) made["night"] = hours["night"].Select(Said).ToArray();
            string text = JsonSerializer.Serialize(made, Plain);
            File.WriteAllText(Path.Combine(folder, $"talk-{key}.json"), text);
            int ways = hours.Values.SelectMany(h => h).Count(p => p.says.Any(s => s.heading > -1000)), grown = hours.Values.SelectMany(h => h).Count(p => !p.child);
            Console.WriteLine($"{key}: {hours["noon"].Length} people at noon, {hours["dusk"].Length} at dusk, {lines.Count} lines, {text.Length / 1000} KB, {ways} of {grown} grown know a way, {faults} faults");
            return faults;
        }
    }
}
