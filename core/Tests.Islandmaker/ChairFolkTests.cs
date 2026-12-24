// The chair in the Light as it is seen (-the-chair, brief 373): the shipped people of the hollow read, the old one's bones at each moment of a day played by the rules: the face goes up and the lids shut in the Light and the palms turn up, the hand held out is toward whoever is near, the hand on the sleeve is on it, nobody's feet or hands are thrown about from one frame to the next; the hands of whoever carries are on the chair's rails and within reach of their shoulders; the last seat has room for the chair before it.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class ChairFolkTests
{
    const float Dt = 1f / 30f;

    static string Root
    {
        get
        {
            var at = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
            while (!File.Exists(Path.Combine(at.FullName, "core/Boat.Core.sln"))) at = at.Parent;
            return at.FullName;
        }
    }

    static string Folder => Path.Combine(Root, "unity/Assets/Resources/HollowFolk");

    static readonly Lazy<(PeopleRows rows, PersonActing acting, Dictionary<string, PersonFrame> frames)> shipped = new(() =>
    {
        var moves = new PersonMoves();
        foreach (string f in Directory.GetFiles(Path.Combine(Root, "unity/Assets/Boat/People/Moves"), "*.bytes")) moves.Add(Path.GetFileNameWithoutExtension(f), File.ReadAllBytes(f));
        return (new PeopleRows(File.ReadAllText(Path.Combine(Folder, "people.txt")), ""), new PersonActing(moves), PersonFrame.Read(File.ReadAllText(Path.Combine(Folder, "bodies.txt"))));
    });

    static ChairFolk Folk() => new(shipped.Value.rows, shipped.Value.frames, shipped.Value.acting);

    static readonly HollowSolid hall = new();

    static ChairKeeping Kept() => new(0) { ground = at => hall.Ground(at.x, at.z, at.y + 0.7f) };

    static Vector3 World(LiveBody b, Vector3 own) => b.Now.at + b.Now.Turned * own;

    static ChairKeeping InTheLight(ChairFolk folk, ChairOne you, float seconds, float faces)
    {
        var k = Kept();
        k.chair.Down(-6f, 22.4f, faces);
        for (float t = seconds - 9f; t < seconds; t += Dt)
        {
            k.Step(Dt, 0, t, new[] { you });
            folk.Step(Dt, t, k, new[] { you });
        }
        return k;
    }

    [Test]
    public void EverybodyOfTheCrowdHasTheirShapes()
    {
        var folk = Folk();
        foreach (var p in folk.people) Assert.IsTrue(File.Exists(Path.Combine(Folder, p.row.model + ".bytes")), p.row.model);
        foreach (string near in new[] { "hollow-elder", "hollow-lake-hand", "hollow-child" })
        {
            var shape = new PersonShape(near, File.ReadAllBytes(Path.Combine(Folder, "near-" + near + ".bytes")));
            foreach (string face in new[] { "Blink", "Smile", "Laugh", "SayAh", "LookLeft" }) Assert.IsTrue(shape.shapes.ContainsKey(face), $"{near} has no {face}");
        }
        foreach (var a in ChairFolk.Every()) Assert.IsNotNull(a);
    }

    [Test]
    public void InTheLightTheFaceIsUpTheLidsAreShutAndThePalmsAreOpen()
    {
        var folk = Folk();
        var you = new ChairOne { who = 0, at = new Vector3(-6f, 3f, 19.8f) };
        var k = InTheLight(folk, you, 150f, Mathf.PI);
        Assert.AreEqual(ChairMood.Basks, k.chair.mood);
        var b = folk.old.live;
        var ahead = b.pose.whole[PersonBones.Head] * Vector3.forward;
        Assert.Greater(ahead.y, 0.35f, "the face goes up");
        Assert.Greater(b.face[(int)FaceShape.Blink], 0.9f, "the lids are shut");
        for (int s = 0; s < 2; s++) Assert.Greater(b.pose.PalmFacing(s).y, 0.6f, "a palm turned up");
        Assert.Greater(World(b, b.pose.PalmAt(1)).y, b.Now.at.y + 0.5f);
    }

    [Test]
    public void ByTheQuayTheyHoldOutAHandTowardWhoeverIsNear([Values(-0.7f, 0f, 0.7f)] float aside)
    {
        var folk = Folk();
        var k = Kept();
        float a = ChairKeeping.QuayFaces + aside;
        var you = new ChairOne { who = 0, at = new Vector3(ChairKeeping.QuayX + Mathf.Sin(a) * 2f, 1.6f, ChairKeeping.QuayZ + Mathf.Cos(a) * 2f) };
        void Runs(float s, params ChairOne[] crew)
        {
            for (float t = 0f; t < s; t += Dt)
            {
                k.Step(Dt, 0, t, crew);
                folk.Step(Dt, t, k, crew);
            }
        }
        Runs(3f);
        var b = folk.old.live;
        float Nearest() => Mathf.Min((World(b, b.pose.PalmAt(0)) - you.at - Vector3.up).magnitude, (World(b, b.pose.PalmAt(1)) - you.at - Vector3.up).magnitude);
        float before = Nearest();
        Runs(3f, you);
        Assert.Less(Nearest(), before - 0.2f);
    }

    [Test]
    public void TheHandIsOnTheSleeveAndTheCarriersHandsAreOnTheChair()
    {
        var folk = Folk();
        var k = Kept();
        var one = new ChairOne { who = 0, at = new Vector3(-32.6f, 1.6f, 28f), yaw = 1.75f };
        float t = 0f;
        void Runs(float s, float goes)
        {
            for (float u = 0f; u < s; u += Dt, t += Dt)
            {
                one.at.x += goes * Dt;
                k.Step(Dt, 0, t, new[] { one });
                folk.Step(Dt, t, k, new[] { one });
            }
        }
        Assert.AreEqual(ChairHand.Arm, k.Closes(one));
        Runs(3f, 0f);
        k.Opens(0);
        Assert.AreEqual(ChairHand.Chair, k.Closes(one));
        one.yaw = Mathf.PI / 2f;
        Runs(6f, HollowChair.CarryPace * 0.9f);
        Assert.IsTrue(k.chair.holds && k.chair.carried);
        var b = folk.old.live;
        Assert.Less((World(b, b.pose.PalmAt(0)) - (one.at + new Vector3(0f, ChairBody.SleeveHigh, -0.27f))).magnitude, 0.45f, "their hand is on the sleeve");
        for (int h = 0; h < 2; h++)
        {
            var g = folk.chair.Grip(k, 0, h).Value;
            var shoulder = one.at + new Vector3(0f, 1.4f, h == 0 ? 0.18f : -0.18f);
            Assert.Less((g.on - shoulder).magnitude, 0.78f, $"hand {h} reaches the rail");
            Assert.Less(Mathf.Abs(g.on.z - shoulder.z), 0.25f, "and is on its own side");
        }
        Assert.IsNull(folk.chair.Grip(k, 1, 0));
    }

    [Test]
    public void NothingOfTheOldOneJumpsFromOneFrameToTheNext()
    {
        var folk = Folk();
        var k = Kept();
        var you = new ChairOne { who = 0, at = new Vector3(-32.6f, 1.6f, 28f), yaw = 1.75f };
        var b = folk.old.live;
        Vector3 left = default, right = default, head = default;
        float worst = 0f, worstAt = 0f;
        for (float t = 0f; t < 60f; t += Dt)
        {
            if (Mathf.Abs(t - 4f) < Dt * 0.5f) k.Closes(you);
            if (Mathf.Abs(t - 5f) < Dt * 0.5f) k.Opens(0);
            if (Mathf.Abs(t - 9f) < Dt * 0.5f) k.Closes(you);
            if (t > 9f && t < 30f && k.chair.holds) (you.yaw, you.at.x) = (Mathf.PI / 2f, you.at.x + 0.9f * Dt);
            if (Mathf.Abs(t - 30f) < Dt * 0.5f) k.Opens(0);
            k.Step(Dt, 0, t, new[] { you });
            folk.Step(Dt, t, k, new[] { you });
            Vector3 l = World(b, b.pose.PalmAt(0)), r = World(b, b.pose.PalmAt(1)), h = World(b, b.pose.EyesAt);
            float most = Mathf.Max((l - left).magnitude, Mathf.Max((r - right).magnitude, (h - head).magnitude)) / Dt;
            if (t > 0.5f && most > worst) (worst, worstAt) = (most, t);
            (left, right, head) = (l, r, h);
        }
        TestContext.Out?.WriteLine($"the quickest: {worst:0.0} m/s at {worstAt:0.0} s");
        Assert.Less(worst, 6f, $"at {worstAt} s");
    }

    [Test]
    public void TheChairStandsBeforeTheLastSeatAndIsInTheLight()
    {
        var (at, turn) = ChairShapes.SeatStands;
        var by = Quaternion.Euler(0f, turn, 0f);
        var chair = ChairShapes.Chair().SelectMany(s => s.vertices).ToArray();
        var stone = ChairShapes.LastSeat().SelectMany(s => s.vertices).Select(v => by * v + at).Where(v => v.y < HollowChair.Floor + 1.05f).ToArray();
        var seat = Quaternion.Euler(0f, HollowChair.SeatFaces * Mathf.Rad2Deg, 0f);
        foreach (var v in chair)
        {
            var p = seat * v + new Vector3(HollowChair.SeatX, HollowChair.Floor, HollowChair.SeatZ);
            foreach (var q in stone) Assert.Greater((p - q).magnitude, 0.02f);
        }
        Assert.AreEqual(0.45f, ChairShapes.Chair().Where(s => s.look.EndsWith("rust")).SelectMany(s => s.vertices).Max(v => v.y), 1e-3f, "one sits on its cushion");
        foreach (var s in ChairShapes.Chair().Concat(ChairShapes.LastSeat()).Concat(ChairShapes.Line((_, _) => 3f)))
        {
            Assert.AreEqual(s.vertices.Count, s.normals.Count);
            Assert.That(s.normals.Select(n => n.magnitude), Has.All.EqualTo(1f).Within(1e-3f), s.look);
            Assert.That(s.triangles, Has.All.LessThan(s.vertices.Count));
        }
    }
}
