// The built parts as the game draws them (PartsMesh: the ship, the wreck, the raft, the carried things): every shape is whole with no side missing and every side facing out, stands where it is put at the size it is asked, a board's grain runs along it, and the ropes round a bundle, a rolled sail and a lashed beam lie round what they hold.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class BuiltPartsDrawnTests
{
    static readonly Vector3 At = new(3f, 1f, -2f), Size = new(0.4f, 0.3f, 2f);
    static readonly Quaternion Turned = Quaternion.Euler(20f, 130f, 35f);

    static BuiltParts.Part Part(BuiltParts.Shape shape, KitLook look = KitLook.Cloth) => new(BuiltParts.Kind.Board, look, shape, At, SizeOf(shape), Turned, "a test");

    static Vector3 SizeOf(BuiltParts.Shape shape) => shape == BuiltParts.Shape.Torus ? new Vector3(0.4f, 0.4f, 0.05f) : Size;

    static PartsMesh.Piece Drawn(BuiltParts.Part p) => PartsMesh.Build(new[] { p }).Values.Single();

    static IEnumerable<(BuiltParts.Shape shape, KitLook look)> Every()
    {
        foreach (BuiltParts.Shape s in System.Enum.GetValues(typeof(BuiltParts.Shape))) yield return (s, KitLook.Cloth);
        yield return (BuiltParts.Shape.Box, KitLook.WornPlank);
    }

    static Vector3 InItsFrame(BuiltParts.Part p, Vector3 v) => new(Vector3.Dot(v - p.at, p.Right), Vector3.Dot(v - p.at, p.Up), Vector3.Dot(v - p.at, p.Forward));

    [Test]
    public void EveryShapeIsWholeAndEverySideFacesOut()
    {
        foreach (var (shape, look) in Every())
        {
            var m = Drawn(Part(shape, look));
            var open = Vector3.zero;
            float holds = 0f, skin = 0f;
            for (int t = 0; t < m.triangles.Count; t += 3)
            {
                Vector3 a = m.vertices[m.triangles[t]] - At, b = m.vertices[m.triangles[t + 1]] - At, c = m.vertices[m.triangles[t + 2]] - At;
                var side = Vector3.Cross(b - a, c - a);
                open += side;
                skin += side.magnitude;
                holds += Vector3.Dot(a, side) / 6f;
                if (side.magnitude > 1e-6f) Assert.Greater(Vector3.Dot(side.normalized, m.normals[m.triangles[t]]), 0.3f, $"{shape} in {look}: a side lit from behind");
            }
            Assert.Less(open.magnitude, skin * 1e-3f, $"{shape} in {look}: a side is missing");
            var size = SizeOf(shape);
            float box = size.x * size.y * size.z;
            Assert.Greater(holds, box * 0.02f, $"{shape} in {look} is inside out");
            Assert.Less(holds, box * 1.15f, $"{shape} in {look} is bigger than its size");
        }
    }

    [Test]
    public void EveryShapeStandsWhereItIsPutAtItsSize()
    {
        foreach (var (shape, look) in Every())
        {
            var p = Part(shape, look);
            var local = Drawn(p).vertices.Select(v => InItsFrame(p, v)).ToList();
            float swell = shape == BuiltParts.Shape.Turned ? PartsMesh.TurnedSwell : shape == BuiltParts.Shape.Cask ? PartsMesh.CaskSwell : 1f;
            float slack = shape == BuiltParts.Shape.Hewn ? 0.05f : 0.005f;
            var size = SizeOf(shape);
            float wide = shape == BuiltParts.Shape.Ring ? size.y : size.x;
            Assert.That(local.Max(v => v.x) - local.Min(v => v.x), Is.InRange(wide * swell * 0.85f - slack, wide * swell + slack), $"{shape} in {look}: how wide");
            Assert.That(local.Max(v => v.y) - local.Min(v => v.y), Is.InRange(size.y * swell * 0.85f - slack, size.y * swell + slack), $"{shape} in {look}: how high");
            Assert.That(local.Max(v => v.z), Is.EqualTo(size.z * 0.5f).Within(size.z * 0.03f), $"{shape} in {look}: its fore end");
            Assert.That(local.Min(v => v.z), Is.EqualTo(-size.z * 0.5f).Within(size.z * 0.03f), $"{shape} in {look}: its back end");
            Assert.That(Mathf.Abs(local.Max(v => v.x) + local.Min(v => v.x)), Is.LessThan(shape == BuiltParts.Shape.Hewn ? 0.08f : 0.04f), $"{shape} in {look}: off to one side");
        }
    }

    [Test]
    public void ABoardsGrainRunsAlongItWhicheverWayItLies()
    {
        foreach (var size in new[] { new Vector3(2f, 0.05f, 0.3f), new Vector3(0.3f, 2f, 0.05f), new Vector3(0.05f, 0.3f, 2f), new Vector3(0.3f, 0.05f, 2f) })
        {
            var p = new BuiltParts.Part(BuiltParts.Kind.Board, KitLook.WornPlank, BuiltParts.Shape.Box, Vector3.zero, size, Quaternion.identity, "a test");
            var m = Drawn(p);
            float alongPicture = m.uvs.Max(u => u.x) - m.uvs.Min(u => u.x), acrossPicture = m.uvs.Max(u => u.y) - m.uvs.Min(u => u.y);
            Assert.That(alongPicture, Is.EqualTo(2f / KitPalette.PlankLength(KitLook.WornPlank)).Within(1e-3f), $"{size}: the grain is not along the board");
            Assert.That(acrossPicture, Is.LessThan(1f / KitPalette.Strips(KitLook.WornPlank)), $"{size}: more than one painted plank on a board");
            Assert.That(m.uvs.Min(u => u.y), Is.GreaterThanOrEqualTo(0f));
            Assert.That(m.uvs.Max(u => u.y), Is.LessThanOrEqualTo(1f));
        }
    }

    [Test]
    public void ARopesTurnLiesRoundWhatItHoldsWithAHoleForIt()
    {
        const float round = 0.3f;
        var turns = new List<BuiltParts.Part>();
        BuiltParts.Turns(turns, Vector3.zero, Quaternion.identity, round, 3);
        foreach (var turn in turns)
        {
            var spread = Drawn(turn).vertices.Select(v => new Vector2(v.x, v.y).magnitude).ToList();
            Assert.That(spread.Min(), Is.InRange(round * 0.5f - 0.005f, round * 0.5f + 0.01f), "the rope touches what it is tied round");
            Assert.That(spread.Max(), Is.EqualTo(round * 0.5f + BuiltParts.Rope).Within(0.005f), "a rope thick");
        }
        var places = turns.Select(t => t.at.z).OrderBy(z => z).ToList();
        for (int i = 0; i + 1 < places.Count; i++) Assert.That(places[i + 1] - places[i], Is.InRange(BuiltParts.Rope * 0.9f, BuiltParts.Rope * 1.2f), "the turns lie side by side");
        Assert.AreEqual(0f, places.Sum(), 1e-4f, "in the middle of where they are asked");
    }

    [Test]
    public void ALogShowsAPaleCutAtEachEnd()
    {
        var log = WreckParts.Log(0.4f, 3f);
        var cuts = log.Where(p => p.look == KitLook.Sealed).Select(p => p.at.z).OrderBy(z => z).ToList();
        Assert.AreEqual(2, cuts.Count);
        Assert.That(cuts[0], Is.EqualTo(-1.5f).Within(0.02f));
        Assert.That(cuts[1], Is.EqualTo(1.5f).Within(0.02f));
        foreach (var cut in log.Where(p => p.look == KitLook.Sealed)) Assert.Less(cut.size.x, 0.4f * 0.7f, "a cut end no wider than the log's own end");
    }

    [Test]
    public void ABrokenPlanksSplintersGrowOutOfItsBrokenEndSideBySide()
    {
        for (int plank = 0; plank < 5; plank++)
        {
            var parts = WreckParts.BrokenPlank(2f, 0.28f, 0.05f, plank);
            Assert.AreEqual(-1f, parts[0].at.z - parts[0].size.z * 0.5f, 1e-4f, "its whole end where the plank begins");
            float broken = parts[0].at.z + parts[0].size.z * 0.5f;
            foreach (var s in parts.Skip(1))
            {
                Assert.That(s.at.z - s.size.z * 0.5f, Is.InRange(broken - 0.05f, broken), $"plank {plank}: a splinter adrift of its plank");
                Assert.That(Mathf.Abs(s.at.x) + s.size.x * 0.5f, Is.LessThanOrEqualTo(0.141f), $"plank {plank}: a splinter off its side");
            }
        }
    }

    [Test]
    public void TheCrossLashingsTurnsGoToBothSidesOfItsBeam()
    {
        var at = new Vector3(1f, 0.22f, 1.2f);
        const float beam = 0.13f;
        var onTheLog = WreckParts.CrossLashing(at, beam, new Vector3(1f, 0f, 1.2f), 0.4f).Where(p => p.at.y < 0.01f).Select(p => p.at.z - at.z).ToList();
        Assert.AreEqual(onTheLog.Count(z => z > 0f), onTheLog.Count(z => z < 0f), "as many turns on one side as the other");
        foreach (float z in onTheLog) Assert.That(Mathf.Abs(z), Is.InRange(beam * 0.5f, beam * 0.5f + 0.13f), "beside the beam, not through it");
    }

    [Test]
    public void TheTiesOfARollAndABundleLieAlongItEvenly()
    {
        void Even(IEnumerable<BuiltParts.Part> parts, float middle, float length, string what)
        {
            var ties = parts.Where(p => p.look == KitLook.Rope).Select(p => p.at.z - middle).ToList();
            Assert.AreEqual(0f, ties.Average(), 1e-3f, what + ": tied more at one end");
            Assert.Greater(ties.Max(), length * 0.25f, what + ": tied only in the middle");
            Assert.Less(ties.Max(), length * 0.5f, what + ": a tie off its end");
        }
        Even(CarriedParts.SailRoll(0.3f, 1.4f), 0f, 1.4f, "a sail roll");
        Even(CarriedParts.FlaxBundle(0.2f, 0.16f, 1.2f), 0f, 1.2f, "a flax bundle");
        Even(WreckParts.RolledSail(0.12f, 0.3f, 2f, 0.4f), 0.4f, 2f, "the wreck's rolled sail");
        var bundle = CarriedParts.FlaxBundle(0.2f, 0.16f, 1.2f);
        foreach (var tie in bundle.Where(p => p.look == KitLook.Rope)) Assert.GreaterOrEqual(tie.size.x, 0.2f, "the tie goes round the whole bundle");
    }
}
