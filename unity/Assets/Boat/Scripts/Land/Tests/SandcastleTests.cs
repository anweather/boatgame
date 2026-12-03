using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

// Sandcastles (B99): scoops heap a mound to its tallest and no more, a scoop beside one joins it and one further off begins another; a castle needs a mound tall enough; feet in a castle knock it down to its mound, feet beside it do not; water on a heap knocks its castle down and wears the mound away until it is gone; the oldest go past the most kept; the mesh is a mound with a tower on it; a mould is a loose thing a save keeps.
public class SandcastleTests
{
    static readonly Vector3 Here = new(10f, 0.9f, 20f);

    static int Heaped(SandcastleBook book, int scoops)
    {
        int id = -1;
        for (int i = 0; i < scoops; i++)
        {
            int got = book.Scoop(Here + new Vector3(0.1f * (i % 3), 0f, 0f));
            if (got >= 0) id = got;
        }
        return id;
    }

    [Test]
    public void ScoopsHeapAMoundToItsTallestAndNoMore()
    {
        var book = new SandcastleBook();
        int id = Heaped(book, 3);
        Assert.AreEqual(1, book.heaps.Count);
        Assert.AreEqual(3 * SandcastleBook.ScoopAdds, book.heaps[0].height, 1e-5f);
        Heaped(book, 20);
        Assert.AreEqual(1, book.heaps.Count);
        Assert.AreEqual(SandcastleBook.Tallest, book.heaps[0].height, 1e-5f);
        Assert.AreEqual(-1, book.Scoop(Here));
        Assert.AreEqual(id, book.heaps[0].id);
    }

    [Test]
    public void AScoopFurtherOffBeginsAnotherMound()
    {
        var book = new SandcastleBook();
        book.Scoop(Here);
        book.Scoop(Here + Vector3.right * (SandcastleBook.Joins * 0.8f));
        Assert.AreEqual(1, book.heaps.Count);
        book.Scoop(Here + Vector3.right * (SandcastleBook.Joins * 1.6f));
        Assert.AreEqual(2, book.heaps.Count);
        Assert.AreNotEqual(book.heaps[0].id, book.heaps[1].id);
    }

    [Test]
    public void ACastleNeedsAMoundTallEnough()
    {
        var book = new SandcastleBook();
        int id = Heaped(book, 2);
        Assert.IsFalse(book.Stamp(id, 30f), "two scoops are too low");
        Heaped(book, 2);
        Assert.IsTrue(book.Stamp(id, 30f));
        Assert.IsTrue(book.heaps[0].castle);
        Assert.AreEqual(30f, book.heaps[0].yaw);
        Assert.IsFalse(book.Stamp(id, 0f), "already a castle");
        Assert.AreEqual(-1, book.Scoop(Here), "scooping on a castle does nothing");
        Assert.AreEqual(1, book.Castles);
    }

    [Test]
    public void FeetInACastleKnockItDownToItsMound()
    {
        var book = new SandcastleBook();
        int id = Heaped(book, 6);
        book.Stamp(id, 0f);
        var h = book.heaps[0];
        Assert.IsFalse(SandcastleBook.Inside(h, h.at + Vector3.right * 0.6f), "beside it");
        Assert.IsFalse(SandcastleBook.Inside(h, h.at + Vector3.up * 3f), "far above it");
        Assert.IsTrue(SandcastleBook.Inside(h, h.at + Vector3.right * 0.3f));
        Assert.IsTrue(book.Knock(id));
        Assert.IsFalse(book.heaps[0].castle);
        Assert.AreEqual(h.height, book.heaps[0].height, 1e-5f, "the mound stays");
        Assert.IsFalse(SandcastleBook.Inside(book.heaps[0], h.at), "a mound is not knocked");
        Assert.IsFalse(book.Knock(id));
    }

    [Test]
    public void WaterOnAHeapKnocksItsCastleDownAndWearsTheMoundAway()
    {
        var book = new SandcastleBook();
        int id = Heaped(book, 6);
        book.Stamp(id, 0f);
        Assert.IsFalse(book.Wash(0, 0.2f, out bool fell));
        Assert.IsTrue(fell);
        Assert.IsFalse(book.heaps[0].castle);
        float seconds = 0.2f;
        while (book.heaps.Count > 0 && seconds < 10f)
        {
            book.Wash(0, 0.2f, out fell);
            Assert.IsFalse(fell);
            seconds += 0.2f;
        }
        Assert.AreEqual(0, book.heaps.Count);
        Assert.That(seconds, Is.InRange(2.4f, 3.2f), "a full mound lasts about three seconds under water");
        Assert.AreEqual(-1, book.Find(id));
    }

