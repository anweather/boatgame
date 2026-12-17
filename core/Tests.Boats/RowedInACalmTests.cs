// A raft rowed in a calm with the tiller amidships (B347): with her sail furled or her mast gone she goes straight at every heading; with her sail left set the wind of her own way fills it and turns her hard to the side it is sheeted to, a thing the player sees and the oar place's hint names.
using NUnit.Framework;
using UnityEngine;

public class RowedInACalmTests
{
    sealed class Hand : ICrew
    {
        public Vector3 Place { get; set; }
        public bool HasTiller => true;
        public float Steer => 0f;
        public float Throttle => 0f;
        public float OarPort => 0f;
        public float OarStarboard => 0f;
        public bool Bailing => false;
        public float Anchoring => 0f;
        public float High => Rest.SitHigh;
    }

    static float Heading(CoreBoat b)
    {
        var f = Vector3.ProjectOnPlane(b.body.Forward, Vector3.up);
        return Mathf.Atan2(f.x, f.z) * Mathf.Rad2Deg;
    }

    static float TurnedInAMinute(float yaw, float sailSet)
    {
        var d = BoatDesign.Raft;
        var boat = new CoreBoat(d, new OpenSea(new SeaWaves()), Vector3.zero, yaw);
        boat.crew.Add(new Hand { Place = new Vector3(0f, 0f, -d.length * 0.5f + Mathf.Min(1.2f, d.length * 0.2f)) });
        boat.LayOnSea();
        foreach (var s in boat.step.Sails) s.set = sailSet;
        boat.row = 1f;
        float from = Heading(boat);
        for (int i = 0; i < Mathf.RoundToInt(60f / CoreBody.PhysicsStep); i++) boat.Tick();
        return Mathf.DeltaAngle(from, Heading(boat));
    }

    [Test]
    public void FurledSheGoesStraightAtEveryHeading()
    {
        foreach (float yaw in new[] { 0f, 90f, 180f, 270f })
            Assert.That(Mathf.Abs(TurnedInAMinute(yaw, 0f)), Is.LessThan(1f), $"from {yaw}");
    }

    [Test]
    public void HerSailLeftSetTurnsHerHard()
    {
        Assert.That(Mathf.Abs(TurnedInAMinute(0f, 1f)), Is.GreaterThan(45f));
    }
}
