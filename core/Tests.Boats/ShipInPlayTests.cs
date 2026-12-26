using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// The ship made as a home as the game draws and uses her, the plain half (ShipStory, ShipLaid, ShipRooms, ShipLight, ShipSailPaint, ShipGround, ShipLampLights, ShipCalls): her story kept and read back; every triangle of hers laid once, by room; what is seen from where; her far shape no other shape; the pictures on her sails on the side they belong whichever way the yard goes; the patches of fire, wet and holes lying on the planks as drawn; and the game's own things (the hatch cover, the bucket, the horn, the spare spar, the harpoon gun, the shipped oars, the anchor's tackle) in nothing of hers.
public class ShipInPlayTests
{
    static readonly ShipAge[] Ages = { ShipAge.New, ShipAge.LivedIn, ShipAge.LastNight };
    static readonly Dictionary<ShipAge, Lazy<ShipLaid>> laid = Ages.ToDictionary(a => a, a => new Lazy<ShipLaid>(() => ShipLaid.Of(Played(a))));

    static ShipDress Played(ShipAge a) => new() { age = a, sailsSet = false, oarsDrawn = false, played = true };

    static IEnumerable<Vector3> Points(KitMesh.Skin k, float every)
    {
        for (int t = 0; t < k.triangles.Count; t += 3)
        {
            Vector3 a = k.vertices[k.triangles[t]], b = k.vertices[k.triangles[t + 1]], c = k.vertices[k.triangles[t + 2]];
            int n = Mathf.Clamp(Mathf.CeilToInt(Mathf.Max((b - a).magnitude, Mathf.Max((c - a).magnitude, (c - b).magnitude)) / every), 1, 200);
            for (int i = 0; i <= n; i++)
                for (int j = 0; j <= n - i; j++) yield return a + (b - a) * (i / (float)n) + (c - a) * (j / (float)n);
        }
    }

    static string Shape(ShipStory s) => $"{s.Age} {s.Name} [{string.Join(",", s.Gifts)}]";

    [Test]
    public void HerStoryRunsFromNewToLivedInToTheLastNightAndIsKept()
    {
        var s = new ShipStory();
        int moved = 0;
        s.Changed += () => moved++;
        Assert.AreEqual(ShipAge.New, s.Age);
        Assert.IsFalse(s.CallAt("a hat"), "no city gives that");
        Assert.IsTrue(s.CallAt("bells"));
        Assert.IsFalse(s.CallAt("bells"), "a city gives its keepsake once");
        Assert.AreEqual(ShipAge.LivedIn, s.Age);
        Assert.IsTrue(s.Dress().Has("bells"));
        Assert.IsFalse(s.Dress().Has("knot"), "she has not called there");
        s.BeforeTheLastVoyage(true);
        Assert.AreEqual(ShipAge.LastNight, s.Age);
        s.Call("wild; goose, 7");
        Assert.AreEqual("WILD GOOSE", s.Name);
        Assert.AreEqual(3, moved);
        Assert.AreEqual(Shape(s), Shape(ShipStory.Parse(s.Text)));
        s.BeforeTheLastVoyage(false);
        Assert.AreEqual(ShipAge.LivedIn, s.Age);
    }

    [Test]
    public void ALineSheCannotReadIsANewShips([Values(null, "", "nonsense", "9;X;bells;1;5;bone", "1;;;;;", "1;GREYLAG;hat,bells;x;99;bone")] string text)
    {
        var s = ShipStory.Parse(text);
        Assert.AreEqual(ShipStory.FirstName, s.Name);
        if (text == null || !text.StartsWith("1;G")) Assert.AreEqual(Shape(new ShipStory()), Shape(s));
        else Assert.AreEqual("LivedIn GREYLAG [bells]", Shape(s));
    }

    [Test]
    public void AToolCanAskForHerAtAnyAge()
    {
        Assert.AreEqual(ShipAge.New, ShipStory.Asked(new[] { "game", "-ship-made" }).Age);
        Assert.AreEqual(ShipAge.New, ShipStory.Asked(new[] { "game", "-ship-made", "-views" }).Age);
        Assert.AreEqual(ShipAge.LivedIn, ShipStory.Asked(new[] { "game", "-ship-made", ShipStory.LivedIn }).Age);
        Assert.AreEqual(ShipMade.Keepsakes.Length, ShipStory.Asked(new[] { "-ship-made", ShipStory.TheLastNight }).Gifts.Count);
        Assert.AreEqual(ShipAge.LastNight, ShipStory.Asked(new[] { "-ship-made", ShipStory.TheLastNight }).Age);
    }

