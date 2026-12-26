using System.Linq;
using NUnit.Framework;
using UnityEngine;

// The home village's houses as they are seen from afar (#1766): each fills the room its whole house does, for a couple of hundred triangles, and all ten together keep to what the village may cost past its line.
public class HomeAfarTests
{
    const int Each = 380, All = 2411;
    const float Off = 0.7f;

    [Test]
    public void EveryHouseFillsTheRoomOfItsWholeSelfAndStaysCheap()
    {
        if (PlaceList.Find(HomeVillageMade.Key) == null) HomeIslandGround.Fill();
        var plan = HomeVillageMade.Plan;
        var made = HomeVillageMade.Settlement(plan);
        int all = 0;
        foreach (var b in made.buildings)
        {
            float Below(Vector2 p) => CottageDress.Below(b, (x, z) => plan.Ground(new Vector2(x, z)))(p);
            var whole = new AfarWhole(KitMesh.Of(made.Make(b, Below)));
            var shape = HomeAfar.Of(b, plan, Below);
            var points = shape.faces.SelectMany(f => f.at).ToList();
            var lo = points.Aggregate(Vector3.Min);
            var hi = points.Aggregate(Vector3.Max);
            for (int c = 0; c < 3; c++)
            {
                Assert.That(lo[c], Is.EqualTo(whole.lo[c]).Within(Off), $"{b.kit} {b.seed}, its low side {c}");
                Assert.That(hi[c], Is.EqualTo(whole.hi[c]).Within(Off), $"{b.kit} {b.seed}, its high side {c}");
            }
            Assert.That(shape.Triangles, Is.LessThan(Each), $"{b.kit} {b.seed}");
            all += shape.Triangles;
        }
        Assert.That(all, Is.LessThanOrEqualTo(All));
    }
}
