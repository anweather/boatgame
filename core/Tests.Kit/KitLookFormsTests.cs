// What a city look carries for the kit (C173): its bone form and its worn and fine tints are the look's own, so the kit names no city; the bone city's five looks draw as before to the bit, and a look that gives none draws as the plain default.
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class KitLookFormsTests
{
    static readonly Color Base = new(0.61f, 0.47f, 0.33f, 0.9f);

    static Color PlainWorn(Color c)
    {
        float grey = (c.r + c.g + c.b) / 3f;
        var faded = Color.Lerp(c, new Color(grey, grey, grey, c.a), 0.55f);
        return new Color(faded.r * 0.78f, faded.g * 0.77f, faded.b * 0.74f, c.a);
    }

    [Test]
    public void TheBoneCitysLooksDrawAsBefore()
    {
        Assert.AreEqual(KitMesh.Bone.Rib, KitMesh.BoneOf("bone.rib"));
        Assert.AreEqual(KitMesh.Bone.Vertebra, KitMesh.BoneOf("bone.vertebra"));
        Assert.AreEqual(new Color(Base.r * 0.97f, Base.g * 0.84f, Base.b * 0.6f, Base.a), KitMesh.FineOf("bone.rib", Base));
        Assert.AreEqual(new Color(Base.r * 0.97f, Base.g * 0.84f, Base.b * 0.6f, Base.a), KitMesh.FineOf("bone.vertebra", Base));
        Assert.AreEqual(new Color(0.5f, 0.27f, 0.15f, Base.a), KitMesh.FineOf("bone.rye", Base));
        Assert.AreEqual(new Color(0.05f, 0.05f, 0.06f, Base.a), KitMesh.FineOf("bone.baleen", Base));
        Assert.AreEqual(new Color(Base.r * 0.8f, Base.g * 0.85f, Base.b * 0.7f, Base.a), KitMesh.FineOf("bone.kelp", Base));
        Assert.AreEqual(new Color(0.34f, 0.32f, 0.3f, Base.a), KitMesh.WornOf("bone.baleen", Base));
        Assert.AreEqual(PlainWorn(Base), KitMesh.WornOf("bone.rib", Base));
    }

    [Test]
    public void ALookThatGivesNoFormOrTintDrawsAsThePlainDefault()
    {
        var plain = CityLooks.All.Where(l => l.Bone == KitMesh.Bone.None && l.WornTint == null && l.FineTint == null).ToList();
        Assert.Greater(plain.Count, 50);
        foreach (var l in plain)
        {
            Assert.AreEqual(KitMesh.Bone.None, KitMesh.BoneOf(l.id), l.id);
            Assert.AreEqual(PlainWorn(Base), KitMesh.WornOf(l.id, Base), l.id);
            Assert.AreEqual(Base, KitMesh.FineOf(l.id, Base), l.id);
        }
        foreach (var id in CityLooks.Shared)
        {
            Assert.AreEqual(KitMesh.Bone.None, KitMesh.BoneOf(id), id);
            Assert.AreEqual(Base, KitMesh.FineOf(id, Base), id);
        }
    }
}
