using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

// What the card is asked for at every eye of the three cities at low, middle and high detail, counted by the distances the game itself goes by (brief 439): `cities-cost <peak-hanging.town> <the-deep.town> <hollow.town>`, or any of the three, prints a table a city, each number low / middle / high: triangles and draws in the picture, the same again in the sun's rings of shade (a ring's column of light through its part of the view, casters outside it left out, those handed over many at once by the one box round them), people, lamps, and how much of the picture the soft glows cover. The field of view is the game's own 72 degrees, 16 to 9. It counts, and times nothing.
[PlaceTool("cities-cost")]
public static class CitiesCostTool
{
    const float Fov = 72f, Aspect = 16f / 9f, Lamplit = 60f, CellRound = 28f, ChunkRound = 0.87f, RockRound = 21f;
    const int Most = 340, Together = 64;

    sealed class Way
    {
        public readonly bool low;
        public readonly float[] rings;

        public Way(bool low, params float[] rings) => (this.low, this.rings) = (low, rings);
    }

    static readonly Way[] Ways = { new(true, 0f, 8.75f, 35f), new(false, 0f, 12.5f, 50f), new(false, 0f, 4f, 12f, 25f, 50f) };

    sealed class Bill
    {
        readonly Vector3 eye, toSun;
        readonly Quaternion turn;
        readonly (Vector3 at, float round)[] rings;
        readonly Dictionary<string, Handful> many = new();

        sealed class Handful
        {
            public DeepWithin within;
            public string kind;
            public long tris;
            public int ones;
            public bool shades;
        }

        public long tris, shade;
        public int draws, shadeDraws, people, lamps;
        public double glow;
        public readonly Dictionary<string, long> kinds = new();

        void Kind(string kind, long triangles) => kinds[kind] = kinds.GetValueOrDefault(kind) + triangles;

        public Bill(Vector3 eye, Vector3 at, Vector3 toSun, Way way)
        {
            (this.eye, this.toSun, turn) = (eye, toSun.normalized, Quaternion.LookRotation(at - eye));
            float t = Mathf.Tan(Fov * 0.5f * Mathf.Deg2Rad), wide = t * t * (1f + Aspect * Aspect);
            rings = Enumerable.Range(0, toSun.y > 0f ? way.rings.Length - 1 : 0).Select(k =>
            {
                float n = way.rings[k], f = way.rings[k + 1], c = Mathf.Min(f, (n + f) * 0.5f * (1f + wide));
                return (eye + turn * Vector3.forward * c, Mathf.Sqrt((f - c) * (f - c) + f * f * wide));
            }).ToArray();
        }

        public bool Seen(Vector3 middle, float round) => HollowCounted.InSight(middle, round, eye, turn, Fov, Aspect);

        public void Drawn(string kind, Vector3 middle, float round, long triangles, int calls, bool shades)
        {
            if (triangles == 0) return;
            if (Seen(middle, round))
            {
                Kind(kind, triangles);
                tris += triangles;
                draws += calls;
            }
            if (shades) Shaded(kind, middle, round, triangles, calls);
        }

        public void Shaded(string kind, Vector3 middle, float round, long triangles, int calls)
        {
            foreach (var (at, wide) in rings)
            {
                var to = middle - at;
                float along = Vector3.Dot(to, toSun);
                if (along < -(wide + round) || (to - toSun * along).magnitude > wide + round) continue;
                shade += triangles;
                Kind("shade of " + kind, triangles);
                shadeDraws += calls;
            }
        }

        public void OneOfMany(string lot, int triangles, bool shades, int together, string kind, Vector3 at, float round, bool parted = false)
        {
            Kind(kind, triangles);
            tris += triangles;
            if (!many.TryGetValue(lot, out var hand)) many[lot] = hand = new Handful { kind = kind, shades = shades };
            if (hand.ones == together || parted && hand.within.Apart(at, DeepPicked.KelpApart)) Handed(hand);
            if (hand.ones++ == 0) draws++;
            hand.tris += triangles;
            hand.within.Take(at, round);
        }

        void Handed(Handful hand)
        {
            if (hand.shades && hand.ones > 0) Shaded(hand.kind, hand.within.Middle, hand.within.Size.magnitude * 0.5f, hand.tris, 1);
            (hand.ones, hand.tris) = (0, 0);
            hand.within.Clear();
        }

        public void HandedAll()
        {
            foreach (var hand in many.Values) Handed(hand);
        }

        public void Glows(Vector3 at)
        {
            var p = Quaternion.Inverse(turn) * (at - eye);
            float away = p.magnitude, wide = Mathf.Min((1.2f + 0.07f * away) * 1.35f, away * 0.7f), t = Mathf.Tan(Fov * 0.5f * Mathf.Deg2Rad);
            if (p.z < 0.1f || Mathf.Abs(p.x) > p.z * t * Aspect || Mathf.Abs(p.y) > p.z * t) return;
            glow += wide * wide / (p.z * p.z * t * t * Aspect);
        }
    }

