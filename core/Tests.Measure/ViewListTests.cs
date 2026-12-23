// The views the game takes pictures of (T52, ViewList): every views file in tools/ reads, each view's weather goes where it should, the pictures a rocking view and a view taken apart make, what a valley view does to the isle's cells, a calm disc held ahead, the lee's and the calm disc's views as far from their edges as their names say, and a mistake in a line is said rather than passed over.
using System.IO;
using System.Linq;
using NUnit.Framework;

public class ViewListTests
{
    static string Repo()
    {
        var d = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
        while (d != null && !File.Exists(Path.Combine(d.FullName, "tools", "check", "golden-views.txt"))) d = d.Parent;
        Assert.That(d, Is.Not.Null, "the repo's root");
        return d.FullName;
    }

    [Test]
    public void EveryViewsFileReads()
    {
        foreach (var name in new[] { "check/golden-views.txt", "views/far/horizon-views.txt", "views/near/near-views.txt", "views/far/f32-film-views.txt", "views/far/f33-height-views.txt", "views/near/l13-views.txt", "views/near/valley-fire-views.txt", "views/sky/f37-flying-views.txt", "views/far/f36-fog-bank-views.txt", "measure/land/survey-views.txt", "views/far/f23-crest-views.txt", "views/far/f23-film-views.txt", "views/sea/e1183-wind-shadow-views.txt", "views/sea/e1295-calm-disc-views.txt" })
        {
            var file = Path.Combine(Repo(), "tools", name);
            if (!File.Exists(file)) continue;
            var views = ViewList.Parse(File.ReadAllText(file));
            Assert.That(views, Is.Not.Empty, name);
            Assert.That(views.Select(v => v.name).Distinct().Count(), Is.EqualTo(views.Count), name + ": each name once");
        }
    }

    [Test]
    public void TheGoldenViewsAre24()
    {
        var views = ViewList.Parse(File.ReadAllText(Path.Combine(Repo(), "tools", "check", "golden-views.txt")));
        Assert.That(views.Count, Is.EqualTo(24));
        var storm = views.Single(v => v.name == "storm-edge");
        Assert.That(storm.storm, Is.True);
        Assert.That(storm.stormKm, Is.EqualTo(6.4f));
        Assert.That(storm.stormBearing, Is.EqualTo(35f));
        Assert.That(storm.stormSize, Is.EqualTo(0.8f));
        Assert.That(storm.loose, Is.EqualTo(1.6f));
        Assert.That(storm.sky["humidity"], Is.EqualTo(0.3f));
        var grey = views.Single(v => v.name == "grey-day");
        Assert.That(ViewList.Sky(grey, 0f).overcast, Is.EqualTo(0.8f));
        Assert.That(views.Single(v => v.name == "whitecaps").wind, Is.EqualTo(4f));
        Assert.That(views.Single(v => v.name == "fog-bank").fog, Is.EqualTo(0.6f));
        Assert.That(views.Single(v => v.name == "horizon-noon").with, Is.EqualTo("figure"));
    }

    [Test]
    public void ARockingViewTakenApartMakesNinePictures()
    {
        var v = ViewList.Parse("mast-noon 12 deck bow 2 60 rock=1,apart=1,as=camera,detail=0,world=2000,layer=far mast -").Single();
        Assert.That(v.Rocks, Is.True);
        Assert.That(v.detail, Is.EqualTo(0));
        Assert.That(v.worldKm, Is.EqualTo(2000f));
        Assert.That(v.layer, Is.EqualTo("far"));
        Assert.That(v.Pictures().ToArray(), Is.EqualTo(new[]
        {
            "mast-noon-1", "mast-noon-1-without", "mast-noon-1-outline",
            "mast-noon-2", "mast-noon-2-without", "mast-noon-2-outline",
            "mast-noon-3", "mast-noon-3-without", "mast-noon-3-outline",
        }));
        Assert.That(ViewList.Parse("flat 12 sea:300,2 out 0 60 world=flat - -").Single().worldKm, Is.EqualTo(0f));
        Assert.That(ViewList.Parse("one 12 sea:300,2 out 0 60 - - -").Single().Pictures().ToArray(), Is.EqualTo(new[] { "one" }));
    }

