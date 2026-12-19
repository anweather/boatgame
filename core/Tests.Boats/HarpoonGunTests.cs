// The ship's harpoon gun in the core (B297): its harpoon lands where a thrown thing's fall says, the line stops it at 60 m, a strike holds, a big thing on the line tows the ship and heels her toward it, a cut ends the pull (she carries on under her own way, gaining no more), and it is loaded again in about 10 s.
using NUnit.Framework;
using UnityEngine;

public class HarpoonGunTests
{
    static readonly Vector3 Bow = new Vector3(0f, ShipPlan.ForeDeck + 1f, ShipPlan.BowspritHeel.z);

    static HarpoonGun Flown(Vector3 muzzle, Vector3 aim, HarpoonGun.Strikes strikes = null, float seconds = 6f)
    {
        var gun = new HarpoonGun();
        var still = new PlainBody { mass = 30000f };
        Assert.IsTrue(gun.Fire(muzzle, aim, Vector3.zero));
        for (float t = 0f; t < seconds && gun.Now == HarpoonGun.State.Flying; t += CoreBody.PhysicsStep)
            gun.Step(still, muzzle, 0f, strikes, CoreBody.PhysicsStep);
        return gun;
    }

    [Test]
    public void FiredLevelItFallsAsAThrownThingAndLandsWhereItsFallSays()
    {
        float high = 3f;
        var gun = Flown(new Vector3(0f, high, 0f), Vector3.forward);
        float falls = Mathf.Sqrt(2f * high / Throwing.Gravity);
        TestContext.Out?.WriteLine($"landed at ({gun.Harpoon.at.x:0.00}, {gun.Harpoon.at.z:0.00}), the fall says {HarpoonGun.Speed * falls:0.00} m");
        Assert.AreEqual(HarpoonGun.State.InTheWater, gun.Now);
        Assert.AreEqual(HarpoonGun.Speed * falls, gun.Harpoon.at.z, 0.8f);
        Assert.AreEqual(0f, gun.Harpoon.at.x, 1e-4f);
        Throwing.Lands(new Throwing.Thrown { at = new Vector3(0f, high, 0f), going = Vector3.forward * HarpoonGun.Speed }, 0f, out var thrown);
        Assert.AreEqual(thrown.at.z, gun.Harpoon.at.z, 0.8f);
    }

    [Test]
    public void FiredHighItIsHeldByItsLineAtSixtyMetres()
    {
        var gun = Flown(new Vector3(0f, 3f, 0f), Quaternion.Euler(-30f, 0f, 0f) * Vector3.forward);
        Assert.AreEqual(HarpoonGun.State.InTheWater, gun.Now);
        Assert.LessOrEqual(gun.Harpoon.at.magnitude, HarpoonGun.LineLength + 3.01f);
        Assert.Greater(gun.Harpoon.at.z, HarpoonGun.LineLength * 0.8f);
    }

    [Test]
    public void AStruckThingHoldsTheHarpoon()
    {
        var whale = new PlainBody { mass = 3000f, position = new Vector3(0f, 2f, 20f) };
        HarpoonGun.Strikes strikes = (Vector3 from, Vector3 to, out IBody body, out Vector3 at) =>
        {
            body = null;
            at = to;
            if (to.z < whale.position.z - 1f) return false;
            body = whale;
            at = new Vector3(to.x, to.y, whale.position.z - 1f);
            return true;
        };
        var gun = Flown(new Vector3(0f, 3f, 0f), Vector3.forward, strikes);
        Assert.AreEqual(HarpoonGun.State.Holding, gun.Now);
        Assert.AreSame(whale, gun.Held);
        whale.position += new Vector3(5f, 0f, 0f);
        Assert.AreEqual(whale.position.x, gun.HarpoonAt.x, 1e-3f);
    }

    static CoreBoat Ship()
    {
        var ship = new CoreBoat(BoatDesign.Ship, new OpenSea(new SeaWaves()), Vector3.zero);
        ship.LayOnSea();
        for (int i = 0; i < 1200; i++) ship.Tick();
        return ship;
    }

    static (CoreBoat ship, CoreBody whale, HarpoonGun gun) Towed(float cutAt, float seconds, out float heel, out float sideways, out float pull)
    {
        var ship = Ship();
        var whale = new CoreBody { mass = 3000f, gravity = Vector3.zero, linearDamping = 0f };
        whale.position = ship.body.TransformPoint(Bow) + new Vector3(HarpoonGun.LineLength - 5f, 0f, 0f);
        var gun = new HarpoonGun();
        gun.Hold(whale, whale.position);
        heel = 0f;
        pull = 0f;
        for (float t = 0f; t < seconds; t += CoreBody.PhysicsStep)
        {
            if (t >= cutAt && gun.LineOut) gun.Cut();
            whale.AddForce(new Vector3(30000f, 0f, 0f) - whale.velocity * 3000f);
            gun.Step(ship.body, Bow, 0f, null, CoreBody.PhysicsStep);
            pull = Mathf.Max(pull, gun.Pull);
            whale.Integrate(CoreBody.PhysicsStep);
            ship.Tick();
            heel = Mathf.Max(heel, Mathf.Asin(Mathf.Clamp(ship.body.Up.x, -1f, 1f)) * Mathf.Rad2Deg);
        }
        sideways = ship.body.velocity.x;
        return (ship, whale, gun);
    }

