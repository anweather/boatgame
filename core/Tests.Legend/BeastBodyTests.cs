// The dinosaurs' bodies and what they do (#1634): as big as said, whole and shut, nothing of them under the ground standing, drinking or lying; a foot that is down does not slide in the drawn body either; the neck answers a step half a second after it, and the tail later still; a calf keeps under its mother and never goes back; nothing jumps between one frame and the next in a whole day.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class BeastBodyTests
{
    static readonly Trail Straight = new(Enumerable.Range(0, 200).Select(k => new Vector2(0f, k * 2f)).ToList());

    static (Vector3[] points, LongNeckActs acts) LongNeck(LongNeckAt a, BeastLook look = BeastLook.LongNeckMiddle, double world = 40.0, bool calf = false)
    {
        var acts = new LongNeckActs(calf);
        acts.Act(a, world, 2f, calf ? LongNeckGaits.Calf : Gait.LongNeck, LongNecks.TurnOver, 0.3f, calf ? LongNeckBody.CalfSize : 1f, _ => 0f, _ => a.heading);
        return (Carried(BeastLooks.Shape(look), r => acts.pose.Write(r, 0)), acts);
    }

    static Vector3[] Carried(BeastMesh mesh, System.Action<Matrix4x4[]> write)
    {
        var rows = new Matrix4x4[64];
        write(rows);
        Vector3[] points = new Vector3[mesh.verts.Count], facing = new Vector3[mesh.verts.Count];
        mesh.Carried(rows, 0, points, facing);
        return points;
    }

    static LongNeckAt Stands(float neck, LongNeckDoing doing, float lying = 0f) => new() { heading = Vector2.up, neck = neck, doing = doing, lying = lying, since = 900f, until = 900f };

    static LongNeckAt Walks(float gone) => new() { heading = Vector2.up, neck = LongNecks.NeckWalking, doing = LongNeckDoing.Walking, gone = gone, at = Straight.At(gone), trail = Straight };

    [Test]
    public void TheyAreAsBigAsSaid()
    {
        var (up, _) = LongNeck(Stands(LongNecks.NeckBrowsing, LongNeckDoing.Browsing));
        Assert.AreEqual(LongNeckBody.HighestHead, up.Max(p => p.y), 2.5f, "its head over the trees");
        var (walks, _) = LongNeck(Walks(60f));
        Assert.AreEqual(40f, walks.Max(p => p.z) - walks.Min(p => p.z), 3.5f);
        var (calf, _) = LongNeck(Stands(LongNecks.NeckWalking, LongNeckDoing.Browsing), BeastLook.CalfMiddle, 40.0, true);
        Assert.Less(calf.Max(p => p.y), 7f);
        var raptor = new RaptorActs();
        raptor.Act(new RaptorActs.Now { heading = Vector2.up, sinceClick = 9f }, 40.0, 3, Gait.RaptorTrot, 1.2f, DinosaurShow.RaptorSize, _ => 0f);
        var bird = Carried(BeastLooks.Shape(BeastLook.RaptorMiddle), r => raptor.pose.Write(r, 0));
        Assert.AreEqual(1.65f, bird.Max(p => p.y), 0.2f);
        Assert.AreEqual(3.3f, bird.Max(p => p.z) - bird.Min(p => p.z), 0.35f);
    }

    [Test]
    public void NothingOfThemIsUnderTheGround()
    {
        foreach (var (name, a) in new[] { ("browsing", Stands(0.9f, LongNeckDoing.Browsing)), ("drinking", Stands(LongNecks.NeckDrinking, LongNeckDoing.Drinking)), ("lying", Stands(LongNecks.NeckLying, LongNeckDoing.Lying, 1f)), ("walking", Walks(61f)), ("walking on", Walks(63.4f)) })
        {
            var (points, _) = LongNeck(a);
            Assert.Greater(points.Min(p => p.y), -0.55f, name);
        }
        var (drinks, acts) = LongNeck(Stands(LongNecks.NeckDrinking, LongNeckDoing.Drinking));
        Assert.AreEqual(0f, acts.pose.Mouth.y, 0.45f, "its mouth is at the water");
        Assert.Less(Mathf.Abs(drinks.Min(p => p.y)), 0.55f);
    }

    [Test]
    public void EveryShapeIsWholeAndEveryCornerIsCarried()
    {
        foreach (var look in BeastLooks.All)
        {
            var m = BeastLooks.Shape(look);
            Assert.Greater(m.Tris, 80, look.ToString());
            Assert.IsTrue(m.verts.Count == m.normals.Count && m.verts.Count == m.colours.Count && m.verts.Count == m.marks.Count && m.verts.Count == m.bones.Count && m.verts.Count == m.weights.Count, look.ToString());
            Assert.IsTrue(m.tris.All(t => t >= 0 && t < m.verts.Count), look.ToString());
            Assert.IsTrue(m.weights.All(w => Mathf.Abs(w.x + w.y + w.z + w.w - 1f) < 1e-3f), look + ": a corner's shares are one whole");
            Assert.IsTrue(m.bones.All(b => Mathf.Max(b.x, Mathf.Max(b.y, Mathf.Max(b.z, b.w))) < BeastLooks.Bones(look)), look + ": no bone it has not got");
            Assert.IsTrue(m.verts.All(v => !float.IsNaN(v.x + v.y + v.z)) && m.normals.All(n => Mathf.Abs(n.magnitude - 1f) < 0.02f), look.ToString());
        }
    }

    [Test]
    public void ADrawnFootThatIsDownDoesNotSlide()
    {
        var acts = new LongNeckActs(false);
        var last = new Vector3[4];
        var wasDown = new bool[4];
        for (float gone = 40f; gone < 60f; gone += 0.05f)
        {
            acts.Act(Walks(gone), 40.0 + gone / 2.0, 2f, Gait.LongNeck, LongNecks.TurnOver, 0.3f, 1f, _ => 0f, _ => Vector2.up);
            for (int f = 0; f < 4; f++)
            {
                bool down = Gait.LongNeck.At(f, gone, Straight, LongNecks.TurnOver).down;
                var at = acts.pose.stands.Put(acts.pose.foot[f]);
                at.y = 0f;
                if (down && wasDown[f]) Assert.AreEqual(0f, (at - last[f]).magnitude, 2e-3f, $"foot {f} slides at {gone}");
                last[f] = at;
                wasDown[f] = down;
            }
        }
    }

    [Test]
    public void TheNeckAnswersAStepHalfASecondLater()
    {
        var acts = new LongNeckActs(false);
        float Base(float gone)
        {
            acts.Act(Walks(gone), 40.0, 2f, Gait.LongNeck, LongNecks.TurnOver, 0.3f, 1f, _ => 0f, _ => Vector2.up);
            return acts.pose.neckPitch[LongNeckBody.NeckBones - 1];
        }
        float first = Gait.LongNeck.phase[2] * Gait.LongNeck.stride, before = Mathf.Abs(Base(first + 0.4f) - Base(first - 0.05f)), after = Mathf.Abs(Base(first + 2.8f) - Base(first + 0.4f));
        Assert.Greater(after, before * 3f, "not at once");
        Assert.Greater(after, 0.004f);
    }

    [Test]
    public void TheCalfKeepsUnderItsMotherAndNeverGoesBack()
    {
        var isle = DinosaurTests.Isles[0];
        double day = isle.range.WorldAt(4.0);
        float furthest = 0f, fastest = 0f, slowest = float.MaxValue;
        for (int h = 0; h < isle.herds.Herds; h++)
        {
            if (!isle.herds.HasCalf(h)) continue;
            var last = isle.herds.Calf(h, day);
            for (double t = day + 0.25; t < day + 1200.0; t += 0.25)
            {
                LongNeckAt calf = isle.herds.Calf(h, t), mother = isle.herds.At(h, 0, t);
                furthest = Mathf.Max(furthest, (calf.at - mother.at).magnitude);
                float speed = (calf.at - last.at).magnitude / 0.25f;
                fastest = Mathf.Max(fastest, speed);
                if (calf.doing == LongNeckDoing.Walking && last.trail == calf.trail)
                {
                    Assert.GreaterOrEqual(calf.gone, last.gone - 1e-3f, "it goes back");
                    if (calf.gone > 25f && calf.trail.length - calf.gone > 25f) slowest = Mathf.Min(slowest, speed);
                }
                last = calf;
            }
        }
        System.Console.WriteLine($"the calf at most {furthest:0.0} m from its mother, {slowest:0.0} to {fastest:0.0} m a second");
        Assert.Less(furthest, 10.5f);
        Assert.That(fastest, Is.InRange(2.6f, 4.6f), "it trots to catch up");
        Assert.Less(slowest, 1.7f, "and dawdles");
    }

    [Test]
    public void TheCalfIsAtItsMothersSideOnEveryIslandAndNeverGoesBack()
    {
        foreach (var isle in DinosaurTests.Isles)
        {
            double day = isle.range.WorldAt(4.0);
            for (int h = 0; h < isle.herds.Herds; h++)
            {
                if (!isle.herds.HasCalf(h)) continue;
                var last = isle.herds.Calf(h, day);
                for (double t = day + 0.25; t < day + 1200.0; t += 0.25)
                {
                    var calf = isle.herds.Calf(h, t);
                    string who = $"seed {isle.seed} herd {h} at {t - day:0.0} s";
                    Assert.Less((calf.at - isle.herds.At(h, 0, t).at).magnitude, 5.5f, who);
                    Assert.Less((calf.at - last.at).magnitude / 0.25f, 4.6f, who + ": too fast");
                    if (calf.doing == LongNeckDoing.Walking && last.trail == calf.trail) Assert.GreaterOrEqual(calf.gone, last.gone - 1e-3f, who + ": it goes back");
                    last = calf;
                }
            }
        }
    }

    [Test]
    public void AHeadGoesDownToTheWaterAndUpAgainInOneEvenMovement([Values(1, 4, 18)] int seed)
    {
        var isle = DinosaurIsleTests.Raised(seed).isle;
        double day = isle.range.WorldAt(4.0);
        int drank = 0;
        for (int h = 0; h < isle.herds.Herds; h++)
            for (int m = 0; m < isle.herds.Count(h); m++)
            {
                int herd = h, member = m;
                var acts = new LongNeckActs(false);
                Vector3? was = null;
                for (double t = day + 600.0; t < day + 1200.0; t += 0.1)
                {
                    var a = isle.herds.At(h, m, t);
                    if (a.doing != LongNeckDoing.Drinking)
                    {
                        was = null;
                        continue;
                    }
                    acts.Act(a, t, 2f, Gait.LongNeck, LongNecks.TurnOver, 0.37f, 1f, p => isle.height(p), u => isle.herds.At(herd, member, u).heading);
                    var now = acts.pose.Mouth;
                    if (was is { } before) Assert.Less((now - before).magnitude, 0.9f, $"herd {h} member {m} at {t - day:0.0} s, {a.since:0.0} s after it came and {a.until:0.0} before it goes");
                    was = now;
                    drank++;
                }
            }
        Assert.Greater(drank, 1000, "they drink");
    }

    [Test]
    public void NobodyJumpsInAWholeDay()
    {
        var isle = DinosaurIsleTests.Raised(1).isle;
        double day = isle.range.WorldAt(4.0);
        for (int h = 0; h < isle.herds.Herds; h++)
            for (int m = isle.herds.HasCalf(h) ? -1 : 0; m < isle.herds.Count(h); m++)
            {
                bool calf = m < 0;
                int herd = h, member = m;
                LongNeckAt At(double t) => calf ? isle.herds.Calf(herd, t) : isle.herds.At(herd, member, t);
                var acts = new LongNeckActs(calf);
                Vector3 mouth = default, tail = default;
                var feet = new Vector3[4];
                for (double t = day; t < day + 1200.0; t += 0.1)
                {
                    acts.Act(At(t), t, 2f, calf ? LongNeckGaits.Calf : Gait.LongNeck, LongNecks.TurnOver * (calf ? 0.4f : 1f), 0.37f, calf ? LongNeckBody.CalfSize : 1f, p => isle.height(p), u => At(u).heading);
                    Vector3 now = acts.pose.Mouth, end = acts.pose.stands.Put(acts.pose.bones.posed[LongNeckBody.Tail + 9].at * acts.pose.size);
                    if (t > day)
                    {
                        string who = $"herd {h} member {m} at hour {(t - day) / 50.0:0.000} ({At(t).doing})";
                        Assert.Less((now - mouth).magnitude, 1.75f, who + ": its head");
                        Assert.Less((end - tail).magnitude, 1.5f, who + ": its tail");
                        for (int f = 0; f < 4; f++) Assert.Less((acts.pose.stands.Put(acts.pose.foot[f] * acts.pose.size) - feet[f]).magnitude, 1.7f, who + $": its foot {f}");
                    }
                    (mouth, tail) = (now, end);
                    for (int f = 0; f < 4; f++) feet[f] = acts.pose.stands.Put(acts.pose.foot[f] * acts.pose.size);
                }
            }
    }
}
