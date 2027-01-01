using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// A raft on fire (#1592): why she never burned (no raft was given patches in play) and what she does now. What catches, by what and how fast; what does not (wet logs, a wet sail, a bare raft left alone); every way a crew puts it out, alone and by two; what is left of her; two copies the same; and two hundred careless evenings, none of which sinks her.
public class RaftFireTests
{
    const float Sea = -0.31f;

    static RaftAir Air(float wind = 4f, float rain = 0f) => new(rain, 0.3f, new Vector3(0f, 0f, wind), _ => Sea);

    static readonly Vector3 AtTheSail = new(0.3f, 0.75f, 1.2f);

    static (RaftFire raft, float smoked, float caught) Lit(float hoisted = 1f, float boom = 60f, float wind = 4f, float most = 120f)
    {
        var raft = new RaftFire();
        raft.Trim(hoisted, boom);
        raft.Place(Vector3.zero, Quaternion.identity);
        float smoked = float.NaN;
        for (float t = 0f; t < most; t += raft.set.StepSeconds)
        {
            FireAcross.HoldTorch(raft, AtTheSail, Vector3.forward * wind);
            raft.Step(Air(wind));
            if (float.IsNaN(smoked) && raft.set.CountOf(raft.set.Smokes) > 0) smoked = t;
            if (raft.set.BurningCount > 0) return (raft, smoked, t);
        }
        return (raft, smoked, float.NaN);
    }

    static void Run(RaftFire raft, float seconds, RaftAir air, System.Action<float> each = null)
    {
        for (float t = 0f; t < seconds; t += raft.set.StepSeconds)
        {
            each?.Invoke(t);
            raft.Step(air);
        }
    }

    [Test]
    public void ATorchHeldToTheDrySailSmokesThenCatchesThenRunsUpItInAboutTwentySeconds()
    {
        var (raft, smoked, caught) = Lit();
        float top = float.NaN, gone = float.NaN;
        int head = raft.sail.rows - 1;
        Run(raft, 200f, Air(), t =>
        {
            if (float.IsNaN(top) && Enumerable.Range(0, raft.sail.cols).Any(c => raft.set.Caught(raft.sail.At(c, head)))) top = t;
            if (float.IsNaN(gone) && raft.set.BurningCount == 0 && t > 5f) gone = t;
        });
        TestContext.Out?.WriteLine($"smoke at {smoked:0.0} s, flame at {caught:0.0} s, at the yard {top:0.0} s later, out by itself {gone:0.0} s after it caught; sail gone {raft.SailBurnt:P0}, halyard {raft.HalyardBurnt}, sheets {raft.SheetBurnt}, black on the logs {raft.Black}, mast black {raft.set.CountOf(raft.set.Scorched, raft.mast)} of {raft.mast.Count}");
        Assert.That(caught - smoked, Is.GreaterThan(4f), "smoke warns first");
        Assert.That(top, Is.InRange(12f, 28f));
        Assert.AreEqual(1f, raft.SailBurnt, 0.05f);
        Assert.AreEqual(0, raft.set.CountOf(raft.set.Caught, raft.deck) + raft.set.CountOf(raft.set.Caught, raft.mast), "the wood is whole");
        Assert.Greater(raft.set.CountOf(raft.set.Scorched, raft.mast), 0, "her mast is black");
        Assert.IsTrue(raft.HalyardBurnt);
        Assert.Greater(raft.Black, 0, "black patches under the sail");
    }

    [Test]
    public void ATorchOnTheWetLogsOnlyBlackensThemAndTheBlackWearsOff()
    {
        var raft = new RaftFire();
        Run(raft, 300f, Air(), _ => FireAcross.HoldTorch(raft, new Vector3(0.9f, 0.1f, -1.5f), Vector3.zero));
        int black = raft.Black;
        Assert.AreEqual(0, raft.set.CountOf(raft.set.Caught));
        Assert.Greater(black, 0);
        for (int k = 0; k < 400; k++) raft.WearOff(10f);
        TestContext.Out?.WriteLine($"{black} black patches after five minutes of a torch on the logs, {raft.Black} an hour later");
        Assert.AreEqual(0, raft.Black);
    }

