using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading;
using NUnit.Framework;
using UnityEngine;

// A village merged again while its shade is being laid, or once it is laid (#1803): the old shade goes whole, with every mesh and material it made, whichever step of the laying it had come to, and the new village has one shade of its own. Edit mode goes on with no coroutine, so the test takes the laying's steps itself, for as long as the shade that lays it is there, which is Unity's own rule.
public class VillageMergedAgainTests
{
    const BindingFlags Own = BindingFlags.NonPublic | BindingFlags.Instance;
    const int MostSteps = 400;
    static readonly MethodInfo Laid = typeof(VillageShade).GetMethod("Laid", Own), Shaded = typeof(VillageStandIns).GetMethod("Shaded", Own);
    static readonly Transform[] None = System.Array.Empty<Transform>();

    GameObject village;
    VillageStandIns merged;
    Material[] looks;
    HashSet<Object> before;

    static IEnumerable<Object> OfTheShade() => Resources.FindObjectsOfTypeAll<Mesh>().Where(m => m.name is "Village's shade" or "Shade, joined").Cast<Object>()
        .Concat(Resources.FindObjectsOfTypeAll<Material>().Where(m => m.name == "The village's shade"));

    static IEnumerable<Object> OfTheVillage() => Resources.FindObjectsOfTypeAll<Mesh>().Where(m => m.name.StartsWith("Village, "));

    int LeftOfTheShade => OfTheShade().Count(o => !before.Contains(o));

    [SetUp]
    public void AVillageOfTwoLooks()
    {
        before = new HashSet<Object>(OfTheShade().Concat(OfTheVillage()));
        looks = new[] { "Wall", "Roof" }.Select(name => new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = name }).ToArray();
        village = new GameObject("A village for a test");
        for (int k = 0; k < 6; k++)
        {
            var part = GameObject.CreatePrimitive(PrimitiveType.Cube);
            part.transform.SetParent(village.transform, false);
            part.transform.localPosition = new Vector3(k * 15f, 1f, 0f);
            part.transform.localScale = new Vector3(3f, k % 3 == 0 ? 0.02f : 2f, 3f);
            part.GetComponent<MeshRenderer>().sharedMaterial = looks[k % 2];
        }
        merged = VillageStandIns.Make(village.AddComponent<Village>(), None, None, new Dictionary<Material, VillageLevels.Shape>(), Vector3.zero);
        Shaded.Invoke(merged, null);
    }

    [TearDown]
    public void TheVillageGone()
    {
        Object.DestroyImmediate(village);
        foreach (var o in OfTheShade().Concat(OfTheVillage()).Where(o => !before.Contains(o)).ToList()) Object.DestroyImmediate(o);
        foreach (var look in looks) Object.DestroyImmediate(look);
    }

    VillageShade Only()
    {
        var all = village.GetComponents<VillageShade>();
        Assert.AreEqual(1, all.Length, "a village has one shade");
        return all[0];
    }

    static bool Steps(VillageShade shade, IEnumerator laying, int most)
    {
        for (int k = 0; k < most; k++)
        {
            if (shade == null || !laying.MoveNext() || shade.Ready) return false;
            Thread.Sleep(2);
        }
        return true;
    }

    bool MergedAgainAfter(int steps, out bool halfMade)
    {
        var shade = Only();
        var laying = (IEnumerator)Laid.Invoke(shade, null);
        bool stillLaying = Steps(shade, laying, steps);
        halfMade = stillLaying && LeftOfTheShade > 0;
        merged.Again(None, None, Vector3.zero);
        Assert.DoesNotThrow(() => Steps(shade, laying, MostSteps), $"the old shade laid on, let go after {steps} steps");
        Assert.IsTrue(shade == null, $"the old shade is still there, let go after {steps} steps");
        Assert.IsEmpty(village.GetComponents<VillageInPicture>(), $"what leaves the old village out of a picture is still there after {steps} steps");
        Assert.IsFalse(village.transform.Cast<Transform>().Any(t => t.name.StartsWith("What throws")), $"what threw the old shade is still under the village after {steps} steps");
        Assert.AreEqual(0, LeftOfTheShade, $"meshes and materials of the old shade left after {steps} steps");
        Shaded.Invoke(merged, null);
        return stillLaying;
    }

    [Test]
    public void AtEveryStepOfTheLayingTheOldShadeGoesWhole()
    {
        int steps = 0;
        bool everHalfMade = false;
        while (MergedAgainAfter(steps, out bool halfMade))
        {
            everHalfMade |= halfMade;
            Assert.Less(++steps, MostSteps, "the laying never ends");
        }
        Assert.IsTrue(everHalfMade, "no village was merged again with its shade half made");
        Assert.Greater(steps, looks.Length, "every look is read in a step of its own");
    }

    [Test]
    public void ALaidShadeIsFollowedByOneOfTheNewVillage()
    {
        Assert.IsFalse(MergedAgainAfter(MostSteps, out _), "the shade was laid to its end");
        var shade = Only();
        Assert.IsFalse(Steps(shade, (IEnumerator)Laid.Invoke(shade, null), MostSteps));
        Assert.IsTrue(shade.Ready);
        Assert.AreEqual(1, village.transform.Cast<Transform>().Count(t => t.name.StartsWith("What throws")), "one thing throws the village's shade");
        Assert.Greater(LeftOfTheShade, 0);
    }
}
