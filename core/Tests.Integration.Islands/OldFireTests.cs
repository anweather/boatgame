// Somebody's old fire behind the great fall (646): it lies on the ledge behind the water, off the way and under the rock, with all of it on the ground; the game's own rule for fires lights it by a torch and by nothing else, and rain that puts out the same sticks under the sky leaves it burning.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class OldFireTests
{
    static readonly PatchAir Downpour = new(1f, 0f, Vector3.zero), Still = new(0f, 0f, Vector3.zero);

    static GreatFall Great(int seed)
    {
        IslandWorld.Use(new IslandWorld());
        var world = IslandWorld.Current;
        (world.TornFalls, world.GreatFalls) = (true, true);
        var source = MadeIslands.Use();
        var (shape, sites) = source.SettledOf(seed, source.PlacedIn(seed).First(p => p.key == GreatFallSite.KeyOf(source, seed)));
        return IslandRivers.Of(shape, sites, GreatFallSite.GroundOf(shape), null, true).land.great;
    }

    [TearDown]
    public void LetGo() => IslandWorld.Use(new IslandWorld());

    [TestCase(1)]
    [TestCase(2)]
    [TestCase(8)]
    public void ItLiesDryBehindTheWaterAndOffTheWay(int seed)
    {
        var great = Great(seed);
        var old = great.old;
        var local = great.In(new Vector2(old.at.x, old.at.z));
        Assert.That(local.y, Is.LessThan(-3f), "not behind the water");
        Assert.That(Mathf.Abs(local.x), Is.LessThan(great.fall.half));
        Assert.That(great.Sheltered(old.at + Vector3.up), Is.True);
        Assert.That(old.at.y, Is.GreaterThan(great.fall.foot + 1f));
        Assert.That(great.OffTheWay(new Vector2(old.at.x, old.at.z)), Is.GreaterThan(OldFire.Round + GreatFall.WayHalf));
        foreach (var s in old.stones) Assert.That(great.Stands(new Vector2(s.at.x, s.at.z), s.at.y, out float under) ? s.at.y - under : -1f, Is.InRange(-0.02f, 0.12f));
        foreach (var p in old.peats) Assert.That(great.UnderTheBed(new Vector2(p.at.x, p.at.z), out float along, out float beyond) && beyond > great.Foot(along), Is.True, "a peat in the wall");
        Assert.That(great.Stands(new Vector2(old.page.x, old.page.z), old.page.y, out float ground), Is.True);
        Assert.That(old.page.y - ground, Is.InRange(0f, 0.06f));
    }

    static void Goes(OldFireBurns burns, float seconds, PatchAir air, params Vector3[] torches)
    {
        for (float t = 0f; t < seconds; t += 0.25f) burns.Step(0.25f, air, torches, 0.6f);
    }

    [Test]
    public void ATorchLightsItAndRainNeverPutsItOut()
    {
        var old = Great(1).old;
        var burns = new OldFireBurns(old.at, old.laid);
        Goes(burns, 120f, Downpour);
        Assert.That(burns.Burning, Is.False, "it lit itself");
        Goes(burns, 60f, Downpour, old.at + Vector3.up * 3f);
        Assert.That(burns.Burning, Is.False, "lit from too far off");
        float held = 0f;
        for (; held < 60f && !burns.Burning; held += 0.25f) burns.Step(0.25f, Downpour, new[] { old.at + Vector3.up * 0.3f }, 0.6f);
        Assert.That(held, Is.InRange(1f, 40f));
        Goes(burns, 180f, Downpour);
        Assert.That(burns.Burning, Is.True, "the rain put it out");
        Goes(burns, 3600f, Still);
        Assert.That(burns.Burning, Is.False, "it burns for ever");
    }

    sealed class Machine : OldFireKept.IToTheOthers
    {
        public bool Keeper { get; init; }
        public bool Together { get; init; }
        public bool Crew => Together && !Keeper;
        public readonly Queue<byte[]> patches = new();
        public readonly Queue<Vector3> flames = new();
        public int asks;
        public OldFireKept fire;
        public PatchThings.Thing thing;

        public void Patches(byte[] message) => patches.Enqueue(message);
        public void Ask() => asks++;
        public void Flame(Vector3 at) => flames.Enqueue(at);

        public Machine Begun()
        {
            fire = new OldFireKept(this);
            thing = PatchThings.Of(OldFireKept.Name);
            return this;
        }
    }

    static readonly Vector3[] Held = { Vector3.up * 0.3f }, None = System.Array.Empty<Vector3>();

    [TearDown]
    public void Forgets() => PatchThings.Forget(OldFireKept.Name);

    [Test]
    public void AFriendWhoLightsItAloneIsSeenByBothAndTheKeeperIsFarAway()
    {
        var keeper = new Machine { Keeper = true, Together = true }.Begun();
        var friend = new Machine { Together = true }.Begun();
        for (float t = 0f; t < 60f; t += 0.1f)
        {
            friend.fire.Step(0.1f, Downpour, t < 40f ? Held : None);
            for (; friend.asks > 0; friend.asks--) keeper.thing.asked();
            while (friend.flames.TryDequeue(out var at)) keeper.thing.deed(OldFireKept.DeedFlame, at);
            keeper.fire.Step(0.1f, Still, None);
            while (keeper.patches.TryDequeue(out var m)) friend.thing.take(m);
        }
        Assert.That(keeper.fire.Burning, Is.True, "the keeper's");
        Assert.That(friend.fire.Burning, Is.True, "the friend's");
        Assert.That(friend.thing.set.BurningCount, Is.EqualTo(keeper.thing.set.BurningCount).Within(2));
        var late = new Machine { Together = true }.Begun();
        late.fire.Step(0.1f, Still, None);
        Assert.That(late.asks, Is.EqualTo(1));
        keeper.thing.asked();
        late.thing.take(keeper.patches.Dequeue());
        Assert.That(late.fire.Burning, Is.True, "whoever joins later");
    }

    [Test]
    public void ASaveHoldsItBurningAndBurntDownAndANewWorldHasItLaid()
    {
        var fire = new Machine { Keeper = true }.Begun().fire;
        for (float t = 0f; t < 60f; t += 0.25f) fire.Step(0.25f, Still, t < 40f ? Held : None);
        Assert.That(fire.Burning, Is.True);
        var burning = PatchThings.Kept().Single(k => k.thing == OldFireKept.Name);
        for (float t = 0f; t < 3600f; t += 0.25f) fire.Step(0.25f, Still, None);
        Assert.That(fire.Burning, Is.False);
        Assert.That(fire.BurntDown, Is.True);
        var down = PatchThings.Kept().Single(k => k.thing == OldFireKept.Name);
        var again = new Machine { Keeper = true }.Begun().fire;
        Assert.That(PatchThings.Load(_ => burning), Is.Empty);
        Assert.That(again.Burning, Is.True);
        Assert.That(PatchThings.Load(_ => down), Is.Empty);
        Assert.That(again.BurntDown, Is.True);
        PatchThings.Load(_ => null);
        Assert.That(again.Burning || again.BurntDown, Is.False);
    }

    [Test]
    public void TheSameSticksUnderTheSkyArePutOut()
    {
        var old = Great(1).old;
        var set = new Patches();
        var stick = old.laid[0];
        set.AddSkin("a stick", PatchMaterial.MastTimber, 5, 1, 0.1f, (int c, int r, out Vector3 at) =>
        {
            at = Vector3.Lerp(stick.from, stick.to, (c + 0.5f) / 5f);
            return true;
        });
        set.Finish();
        var fire = new PatchFire(new PatchWeather(set));
        for (int i = 0; i < set.Count; i++) set.Light(i);
        Assert.That(set.BurningCount, Is.GreaterThan(0));
        for (int k = 0; k < 480; k++) fire.Step(Downpour);
        Assert.That(set.BurningCount, Is.EqualTo(0));
    }

    [Test]
    public void HeatherStandsNearTheEdgeAndNoneWhereTheSprayStrips()
    {
        IslandWorld.Use(new IslandWorld());
        var world = IslandWorld.Current;
        (world.TornFalls, world.GreatFalls) = (true, true);
        var source = MadeIslands.Use();
        var (shape, sites) = source.SettledOf(1, source.PlacedIn(1).First(p => p.key == GreatFallSite.KeyOf(source, 1)));
        var land = IslandRivers.Of(shape, sites, GreatFallSite.GroundOf(shape), null, true).land;
        var grown = GreatFallGrowth.Grow(land);
        Assert.That(grown.Count(p => p.kind == IslandPlant.Heather), Is.GreaterThan(200));
        var near = grown.Select(p => land.great.In(p.Local)).ToList();
        Assert.That(near.Any(p => p.y < 6f && Mathf.Abs(p.x) < land.great.fall.half + GreatFallGrowth.Stripped), Is.False);
        Assert.That(near.Count(p => land.great.rim.Near(p, out _, out float beyond) && beyond > -3f), Is.GreaterThan(60), "bare at the edge");
        Assert.That(grown.All(p => land.great.OffTheWay(p.Local) > GreatFall.WayHalf), Is.True);
    }
}