    [Test]
    public void ASailWetByRainOrSprayDoesNotCatch()
    {
        var rained = new RaftFire();
        for (int k = 0; k < 90; k++) rained.Weather(2f, Air(6f, 1f));
        Run(rained, RaftFire.Calm + 1f, Air(6f, 1f));
        rained.Wake();
        Run(rained, 120f, Air(), _ => FireAcross.HoldTorch(rained, AtTheSail, Vector3.zero));
        Assert.AreEqual(0, rained.set.CountOf(rained.set.Caught), "rain");
        var sprayed = new RaftFire();
        Run(sprayed, 120f, Air(16f), _ => FireAcross.HoldTorch(sprayed, new Vector3(0.3f, 0.35f, 1.2f), Vector3.zero));
        Assert.AreEqual(0, sprayed.set.CountOf(sprayed.set.Caught, sprayed.port) + sprayed.set.CountOf(i => sprayed.set.Caught(i) && sprayed.now[i].y < 0.5f), "spray in a gale");
    }

    [Test]
    public void ASailRainedOnDriesAndCatchesAgain()
    {
        var raft = new RaftFire();
        for (int k = 0; k < 90; k++) raft.Weather(2f, Air(6f, 1f));
        Assert.IsTrue(raft.SailWet);
        int looks = 0;
        for (; raft.SailWet && looks < 5000; looks++) raft.Weather(2f, Air(6f));
        TestContext.Out?.WriteLine($"dry again after {looks * 2f / 60f:0.0} min");
        Assert.IsFalse(raft.SailWet);
    }

    [Test]
    public void ABoltThroughDryAirLightsTheSailAndThroughRainDoesNot()
    {
        var dry = new RaftFire();
        dry.Struck();
        Run(dry, 2f, Air());
        Assert.Greater(dry.set.BurningCount, 0);
        var wet = new RaftFire();
        for (int k = 0; k < 90; k++) wet.Weather(2f, Air(6f, 1f));
        Run(wet, RaftFire.Calm + 1f, Air(6f, 1f));
        wet.Wake();
        wet.Struck();
        Run(wet, 30f, Air(6f, 1f));
        Assert.AreEqual(0, wet.set.CountOf(wet.set.Caught));
    }

    [Test]
    public void TheHalyardLetGoDropsTheBurningSailIntoTheSeaAndSavesWhatIsLeft()
    {
        var (raft, _, _) = Lit();
        Run(raft, 6f, Air());
        float set = 1f;
        Run(raft, 20f, Air(), _ =>
        {
            set = Mathf.Max(0f, set - 0.35f * raft.set.StepSeconds);
            raft.Trim(set, 60f);
            raft.Place(Vector3.zero, Quaternion.identity);
        });
        TestContext.Out?.WriteLine($"let go six seconds after it caught: {raft.SailBurnt:P0} of the sail gone, halyard burnt {raft.HalyardBurnt}");
        Assert.AreEqual(1, raft.Fell);
        Assert.IsFalse(raft.SailBurns);
        Assert.Less(raft.SailBurnt, 0.5f);
        Assert.IsTrue(raft.SailWet);
    }

    static DryCargo Bundle(LooseKind kind, Vector3 at, float length = 1.2f, int id = 1)
    {
        var c = new DryCargo(id, DryCargo.Of(kind), length);
        c.Place(at, Quaternion.Euler(0f, 90f, 0f));
        return c;
    }

    [Test]
    public void ABurningMatThrownOverboardIsOutAndNeverLitTheRaft()
    {
        var raft = new RaftFire();
        var mat = Bundle(LooseKind.RaftMat, new Vector3(0f, 0.15f, -1f));
        mat.set.Light(1);
        for (float t = 0f; t < 12f; t += 0.25f) mat.Step(Air());
        Assert.Greater(mat.set.BurningCount, 0);
        mat.Place(new Vector3(3f, Sea - 0.05f, 0f), Quaternion.identity);
        mat.Step(Air());
        Assert.AreEqual(0, mat.set.BurningCount);
        Assert.IsFalse(mat.Gone);
    }

