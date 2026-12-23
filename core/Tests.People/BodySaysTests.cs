// What a body says by itself (docs/design/studies/149-figures/people/alive/README.md, part 4): each row's look, move and gaze, what gives way to what, how long, that a seed says the same on every machine and two people never start as one.
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class BodySaysTests
{
    const float Dt = 1f / 60f;

    sealed class Told
    {
        public readonly BodyKnown known = new();
        public readonly PersonFeelings face = new();
        public readonly BodySays says;

        public Told(int seed = 1) => says = new BodySays(seed);

        public Told For(float seconds)
        {
            for (float t = 0f; t < seconds; t += Dt)
            {
                says.Step(known, Dt, face);
                face.Step(Dt);
            }
            return this;
        }
    }

    [Test]
    public void TheTableIsInItsOwnOrderAndEveryMoveItNamesIsThere()
    {
        Assert.AreEqual(BodySays.Tells, BodySays.Table.Length);
        Assert.AreEqual(BodySays.Tells, System.Enum.GetValues(typeof(BodyTell)).Length);
        for (int i = 0; i < BodySays.Tells; i++)
        {
            var row = BodySays.Table[i];
            Assert.AreEqual(i, (int)row.tell);
            if (i > 0) Assert.Less(row.rank, BodySays.Table[i - 1].rank);
            Assert.LessOrEqual(row.least, row.most);
            if (row.move != null) Assert.IsNotNull(PeopleFiles.Moves[row.move], row.move);
        }
    }

    [Test]
    public void AGreatWaveBracesThemAheadOfItWithTheirEyesOnItAndTheRestGivesWay()
    {
        var t = new Told();
        var crest = new Vector3(3f, 2f, 8f);
        t.known.Is(BodyTell.Cold, 1f);
        t.For(1f);
        Assert.AreEqual("Shiver", t.says.Move);
        t.known.Is(BodyTell.GreatWave, BodyKnown.Wave(2.5f), crest);
        t.For(1f);
        Assert.AreEqual(BodyTell.GreatWave, t.says.First);
        Assert.AreEqual(BodyTell.Cold, t.says.Second);
        Assert.AreEqual("Brace", t.says.Move);
        Assert.AreEqual(crest, t.says.Gaze);
        Assert.Greater(t.face[FaceShape.Afraid], 0.7f);
        Assert.AreEqual(0.45f, t.face[FaceShape.Cold], 0.05f, "the next shows at half");
        t.known.Is(BodyTell.GreatWave, 0f);
        t.For(1.3f);
        Assert.AreEqual("Shiver", t.says.Move, "and once it is past the cold is back");
    }

    [Test]
    public void NothingIsAskedOfAHandThatHoldsSomething()
    {
        var t = new Told();
        t.known.Is(BodyTell.Cold, 1f);
        t.known.leftFree = false;
        t.For(1f);
        Assert.IsNull(t.says.Move);
        Assert.Greater(t.face[FaceShape.Cold], 0.6f);
        float most = 0f;
        for (int i = 0; i < 30; i++)
        {
            t.For(Dt * 0.5f);
            most = Mathf.Max(most, Mathf.Abs(t.says.Tremble));
        }
        Assert.Greater(most, 0.01f, "only the small shake");
    }

    [Test]
    public void LandIsASurpriseThenASmileAndHauledRopeShowsOnThePullOnly()
    {
        var t = new Told();
        t.known.Is(BodyTell.LandInSight, 1f, new Vector3(0f, 2f, 900f));
        t.For(0.8f);
        Assert.Greater(t.face[FaceShape.Surprise], 0.5f);
        t.For(2.5f);
        Assert.Less(t.face[FaceShape.Surprise], 0.05f);
        Assert.Greater(t.face[FaceShape.Smile], 0.6f);
        var h = new Told();
        float pull = 0f, reach = 1f;
        for (int i = 0; i < 600; i++)
        {
            float u = i * Dt % 2f;
            h.known.Is(BodyTell.Hauling, u < 1f ? 1f : 0f);
            h.For(Dt * 0.5f);
            if (i > 120 && Mathf.Abs(u - 0.9f) < 0.01f) pull = h.face[FaceShape.Effort];
            if (i > 120 && Mathf.Abs(u - 1.8f) < 0.01f) reach = h.face[FaceShape.Effort];
        }
        Assert.Greater(pull, 0.8f);
        Assert.Less(reach, 0.1f);
    }

    [Test]
    public void OutOfBreathTheyBendOverOnceAndSomeoneAsleepDozesOnlySeated()
    {
        var t = new Told();
        t.known.Is(BodyTell.OutOfBreath, 1f);
        t.For(1f);
        Assert.AreEqual("Winded", t.says.Move);
        t.For(5f);
        Assert.IsNull(t.says.Move);
        Assert.Greater(t.face[FaceShape.Tired], 0.5f);
        var s = new Told();
        s.known.Is(BodyTell.Asleep, 1f);
        s.For(1f);
        Assert.IsNull(s.says.Move);
        s.known.seated = true;
        s.For(1f);
        Assert.AreEqual("Doze", s.says.Move);
    }

    [Test]
    public void ASeedSaysTheSameEverywhereAndTwoNeverStartAsOne()
    {
        static List<float> Starts(int seed)
        {
            var at = new List<float>();
            var t = new Told(seed);
            string was = null;
            for (int i = 0; i < 3000; i++)
            {
                t.known.Is(BodyTell.GreatWave, i % 600 < 200 ? 1f : 0f);
                t.For(Dt * 0.5f);
                if (t.says.Move != was) at.Add(i * Dt);
                was = t.says.Move;
            }
            return at;
        }
        CollectionAssert.AreEqual(Starts(7), Starts(7));
        CollectionAssert.AreNotEqual(Starts(7), Starts(8));
        Assert.AreEqual(10, Starts(7).Count, "five waves braced for and let go");
    }

    [Test]
    public void WhoSpeaksIsLookedAtAndLetGoAfterTwoToFourSeconds()
    {
        for (int seed = 0; seed < 20; seed++)
        {
            var t = new Told(seed);
            t.known.Is(BodyTell.SomeoneSpeaks, BodyKnown.Heard(6f, 0.4f), new Vector3(2f, 1.6f, 1f));
            t.For(0.5f);
            Assert.IsNotNull(t.says.Gaze);
            t.known.Is(BodyTell.SomeoneSpeaks, BodyKnown.Heard(6f, 0f));
            t.For(1.8f);
            Assert.IsNotNull(t.says.Gaze);
            t.For(2.4f);
            Assert.IsNull(t.says.Gaze);
        }
        Assert.AreEqual(0f, BodyKnown.Heard(15f, 1f));
    }

    [Test]
    public void TwoLooksMixEaseInAndEaseOut()
    {
        foreach (var a in PersonFace.Feelings)
            foreach (var b in PersonFace.Feelings)
            {
                if (a == b) continue;
                var f = new PersonFeelings();
                float jump = 0f, was = 0f;
                for (int i = 0; i < 240; i++)
                {
                    f.Feel(a, 0.7f, b, 0.4f);
                    f.Step(Dt);
                    jump = Mathf.Max(jump, f[a] - was);
                    was = f[a];
                }
                Assert.AreEqual(0.7f, f[a], 0.03f, a.ToString());
                Assert.AreEqual(0.4f, f[b], 0.03f, b.ToString());
                Assert.Less(jump, 0.15f, a + " comes softly");
                for (int i = 0; i < 300; i++) f.Step(Dt);
                Assert.Less(f[a], 0.01f);
            }
    }
}
