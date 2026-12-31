// Everybody in one mesh (#607): what the card is handed for a whole crowd, read as its shader reads it (CrowdRead), is the very triangles drawn before, person by person (CityFolkPosed), nobody missing and nobody twice; a crowd of any outfits is one draw; what has not changed is not handed over again; whoever is left out of the picture is outside it; and the looks it is drawn in are files, with no form for many at once that a build could leave out.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;

public class CrowdTogetherTests
{
    static readonly Lazy<CityPacked> packed = new(() => new CityPacked(new CityWardrobe(File.ReadAllBytes(CityFolkPosed.Kept("chalk"))), true));
    static readonly Lazy<CityFolkPosed> posed = new(() => new CityFolkPosed(packed.Value.wardrobe, true));
    static readonly Vector3 eye = new(0f, 1.6f, 0f);
    const double World = 400.0;

    static List<FolkAsked> Crowd(int many, float apart = 0.05f, int from = 50) => Enumerable.Range(0, many).Select(i =>
    {
        float r = 1.5f + apart * Mathf.Pow(i, 1.5f), a = i * 2.4f;
        var stances = (CityStance[])Enum.GetValues(typeof(CityStance));
        return new FolkAsked { who = from + i, at = new Vector3(r * Mathf.Sin(a), 0.1f * (i % 3), r * Mathf.Cos(a)), heading = new Vector2(Mathf.Sin(i), Mathf.Cos(i)), pace = 0.9f, tall = i % 7 == 0 ? 1.2f : 1.7f, age = i % 7 == 0 ? PersonAge.Child : i % 7 == 1 ? PersonAge.Old : PersonAge.Grown, stance = stances[i % stances.Length], thing = i % 3 == 0 ? "work" : null, bench = i % 2 == 0 };
    }).ToList();

    static List<FolkNow> Now(List<FolkAsked> all, float rain)
    {
        var now = new List<FolkNow>();
        var folk = new CityFolk(packed.Value.wardrobe) { weather = new FolkWeather { rain = rain } };
        folk.Now(all, World - 0.2, eye, now);
        folk.Now(all, World, eye, now);
        return now;
    }

    static (CityFolkLaid laid, CloakBake[] drapes) Laid(List<FolkNow> now, bool rains, CrowdSight sight = default)
    {
        var p = packed.Value;
        var laid = new CityFolkLaid(p);
        var drapes = new CloakBake[p.outfits.Length];
        for (int k = 0; k < p.outfits.Length; k++) laid.Ready(k);
        if (rains)
            for (int k = 0; k < drapes.Length; k++)
            {
                if (p.outfits[k].build.caped) continue;
                drapes[k] = new CloakBake(p.outfits[k].build, p.wardrobe.moves);
                foreach (var f in now.Where(f => f.build == k && f.cloaked))
                    foreach (var act in new[] { f.now.act, f.now.was })
                        if (act != null && CloakBake.Wears(act)) drapes[k].Add(act);
                drapes[k].Flat();
                laid.Draped(k, drapes[k]);
            }
        Again(laid, now, sight);
        return (laid, drapes);
    }

    static void Again(CityFolkLaid laid, List<FolkNow> now, CrowdSight sight = default)
    {
        laid.Begin(World, eye, true, sight);
        foreach (var f in now) laid.Put(f, (f.now.at - eye).magnitude > CityFolk.LessTo ? 0 : CityFolkLaid.Bands, (f.now.at - eye).magnitude > CityFolk.LessTo ? CityFolkLaid.Bands : 0, (f.now.at - eye).magnitude);
        laid.End();
    }

    static CrowdRead Read(CrowdTogether of) => new(of, packed.Value.outfits.Select(o => o.bake).ToArray(), packed.Value.colours, packed.Value.wide);

    static List<(Vector3 at, Vector3 way, Color32 colour)> Pictured(CityFolkLaid laid, CloakBake[] drapes, Vector3 wind, float clock)
    {
        var all = Read(laid.people).Of(CrowdSet.Picture);
        all.AddRange(Read(laid.nearest).Of(CrowdSet.Picture, true));
        if (laid.cloaks.Slots > 0) all.AddRange(new CrowdRead(laid.cloaks, packed.Value.outfits.Select(o => o.bake).ToArray(), packed.Value.cloakColours, CloakSheet.Squares, drapes) { wind = wind, clock = clock }.Of(CrowdSet.Picture));
        all.AddRange(CrowdRead.Of(laid.things));
        return all;
    }

