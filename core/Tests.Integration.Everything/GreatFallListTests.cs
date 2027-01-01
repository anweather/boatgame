// The PC's list of nine pictures of the great fall (tools/measure/play/tour/great-fall.isle.txt) stands where the fall is with everything on, as the play build has it: the worn hills lead another of the island's rivers over it than the plain ones do.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

[NonParallelizable]
public class GreatFallListTests
{
    static readonly System.Globalization.CultureInfo Plainly = System.Globalization.CultureInfo.InvariantCulture;

    static List<(string name, Vector3 eye, Vector3 toward, float wide, float hour)> Eyes(RiverLand land, MadeIslands source, PlacedIsland p)
    {
        var great = land.great;
        var fall = great.fall;
        float middle = great.Middle, ledge = great.LedgeAt(middle);
        Vector2 On(float along) => great.Out(great.rim.Point(along) + great.rim.Out(along) * great.WayAt(along));
        Vector3 At(Vector2 q, float high) => new(q.x, high, q.y);
        Vector3 Stood(int k, float over = 1.65f) => At(great.way[k], land.At(great.way[k]).ground + over);
        int from = Enumerable.Range(0, great.way.Count).First(k => (great.way[k] - fall.at).magnitude < 75f), near = Enumerable.Range(0, great.way.Count).First(k => (great.way[k] - fall.at).magnitude < 34f);
        var lip = At(fall.at, fall.top - 3f);
        var whole = At(fall.at, (fall.top + fall.foot) * 0.5f);
        var (ship, _) = GreatFallSite.Before(source, 1, 90f).Value;
        var sea = At(ship - p.centre, 5f);
        var behind = At(On(middle), ledge + 1.65f);
        var fireFrom = great.old.On(0.4f, 1.9f);
        var rim = Stood(great.way.Count - 1, 1.65f);
        return new()
        {
            ("great-fall-shore", sea, At(fall.at, fall.top + 6f), 60f, 8.5f),
            ("great-fall-gorge", Stood(from), whole, 60f, 8.5f),
            ("great-fall-close", Stood(near), whole, 70f, 8.5f),
            ("great-fall-behind", behind, At(great.Out(new Vector2(-2f, 24f)), fall.foot + 3f), 70f, 8.5f),
            ("great-fall-old-fire", At(new Vector2(fireFrom.x, fireFrom.z), ledge + 1.5f), great.old.at, 60f, 8.5f),
            ("great-fall-rim", rim, lip, 70f, 8.5f),
            ("great-fall-above", At(great.Out(new Vector2(20f, 60f)), fall.top + 25f), whole, 60f, 12f),
            ("great-fall-low-sun", behind, At(great.Out(new Vector2(-2f, 24f)), fall.foot + 3f), 70f, 18.1f),
            ("great-fall-night", Stood(from), whole, 60f, 21.5f),
        };
    }

    static string Line(string name, Vector3 eye, Vector3 toward, float wide, float hour) => string.Format(Plainly, "see {0} {1:0.0} {2:0.0} {3:0.0} {4:0.0} {5:0.0} {6:0.0} {7:0} {8:0.#}", name, eye.x, eye.y, eye.z, toward.x, toward.y, toward.z, wide, hour);

    static string Listed
    {
        get
        {
            var d = new System.IO.DirectoryInfo(System.AppContext.BaseDirectory);
            while (!System.IO.Directory.Exists(System.IO.Path.Combine(d.FullName, "tools", "measure"))) d = d.Parent;
            return System.IO.Path.Combine(d.FullName, "tools/measure/play/tour/great-fall.isle.txt");
        }
    }

    [Test]
    public void ThePcsPictureListStandsWhereTheFallIs()
    {
        IslandWorld.Use(EverythingOn.Tell(new IslandWorld { OldLand = true, TornFalls = true, GreatFalls = true }));
        var source = MadeIslands.Use();
        var p = source.PlacedIn(1).First(q => q.key == GreatFallSite.KeyOf(source, 1));
        var (shape, sites) = source.SettledOf(1, p);
        var land = IslandRivers.Of(shape, sites, GreatFallSite.GroundOf(shape), null, true).land;
        var eyes = Eyes(land, source, p);
        var lines = new List<string> { "fair", "hour 8.5", string.Format(Plainly, "isle great-fall {0:0.0} {1:0.0} {2:0.0} {3:0.0} {4:0.0}", p.centre.x, p.centre.y, eyes[0].eye.x, eyes[0].eye.y, eyes[0].eye.z) };
        foreach (var (name, eye, toward, wide, hour) in eyes)
        {
            var under = new Vector2(eye.x, eye.z);
            float floor = land.great.UnderTheBed(under, out float along, out _) ? land.great.LedgeAt(along) : land.At(under).ground;
            Assert.That(eye.y - floor, Is.GreaterThan(1.2f), $"{name}: the eye is in the ground");
            lines.Add("place " + name);
            lines.Add(Line(name, eye, toward, wide, hour));
        }
        lines.Add("say done");
        string made = string.Join("\n", lines) + "\n";
        if (System.Environment.GetEnvironmentVariable("GREAT_FALL_LIST") == "1") System.IO.File.WriteAllText(Listed, made);
        Assert.That(System.IO.File.ReadAllText(Listed).Replace("\r", ""), Is.EqualTo(made), "the fall has moved: GREAT_FALL_LIST=1 dotnet test core/Tests.Integration.Everything --filter ThePcsPictureList lays the list anew");
    }

    [Test]
    public void TheIslandStandsInItsOwnShapeBeforeTheShipIsPutThere()
    {
        IslandWorld.Use(EverythingOn.Tell(new IslandWorld { OldLand = true, TornFalls = true, GreatFalls = true }));
        var source = MadeIslands.Use(true);
        try
        {
            int key = GreatFallSite.KeyOf(source, 1);
            var p = source.PlacedIn(1).First(q => q.key == key);
            var stands = source.StandsAhead(1, key);
            var far = IslandFar.For(new IslandSeen(stands), 1);
            TestContext.Out?.WriteLine($"{far.tris.Length / 3} triangles");
            Assert.That(stands.outline, Is.False, "the round hill every island is at first");
            Assert.That(stands.rockAfar, Is.Not.Null, "its cliffs are not asked for");
            var into = new List<IslandPlan>();
            source.In(1, p.i, p.j, into);
            Assert.That(into.Single(q => (q.centre - p.centre).magnitude < 1f).coarse, Is.True, "the game is shown another");
            var (shape, _) = source.SettledOf(1, p);
            float off = 0f;
            int many = 0;
            for (int k = 0; k < 400; k++)
            {
                var local = new Vector2(k % 20 - 9.5f, k / 20 - 9.5f) * 28f;
                float high = shape.Height(local);
                if (high < 1f) continue;
                off += Mathf.Abs(stands.made.Shape(local, out _, out _, out _) - high);
                many++;
            }
            Assert.That(off / many, Is.LessThan(2f), "its hills are elsewhere");
            source.ArrivedAt(1, key);
        }
        finally { MadeIslands.Stop(); }
    }
}
