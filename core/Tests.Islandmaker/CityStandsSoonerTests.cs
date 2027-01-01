// A great city laid in the order one sees it (#1818, #1820), its meshes packed on workers: a real city's every tile packed is what the drawing thread drew of it before, corner for corner; whatever order its pieces are laid in all of them come; what is at hand and what is seen from the water comes first; and while it is laid each house either stands or its far-off shape still does.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using NUnit.Framework;
using UnityEngine;

[TestFixture, NonParallelizable]
public class CityStandsSoonerTests
{
    static CityPlan plan;
    static IslandShape shape;

    static float Ground(Vector2 p) => Mathf.Max(shape.Height(p), shape.banks.Masonry(p));

    static CitySums Sums()
    {
        float line = (plan.reach > float.NegativeInfinity ? plan.reach : 0f) + CityShore.Margin - 0.05f;
        var sums = new CitySums(plan, Ground, line, 0f, new HashSet<CityPaving.Surface>()) { shape = shape };
        sums.Sum();
        return sums;
    }

    [OneTimeSetUp]
    public void ACity()
    {
        var placed = IslandLayout.All(1, IslandWorld.Current.HandMade(1));
        var sites = WorldSites.Make(1, placed);
        var p = placed.First(q => sites.cityKeys.Contains(q.key) && sites.ThemeOf(q.key).id == "giant");
        shape = IslandMaker.Fitted(p.recipe, out _);
        plan = IslandMaker.Settle(shape, sites.GrantOf(p), sites.OrderOf(p)).city;
    }

    [OneTimeTearDown]
    public void Forgotten() => (plan, shape) = (null, null);

    static string Print(string paint, uint layers, IEnumerable<(Vector3 at, Vector3 normal, Vector2? uv)> corners)
    {
        ulong h = 14695981039346656037UL;
        int n = 0;
        void Mix(float v) => h = (h ^ BitConverter.SingleToUInt32Bits(v)) * 1099511628211UL;
        foreach (var (at, normal, uv) in corners)
        {
            n++;
            Mix(at.x);
            Mix(at.y);
            Mix(at.z);
            Mix(normal.x);
            Mix(normal.y);
            Mix(normal.z);
            if (uv is not { } u) continue;
            Mix(u.x);
            Mix(u.y);
        }
        return $"{paint} {layers} {n} {h:x16}";
    }

    static string PaintOf(KitPaintAsk a) => a.by switch
    {
        PaintedBy.Grain => $"grain {KitMesh.Outdoors(a.look)} {a.grain.name}",
        PaintedBy.Together => "together " + a.looks[0],
        PaintedBy.Palette => "palette",
        PaintedBy.Shared => "shared " + a.look,
        PaintedBy.Even => "even " + a.look,
        _ => "look " + a.look,
    };

    static List<string> Now(List<PackedMesh> meshes) => meshes.SelectMany(m => m.parts.Select(part => Print(PaintOf(part.paint), m.layers, Enumerable.Range(part.from, part.count).Select(i =>
    {
        int c = m.few != null ? m.few[i] : m.many[i];
        return m.placed != null ? (m.placed[c].at, m.placed[c].normal, (Vector2?)m.placed[c].uv) : (m.plain[c].at, m.plain[c].normal, null);
    })))).OrderBy(s => s, StringComparer.Ordinal).ToList();

    static string Alone(KitMesh.Skin k, bool even)
    {
        var uvs = new List<Vector2>();
        if (KitPlaces.Plaited(k.look)) uvs = KitPlaces.Metred(k, KitPlaces.PlaitMetres);
        else for (int i = 0; k.Painted && i < k.vertices.Count; i++) uvs.Add(k.UvOf(i));
        string paint = even && !(k.Painted && k.grain != null) && KitEven.Is(k) ? "even " + KitTogether.DrawnIn(k.look) : k.Painted && k.grain != null ? $"grain {KitMesh.Outdoors(k.look)} {k.grain.name}" : "look " + KitTogether.DrawnIn(k.look);
        return Print(paint, KitPlaces.Layers(k.look, 1u), k.triangles.Select(t => (k.vertices[t], k.normals[t], uvs.Count > 0 ? uvs[t] : (Vector2?)null)));
    }