    [Test]
    public void AllThatCanBecomeOfHerIsShortEnoughToSend()
    {
        var s = new ShipStory();
        foreach (var k in ShipMade.Keepsakes) s.CallAt(k.gift);
        s.Call("WWWWWWWWWWWWWWWWWWWW");
        s.BeforeTheLastVoyage(true);
        Assert.LessOrEqual(System.Text.Encoding.UTF8.GetByteCount(s.Text), 125);
        Assert.AreEqual(Shape(s), Shape(ShipStory.Parse(s.Text)));
    }

    [Test]
    public void EachPiecePaidForStandsOnTheSlipAndHerStoryKeepsNoCountOfThem()
    {
        var s = new ShipStory();
        for (int paid = 1; paid <= 5; paid++) Assert.AreEqual((ShipStage)(paid - 1), s.SlipDress(paid).stage);
        Assert.IsTrue(s.SlipDress(5).sailsSet);
        Assert.AreEqual("2;GREYLAG;;0", s.Text);
    }

    [Test]
    public void AnOlderStoryIsReadButForItsCountOfPieces() => Assert.AreEqual("LivedIn GREYLAG [bells,knot]", Shape(ShipStory.Parse("1;GREYLAG;bells,knot;0;3;bone")));

    [Test]
    public void SheLiesOnTheSlipBowUpItWithHerKeelBlocksOnTheGround()
    {
        Vector3 up = new(100f, 1.2f, 40f), down = new(100f, -0.4f, 10f);
        var (at, turn) = ShipMadeSlip.Place(up, down);
        Assert.Greater(Vector3.Dot(turn * Vector3.forward, (up - down).normalized), 0.9999f);
        var middle = at + turn * new Vector3(0f, ShipMadeSlip.Ground, 0f);
        Assert.Less((middle - (up + down) * 0.5f).magnitude, 1e-3f);
    }

    [Test]
    public void SheHasCalledOnlyWhenSheLiesStillByTheQuay()
    {
        Vector2 quay = new(0f, 0f), end = new(60f, 0f);
        Assert.IsTrue(ShipCalls.At(new Vector2(60f, 12f), quay, end, 0.2f));
        Assert.IsFalse(ShipCalls.At(new Vector2(60f, 12f), quay, end, 5f), "sailing past");
        Assert.IsFalse(ShipCalls.At(new Vector2(60f, 400f), quay, end, 0f), "far off");
    }

    [Test]
    public void EveryTriangleOfHersIsLaidOnceAndHerRoomsAreParted([ValueSource(nameof(Ages))] ShipAge a)
    {
        var l = laid[a].Value;
        int whole = ShipMade.Pieces(Played(a)).Sum(p => p.Triangles(false) + p.Triangles(true));
        Assert.AreEqual(whole, l.Triangles(p => !p.far && !p.shut));
        for (int r = 0; r < ShipRooms.Count; r++) Assert.Greater(l.Triangles(p => p.room == r && !p.shut), 1000, ShipRooms.Names[r]);
        int outside = l.Triangles(p => !p.far && p.room < 0), far = l.Triangles(p => p.far), draws = l.Draws(p => !p.far && p.room < 0);
        TestContext.Out?.WriteLine($"{a}: outside {outside} in {draws} draws, from afar {far}, rooms {string.Join(", ", Enumerable.Range(0, 3).Select(r => l.Triangles(p => p.room == r && !p.shut)))}");
        Assert.Less(outside, ShipMade.OutsideMost);
        Assert.Less(far, outside * 0.75f, "her far shape is hardly lighter");
        Assert.LessOrEqual(draws, 115);
        foreach (var p in l.parts)
            foreach (var k in p.skins)
            {
                Assert.IsTrue(k.triangles.All(i => i >= 0 && i < k.vertices.Count), p.name);
                Assert.IsTrue(k.vertices.Concat(k.normals).All(v => float.IsFinite(v.x + v.y + v.z)), p.name);
            }
    }