    [Test, Category("Smoke")]
    public void ASwimmerUnderTheSeaIsNeitherFlownNorACamera()
    {
        var v = ViewList.Parse("under-3m 12 sea:300,-3 out 0 60 as=swimmer - -").Single();
        Assert.That(v.swimmer, Is.True);
        Assert.That(v.flown, Is.False);
        Assert.That(ViewList.Parse("a 12 sea:300,2 out 0 60 as=flown - -").Single().swimmer, Is.False);
        Assert.Throws<System.FormatException>(() => ViewList.Parse("a 12 sea:300,2 out 0 60 as=diver - -"));
    }

    [Test, Category("Smoke")]
    public void AValleyViewSaysWhatIsDoneToTheCellsWhereAndForHowLong()
    {
        var v = ViewList.Parse("valley-fire-20 12 valley:150,-200,1.7 315 2 60 as=flown,cells=fire@180:-230:20 - -").Single();
        Assert.That(v.cells, Is.EqualTo("fire"));
        Assert.That(v.cellsAt.x, Is.EqualTo(180f));
        Assert.That(v.cellsAt.y, Is.EqualTo(-230f));
        Assert.That(v.cellsSeconds, Is.EqualTo(20f));
        Assert.That(ViewList.Parse("a 12 sea:300,2 out 0 60 - - -").Single().cells, Is.Null);
        Assert.Throws<System.FormatException>(() => ViewList.Parse("a 12 sea:300,2 out 0 60 cells=flood@1:2:3 - -"));
        Assert.Throws<System.FormatException>(() => ViewList.Parse("a 12 sea:300,2 out 0 60 cells=fire@1:2 - -"));
    }

    [Test]
    public void AFilmedViewHasSixtyFramesASecondInItsOwnFolder()
    {
        var v = ViewList.Parse("f32-dock-noon 12 dock:-30,1.7 out 0 60 wind=1,film=20 - -").Single();
        Assert.That(v.Films, Is.True);
        Assert.That(v.FilmFrames, Is.EqualTo(1200));
        Assert.That(v.FilmFolder, Is.EqualTo("f32-dock-noon-film"));
        Assert.That(v.Pictures().ToArray(), Is.EqualTo(new[] { "f32-dock-noon" }));
        Assert.That(ViewList.Parse("one 12 sea:300,2 out 0 60 - - -").Single().FilmFrames, Is.EqualTo(0));
    }

    [Test]
    public void AFilmFliesLevelAlongItsYaw()
    {
        var v = ViewList.Parse("f37-fly 12 sea:2000,400 90 0 60 as=flown,film=20,fly=360 - -").Single();
        Assert.That(v.fly, Is.EqualTo(360f));
        var after = v.FlownIn(60, 90f);
        Assert.That(after.x, Is.EqualTo(360f).Within(0.01f));
        Assert.That(after.y, Is.EqualTo(0f));
        Assert.That(after.z, Is.EqualTo(0f).Within(0.01f));
        Assert.That(ViewList.Parse("one 12 sea:300,2 out 0 60 film=2 - -").Single().FlownIn(60, 0f).magnitude, Is.EqualTo(0f));
    }

    [Test]
    public void ASurveysViewDriftsOverItsIslandForTwentySeconds()
    {
        var v = ViewList.Parse(File.ReadAllText(Path.Combine(Repo(), "tools", "measure/land/survey-views.txt")));
        Assert.That(v.Count, Is.EqualTo(IslandSurvey.Count));
        Assert.That(v.All(x => x.drift && x.FilmFrames == 1200 && x.pitch == -45f && x.place.StartsWith("survey:")), Is.True);
        Assert.That(ViewList.Parse("a 12 survey:0 survey -45 60 film=20 - -").Single().drift, Is.False);
    }

