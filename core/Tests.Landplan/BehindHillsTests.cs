// What an island's hills hide (#1647): nothing is said to be hidden that a straight look from anywhere the answer holds for can reach, over made-up hills with a hole in them; enough is hidden to be worth asking; and the answer is dropped when the eye leaves the room it was made for.
using NUnit.Framework;
using UnityEngine;

public class BehindHillsTests
{
    const int N = 201;
    const float Step = 4f, Half = 400f;

    static float Up(float x, float z) => 34f * Mathf.Exp(-((x + 60f) * (x + 60f) + z * z * 0.2f) / 5000f) + 18f * Mathf.Exp(-((x - 90f) * (x - 90f) + (z - 120f) * (z - 120f)) / 2500f) + 3f * Mathf.Sin(x * 0.05f) * Mathf.Cos(z * 0.04f) + 1f;

    static bool Hole(int i, int j) => i > 96 && i < 104 && j > 128 && j < 134;

    static float[] Heights()
    {
        var h = new float[N * N];
        for (int k = 0; k < h.Length; k++) h[k] = Up(k % N * Step - Half, k / N * Step - Half);
        return h;
    }

    static float Ground(float[] h, float x, float z)
    {
        float fx = (x + Half) / Step, fz = (z + Half) / Step;
        int i = Mathf.FloorToInt(fx), j = Mathf.FloorToInt(fz);
        if (i < 0 || j < 0 || i >= N - 1 || j >= N - 1 || Hole(i, j)) return -1000f;
        return IslandPlan.Between(h[j * N + i], h[j * N + i + 1], h[(j + 1) * N + i], h[(j + 1) * N + i + 1], fx - i, fz - j);
    }

    static bool Reaches(float[] h, Vector3 from, Vector3 to)
    {
        float length = (to - from).magnitude;
        for (float d = 0.5f; d < length - 0.05f; d += 0.5f)
        {
            var p = Vector3.Lerp(from, to, d / length);
            if (p.y < Ground(h, p.x, p.z)) return false;
        }
        return true;
    }

    [Test]
    public void NothingSeenIsEverSaidToBeHidden()
    {
        var h = Heights();
        var ground = new HillGround(h, N, Step, Half, Hole);
        int hidden = 0, asked = 0;
        foreach (var at in new[] { new Vector2(-240f, 10f), new Vector2(150f, -20f), new Vector2(-10f, 300f), new Vector2(-900f, 60f), new Vector2(20f, 60f) })
        {
            var eye = new Vector3(at.x, Mathf.Max(0f, Ground(h, at.x, at.y)) + 1.7f, at.y);
            var behind = new BehindHills(ground, eye);
            for (int b = 0; b < 400; b++)
            {
                float size = 6f + 40f * Seeded.Unit(b, 3), x = (Seeded.Unit(b, 1) - 0.5f) * 740f, z = (Seeded.Unit(b, 2) - 0.5f) * 740f, foot = Mathf.Max(0f, Ground(h, x, z));
                Vector3 lo = new(x - size * 0.5f, foot - 2f, z - size * 0.5f), hi = new(x + size * 0.5f, foot + 2f + 9f * Seeded.Unit(b, 4), z + size * 0.5f);
                asked++;
                if (!behind.Hides(lo, hi)) continue;
                hidden++;
                for (int r = 0; r < 24; r++)
                {
                    float a = 6.2832f * Seeded.Unit(b, r, 5), off = behind.room * Mathf.Sqrt(Seeded.Unit(b, r, 6));
                    var from = eye + new Vector3(Mathf.Cos(a) * off, BehindHills.RoomUp * (1f - 2f * Seeded.Unit(b, r, 7)), Mathf.Sin(a) * off);
                    if (from.y < Ground(h, from.x, from.z)) continue;
                    var to = new Vector3(Mathf.Lerp(lo.x, hi.x, Seeded.Unit(b, r, 8)), r % 2 == 0 ? hi.y : Mathf.Lerp(lo.y, hi.y, Seeded.Unit(b, r, 9)), Mathf.Lerp(lo.z, hi.z, Seeded.Unit(b, r, 10)));
                    Assert.IsTrue(behind.Holds(from));
                    Assert.IsFalse(Reaches(h, from, to), $"from {from} one sees {to}, in a box said to be hidden from {eye}");
                }
            }
        }
        Assert.Greater(hidden, asked / 8, "enough is hidden to be worth asking");
    }

