// A rock's corner as the card holds it (660): 28 bytes, and 36 with made looks, in the order Unity lays them; its place to the bit, its way within half a degree, its colour within a step of 255 with nought and one exact, its lichen and looks within a thousandth of themselves, over one as well.
using System.Runtime.InteropServices;
using NUnit.Framework;
using UnityEngine;

public class RockCornerTests
{
    [Test]
    public void ItsFieldsLieInTheOrderUnityLaysThem()
    {
        int At<T>(string field) => (int)Marshal.OffsetOf<T>(field);
        Assert.That(Marshal.SizeOf<RockCorner>(), Is.EqualTo(28));
        Assert.That(Marshal.SizeOf<RockCornerLooked>(), Is.EqualTo(36));
        Assert.That(new[] { At<RockCorner>("position"), At<RockCorner>("normal"), At<RockCorner>("color"), At<RockCorner>("lichenXY"), At<RockCorner>("lichenZW") }, Is.EqualTo(new[] { 0, 12, 16, 20, 24 }));
        Assert.That(new[] { At<RockCornerLooked>("position"), At<RockCornerLooked>("normal"), At<RockCornerLooked>("color"), At<RockCornerLooked>("lookXY"), At<RockCornerLooked>("lichenXY") }, Is.EqualTo(new[] { 0, 12, 16, 20, 28 }));
    }

    [Test]
    public void TheCardReadsWhatWasPutIn()
    {
        for (int k = 0; k < 4000; k++)
        {
            float U(int salt) => Seeded.Unit(k, 660, salt);
            var at = new Vector3(700f * U(1) - 350f, 90f * U(2), 700f * U(3) - 350f);
            var way = new Vector3(U(4) - 0.5f, U(5) - 0.5f, U(6) - 0.5f).normalized;
            var colour = new Color(U(7), U(8), k % 2, k % 3 == 0 ? 0f : 1f);
            Vector4 lichen = new(U(9), 0.6f * U(10), k % 2, 5f * U(11) - 2f), look = new(U(12), U(13), U(14), 2f * U(15));
            var c = RockCorner.Of(at, way, colour, lichen);
            Assert.That((c.position.x, c.position.y, c.position.z), Is.EqualTo((at.x, at.y, at.z)));
            Assert.That(Vector3.Angle(c.WaySeen, way), Is.LessThan(0.5f));
            var seen = c.ColourSeen;
            Assert.That(Mathf.Max(Mathf.Abs(seen.r - colour.r), Mathf.Abs(seen.g - colour.g)), Is.LessThan(0.002f));
            Assert.That((seen.b, seen.a), Is.EqualTo((colour.b, colour.a)));
            Near(c.LichenSeen, lichen);
            var l = RockCornerLooked.Of(c, look);
            Near(l.LookSeen, look);
            Assert.That((l.normal, l.color, l.lichenXY, l.lichenZW), Is.EqualTo((c.normal, c.color, c.lichenXY, c.lichenZW)));
        }
        Near(RockCorner.Of(Vector3.zero, Vector3.up, Color.white, new Vector4(0f, 1f, 1e-6f, -0.00005f)).LichenSeen, new Vector4(0f, 1f, 1e-6f, -0.00005f));
    }

    [Test]
    public void ALooseRocksShapeItsOwnNumberItsEdgesAndItsMossComeThrough()
    {
        foreach (RockShape shape in System.Enum.GetValues(typeof(RockShape)))
            for (int k = 0; k <= 200; k++)
            {
                float own = k / 200f, told = RockKnown.Told(shape, own, k % RockEdges.Rounds);
                var colour = new Color(own, 0.8f, 1f - own, k % 2);
                var c = RockCorner.Of(Vector3.one, Vector3.up, colour, new Vector4(0.4f, 0.2f, told, 1.3f));
                Assert.That(Mathf.FloorToInt(c.LichenSeen.z), Is.EqualTo(Mathf.FloorToInt(told)), $"{shape}, {own}");
                Assert.That(c.LichenSeen.z, Is.EqualTo(told).Within(told * 0.0005f));
                Assert.That(Mathf.Abs(c.ColourSeen.r - colour.r) + Mathf.Abs(c.ColourSeen.b - colour.b), Is.LessThan(0.005f));
                Assert.That(c.ColourSeen.a, Is.EqualTo(colour.a));
            }
    }

    static void Near(Vector4 seen, Vector4 was)
    {
        for (int k = 0; k < 4; k++) Assert.That(seen[k], Is.EqualTo(was[k]).Within(Mathf.Abs(was[k]) * 0.0005f + 1e-7f));
    }
}