    [Test]
    public void WhatHasNoPlacesOnItsPaintCloseToHasNoneFromAfarSoItsColourHolds()
    {
        int cloths = 0;
        foreach (var l in laid.Values.Select(v => v.Value))
            foreach (var near in l.parts.Where(p => !p.far && p.room < 0))
                foreach (var far in l.parts.Where(p => p.far && p.name == near.name).SelectMany(p => p.skins))
                {
                    Assert.AreEqual(near.skins.Find(k => k.look == far.look).Painted, far.Painted, $"{near.name}: {far.look}");
                    if (!far.Painted && KitPaintings.Seen(far.look).g < KitMesh.ColourOf(far.look).g - 0.05f) cloths++;
                }
        Assert.Greater(cloths, 0);
    }

    [Test]
    public void FromAfarSheIsTheSameShape()
    {
        var l = laid[ShipAge.LivedIn].Value;
        foreach (var near in l.parts.Where(p => !p.far && p.room < 0))
        {
            var far = l.parts.Find(p => p.far && p.name == near.name);
            Assert.IsNotNull(far, near.name);
            foreach (int axis in new[] { 0, 1, 2 })
            {
                float Most(ShipLaid.Part p, float sign) => p.skins.SelectMany(k => k.vertices).Max(v => v[axis] * sign);
                foreach (float sign in new[] { -1f, 1f }) Assert.AreEqual(Most(near, sign), Most(far, sign), 0.15f, $"{near.name}, axis {axis}");
            }
        }
    }

    [Test]
    public void ARoomIsDrawnFromInsideItOrThroughItsWays()
    {
        bool[] Seen(Vector3 eye) => Enumerable.Range(0, ShipRooms.Count).Select(r => ShipRooms.Drawn(r, eye)).ToArray();
        float eye = ShipPlan.Eye;
        Assert.IsTrue(ShipRooms.Drawn(ShipRooms.Cabin, new Vector3(0f, ShipPlan.MainDeck + eye, 10f)), "in the cabin");
        Assert.IsTrue(ShipRooms.Drawn(ShipRooms.Stern, new Vector3(0.5f, ShipPlan.MainDeck + eye, -12f)), "in the stern room");
        Assert.IsTrue(ShipRooms.Drawn(ShipRooms.Lower, new Vector3(1f, ShipPlan.LowerDeck + eye, 2f)), "on the lower deck");
        Assert.IsTrue(ShipRooms.Drawn(ShipRooms.Cabin, new Vector3(0f, ShipPlan.MainDeck + eye, 3f)), "before the cabin's open door");
        Assert.IsTrue(ShipRooms.Drawn(ShipRooms.Lower, new Vector3(0f, ShipPlan.MainDeck + eye, -4.4f)), "at the head of the hatch's stair");
        CollectionAssert.AreEqual(new[] { false, false, false }, Seen(new Vector3(30f, 2f, 0f)), "from a raft 30 m off");
        CollectionAssert.AreEqual(new[] { false, false, false }, Seen(new Vector3(0f, ShipPlan.NestFloor + eye, ShipPlan.MastForward)), "from the crow's nest");
        Assert.IsFalse(ShipRooms.Drawn(ShipRooms.Stern, ShipPlan.HelmEye), "from the wheel, over the stern room");
        Assert.IsFalse(ShipRooms.Drawn(ShipRooms.Cabin, new Vector3(0f, ShipPlan.ForeDeck + eye, 11f)), "from the fore deck, over the cabin");
    }

    [Test]
    public void TheDarkFillsEveryWayIntoARoomThatIsNotDrawn()
    {
        for (int r = 0; r < ShipRooms.Count; r++)
        {
            var dark = laid[ShipAge.New].Value.parts.Single(p => p.shut && p.room == r);
            foreach (var w in ShipRooms.Ways.Where(w => w.room == r))
                Assert.IsTrue(dark.skins.SelectMany(k => Points(k, 0.1f)).Any(p => (p - w.at).magnitude < ShipRooms.Deep + 0.08f), $"{ShipRooms.Names[r]} at {w.at}");
        }
    }

