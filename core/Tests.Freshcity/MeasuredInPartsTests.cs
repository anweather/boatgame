using System;
using System.Linq;
using UnityEngine;
using NUnit.Framework;

// What the planner measures in parts or row by row answers as the plain sum does, to the bit: how far a place is from a way (WayLine), which cell a place is in and a field read at every cell of a finer one (LandField), how far a place is from a square's rim (SquareForm).
[TestFixture]
public sealed class MeasuredInPartsTests
{
    static float U(System.Random r, float most) => (float)(r.NextDouble() * 2.0 - 1.0) * most;

    static (float off, int at, float share) Plainly(Vector3[] line, Vector2 p)
    {
        float best = float.MaxValue, share = 0f;
        int at = -1;
        for (int k = 1; k < line.Length; k++)
        {
            Vector2 a = new(line[k - 1].x, line[k - 1].z), ab = new Vector2(line[k].x, line[k].z) - a;
            float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / Mathf.Max(ab.sqrMagnitude, 1e-6f)), d = (a + ab * t - p).sqrMagnitude;
            if (d < best) (best, at, share) = (d, k - 1, t);
        }
        return (best, at, share);
    }

    [Test]
    public void HowFarAPlaceIsFromAWayIsWhatWalkingAllOfItSays()
    {
        var r = new System.Random(1);
        for (int n = 0; n < 200; n++)
        {
            var line = new WayLine();
            var at = new Vector3(U(r, 300f), 0f, U(r, 300f));
            for (int k = r.Next(1, 90); k > 0; k--) line.Add(at += new Vector3(U(r, 5f), U(r, 1f), U(r, 5f)));
            for (int asked = 0; asked < 60; asked++)
            {
                if (asked == 30) line[line.Count / 2] += new Vector3(9f, 0f, 9f);
                var points = line.Points.ToArray();
                var p = new Vector2(points[0].x + U(r, 80f), points[0].z + U(r, 80f));
                var plain = Plainly(points, p);
                Assert.That((line.Nearest(p, out int stretch, out float share), stretch, share), Is.EqualTo(plain));
                foreach (float reach in new[] { 0.3f, 4f, 40f, Mathf.Sqrt(plain.off) }) Assert.That(line.Within(p, reach), Is.EqualTo(Mathf.Sqrt(plain.off) < reach));
            }
        }
    }

    [Test]
    public void AFieldGivesTheCellAndTheValuesItGaveOneByOne()
    {
        var r = new System.Random(2);
        var f = new LandField(41, 4f, new Vector2(-80.3f, -79.9f));
        for (int c = 0; c < f.v.Length; c++) f.v[c] = U(r, 30f);
        for (int n = 0; n < 5000; n++)
        {
            var p = n % 5 == 0 ? f.At(r.Next(f.v.Length)) + new Vector2(2f, -2f) : new Vector2(U(r, 95f), U(r, 95f));
            int Cell(float x) => Mathf.Clamp(Mathf.RoundToInt(x / f.cell), 0, f.wide - 1);
            Assert.That(f.CellOf(p), Is.EqualTo(Cell(p.y - f.from.y) * f.wide + Cell(p.x - f.from.x)));
        }
        for (float x = -3f; x < 9f; x += 0.125f) Assert.That(Math.Max(-1, LandField.Nearest(x)), Is.EqualTo(Math.Max(-1, Mathf.RoundToInt(x))));
        var fine = f.ReadAt(301, 0.5f, new Vector2(-71f, -83f));
        for (int c = 0; c < fine.v.Length; c++) Assert.That(fine.v[c], Is.EqualTo(f[fine.At(c)]));
    }

    [Test]
    public void APlaceIsInASquareWhenItIsFurtherInThanItsRim()
    {
        var r = new System.Random(3);
        var form = SquareForm.Wedge(new Vector2(12f, -7f), new Vector2(0.4f, 0.9f), 3f, 40f, 26f, 12f, 0.02f);
        for (int n = 0; n < 5000; n++)
        {
            var p = form.at + new Vector2(U(r, 40f), U(r, 40f));
            float within = float.MinValue, near = float.MaxValue;
            for (int k = 0; k < form.rim.Count; k++)
            {
                Vector2 a = form.rim[k], b = form.rim[(k + 1) % form.rim.Count];
                within = Mathf.Max(within, Vector2.Dot(p - a, form.Outward(k)));
                near = Mathf.Min(near, FreshLines.Off(p, a, b));
            }
            Assert.That(form.Off(p), Is.EqualTo(within <= 0f ? within : near));
            Assert.That(form.Holds(p, 0.2f), Is.EqualTo(within < -0.2f));
        }
    }
}