    static List<(Vector3 at, Vector3 way, Color32 colour)> Before(List<FolkNow> now, Vector3 wind)
    {
        var all = new List<(Vector3, Vector3, Color32)>();
        var p = posed.Value;
        (p.wind, p.clock) = (wind, World);
        int near = 0;
        foreach (var f in now)
        {
            var level = CityFolk.LevelOf((f.now.at - eye).magnitude, near, null);
            var face = Vector3.zero;
            if (level == FolkLevel.Near)
            {
                near++;
                face = new FolkFace(f.who).Step(World, f.now.act.speaks, f.now.act.look == FaceShape.Blink);
            }
            p.Lay(f, level, (a, n, c) => all.Add((a, n, c)), face);
        }
        return all;
    }

    static string[] Triangles(List<(Vector3 at, Vector3 way, Color32 colour)> all, bool flat) => Enumerable.Range(0, all.Count / 3).Select(t => (a: all[t * 3], b: all[t * 3 + 1], c: all[t * 3 + 2])).Where(t => !flat || Vector3.Cross(t.b.at - t.a.at, t.c.at - t.a.at).magnitude > 1e-7f).Select(t => $"{t.a.colour.r},{t.a.colour.g},{t.a.colour.b}").OrderBy(s => s, StringComparer.Ordinal).ToArray();

    static void Same(List<(Vector3 at, Vector3 way, Color32 colour)> was, List<(Vector3 at, Vector3 way, Color32 colour)> now)
    {
        Assert.AreEqual(Triangles(was, true), Triangles(now, true), "other colours, or another number of triangles");
        var cells = new Dictionary<(int, int, int), List<(Vector3 at, Vector3 way, Color32 colour)>>();
        (int, int, int) Cell(Vector3 p) => (Mathf.FloorToInt(p.x * 50f), Mathf.FloorToInt(p.y * 50f), Mathf.FloorToInt(p.z * 50f));
        foreach (var c in now)
        {
            if (!cells.TryGetValue(Cell(c.at), out var some)) cells[Cell(c.at)] = some = new();
            some.Add(c);
        }
        foreach (var c in was)
        {
            var (x, y, z) = Cell(c.at);
            bool found = false;
            for (int k = 0; k < 27 && !found; k++)
                found = cells.TryGetValue((x + k % 3 - 1, y + k / 3 % 3 - 1, z + k / 9 - 1), out var some) && some.Any(o => (o.at - c.at).magnitude < 2e-4f && o.colour.Equals(c.colour) && (o.way - c.way).magnitude < 0.02f);
            if (!found) Assert.Fail($"nothing of colour {c.colour.r},{c.colour.g},{c.colour.b} is at {c.at.x:0.0000} {c.at.y:0.0000} {c.at.z:0.0000}, faced {c.way.x:0.00} {c.way.y:0.00} {c.way.z:0.00}");
        }
    }

    [TestCase(0f)]
    [TestCase(0.8f)]
    public void TheCardDrawsTheVeryTrianglesItDrewBefore(float rain)
    {
        var now = Now(Crowd(90), rain);
        var (laid, drapes) = Laid(now, rain > 0f);
        var wind = rain > 0f ? new Vector3(0.22f, 0f, 0.12f) : Vector3.zero;
        Assert.That(new[] { laid.near, laid.middle, laid.less }, Has.All.GreaterThan(5));
        Assert.That(now.Any(f => (f.now.at - eye).magnitude > 25f), Is.True);
        if (rain > 0f) Assert.That(now.Count(f => f.cloaked && (f.now.at - eye).magnitude < CityFolk.MiddleTo), Is.GreaterThan(3));
        Same(Before(now, wind), Pictured(laid, drapes, wind, (float)World));
    }