    static List<string> WholeBefore(KitMesh mesh) => KitTogether.Shared(mesh.skins).Select(g =>
    {
        if (g.Count == 1) return Alone(g[0], true);
        string shared = KitTogether.DrawnIn(KitTogether.SharedAs(g[0].look));
        return Print("shared " + shared, KitPlaces.Layers(g[0].look, 1u), g.SelectMany(k => k.triangles.Select(t => (k.vertices[t], k.normals[t], (Vector2?)new Vector2((KitTints.Of(shared).Of(KitMesh.Outdoors(k.look)) + 0.5f) / 256f, 0.5f)))));
    }).OrderBy(s => s, StringComparer.Ordinal).ToList();

    static List<string> PlainBefore(KitMesh mesh)
    {
        bool Own(KitMesh.Skin k) => k.Painted && k.grain != null || KitPaintings.Of(k.look) != null || Array.IndexOf(CityLooks.CutSheets, k.look) >= 0;
        var all = mesh.skins.Where(k => Own(k) && k.vertices.Count > 0).Select(k => Alone(HomeGrain.Laid(k), false)).ToList();
        var plain = mesh.skins.Where(k => !Own(k)).ToList();
        if (plain.Sum(k => k.vertices.Count) > 0)
            all.Add(Print("palette", 1u, plain.SelectMany(k => k.triangles.Select(t => (k.vertices[t], k.normals[t], (Vector2?)(k.look == KitAfar.Look ? k.uvs[t] : new Vector2(KitTints.PaletteU(k.look), KitTints.PaletteV)))))));
        return all.OrderBy(s => s, StringComparer.Ordinal).ToList();
    }

    [Test]
    public void EveryTileOfACityPackedIsWhatWasDrawnOfItBefore()
    {
        var (before, now) = (Sums(), Sums());
        Assert.AreEqual(before.houses.tiles.Count, now.houses.tiles.Count);
        Assert.That(before.houses.tiles.Count, Is.GreaterThan(50));
        int solids = 0;
        for (int i = 0; i < before.houses.tiles.Count; i++)
        {
            var t = before.houses.tiles[i];
            t.makeSeen();
            t.makeNear();
            var l = now.pieces.tiles[i];
            l.plain.Make();
            l.whole.Make();
            Assert.IsNull(l.plain.failed ?? l.whole.failed);
            CollectionAssert.AreEqual(PlainBefore(t.plain), Now(l.plain.packed), "plain, tile " + i);
            CollectionAssert.AreEqual(WholeBefore(t.whole), Now(l.whole.packed), "whole, tile " + i);
            Assert.AreEqual(t.walkedInto.Triangles > 0, t.open);
            if (l.walked == null) continue;
            l.walked.Make();
            var solid = l.walked.solid;
            CollectionAssert.AreEqual(KitTogether.Shared(t.walkedInto.skins).SelectMany(g => g).SelectMany(k => k.triangles.Select(c => k.vertices[c])).ToList(), solid.triangles.Select(c => solid.at[c]).ToList());
            solids++;
        }
        Assert.That(solids, Is.GreaterThan(5));
        CollectionAssert.AreEqual(
            before.cuts.Select(c => Print("look " + c.surface, 1u, c.triangles.Select(t => (c.vertices[t], c.normals[t], (Vector2?)c.uvs[t])))).OrderBy(s => s, StringComparer.Ordinal),
            now.pieces.ground.SelectMany(p => { p.Make(); return Now(p.packed); }).OrderBy(s => s, StringComparer.Ordinal), "the ground");
        Assert.That(now.pieces.ground.Count, Is.LessThan(before.cuts.Count / 2));
    }

