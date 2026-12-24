// One's ears in the city under the sea (DeepEars): coming up into a bell one ear clears at once and the other two seconds after, the other way about in the deep bells; left and right are drawn in under water and a sound grows duller with its metres; from the water hardly anything comes into a bell; the time since one crossed is told and then forgotten. And the places the city's sounds are laid by (tools/sound/in-play/the-deep-places.json) are the town's own: with BOAT_KEEP_COMES set they are written again.
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class DeepEarsTests
{
    static DeepEars Crossed(bool into, float airHigh, float since)
    {
        var ears = new DeepEars();
        ears.Step(!into, airHigh, 0f);
        ears.Step(into, airHigh, 10f);
        for (float t = 0.05f; t <= since; t += 0.05f) ears.Step(into, airHigh, 10f + t);
        return ears;
    }

    [Test]
    public void OneEarClearsAtOnceAndTheOtherAfterTwoSeconds()
    {
        var (first, second) = Crossed(true, -8f, 1f).Dulled();
        Assert.AreEqual(0f, first);
        Assert.AreEqual(DeepEars.Shut, second);
        (first, second) = Crossed(true, -40f, 1f).Dulled();
        Assert.AreEqual(DeepEars.Shut, first, "in the deep bell the other ear is the slow one");
        Assert.AreEqual(0f, second);
        Assert.AreEqual((0f, 0f), Crossed(true, -8f, 2.6f).Dulled());
        Assert.AreEqual((DeepEars.InTheWater, DeepEars.InTheWater), Crossed(false, -8f, 0.1f).Dulled());
    }

    [Test]
    public void TheCrossingIsToldAndThenForgotten()
    {
        Assert.IsNull(new DeepEars().Since);
        Assert.AreEqual(1f, Crossed(true, -8f, 1f).Since.Value, 0.06f);
        var ears = Crossed(true, -8f, 1f);
        ears.Step(true, -8f, 200f);
        Assert.IsNull(ears.Since);
    }

    [Test]
    public void SidesAreDrawnInAndFarIsDull()
    {
        var ears = Crossed(false, -8f, 1f);
        var right = ears.Comes(Vector3.zero, Vector3.forward, new Vector3(10f, 0f, 0f));
        Assert.AreEqual(10.0, right[0], 1e-4);
        Assert.AreEqual(3.0, right[3], 1e-3, "a third of the way to the side it is on");
        Assert.Greater(right[5], 9.0);
        var left = ears.Comes(Vector3.zero, Vector3.forward, new Vector3(-10f, 0f, 0f));
        Assert.AreEqual(-right[3], left[3], 1e-6);
        Assert.Greater(ears.Comes(Vector3.zero, Vector3.forward, new Vector3(60f, 0f, 0f))[1], right[1]);
    }

    [Test]
    public void HardlyAnythingComesFromTheWaterIntoABell()
    {
        var wet = Crossed(false, -8f, 1f).Comes(Vector3.zero, Vector3.forward, new Vector3(4f, 0f, 0f));
        var dry = Crossed(true, -8f, 3f).Comes(Vector3.zero, Vector3.forward, new Vector3(4f, 0f, 0f));
        double Heard(double[] c) => c[2] * System.Math.Pow(10.0, -12.0 * c[1] / 20.0);
        Assert.AreEqual(1.0, Heard(wet), 1e-3, "a sound in the water is as loud as its own fall says");
        Assert.AreEqual(DeepHearing.SkinDb, 20.0 * System.Math.Log10(Heard(dry)), 0.05);
    }

    [Test]
    public void ThePlacesTheSoundsAreLaidByAreTheTowns()
    {
        var d = new DirectoryInfo(System.AppContext.BaseDirectory);
        while (!Directory.Exists(Path.Combine(d.FullName, "core", "Tests.Landplan"))) d = d.Parent;
        var town = new DeepTown();
        static double R(float v) => System.Math.Round(v, 2);
        static double[] P(Vector3 v) => new[] { R(v.x), R(v.y), R(v.z) };
        string told = System.Text.Json.JsonSerializer.Serialize(new
        {
            homes = town.homes.Select(h => new { h.who, kind = h.kind.ToString(), at = P(h.at) }),
            pens = town.pens.Select(p => P(p.at)),
            edge = Enumerable.Range(0, 17).Select(i => -80f + 10f * i).Where(x => x >= DeepRock.Lo.x && x <= DeepRock.Hi.x).Select(x => P(new Vector3(x, -DeepHearing.TopOfReef, DeepRock.Edge(x)))),
            ship = P(DeepRide.Ship),
        }).Replace("},{", "},\n  {").Replace("],\"", "],\n \"") + "\n";
        string file = Path.Combine(d.FullName, "tools/sound/in-play/the-deep-places.json");
        if (System.Environment.GetEnvironmentVariable("BOAT_KEEP_COMES") != null) File.WriteAllText(file, told);
        Assert.AreEqual(File.ReadAllText(file), told, "the town moved: BOAT_KEEP_COMES=1 dotnet test core/Tests.Landplan --filter DeepEars, then node tools/sound/in-play/lay.mjs the-deep");
    }
}
