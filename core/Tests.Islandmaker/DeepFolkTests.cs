using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// The people of the city under the sea in the game (DeepFolk, brief 361), on a small cast made by hand: by day at their work, by night in their beds, and never put elsewhere while one looks.
public class DeepFolkTests
{
    static readonly string[] Acts = { DeepFolk.Still, DeepFolk.Asleep, DeepFolk.Greeting, DeepFolk.Swimming, DeepFolk.Bell, DeepFolk.Load, "taking it badly", "shouting, arms flung", "shouting, pointing at it", "leading by the wrist" };

    static DeepPerson One(int number, Vector3 at) => new() { number = number, day = new DeepLying { at = at } };

    static DeepFolk Town(out DeepCast cast, params DeepPerson[] souls)
    {
        cast = new DeepCast { souls = souls, carried = new DeepPerson[0], playing = new DeepPerson[0], walking = new DeepPerson[0], feeder = One(90, Vector3.zero), driver = One(91, Vector3.zero), helper = One(92, Vector3.zero), bows = new DeepBow[0], pens = new Vector4[0] };
        var build = new DeepFolkKept.Build { name = "one", height = 1.7f, eyeHigh = 1.6f, clips = Acts.Select((a, i) => new DeepFolkKept.Clip { act = a, row = i * 2, frames = 2, loops = true, seconds = 1f }).ToArray(), rows = Acts.Length * 2 };
        build.bones = new ushort[build.rows * 27 * 8];
        return new DeepFolk(new DeepFolkKept { bones = 27, builds = new[] { build }, cast = cast }, new DeepSolid { lines = new Vector3[0][] });
    }

    static readonly Vector3 Far = new(0f, 0f, -20f), Toward = Vector3.forward;

    [Test]
    public void OneGoesToBedOnlyWhileNobodyLooks()
    {
        var p = One(0, Vector3.zero);
        (p.hasBed, p.bed) = (true, new DeepLying { at = new Vector3(3f, 0f, 0f), tilt = -1.4f });
        var folk = Town(out _, p);
        folk.Goes(0f, 0.1f, 0f, Far, Toward);
        folk.Goes(1f, 0.1f, 0.9f, Far, Toward);
        Assert.That(p.asleep, Is.False);
        folk.Goes(2f, 0.1f, 0.9f, Far, -Toward);
        Assert.That(p.asleep, Is.True);
        Assert.That(p.now.at, Is.EqualTo(p.bed.at));
        folk.Goes(3f, 0.1f, 0f, Far, -Toward);
        Assert.That(p.asleep, Is.False);
        Assert.That(p.now.at, Is.EqualTo(p.day.at));
    }

    [Test]
    public void OneWhoIsComeNearIsGladGreetsAndTurns()
    {
        var p = One(0, Vector3.zero);
        var folk = Town(out _, p);
        var eye = new Vector3(1.5f, 1f, 0f);
        for (int i = 0; i < 60; i++) folk.Goes(i * 0.1f, 0.1f, 0f, eye, Vector3.left);
        Assert.That(folk.Met, Is.SameAs(p));
        Assert.That(p.feels, Is.EqualTo(DeepFeeling.Glad));
        Assert.That(Acts[p.act], Is.EqualTo(DeepFolk.Greeting));
        Assert.That(p.now.yaw, Is.EqualTo(Mathf.PI * 0.5f).Within(0.05f));
        folk.Goes(7f, 0.1f, 0f, Far, Toward);
        Assert.That(Acts[p.act], Is.EqualTo(DeepFolk.Still));
    }

    [Test]
    public void TheTwoWhoQuarrelShoutByTurns()
    {
        DeepPerson a = One(0, Vector3.zero), b = One(1, Vector3.right * 2f);
        (a.pose, b.pose) = (DeepPose.QuarrelsGrower, DeepPose.QuarrelsHerder);
        var folk = Town(out _, a, b);
        folk.Goes(1f, 0.1f, 0f, Far, Toward);
        Assert.That((Acts[a.act], Acts[b.act]), Is.EqualTo(("shouting, pointing at it", "taking it badly")));
        folk.Goes(5f, 0.1f, 0f, Far, Toward);
        Assert.That((Acts[a.act], Acts[b.act]), Is.EqualTo(("taking it badly", "shouting, arms flung")));
    }

    [Test]
    public void AnErrandIsBroughtThereAndTheBearerSwimsHome()
    {
        var p = One(0, Vector3.zero);
        (p.hasErrand, p.thing, p.errand) = (true, "jar", new DeepErrand { from = Vector3.zero, to = new Vector3(8.5f, 0f, 0f), long_ = 8.5f });
        var folk = Town(out _, p);
        var acts = new List<string>();
        for (float t = 0f; t < 25f; t += 0.25f)
        {
            folk.Goes(t, 0.25f, 0f, Far, Toward);
            if (acts.LastOrDefault() != Acts[p.act]) acts.Add(Acts[p.act]);
        }
        Assert.That(acts, Is.EqualTo(new[] { DeepFolk.Load, DeepFolk.Bell, DeepFolk.Greeting, DeepFolk.Swimming, DeepFolk.Still }));
    }

    [Test]
    public void TheHerdIsDrivenOutInTheMorningAndHomeBeforeNoon()
    {
        Assert.That(DeepFolk.Herded(-0.9f, out _, out _, out float night), Is.False);
        Assert.That(night, Is.EqualTo(0f));
        Assert.That(DeepFolk.Herded(-0.7f, out _, out var on, out float out_), Is.True);
        Assert.That(out_, Is.EqualTo(1f));
        Assert.That(on.x, Is.LessThan(0f));
        Assert.That(DeepFolk.Herded(-0.2f, out _, out var home, out _), Is.True);
        Assert.That(home.x, Is.GreaterThan(0f));
        DeepFolk.Herded(0f, out _, out _, out float noon);
        Assert.That(noon, Is.EqualTo(0f));
    }

    [Test]
    public void TheHandThatComesTakesOneByTheWrist()
    {
        var folk = Town(out var cast);
        var solid = new DeepSolid { lines = new Vector3[0][], homes = new DeepSolid.House[0], bells = new[] { new DeepAir { at = Vector3.right * 500f, wide = 2f, high = 3f } }, rock = Enumerable.Repeat((sbyte)120, 8).ToArray(), nx = 2, ny = 2, nz = 2, cell = 100f, far = new byte[] { 9 }, ax = 1, ay = 1, az = 1, airCell = 100f, edge = new float[1] };
        var hand = new DeepRescue(solid, new Vector3(50f, 50f, 50f), 0f);
        for (int i = 0; i < 30; i++)
        {
            hand.Step(0.1f);
            folk.Helps(hand, 0.1f);
        }
        Assert.That(Acts[cast.helper.act], Is.EqualTo("leading by the wrist"));
        Assert.That(Vector3.Distance(cast.helper.now.at, hand.eye), Is.LessThan(1.2f));
    }
}
