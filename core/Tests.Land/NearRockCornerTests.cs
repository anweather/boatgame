// A near rock's corner on the card (697): its fields lie in the order Unity lays them, place, way out, colour, then the texture coordinates from the first on, eighty bytes in all.
using System.Runtime.InteropServices;
using NUnit.Framework;

public class NearRockCornerTests
{
    [Test]
    public void ItsFieldsLieAsUnityLaysThem()
    {
        static int At(string field) => (int)Marshal.OffsetOf<NearRockCorner>(field);
        Assert.That(new[] { At("position"), At("normal"), At("color"), At("look"), At("edge0"), At("edge1"), At("edge2"), At("turns"), At("lichen"), Marshal.SizeOf<NearRockCorner>() }, Is.EqualTo(new[] { 0, 12, 24, 40, 56, 58, 60, 62, 64, NearRockCorner.Bytes }));
    }
}