    [Test]
    public void ItsFurniturePackedIsWhatWasDrawnOfItBefore()
    {
        var (before, now) = (Sums(), Sums());
        var were = before.furniture.tiles.ToDictionary(kv => (CityFurniture.MiddleOf(kv.Key.tile), kv.Key.size), kv => kv.Value);
        foreach (var (piece, size) in now.pieces.furniture)
        {
            piece.Make();
            var expected = KitTogether.Of(were[(piece.at, size)].skins.Select(HomeGrain.Laid), RainyTowns.On).Select(g => g.skins.Count == 1
                ? Alone(g.skins[0], false)
                : Print("together " + g.skins[0].look, KitPlaces.Layers(g.skins[0].look, 1u), g.skins.SelectMany(k => k.triangles.Select(t => (k.vertices[t], k.normals[t], (Vector2?)new Vector2((KitTints.Of(g.key).Of(KitMesh.Outdoors(k.look)) + 0.5f) / 256f, 0.5f)))))).OrderBy(s => s, StringComparer.Ordinal);
            CollectionAssert.AreEqual(expected, Now(piece.packed));
        }
    }

    [Test]
    public void ACornersFieldsLieInTheOrderUnityLaysThem()
    {
        Assert.AreEqual(24, Marshal.SizeOf<PackedMesh.Plain>());
        Assert.AreEqual(12, (int)Marshal.OffsetOf<PackedMesh.Plain>("normal"));
        Assert.AreEqual(32, Marshal.SizeOf<PackedMesh.Placed>());
        Assert.AreEqual(12, (int)Marshal.OffsetOf<PackedMesh.Placed>("normal"));
        Assert.AreEqual(24, (int)Marshal.OffsetOf<PackedMesh.Placed>("uv"));
    }

    [Test]
    public void AMeshIsCutBeforeItGrowsTooLargeAndKeepsItsBounds()
    {
        KitMesh.Skin Skin(int n, float x)
        {
            var k = new KitMesh.Skin("Stone");
            for (int i = 0; i < n; i++)
            {
                k.vertices.Add(new Vector3(x + i % 7, i % 5, i % 3));
                k.normals.Add(Vector3.up);
            }
            for (int i = 0; i + 2 < n; i += 3) k.triangles.AddRange(new[] { i, i + 1, i + 2 });
            return k;
        }
        var pieces = new[] { 300, 500, 400, 100 }.SelectMany((n, i) => KitPacked.Given(Skin(n, i * 10), "a")).ToList();
        foreach (var p in pieces) p.placed = false;
        foreach (var p in pieces) p.uvs = null;
        var made = KitPacked.Meshes("m", pieces, 900);
        CollectionAssert.AreEquivalent(new[] { 800, 500 }, made.Select(m => m.Corners));
        foreach (var m in made)
        {
            Assert.AreEqual(m.plain.Min(c => c.at.x), m.least.x);
            Assert.AreEqual(m.plain.Max(c => c.at.x), m.most.x);
        }
        Assert.IsNotNull(KitPacked.Meshes("m", KitPacked.Given(Skin(66000, 0f), "a").Select(p => { p.placed = false; p.uvs = null; return p; }).ToList())[0].many);
    }

    [Test]
    public void ANamesPlaceInATableIsTheSameFromEveryThread()
    {
        var places = new TintPlaces(256);
        var names = Enumerable.Range(0, 200).Select(i => "look " + i).ToArray();
        var found = new int[8][];
        Parallel.For(0, 8, t => found[t] = names.Select(places.Of).ToArray());
        for (int t = 1; t < 8; t++) CollectionAssert.AreEqual(found[0], found[t]);
        CollectionAssert.AreEquivalent(Enumerable.Range(0, 200), found[0]);
    }

    static List<LayingPiece> Ordered(CitySums sums, Vector3 eye, Vector3 forward) => sums.pieces.all.OrderBy(p => LayingOrder.Key(p, eye, forward)).ToList();