    [Test]
    public void EverybodysShadeIsTheFigureItWas()
    {
        var now = Now(Crowd(40), 0f);
        var (laid, _) = Laid(now, false);
        var was = new List<(Vector3, Vector3, Color32)>();
        foreach (var f in now)
        {
            float metres = (f.now.at - eye).magnitude;
            if (metres > CityFolk.LessTo) continue;
            var level = metres < CityFolk.MiddleTo ? FolkLevel.Middle : FolkLevel.Less;
            var bare = f;
            bare.stand = WorkStand.None;
            int held = posed.Value.held, before = was.Count;
            posed.Value.Lay(bare, level, (a, n, c) => was.Add((a, n, c)));
            was.RemoveRange(was.Count - (posed.Value.held - held) * 3, (posed.Value.held - held) * 3);
        }
        Same(was, Read(laid.people).Of(CrowdSet.Shade));
    }

    [Test]
    public void ACrowdOfAnyOutfitsIsOneDrawAndHandsOverOnlyWhatChanged()
    {
        var now = Now(Crowd(90), 0f);
        Assert.That(now.Select(f => f.build).Distinct().Count(), Is.GreaterThan(5));
        var (laid, _) = Laid(now, false);
        Assert.That(laid.people.Drawn(CrowdSet.Picture).count, Is.GreaterThan(0));
        Assert.That(laid.people.Drawn(CrowdSet.Fading).count, Is.EqualTo(0));
        Assert.That(laid.people.Changed && laid.people.Anew, Is.True);
        laid.people.Handed();
        laid.nearest.Handed();
        Again(laid, now);
        Assert.That(laid.people.Changed || laid.nearest.Changed, Is.False);
        Assert.That(laid.things.DirtyTo, Is.LessThanOrEqualTo(laid.things.DirtyFrom), "what nobody moved was laid again");
        Again(laid, now.Take(60).ToList());
        Assert.That(laid.people.Changed, Is.True);
        Assert.That(laid.people.Fresh, Is.Empty);
        Assert.That(laid.people.Drawn(CrowdSet.Picture).count, Is.GreaterThan(0));
    }

    [TestCase(false)]
    [TestCase(true)]
    public void AVillagesCrowdIsTheVeryTrianglesItWasToo(bool wet)
    {
        var rows = new PeopleRows(File.ReadAllText(PeopleFiles.Shipped("people.txt")), File.ReadAllText(PeopleFiles.Shipped("parts.txt")));
        var lighter = new LighterFolk(File.ReadAllBytes(Unity("Resources", LighterFolk.File + ".bytes")));
        var folk = rows.All.Where(p => PeopleFiles.Frames.ContainsKey(p.model)).Take(24).Select((p, i) => new LivePerson { index = i, name = p.name, row = p, frame = PeopleFiles.Frames[p.model] }).ToList();
        var far = folk.Select(p => p.row.model).Distinct().ToDictionary(m => m, PeopleFiles.Shape);
        var acts = new[] { Posture.Go, Posture.Stand, Posture.Seat, Posture.Floor }.Select(p => PersonActs.All.First(a => a.posture == p)).ToArray();
        var packs = CrowdPacked.All(far, rows, folk.ConvertAll(p => p.row), wet, lighter);
        var bakes = far.Keys.ToDictionary(m => m, m => new CrowdBake(PeopleFiles.Frames[m], new PersonActing(PeopleFiles.Moves), acts));
        var laid = new VillageCrowdLaid(packs, bakes, folk, wet);
        foreach (string name in laid.names) laid.Ready(name);
        laid.Begin(eye, default);
        var was = new List<(Vector3, Vector3, Color32)>();
        for (int i = 0; i < folk.Count; i++)
        {
            float metres = 11.5f + i * 1.6f;
            var act = acts[i % acts.Length];
            var n = new LiveNow { seen = true, at = new Vector3(metres * Mathf.Sin(i * 2.4f), 0.2f, metres * Mathf.Cos(i * 2.4f)), turn = i * 40f, act = act, actTime = i * 0.37f, share = 1f, seat = 0.42f, looks = eye, wet = wet && i % 2 == 0 };
            bool hat = i % 3 != 0;
            laid.Person(i, n, hat, true, metres);
            int figure = metres > CrowdCost.Baked ? 2 : metres >= CityFolk.MiddleTo * (1f + CityFolk.Slack) ? 1 : 0;
            var two = lighter.Of(folk[i].row.model).Value;
            var shape = figure == 0 ? far[folk[i].row.model] : figure == 1 ? two.less : two.afar;
            var mesh = new CrowdMesh(shape);
            var painted = n.wet ? rows.Wet(folk[i].row, shape) : rows.Squares(folk[i].row, shape);
            var one = CrowdDrawn.Of(bakes[folk[i].row.model], n, Vector3.up * folk[i].frame.EyeHeight, hat);
            foreach (int v in mesh.triangles)
            {
                CrowdDrawn.Point(mesh, bakes[folk[i].row.model], one, v, out var at, out var way);
                was.Add((n.at + n.Turned * at, n.Turned * way, painted[mesh.squares[v]]));
            }
        }
        laid.End();
        Same(was, new CrowdRead(laid.crowd, laid.names.Select(m => bakes[m]).ToArray(), laid.colours, laid.wide).Of(CrowdSet.Picture));
    }

