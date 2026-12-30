// The one island seen from farther than any other (brief 406): the great island of spires is looked for and drawn to 110 km, once however many lists name it, and an island like the rest still ends at 40.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

[NonParallelizable]
public class LandmarkTests
{
    sealed class One : ISpiresStood
    {
        public readonly SpireStood stood = new() { seed = 1, centre = new Vector2(-60000f, 500f), half = 2990f, reach = 2600f, step = 10f, peak = 3240f, seenTo = 110000f, ground = new EmptyGround() };
        public List<SpireStood> Stood(int worldSeed) => new() { stood };
        public IEnumerable<Vector3> Circles(int worldSeed) => new[] { new Vector3(stood.centre.x, stood.centre.y, stood.half) };
    }

    [Test]
    public void ItIsLookedForFromAHundredKilometresAndListedOnce()
    {
        var were = IslandWorld.Use(new IslandWorld());
        try
        {
            var one = new One();
            IslandWorld.Current.StandSpires(one);
            List<IslandSeen> near = new(), into = new();
            bool Seen(float off)
            {
                Reach.Wanted(1, one.stood.centre + new Vector2(off, 0f), 6f, near, into);
                int many = into.Count(p => p.landmark > 0f);
                Assert.LessOrEqual(many, 1);
                return many == 1;
            }
            Assert.IsTrue(Seen(5000f));
            Assert.IsTrue(Seen(60000f), "no tooth on the line at 60 km");
            Assert.IsTrue(Seen(100000f));
            Assert.IsFalse(Seen(119000f));
            Assert.AreEqual(Reach.LowSeenTo, Reach.MostSeen(new IslandSeen(IslandPlan.MakeKeptHome(1))));
        }
        finally
        {
            IslandWorld.Use(were);
        }
    }

    sealed class EmptyGround : IMadeGround
    {
        public float Peak => 3240f;
        public float Shape(Vector2 local, out float coral, out float rock, out float ashore) => coral = rock = ashore = 0f;
        public MadeLook UnderAt(Vector2 local, out float sand)
        {
            sand = 0f;
            return MadeLook.Beach;
        }
        public MadeLook GroundAt(Vector2 local) => MadeLook.Beach;
        public Vector3 WayAt(Vector2 local) => Vector3.zero;
        public Color Look(MadeLook look) => Color.black;
        public Color Look(MadeLook look, Vector2 local) => Color.black;
        public Color LookAt(Vector2 local) => Color.black;
        public Color Stone(IslandRocks.Kind kind) => Color.black;
        public IReadOnlyList<WornPath> WornPaths(int seed) => System.Array.Empty<WornPath>();
    }
}
