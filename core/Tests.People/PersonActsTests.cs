// What a villager can be seen doing (PersonActs, PersonActing), on every build and through every act: nobody sinks into the seat or the ground, feet are down, hands are on what they hold and at the mouth when they drink, nobody stands with arms hanging, and going from one act to the next never throws a limb.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class PersonActsTests
{
    static readonly string[] builds = { "man", "woman", "fisher", "cook", "weaver", "grower", "old-man", "old-woman", "boy", "girl", "ice-cutter", "sled-maker", "boatwright", "healer", "grower-south", "child-3" };

    static IEnumerable<(string build, PersonAct act, float t, PersonPose pose, Vector3[] laid, PersonShape shape)> Everything(float seat, int moments)
    {
        var acting = new PersonActing(PeopleFiles.Moves);
        foreach (var b in builds)
        {
            var shape = PeopleFiles.Shape(b);
            var pose = new PersonPose(PeopleFiles.Frames[b]);
            foreach (var a in PersonActs.All)
                for (int k = 0; k < moments; k++)
                {
                    float t = (k + 0.3f) * acting.SecondsOf(a) / moments;
                    acting.Lay(pose, a, t, seat);
                    var moved = (Vector3[])shape.points.Clone();
                    shape.Moved(moved, PersonShape.Seated, PersonShape.SeatedShare(pose));
                    yield return (b, a, t, pose, shape.Laid(pose, moved), shape);
                }
        }
    }

    static float Lowest(PersonShape s, Vector3[] laid, System.Func<PersonPiece, Vector3, bool> of)
    {
        float low = float.PositiveInfinity;
        for (int i = 0; i < s.corners.Length; i++)
            if (of(s.parts[i / 3], laid[s.corners[i]])) low = Mathf.Min(low, laid[s.corners[i]].y);
        return low;
    }

    [TestCase(0.38f)]
    [TestCase(0.45f)]
    public void NobodySinksIntoTheSeatOrTheGround(float seat)
    {
        var wrong = new List<string>();
        foreach (var (build, act, t, pose, laid, shape) in Everything(seat, 2))
        {
            float skin = Lowest(shape, laid, (p, _) => p == PersonPiece.Skin);
            if (skin < -0.045f) wrong.Add($"{build}, {act.name} at {t:0.0} s: {skin * 100f:0.0} cm under the ground");
            if (!act.Seated) continue;
            float hips = pose.at[PersonBones.Hips].z, shirt = Lowest(shape, laid, (p, v) => p == PersonPiece.Upper && Mathf.Abs(v.z - hips) < 0.12f) - seat;
            if (shirt < -0.055f || shirt > 0.06f) wrong.Add($"{build}, {act.name} at {t:0.0} s: {shirt * 100f:0.0} cm over the seat");
        }
        Assert.IsEmpty(wrong, string.Join("\n", wrong.Take(20)));
    }

    [Test]
    public void NobodyStandsWithBothArmsHanging()
    {
        var wrong = new List<string>();
        foreach (var (build, act, t, pose, _, _) in Everything(0.42f, 3))
        {
            if (act.posture == Posture.Go || act.once) continue;
            bool Hangs(int s) => (pose.at[PersonBones.Hand(s)] - pose.at[PersonBones.UpperArm(s)]).normalized.y < -0.975f;
            if (act.posture == Posture.Stand && act.move != "Talk" && Hangs(0) && Hangs(1)) wrong.Add($"{build}, {act.name} at {t:0.0} s");
        }
        Assert.IsEmpty(wrong, string.Join("\n", wrong.Take(20)));
    }

    [Test]
    public void HandsAreOnWhatTheyHold()
    {
        var wrong = new List<string>();
        foreach (var (build, act, t, pose, _, _) in Everything(0.42f, 3))
            foreach (bool other in new[] { false, true })
            {
                var thing = other ? act.other : act.thing;
                if (thing is PersonThing.None or PersonThing.Net or PersonThing.Log) continue;
                float k = pose.frame.share;
                var (at, turn) = PersonThings.At(thing, pose, act, other);
                var shape = PersonThings.Of(thing);
                float near = float.PositiveInfinity;
                for (int i = 0; i < shape.points.Count; i += 3)
                {
                    var middle = at + turn * ((shape.points[i] + shape.points[i + 1] + shape.points[i + 2]) / 3f) * k;
                    for (int s = 0; s < 2; s++) near = Mathf.Min(near, (middle - pose.PalmAt(s)).magnitude);
                }
                float most = thing is PersonThing.Mallet or PersonThing.Broom or PersonThing.Spoon or PersonThing.Fish or PersonThing.Leaf or PersonThing.Stick ? 0.4f : 0.13f;
                if (near > most * k + 0.02f) wrong.Add($"{build}, {act.name} at {t:0.0} s: {thing} is {near * 100f:0} cm from a palm");
            }
        Assert.IsEmpty(wrong, string.Join("\n", wrong.Take(20)));
    }

    [Test]
    public void ACupComesToTheMouthAndAJarIsHeldOnTheHead()
    {
        var acting = new PersonActing(PeopleFiles.Moves);
        foreach (var b in builds)
        {
            var pose = new PersonPose(PeopleFiles.Frames[b]);
            foreach (var name in new[] { "drinking, on a seat", "drinking, standing", "drinking, on the ground" })
            {
                acting.Lay(pose, PersonActs.Of(name), 2.3f);
                Assert.Less((pose.PalmAt(1) - pose.MarkAt(BodyMark.Mouth, 1)).magnitude, 0.14f * pose.frame.share + 0.03f, $"{b}, {name}");
            }
            acting.Lay(pose, PersonActs.Of("a jar on the head, going"), 0.3f);
            var (at, _) = PersonThings.At(PersonThing.Jar, pose, PersonActs.Of("a jar on the head, going"), false);
            Assert.Less((pose.PalmAt(1) - (at + Vector3.up * 0.13f * pose.frame.share)).magnitude, 0.21f * pose.frame.share, b);
        }
    }

    [Test]
    public void SittingDownKeepsTheFeetOnTheGroundAndJumpsNowhere()
    {
        var acting = new PersonActing(PeopleFiles.Moves);
        PersonAct up = PersonActs.Of("listening, standing");
        foreach (var b in builds)
            foreach (var name in new[] { "hands on the knees, on a seat", "hands in the lap, on the ground", "arms round the knees, knees up", "digging, on the heels" })
            {
                PersonPose pose = new(PeopleFiles.Frames[b]), before = new(PeopleFiles.Frames[b]);
                Vector3[] last = null;
                for (int i = 0; i <= 42; i++)
                {
                    acting.Lay(pose, PersonActs.Of(name), 0f);
                    acting.Lay(before, up, 0f);
                    acting.Between(pose, before, i / 42f);
                    for (int s = 0; s < 2; s++) Assert.Greater(pose.at[PersonBones.Foot(s)].y - pose.frame.Ankle(s), -0.03f, $"{b}, {name}, {i}");
                    if (last != null)
                        for (int j = 0; j < PersonBones.FirstFinger; j++) Assert.Less((pose.at[j] - last[j]).magnitude, 0.16f, $"{b}, {name}, {PersonBones.Names[j]} at step {i}");
                    last = (Vector3[])pose.at.Clone();
                }
            }
    }

    [Test]
    public void AWrapIsWholeOverTheKnees()
    {
        var acting = new PersonActing(PeopleFiles.Moves);
        foreach (var b in new[] { "woman", "cook", "weaver", "grower", "old-man", "old-woman", "sled-maker", "healer" })
        {
            var shape = PeopleFiles.Shape(b);
            Assert.IsTrue(shape.shapes.ContainsKey(PersonShape.Seated), b);
            var pose = new PersonPose(PeopleFiles.Frames[b]);
            acting.Lay(pose, PersonActs.Of("on a swing, on a seat"), 0f);
            float Bare(float share)
            {
                var moved = (Vector3[])shape.points.Clone();
                shape.Moved(moved, PersonShape.Seated, share);
                var laid = shape.Laid(pose, moved);
                int bare = 0, all = 0;
                for (int s = 0; s < 2; s++)
                    for (int i = 1; i <= 8; i++)
                    {
                        var along = Vector3.Lerp(pose.at[PersonBones.Thigh(s)], pose.at[PersonBones.Shin(s)], 0.33f + 0.055f * i);
                        float cloth = float.NegativeInfinity, skin = float.NegativeInfinity;
                        for (int f = 0; f < shape.Triangles; f++)
                            if (shape.parts[f] is PersonPiece.Lower or PersonPiece.Skin && Over(laid, shape.corners, f, along) is { } y)
                            {
                                if (shape.parts[f] == PersonPiece.Lower) cloth = Mathf.Max(cloth, y);
                                else skin = Mathf.Max(skin, Mathf.Abs(y - along.y) < 0.2f ? y : skin);
                            }
                        all++;
                        if (cloth < skin) bare++;
                    }
                return bare / (float)all;
            }
            TestContext.Out.WriteLine($"{b}: {Bare(0f):0.00} of the thighs bare as it was, {Bare(1f):0.00} seated");
            Assert.LessOrEqual(Bare(1f), 0.2f, b);
            Assert.LessOrEqual(Bare(1f), Bare(0f) * 0.6f, b);
        }
    }

    static float? Over(Vector3[] p, int[] corners, int f, Vector3 at)
    {
        Vector3 a = p[corners[f * 3]], b = p[corners[f * 3 + 1]], c = p[corners[f * 3 + 2]];
        float d = (b.z - c.z) * (a.x - c.x) + (c.x - b.x) * (a.z - c.z);
        if (Mathf.Abs(d) < 1e-9f) return null;
        float u = ((b.z - c.z) * (at.x - c.x) + (c.x - b.x) * (at.z - c.z)) / d, v = ((c.z - a.z) * (at.x - c.x) + (a.x - c.x) * (at.z - c.z)) / d;
        return u < 0f || v < 0f || u + v > 1f ? null : a.y * u + b.y * v + c.y * (1f - u - v);
    }

    [Test]
    public void ABodyWhoseLimbsWereSolvedAloneStandsAsOneSolvedWhole()
    {
        var acting = new PersonActing(PeopleFiles.Moves);
        int bones = 0;
        foreach (string body in new[] { "man", "old-woman" })
            foreach (var act in PersonActs.All)
            {
                var pose = new PersonPose(PeopleFiles.Frames[body]);
                for (int k = 0; k < 4; k++)
                {
                    acting.Lay(pose, act, k * 0.9f);
                    var (at, whole) = ((Vector3[])pose.at.Clone(), (Quaternion[])pose.whole.Clone());
                    pose.Solve();
                    for (int b = 0; b < PersonBones.Count; b++, bones++)
                        Assert.IsTrue(at[b].x == pose.at[b].x && at[b].y == pose.at[b].y && at[b].z == pose.at[b].z && whole[b].x == pose.whole[b].x && whole[b].w == pose.whole[b].w, $"{body}, {act.name}, bone {b}");
                }
            }
        Assert.Greater(bones, 10000);
    }
}