    [Test]
    public void SheTurnsToHerLighterShapeFarOffAndBackNearer()
    {
        Vector3 At(float off) => new(ShipPlan.Breadth * 0.5f + off, 2f, 0f);
        Assert.IsFalse(ShipRooms.Light(At(30f), false));
        Assert.IsTrue(ShipRooms.Light(At(45f), false));
        Assert.IsTrue(ShipRooms.Light(At(38f), true), "no flicker at the line");
        Assert.IsFalse(ShipRooms.Light(At(30f), true));
        Assert.AreEqual(0f, ShipRooms.Off(new Vector3(0f, ShipPlan.NestFloor + 1.6f, 0.75f)));
    }

    [Test]
    public void ThePictureStaysOnItsOwnSideWhicheverWayTheYardGoes([Values(-70f, -53f, 53f, 70f)] float boom)
    {
        var points = new Vector3[SailShape.Points];
        foreach (var m in ShipPlan.Masts)
        {
            SailShape.Shape(points, true, 0f, 0f, 0f, 0f, SailShape.ShipHang(new SailShape.Hang(), m, 1f, m.diameter * 0.225f), false);
            float braced = SailShape.Braced(boom, true, m.bracedShort), share = ShipSailPaint.Share(1f, boom);
            var turn = Quaternion.Euler(0f, -braced, 0f);
            for (int i = 0; i <= SailShape.Across; i += SailShape.Across)
            {
                float x = (turn * points[i]).x, u = ShipSailPaint.PictureAt(new Vector2(i / (float)SailShape.Across, 0f), share).x;
                Assert.AreEqual(x > 0f, u > 0.5f, $"{m.name} at {boom}: the cloth's edge at {x:0.0} m shows the picture's {u}");
            }
        }
    }

    [Test]
    public void TakenUpTheClothShowsThePicturesHeadAndNotAllOfItSquashed()
    {
        Assert.AreEqual(1f, ShipSailPaint.PictureAt(new Vector2(0.5f, 1f), 0.4f).y, 1e-5f, "at the yard");
        Assert.AreEqual(0.6f, ShipSailPaint.PictureAt(new Vector2(0.5f, 0f), 0.4f).y, 1e-5f, "at the foot");
        Assert.AreEqual(0f, ShipSailPaint.PictureAt(new Vector2(0.5f, 0f), 1f).y, 1e-5f);
    }

    [Test]
    public void TheGreylagIsOnTwoSailsAndOnlyALivedInShipIsPatched()
    {
        int Count(ShipDress d, int m, string look) => ShipSailPaint.Faces(d, ShipPlan.Masts[m]).Count(f => f.look == look);
        ShipDress fresh = new() { age = ShipAge.New }, worn = new() { age = ShipAge.LivedIn };
        Assert.AreEqual(0, Count(worn, 0, CityLooks.SunMark), "the main sail carries no mark");
        foreach (int m in new[] { 1, 2 }) Assert.Greater(Count(fresh, m, CityLooks.SunMark), 20);
        for (int m = 0; m < 3; m++)
        {
            Assert.AreEqual(0, Count(fresh, m, CityLooks.Russet), "a new sail patched");
            foreach (var f in ShipSailPaint.Faces(worn, ShipPlan.Masts[m]))
                foreach (var p in new[] { f.a, f.b, f.c }) Assert.IsTrue(p.x > -0.01f && p.x < 1.01f && p.y > -0.01f && p.y < 1.01f, $"{f.look} off the cloth at {p}");
        }
        var picture = ShipSailPaint.Picture(fresh, ShipPlan.Masts[1], 64, 64);
        Assert.Greater(picture.Count(c => c.a > 230), 100);
        Assert.Greater(picture.Count(c => c.a == 0), 1000, "bare cloth keeps its own look");
    }

    static readonly Lazy<Dictionary<(int, int, int), List<Vector3>>> patchSpots = new(() =>
    {
        var set = BoatPatches.Ship();
        var spots = new Dictionary<(int, int, int), List<Vector3>>();
        for (int i = 0; i < set.Count; i++)
        {
            if (BoatPatches.RoleOf(set.SkinOf(i)).part == BoatPatches.Part.Sail) continue;
            var key = Cell(set.PlaceOf(i));
            if (!spots.TryGetValue(key, out var l)) spots[key] = l = new List<Vector3>();
            l.Add(set.PlaceOf(i));
        }
        return spots;
    });

