// The sixty-eight moves read from the game's own files and held to the Python they come from (making/moves.py): every bone's turn and where the hands, feet and head are, at three moments of each; the mixing of one into the next with the breath and the sway over them; and the reach that closes what another body's length leaves open.
using System.Collections.Generic;
using System.IO;
using NUnit.Framework;
using UnityEngine;

public class PersonMoveTests
{
    static readonly int[] Checked = { PersonBones.Hand(0), PersonBones.Hand(1), PersonBones.Foot(0), PersonBones.Foot(1), PersonBones.Head, PersonBones.MiddleFinger(1) + 4 };

    [Test]
    public void EveryMoveIsThePythonsWithinHalfADegreeAndFourMillimetres()
    {
        using var r = new BinaryReader(File.OpenRead(PeopleFiles.Python("moves.bin")));
        int n = r.ReadByte();
        Assert.AreEqual(68, n);
        Assert.AreEqual(68, PeopleFiles.Moves.Count);
        float turned = 0f, off = 0f;
        string worst = "", furthest = "";
        for (int i = 0; i < n; i++)
        {
            string name = System.Text.Encoding.ASCII.GetString(r.ReadBytes(r.ReadByte()));
            var move = PeopleFiles.Moves[name];
            var frame = PeopleFiles.Frames[move.child ? "boy" : "man"];
            var pose = new PersonPose(frame);
            var now = new MoveNow();
            for (int k = 0; k < 3; k++)
            {
                float t = r.ReadSingle();
                move.At(t, now);
                for (int b = 0; b < PersonBones.Count; b++)
                {
                    float d = PersonTurns.Between(now.whole[b], PeopleFiles.Q(r)) * Mathf.Rad2Deg;
                    if (d > turned) (turned, worst) = (d, $"{name} {PersonBones.Names[b]} at {t}");
                }
                Assert.Less((PeopleFiles.V(r) - now.hips).magnitude, 0.002f, name + " hips");
                pose.FromWhole(now.whole, now.hips * frame.hip);
                foreach (int b in Checked)
                {
                    float d = (PeopleFiles.V(r) - pose.at[b]).magnitude;
                    if (d > off) (off, furthest) = (d, $"{name} {PersonBones.Names[b]} at {t}");
                }
            }
        }
        TestContext.Out?.WriteLine($"turned most {turned:0.00} degrees ({worst}); furthest off {off * 1000f:0.0} mm ({furthest})");
        Assert.Less(turned, 0.5f, worst);
        Assert.Less(off, 0.004f, furthest);
    }

    [Test]
    public void EveryFileIsUnderFortyKilobytes()
    {
        foreach (var f in Directory.GetFiles(PeopleFiles.Shipped("Moves"), "*.bytes")) Assert.Less(new FileInfo(f).Length, 40 * 1024, f);
    }

    [Test]
    public void ALoopJoinsItselfAndAnyMoveStartsAnywhere()
    {
        MoveNow a = new(), b = new();
        foreach (var m in PeopleFiles.Moves.All)
        {
            if (!m.loops) continue;
            m.At(0f, a);
            m.At(m.seconds - 1e-3f, b);
            for (int i = 0; i < PersonBones.Count; i++) Assert.Less(PersonTurns.Between(a.whole[i], b.whole[i]) * Mathf.Rad2Deg, 16f, $"{m.name} {PersonBones.Names[i]} where it begins again");
            m.At(m.seconds * 3.4f, a);
            m.At(m.seconds * 0.4f, b);
            for (int i = 0; i < PersonBones.Count; i++) Assert.Less(PersonTurns.Between(a.whole[i], b.whole[i]), 0.01f, m.name);
        }
    }

    [Test]
    public void MixingBreathingAndSwayingAreThePythons()
    {
        const float dt = 1f / 60f;
        var plan = new (float at, string name, float fade)[] { (0f, "Stand", 0f), (0.5f, "Greet", 0.35f), (2.2f, "Haul", 0.55f), (4f, "Thanks", 0.4f), (6f, "SitByFire", 0.6f) };
        var player = new MovePlayer();
        var life = new PersonLife(5);
        var frame = PeopleFiles.Frames["man"];
        var pose = new PersonPose(frame);
        int[] bones = { PersonBones.Hips, PersonBones.Hand(0), PersonBones.Hand(1), PersonBones.Foot(0), PersonBones.Foot(1), PersonBones.Shin(0), PersonBones.Head, PersonBones.LowerArm(1) };
        var want = new List<float[]>(PeopleFiles.Lines("actor.txt", "actor", 1));
        Assert.AreEqual(40, want.Count);
        int step = 0;
        float off = 0f;
        for (int i = 0; i < 480; i++)
        {
            float t = (i + 1) * dt, late = 0f;
            while (step < plan.Length && t >= plan[step].at)
            {
                late = t - plan[step].at;
                player.Play(PeopleFiles.Moves[plan[step].name], plan[step].fade, 0f, 1f, late - dt);
                step++;
            }
            player.Step(dt);
            life.Step(dt, PeopleFiles.WayAt(t), PeopleFiles.LoudAt(t));
            pose.FromWhole(player.Now.whole, player.Now.hips * frame.hip);
            life.Lay(pose, player.Move.standsFree);
            if (i % 12 != 0) continue;
            var w = want[i / 12];
            for (int b = 0; b < bones.Length; b++)
            {
                float d = (new Vector3(w[1 + b * 3], w[2 + b * 3], w[3 + b * 3]) - pose.at[bones[b]]).magnitude;
                off = Mathf.Max(off, d);
                Assert.Less(d, 0.005f, $"{PersonBones.Names[bones[b]]} at {t:0.00} in {player.Move.name}");
            }
        }
        TestContext.Out?.WriteLine($"furthest off {off * 1000f:0.0} mm");
    }

