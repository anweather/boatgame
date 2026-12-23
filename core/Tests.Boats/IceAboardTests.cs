// Ice aboard a boat (W24, D57): each boat's stowage lies inside her and clear of her ways and she floats with it full; the ice weighs on her hull where it lies and she rises as it goes; below deck its melt fills the bilge, weight for weight, on a deck and through a raft it runs off; and it comes back from the save by her name.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class IceAboardTests
{
    static readonly IceWeather HomeNoon = new IceWeather(World.HomeCentre, 12f);

    static HullWater Water(BoatDesign d)
    {
        var (verts, tris) = HullPlan.Shell(d);
        var w = new HullWater();
        w.Load(verts.ToArray(), tris.ToArray(), d.length);
        return w;
    }

    static IceAboard Full(BoatDesign d)
    {
        var ice = new IceAboard(d);
        foreach (var s in ice.Stacks) Assert.That(s.Add(IceLump.OfMass(s.Bay.Volume * IceMelt.Density * 0.99f)));
        return ice;
    }

    static ShipPlan.Box BoxOf(IceBay b) => new ShipPlan.Box(b.At.x - b.Room.x * 0.5f, b.At.z - b.Room.z * 0.5f, b.At.x + b.Room.x * 0.5f, b.At.z + b.Room.z * 0.5f);

    static bool Meet(ShipPlan.Box a, ShipPlan.Box b) => a.xMin < b.xMax && b.xMin < a.xMax && a.zMin < b.zMax && b.zMin < a.zMax;

    [Test]
    public void TheShipsBaysAreClearOfHerPlacesAndLeaveAWayPast()
    {
        var bays = Stowage.Of(BoatDesign.Ship);
        foreach (var bay in bays)
        {
            var room = bay.Below ? ShipPlan.LowerDeckRoom : ShipPlan.MainDeckRoom;
            var box = BoxOf(bay);
            Assert.That(box.zMin, Is.GreaterThan(room.aft));
            Assert.That(box.zMax, Is.LessThan(room.fore));
            Assert.That(bay.Room.y, Is.LessThan(room.Clear));
            foreach (var b in room.blocks) Assert.That(Meet(box, b), Is.False, $"the {bay.Name} bay in a block at {b.MiddleZ}");
            foreach (var m in ShipPlan.Masts) Assert.That(m.z + m.diameter * 0.5f < box.zMin || m.z - m.diameter * 0.5f > box.zMax, $"the {bay.Name} bay in the {m.name}");
            foreach (var p in StoresAboard.Parts())
            {
                if (p.at.y < bay.At.y || p.at.y > bay.At.y + bay.Room.y) continue;
                Assert.That(box.Holds(p.at.x, p.at.z), Is.False, $"the {bay.Name} bay in {p.owner}");
            }
            for (float z = box.zMin; z <= box.zMax; z += 0.25f)
                Assert.That(ShipPlan.Inside(z, bay.At.y) - box.xMax, Is.GreaterThan(ShipPlan.Walkway), $"a way past the {bay.Name} bay");
        }
        Assert.That(bays.Count(b => b.Below && b.ToBilge), Is.EqualTo(1));
    }

    [Test]
    public void EveryBoatFloatsWithHerStowageFullAndRisesAsItMelts()
    {
        foreach (var d in new[] { BoatDesign.Raft, BoatDesign.Canoe, BoatDesign.Longship, BoatDesign.Ship })
        {
            var water = Water(d);
            var ice = Full(d);
            float light = water.Afloat(d.mass), laden = water.Afloat(d.mass + ice.Mass);
            TestContext.Out?.WriteLine($"{d.name}: {ice.IceMass:0} kg of ice, {ice.IceMass / IceLump.HandMass:0} blocks, {(light - laden) * 100f:0.0} cm deeper, her gunwale {laden * 100f:0} cm over the sea");
            Assert.That(laden, Is.LessThan(light - 0.002f), d.name);
            Assert.That(laden, Is.GreaterThan(0.08f), $"{d.name}'s gunwale clear of the sea");
            ice.Step(HomeNoon, GameDay.Seconds * 0.25, null);
            Assert.That(water.Afloat(d.mass + ice.Mass), Is.GreaterThan(laden), d.name);
        }
        Assert.That(new IceAboard(BoatDesign.Float).Stacks, Is.Empty);
    }

    [Test]
    public void HerWeightTakesTheIceWhereItLies()
    {
        var d = BoatDesign.Ship;
        var ice = new IceAboard(d);
        var weight = new BoatWeight();
        weight.Hull(d.mass, Vector3.zero, 0f, Vector3.zero, Vector3.one, d.mass);
        ice.Weigh(weight);
        weight.Sum();
        Assert.That(weight.Mass, Is.EqualTo(d.mass));
        ice.In(Stowage.BelowBay).Add(IceLump.OfMass(5000f));
        weight.Clear();
        weight.Hull(d.mass, Vector3.zero, 0f, Vector3.zero, Vector3.one, d.mass);
        ice.Weigh(weight);
        weight.Sum();
        Assert.That(weight.Mass, Is.EqualTo(d.mass + 5000f).Within(1f));
        Assert.That(weight.Centre.z, Is.EqualTo(Stowage.BelowAt * 5000f / (d.mass + 5000f)).Within(1e-3f));
        Assert.That(weight.Centre.y, Is.LessThan(0f), "ballast low in her");
    }

    [Test]
    public void BelowDeckTheMeltFillsTheBilgeWeightForWeight()
    {
        var d = BoatDesign.Ship;
        var bilge = new Bilge(d, Water(d));
        var ice = new IceAboard(d);
        ice.In(Stowage.BelowBay).Add(IceLump.OfMass(6000f));
        for (int i = 0; i < 600; i++) ice.Step(HomeNoon.Later(GameDay.Of(i)), 1.0, bilge);
        float melted = 6000f - ice.IceMass;
        TestContext.Out?.WriteLine($"6 t below deck at home: {melted / 600f:0.00} litres a second to the bilge");
        Assert.That(melted, Is.GreaterThan(50f));
        Assert.That(bilge.Mass, Is.EqualTo(melted).Within(melted * 0.02f));
        Assert.That(ice.OffTheDeck, Is.Zero);
    }

    [Test]
    public void OnADeckAndThroughARaftItRunsOff()
    {
        var d = BoatDesign.Ship;
        var bilge = new Bilge(d, Water(d));
        var ice = new IceAboard(d);
        ice.In(Stowage.DeckBay).Add(IceLump.OfMass(1000f));
        ice.Step(HomeNoon, 60.0, bilge);
        Assert.That(ice.OffTheDeck, Is.GreaterThan(1f));
        Assert.That(bilge.Water, Is.Zero);
        Assert.That(Stowage.Of(BoatDesign.Raft).Single().ToBilge, Is.False);
        var canoe = new IceAboard(BoatDesign.Canoe);
        var hers = new Bilge(BoatDesign.Canoe, Water(BoatDesign.Canoe));
        canoe.In(Stowage.BottomBay).Add(IceLump.OfMass(100f));
        canoe.Step(HomeNoon, 60.0, hers);
        Assert.That(hers.Mass, Is.EqualTo(canoe.ToTheBilge).Within(0.01f));
        Assert.That(hers.Mass, Is.GreaterThan(1f), "an open boat bails her melt");
    }

    [Test]
    public void ItIsSavedByTheBoatsNameAndTheBays()
    {
        var ship = Full(BoatDesign.Ship);
        ship.In(Stowage.DeckBay).Cover(true);
        ship.Step(HomeNoon, 300.0, null);
        var canoe = Full(BoatDesign.Canoe);
        var saved = new List<IceSaved>();
        ship.Save("Ship", saved);
        canoe.Save("Canoe", saved);
        new IceAboard(BoatDesign.Raft).Save("", saved);
        Assert.That(saved.Count, Is.EqualTo(3), "an empty bay is not written");
        var again = Full(BoatDesign.Ship);
        again.Load("Ship", saved);
        foreach (var s in ship.Stacks)
        {
            Assert.That(again.In(s.Bay.Name).IceMass, Is.EqualTo(s.IceMass));
            Assert.That(again.In(s.Bay.Name).Packing, Is.EqualTo(s.Packing));
        }
        again.Load("another", saved);
        Assert.That(again.Mass, Is.Zero);
        again.Load("Ship", null);
        Assert.That(again.Mass, Is.Zero);
    }
}
