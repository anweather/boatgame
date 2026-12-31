// The near village as it is made for a game world (#1571): what it comes to; what is drawn as an eye comes in from the sea and walks about is the light step's own picture and within the place's budget; its far block and its lamps are seen over the isle.
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

[NonParallelizable]
public class NearIsleMadeTests
{
    static NearIsleMade made;

    [OneTimeSetUp]
    public void Made()
    {
        var laid = new NearIsleLaid();
        _ = laid.Plan;
        made = new NearIsleMade(laid);
    }

    [OneTimeTearDown]
    public void GiveBack()
    {
        NearIsleGround.Fill();
        NearVillageMade.Hand(() => NearIsleGround.Made.Plan, NearIsleGround.Made, null, null);
    }

    static Vector3 Eye(float u, float v, float up = TownLight.EyeHigh)
    {
        var p = made.plan.site.At(u, v);
        return new Vector3(p.x, Mathf.Max(0f, made.plan.Ground(p)) + up, p.y);
    }

    [Test]
    public void WhatItComesTo()
    {
        int solids = made.Solids().Count;
        long points = made.town.groups.Concat(made.town.wider).Sum(g => g.levels.Sum(l => l.Sum(k => (long)k.vertices.Count)) + g.alone.Sum(k => (long)k.vertices.Count)) + made.town.homes.Sum(h => h.rooms.Concat(h.shut).Sum(k => (long)k.vertices.Count));
        int whole = made.town.groups.Sum(g => g.Triangles(0)) + made.town.homes.Sum(h => h.Triangles(true));
        TestContext.Out?.WriteLine($"{made.town.groups.Count} cells, {made.town.wider.Count} wide, {made.town.homes.Count} homes, {whole} triangles whole, {points} points in all levels ({points * 24 / 1048576} MB), {made.far.triangles.Length / 3} far, {made.lamps.Count} lamps, {solids} solids, {made.far.highest:0.0} m high");
        Assert.LessOrEqual(made.far.triangles.Length / 3, TownLight.FarMost);
        Assert.IsNotNull(made.raft);
        Assert.That(made.lamps.Count, Is.InRange(20, 200));
    }

    [Test]
    public void ItKeepsWhatIsDrawnAndNotWhatItWasMadeFrom()
    {
        Assert.IsTrue(made.town.shapes.All(l => l.Count == 0 && l.Capacity == 0), "the shapes its levels were laid from");
        foreach (var k in made.town.groups.Concat(made.town.wider).SelectMany(g => g.levels.Append(g.alone)).Append(made.town.block).SelectMany(l => l))
        {
            Assert.Greater(k.Triangles, 0);
            Assert.LessOrEqual(k.vertices.Capacity, k.vertices.Count * 10 / 9 + 1);
            Assert.LessOrEqual(k.triangles.Capacity, k.triangles.Count * 10 / 9 + 1);
        }
    }

    [Test]
    public void WhatIsSeenFromAfarIsReadFromItsFileAndIsTheSame()
    {
        var (folder, shipped) = (RockKept.Folder, RockKept.Shipped);
        string at = Path.Combine(TestContext.CurrentContext.WorkDirectory, "near-far-" + System.Guid.NewGuid().ToString("N"));
        try
        {
            (RockKept.Folder, RockKept.Shipped) = (at, null);
            WorkKept.CodeFrom(() => "the tests");
            Assert.IsNull(NearIsleFar.Kept());
            made.far.Keep();
            var read = NearIsleFar.Kept();
            Assert.AreEqual((made.far.vertices, made.far.normals, made.far.colours, made.far.triangles, made.far.lamps, made.far.highest), (read.vertices, read.normals, read.colours, read.triangles, read.lamps, read.highest));
            Assert.Less(new DirectoryInfo(at).GetFiles().Sum(f => f.Length), 300000);
        }
        finally
        {
            WorkKept.CodeFrom(null);
            (RockKept.Folder, RockKept.Shipped) = (folder, shipped);
            if (Directory.Exists(at)) Directory.Delete(at, true);
        }
    }

    [Test]
    public void WhatIsShownIsTheLightStepsOwnPicture()
    {
        var seen = new TownSeen(made.town);
        int most = 0, changes = 0, mostChanges = 0, looks = 0;
        for (float v = 900f; v > -130f; v -= v > 200f ? 40f : 3f)
        {
            var eye = Eye(v > 30f ? 0f : 6f, v);
            float drawnIn = made.town.DrawnIn(eye);
            int changed = seen.Look(eye, drawnIn);
            looks++;
            changes += changed;
            if (looks > 1) mostChanges = Mathf.Max(mostChanges, changed);
            Assert.AreEqual(made.town.Seen(eye).skins.Sum(k => k.Triangles), seen.Triangles(), $"at {v:0} m");
            for (int turn = 0; turn < 360; turn += 45) most = Mathf.Max(most, made.town.InSight(eye, Quaternion.Euler(0f, turn, 0f) * Vector3.forward).triangles);
            Assert.AreEqual(0, seen.Look(eye, drawnIn));
        }
        TestContext.Out?.WriteLine($"{most} triangles at most in sight on the way up; {changes} changes in {looks} looks, {mostChanges} at most in one");
        Assert.LessOrEqual(most, 70000);
    }

    [Test]
    public void TheTernStandsOverTheIsleFromFarOff()
    {
        var summit = made.plan.site.At(NearVillageMade.Summit.x, NearVillageMade.Summit.y);
        float top = made.plan.Ground(summit);
        Assert.Greater(made.far.highest, top + 30f);
        Assert.GreaterOrEqual(made.lamps.Count(l => l.at.y > top + 10f), 5, "the tern's own lamps");
        foreach (var i in new[] { 0, 1 }) Assert.That(made.PostAt(i).y, Is.InRange(-0.1f, 0.8f));
    }
}