    static float Shares(PersonMove.Meeting m, float frame)
    {
        m.Place(frame, out float share);
        return share;
    }

    [Test]
    public void AHandThatMustMeetSomethingMeetsItOnEveryBody()
    {
        var names = File.ReadAllLines(PeopleFiles.Python("reach-moves.txt"));
        var models = new List<string>(PeopleFiles.Frames.Keys);
        using var r = new BinaryReader(File.OpenRead(PeopleFiles.Python("reach.bin")));
        var player = new MovePlayer();
        List<float> before = new(), after = new();
        string worst = "";
        while (r.BaseStream.Position < r.BaseStream.Length)
        {
            string model = models[r.ReadByte()], name = names[r.ReadByte()];
            float t = r.ReadSingle();
            var pose = new PersonPose(PeopleFiles.Frames[model]);
            player = new MovePlayer();
            player.Play(PeopleFiles.Moves[name], 0f, t);
            player.Step(0f);
            pose.FromWhole(player.Now.whole, player.Now.hips * pose.frame.hip).Stoop();
            Vector3 Met(int s)
            {
                PersonMove.Meeting m = null;
                foreach (var x in PeopleFiles.Moves[name].meetings)
                    if (x.hand == s && Shares(x, player.Move.FrameAt(t)) > 0.99f) m = x;
                if (m == null) return Vector3.zero;
                var at = MovePlayer.AnchorAt(pose, m.on, s, out var turn);
                return PersonTurns.Undone(turn) * ((m.palm ? pose.PalmAt(s) : pose.at[PersonBones.Hand(s)]) - at);
            }
            Vector3[] was = { Met(0), Met(1) };
            bool[] meets = { player.Meets(pose, 0, out _, out float left) && left > 0.99f, player.Meets(pose, 1, out _, out float right) && right > 0.99f };
            player.Reach(pose, true, true);
            for (int s = 0; s < 2; s++)
            {
                var want = PeopleFiles.V(r);
                if (!meets[s]) continue;
                before.Add((was[s] - want).magnitude);
                float d = (Met(s) - want).magnitude;
                if (after.Count == 0 || d > Mathf.Max(after.ToArray())) worst = $"{model} {name} at {t:0.00}, hand {s}";
                after.Add(d);
            }
        }
        before.Sort();
        after.Sort();
        TestContext.Out?.WriteLine($"{after.Count} palms; before the reach: middle {before[before.Count / 2] * 100f:0.0} cm, worst {before[^1] * 100f:0.0}; after: middle {after[after.Count / 2] * 100f:0.0} cm, one in twenty over {after[after.Count * 19 / 20] * 100f:0.0}, worst {after[^1] * 100f:0.0} ({worst})");
        Assert.Less(after[after.Count / 2], 0.01f);
        Assert.Less(after[after.Count * 19 / 20], 0.03f);
    }

    [Test]
    public void AMoveShownAgainAtEveryFrameMakesNothingNew()
    {
        MovePlayer kept = new(), fresh;
        var moves = new[] { PeopleFiles.Moves["Stand"], PeopleFiles.Moves["Greet"], PeopleFiles.Moves["Haul"] };
        for (int k = 0; k < 90; k++)
        {
            kept.Only(moves[k % 3], k * 0.05f);
            fresh = new MovePlayer();
            fresh.Only(moves[k % 3], k * 0.05f);
            Assert.AreEqual(fresh.Now.hips, kept.Now.hips);
            CollectionAssert.AreEqual(fresh.Now.whole, kept.Now.whole);
        }
        long was = System.GC.GetAllocatedBytesForCurrentThread();
        for (int k = 0; k < 600; k++) kept.Only(moves[k % 3], k * 0.05f);
        Assert.Less(System.GC.GetAllocatedBytesForCurrentThread() - was, 400);
    }
}