    [Test]
    public void TheAnswerIsKeptOnlyWhereItHolds()
    {
        var h = Heights();
        var ground = new HillGround(h, N, Step, Half);
        var centre = new Vector3(5000f, 0f, -2000f);
        var seen = new HillsSeen(ground, HillsSeen.Every(4, h, N, Step, Half, null), centre, 600f);
        var eye = centre + new Vector3(-240f, 12f, 10f);
        Vector3 lo = centre + new Vector3(40f, 0f, -10f), hi = centre + new Vector3(60f, 4f, 10f);
        Assert.IsFalse(seen.Hides(lo, hi), "nothing is hidden before the hills were looked at");
        seen.Look(eye, true);
        Assert.IsTrue(seen.Hides(lo, hi));
        int version = seen.Version;
        seen.Look(eye + Vector3.right * 0.2f, true);
        Assert.AreEqual(version, seen.Version, "a small step asks nothing");
        seen.Look(centre + new Vector3(100f, 60f, 0f), false);
        Assert.IsFalse(seen.Hides(lo, hi), "far from there nothing is taken for hidden until it is looked at again");
        Assert.AreNotEqual(version, seen.Version);
        seen.Look(centre + new Vector3(-610f, 2f, 0f), true);
        Assert.IsFalse(seen.Hides(lo, hi), "nothing is hidden while the near ground gives way to the far");
        seen.Look(centre + new Vector3(-900f, 2f, 0f), true);
        Assert.IsTrue(seen.Hides(lo, hi), "far off the coarse ground hides it");
    }

    static (Vector3 lo, Vector3 hi) Box(float[] h, Vector3 centre, int b)
    {
        float size = 6f + 40f * Seeded.Unit(b, 3), x = (Seeded.Unit(b, 1) - 0.5f) * 740f, z = (Seeded.Unit(b, 2) - 0.5f) * 740f, foot = Mathf.Max(0f, Ground(h, x, z));
        return (centre + new Vector3(x - size * 0.5f, foot - 2f, z - size * 0.5f), centre + new Vector3(x + size * 0.5f, foot + 2f + 9f * Seeded.Unit(b, 4), z + size * 0.5f));
    }

    [TestCase(true)]
    [TestCase(false)]
    public void TheBoxesAnsweredWithTheHillsAreAnsweredAsWhenAskedOneByOne(bool atOnce)
    {
        var h = Heights();
        var centre = new Vector3(5000f, 0f, -2000f);
        var seen = new HillsSeen(new HillGround(h, N, Step, Half, Hole), HillsSeen.Every(4, h, N, Step, Half, Hole), centre, 600f);
        var still = new HiddenBoxes();
        var changing = new HiddenBoxes();
        var held = new System.Collections.Generic.Dictionary<int, int>();
        int hidden = 0, next = 0, changes = 0, most = 0;
        for (int step = 0; step < 400; step++)
        {
            float x = -300f - step * 1.1f, z = 40f * Mathf.Sin(step * 0.03f);
            seen.Look(centre + new Vector3(x, 3f + Mathf.Max(0f, Ground(h, x, z)), z), atOnce);
            for (int k = still.Known(seen, 300); k < 300; k++)
            {
                var (lo, hi) = Box(h, centre, k);
                still.Add(lo, hi);
            }
            if (step >= 7)
            {
                Assert.AreEqual(most, changing.Known(seen, HiddenBoxes.AsMany), "however many it holds, they stay while the hills are the same");
                if (held.Count > 60)
                    foreach (int k in new System.Collections.Generic.List<int>(held.Keys))
                    {
                        if (Seeded.Unit(k, step, 9) > 0.1f) continue;
                        changing.LetGo(k);
                        held.Remove(k);
                    }
                for (int n = 0; n < 3; n++)
                {
                    var (lo, hi) = Box(h, centre, next);
                    int at = changing.Add(lo, hi);
                    most = Mathf.Max(most, at + 1);
                    held.Add(at, next++);
                }
            }
            if (still.Changed()) changes++;
            for (int k = 0; k < 300; k++)
            {
                var (lo, hi) = Box(h, centre, k);
                Assert.AreEqual(seen.Hides(lo, hi), still[k], $"step {step}, box {k}");
                if (still[k]) hidden++;
            }
            foreach (var (k, b) in held)
            {
                var (lo, hi) = Box(h, centre, b);
                Assert.AreEqual(seen.Hides(lo, hi), changing[k], $"step {step}, changing box {b}");
            }
            if (!atOnce) System.Threading.Thread.Sleep(1);
        }
        Assert.Greater(hidden, 1000);
        Assert.Greater(changes, 10);
        Assert.AreEqual(0, still.Known(null, 300), "with other hills all are asked again");
        still.Add(Vector3.zero, Vector3.one);
        seen.Look(centre + new Vector3(-240f, 12f, 10f), true);
        Assert.IsFalse(still[0], "hills it has left answer it no more");
    }

    [Test]
    public void TheCoarseGroundIsNeverTakenForHigherThanItIs()
    {
        var h = Heights();
        var ground = new HillGround(h, N, Step, Half, Hole);
        for (int k = 0; k < 500; k++)
        {
            float x = (Seeded.Unit(k, 1) - 0.5f) * 700f, z = (Seeded.Unit(k, 2) - 0.5f) * 700f, round = 1f + 30f * Seeded.Unit(k, 3), low = ground.Lowest(x, z, round);
            for (int r = 0; r < 20; r++) Assert.LessOrEqual(low, Ground(h, x + round * (2f * Seeded.Unit(k, r, 4) - 1f), z + round * (2f * Seeded.Unit(k, r, 5) - 1f)));
        }
    }
}