    [Test]
    public void ABigThingOnTheLineTowsTheShipAndHeelsHerTowardIt()
    {
        Towed(float.MaxValue, 30f, out float heel, out float sideways, out float pull);
        Towed(0f, 30f, out float freeHeel, out float freeSideways, out _);
        TestContext.Out?.WriteLine($"towed: {sideways:0.00} m/s toward the line, heeled {heel:0.0} deg toward it, the line's pull at most {pull:0} N; cut at once: {freeSideways:0.00} m/s, {freeHeel:0.0} deg");
        Assert.Greater(pull, 10000f);
        Assert.Greater(sideways, 0.3f);
        Assert.Greater(heel, 1f);
        Assert.Less(Mathf.Abs(freeSideways), 0.05f);
        Assert.Less(freeHeel, 0.5f);
    }

    [Test]
    public void CutFreeThePullStops()
    {
        var (ship, _, gun) = Towed(20f, 20f + CoreBody.PhysicsStep * 2f, out _, out _, out _);
        Assert.AreEqual(HarpoonGun.State.Empty, gun.Now);
        Assert.AreEqual(0f, gun.Pull);
        Assert.IsNull(gun.Held);
        float going = ship.body.velocity.x, most = 0f;
        for (int i = 0; i < 1600; i++)
        {
            gun.Step(ship.body, Bow, 0f, null, CoreBody.PhysicsStep);
            most = Mathf.Max(most, gun.Pull);
            ship.Tick();
        }
        TestContext.Out?.WriteLine($"cut at {going:0.00} m/s toward the line, {ship.body.velocity.x:0.00} m/s 20 s after");
        Assert.AreEqual(0f, most);
        Assert.Less(ship.body.velocity.x, going);
    }

    [Test]
    public void EmptyItIsWoundAndLoadedAgainInTenSeconds()
    {
        var gun = Flown(new Vector3(0f, 3f, 0f), Vector3.forward);
        Assert.IsFalse(gun.Fire(Vector3.zero, Vector3.forward, Vector3.zero));
        gun.Cut();
        Assert.AreEqual(HarpoonGun.State.Empty, gun.Now);
        for (float t = 0f; t < HarpoonGun.ReloadSeconds - 0.5f; t += 0.1f) gun.Wind(0.1f);
        Assert.AreEqual(HarpoonGun.State.Empty, gun.Now);
        gun.Wind(1f);
        Assert.AreEqual(HarpoonGun.State.Loaded, gun.Now);
        Assert.IsTrue(gun.Fire(Vector3.zero, Vector3.forward, Vector3.zero));
    }

    [Test]
    public void AGunKeptHoldingAThingHoldsItAndTowsAsBefore()
    {
        var raft = new PlainBody { mass = 800f, position = new Vector3(0f, 0f, 90f) };
        var ship = new PlainBody { mass = 30000f };
        var gun = new HarpoonGun();
        gun.Keep(HarpoonGun.State.Holding, new Throwing.Thrown { at = raft.position }, 0f, raft, Vector3.zero);
        gun.Step(ship, Bow, 0f, null, CoreBody.PhysicsStep);
        Assert.AreEqual(HarpoonGun.State.Holding, gun.Now);
        Assert.AreSame(raft, gun.Held);
        Assert.Greater(gun.Pull, 0f, "the line past its 60 m pulls");
    }

    [Test]
    public void AGunKeptHoldingWhatIsGoneHasItsLineCut()
    {
        var gun = new HarpoonGun();
        gun.Keep(HarpoonGun.State.Holding, new Throwing.Thrown { at = new Vector3(0f, 0f, 40f) }, 0f, null, Vector3.zero);
        Assert.AreEqual(HarpoonGun.State.Empty, gun.Now);
        Assert.IsFalse(gun.LineOut);
        Assert.IsNull(gun.Held);
    }

    [Test]
    public void AGunKeptHoldingFastGroundStillHoldsThere()
    {
        var at = new Vector3(3f, 1f, 50f);
        var gun = new HarpoonGun();
        gun.Keep(HarpoonGun.State.Holding, new Throwing.Thrown { at = at }, 0f, HarpoonGun.FastAt(at), Vector3.zero);
        Assert.AreEqual(HarpoonGun.State.Holding, gun.Now);
        Assert.IsTrue(gun.HeldFast);
        Assert.AreEqual(at, gun.HarpoonAt);
    }

    [Test]
    public void AnEmptyGunKeptPartWoundWindsOnlyTheRest()
    {
        var gun = new HarpoonGun();
        gun.Keep(HarpoonGun.State.Empty, default, 6f, null, Vector3.zero);
        Assert.AreEqual(6f, gun.Wound, 1e-5f);
        gun.Wind(3.9f);
        Assert.AreEqual(HarpoonGun.State.Empty, gun.Now, "not loaded before its ten seconds");
        gun.Wind(0.2f);
        Assert.AreEqual(HarpoonGun.State.Loaded, gun.Now);
    }

    [Test]
    public void AGunKeptWithItsHarpoonInTheWaterStillHasItsLineOut()
    {
        var gun = new HarpoonGun();
        var at = new Vector3(0f, 0f, 30f);
        gun.Keep(HarpoonGun.State.InTheWater, new Throwing.Thrown { at = at }, 2f, null, Vector3.zero);
        Assert.AreEqual(HarpoonGun.State.InTheWater, gun.Now);
        Assert.IsTrue(gun.LineOut);
        Assert.AreEqual(at, gun.HarpoonAt);
        Assert.AreEqual(2f, gun.Wound, 1e-5f);
    }
}
