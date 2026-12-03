using NUnit.Framework;
using UnityEngine;

// The building kit's post and its wet sleeve (B304): the sleeve wraps the post from its foot to the wet line and no higher, on a post of 1, 3 and 10 m, upright or leaning, in the scene as the kit makes it.
public class KitPostTests
{
    [Test]
    public void TheSleeveStaysOnThePost()
    {
        foreach (var (length, lean) in new[] { (1f, 0f), (3f, 0f), (10f, 0f), (3f, 20f) }) Post(length, lean);
    }

    static void Post(float length, float lean)
    {
        var parent = new GameObject("Kit post test");
        try
        {
            var foot = new Vector3(4f, KitPalette.TideLine - 0.6f * length, -2f);
            var top = foot + Quaternion.Euler(0f, 0f, lean) * Vector3.up * length;
            var post = BuildingKit.Post(parent.transform, foot, top, 0.12f);
            var sleeve = post.Find("Post, wet");
            Assert.That(sleeve, Is.Not.Null, "a post standing in the water has a wet sleeve");
            var postBounds = post.GetComponent<MeshRenderer>().bounds;
            var sleeveBounds = sleeve.GetComponent<MeshRenderer>().bounds;
            TestContext.Out?.WriteLine($"{length} m post leaning {lean}: its top {postBounds.max.y:0.000}, the sleeve's {sleeveBounds.max.y:0.000}, the wet line {KitPalette.TideLine:0.000}, the sleeve {sleeveBounds.size.x:0.000} wide against the post's {postBounds.size.x:0.000}");
            Assert.That(sleeveBounds.max.y, Is.LessThanOrEqualTo(Mathf.Min(KitPalette.TideLine, top.y - 0.1f) + 0.13f), "the sleeve ends at the wet line");
            Assert.That(sleeveBounds.min.y, Is.GreaterThanOrEqualTo(postBounds.min.y - 0.05f), "the sleeve starts at the post's foot");
            Assert.That(sleeveBounds.size.x, Is.LessThan(postBounds.size.x * 1.2f), "the sleeve is as thick as the post");
        }
        finally
        {
            Object.DestroyImmediate(parent);
        }
    }
}