    static (int, int, int) Cell(Vector3 p) => (Mathf.FloorToInt(p.x / 0.4f), Mathf.FloorToInt(p.y / 0.4f), Mathf.FloorToInt(p.z / 0.4f));

    static bool OnAPatch(Vector3 p, float within)
    {
        var (x, y, z) = Cell(p);
        for (int a = -1; a <= 1; a++)
            for (int b = -1; b <= 1; b++)
                for (int c = -1; c <= 1; c++)
                    if (patchSpots.Value.TryGetValue((x + a, y + b, z + c), out var l))
                        foreach (var q in l) if ((q - p).sqrMagnitude < within * within) return true;
        return false;
    }

    static readonly string[] Boards = { CityLooks.DeckWood, CityLooks.DeckWoodTrod, CityLooks.ShipTrodden, CityLooks.ShipBoard, CityLooks.OldPlank };

    [Test]
    public void FireWetAndHolesLieOnHerNewPlanks()
    {
        var l = laid[ShipAge.LivedIn].Value;
        var hull = l.parts.Find(p => p.name == ShipMade.HullPiece && !p.far);
        void Met(string what, IEnumerable<Vector3> points)
        {
            int all = 0, on = 0;
            foreach (var p in points)
            {
                all++;
                if (OnAPatch(p, 0.34f)) on++;
            }
            TestContext.Out?.WriteLine($"{what}: {100f * on / all:0.0}% of {all}");
            Assert.Greater(all, 500, what);
            Assert.Greater(on / (float)all, 0.985f, $"{what}: scorching would miss her planks");
        }
        var boards = hull.skins.Where(k => Boards.Contains(k.look)).SelectMany(k => Points(k, 0.25f)).ToList();
        foreach (var (what, y, aft, fore) in new[] { ("the main deck", ShipPlan.MainDeck, -8.4f, 8.3f), ("the wheel deck", ShipPlan.WheelDeck, -13.7f, -8.6f), ("the fore deck", ShipPlan.ForeDeck, 8.5f, 13f) })
            Met(what, boards.Where(p => Mathf.Abs(p.y - y) < 0.05f && p.z > aft && p.z < fore));
        Met("the lower deck", l.parts.Find(p => p.room == ShipRooms.Lower && !p.shut).skins.Where(k => Boards.Contains(k.look)).SelectMany(k => Points(k, 0.25f)).Where(p => Mathf.Abs(p.y - ShipPlan.LowerDeck) < 0.05f));
        foreach (var m in ShipPlan.Masts) Met(m.name, l.parts.Find(p => p.name == $"mast {m.index}" && !p.far).skins.Where(k => k.look == CityLooks.RaftPole).SelectMany(k => Points(k, 0.3f)));
        var side = new List<Vector3>();
        for (float z = -13.2f; z < 13f; z += 0.23f)
            for (float y = HullPlan.BottomAt(ShipPlan.Lines, z) + 0.15f; y < ShipParts.SideTop(z) - 0.1f; y += 0.19f)
                side.Add(ShipMadeHull.SideAt(z, y, 1f, ShipMadeHull.Lap));
        Met("her side", side);
    }

