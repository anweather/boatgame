using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using NUnit.Framework;
using UnityEngine;

// A body in a cave by itself, with no button: through two hundred passages of every width, height and shape and back out of each, never in a wall, never through one, never stuck, never shaking; and what a low roof, a narrow place, a step, an edge and water make of it.
public sealed class CaveBodyTests
{
    const float Dt = 1f / 60f;

    static Vector3 Toward(CaveBody b, CavePassages p, float s)
    {
        var to = p.Middle(Mathf.Clamp(s, 0f, CavePassages.Long)) - b.at;
        if (s <= 0f || s >= CavePassages.Long) to.z = s - b.at.z;
        to.y = 0f;
        return to.normalized;
    }

    static float Walk(CaveBody b, CavePassages p, int way, List<string> faults)
    {
        float reached = b.at.z, since = 0f, end = way > 0 ? CavePassages.Long + 1.3f : -1.3f;
        for (int i = 0; i < 60 * 240; i++)
        {
            var was = b.at;
            var chest = b.Chest;
            var wish = Toward(b, p, b.at.z + way * 0.5f);
            if (way > 0 && b.at.z > CavePassages.Long || way < 0 && b.at.z < 0f) wish = new Vector3(0f, 0f, way);
            b.Step(Dt, wish, false, false);
            if (!b.Fits(b.at.x, b.at.y, b.at.z, b.tall)) faults.Add($"{p}: in the rock at {b.at}");
            if (!b.skin.Sees(chest, b.Chest)) faults.Add($"{p}: through the rock at {b.at}");
            if ((b.at - was).magnitude > 0.5f) faults.Add($"{p}: a leap of {(b.at - was).magnitude} at {b.at}");
            if (way * (b.at.z - reached) > 0.02f)
            {
                reached = b.at.z;
                since = 0f;
            }
            else since += Dt;
            if (way * (b.at.z - end) > 0f || since > (way > 0 ? 3f : 12f)) break;
            if (faults.Count > 6) break;
        }
        return b.at.z;
    }

    [Test]
    public void TwoHundredPassagesAreGoneThroughAndBackOutOf()
    {
        var all = new ConcurrentBag<string>();
        int through = 0;
        Parallel.ForEach(CavePassages.Many(200).ToList(), p =>
        {
            var faults = new List<string>();
            var b = new CaveBody(p.Skin(), new CaveBodyNumbers());
            b.Set(p.Middle(-0.4f) + new Vector3(0f, 0.5f, -1f));
            float far = Walk(b, p, 1, faults);
            bool gone = far > CavePassages.Long + 0.9f;
            if (gone) System.Threading.Interlocked.Increment(ref through);
            bool easy = p.wide > 0.8f && p.high > 0.9f && p.shape != CavePassages.Shape.Leaning || p.shape is CavePassages.Shape.Round or CavePassages.Shape.Square && p.wide > 0.55f && p.high > 0.6f;
            if (easy && !gone) faults.Add($"{p}: stopped at {far:0.0}");
            var held = b.at;
            float back = Walk(b, p, -1, faults);
            if (back > -0.9f) faults.Add($"{p}: got to {held}, and back only to {back:0.0}, tall {b.tall:0.00}");
            foreach (string f in faults) all.Add(f);
        });
        Assert.That(all, Is.Empty, $"{through} of 200 gone through\n" + string.Join("\n", all));
        Assert.That(through, Is.InRange(90, 195));
    }

    static void Settles(CaveBody b, Vector3 wish)
    {
        for (int turn = 0; turn < 40; turn++)
        {
            var was = b.at;
            for (int i = 0; i < 120; i++) b.Step(Dt, wish, false, false);
            if ((b.at - was).magnitude < 0.02f) return;
        }
    }

    [Test]
    public void PushedAgainstWhatStopsItTheBodyIsStill()
    {
        var faults = new ConcurrentBag<string>();
        Parallel.ForEach(CavePassages.Many(200).ToList(), p =>
        {
            var b = new CaveBody(p.Skin(), new CaveBodyNumbers());
            b.Set(p.Middle(-0.4f) + new Vector3(0f, 0.5f, -1f));
            Walk(b, p, 1, new List<string>());
            var wish = new Vector3(0.3f, 0f, 0.95f).normalized;
            Settles(b, wish);
            int turns = 0;
            float eyes = b.eyes, last = 0f, went = 0f;
            var at = b.at;
            for (int i = 0; i < 120; i++)
            {
                b.Step(Dt, wish, false, false);
                float d = b.eyes - eyes;
                if (d * last < 0f && Mathf.Abs(d) > 0.0005f) turns++;
                if (Mathf.Abs(d) > 0.0005f) last = d;
                eyes = b.eyes;
                went += (b.at - at).magnitude;
                at = b.at;
            }
            if (turns > 3 || went > 0.05f) faults.Add($"{p}: {turns} turns of the eye, {went:0.000} m in two seconds at {b.at}, tall {b.tall:0.00}");
        });
        Assert.That(faults, Is.Empty, string.Join("\n", faults));
    }
}
