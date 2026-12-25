// The ship's strongbox (#1563): whole inside the stern room, off her curved side, out of the way from the door and through nothing that stands there.
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class StrongboxAboardTests
{
    const float Wide = 0.56f, Deep = 0.36f, High = 0.34f;

    [Test]
    public void TheStrongboxStandsInTheSternRoomClearOfWhatIsThere()
    {
        var at = StrongboxAboard.At(Wide, Deep, High);
        float alongHalf = Wide * 0.5f, acrossHalf = Deep * 0.5f;
        var room = ShipPlan.SternRoom;
        Assert.That(at.z, Is.InRange(room.aft + alongHalf, room.fore - alongHalf));
        foreach (float z in new[] { -alongHalf, alongHalf })
            foreach (float y in new[] { 0f, High }) Assert.Less(-at.x + acrossHalf, ShipParts.InsideFace(at.z + z, at.y + y));
        Assert.Greater(Mathf.Abs(at.x) - acrossHalf, 0.8f, "off the way from the door");
        foreach (var p in StoresAboard.Parts().Where(p => p.at.y < at.y + 1f && p.at.y > at.y - 0.1f && p.at.z < room.fore))
        {
            var half = p.turn * p.size * 0.5f;
            bool apart = Mathf.Abs(p.at.x - at.x) >= Mathf.Abs(half.x) + acrossHalf || Mathf.Abs(p.at.z - at.z) >= Mathf.Abs(half.z) + alongHalf;
            Assert.IsTrue(apart, $"{p.owner} at {p.at}");
        }
    }
}