    [Test]
    public void WhatTheGamePutsOnHerStandsInNothingOfHers([ValueSource(nameof(Ages))] ShipAge a)
    {
        var l = laid[a].Value;
        var things = l.parts.Where(p => !p.far && !p.shut && !p.turns && !p.flies).SelectMany(p => p.skins.SelectMany(k => Points(k, 0.05f).Select(at => (p.name, k.look, at)))).ToList();
        void Free(string what, Vector3 lo, Vector3 hi)
        {
            foreach (var (name, look, at) in things)
                if (at.x > lo.x && at.x < hi.x && at.y > lo.y && at.y < hi.y && at.z > lo.z && at.z < hi.z) Assert.Fail($"{a}: {what} stands in {name}'s {look} at {at}");
        }
        float main = ShipPlan.MainDeck, fore = ShipPlan.ForeDeck, half = HullPlan.HalfWidth(BoatDesign.Ship, 0f), hatch = (ShipPlan.HatchAft + ShipPlan.HatchFore) * 0.5f, long_ = (ShipPlan.HatchFore - ShipPlan.HatchAft + 0.1f) * 0.5f, wide = ShipPlan.HatchHalf * 2f + 0.1f, open = ShipPlan.HatchHalf + 0.15f + wide * 0.5f;
        Free("the open hatch's cover", new Vector3(open - wide * 0.5f, main + 0.03f, hatch - long_), new Vector3(open + wide * 0.5f, main + 0.09f, hatch + long_));
        Free("the bucket", new Vector3(-half * 0.3f - 0.12f, main + 0.03f, -0.72f), new Vector3(-half * 0.3f + 0.12f, main + 0.22f, -0.48f));
        Free("the horn", new Vector3(-half * 0.35f - 0.08f, main + 0.03f, 0.33f), new Vector3(-half * 0.35f + 0.08f, main + 0.2f, 0.78f));
        Free("the spare spar", new Vector3(half * 0.35f - 0.05f, main + 0.03f, -1.7f), new Vector3(half * 0.35f + 0.05f, main + 0.12f, 1.3f));
        Free("the harpoon gun's post", new Vector3(-0.09f, fore + 0.03f, 11.31f), new Vector3(0.09f, fore + 1.1f, 11.49f));
        Free("the harpoon gun as it swings", new Vector3(-0.95f, fore + 0.95f, 10.45f), new Vector3(0.95f, fore + 1.35f, 12.35f));
        Vector3 c = ShipGround.ConeLies, p = ShipGround.PainterCoiled, s = ShipGround.StoneHangs;
        Free("the sea anchor's cone", c - new Vector3(0.22f, 0.2f, 0.02f), c + new Vector3(0.22f, 0.22f, 0.36f));
        Free("the painter's coil", p - new Vector3(0.13f, 0.01f, 0.13f), p + new Vector3(0.13f, 0.06f, 0.13f));
        Free("the anchor's stone", s - new Vector3(0.21f, 0.15f, 0.17f), s + new Vector3(0.21f, 0.15f, 0.17f));
        float racked = Enumerable.Range(0, ShipOars.Count).Min(i => Mathf.Abs(ShipMade.OarRacked(i).x)) - ShipOars.Loom;
        int met = 0;
        foreach (var (_, _, at) in things)
        {
            if (at.y > main - 0.1f || Mathf.Abs(at.x) < racked) continue;
            for (int i = 0; i < ShipOars.Count; i++)
            {
                var q = Quaternion.Inverse(ShipOars.ShippedPose(i)) * (at - ShipMade.OarRacked(i));
                if (q.z > -ShipPlan.OarInboard && q.z < ShipOars.Tip && new Vector2(q.x, q.y).magnitude < ShipOars.Loom * 0.4f) met++;
            }
        }
        Assert.AreEqual(0, met, $"{a}: her shipped oars lie in something of hers");
    }

    [Test]
    public void HerHandsStandClearOfTheRacksAndBuckets([ValueSource(nameof(Ages))] ShipAge a)
    {
        float deck = ShipPlan.MainDeck, half = HullPlan.HalfWidth(BoatDesign.Ship, 0f);
        var stands = laid[a].Value.parts.Where(p => !p.far && p.room < 0 && !p.turns && !p.flies).SelectMany(p => p.skins.SelectMany(k => Points(k, 0.06f))).Where(p => p.y > deck + 0.2f && p.y < deck + 1.6f && Mathf.Abs(p.x) < 2f).ToList();
        var crew = new ShipLineHands(3);
        foreach (var m in ShipPlan.Masts)
        {
            var sheet = m.index == 0 ? new Vector3(half * 0.5f, 0.05f, ShipPlan.Stern + 1.4f) : new Vector3((m.index % 2 == 1 ? 1f : -1f) * half * 0.5f, 0.05f, m.z - 1.6f);
            crew.Place(m.index, new Vector3(0.12f, deck + 0.7f, m.z), sheet, deck, true);
            var h = crew.hands[m.index];
            foreach (var (what, at) in new[] { ("resting", h.rest), ("at the halyard", h.halyard), ("on the way", (h.rest + h.halyard) * 0.5f), ("at the sheet", h.sheet) })
                foreach (var p in stands) Assert.IsFalse(new Vector2(p.x - at.x, p.z - at.z).magnitude < 0.16f, $"{a}: the {m.name}'s hand, {what} at {at}, stands in something at {p}");
        }
    }

