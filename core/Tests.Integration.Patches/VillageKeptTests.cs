using System.Linq;
using NUnit.Framework;
using UnityEngine;

// The village's burnt buildings kept (X30): a hut burnt by a torch at its wall is the same hut after a save and a load by its name (PatchThings), the same on a joiner who asks the host for it and takes the host's changes after, and new again when the save has nothing of it; the smokehouse is laid on level ground clear of every hut and house, its door to the clearing, and nowhere when the ground is under the sea.
public class VillageKeptTests
{
    static readonly HutPlan.Hut AHut = HutPlan.Of(1, Vector3.zero, 30f, 0);
    const string Name = "the village's hut 0";

    [SetUp]
    public void Clear() => PatchThings.ForgetAll();

    [TearDown]
    public void After() => PatchThings.ForgetAll();

    static (Patches set, PatchFire fire, int[] near) Burning()
    {
        var set = BuildingPatches.Hut(AHut);
        var fire = new PatchFire(new PatchWeather(set));
        var wall = set.Skins.First(s => s.material.name == PatchMaterial.Wattle.name);
        int beside = Enumerable.Range(wall.first, wall.Count).Where(i => set.PlaceOf(i).y < 0.6f).OrderBy(i => (set.PlaceOf(i) - AHut.Door).sqrMagnitude).First();
        var outward = set.PlaceOf(beside) - AHut.middle;
        outward.y = 0f;
        var near = fire.Within(set.PlaceOf(beside) + outward.normalized * 0.3f, 0.6f).ToArray();
        return (set, fire, near);
    }

    static void Burn(Patches set, PatchFire fire, int[] near, float seconds)
    {
        int steps = Mathf.RoundToInt(seconds / set.StepSeconds);
        for (int s = 0; s < steps; s++)
        {
            foreach (int i in near) fire.HoldFlame(i);
            fire.Step(new PatchAir(0f, 0f, Vector3.zero));
        }
    }

    static void Same(Patches a, Patches b)
    {
        Assert.AreEqual(a.Count, b.Count);
        for (int i = 0; i < a.Count; i++) Assert.AreEqual(a.StateOf(i), b.StateOf(i), $"patch {i}");
    }

    static int BurntThrough(Patches set) => set.CountOf(i => set.BurntShare(i) >= 1f);

    [Test]
    public void ABurntHutIsTheSameAfterASaveAndALoad()
    {
        var (set, fire, near) = Burning();
        Burn(set, fire, near, 30f * 60f);
        Assert.Greater(BurntThrough(set), 0, "the hut burnt");
        PatchThings.Keep(Name, set);
        var saved = PatchThings.Kept();
        Assert.AreEqual(1, saved.Count);

        PatchThings.ForgetAll();
        var again = BuildingPatches.Hut(AHut);
        int loaded = 0;
        PatchThings.Keep(Name, again, loaded: () => loaded++);
        var said = PatchThings.Load(name => saved.FirstOrDefault(s => s.thing == name) is { thing: not null } s ? s : null);
        Assert.IsEmpty(said);
        Assert.AreEqual(1, loaded, "the hut redrawn once loaded");
        Same(set, again);
        Assert.AreEqual(BurntThrough(set), BurntThrough(again));
    }

    [Test]
    public void AThingTheSaveHasNothingOfLoadsAsNew()
    {
        var (set, fire, near) = Burning();
        Burn(set, fire, near, 30f * 60f);
        PatchThings.Keep(Name, set);
        var said = PatchThings.Load(_ => null);
        Assert.IsEmpty(said);
        Assert.AreEqual(0, BurntThrough(set));
        Assert.AreEqual(0, set.CountOf(set.Caught));
    }

    [Test]
    public void AJoinerSeesTheSameBurntHut()
    {
        var (host, fire, near) = Burning();
        Burn(host, fire, near, 15f);
        Assert.AreEqual(0, BurntThrough(host), "nothing burnt through yet when the joiner comes");
        var joiner = BuildingPatches.Hut(AHut);
        var hostShare = new HostPatchShare(host, true);
        var joinerShare = new HostPatchShare(joiner, false);
        PatchThings.Keep(Name, joiner, message => joinerShare.Take(message), null);
        PatchThings.Of(Name).take(hostShare.ForJoiner());
        Same(host, joiner);
        int sent = 0;
        int steps = Mathf.RoundToInt(20f * 60f / host.StepSeconds);
        for (int s = 0; s < steps; s++)
        {
            foreach (int i in near) fire.HoldFlame(i);
            fire.Step(new PatchAir(0f, 0f, Vector3.zero));
            for (var due = hostShare.Due(); due != null; due = hostShare.Due())
            {
                PatchThings.Of(Name).take(due);
                sent++;
            }
        }
        Assert.Greater(sent, 0);
        Assert.Greater(BurntThrough(joiner), 0, "the joiner's hut burnt too");
        Same(host, joiner);
    }