    static string K(long v) => (v / 1000).ToString();

    static string Three(IReadOnlyList<Bill> b, Func<Bill, string> of) => string.Join(" / ", b.Select(of).Distinct().Count() == 1 ? new[] { of(b[0]) } : b.Select(of).ToArray());

    static void Row(string name, IReadOnlyList<Bill> b, string over) => Console.WriteLine($"| {name} | {Three(b, x => K(x.tris))} | {Three(b, x => x.draws.ToString())} | {Three(b, x => K(x.shade))} | {Three(b, x => x.shadeDraws.ToString())} | {Three(b, x => x.people.ToString())} | {Three(b, x => x.lamps.ToString())} | {Dearest(b[0])} | {over} |");

    static string Dearest(Bill b) => string.Join(", ", b.kinds.OrderByDescending(k => k.Value).Take(4).Select(k => $"{k.Key} {K(k.Value)}"));

    static void Head(string city) => Console.WriteLine($"\n**{city}**\n\n| Eye | Thousand triangles | Draws | Shade: thousand triangles | Shade: draws | People | Lamps | Dearest at low, thousand triangles | The picture under something soft |\n|---|---|---|---|---|---|---|---|---|");

    static Bill[] All(Func<Way, Bill> of)
    {
        var made = new Bill[Ways.Length];
        LowWork.For(0, made.Length, i => made[i] = of(Ways[i]));
        return made;
    }

    public static int Run(string[] args)
    {
        foreach (string file in args.Skip(1))
        {
            string name = Path.GetFileName(file);
            if (name.StartsWith(PeakHanging.Key)) Peak(file);
            else if (name.StartsWith("the-deep")) Deep(file);
            else Hollow(file);
        }
        return 0;
    }

    sealed class PeakTown
    {
        public TownKept town;
        public Vector3 off;
        public TownFolkMade[] folk;
        public Dictionary<TownCell, float> over;

        public PeakTown(string file, Vector3 off)
        {
            (town, this.off) = (TownKept.Read(file, () => 0.0), off);
            folk = TownFolkMade.Parted(PlaceList.All.First(p => p.key == town.key).InPlay, town.folk[(int)TownHours.FolkAt(16.5f)]);
            over = town.cells.ToDictionary(c => c, c => c.Of(TownPart.Near).Count > 0 ? c.Of(TownPart.Near).Average(s => s.vertices.Average(v => v.y)) : 0f);
        }

        public void Told(Bill b, Vector3 eye, bool low)
        {
            foreach (var c in town.cells)
            {
                var middle = c.foot + off + Vector3.up * over[c];
                float away = (middle - eye).magnitude;
                void Part(TownPart part, int calls, bool shades) => b.Drawn("houses", middle, CellRound, c.Of(part).Sum(s => (long)s.Triangles), calls < 0 ? c.Of(part).Count : calls, shades);
                if (away <= StandIns.Till(TownLaidLines.RoomsTo, low, true, AtLow.GoneSooner)) Part(TownPart.Rooms, c.rooms.Length, false);
                if (away <= StandIns.To(TownLaidLines.NearTo, low))
                {
                    Part(TownPart.Near, c.near.Length, true);
                    Part(TownPart.Glows, -1, false);
                    Part(away <= StandIns.To(TownLaidLines.FringeTo, low) ? TownPart.Fringe : TownPart.Bare, -1, true);
                    continue;
                }
                Part(TownPart.FarGlows, -1, false);
                Part(away <= StandIns.To(QuarterPieces.MiddleTo, low) ? TownPart.Plain : TownPart.Skyline, 1, true);
            }
            foreach (var p in town.ground)
            {
                bool near = (p.foot + off - eye).magnitude <= StandIns.To(TownLaidLines.GroundNearTo, low);
                b.Drawn("ground", p.foot + off, 23f, (near ? p.near : p.far).Length / 3, 1, near);
            }
            foreach (var part in folk) Told(b, part);
            b.lamps += town.lamps.lamps.Count(l => (l.at + off - eye).magnitude < Lamplit);
        }

        void Told(Bill b, TownFolkMade folk)
        {
            if (folk.standing.Length > 0)
            {
                Vector3 lo = folk.standing[0].at, hi = lo;
                foreach (var s in folk.standing) (lo, hi) = (Vector3.Min(lo, s.at), Vector3.Max(hi, s.at));
                b.Drawn("people", (lo + hi) * 0.5f + off, (hi - lo).magnitude * 0.5f + 1f, folk.still.triangles.Count / 3, 1, true);
            }
            b.people += folk.standing.Length;
            foreach (var (stroll, steps) in folk.walkers)
            {
                b.people++;
                b.Drawn("people", stroll.At(0f).at + off + Vector3.up, 1.2f, steps[0].triangles.Count / 3, 1, true);
            }
        }
    }

