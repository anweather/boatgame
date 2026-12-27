// Every grown person at the raft's own holds (#149), as the game puts them there with no Unity: they step to the hold, get down to it and close a hand on it, on the raft's real numbers (her tiller's grip, her cross beams, her length), and the palm must be on the grip.
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class HoldsOfTheRaftTests
{
    const float EyesAboard = 1f, Floor = 0.02f, StepLong = 1.6f / 60f, NearEnough = 0.04f, Stands = 0.3f;

    static string People(string file)
    {
        var d = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
        while (d != null && !Directory.Exists(Path.Combine(d.FullName, "unity", "Assets", "Boat", "People"))) d = d.Parent;
        Assert.That(d, Is.Not.Null, "unity/Assets/Boat/People");
        return Path.Combine(d.FullName, "unity", "Assets", "Boat", "People", file);
    }

    static readonly Dictionary<string, PersonFrame> Frames = PersonFrame.Read(File.ReadAllText(People("bodies.txt")));

    static readonly string[] Grown = new PeopleRows(File.ReadAllText(People("people.txt")), File.ReadAllText(People("parts.txt"))).All.Where(p => p.Age == PersonAge.Grown).Select(p => p.model).Distinct().ToArray();

    static readonly RaftParts.Raft Hull = new(BoatDesign.Raft.length, BoatDesign.Raft.beam, BoatDesign.Raft.depth);

    static float DeckAhead(Vector3 feet, Quaternion turned) => OnTheLogUnder(feet + turned * Vector3.right * LowGrip.FootAside, turned * Vector3.forward);

    static float OnTheLogUnder(Vector3 foot, Vector3 faces) => AboardSums.DeckAhead(foot, faces, Hull.beam * 0.5f, Hull.EndsAt(foot.x));

    static float ToesPast(GamePose g, Vector3 feet, int side)
    {
        var foot = feet + g.pose.at[PersonBones.Foot(side)];
        return foot.z + LowGrip.Toes - Hull.EndsAt(foot.x).fore;
    }

    static (GamePose pose, Vector3 feet) Takes(PersonFrame f, Vector3 grip, Vector3 along, float round, Vector3 from, float yaw = 0f)
    {
        const int side = 0;
        var g = new GamePose(f);
        var b = g.Build;
        var turned = Quaternion.Euler(0f, yaw, 0f);
        float reach = f.ArmLength(side) * 0.95f, lowered = 0f, share = LowGrip.Share(grip.y - Floor), faces = (turned * Vector3.forward).z;
        var feet = from;
        for (int i = 0; i < 300; i++)
        {
            float eyesHigh = EyesAboard - lowered;
            g.Stands(LowGrip.OnDeck(b, eyesHigh, side, DeckAhead(feet, turned)));
            var shoulder = feet + turned * g.pose.at[PersonBones.UpperArm(side)];
            float lean = LowGrip.Lower(shoulder.y + lowered, grip.y, reach);
            feet += AboardSums.GripStep(Grips.Step(shoulder, grip, reach), 1f, StepLong);
            feet.z = SailorSums.AlongAboard(feet.z, Hull.length);
            feet = RaftCrossBeams.Away(feet, LowGrip.RoomFromABeam(b, eyesHigh, Stands, share, faces), LowGrip.RoomFromABeam(b, eyesHigh, Stands, share, -faces), grip.z, Hull.Log, Hull.beam, Hull.length);
            lowered = Mathf.Lerp(lowered, lean, 0.15f);
        }
        g.Stands(LowGrip.OnDeck(b, EyesAboard - lowered, side, DeckAhead(feet, turned)));
        var back = Quaternion.Inverse(turned);
        g.Holds(side, back * (grip - feet), back * along, round);
        TestContext.Out?.WriteLine($"{f.name} turned {yaw:0}: the palm {g.PalmOff(side) * 100f:0.0} cm off, feet at {feet.x:0.00} {feet.z:0.00}, lowered {lowered:0.00}, hips at {(feet + turned * g.pose.at[PersonBones.Hips]).z:0.00}");
        return (g, feet);
    }

    [Test]
    public void EveryGrownPersonsPalmIsOnTheRaftsTillerAndTheirHipsOverHerDeck([ValueSource(nameof(Grown))] string who)
    {
        var grip = RaftParts.TillerHeld(Hull);
        Assert.AreEqual(-1.67f, grip.z, 0.005f, "the raft's own tiller");
        var (g, feet) = Takes(Frames[who], grip, Vector3.forward, Grasp.Thick(Grip.Tiller), new Vector3(0.3f, Floor, -1f));
        Assert.Less(g.PalmOff(0), NearEnough);
        Assert.Greater(feet.z + g.pose.at[PersonBones.Hips].z, -Hull.length * 0.5f - 0.02f, "the hips");
    }

    [Test]
    public void ALineThatRunsNowhereYetHangsAndTheHandClosesOnIt([ValueSource(nameof(Grown))] string who)
    {
        var grip = new Vector3(0.05f, 0.42f, 1.75f);
        var hangs = Grips.Runs(grip, grip, Vector3.up);
        Assert.AreEqual(Vector3.up, hangs);
        Assert.AreEqual(Grasp.Kind.Bar, Grasp.Bar(hangs, Grasp.Thick(Grip.Anchor)).kind, "a line is held in the palm, not laid on the wrist");
        var (g, feet) = Takes(Frames[who], grip, hangs, Grasp.Thick(Grip.Anchor), new Vector3(0.45f, Floor, 1.5f));
        Assert.Less(g.PalmOff(0), NearEnough);
        TestContext.Out?.WriteLine($"{who}: toes past the bow {ToesPast(g, feet, 0) * 100f:0} and {ToesPast(g, feet, 1) * 100f:0} cm");
        for (int side = 0; side < 2; side++) Assert.Less(ToesPast(g, feet, side), 0.03f, "no foot in the air past the bow");
    }

    static readonly (string name, Grip grip, Vector3 a, Vector3 b, Vector3 from)[] Lines =
    {
        ("the sheet hauled in", Grip.Sheet, new(0.6f, 0.02f, -1f), new(0.926f, 0.134f, -0.24f), new(0.9f, Floor, -0.4f)),
        ("the anchor's line", Grip.Anchor, new(0f, 0.35f, 1.8f), new(0.03f, -0.55f, 1.83f), new(0.45f, Floor, 1.5f)),
    };

    [Test]
    public void TheHandIsOnTheLineItselfAsTheRaftRollsUnderThem([ValueSource(nameof(Grown))] string who, [Values(0, 1)] int which, [Values(-7f, 0f, 7f)] float rolled, [Values(-4f, 0f, 6f)] float pitched)
    {
        var (name, grip, a, b, from) = Lines[which];
        var f = Frames[who];
        float round = Grasp.Thick(grip), arm = f.ArmLength(0);
        var (g, feet) = Takes(f, Grips.Nearest(a, b, from + Vector3.up * 0.6f), Vector3.zero, round, from);
        var tipped = Quaternion.Euler(pitched, 0f, rolled);
        Vector3 toA = tipped * (a - feet), toB = tipped * (b - feet), shoulder = g.pose.at[PersonBones.UpperArm(0)];
        for (float worked = 0f; worked < Grips.Stroke; worked += 0.05f)
        {
            var at = Grips.HandOf(Grips.Of(grip), toA, toB, shoulder, worked, BodyPose.GripReach(arm, g.PalmAdds(0, round)), BodyPose.ShoulderGives);
            Assert.Less((Grips.Nearest(toA, toB, at) - at).magnitude, 0.01f, $"{name}: on the line, not beside it");
            g.Holds(0, at, toB - toA, round);
            Assert.Less(g.PalmOff(0), BodyPose.ShoulderGives + 0.02f, $"{name}: what the arm lacks, the shoulder gives");
        }
    }

    [Test]
    public void TheyKeepItAsTheyLookAbout([ValueSource(nameof(Grown))] string who, [Values(-90f, -45f, 45f, 90f)] float yaw)
    {
        var (g, _) = Takes(Frames[who], RaftParts.TillerHeld(Hull), Vector3.forward, Grasp.Thick(Grip.Tiller), new Vector3(0.3f, Floor, -1f), yaw);
        Assert.Less(g.PalmOff(0), 0.08f);
    }
}
