// A great city's house as the light is laid into it (HouseDark): every kind a person walks into has its rooms' box, its doorway on its outside and its windows; by day with the door open its middle is plain to see, with the door shut darker, and in the street before it nothing changes.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class HouseDarkTests
{
    static readonly Vector3 City = new(300f, 0f, -200f);

    static IEnumerable<CityIndoors.Kit> Entered()
    {
        foreach (var t in BoneKit.City.types)
        {
            var r = KitBuildings.Make(BoneKit.City, t, 13, KitBuildings.Variants(13, 1)[0]);
            if (r != null && r.rooms.Any(q => q.walled) && r.thresholds.Any()) yield return new CityIndoors.Kit(r, new Vector3(12f, 3f, 7f), Quaternion.Euler(0f, 90f, 0f), t.name.Length % 2 == 0, null);
        }
    }

    static Vector3 Eye(HouseDark h) => new(h.at.x, h.at.y + 1.6f, h.at.z);

    [Test]
    public void EveryKindHasItsBoxItsDoorwayAndItsWindowsOnItsWalls()
    {
        int many = 0;
        foreach (var k in Entered())
        {
            var h = HouseDark.Of(k, City, _ => true);
            Assert.Greater(h.openings.Length, 0, k.recipe.type);
            foreach (var room in k.recipe.rooms.Where(q => q.walled))
            {
                var p = k.Placed(room.Middle.x, room.Middle.z) + new Vector2(City.x, City.z) - new Vector2(h.at.x, h.at.z);
                Assert.LessOrEqual(Mathf.Abs(p.x * h.at.w + p.y * h.size.w), h.size.x, k.recipe.type);
                Assert.LessOrEqual(Mathf.Abs(p.y * h.at.w - p.x * h.size.w), h.size.z, k.recipe.type);
            }
            foreach (var o in h.openings)
            {
                float x = o.at.x - h.at.x, z = o.at.z - h.at.z, off = Mathf.Max(Mathf.Abs(x * h.at.w + z * h.size.w) - h.size.x, Mathf.Abs(z * h.at.w - x * h.size.w) - h.size.z);
                Assert.AreEqual(0f, off, 0.96f, k.recipe.type);
                Assert.Less(o.low, o.high, k.recipe.type);
            }
            many++;
        }
        Assert.Greater(many, 4);
    }

    [Test]
    public void ByDayOneSeesInItAndADoorShutsLightOut()
    {
        var kit = Entered().First(k => k.recipe.type.Contains("inn"));
        float Seen(bool open, float day)
        {
            var h = HouseDark.Of(kit, City, _ => open);
            var box = h.Laid();
            box.Sum(null, day);
            Assert.AreEqual(1f, box.At(new Vector3(h.at.x, h.at.y + 1.6f, h.at.z) + Vector3.up * 4f).sky, "above it");
            float sky = box.At(Eye(h)).sky;
            return sky * EyeOpens.Wanted(1f, sky, 0f, day);
        }
        float open = Seen(true, 1f), shut = Seen(false, 1f);
        TestContext.Out?.WriteLine($"open {open}, shut {shut}, at night {Seen(true, 0f)}");
        Assert.Greater(open, 0.25f);
        Assert.Less(shut, open);
        Assert.Greater(shut, 0.08f);
    }
}