    [Test]
    public void HerAnchorIsWorkedOnTheForeDeckAndHerCabinIsClearOfIt()
    {
        float deck = ShipPlan.ForeDeck;
        foreach (var at in new[] { ShipGround.Windlass, ShipGround.ConeLies, ShipGround.PainterCoiled })
        {
            Assert.IsTrue(at.y >= deck && at.y < deck + 1.2f, $"{at} is out of a hand's reach");
            Assert.IsTrue(ShipParts.Floors.Single(f => f.name == "fore deck").Holds(at.x, at.z), $"{at} is off the fore deck");
        }
        Assert.Greater(-ShipGround.StoneHangs.x, HullPlan.HalfWidthAt(ShipPlan.Lines, ShipGround.StoneHangs.z, 0f) + 0.21f, "the stone hangs in her bow");
        var pulls = new Vector3(0f, ShipPlan.MainDeck + 0.3f, BoatDesign.Ship.AnchorPostForward);
        Assert.Less((ShipGround.StoneDrawn(pulls, pulls, 0f) - ShipGround.StoneHangs).magnitude, 1e-4f, "it jumps as it is let go");
        var low = pulls + Vector3.down * ShipGround.ThereBy;
        Assert.Less((ShipGround.StoneDrawn(pulls, low, ShipGround.ThereBy) - low).magnitude, 1e-4f, "it is not where it holds");
        for (float o = 0f; o < 12f; o += 0.25f)
        {
            var at = ShipGround.StoneDrawn(pulls, pulls + Vector3.down * o, o);
            float side = at.y > HullPlan.BottomAt(ShipPlan.Lines, at.z) ? HullPlan.HalfWidthAt(ShipPlan.Lines, at.z, Mathf.Min(at.y, 0f)) : 0f;
            Assert.Greater(Mathf.Abs(at.x), side, $"with {o:0.0} m out the stone is drawn inside her");
        }
    }

    [Test]
    public void TheNearestLampsLightAndNoneJumps()
    {
        var lamps = laid[ShipAge.LastNight].Value.lamps;
        var near = new ShipLampLights();
        near.Find(lamps, ShipPlan.HelmEye, _ => true);
        var kept = Enumerable.Range(0, ShipLampLights.Most).Select(near.Lamp).ToList();
        CollectionAssert.AreEqual(Enumerable.Range(0, lamps.Count).OrderBy(i => (lamps[i].at - ShipPlan.HelmEye).magnitude).Take(ShipLampLights.Most), kept);
        var eye = ShipPlan.HelmEye;
        Dictionary<int, float> before = null;
        for (float z = -11f; z < 8f; z += 0.02f)
        {
            near.Find(lamps, new Vector3(1.2f, eye.y, z), l => l.room < 0);
            var now = Enumerable.Range(0, ShipLampLights.Most).Where(i => near.Share(i) > 0f).ToDictionary(near.Lamp, near.Share);
            if (before != null)
                foreach (int k in before.Keys.Union(now.Keys)) Assert.Less(Mathf.Abs(before.GetValueOrDefault(k) - now.GetValueOrDefault(k)), 0.1f, $"lamp {k} jumps at {z:0.00}");
            before = now;
        }
        near.Find(lamps, new Vector3(0f, 5f, 200f), _ => true);
        Assert.AreEqual(0f, near.Share(0), "a light on a ship far off");
    }

    [Test]
    public void AStayGoesWithTheMastsThatHoldIt()
    {
        var stays = laid[ShipAge.New].Value.parts.Where(p => !p.far && p.heldBy is { Length: > 0 }).ToList();
        Assert.AreEqual(6, stays.Count);
        for (int m = 0; m < 3; m++) Assert.GreaterOrEqual(stays.Count(s => s.heldBy.Contains(m)), 2);
        Assert.AreEqual(3, laid[ShipAge.New].Value.parts.Count(p => p.flies && !p.far));
    }
}
