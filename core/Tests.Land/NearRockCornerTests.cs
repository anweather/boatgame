// A near rock's corner on the card (697): its fields lie in the order Unity lays them, place, way out, colour, then the texture coordinates from the first on, sixty-four bytes in all.
using System.Runtime.InteropServices;
using NUnit.Framework;

public class NearRockCornerTests
{
    [Test]
    public void ItsFieldsLieAsUnityLaysThem()
    {
        static int At(string field) => (int)Marshal.OffsetOf<NearRockCorner>(field);
        Assert.That(new[] { At("position"), At("normal"), At("color"), At("look"), At("edgesXY"), At("edgesZW"), At("lichenXY"), At("lichenZW"), Marshal.SizeOf<NearRockCorner>() }, Is.EqualTo(new[] { 0, 12, 16, 32, 48, 52, 56, 60, NearRockCorner.Bytes }));
    }
}