    [Test]
    public void ASurveysArrivalComesBeforeItsDrift()
    {
        Assert.That(ViewList.Parse("a 12 survey:5 survey -45 60 film=20,drift=1,arrive=20 - -").Single().ArriveFrames, Is.EqualTo(1200));
        Assert.That(ViewList.Parse("a 12 survey:5 survey -45 60 film=20,arrive=20 - -").Single().ArriveFrames, Is.EqualTo(0));
        Assert.That(ViewList.Parse("a 12 survey:5 survey -45 60 film=20,drift=1 - -").Single().ArriveFrames, Is.EqualTo(0));
    }

    [Test]
    public void ACalmDiscIsHeldAhead()
    {
        var v = ViewList.Parse("disc 12 sea:300,2 out 0 60 wind=2,calm=0.5@90:3 - -").Single();
        Assert.That(v.calm, Is.True);
        Assert.That((v.calmKm, v.calmBearing, v.calmAcross), Is.EqualTo((0.5f, 90f, 3f)));
        Assert.That(ViewList.Parse("disc 12 sea:300,2 out 0 60 calm=2@0 - -").Single().calmAcross, Is.EqualTo(5f));
        Assert.That(ViewList.Parse("a 12 sea:300,2 out 0 60 - - -").Single().calm, Is.False);
        Assert.Throws<System.FormatException>(() => ViewList.Parse("a 12 sea:300,2 out 0 60 calm=2 - -"));
        Assert.Throws<System.FormatException>(() => ViewList.Parse("a 12 sea:300,2 out 0 60 calm=2:5@0 - -"));
    }

    static UnityEngine.Vector2 EyeOf(ViewSpec v)
    {
        var at = v.place.Substring("xyz:".Length).Split(',').Select(n => float.Parse(n, System.Globalization.CultureInfo.InvariantCulture)).ToArray();
        return new UnityEngine.Vector2(at[0], at[2]);
    }

    static float MetresInTheName(ViewSpec v) => v.name.EndsWith("500m") ? 500f : v.name.EndsWith("1km") ? 1000f : v.name.EndsWith("2km") ? 2000f : float.NaN;

    [Test]
    public void TheLeesViewsStandAsFarFromItsEdgeAsTheySay()
    {
        var home = WindShadow.Of(new IslandSeen(new IslandWorld(new IslandOptions(homeGrown: true)).Home(1)));
        var north = new UnityEngine.Vector2(0f, 1f);
        var west = new UnityEngine.Vector2(-1f, 0f);
        int judged = 0;
        foreach (var v in ViewList.Parse(File.ReadAllText(Path.Combine(Repo(), "tools", "views/sea/e1183-wind-shadow-views.txt"))))
        {
            Assert.That(v.windTo, Is.EqualTo(0f), v.name);
            float off = MetresInTheName(v);
            if (float.IsNaN(off)) continue;
            var eye = EyeOf(v);
            Assert.That(v.yaw, Is.EqualTo("270"), v.name);
            Assert.That(WindShadow.At(home, north, eye).share, Is.EqualTo(1f), v.name + ": the eye in the open wind");
            Assert.That(WindShadow.At(home, north, eye + west * off).share, Is.EqualTo(1f - 0.5f * (1f - WindShadow.Lowest)).Within(0.01f), v.name + ": the middle of the soft edge");
            Assert.That(WindShadow.At(home, north, eye + west * (off + 500f)).share, Is.EqualTo(WindShadow.Lowest).Within(1e-3f), v.name + ": the lee past it");
            judged++;
        }
        Assert.That(judged, Is.EqualTo(6));
    }