    [Test]
    public void ABurningBundleUnderTheSailLightsItAndIsGoneItself()
    {
        var raft = new RaftFire();
        var flax = Bundle(LooseKind.Flax, new Vector3(0.2f, 0.15f, 1.1f));
        flax.set.Light(0);
        var flames = new List<Vector3>();
        float caught = float.NaN, gone = float.NaN;
        for (float t = 0f; t < 90f; t += 0.25f)
        {
            FireAcross.Flames(flax.set, i => flax.now[i], flames, out float heat);
            FireAcross.Warm(flames, heat, raft, Vector3.forward * 4f);
            flax.Step(Air());
            raft.Step(Air());
            if (float.IsNaN(caught) && raft.set.BurningCount > 0) caught = t;
            if (float.IsNaN(gone) && flax.Gone) gone = t;
        }
        TestContext.Out?.WriteLine($"flax alight under the sail: the sail caught after {caught:0.0} s, the bundle burnt up after {gone:0.0} s");
        Assert.That(caught, Is.InRange(3f, 30f));
        Assert.IsTrue(flax.Gone);
    }

    static float CaughtFromAlongside(float apart, float wind)
    {
        var lit = Lit().raft;
        var other = new RaftFire();
        other.Place(new Vector3(0f, 0f, apart), Quaternion.identity);
        var flames = new List<Vector3>();
        for (float t = 0f; t < 90f; t += 0.25f)
        {
            FireAcross.Flames(lit.set, i => lit.now[i], flames, out float heat);
            FireAcross.Warm(flames, heat, other, Vector3.forward * wind);
            lit.Step(Air(wind));
            other.Step(Air(wind));
            if (other.set.BurningCount > 0) return t;
        }
        return float.NaN;
    }

    [Test]
    public void ABurningRaftAlongsideLightsHerNeighbourDownwindAndNotOneALengthOff()
    {
        float beside = CaughtFromAlongside(1.2f, 7f), off = CaughtFromAlongside(5f, 7f);
        TestContext.Out?.WriteLine($"sails 1.2 m apart downwind: caught after {beside:0.0} s; 5 m apart: {off}");
        Assert.That(beside, Is.InRange(6f, 60f), "with time to push off");
        Assert.IsNaN(off);
    }

    sealed class Fighting
    {
        public float sail, out_;
        public int throws;
        public bool halyard;
    }

    static Fighting Fought(int crew, float reacts, bool buckets, int seed = 1)
    {
        var (raft, _, _) = Lit(boom: 60f + 3f * (seed % 7));
        var things = new BurningThing[] { raft };
        var done = new Fighting { out_ = float.NaN };
        var next = new float[crew];
        for (int c = 0; c < crew; c++) next[c] = reacts + c * 0.7f;
        Run(raft, 150f, Air(), t =>
        {
            for (int c = 0; c < crew; c++)
            {
                if (t < next[c]) continue;
                next[c] = t + (buckets ? RaftFire.BucketEvery : RaftFire.HandsEvery);
                var feet = new Vector3(c == 0 ? -0.7f : 0.8f, 0.05f, 0.5f);
                if (!FireAcross.Aimed(things, feet, Vector3.forward, buckets ? RaftFire.BucketReach : RaftFire.HandsReach, out var on)) continue;
                FireAcross.Splash(things, on, buckets ? RaftFire.BucketWide : RaftFire.HandsWide);
                done.throws++;
            }
            if (float.IsNaN(done.out_) && raft.set.BurningCount == 0) done.out_ = t;
        });
        done.sail = raft.SailBurnt;
        done.halyard = raft.HalyardBurnt;
        return done;
    }

    [Test]
    public void ABucketOrWetHandsSaveMoreOfTheSailTheMoreHandsThereAre()
    {
        foreach (bool buckets in new[] { true, false })
            foreach (float reacts in new[] { 0f, 3f, 6f, 10f, 15f })
                foreach (int crew in new[] { 1, 2 })
                {
                    var f = Fought(crew, reacts, buckets);
                    TestContext.Out?.WriteLine($"{(buckets ? "bucket" : "hands ")} crew {crew}, first throw {reacts:0} s after the flame: {f.sail:P0} of the sail gone, out at {f.out_:0.0} s, {f.throws} throws, halyard burnt {f.halyard}");
                }
        Assert.Less(Fought(1, 0f, true).sail, 0.3f, "alone and quick with the bailer");
        Assert.Less(Fought(2, 3f, true).sail, 0.4f, "two are quick");
        Assert.LessOrEqual(Fought(2, 3f, true).sail, Fought(1, 3f, true).sail);
        Assert.Less(Fought(2, 0f, false).sail, 0.5f, "wet hands do for a small one");
    }