    static class TownLaidLines
    {
        public const float NearTo = TownKeepTool.NearTo, FringeTo = TownKeepTool.FringeTo, RoomsTo = TownKeepTool.RoomsTo, GroundNearTo = 90f;
    }

    static void Peak(string file)
    {
        Head("Above the clouds, half past four");
        var towns = new[] { new PeakTown(file, Vector3.zero), new PeakTown(Path.Combine(Path.GetDirectoryName(file), PeakCrown.Key + ".town"), PeakWays.CrownAt) };
        var rock = PeakRockTool.Raised(out _);
        var known = new System.Collections.Concurrent.ConcurrentDictionary<CliffKey, int>();
        var toSun = Sky.SunDirection(16.5f, Warmth.Latitude(TownSpots.Of(PeakHanging.Key).Value.centre.y));
        foreach (var (name, eye, at) in PeakRockTool.All) Row(name, All(way =>
        {
            var b = new Bill(eye, at, toSun, way);
            foreach (var t in towns) t.Told(b, eye, way.low);
            void Down(CliffKey key)
            {
                var under = rock.Chunks.Under(key);
                if (under.Length > 0 && rock.Chunks.Away(key, eye - rock.Off) < rock.Chunks.Within(under[0])) foreach (var u in under) Down(u);
                else b.Drawn("rock", key.Middle + rock.Off, key.Size * ChunkRound, known.GetOrAdd(key, k => rock.Piece(k, out _).rock.tris.Length / 3), 1, true);
            }
            foreach (var key in rock.Chunks.At(CliffKey.Coarsest)) Down(key);
            return b;
        }), "the clouds");
    }

    static void Deep(string file)
    {
        Head("Under the sea, noon");
        var kept = DeepKept.Read(file, () => 0.0);
        var folk = DeepFolkKept.Read(Path.ChangeExtension(file, ".folk"));
        var shapes = DeepShapes.All().ToDictionary(s => s.name, s => new[] { s.near, s.far, s.speck }.Select(k => (k.faces.Count / 3, DeepPicked.Round(k.at))).ToArray());
        var toSun = DeepTurned.Way(Sky.SunDirection(12f, Warmth.Latitude(0f)));
        foreach (var e in DeepEyes.All)
        {
            var there = new DeepFolk(folk, kept.solid);
            there.Goes(9f, 0.01f, 12f, e.from, Vector3.zero);
            there.Goes(12f, 3f, 12f, e.from, (e.to - e.from).normalized);
            var bills = All(way => At(kept, folk, there, shapes, e, new Bill(e.from, e.to, toSun, way), way.low));
            Row(e.name, bills, FormattableString.Invariant($"all of it by the water, {Three(bills, b => DeepSteps(b, bills))} looks a dot; glows {bills[0].glow * 100.0:0}% more"));
        }
    }

    static string DeepSteps(Bill b, Bill[] all) => (b == all[0] ? DeepPicked.LowSteps : DeepPicked.Steps).ToString();

    static Bill At(DeepKept kept, DeepFolkKept folk, DeepFolk there, Dictionary<string, (int tris, float round)[]> shapes, DeepEyes.Eye e, Bill b, bool low)
    {
        int box = kept.BoxOf(e.from);
        foreach (var p in kept.pieces)
        {
            float off = DeepPicked.Off(e.from, p.lo, p.hi), round = (p.hi - p.lo).magnitude * 0.5f;
            if (DeepPicked.Shades(p.part, off, low)) b.Shaded("cloth and rods", p.Middle, round, p.faces.Length / 3, 1);
            if (DeepPicked.Drawn(p.part, p.alone, off, low) && kept.Sees(box, p)) b.Drawn(DeepReady.IsRock(p.part) ? "rock" : "houses", p.Middle, round, p.faces.Length / 3, 1, false);
        }
        foreach (var t in kept.things)
            for (int k = 0; k < t.boxes.Length; k++)
            {
                int other = t.boxes[k];
                var middle = kept.sightLo + (new Vector3(other % kept.sx, other / kept.sx % kept.sy, other / kept.sx / kept.sy) + Vector3.one * 0.5f) * DeepSight.Box;
                if (!kept.Sees(box, other) || !b.Seen(middle, DeepSight.Box * 0.87f + 2.6f)) continue;
                for (int i = t.firsts[k]; i < t.firsts[k + 1]; i++)
                {
                    int level = DeepPicked.Level((Vector3)t.ones[i].at - e.from, t.ones[i].at.w, i, DeepPicked.Kelp(t.shape), DeepPicked.Big(t.shape), low);
                    if (level != DeepPicked.Not) b.OneOfMany(t.shape + level, shapes[t.shape][level].tris, level == DeepPicked.Near || DeepPicked.Kelp(t.shape), Most, "small things", t.ones[i].at, DeepPicked.Reaches(shapes[t.shape][level].round, t.ones[i].at.w, DeepPicked.Kelp(t.shape)), DeepPicked.Kelp(t.shape));
                }
            }
        foreach (var p in there.about)
        {
            var middle = p.now.at + DeepFolk.Turned(p.now) * Vector3.up * 0.84f;
            if (p.far >= DeepFolk.FolkTo || !kept.Sees(box, kept.BoxOf(middle)) || !b.Seen(middle, 1.4f)) continue;
            var build = folk.builds[p.build];
            int level = DeepFolkTold.Level(build, p.far, low);
            bool holds = DeepFolkTold.Holds(build, p);
            b.people++;
            b.OneOfMany($"{build.name}{level}{holds}", (holds ? build.levels[level].ends : build.levels[level].body) / 3, level < 2, Together, "people", middle, DeepPicked.FolkRound);
        }
        b.HandedAll();
        b.lamps = kept.lamps.Length;
        b.draws += 1 + kept.solid.bells.Length + 1;
        foreach (var (at, _) in kept.lamps) b.Glows(at);
        return b;
    }

