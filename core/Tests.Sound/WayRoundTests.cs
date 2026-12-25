using NUnit.Framework;
using UnityEngine;

// What stands between the ears and a sound (WayRound), the clips short sounds go round in (ClipsRound) and a wood left behind (Groves.Leaves), so that nothing heard is cut off in one step.
public class WayRoundTests
{
    static readonly Vector3 Ear = new(0f, 1.6f, 0f), Waves = new(0f, 0.5f, 20f), Hidden = new(0f, 1.325f, 5f);

    static float Behind(float half, float top) => WayRound.Metres(Ear, Waves, Hidden, (a, b) =>
    {
        if (a.z > 5f - 1e-4f || b.z < 5f - 1e-4f) return false;
        var p = Vector3.Lerp(a, b, (5f - a.z) / (b.z - a.z));
        return Mathf.Abs(p.x) < half && p.y < top;
    });

    [Test]
    public void ACrateTakesNextToNothingAndAWallWhatItDid()
    {
        Assert.That(-20f * Mathf.Log10(WayRound.Gain(Behind(0.3f, 1.5f))), Is.InRange(0f, 1.5f), "a crate");
        Assert.That(-20f * Mathf.Log10(WayRound.Gain(Behind(20f, 1.6f))), Is.InRange(0f, 1.5f), "a low wall one hears over");
        Assert.AreEqual(WayRound.Wall, Behind(20f, 9f), 1e-4f);
        Assert.That(-20f * Mathf.Log10(WayRound.Gain(WayRound.Wall)), Is.InRange(11.5f, 13f));
        Assert.AreEqual(1f, WayRound.Gain(0f));
    }

    [Test]
    public void ComingBehindAWallIsNeverAStep([Values(0.004f, 0.0167f, 0.05f)] float dt)
    {
        foreach (var (from, to) in new[] { (0f, WayRound.Wall), (WayRound.Wall, 0f) })
        {
            float round = from, most = 0f;
            int tenth = Mathf.RoundToInt(0.1f / dt);
            var gone = new System.Collections.Generic.List<float>();
            for (float t = 0f; t < 6f; t += dt)
            {
                gone.Add(20f * Mathf.Log10(WayRound.Gain(round)));
                if (gone.Count > tenth) most = Mathf.Max(most, Mathf.Abs(gone[^1] - gone[^(tenth + 1)]));
                round = WayRound.Eased(round, to, dt);
            }
            Assert.Less(most, 7f);
            Assert.AreEqual(to, round, 0.01f);
        }
    }

    [Test]
    public void AShortSoundIsLaidOverNoOtherWhileAClipIsFree()
    {
        var clips = new ClipsRound(new[] { (1f, 2), (3f, 1) });
        var a = clips.Next(0.5, 0.0);
        clips.Begins(a, 0.5);
        var b = clips.Next(0.5, 0.1);
        clips.Begins(b, 0.9);
        var c = clips.Next(0.5, 0.2);
        clips.Begins(c, 0.7);
        Assert.AreNotEqual(a, b);
        Assert.AreEqual((1, 0), c, "the next longer one");
        Assert.AreEqual(0, clips.LaidOver);
        Assert.AreEqual(a, clips.Next(0.5, 0.3), "none free: the one that ends first");
        Assert.AreEqual(1, clips.LaidOver);
        Assert.AreEqual(0, clips.Next(0.5, 1.0).size, "both heard out: a short clip again");
        Assert.AreEqual(1, clips.LaidOver);
    }

    [Test]
    public void AClipWhoseEchoIsStillToComeIsNotFree()
    {
        var clips = new ClipsRound(new[] { (1f, 2) });
        var a = clips.Next(1.0, 0.0);
        clips.Begins(a, 1.0);
        clips.Plays(a, 4.0);
        Assert.AreNotEqual(a, clips.Next(1.0, 2.0));
        Assert.AreNotEqual(a, clips.Next(1.0, 2.0));
        Assert.AreEqual(0, clips.LaidOver);
    }

    [Test]
    public void AWoodLeftBehindDiesAwayAndOneTurnedBackToIsKept()
    {
        var woods = new Groves();
        for (int i = 0; i < 9; i++) woods.Add(Groves.Kind.Palm, new Vector2(30f * i, 0f), 20f);
        var held = new Groves.Heard[Groves.Most];
        woods.Choose(Vector2.zero, held);
        for (int k = 0; k < 200; k++) Groves.Blow(held, _ => 8f, 0.02f);
        float was = held[0].worked;
        Assert.Greater(was, 0.1f);
        Assert.IsTrue(Groves.Leaves(held));
        for (int k = 0; k < 5; k++) Groves.Blow(held, _ => 8f, 0.02f);
        Assert.Greater(held[0].worked, was * 0.5f, "not cut off");
        woods.Choose(Vector2.zero, held);
        Assert.AreEqual(0f, held[0].loud, "wanted again before it was gone");
        Groves.Leaves(held);
        for (int k = 0; k < 400; k++) Groves.Blow(held, _ => 8f, 0.02f);
        Assert.IsFalse(Groves.Leaves(held));
    }
}