    [Test]
    public void PastTheNearestAPersonsShadeIsThrownByAThirdOfTheirTrianglesAndTheLighterFigureThrowsItsOwn()
    {
        var rows = new PeopleRows(File.ReadAllText(PeopleFiles.Shipped("people.txt")), File.ReadAllText(PeopleFiles.Shipped("parts.txt")));
        var lighter = new LighterFolk(File.ReadAllBytes(Unity("Resources", LighterFolk.File + ".bytes")));
        var row = rows.All.First(p => PeopleFiles.Frames.ContainsKey(p.model));
        var one = new LivePerson { index = 0, name = row.name, row = row, frame = PeopleFiles.Frames[row.model] };
        var far = new Dictionary<string, PersonShape> { [row.model] = PeopleFiles.Shape(row.model) };
        var act = PersonActs.All.First(a => a.posture == Posture.Stand);
        var bakes = new Dictionary<string, CrowdBake> { [row.model] = new CrowdBake(one.frame, new PersonActing(PeopleFiles.Moves), new[] { act }) };
        var laid = new VillageCrowdLaid(CrowdPacked.All(far, rows, new[] { row }, false, lighter), bakes, new List<LivePerson> { one }, false);
        laid.Ready(row.model);
        CrowdMesh body = new(far[row.model]), less = new(lighter.Of(row.model).Value.less);
        foreach (var (metres, seen, thrown) in new[] { (CrowdCost.Near - 1f, body.triangles, body.triangles), (CrowdCost.Near + 0.5f, body.triangles, body.shade), (CityFolk.MiddleTo + 5f, less.triangles, less.triangles) })
        {
            laid.Begin(eye, default);
            laid.Person(0, new LiveNow { seen = true, at = Vector3.forward * metres, act = act, share = 1f, looks = eye }, false, true, metres);
            laid.End();
            Assert.That(laid.crowd.Drawn(CrowdSet.Picture).count, Is.EqualTo(seen.Length), $"seen at {metres}");
            Assert.That(Enumerable.Range(CrowdTogether.FirstShade, CrowdTogether.Shades).Sum(k => laid.crowd.Drawn((CrowdSet)k).count), Is.EqualTo(thrown.Length), $"thrown at {metres}");
        }
    }

    [Test]
    public void ANearBodyInOneIsItsPiecesAndNothingElse()
    {
        var whole = new PersonWhole(new PersonShape("man", File.ReadAllBytes(PeopleFiles.Shipped("Whole", "man.bytes"))));
        foreach (var (how, pieces) in new[] { (PersonWhole.Shown.Bare, new[] { 0, 1 }), (PersonWhole.Shown.Hatted, new[] { 0, 1, 2 }), (PersonWhole.Shown.Headless, new[] { 1 }) })
        {
            var one = whole.Of(how);
            var of = pieces.Select(k => whole.parts[k]).ToArray();
            Assert.That(one.triangles.Select(v => (one.points[v], one.normals[v], one.squares[v], one.bones[v * 4], one.weights[v * 4])), Is.EqualTo(of.SelectMany(p => p.triangles.Select(v => (p.points[v], p.normals[v], p.squares[v], p.bones[v * 4], p.weights[v * 4])))));
            foreach (var (name, moved) in one.shapes) Assert.That(moved, Is.EqualTo(of.SelectMany(p => p.shapes.TryGetValue(name, out var m) ? m : new Vector3[p.points.Length])), name);
            Assert.That(one.shapes.Keys, Is.EquivalentTo(of.SelectMany(p => p.shapes.Keys).Distinct()));
        }
    }