    [Test]
    public void TheOldestGoPastTheMostKept()
    {
        var book = new SandcastleBook { most = 3 };
        for (int i = 0; i < 5; i++) book.Scoop(Here + Vector3.forward * (i * 2f));
        Assert.AreEqual(3, book.heaps.Count);
        Assert.AreEqual(2, book.heaps[0].id);
        Assert.AreEqual(4, book.heaps[2].id);
    }

    [Test]
    public void AClientFollowsTheHostsHeaps()
    {
        var host = new SandcastleBook();
        int id = Heaped(host, 6);
        host.Stamp(id, 45f);
        var shared = new List<Heap>();
        foreach (var h in host.heaps) shared.Add(HeapShared.Of(h).Heap);
        var client = new SandcastleBook();
        int was = client.Version;
        client.Follow(shared);
        Assert.AreNotEqual(was, client.Version);
        Assert.AreEqual(1, client.heaps.Count);
        Assert.IsTrue(client.heaps[0].castle);
        Assert.AreEqual(host.heaps[0].height, client.heaps[0].height);
        Assert.AreEqual(45f, client.heaps[0].yaw);
    }

    [Test]
    public void TheMeshIsAMoundWithATowerOnIt()
    {
        var book = new SandcastleBook();
        int id = Heaped(book, 6);
        var verts = new List<Vector3>();
        var tris = new List<int>();
        SandcastleShape.Build(book.heaps, xz => Here.y, verts, tris);
        int mound = verts.Count;
        float top = float.MinValue;
        foreach (var v in verts) top = Mathf.Max(top, v.y);
        Assert.AreEqual(Here.y + SandcastleBook.Tallest, top, 1e-4f);
        for (int i = 0; i < tris.Count; i += 3)
        {
            var n = Vector3.Cross(verts[tris[i + 1]] - verts[tris[i]], verts[tris[i + 2]] - verts[tris[i]]);
            var middle = (verts[tris[i]] + verts[tris[i + 1]] + verts[tris[i + 2]]) / 3f;
            var outward = middle - new Vector3(Here.x, Here.y - 0.5f, Here.z);
            Assert.Greater(Vector3.Dot(n, outward), -1e-6f, "every face of the mound looks up and out");
        }
        book.Stamp(id, 0f);
        SandcastleShape.Build(book.heaps, xz => Here.y, verts, tris);
        Assert.Greater(verts.Count, mound);
        top = float.MinValue;
        foreach (var v in verts) top = Mathf.Max(top, v.y);
        Assert.AreEqual(Here.y + SandcastleBook.Tallest + SandcastleBook.TowerHigh + SandcastleBook.Merlon, top, 0.01f);
        Assert.AreEqual(0, tris.Count % 3);
        foreach (int t in tris) Assert.That(t, Is.InRange(0, verts.Count - 1));
    }

    [Test]
    public void AMouldIsALooseThingASaveKeeps()
    {
        Assert.IsTrue(LooseThings.Made((int)LooseKind.Mould));
        var a = new SaveGame { world = 100.0, loose = new List<LooseSaved> { new() { kind = (int)LooseKind.Mould, state = (int)LooseState.Free, moved = true, at = new Vector3(3f, 0.9f, 4f), turn = Quaternion.identity } } };
        var b = SaveGame.Parse(JsonUtility.ToJson(a, true), new UnitySaveJson(), out string problem);
        Assert.IsNull(problem);
        Assert.GreaterOrEqual(SaveGame.Version, 10);
        Assert.AreEqual((int)LooseKind.Mould, b.loose[0].kind);
        Assert.AreEqual(new Vector3(3f, 0.9f, 4f), b.loose[0].at);
    }