    static (Vector3 eye, Vector3 forward) OnTheWater(float off)
    {
        var (_, end) = CityPaving.QuayLine(plan);
        var sea = plan.seaward.normalized;
        return (new Vector3(end.x + sea.x * off, 4f, end.y + sea.y * off), new Vector3(-sea.x, 0f, -sea.y));
    }

    [Test]
    public void FromTheWaterTheQuayComesFirstThenTheFrontAndWhatStandsHighAndNothingNearBeforeAllIsSeen()
    {
        var sums = Sums();
        var (eye, forward) = OnTheWater(1500f);
        var all = Ordered(sums, eye, forward);
        Assert.That(all.Take(3).Any(p => p.kind == LayingKind.Quay), all[0].what);
        int lastSeen = all.FindLastIndex(p => LayingOrder.SeenFirst(p, LayingOrder.Away(p, eye))), firstNear = all.FindIndex(p => p.kind is LayingKind.Whole or LayingKind.Solid or LayingKind.Box or LayingKind.Small);
        Assert.That(firstNear, Is.GreaterThan(lastSeen));
        var tiles = new HashSet<int>(all.Take(lastSeen + 1).Where(p => p.Level).Select(p => p.tile));
        Assert.AreEqual(sums.pieces.tiles.Count, tiles.Count, "each tile has a level among what is laid first");
        var low = new LayingPiece(LayingKind.Block, new Vector3(0f, 2f, 1100f), 0f, 600f, LayingPieces.Everywhere, "low");
        var high = new LayingPiece(LayingKind.Block, new Vector3(0f, 40f, 1100f), 0f, 600f, LayingPieces.Everywhere, "high");
        Assert.That(LayingOrder.Key(high, Vector3.zero, Vector3.forward), Is.LessThan(LayingOrder.Key(low, Vector3.zero, Vector3.forward)));
    }

    [Test]
    public void InAStreetAllWithinSixtyMetresComesFirstAndWhatIsBehindAfterWhatIsBefore()
    {
        var sums = Sums();
        var eye = new Vector3(plan.market.x, Ground(plan.market) + 1.7f, plan.market.y);
        var all = Ordered(sums, eye, Vector3.forward);
        int near = all.Count(p => LayingOrder.Away(p, eye) <= LayingOrder.AtHand && p.kind != LayingKind.Root);
        Assert.That(near, Is.GreaterThan(20));
        Assert.That(all.Take(near).All(p => LayingOrder.Away(p, eye) <= LayingOrder.AtHand));
        LayingPiece At(float z) => new(LayingKind.Plain, new Vector3(0f, 0f, z), 5f, 150f, 600f, "a house");
        Assert.That(LayingOrder.Key(At(200f), Vector3.zero, Vector3.forward), Is.LessThan(LayingOrder.Key(At(-180f), Vector3.zero, Vector3.forward)));
        Assert.That(LayingOrder.Key(At(200f), Vector3.zero, Vector3.back), Is.GreaterThan(LayingOrder.Key(At(-180f), Vector3.zero, Vector3.back)));
        Assert.That(LayingOrder.Again(Vector3.zero, Vector3.forward, Vector3.zero, Vector3.right));
        Assert.That(LayingOrder.Again(Vector3.zero, Vector3.forward, Vector3.right * 40f, Vector3.forward));
        Assert.That(LayingOrder.Again(Vector3.zero, Vector3.forward, Vector3.right, Vector3.forward), Is.False);
    }

    static LayingRound Round(CitySums sums, Action<LayingPiece> laid, Action<Action> work = null)
    {
        double now = 0.0;
        var round = new LayingRound(() => now += 0.0001, work ?? (w => w()));
        foreach (var piece in sums.pieces.all)
        {
            var p = piece;
            p.lay = () =>
            {
                if (p.packed is { Count: > 1 })
                {
                    p.packed.RemoveAt(p.packed.Count - 1);
                    return false;
                }
                laid(p);
                return true;
            };
            round.Add(p);
        }
        return round;
    }