    [Test]
    public void TheCalmDiscsViewsStandAsFarFromItsEdgeAsTheySay()
    {
        int judged = 0;
        foreach (var v in ViewList.Parse(File.ReadAllText(Path.Combine(Repo(), "tools", "views/sea/e1295-calm-disc-views.txt"))))
        {
            Assert.That(v.calm, Is.True, v.name);
            float off = MetresInTheName(v);
            if (float.IsNaN(off)) continue;
            var eye = EyeOf(v);
            var disc = CalmDiscs.HeldOff(eye, v.calmKm, v.calmBearing, v.calmAcross);
            Assert.That((disc.born - eye).magnitude - disc.radius, Is.EqualTo(off).Within(0.1f), v.name);
            Assert.That(disc.born.y - eye.y, Is.EqualTo(off + 2500f).Within(0.1f), v.name + ": straight ahead, to the north");
            judged++;
        }
        Assert.That(judged, Is.EqualTo(6));
    }

    [Test]
    public void AMistakeIsSaid()
    {
        Assert.Throws<System.FormatException>(() => ViewList.Parse("a 12 sea:300,2 out 0 60 humdity=0.4 - -"));
        Assert.Throws<System.FormatException>(() => ViewList.Parse("a 12 sea:300,2 out 0 60 layer=middle - -"));
        Assert.Throws<System.FormatException>(() => ViewList.Parse("a 12 sea:300,2 out 0 60 - boat -"));
        Assert.Throws<System.FormatException>(() => ViewList.Parse("a noon sea:300,2 out 0 60 - - -"));
        Assert.Throws<System.FormatException>(() => ViewList.Parse("a 12 sea:300,2 out 0 60 storm=12 - -"));
    }

    [Test]
    public void TheCitysFilmsReadAtItsQuay()
    {
        var views = ViewList.Parse(File.ReadAllText(Path.Combine(Repo(), "tools", "views", "far", "f36-city-film-views.txt")));
        Assert.That(views, Is.Not.Empty);
        Assert.That(views.All(v => v.place.StartsWith("quay:") && v.Films), Is.True);
        Assert.That(views.Select(v => v.name).Distinct().Count(), Is.EqualTo(views.Count));
    }

    [Test]
    public void AFilmTurnsAndKeepsItsFramesWhole()
    {
        var v = ViewList.Parse("f36-turn 12 quay:-20,3.2 out-30 0 60 png=1,film=5,turn=12 - -").Single();
        Assert.That(v.TurnedBy(0), Is.EqualTo(0f));
        Assert.That(v.TurnedBy(300), Is.EqualTo(60f).Within(0.001f));
        Assert.That(v.FilmFrame(7), Is.EqualTo("f0007.png"));
        var plain = ViewList.Parse("one 12 sea:300,2 out 0 60 film=2 - -").Single();
        Assert.That(plain.TurnedBy(60), Is.EqualTo(0f));
        Assert.That(plain.FilmFrame(7), Is.EqualTo("f0007.jpg"));
        var slid = ViewList.Parse("f36-slide 12 quay:0,30 0 0 60 film=5,slide=10 - -").Single().FlownIn(60, 0f);
        Assert.That(slid.x, Is.EqualTo(10f).Within(0.001f));
        Assert.That(slid.z, Is.EqualTo(0f).Within(0.001f));
    }

    [Test]
    public void AFilmRisesAndComesDownAgain()
    {
        var v = ViewList.Parse("f23-rise 12 sea:2000,2 out -20 60 as=flown,film=60,rise=498,waves=1 - -").Single();
        Assert.That(v.rise, Is.EqualTo(498f));
        Assert.That(v.waves, Is.True);
        Assert.That(v.Moves, Is.True);
        Assert.That(v.FlownIn(0, 0f).y, Is.EqualTo(0f).Within(1e-4f));
        Assert.That(v.FlownIn((v.FilmFrames - 1) / 2, 0f).y, Is.EqualTo(498f).Within(0.5f));
        Assert.That(v.FlownIn(v.FilmFrames - 1, 0f).y, Is.EqualTo(0f).Within(0.01f));
        Assert.That(v.FlownIn(900, 0f).x, Is.EqualTo(0f));
        Assert.That(ViewList.Parse("one 12 sea:300,2 out 0 60 film=2 - -").Single().Moves, Is.False);
    }
}