    [Test]
    public void AHeapPouredByHandHighEnoughStandsACastleAndFallsAwayWhenKnockedOrWashed()
    {
        var book = new SandcastleBook();
        Assert.AreEqual(-1, book.Pour(Here, SandcastleBook.PouredFrom - 0.01f, 0f));
        int id = book.Pour(Here, SandcastleBook.PouredFrom + 0.01f, 30f);
        Assert.That(id, Is.GreaterThanOrEqualTo(0));
        Assert.IsTrue(book.heaps[0].castle && book.heaps[0].poured);
        Assert.AreEqual(1, book.Castles);
        Assert.IsTrue(book.Knock(id));
        Assert.AreEqual(0, book.heaps.Count);
        book.Pour(Here, 0.3f, 0f);
        Assert.IsTrue(book.Wash(0, 0.2f, out bool fell));
        Assert.IsTrue(fell);
        Assert.AreEqual(0, book.heaps.Count);
    }

    [Test]
    public void ACastlesFootFollowsTheSandUnderItDownAndNeverUp()
    {
        var book = new SandcastleBook();
        int id = Heaped(book, 6);
        book.Stamp(id, 0f);
        float top = Here.y + SandcastleBook.Tallest;
        Assert.IsFalse(book.Settle(0, top + 0.05f, out _), "sand heaped higher does not lift it");
        Assert.IsFalse(book.Settle(0, top - SandcastleBook.SettlesBy * 0.5f, out _), "a texel's noise does not move it");
        Assert.IsTrue(book.Settle(0, top - 0.08f, out bool slumped));
        Assert.IsFalse(slumped);
        Assert.IsTrue(book.heaps[0].castle);
        Assert.AreEqual(top - 0.08f, book.heaps[0].at.y + book.heaps[0].height, 1e-5f, "its top is the sand's highest point under it");
        var verts = new List<Vector3>();
        var tris = new List<int>();
        SandcastleShape.Build(book.heaps, xz => Here.y, verts, tris, h => false);
        float lowest = float.MaxValue;
        foreach (var v in verts) lowest = Mathf.Min(lowest, v.y);
        Assert.LessOrEqual(lowest, top - 0.08f, "the tower's lowest point is down at the sand");
    }

    [Test]
    public void ACastleSlumpsWhenTheSandUnderItGoesPastHalfItsTower()
    {
        var book = new SandcastleBook();
        int id = Heaped(book, 6);
        book.Stamp(id, 0f);
        float top = Here.y + SandcastleBook.Tallest;
        Assert.IsTrue(book.Settle(0, top - 0.07f, out bool slumped));
        Assert.IsFalse(slumped);
        Assert.IsTrue(book.Settle(0, top - SandcastleBook.SlumpsPast - 0.01f, out slumped));
        Assert.IsTrue(slumped);
        Assert.IsFalse(book.heaps[0].castle, "a scooped castle slumps to the mound left under it");
        book.Pour(Here + new Vector3(3f, 0f, 0f), 0.2f, 0f);
        int poured = book.heaps.Count - 1;
        Assert.IsTrue(book.Settle(poured, Here.y + 0.2f - SandcastleBook.SlumpsPast - 0.01f, out slumped));
        Assert.IsTrue(slumped);
        Assert.AreEqual(1, book.heaps.Count, "a poured castle is the soft sand's own: it goes");
    }

    [Test]
    public void ACastleSettledIsSharedAsItIs()
    {
        var book = new SandcastleBook();
        int id = Heaped(book, 6);
        book.Stamp(id, 0f);
        book.Settle(0, Here.y + 0.25f, out _);
        var back = HeapShared.Of(book.heaps[0]).Heap;
        Assert.AreEqual(book.heaps[0].height, back.height, 1e-6f);
        Assert.AreEqual(book.heaps[0].sunk, back.sunk, 1e-6f);
    }

    [Test]
    public void ATowerOverSandLowerOnOneSideIsBlendedDownToIt()
    {
        var book = new SandcastleBook();
        int id = Heaped(book, 6);
        book.Stamp(id, 0f);
        var verts = new List<Vector3>();
        var tris = new List<int>();
        float foot = Here.y + SandcastleBook.Tallest, low = foot - 0.1f;
        SandcastleShape.Build(book.heaps, xz => Here.y, verts, tris, h => false, h => new Vector2(foot, low));
        float lowest = float.MaxValue;
        foreach (var v in verts) lowest = Mathf.Min(lowest, v.y);
        Assert.LessOrEqual(lowest, low, "the base reaches down to the lowest sand round its foot");
        Assert.AreEqual(0, tris.Count % 3);
    }
}