    [Test]
    public void TheSmokehouseStandsClearOfTheHutsOnLevelGround()
    {
        var huts = HutPlan.All(1, Vector3.zero, 30f);
        var found = SmokehousePlan.Find(huts, Vector3.zero, 30f, _ => 2f);
        Assert.IsTrue(found.HasValue);
        var s = found.Value;
        foreach (var h in huts)
            Assert.Greater(new Vector2(s.middle.x - h.middle.x, s.middle.z - h.middle.z).magnitude, h.r + s.r + 1f);
        var toMiddle = -new Vector3(s.middle.x, 0f, s.middle.z).normalized;
        Assert.Greater(Vector3.Dot(toMiddle, s.Door - s.middle) / s.r, 0.95f, "its door to the clearing");
        Assert.Greater(s.wall, HutPlan.DoorHigh, "a door fits under its eaves");
        Assert.AreEqual(2f, s.middle.y, 1e-4f);
    }

    [Test]
    public void TheSmokehouseKeepsClearOfTheOtherHouses()
    {
        var huts = HutPlan.All(1, Vector3.zero, 30f);
        var first = SmokehousePlan.Find(huts, Vector3.zero, 30f, _ => 2f).Value;
        var house = (new Vector2(first.middle.x, first.middle.z), 3f);
        var moved = SmokehousePlan.Find(huts, Vector3.zero, 30f, _ => 2f, new[] { house }).Value;
        Assert.Greater(new Vector2(moved.middle.x - first.middle.x, moved.middle.z - first.middle.z).magnitude, 3f + SmokehousePlan.Radius + 1f);
    }

    [Test]
    public void ByTheDockItKeepsOffTheWalkUpFromIt()
    {
        var huts = HutPlan.All(1, Vector3.zero, 30f);
        var dockEnd = Quaternion.Euler(0f, 30f, 0f) * Vector3.forward * 16f;
        var s = SmokehousePlan.Find(huts, dockEnd, 30f, _ => 2f, null, SmokehousePlan.ByTheDock, SmokehousePlan.OffTheWalk).Value;
        var landward = -(Quaternion.Euler(0f, 30f, 0f) * Vector3.forward);
        var from = s.middle - dockEnd;
        from.y = 0f;
        Assert.GreaterOrEqual(Vector3.Angle(landward, from), SmokehousePlan.OffTheWalk - 0.01f, "not across the walk from the dock");
        Assert.LessOrEqual(from.magnitude, SmokehousePlan.ByTheDock[^1] + 1e-3f, "by the dock");
        var toDock = dockEnd - s.middle;
        toDock.y = 0f;
        Assert.Greater(Vector3.Dot(toDock.normalized, (s.Door - s.middle) / s.r), 0.95f, "its door to the dock");
    }

    [Test]
    public void ByTheDockItKeepsOffAWornPathAndWhatIsLaidThere()
    {
        var huts = HutPlan.All(1, Vector3.zero, 30f);
        var dockEnd = Quaternion.Euler(0f, 30f, 0f) * Vector3.forward * 16f;
        var first = SmokehousePlan.Find(huts, dockEnd, 30f, _ => 2f, null, SmokehousePlan.ByTheDock, SmokehousePlan.OffTheWalk).Value;
        var across = new Vector2(first.middle.x, first.middle.z);
        var sideways = new Vector2(dockEnd.x, dockEnd.z) - across;
        var path = WornPath.Along(new[] { new Vector2(dockEnd.x, dockEnd.z), across - sideways }, 0.8f, 1f, PathGround.Sand, 1);
        var shelf = (across + new Vector2(sideways.y, -sideways.x).normalized * 3f, 1f);
        var moved = SmokehousePlan.Find(huts, dockEnd, 30f, _ => 2f, new[] { shelf }, SmokehousePlan.ByTheDock, SmokehousePlan.OffTheWalk, new[] { path }).Value;
        var at = new Vector2(moved.middle.x, moved.middle.z);
        Assert.GreaterOrEqual(path.From(at), 0.8f + SmokehousePlan.Radius + SmokehousePlan.Clear - 1e-3f, "off the path");
        Assert.GreaterOrEqual((at - shelf.Item1).magnitude, 1f + SmokehousePlan.Radius + SmokehousePlan.Clear - 1e-3f, "off the shelf");
        Assert.LessOrEqual((moved.middle - new Vector3(dockEnd.x, moved.middle.y, dockEnd.z)).magnitude, SmokehousePlan.ByTheDock[^1] + 1e-3f, "still by the dock");
    }

    [Test]
    public void NoSmokehouseWhereTheGroundIsUnderTheSea()
    {
        var huts = HutPlan.All(1, Vector3.zero, 30f);
        Assert.IsFalse(SmokehousePlan.Find(huts, Vector3.zero, 30f, _ => -1f).HasValue);
        Assert.IsFalse(SmokehousePlan.Find(huts, Vector3.zero, 30f, p => 2f + p.x * 0.5f).HasValue, "no level ground on a steep slope");
    }
}
