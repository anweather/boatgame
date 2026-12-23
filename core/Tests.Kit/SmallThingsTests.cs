// The small things every town has (SmallThings): each is as big as it is asked for and stands on its foot, faces out, wears the town's own looks and no others, and costs no more than it did when each town made its own.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class SmallThingsTests
{
    static readonly (string name, Action<Grown> make, Vector3 size, int most)[] Things =
    {
        ("barrel", g => SmallThings.Barrel(g, Vector3.zero, 0.6f, 0.9f, CityLooks.WornPlank, CityLooks.Rope), new Vector3(0.6f, 0.9f, 0.6f), 150),
        ("barrel lying", g => SmallThings.Barrel(g, new Vector3(-0.45f, 0.3f, 0f), 0.6f, 0.9f, CityLooks.WornPlank, CityLooks.Rope, null, Vector3.right), new Vector3(0.9f, 0.6f, 0.6f), 170),
        ("coil", g => SmallThings.Coil(g, Vector3.zero, 0.4f, 4, 0.07f, CityLooks.Rope), new Vector3(0.98f, 0.28f, 0.81f), 270),
        ("basket", g => SmallThings.Basket(g, Vector3.zero, 0.5f, 0.4f, CityLooks.Plait, CityLooks.OldPlait), new Vector3(0.54f, 0.4f, 0.54f), 100),
        ("jar", g => SmallThings.Jar(g, Vector3.zero, 0.4f, 0.6f, CityLooks.Stone), new Vector3(0.4f, 0.6f, 0.4f), 140),
        ("sack", g => SmallThings.Sack(g, Vector3.zero, 0.5f, 0.4f, 0.8f, CityLooks.Cloth, CityLooks.Rope), new Vector3(0.5f, 0.8f, 0.4f), 110),
        ("crate", g => SmallThings.Crate(g, Vector3.zero, 0f, new Vector3(0.8f, 0.6f, 0.6f), _ => CityLooks.WornPlank, CityLooks.OldPlank), new Vector3(0.8f, 0.58f, 0.6f), 125),
        ("loaf", g => SmallThings.Loaf(g, Vector3.zero, new Vector3(0.3f, 0.12f, 0.2f), CityLooks.OchreBoard), new Vector3(0.3f, 0.12f, 0.2f), 48),
        ("net", g => SmallThings.Net(g, (u, v) => new Vector3(2f * u, 1f - v, 0f), 8, 4, 0.01f, CityLooks.Net), new Vector3(2f, 1f, 0f), 340),
    };

    static KitRecipe Made(Action<Grown> make)
    {
        var r = new KitRecipe("bone", "small", BuildingRole.Furniture, false, 1f, 1f, 1);
        make(new Grown(r));
        return r;
    }

    [Test]
    public void EachIsAsBigAsAskedForStandsOnItsFootAndIsLight()
    {
        foreach (var (name, make, size, most) in Things)
        {
            var points = Made(make).grown.SelectMany(g => g.vertices).ToList();
            Vector3 lo = points.Aggregate(Vector3.Min), hi = points.Aggregate(Vector3.Max);
            for (int k = 0; k < 3; k++) Assert.AreEqual(size[k], (hi - lo)[k], 0.06f, $"{name}, across {k}");
            Assert.AreEqual(0f, lo.y, 0.04f, name);
            int triangles = Made(make).grown.Sum(g => g.triangles.Count / 3);
            TestContext.Out?.WriteLine($"{name}: {triangles} triangles");
            Assert.LessOrEqual(triangles, most, name);
        }
    }

    [Test]
    public void ATurnedThingFacesOut()
    {
        foreach (var (name, make, _, _) in Things.Where(t => t.name is "barrel" or "barrel lying" or "sack" or "loaf" or "jar"))
        {
            var skins = Made(make).grown;
            var middle = skins.SelectMany(g => g.vertices).Aggregate(Vector3.Min) * 0.5f + skins.SelectMany(g => g.vertices).Aggregate(Vector3.Max) * 0.5f;
            int outward = 0, all = 0;
            foreach (var g in skins)
                for (int i = 0; i < g.triangles.Count; i += 3)
                {
                    Vector3 a = g.vertices[g.triangles[i]], b = g.vertices[g.triangles[i + 1]], c = g.vertices[g.triangles[i + 2]];
                    all++;
                    if (Vector3.Dot(Vector3.Cross(b - a, c - a), (a + b + c) / 3f - middle) > 0f) outward++;
                }
            Assert.Greater(outward, all * 0.8f, name);
        }
    }

    [Test]
    public void EachWearsTheTownsOwnLooks()
    {
        CollectionAssert.AreEquivalent(new[] { "a.staves", "a.hoops", "a.beer" }, Looks(g => SmallThings.Barrel(g, Vector3.zero, 0.6f, 0.9f, "a.staves", "a.hoops", "a.beer")));
        CollectionAssert.AreEquivalent(new[] { "a.weave", "a.rim", "a.eggs" }, Looks(g => SmallThings.Basket(g, Vector3.zero, 0.5f, 0.4f, "a.weave", "a.rim", "a.eggs")));
        CollectionAssert.AreEquivalent(new[] { "a.clay", "a.lid", "a.blue" }, Looks(g => SmallThings.Jar(g, Vector3.zero, 0.4f, 0.6f, "a.clay", "a.lid", "a.blue")));
        CollectionAssert.AreEquivalent(new[] { "a.sacking", "a.string" }, Looks(g => SmallThings.Sack(g, Vector3.zero, 0.4f, 0.4f, 0.6f, "a.sacking", "a.string")));
    }

    static IEnumerable<string> Looks(Action<Grown> make) => Made(make).grown.Select(g => g.look).Distinct();
}
