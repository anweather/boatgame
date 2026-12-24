// The people of the third note as the game would show them (brief 390), on a cast made by hand: the child before one who sings looks at them, swims to the net when it has laughed and never leaps; the hauler keeps his call's time; the hand leaves the door when the note is in; who sleeps is not there and lets no net hang; the light on their skin runs with the beat, and the town lights only near; those who would stand in the same place are away; the three shapes are whole.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class ThirdFolkTests
{
    const float Dt = 1f / 30f;
    static readonly string[] Acts = { DeepFolk.Still, DeepFolk.Greeting, ThirdFolk.Hauling, ThirdFolk.AtTheDoor, ThirdFolk.Leaning, ThirdFolk.Glad, ThirdFolk.Listening, ThirdFolk.Darting, DeepFolk.Asleep };

    sealed class Played
    {
        public readonly ThirdKeeping kept = new(100.0, 1, false);
        public readonly DeepFolk folk;
        public readonly DeepCast cast;
        public readonly ThirdHum hum = new();
        public Vector3 eye = ThirdKeeping.Begins;
        public float ratio;
        public float? town;
        double clock = 100.0;

        public Played(params DeepPerson[] souls)
        {
            static DeepPerson One(int n) => new() { number = n };
            cast = new DeepCast { souls = souls, carried = new DeepPerson[0], playing = new DeepPerson[0], walking = new DeepPerson[0], feeder = One(90), driver = One(91), helper = One(92), bows = new DeepBow[0], pens = new Vector4[0], third = Enumerable.Range(93, 4).Select(One).ToArray() };
            var build = new DeepFolkKept.Build { name = "one", height = 1.7f, eyeHigh = 1.6f, clips = Acts.Select((a, i) => new DeepFolkKept.Clip { act = a, row = i * 2, frames = 2, loops = true, held = true, seconds = 3.4f }).ToArray(), rows = Acts.Length * 2 };
            build.bones = new ushort[build.rows * 27 * 8];
            var people = new DeepFolkKept { bones = 27, builds = new[] { build }, cast = cast };
            folk = new DeepFolk(people, new DeepSolid { lines = new Vector3[0][] }) { third = new ThirdFolk(people, kept) };
        }

        public void Goes(float seconds, bool night = false)
        {
            for (float t = 0f; t < seconds; t += Dt)
            {
                clock += Dt;
                hum.Step(Dt, clock, ratio > 0f, 1, true, true, ratio > 0f ? ThirdNote.LookFor(ratio) : 0f, r => kept.Drawn(0, r));
                kept.Step(Dt, clock, 1, night, town, true, new List<ThirdOne> { new() { who = 0, at = eye, ratio = hum.ratio, loud = hum.loud, since = hum.since, pace = 1f } });
                folk.Goes((float)clock, Dt, 0f, eye, Vector3.forward);
            }
        }

        public DeepPerson Of(int i) => cast.third[i];
        public string Act(int i) => Acts[Of(i).act];
    }

    [Test]
    public void TheChildLooksAtWhoeverSingsAndSwimsToTheNetWithoutALeap()
    {
        var p = new Played();
        p.Goes(1f);
        var child = p.Of(ThirdKeeping.Child);
        Assert.That(child.now.yaw, Is.EqualTo(Mathf.Atan2(1.15f, 1.08f)).Within(0.3f));
        Assert.That(DeepFolkTold.Holds(new DeepFolkKept.Build { clips = Acts.Select(_ => new DeepFolkKept.Clip { held = true }).ToArray() }, child), Is.False);
        p.ratio = 1.5f;
        p.Goes(1f);
        Assert.That((p.Act(ThirdKeeping.Child), child.beats.y > 0.3f), Is.EqualTo((ThirdFolk.Listening, true)));
        float leaps = 0f;
        var was = child.now.at + Vector3.up;
        bool laughed = false, swam = false;
        for (float t = 0f; t < 9f; t += Dt)
        {
            p.ratio = laughed ? 0f : 1.5f;
            p.Goes(Dt * 0.9f);
            laughed |= p.Act(ThirdKeeping.Child) == ThirdFolk.Glad && child.beats.z > 0.5f;
            swam |= p.Act(ThirdKeeping.Child) == ThirdFolk.Darting;
            if (p.kept.State(ThirdKeeping.Child) == ThirdState.Asks && child.now.tilt == 0f && !p.kept.ChildSwims) leaps = Mathf.Max(leaps, Vector3.Distance(child.now.at + Vector3.up, was));
            was = child.now.at + Vector3.up;
        }
        Assert.That((laughed, swam), Is.EqualTo((true, true)));
        Assert.That(leaps, Is.LessThan(0.75f));
        Assert.That(Vector3.Distance(child.now.at + Vector3.up * 1.7f * ThirdFolk.Eyes, ThirdKeeping.Stations[1]), Is.LessThan(0.2f));
    }

    [Test]
    public void TheHaulerKeepsHisTimeAndTheNetHangsFromHisHands()
    {
        var p = new Played();
        p.Goes(5f);
        Assert.That(p.Act(ThirdKeeping.Net), Is.EqualTo(ThirdFolk.Hauling));
        Assert.That(p.Of(ThirdKeeping.Net).time, Is.EqualTo(p.kept.Pull.t).Within(2f * Dt));
    }

    [Test]
    public void TheHandLeavesTheDoorWhenTheNoteIsIn()
    {
        var p = new Played { eye = ThirdKeeping.AloneAt + new Vector3(1.3f, 0f, 1f) };
        p.Goes(1f);
        Assert.That(p.Act(ThirdKeeping.Alone), Is.EqualTo(ThirdFolk.AtTheDoor));
        p.ratio = 2.5f;
        p.Goes(6f);
        var alone = p.Of(ThirdKeeping.Alone);
        Assert.That((p.Act(ThirdKeeping.Alone), alone.beats.z > 0.3f), Is.EqualTo((DeepFolk.Greeting, true)));
        Assert.That(Mathf.Abs(Mathf.DeltaAngle(alone.now.yaw * Mathf.Rad2Deg, Mathf.Atan2(1.3f, 1f) * Mathf.Rad2Deg)), Is.LessThan(15f));
        var stays = new Played { eye = p.eye };
        for (int i = 0; i < 20; i++) stays.Goes(1f);
        Assert.That(stays.kept.State(ThirdKeeping.Alone), Is.EqualTo(ThirdState.Asks));
    }

    [Test]
    public void WhoSleepsIsNotThere()
    {
        var p = new Played { eye = new Vector3(60f, -20f, 40f) };
        p.Goes(1f, true);
        Assert.That(p.folk.about.Intersect(p.cast.third), Is.Empty);
        p.Goes(1f);
        Assert.That(p.folk.about.Intersect(p.cast.third).Count(), Is.EqualTo(3));
    }

    [Test]
    public void WhoWouldStandThereIsAwayAndTheTownLightsOnlyNear()
    {
        DeepPerson At(int n, Vector3 at) => new() { number = n, day = new DeepLying { at = at } };
        var p = new Played(At(0, ThirdKeeping.AloneAt - Vector3.up), At(1, ThirdKeeping.Begins + Vector3.right * 5f), At(2, ThirdKeeping.Begins + Vector3.right * 30f)) { town = ReefChord.GapFrom + 1f, ratio = 2.5f };
        p.Goes(4f);
        Assert.That(p.cast.souls.Select(s => s.away), Is.EqualTo(new[] { true, false, false }));
        Assert.That(p.folk.about, Has.No.Member(p.cast.souls[0]));
        Assert.That((p.cast.souls[1].Beats, p.cast.souls[2].Beats), Is.EqualTo((true, false)));
        p.town = null;
        p.ratio = 0f;
        p.Goes(6f);
        Assert.That(p.cast.souls[1].Beats, Is.False);
    }

    [Test]
    public void ItsThreeShapesAreWhole()
    {
        foreach (var (name, near, _, _) in ThirdShapes.All())
        {
            Assert.That(near.faces.Count, Is.GreaterThan(0).And.LessThan(3 * 6000), name);
            Assert.That(near.faces.All(f => f >= 0 && f < near.at.Count), name);
            Assert.That(near.at.All(v => float.IsFinite(v.x + v.y + v.z)) && near.out_.All(v => Mathf.Abs(v.magnitude - 1f) < 0.01f), name);
            Assert.That(DeepShapes.All().Any(s => s.name == name), Is.False, name);
        }
    }
}