    [Test]
    public void WhoeverHasGoneLeavesRoomForOthers()
    {
        var (laid, _) = Laid(Now(Crowd(400, 0.005f), 0f), false);
        int most = laid.people.Corners;
        laid.people.Handed();
        var few = Now(Crowd(12, 0.05f, 1000), 0f);
        Again(laid, few);
        Again(laid, few);
        Assert.That(laid.people.Corners, Is.LessThan(most / 2));
        Assert.That(laid.people.Anew, Is.True);
        Same(Before(few, Vector3.zero), Pictured(laid, null, Vector3.zero, 0f));
    }

    [Test]
    public void WhoComesOrGoesIsDrawnInTheirPartOfTheDitherAndThrowsNoShade()
    {
        var one = Now(Crowd(1), 0f)[0];
        var laid = Laid(new List<FolkNow>(), false).laid;
        laid.Begin(World, eye, true, default);
        laid.Put(one, 7, 7 * 17 + 16, 44f);
        laid.End();
        var (from, count) = laid.people.Drawn(CrowdSet.Fading);
        Assert.That(count, Is.GreaterThan(0));
        Assert.That(laid.people.Drawn(CrowdSet.Picture).count + Enumerable.Range(CrowdTogether.FirstShade, CrowdTogether.Shades).Sum(k => laid.people.Drawn((CrowdSet)k).count), Is.EqualTo(0));
        Assert.That(new[] { laid.people.rows[4].w, laid.people.rows[CrowdRow.Texels + 4].w }, Is.EqualTo(new[] { 7f, 7f * 17f + 16f }));
    }

    [Test]
    public void NobodyInThePictureIsLeftOutOfIt()
    {
        int left = 0, asked = 0;
        for (int turn = 0; turn < 24; turn++)
        {
            Vector3 ahead = Quaternion.Euler(turn % 3 * 12f - 8f, turn * 15f, 0f) * Vector3.forward;
            var sight = new CrowdSight(eye, ahead, Vector3.up, 60f, 16f / 9f, new Vector3(0.5f, 0.6f, 0.3f).normalized);
            var frame = new SeenFrame(eye, ahead, Vector3.up, 60f, 16f / 9f, new Vector3(0.5f, 0.6f, 0.3f).normalized);
            for (int k = 0; k < 400; k++)
            {
                float r = 0.5f + k * 0.35f, a = k * 2.4f;
                Vector3 at = new(r * Mathf.Sin(a), 0f, r * Mathf.Cos(a)), lo = at - new Vector3(0.7f, 0.1f, 0.7f), hi = at + new Vector3(0.7f, 2.1f, 0.7f);
                asked++;
                if (!sight.Pictures(at, 1f))
                {
                    left++;
                    Assert.That(frame.Pictures(lo, hi), Is.False, $"somebody at {at} is seen, looking {ahead}, and not drawn");
                }
                if (sight.Shades(at, 1f) == 0) Assert.That(frame.Shades(lo, hi), Is.EqualTo(0), $"the shade of somebody at {at} is seen and not drawn");
            }
        }
        Assert.That(left, Is.GreaterThan(asked / 3));
    }

    [Test]
    public void EveryCornerOfANearFaceFacesSomeWay()
    {
        foreach (var o in packed.Value.outfits)
            foreach (var mesh in o.meshes)
            {
                int none = mesh.normals.Count(n => n.sqrMagnitude < 0.9f);
                Assert.That(none, Is.LessThanOrEqualTo(mesh.Vertices / 5000), $"{o.build.name}: {none} of {mesh.Vertices} corners face no way, a speck each");
            }
    }

    [Test]
    public void TheCornersFieldsLieAsUnityLaysThem()
    {
        static int At<T>(string field) => (int)Marshal.OffsetOf<T>(field);
        Assert.That(new[] { At<CrowdCorner>("at"), At<CrowdCorner>("way"), At<CrowdCorner>("square"), At<CrowdCorner>("bones"), At<CrowdCorner>("seated"), Marshal.SizeOf<CrowdCorner>() }, Is.EqualTo(new[] { 0, 12, 24, 32, 48, 64 }));
        Assert.That(new[] { At<CrowdFaceCorner>("lids"), At<CrowdFaceCorner>("opens"), At<CrowdFaceCorner>("rounds"), Marshal.SizeOf<CrowdFaceCorner>() }, Is.EqualTo(new[] { 0, 16, 32, 48 }));
        Assert.That(new[] { At<HeldCorner>("at"), At<HeldCorner>("way"), At<HeldCorner>("square"), Marshal.SizeOf<HeldCorner>() }, Is.EqualTo(new[] { 0, 12, 24, 32 }));
    }