    static void Hollow(string file)
    {
        Head("In the cave, at each eye's own hour");
        var kept = HollowKept.Read(file, () => 0.0);
        var parts = kept.folk.Select(f => HollowLaying.Parted(f).Where(p => p.Count > 0).Select(p => (people: p, made: new TownFolkMade(kept.wardrobe.place, p))).ToArray()).ToArray();
        using var views = System.Text.Json.JsonDocument.Parse(File.ReadAllText("tools/dark-bench/hollow-views.json"));
        foreach (var v in views.RootElement.GetProperty("views").EnumerateArray())
        {
            Vector3 Of(string key) => new(v.GetProperty(key)[0].GetSingle(), v.GetProperty(key)[1].GetSingle(), v.GetProperty(key)[2].GetSingle());
            Vector3 eye = Of("eye"), at = Of("at");
            float hour = v.GetProperty("hour").GetSingle();
            var toSun = HollowSun.Toward((hour - 12f) * 60f);
            var sky = Sky.SunDirection(hour, Warmth.Latitude(HollowLaying.Middle.z));
            var spot = HollowLaying.Beam.Open(toSun) > 0f ? HollowLaying.Beam.Spot(toSun, HollowPlan.MarketHigh) : (Vector3?)null;
            Row(v.GetProperty("title").GetString(), All(way =>
            {
                var b = new Bill(eye, at, sky, way);
                var seen = HollowCounted.From(kept, eye, at - eye, Fov, Aspect, low: way.low);
                (b.tris, b.draws) = (seen.Triangles, seen.Draws + 1);
                (b.kinds["rock"], b.kinds["houses"], b.kinds["small things"], b.kinds["all again under the lake"]) = (seen.rock, seen.town, seen.small, seen.mirrored);
                if (spot is { } s)
                    foreach (var c in kept.cells)
                        if (HollowLaying.SunShades(c.town.foot, s)) b.Shaded("houses", c.town.foot, RockRound, (c.town.foot - eye).magnitude < HollowLaying.NearTo ? c.town.near.Sum(l => (long)l.shape.Triangles) : 0L, c.town.near.Length);
                foreach (var (people, made) in parts[(int)HollowLaying.FolkAt(hour)])
                {
                    if (made.standing.Length > 0)
                    {
                        var middle = made.standing.Aggregate(Vector3.zero, (sum, p) => sum + p.at) / made.standing.Length;
                        if ((middle - eye).magnitude > StandIns.Till(HollowLaying.FolkTo, way.low, true, AtLow.GoneSooner)) continue;
                        b.Drawn("people", middle, 16f, made.still.triangles.Count / 3, 1, HollowLaying.SunShades(middle, spot));
                        if (b.Seen(middle, 16f)) b.people += made.standing.Length;
                    }
                    foreach (var (stroll, steps) in made.walkers)
                    {
                        var p = stroll.At(0f).at + Vector3.up;
                        b.Drawn("people", p, 1.2f, steps[0].triangles.Count / 3, 1, HollowLaying.SunShades(p, spot));
                        if (b.Seen(p, 1.2f)) b.people++;
                    }
                }
                return b;
            }), $"{(kept.lake == null || kept.lake.From(eye) ? "the lake" : "nothing")}{(spot != null ? ", the beam" : "")}");
        }
    }
}
