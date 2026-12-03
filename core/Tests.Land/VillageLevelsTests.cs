using NUnit.Framework;
using UnityEngine;

// The village's stand-ins (F50, VillageLevels): the lines stand where the plan put them (whole to 300 m, plain to 600 m, the block to 2.5 km), the frayed thatch to where the block comes in; a share moves over FadeSeconds and no faster, and the roofs' whole and plain bands share the screen; the plain keeps a wall panel, a post and a beam and leaves out a lashing, a net's cord and a footing stone; a box, a post and the clearing face outward on every side; a hut's block is its wall on its footprint, in a few dozen triangles; a plain roof is the thatch's cone, a unit wide and high, in its straw, facing up and wound as the frayed thatch is, in far fewer triangles; a share of the screen turns back into the same metres for any view.
public class VillageLevelsTests
{
    [Test]
    public void TheLinesStandWhereThePlanPutThem()
    {
        Assert.That(VillageLevels.WholeTo, Is.EqualTo(300f));
        Assert.That(VillageLevels.PlainTo, Is.EqualTo(600f));
        Assert.That(VillageLevels.BlockTo, Is.EqualTo(2500f));
        Assert.That(VillageLevels.RoofsWholeTo, Is.EqualTo(VillageLevels.PlainTo));
        Assert.That(VillageLevels.At(50f), Is.EqualTo(VillageLevels.Level.Whole));
        Assert.That(VillageLevels.At(200f), Is.EqualTo(VillageLevels.Level.Whole));
        Assert.That(VillageLevels.At(400f), Is.EqualTo(VillageLevels.Level.Plain));
        Assert.That(VillageLevels.At(600f), Is.EqualTo(VillageLevels.Level.Block));
        Assert.That(VillageLevels.At(2000f), Is.EqualTo(VillageLevels.Level.Block));
        Assert.That(VillageLevels.At(2600f), Is.EqualTo(VillageLevels.Level.None));
        Assert.That(VillageLevels.RoofsWhole(599f), Is.True);
        Assert.That(VillageLevels.RoofsWhole(601f), Is.False);
    }

    [Test]
    public void AShareMovesOverTheFadeAndNoFaster()
    {
        bool off = VillageLevels.Off;
        VillageLevels.Off = false;
        try
        {
            float share = 1f;
            int frames = 0;
            while (share > 0f && frames < 1000)
            {
                share = VillageLevels.Toward(share, false, 1f / 60f);
                frames++;
            }
            Assert.That(frames, Is.EqualTo(Mathf.RoundToInt(VillageLevels.FadeSeconds * 60f)).Within(1));
            Assert.That(VillageLevels.Toward(0.3f, true, -1f), Is.EqualTo(1f));
            Assert.That(VillageLevels.WholeRoofs(1f, 0.25f), Is.EqualTo(new Vector2(0f, 0.25f)));
            Assert.That(VillageLevels.PlainRoofs(1f, 0.25f), Is.EqualTo(new Vector2(0.25f, 1f)), "the plain cone takes the rest");
            Assert.That(VillageLevels.PlainRoofs(0f, 0f).y, Is.EqualTo(0f), "let go: none drawn");
            VillageLevels.Off = true;
            Assert.That(VillageLevels.Toward(1f, false, 1f / 60f), Is.EqualTo(0f), "off: at once, as before");
        }
        finally
        {
            VillageLevels.Off = off;
        }
    }

    [Test]
    public void ThePlainKeepsTheBigPartsAndLeavesTheSmall()
    {
        Assert.That(VillageLevels.Kept(new Vector3(2.4f, 2.5f, 0.08f)), Is.True, "a wall panel");
        Assert.That(VillageLevels.Kept(new Vector3(0.11f, 2.6f, 0.11f)), Is.True, "a post");
        Assert.That(VillageLevels.Kept(new Vector3(0.09f, 1.8f, 0.09f)), Is.True, "a rafter");
        Assert.That(VillageLevels.Kept(new Vector3(0.16f, 0.1f, 0.16f)), Is.False, "a lashing");
        Assert.That(VillageLevels.Kept(new Vector3(0.01f, 0.8f, 0.01f)), Is.False, "a net's cord");
        Assert.That(VillageLevels.Kept(new Vector3(0.3f, 0.18f, 0.25f)), Is.False, "a footing stone");
        Assert.That(VillageLevels.SidesFor(0.1f), Is.EqualTo(VillageLevels.PlainSides));
        Assert.That(VillageLevels.SidesFor(8f), Is.EqualTo(VillageLevels.WideSides));
    }

