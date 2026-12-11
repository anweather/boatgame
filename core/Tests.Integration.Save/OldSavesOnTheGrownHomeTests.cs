// An old save on the grown home island (C160): a save made today with a loose thing on the old west beach, a raft on the old south shore and the player on the old hill loads with the grown home on, each on the ground or afloat; every place on the kept ground stays where it was; with the shape it was made on, nothing moves.
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class OldSavesOnTheGrownHomeTests
{
    const int Seed = 1;
    const float Step = 4f, OnBeach = 0.2f, Afloat = 0.2f;
    static readonly ISaveFormat Json = new SaveJson();
    static IslandWorld grown;
    static IslandPlan today;

    static IslandWorld Grown => grown ??= new IslandWorld(new IslandOptions(homeGrown: true));

    static IslandPlan Today => today ??= IslandPlan.MakeHome(Seed);

    static float Ground(IslandPlan plan, Vector2 xz) => HomeLift.GroundOf(plan, xz);

    static Vector2 Along(Vector2 way, System.Func<float, bool> found)
    {
        var p = Today;
        for (float d = 0f; d < p.half; d += 1f)
        {
            var at = p.centre + way * d;
            if (found(p.Height(at)) && !Lift().OnKeptGround(at)) return at;
        }
        Assert.Fail("not found going " + way);
        return default;
    }

    static Vector2 WestBeach()
    {
        bool landSeen = false;
        return Along(Vector2.left, h => (landSeen |= h > 3f) && h > 0.3f && h < 1.5f);
    }

    static Vector2 SouthShore()
    {
        bool landSeen = false;
        return Along(Vector2.down, h => (landSeen |= h > 1f) && h < -0.3f);
    }

    static Vector2 OldHill()
    {
        var p = Today;
        Vector2 best = p.centre;
        float top = float.NegativeInfinity;
        for (float x = -p.radius; x <= p.radius; x += Step)
            for (float z = -p.radius; z <= p.radius; z += Step)
            {
                var at = p.centre + new Vector2(x, z);
                float h = p.Height(at);
                if (h > top && !Lift().OnKeptGround(at)) { top = h; best = at; }
            }
        return best;
    }

    static HomeLift Lift() => HomeLift.For(Seed, false, Grown);

    static Vector3 On(Vector2 xz, float above) => new(xz.x, Ground(Today, xz) + above, xz.y);

    static SaveGame MadeToday(Vector3 loose, Vector3 raft, Vector3 player)
    {
        var save = new SaveGame
        {
            when = "2026-12-11T09:00:00",
            raftThere = true,
            raftAt = raft,
            raftTurn = Quaternion.identity,
            standing = player,
            loose = { new LooseSaved { kind = 2, state = 0, moved = false, at = loose, turn = Quaternion.identity } },
            game = "0.0.12",
        };
        var store = new MemorySaveStore();
        SaveGame.Write(store, "save.json", save, Json);
        var read = SaveGame.Read(store, "save.json", Json, out string said);
        Assert.IsNull(said);
        return read;
    }

    static void OnTheGroundOrAfloat(string what, Vector3 at)
    {
        float ground = Ground(Grown.Home(Seed), new Vector2(at.x, at.z));
        TestContext.Out?.WriteLine($"{what}: at {at.x:0.0} {at.y:0.00} {at.z:0.0}, today's ground {Ground(Today, new Vector2(at.x, at.z)):0.00}, the grown {ground:0.00}");
        Assert.GreaterOrEqual(at.y, ground, what + ": not under the ground");
        Assert.LessOrEqual(at.y, Mathf.Max(ground, 0f) + HomeLift.Clear + 1f, what + ": on the ground or afloat, not left in the air");
    }

    [Test]
    public void ASaveMadeTodayLoadsOnTheGrownHomeOnTheGroundOrAfloat()
    {
        Vector2 beach = WestBeach(), shore = SouthShore(), hill = OldHill();
        var save = MadeToday(On(beach, OnBeach), new Vector3(shore.x, Afloat, shore.y), On(hill, 0f));
        Assert.IsFalse(save.homeGrown, "a save made today was made on today's home");
        var lift = HomeLift.For(Seed, save.homeGrown, Grown);
        Assert.IsNotNull(lift);
        var grownHome = Grown.Home(Seed);
        Assert.Greater(Ground(grownHome, beach), save.loose[0].at.y, "the old west beach is under the grown ground");
        Assert.Greater(Ground(grownHome, shore), save.raftAt.y, "the old south shore's water is under the grown ground");
        int moved = save.Lifted(lift.Onto);
        TestContext.Out?.WriteLine($"lifted {moved}");
        OnTheGroundOrAfloat("the loose thing on the old west beach", save.loose[0].at);
        OnTheGroundOrAfloat("the raft on the old south shore", save.raftAt);
        OnTheGroundOrAfloat("the player on the old hill", save.standing);
        Assert.IsTrue(save.loose[0].moved, "a lifted thing is dropped onto the ground, not held still in the air");
    }

    [Test]
    public void EveryPlaceASaveHoldsIsLiftedAndTheBoatsOwnPlacesAreNot()
    {
        var under = new Vector3(1f, -5f, 2f);
        Vector3 Up(Vector3 at) => at == under ? at + Vector3.up * 10f : at;
        var save = new SaveGame
        {
            raftThere = true, raftAt = under, anchorOut = 3f, anchorStone = under, standing = under,
            castaway = new SaveGame.Beginning { partAt = new[] { under, under } },
            crew = { new SaveGame.CrewPlace { standing = under }, new SaveGame.CrewPlace { aboard = true, feet = under, standing = under } },
            newMastMoved = true, newMastAt = under,
            loose = { new LooseSaved { at = under }, new LooseSaved { state = LooseSaved.Aboard, at = under, boat = "Own raft 1" } },
            ownRafts = { new SaveGame.OwnRaft { at = under, anchorOut = 2f, anchorStone = under } },
            shipLaid = true, shipAt = under, shipConeOut = 4f, shipCone = under, shipAnchorOut = 5f, shipAnchorStone = under,
            canoeLaid = true, canoeAt = under,
        };
        Assert.AreEqual(14, save.Lifted(Up));
        var lifted = under + Vector3.up * 10f;
        foreach (var at in new[] { save.raftAt, save.anchorStone, save.standing, save.castaway.partAt[0], save.castaway.partAt[1], save.crew[0].standing, save.newMastAt, save.loose[0].at, save.ownRafts[0].at, save.ownRafts[0].anchorStone, save.shipAt, save.shipCone, save.shipAnchorStone, save.canoeAt })
            Assert.AreEqual(lifted, at);
        Assert.AreEqual(under, save.crew[1].feet, "a mate aboard stands on the boat's own deck");
        Assert.AreEqual(under, save.crew[1].standing);
        Assert.AreEqual(under, save.loose[1].at, "a thing aboard lies on the boat's own deck");
        var none = new SaveGame { standing = under };
        Assert.AreEqual(1, none.Lifted(Up), "a raft not there, no anchor out, no mast moved, no ship or canoe laid: only the player");
    }

    [Test]
    public void NothingOnTheKeptGroundMoves()
    {
        var lift = Lift();
        var grownHome = Grown.Home(Seed);
        int kept = 0, rose = 0;
        for (float x = -grownHome.half; x <= grownHome.half; x += Step * 4f)
            for (float z = -grownHome.half; z <= grownHome.half; z += Step * 4f)
            {
                var xz = grownHome.centre + new Vector2(x, z);
                float before = Ground(Today, xz);
                if (float.IsNegativeInfinity(before)) continue;
                if (lift.OnKeptGround(xz))
                {
                    kept++;
                    foreach (float above in new[] { -2f, -0.3f, 0f, 0.4f, 2f })
                    {
                        var at = new Vector3(xz.x, before + above, xz.y);
                        Assert.AreEqual(at, lift.Onto(at), $"{xz} on the kept ground, {above} m from today's ground");
                    }
                    Assert.AreEqual(before, Ground(grownHome, xz), 1e-4f, $"{xz}: the kept ground is today's");
                }
                else if (Ground(grownHome, xz) > before + HomeLift.Rose) rose++;
            }
        TestContext.Out?.WriteLine($"points on the kept ground {kept}, where the ground rose {rose}");
        Assert.Greater(kept, 50);
        Assert.Greater(rose, 50);
    }

    [Test]
    public void OnTheShapeItWasMadeOnNothingMoves()
    {
        Assert.IsNull(HomeLift.For(Seed, false, new IslandWorld()), "made today, loaded today");
        Assert.IsNull(HomeLift.For(Seed, true, Grown), "made grown, loaded grown");
        var off = new IslandWorld();
        var back = HomeLift.For(Seed, true, off);
        Assert.IsNotNull(back, "made grown, loaded today");
        var ridge = Grown.Home(Seed).Extent.centre;
        var onRidge = new Vector3(ridge.x, Ground(Grown.Home(Seed), ridge), ridge.y);
        Assert.AreEqual(onRidge, back.Onto(onRidge), "a body on the ridge, above today's sea, is not put under it: it falls as it would");
    }

    [Test]
    public void AnOldSaveOfEveryVersionWasMadeOnTodaysHome()
    {
        foreach (int v in new[] { 1, 10, 20, 23, 24 })
        {
            var save = SaveGame.Parse("{\"version\":" + v + ",\"world\":5.0}", Json, out string problem);
            Assert.IsNull(problem, $"v{v}");
            Assert.IsFalse(save.HomeShapeKept, $"v{v}");
            Assert.IsFalse(save.homeGrown, $"v{v}: made on today's home");
        }
        var made = new SaveGame { homeGrown = true };
        var again = SaveGame.Parse(Json.Write(made), Json, out _);
        Assert.IsTrue(again.HomeShapeKept);
        Assert.IsTrue(again.homeGrown);
    }
}