    [Test]
    public void AHalyardBurntThroughBringsTheSailDownAndANewOneMakesHerWhole()
    {
        var (raft, _, _) = Lit();
        for (int i = raft.sail.first; i < raft.sail.End; i++) raft.set.Wet(i, Wetness.Soaked);
        for (int i = raft.halyard.first; i < raft.halyard.End; i++) raft.set.Light(i);
        Run(raft, 60f, Air());
        Assert.IsTrue(raft.HalyardBurnt);
        raft.Mend(false);
        Assert.IsFalse(raft.HalyardBurnt);
        raft.Mend(true);
        Assert.AreEqual(0f, raft.SailBurnt);
        Assert.IsFalse(raft.Harmed);
        Assert.AreEqual(0, raft.set.CountOf(raft.set.Scorched, raft.mast));
    }

    [Test]
    public void AFriendsCopySeesTheSameFireStepForStepAndAfterALateJoin()
    {
        var host = Lit().raft;
        var guest = new RaftFire();
        var late = new RaftFire();
        var share = new HostPatchShare(host.set, true);
        var takes = new HostPatchShare(guest.set, false);
        var takesLate = new HostPatchShare(late.set, false);
        takes.Take(share.ForJoiner());
        int same = 0;
        long bytes = 0;
        for (int step = 0; step < 4 * 40; step++)
        {
            host.Step(Air());
            if (step == 60)
            {
                var whole = share.ForJoiner();
                takes.Take(whole);
                takesLate.Take(whole);
            }
            var due = share.Due();
            if (due == null) continue;
            bytes += due.Length;
            takes.Take(due);
            if (step > 60) takesLate.Take(due);
            Assert.AreEqual(host.set.Hash(), guest.set.Hash(), $"step {step}");
            Assert.AreEqual(host.SailBurnt, guest.SailBurnt);
            Assert.AreEqual(host.Black, guest.Black);
            same++;
        }
        TestContext.Out?.WriteLine($"{same} sends the same on both, {bytes} bytes in 40 s of fire");
        Assert.AreEqual(host.set.Hash(), late.set.Hash());
        Assert.Greater(same, 100);
    }

    [Test]
    public void ARaftSavedHalfBurntIsReadBackHalfBurnt()
    {
        var raft = Lit().raft;
        Run(raft, 45f, Air());
        raft.DouseAll();
        var read = new RaftFire();
        Assert.IsNull(PatchPack.Load(read.set, PatchPack.SaveText(raft.set)));
        Assert.Greater(raft.SailBurnt, 0f);
        Assert.AreEqual(raft.SailBurnt, read.SailBurnt);
        Assert.AreEqual(raft.HalyardBurnt, read.HalyardBurnt);
    }

    [Test]
    public void ARaftNobodyBringsFireToFallsAsleepAndStaysWhole()
    {
        var raft = new RaftFire();
        Run(raft, 10f, Air());
        Assert.IsTrue(raft.Asleep);
        Assert.AreEqual(0, raft.set.CountOf(raft.set.Scorched));
        Assert.IsFalse(raft.Harmed);
    }

    enum Does { Bucket, Hands, Halyard, Watches }

    sealed class Evening
    {
        public bool caught, sank, raftWood;
        public float sail, lasted;
        public int bundles;
        public Does does;
        public int crew;
    }