    [Test]
    public void AfterAJumpAndATurnEveryPieceStillComesOnceAndTheCityIsSeenWholeLongBeforeAllOfItStands()
    {
        var sums = Sums();
        var laid = new List<LayingPiece>();
        var round = Round(sums, laid.Add);
        var (eye, forward) = OnTheWater(1500f);
        int frame = 0, seen = -1;
        for (; round.Left; frame++)
        {
            Assert.That(frame, Is.LessThan(100000));
            if (frame == 5) (eye, forward) = (new Vector3(plan.market.x, 3f, plan.market.y), Vector3.right);
            if (frame == 9) forward = Vector3.left;
            Assert.That(round.Step(eye, forward, 0.002), Is.GreaterThan(0));
            if (seen < 0 && round.SeenWhole) seen = laid.Count;
        }
        Assert.IsNull(sums.pieces.all.Find(p => p.failed != null)?.failed);
        CollectionAssert.AreEquivalent(sums.pieces.all, laid);
        Assert.AreEqual(3, round.Orders);
        Assert.That(seen, Is.InRange(1, laid.Count * 2 / 3));
        Assert.That(sums.houses.tiles.All(t => t.whole.Triangles == 0 && t.plain.Triangles == 0), "what was packed is let go");
    }

    [Test]
    public void WhatIsNotMadeYetIsNotWaitedForAndNoMoreIsHandedOutThanIsAllowed()
    {
        var handed = new Queue<Action>();
        int laid = 0;
        double now = 0.0;
        var round = new LayingRound(() => now += 0.0005, handed.Enqueue);
        LayingPiece Piece(float z, bool made) => new(LayingKind.Plain, new Vector3(0f, 0f, z), 0f, 0f, LayingPieces.Everywhere, "a house") { make = made ? () => { } : null, lay = () => { laid++; return true; } };
        for (int i = 0; i < 40; i++) round.Add(Piece(100f + i, true));
        round.Add(Piece(900f, false));
        Assert.AreEqual(1, round.Step(Vector3.zero, Vector3.forward, 0.002));
        Assert.AreEqual(LayingRound.Ahead, handed.Count);
        Assert.AreEqual(0, round.Step(Vector3.zero, Vector3.forward, 0.002));
        while (round.Left)
        {
            while (handed.Count > 0) handed.Dequeue()();
            round.Step(Vector3.zero, Vector3.forward, 0.002);
        }
        Assert.AreEqual(41, laid);
    }

    [Test]
    public void ACityWorkedOutAheadIsTakenOverHoweverFarItIsAndNoPieceIsMadeTwice()
    {
        foreach (int after in new[] { 0, 3, 40, 100000 })
        {
            float line = plan.reach + CityShore.Margin - 0.05f;
            var sums = new CitySums(plan, Ground, line, 0f, new HashSet<CityPaving.Surface>()) { shape = shape };
            var queue = new Queue<Action>();
            var (eye, forward) = OnTheWater(3000f);
            var ahead = new LayingAhead(1, 7, sums, eye, w =>
            {
                queue.Enqueue(w);
                return new Task(() => { });
            });
            queue.Dequeue();
            sums.Sum();
            var made = new Dictionary<LayingPiece, int>();
            foreach (var p in sums.pieces.all.Where(p => p.make != null))
            {
                var make = p.make;
                p.make = () =>
                {
                    made[p] = made.TryGetValue(p, out int n) ? n + 1 : 1;
                    make();
                };
            }
            ahead.Begin();
            for (int i = 0; i < after && queue.Count > 0; i++) queue.Dequeue()();
            Assert.That(after == 0 || ahead.Made > 0);
            ahead.Take();
            while (queue.Count > 0) queue.Dequeue()();
            var laid = new List<LayingPiece>();
            var round = Round(sums, laid.Add);
            while (round.Left) round.Step(eye, forward, 0.002);
            Assert.AreEqual(sums.pieces.all.Count, laid.Count);
            Assert.That(made.Values, Is.All.EqualTo(1));
        }
    }

