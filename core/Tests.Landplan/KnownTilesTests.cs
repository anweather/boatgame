using System.Linq;
using System.Threading.Tasks;
using NUnit.Framework;

// The store of what the broken cliffs have worked out (KnownTiles, #1708): every tile found again by its own place, on either side of nought and far out, told whole for a file, and safe with every worker at it.
public class KnownTilesTests
{
    static readonly (int x, int y, int z)[] Places = { (0, 0, 0), (-1, 0, 0), (0, -1, 0), (0, 0, -1), (-37, 12, 400), (400, -12, -37), (-9000, -300, 9000), (1, 2, 3), (3, 2, 1) };

    [Test]
    public void EveryTileIsFoundAtItsOwnPlaceAndToldThere()
    {
        var known = new KnownTiles<string>();
        foreach (var (x, y, z) in Places)
        {
            Assert.That(known.Has(x, y, z, out _), Is.False);
            known.Put(x, y, z, $"{x} {y} {z}");
        }
        Assert.That(known.Count, Is.EqualTo(Places.Length));
        foreach (var (x, y, z) in Places)
        {
            Assert.That(known.Has(x, y, z, out string found), Is.True);
            Assert.That(found, Is.EqualTo($"{x} {y} {z}"));
        }
        Assert.That(known.All().Select(t => t.at), Is.EquivalentTo(Places));
        foreach (var (at, found) in known.All()) Assert.That(found, Is.EqualTo($"{at.x} {at.y} {at.z}"));
    }

    [Test]
    public void EveryWorkerAtOnceFindsWhatItPut()
    {
        var known = new KnownTiles<int>();
        Parallel.For(0, 4000, k => known.Put(k % 40 - 20, k / 1600, k / 40 % 40 - 20, k));
        Assert.That(known.Count, Is.EqualTo(4000));
        Parallel.For(0, 4000, k => Assert.That(known.Has(k % 40 - 20, k / 1600, k / 40 % 40 - 20, out int found) && found == k, Is.True));
    }
}