    static Evening Careless(int n)
    {
        float U(int k) => Seeded.Unit(257, n, k);
        var e = new Evening { crew = U(0) < 0.5f ? 1 : 2, does = (Does)(int)(U(1) * 3.999f) };
        float wind = Mathf.Lerp(1f, 13f, U(2)), rain = U(3) < 0.2f ? U(4) : 0f, reacts = Mathf.Lerp(1f, 25f, U(5)), way = U(6) * 2f * Mathf.PI;
        var blows = new Vector3(Mathf.Sin(way), 0f, Mathf.Cos(way)) * wind;
        var air = new RaftAir(rain, U(7), blows, p => Sea + 0.02f * wind * Mathf.Sin(p.z + p.x));
        var raft = new RaftFire();
        if (U(8) < 0.3f) raft.Laid(true);
        float boom = Mathf.Lerp(-88f, 88f, U(9)), set = U(10) < 0.2f ? 0.1f : 1f;
        raft.Trim(set, boom);
        raft.Place(Vector3.zero, Quaternion.identity);
        for (int k = 0; k < 150; k++) raft.Weather(2f, air);
        var things = new List<BurningThing> { raft };
        int loose = (int)(U(11) * 3.99f);
        var kinds = new[] { LooseKind.Flax, LooseKind.RaftMat, LooseKind.OldSail, LooseKind.RackPoles };
        for (int k = 0; k < loose; k++) things.Add(Bundle(kinds[(int)(U(20 + k) * 3.99f)], new Vector3(U(30 + k) * 2f - 1f, 0.15f, U(40 + k) * 3f - 1.5f), 1.2f, k));
        var torch = new Vector3(U(12) * 2f - 1f, 0.75f, Mathf.Lerp(-0.5f, 1.7f, U(13)));
        var flames = new List<Vector3>();
        float alight = float.NaN;
        var next = new float[2];
        for (float t = 0f; t < 500f; t += raft.set.StepSeconds)
        {
            bool noticed = !float.IsNaN(alight) && t > alight + reacts;
            if (!noticed) foreach (var thing in things) FireAcross.HoldTorch(thing, torch, blows);
            foreach (var from in things)
            {
                FireAcross.Flames(from.set, i => from.now[i], flames, out float heat);
                foreach (var to in things) if (to != from) FireAcross.Warm(flames, heat, to, blows, FireAcross.Within);
            }
            raft.Step(air);
            foreach (var thing in things) if (thing is DryCargo c) c.Step(air);
            int burning = things.Sum(x => x.set.BurningCount);
            if (burning > 0 && float.IsNaN(alight)) alight = t;
            if (burning > 0) e.lasted = t - alight;
            if (raft.HalyardBurnt || noticed && e.does == Does.Halyard)
            {
                set = Mathf.Max(0f, set - 0.35f * raft.set.StepSeconds);
                raft.Trim(set, boom);
                raft.Place(Vector3.zero, Quaternion.identity);
            }
            if (!noticed || e.does is Does.Halyard or Does.Watches) continue;
            bool bucket = e.does == Does.Bucket;
            for (int c = 0; c < e.crew; c++)
            {
                if (t < next[c]) continue;
                next[c] = t + (bucket ? RaftFire.BucketEvery : RaftFire.HandsEvery);
                var feet = new Vector3(c == 0 ? -0.7f : 0.7f, 0.05f, 0.3f);
                foreach (var look in new[] { Vector3.forward, Vector3.back })
                    if (FireAcross.Aimed(things, feet, look, bucket ? RaftFire.BucketReach : RaftFire.HandsReach, out var on))
                    {
                        FireAcross.Splash(things, on, bucket ? RaftFire.BucketWide : RaftFire.HandsWide);
                        break;
                    }
            }
        }
        e.caught = !float.IsNaN(alight);
        e.sail = raft.SailBurnt;
        e.bundles = things.Count(x => x is DryCargo { Gone: true });
        e.raftWood = raft.set.CountOf(i => raft.IsWood(i) && raft.set.Open(i)) > 0;
        var boat = new BoatFireTests.Afloat(BoatDesign.Raft, new RaftFire().set);
        boat.step.Sail.Burn(e.sail);
        e.sank = boat.Bilge.Swamped || boat.Bilge.holed > 0f || boat.Level >= 0f;
        return e;
    }

    [Test]
    public void TwoHundredCarelessEveningsAndNotOneRaftIsSunkByFire()
    {
        var all = new Evening[200];
        System.Threading.Tasks.Parallel.For(0, all.Length, n => all[n] = Careless(n));
        foreach (var g in all.Where(x => x.caught).GroupBy(x => (x.does, x.crew)).OrderBy(g => g.Key))
            TestContext.Out?.WriteLine($"{g.Key.does,-8} crew {g.Key.crew}: {g.Count(),3} fires, sail gone {g.Average(x => x.sail):P0} on average, whole {g.Count(x => x.sail == 0f)}, all gone {g.Count(x => x.sail > 0.95f)}, burning {g.Average(x => x.lasted):0} s");
        TestContext.Out?.WriteLine($"{all.Count(x => x.caught)} of 200 evenings caught, {all.Sum(x => x.bundles)} bundles burnt up, {all.Count(x => x.sank)} sunk");
        Assert.AreEqual(0, all.Count(x => x.sank), "sunk by fire");
        Assert.AreEqual(0, all.Count(x => x.raftWood), "a log or the mast burnt");
        Assert.Greater(all.Count(x => x.caught), 60, "careless enough to ask");
        Assert.Less(all.Count(x => x.caught), 190);
        foreach (var x in all) Assert.Less(x.lasted, 400f, "every fire ends");
    }