    [Test]
    public void EveryOutfitHasAPageOfOneSizeAndItsOwnRowsOfTheColours()
    {
        var p = packed.Value;
        Assert.That(p.outfits.Select(o => o.bake.rows).Distinct().Count(), Is.EqualTo(1));
        Assert.That(p.Rows, Is.LessThan(16384));
        Assert.That(p.outfits.SelectMany(o => Enumerable.Range(0, CityWardrobe.Looks).Select(k => (int)(o.RowOf(k) * p.High))), Is.EqualTo(Enumerable.Range(0, p.High)));
        var free = p.outfits.Where(o => !o.build.caped).Take(2).Select(o =>
        {
            var b = new CloakBake(o.build, p.wardrobe.moves);
            foreach (var act in o.bake.clips.Keys.Where(CloakBake.Wears).Take(12)) b.Add(act);
            b.Flat();
            Assert.AreEqual(b.Width, CloakBake.WidthOf(o.build));
            return b.Count;
        });
        Assert.That(free.Distinct().Count(), Is.EqualTo(1));
    }

    static string Unity(params string[] parts) => Path.Combine(CityFolkPosed.Root, "unity", "Assets", Path.Combine(parts));

    [Test]
    public void ItsLooksAreFilesAndNoFormOfThemCanBeLeftOutOfABuild()
    {
        string shader = File.ReadAllText(Unity("Boat", "Scripts", "City", "Game", "Shaders", "CrowdPerson.shader"));
        Assert.That(shader, Does.Not.Contain("multi_compile_instancing"), "drawn many at once: a build leaves that form out where no kept look asks for it");
        var words = Regex.Matches(shader, @"shader_feature_local\w*\s+(CROWD_\w+)").Select(m => m.Groups[1].Value).Distinct().ToList();
        Assert.That(words, Is.EquivalentTo(new[] { "CROWD_FACE", "CROWD_CLOAK", "CROWD_FADES" }));
        string drawn = File.ReadAllText(Unity("Boat", "Scripts", "City", "Scene", "CityFolkDrawn.cs")) + File.ReadAllText(Unity("Boat", "Scripts", "City", "Scene", "CityCloaksDrawn.cs"));
        string guid = Regex.Match(File.ReadAllText(Unity("Boat", "Scripts", "City", "Game", "Shaders", "CrowdPerson.shader.meta")), @"guid: (\w+)").Groups[1].Value;
        var asked = new Dictionary<string, string[]> { ["Crowd person"] = new string[0], ["Crowd person fading"] = new[] { "CROWD_FADES" }, ["Crowd person talking"] = new[] { "CROWD_FACE" }, ["Crowd cloak"] = new[] { "CROWD_CLOAK" }, ["Crowd cloak fading"] = new[] { "CROWD_CLOAK", "CROWD_FADES" } };
        foreach (var (look, own) in asked)
        {
            string file = File.ReadAllText(Unity("Resources", look + ".mat"));
            Assert.That(drawn, Does.Contain($"\"{look}\""));
            Assert.That(file, Does.Contain(guid), look);
            Assert.That(Regex.Matches(file.Split("m_InvalidKeywords")[0], @"- (\w+)").Select(m => m.Groups[1].Value).Where(w => w.StartsWith("CROWD_")), Is.EquivalentTo(own), look);
        }
        foreach (string file in new[] { "CityFolkDrawn.cs", "CityCloaksDrawn.cs", "CrowdTogetherDrawn.cs", "HeldTogetherDrawn.cs" }) Assert.That(File.ReadAllText(Unity("Boat", "Scripts", "City", "Scene", file)), Does.Not.Contain("RenderMeshInstanced").And.Not.Contain("EnableKeyword"), file);
    }
}
