// What each draw of a town is (brief 691): `ashorelaid.dll town-draws castle` says for the PC's three views of the castle town every thing the game hands the graphics card, by what it draws, its triangles, its material and its square, in the picture and in the sun's four squares as the game throws them; and how many of them no dot of the picture is left of. `--was` counts it as the sixth build draws it, a look and a square at a time, each with its own depth and shade.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public sealed partial class Where
{
    public sealed record Handed(string what, string level, string square, string material, Batch batch);

    public static int TownDraws(string[] args)
    {
        var island = CastleAround.Raised(1, out var plan);
        Stands.Sheet = IslandLeaves.Of(CastleIsleLand.BiomeId);
        var where = new Where(island.plan, island, Stands.Today(island));
        var town = new CastleTown(plan);
        new CastlePaving(plan, town.mason).Lay();
        var pieces = new CastlePieces(town.Faces, plan, true);
        Console.WriteLine($"{pieces.squares.Count} squares of the town, {town.Faces.Count} faces");
        foreach (var v in InTheTown)
        {
            float latitude = Warmth.Latitude(where.plan.centre.y);
            where.toSun = Sky.SunDirection(v.hour, latitude);
            var view = new Counted(v.eye, v.at, 60f, where.toSun);
            var besides = where.At(v.eye, view);
            var handed = (args.Contains("--was") ? TownHanded(pieces, plan, v.eye) : TownGathered(pieces, plan, v.eye)).ToList();
            for (int k = 0; k < handed.Count; k++) handed[k].batch.part = "#" + k;
            var tally = view.Of(besides.Where(b => b.hides).Concat(handed.Select(h => h.batch)).ToList());
            Console.WriteLine($"\n## {v.name}");
            var seen = handed.Select((h, k) => (h, t: tally.GetValueOrDefault("#" + k))).Where(x => x.t != null).ToList();
            Hidden(seen, h => (h.what.StartsWith("a room") ? "a room" : "", h.level, h.square), "pieces");
            if (!args.Contains("--was")) Weighed(pieces, v.eye);
            Told("by fineness", seen, h => h.what + " " + h.level);
            Told("by material", seen, h => h.what + " " + h.material);
            Told("by square and fineness", seen, h => h.square + " " + h.level, 12);
        }
        if (args.Contains("--around")) Around(pieces);
        return 0;
    }

    public static int TownIsSame(string folder) => TownSame.Said(folder, InTheTown.Select(v => (v.name, v.eye, v.at)));

    static void Hidden(List<(Handed h, Tally t)> seen, Func<Handed, (string, string, string)> by, string named)
    {
        var whole = seen.Where(x => x.t.draws > 0).GroupBy(x => by(x.h)).ToList();
        var gone = whole.Where(g => g.All(x => x.h.what.StartsWith("shade") || x.h.what.StartsWith("depth") || x.t.shown == 0)).ToList();
        Console.WriteLine($"{whole.Count} {named} in the picture, {gone.Count} of them wholly hidden, with {gone.Sum(g => g.Sum(x => x.t.handed - x.t.shadowDraws))} draws and {gone.Sum(g => g.Where(x => !x.h.what.StartsWith("shade") && !x.h.what.StartsWith("depth")).Sum(x => x.t.camera))} triangles");
    }

    static void Weighed(CastlePieces pieces, Vector3 eye)
    {
        var clock = System.Diagnostics.Stopwatch.StartNew();
        long was = 0, now = 0;
        int objects = 0, things = 0;
        double before = 0.0, after = 0.0, longest = 0.0;
        for (int round = 0; round < 2; round++)
        {
            (was, now, objects, things, longest) = (0, 0, 0, 0, 0.0);
            clock.Restart();
            foreach (var s in pieces.squares)
                foreach (int level in CastlePieces.Shown(s.Away(eye)))
                {
                    var skins = pieces.Cut(s, level).Where(k => k.tris.Count > 0).ToList();
                    was += skins.Sum(k => k.at.Count * 32L + k.tris.Count * (k.at.Count > 65000 ? 4L : 2L));
                    objects += skins.Count;
                    if (level != CastlePieces.Near) continue;
                    var one = CastlePieces.Together(skins);
                    was += one.at.Count * 24L + one.tris.Count * (one.at.Count > 65000 ? 4L : 2L);
                    objects++;
                }
            before = clock.Elapsed.TotalMilliseconds;
            clock.Restart();
            var cover = new List<CastleGathered.Piece>();
            foreach (var block in pieces.squares.GroupBy(s => (CastleGathered.Block(s.x), CastleGathered.Block(s.z)))) CastleGathered.Cover(block.Select(s => (s, s.Away(eye))).ToList(), cover);
            double covered = clock.Elapsed.TotalMilliseconds;
            foreach (var piece in cover)
            {
                var p = CastlePacked.Of(pieces.Cut(pieces.squares.Where(s => piece.Holds(s.x, s.z)).ToList(), piece.level));
                long bytes = p.corners.Length * 32L + p.Indices * (p.many != null ? 4L : 2L);
                now += bytes;
                longest = Math.Max(longest, bytes / 1048576.0);
                if (p.Any) things++;
            }
            after = clock.Elapsed.TotalMilliseconds;
            if (round == 1) Console.WriteLine($"the town's meshes shown from here: {was / 1048576.0:0.0} MB in {objects} objects before, {now / 1048576.0:0.0} MB in {things} now, the largest {longest:0.0} MB; made on one worker in {before:0} ms before, {after:0} now, of it {covered:0.00} ms to say which squares go together");
        }
    }

    static void Around(CastlePieces pieces)
    {
        var cut = pieces.squares.ToDictionary(s => s, s => Enumerable.Range(0, CastlePieces.Levels).Select(l => pieces.Cut(s, l).Where(k => k.tris.Count > 0).Select(k => (k.look, k.tone)).ToHashSet()).ToArray());
        Console.WriteLine("\n### pieces and looks all the way round, from every fourth square's middle\n| widest near, mid, far, sky, hand | pieces | looks painted |\n|---|---|---|");
        foreach (var widest in new[] { new[] { 1, 1, 1, 1, 1 }, new[] { 1, 1, 4, 4, 1 }, new[] { 1, 2, 4, 4, 1 }, new[] { 2, 2, 4, 4, 1 }, new[] { 2, 4, 4, 4, 2 } })
        {
            widest.CopyTo(CastleGathered.Widest, 0);
            int eyes = 0;
            long many = 0, looks = 0;
            for (int k = 0; k < pieces.squares.Count; k += 4)
            {
                var eye = (pieces.squares[k].low + pieces.squares[k].high) * 0.5f;
                var cover = new List<CastleGathered.Piece>();
                foreach (var block in pieces.squares.GroupBy(s => (CastleGathered.Block(s.x), CastleGathered.Block(s.z)))) CastleGathered.Cover(block.Select(s => (s, s.Away(eye))).ToList(), cover);
                eyes++;
                many += cover.Count;
                looks += cover.Sum(p => pieces.squares.Where(s => p.Holds(s.x, s.z)).SelectMany(s => cut[s][p.level]).Distinct().Count());
            }
            Console.WriteLine($"| {string.Join(", ", widest)} | {many / eyes} | {looks / eyes} |");
        }
    }

    static void Told(string how, List<(Handed h, Tally t)> seen, Func<Handed, string> by, int most = 60)
    {
        Console.WriteLine($"\n### {how}\n| what | all draws | in the picture | of them with no dot shown | triangles | shadow draws | shadow triangles |\n|---|---|---|---|---|---|---|");
        void Row(string name, List<(Handed h, Tally t)> g) => Console.WriteLine($"| {name} | {g.Sum(x => x.t.handed)} | {g.Count(x => x.t.draws > 0)} | {g.Count(x => x.t.draws > 0 && x.t.shown == 0)} | {g.Sum(x => x.t.camera)} | {g.Sum(x => x.t.shadowDraws)} | {g.Sum(x => x.t.shadow)} |");
        foreach (var g in seen.GroupBy(x => by(x.h)).OrderByDescending(g => g.Sum(x => x.t.handed)).Take(most)) Row(g.Key, g.ToList());
        Row("**all**", seen);
    }

    static readonly string[] Finenesses = { "near", "mid", "far", "sky", "hand" };

    static IEnumerable<Handed> TownHanded(CastlePieces pieces, CastlePlan plan, Vector3 eye)
    {
        foreach (var s in pieces.squares)
            foreach (int level in CastlePieces.Shown(s.Away(eye)))
            {
                var together = new List<CastlePieces.Skin>();
                bool shades = level is not (CastlePieces.Hand or CastlePieces.Sky);
                foreach (var skin in pieces.Cut(s, level))
                {
                    if (skin.tris.Count == 0) continue;
                    bool hides = skin.look is not (CityLooks.LeadedPane or CastleLooks.Water);
                    if (level == CastlePieces.Near && hides) together.Add(skin);
                    yield return new("the town", Finenesses[level], $"{s.x}:{s.z}", $"{skin.look ?? "the palette"} {skin.tone}", Batch.Of("", skin.at, skin.tris, shades && hides && level != CastlePieces.Near));
                }
                if (together.Count == 0) continue;
                var one = CastlePieces.Together(together);
                yield return new("depth first and shade", Finenesses[level], $"{s.x}:{s.z}", "depth first", Once(Batch.Of("", one.at, one.tris, true)));
            }
        foreach (var w in pieces.within)
            if (plan.rooms[w.room - 1].Seen(eye))
                foreach (var part in pieces.CutRoom(w).Take(CastlePieces.ByCandle))
                    foreach (var skin in part)
                        if (skin.tris.Count > 0) yield return new("a room", "near", plan.rooms[w.room - 1].name, $"{skin.look ?? "the palette"} {skin.tone}", Batch.Of("", skin.at, skin.tris, false));
        foreach (var m in pieces.moving)
        {
            if (m.of.part == CastlePart.Flies || (m.of.at - eye).magnitude >= CastleTownInWorld_SeenTo(m.of.part) + m.reach) continue;
            foreach (var skin in m.cut.skins[CastlePieces.Near])
                yield return new("what moves", m.of.part.ToString(), "", $"{skin.look ?? "the palette"} {skin.tone}", Batch.Of("", skin.at.ConvertAll(p => p + m.of.at), skin.tris, m.of.part is CastlePart.Turns or CastlePart.Leaf));
        }
    }

    static Batch Once(Batch b)
    {
        b.passes = 1;
        return b;
    }

    static int SidesOf(string look) => look == null ? 2 : !CastlePacked.Shades(look) ? ShadeRuns.Own : ShadeRuns.Order(look) switch { 0 => 2, 1 => 0, _ => ShadeRuns.Own };

    static IEnumerable<Handed> Packed(string what, string level, string where, CastlePacked p, bool casts, bool first, Vector3 off = default)
    {
        if (!p.Any) yield break;
        var at = Array.ConvertAll(p.corners, c => c.at + off);
        var all = Enumerable.Range(0, p.Indices).Select(p.At).ToArray();
        Batch Of(int from, int count, bool shades)
        {
            var b = Batch.Of("", at, all.AsSpan(from, count).ToArray(), shades);
            (b.lo, b.hi) = (p.low + off, p.high + off);
            return b;
        }
        var runs = ShadeRuns.Of(p.parts.Select(x => (x.from, x.count, SidesOf(x.look))).ToList());
        for (int k = 0; k < p.parts.Length; k++)
        {
            var part = p.parts[k];
            bool joined = runs.Exists(r => r.Holds(k));
            var b = Of(part.from, part.count, casts && !joined && CastlePacked.Shades(part.look));
            yield return new(what, level, where, $"{part.look ?? "the palette"} {part.tone}", joined ? Once(b) : b);
        }
        foreach (var run in runs)
        {
            yield return new("shade and depth of all looks", level, where, "sides " + run.sides, Once(Of(run.from, run.count, casts)));
            if (first && run.sides == 2) yield return new("depth first", level, where, "depth first", Once(Of(run.from, run.count, false)));
        }
    }

    static IEnumerable<Handed> TownGathered(CastlePieces pieces, CastlePlan plan, Vector3 eye)
    {
        var cover = new List<CastleGathered.Piece>();
        foreach (var block in pieces.squares.GroupBy(s => (CastleGathered.Block(s.x), CastleGathered.Block(s.z))))
            CastleGathered.Cover(block.Select(s => (s, s.Away(eye))).ToList(), cover);
        foreach (var piece in cover)
        {
            var packed = CastlePacked.Of(pieces.squares.Where(s => piece.Holds(s.x, s.z)).SelectMany(s => pieces.Cut(s, piece.level)));
            foreach (var h in Packed("the town", Finenesses[piece.level], $"{piece.x}:{piece.z}, {piece.wide} wide", packed, piece.level is not (CastlePieces.Hand or CastlePieces.Sky), piece.level == CastlePieces.Near)) yield return h;
        }
        foreach (var w in pieces.within)
            if (plan.rooms[w.room - 1].Seen(eye))
                foreach (var part in pieces.CutRoom(w).Take(CastlePieces.ByCandle))
                    foreach (var h in Packed("a room", "near", plan.rooms[w.room - 1].name, CastlePacked.Of(part), false, true)) yield return h;
        foreach (var m in pieces.moving)
        {
            if (m.of.part == CastlePart.Flies || (m.of.at - eye).magnitude >= CastleTownInWorld_SeenTo(m.of.part) + m.reach) continue;
            foreach (var h in Packed("what moves", m.of.part.ToString(), "", CastlePacked.Of(m.cut.skins[CastlePieces.Near]), m.of.part is CastlePart.Turns or CastlePart.Leaf, false, m.of.at)) yield return h;
        }
    }

    static float CastleTownInWorld_SeenTo(CastlePart part) => part switch { CastlePart.Turns => 950f, CastlePart.Leaf => 700f, CastlePart.Chain => 160f, _ => 60f };
}