    [Test]
    public void WhatTheFireBlackenedIsDrawnOnTheLogsAndTheMastAndNothingOnACleanRaft()
    {
        var clean = new RaftFire();
        List<Vector3> verts = new(), normals = new();
        List<Vector2> uvs = new();
        List<int> tris = new();
        RaftFireMarks.Build(clean, verts, normals, uvs, tris);
        Assert.AreEqual(0, verts.Count);
        var raft = Lit().raft;
        Run(raft, 100f, Air());
        RaftFireMarks.Build(raft, verts, normals, uvs, tris);
        Assert.Greater(tris.Count, 0);
        Assert.AreEqual(verts.Count, normals.Count);
        Assert.AreEqual(verts.Count, uvs.Count);
        Assert.AreNotEqual(RaftFireMarks.Signature(clean), RaftFireMarks.Signature(raft));
        var d = BoatDesign.Raft;
        foreach (var v in verts)
        {
            Assert.LessOrEqual(Mathf.Abs(v.x), d.beam * 0.5f);
            Assert.LessOrEqual(Mathf.Abs(v.z), d.length * 0.5f);
        }
        for (int t = 0; t < tris.Count; t += 3)
        {
            var face = Vector3.Cross(verts[tris[t + 1]] - verts[tris[t]], verts[tris[t + 2]] - verts[tris[t]]);
            Assert.GreaterOrEqual(Vector3.Dot(face, normals[tris[t]]), 0f, "drawn from the outside");
        }
    }

    [Test]
    public void ASailBurntHalfAwayPullsHalfAndANewClothPullsWhole()
    {
        var sail = new Sail(BoatDesign.Raft);
        float whole = sail.area;
        sail.Burn(0.5f);
        Assert.AreEqual(whole * 0.5f, sail.area, 1e-3f);
        sail.Burn(1f);
        Assert.AreEqual(0f, sail.area);
        sail.NewCloth(whole, true);
        Assert.AreEqual(whole, sail.area);
        Assert.AreEqual(0f, sail.Burnt);
        sail.Burn(0.25f);
        Assert.AreEqual(whole * 0.75f, sail.area, 1e-3f);
        sail.SplitMast();
        sail.NewCloth(whole, true);
        Assert.AreEqual(0f, sail.area, "no pull without a mast");
        sail.MendMast();
        Assert.AreEqual(whole, sail.area);
    }

    [Test]
    public void WhatIsAskedOfTheFireEachFrameIsTheSameAndMakesNothingNew()
    {
        var (raft, _, _) = Lit();
        Run(raft, 30f, Air());
        var set = raft.set;
        Assert.AreEqual(set.CountOf(set.BurntThrough, raft.sail) / (float)raft.sail.Count, raft.SailBurnt);
        Assert.AreEqual(set.CountOf(set.Burning), set.CountBurning());
        Assert.AreEqual(set.CountOf(set.BurntThrough), set.CountBurnt());
        Assert.AreEqual(set.CountOf(set.Scorched, raft.deck), raft.Black);
        Assert.Greater(set.CountBurnt() + set.CountBurning(), 0);
        var under = new SeaUnder();
        Vector3 at = new(3f, 0f, 5f), fore = new Vector3(1f, 0f, 2f).normalized;
        var along = under.Along(at, fore, 3f, -1f, 0.5f, 2f);
        for (float m = -4f; m <= 4f; m += 0.7f)
        {
            float share = Mathf.Clamp(m / 3f, -1f, 1f);
            Assert.AreEqual(share >= 0f ? Mathf.Lerp(0.5f, 2f, share) : Mathf.Lerp(0.5f, -1f, -share), along(at + fore * m), 1e-5f);
        }
        Assert.AreEqual(-0.31f, under.Level(-0.31f)(at));
        long was = System.GC.GetAllocatedBytesForCurrentThread();
        for (int k = 0; k < 1000; k++) _ = raft.HalyardBurnt | raft.SheetBurnt | raft.SailBurns | raft.Black > 3 | under.Along(at, fore, 3f, 0f, 0f, 0f)(at) > 1f;
        Assert.Less(System.GC.GetAllocatedBytesForCurrentThread() - was, 400);
    }
}