    static void Outward(VillageLevels.Shape s, Vector3 middle)
    {
        for (int t = 0; t < s.triangles.Count; t += 3)
        {
            var a = s.vertices[s.triangles[t]];
            var b = s.vertices[s.triangles[t + 1]];
            var c = s.vertices[s.triangles[t + 2]];
            var wound = Vector3.Cross(b - a, c - a);
            var face = (a + b + c) / 3f;
            Assert.That(Vector3.Dot(wound, face - middle), Is.GreaterThan(0f), $"triangle {t / 3} faces in");
            Assert.That(Vector3.Dot(wound.normalized, s.normals[s.triangles[t]]), Is.GreaterThan(0.99f), $"triangle {t / 3}'s normal");
        }
    }

    [Test]
    public void EveryShapeFacesOutward()
    {
        var box = new VillageLevels.Shape();
        box.Box(new Vector3(3f, 1f, -2f), Quaternion.Euler(10f, 40f, 0f), new Vector3(2f, 0.5f, 1f));
        Assert.That(box.Triangles, Is.EqualTo(12));
        Outward(box, new Vector3(3f, 1f, -2f));

        var post = new VillageLevels.Shape();
        post.Round(new Vector3(0f, 0f, 0f), new Vector3(0.5f, 3f, 0.2f), 0.1f, VillageLevels.PlainSides);
        Assert.That(post.Triangles, Is.EqualTo(VillageLevels.PlainSides * 2 + (VillageLevels.PlainSides - 2) * 2));
        Outward(post, new Vector3(0.25f, 1.5f, 0.1f));

        var clearing = new VillageLevels.Shape();
        clearing.Disc(new Vector3(5f, 1f, 5f), 8f, 0.04f, VillageLevels.WideSides);
        Outward(clearing, new Vector3(5f, 1f, 5f));
    }

    [Test]
    public void AHutsBlockStandsOnItsFootprint()
    {
        var wall = new VillageLevels.Shape();
        for (int i = 0; i < HutPlan.Huts; i++)
        {
            wall.Clear();
            var h = HutPlan.Of(1, new Vector3(100f, 2f, -40f), 30f, i);
            VillageLevels.Hut(wall, h);
            Assert.That(wall.Triangles, Is.LessThan(40));
            Outward(wall, h.middle + Vector3.up * (h.wall * 0.5f));
            foreach (var v in wall.vertices)
            {
                var flat = new Vector2(v.x - h.middle.x, v.z - h.middle.z);
                Assert.That(flat.magnitude, Is.EqualTo(h.r).Within(1e-3f));
                Assert.That(v.y, Is.InRange(h.middle.y - 1e-3f, h.middle.y + h.wall + 1e-3f));
            }
        }
    }

    [Test]
    public void APlainRoofIsTheThatchsConeInItsStraw()
    {
        foreach (int sides in new[] { 20, 4 })
        {
            var s = ThatchShape.Plain(sides);
            var whole = ThatchShape.Build(sides, 1);
            Assert.That(s.Tris, Is.LessThan(whole.Tris / 50), "far fewer triangles than the frayed thatch");
            float top = float.MinValue;
            foreach (var v in s.verts)
            {
                Assert.That(new Vector2(v.x, v.z).magnitude, Is.LessThanOrEqualTo(1f + 1e-4f));
                Assert.That(v.y, Is.InRange(-1e-4f, 1f + 1e-4f));
                top = Mathf.Max(top, v.y);
            }
            Assert.That(top, Is.EqualTo(1f).Within(1e-4f));
            foreach (var n in s.normals) Assert.That(n.y, Is.GreaterThan(0.5f), "faces up as the frayed thatch does");
            foreach (var c in s.colors)
            {
                Assert.That(c.r, Is.InRange(ThatchShape.StrawDark.r, ThatchShape.StrawPale.r));
                Assert.That(c.g, Is.InRange(ThatchShape.StrawDark.g, ThatchShape.StrawPale.g));
            }
            for (int t = 0; t < s.tris.Count; t += 3)
            {
                var a = s.verts[s.tris[t]];
                var b = s.verts[s.tris[t + 1]];
                var c = s.verts[s.tris[t + 2]];
                Assert.That(Vector3.Dot(Vector3.Cross(b - a, c - a), Vector3.up), Is.GreaterThan(0f), "wound as the frayed thatch is, its outside seen");
            }
        }
    }

    [Test]
    public void AShareIsTheLinesMetresInAnyView()
    {
        foreach (float fov in new[] { 20f, 60f, 90f })
            foreach (float bias in new[] { 1f, 2f })
            {
                float s = VillageLevels.Share(80f, VillageLevels.PlainTo, fov, bias);
                float metres = 80f * bias / (s * 2f * Mathf.Tan(fov * 0.5f * Mathf.Deg2Rad));
                Assert.That(metres, Is.EqualTo(VillageLevels.PlainTo).Within(0.5f));
            }
    }
}