    [Test]
    public void WhileACityIsLaidRoundOneEachHouseStandsOrItsFarOffShapeStillDoes()
    {
        var sums = Sums();
        var round = Round(sums, _ => { });
        var skyline = CitySkyline.Of(plan, Ground, 0f);
        Assert.AreEqual(skyline.vertices.Count, skyline.of.Count);
        var held = new SkylineHeld(skyline.mids, sums.pieces);
        Assert.That(Enumerable.Range(0, held.Buildings).Count(held.Tiled), Is.GreaterThan(20));
        round.Add(new LayingPiece(LayingKind.Root, Vector3.zero, 0f, 0f, LayingPieces.Everywhere, "the plain houses") { lay = () => true });
        Assert.That(held.Again(round.Stands, round.RootsStand), Is.False);
        var eye = new Vector3(plan.market.x, 3f, plan.market.y);
        Assert.That(SkylineHeld.Among(sums.pieces, eye));
        Assert.That(SkylineHeld.Among(sums.pieces, OnTheWater(2500f).eye), Is.False);
        int steps = 0;
        while (round.Left && !round.SeenWhole)
        {
            round.Step(eye, Vector3.forward, 0.002);
            held.Again(round.Stands, round.RootsStand);
            if (steps++ % 5 != 0) continue;
            var shown = new HashSet<int>(skyline.Without(held.Stands).Select(v => skyline.of[v]));
            for (int b = 0; b < held.Buildings; b++) Assert.That(held.Stands(b) != shown.Contains(b), "building " + b);
        }
        Assert.That(steps, Is.GreaterThan(3));
        Assert.AreEqual(held.Buildings, held.Standing);
    }

    [Test]
    public void AmongShipsTheFarOffShapesStayUntilTheWholeIsSeen()
    {
        var mids = new[] { Vector2.zero, Vector2.one };
        var none = new List<IEnumerable<CityPlot>>();
        var ships = new SkylineHeld(mids, none, true);
        Assert.That(ships.Again(_ => true, true), Is.False);
        Assert.AreEqual(0, ships.Standing);
        var plain = new SkylineHeld(mids, none, false);
        Assert.That(plain.Again(_ => true, true));
        Assert.AreEqual(2, plain.Standing);
    }

    [TestCase(false, false, false, ExpectedResult = false, TestName = "ItsIslandNotShownNothingOfItIs")]
    [TestCase(true, false, false, ExpectedResult = false, TestName = "FromTheWaterItWaitsUntilItIsWhole")]
    [TestCase(true, true, false, ExpectedResult = true, TestName = "AmongItsHousesEachIsSeenAsItIsLaid")]
    [TestCase(true, false, true, ExpectedResult = true, TestName = "WholeAsSeenItIsShown")]
    public bool WhenACityIsShown(bool island, bool among, bool whole) => SkylineHeld.Shows(island, among, whole);

    [Test]
    public void TheCitysWorkGoesBeforeALongLoopThatWasThereFirst()
    {
        const int Long = 400;
        int did = 0;
        using var begun = new System.Threading.ManualResetEventSlim();
        var loop = LowWork.Run(() => LowWork.For(0, Long, _ =>
        {
            System.Threading.Interlocked.Increment(ref did);
            begun.Set();
            System.Threading.Thread.Sleep(10);
        }));
        begun.Wait();
        int after = 0;
        LayingRound.Awaits(() => after = System.Threading.Volatile.Read(ref did)).Wait();
        loop.Wait();
        Assert.That(after, Is.InRange(1, Long / 2));
    }

    [Test]
    public void TheShoreIsBareAtNoMoment()
    {
        foreach (bool among in new[] { false, true })
            foreach (bool whole in new[] { false, true })
                foreach (bool still in new[] { false, true })
                    Assert.That(SkylineHeld.Holds(true, true, whole, still) || SkylineHeld.Shows(true, among, whole) && !still);
    }
}
