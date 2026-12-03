using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

// The world's shape (B175, IWorldShape) in the core and the Editor: the earth's sphere bends and finds horizons as the drawing did before the dial, to the bit; flat bends nothing and has no horizon; every shape wraps as World does; the reach of low and high islands from the raft and the home hill in clear, damp and foggy air at each radius the user tries, printed; a new game is 2,000 km round (F01; 600 from B181): the horizon 2.8 km from the deck and a 10 m palm top seen from about 9 km, a pace.json from before the dial too, and a save from before the dial keeps the earth's radius.
public class WorldShapeTests
{
    const int Seed = 1;
    static readonly float[] Heights = { 0f, 0.5f, 1f, 1.7f, 2f, 3f, 10f, 30f, 50f, 100f, 150f, 300f, 1000f };
    static readonly float[] Distances = { 0f, 1f, 10f, 100f, 1000f, 2000f, 4200f, 7000f, 30000f, 60000f };

    [Test]
    public void TheEarthBendsAsTheDrawingDidToTheBit()
    {
        var earth = WorldShapes.Of(WorldShapes.EarthKm);
        Assert.AreSame(WorldShapes.Earth, earth);
        Assert.AreEqual(6371000f, WorldShapes.EarthRadius);
        Assert.AreEqual(6371000f, earth.Radius);
        foreach (float h in Heights)
        {
            Assert.AreEqual(Mathf.Sqrt(2f * 6371000f * Mathf.Max(0f, h)), earth.Horizon(h), $"horizon from {h} m");
            Assert.AreEqual(WorldShapes.Now.Horizon(h), Reach.Horizon(h), $"Reach's horizon from {h} m");
            foreach (float d in Distances) Assert.AreEqual(d * d / (2f * 6371000f), earth.Drop(d, h), $"{d} m off at {h} m");
        }
        Assert.AreEqual(0f, earth.Horizon(-3f));
        var s = earth.ForShaders;
        Assert.AreEqual(1f / 6371000f, s.x);
        Assert.AreEqual(6371000f, s.y);
        Assert.AreEqual(1f, s.z);
    }

    [Test]
    public void FlatBendsNothing()
    {
        var flat = WorldShapes.Of(0f);
        Assert.AreSame(WorldShapes.Flat, flat);
        foreach (float h in Heights)
        {
            Assert.IsTrue(float.IsPositiveInfinity(flat.Horizon(h)), $"from {h} m");
            foreach (float d in Distances) Assert.AreEqual(0f, flat.Drop(d, h));
        }
        Assert.AreEqual(0f, flat.ForShaders.x);
        Assert.AreEqual(1f, flat.ForShaders.z);
        Assert.That(flat.ForShaders.y, Is.GreaterThan(WorldShapes.EarthRadius));
    }

    [Test, Category("Smoke")]
    public void ASmallerWorldBendsMore()
    {
        var small = WorldShapes.Of(38f);
        Assert.AreEqual(38000f, small.Radius);
        Assert.AreEqual(Mathf.Sqrt(2f * 38000f * 2f), small.Horizon(2f));
        Assert.AreEqual(1000f * 1000f / (2f * 38000f), small.Drop(1000f, 0f));
        Assert.That(small.Horizon(2f), Is.LessThan(WorldShapes.Of(600f).Horizon(2f)));
    }

    [Test]
    public void EveryShapeWrapsAsTheWorldDoes()
    {
        var a = new Vector2(World.East - 100f, 3f);
        var b = new Vector2(World.West + 50f, -4f);
        foreach (var shape in new[] { WorldShapes.Earth, WorldShapes.Of(38f), WorldShapes.Flat })
        {
            foreach (float x in new[] { World.West - 10f, 0f, World.East + 5000f, 117000f }) Assert.AreEqual(World.Wrap(x), shape.Wrap(x));
            Assert.AreEqual(World.Offset(a, b), shape.Offset(a, b));
        }
    }

    static Air Clear => Air.Of(Air.Clear, 0f, 0f, 0.25f, 0f, 0f, 0f, 0f, Color.white);
    static Air Damp => Air.Of(Air.Clear, 0f, 0f, 0.75f, 0f, 0f, 0f, 0f, Color.white);
    static Air Foggy => Air.Of(Air.Clear, 0f, 0f, 0.9f, 0.002f, 0f, 0f, 0f, Color.white);

    static float SeenTo(IWorldShape shape, Air air, float eye, float top) => Mathf.Min(Mathf.Min(Reach.LowSeenTo, Reach.OverHorizon(shape, eye, top)), Reach.AirSeenTo(air));

    [Test]
    public void TheReachOfIslandsAtEachRadius()
    {
        float hill = IslandPlan.Home(Seed).peak + 1.7f;
        var airs = new (string name, Air air)[] { ("clear", Clear), ("damp", Damp), ("foggy", Foggy) };
        var tops = new[] { 3f, 10f, 30f, 100f };
        var rows = new List<string>();
        foreach (float km in new[] { 6371f, 600f, 38f, 0f })
        {
            var shape = WorldShapes.Of(km);
            foreach (var (from, eye) in new[] { ("raft", 2f), ("home hill", hill) })
                foreach (var (name, air) in airs)
                {
                    string world = km > 0f ? km.ToString("0") + " km" : "flat";
                    var r = new System.Text.StringBuilder($"{world,-8} from the {from,-9} ({eye,5:0.#} m), {name,-5}:");
                    float last = 0f;
                    foreach (float top in tops)
                    {
                        float d = SeenTo(shape, air, eye, top);
                        Assert.That(d, Is.GreaterThanOrEqualTo(last), $"a higher island is seen no nearer ({km} km, {from}, {name}, {top} m)");
                        Assert.That(d, Is.LessThanOrEqualTo(Reach.AirSeenTo(air)));
                        last = d;
                        r.Append($"  {top,3:0} m {d / 1000f,5:0.0} km");
                    }
                    rows.Add(r.ToString());
                }
        }
        foreach (var row in rows) TestContext.Out?.WriteLine(row);
        Assert.That(SeenTo(WorldShapes.Of(600f), Clear, 2f, 10f), Is.EqualTo(Mathf.Sqrt(2f * 600000f * 2f) + Mathf.Sqrt(2f * 600000f * 10f)).Within(1f));
        Assert.That(SeenTo(WorldShapes.Of(38f), Clear, 2f, 3f), Is.LessThan(1000f), "at the honest 38 km a raft is hull-down within a kilometre");
        Assert.AreEqual(Mathf.Min(Reach.LowSeenTo, Reach.AirSeenTo(Clear)), SeenTo(WorldShapes.Flat, Clear, 2f, 3f), "flat: only the air hides");
    }

    [Test]
    public void ANewGameIs2000KmAndASaveFromBeforeTheDialKeepsTheEarth()
    {
        Assert.AreEqual(2000f, WorldShapes.NewGameKm);
        Assert.AreEqual(WorldShapes.NewGameKm, PaceSettings.Default[WorldRadius.Km]);
        var shape = WorldShapes.Of(PaceSettings.Default[WorldRadius.Km]);
        Assert.AreEqual(2000000f, shape.Radius);
        float horizon = shape.Horizon(2f), palm = Reach.OverHorizon(shape, 2f, 10f);
        TestContext.Out?.WriteLine($"a new game: from the deck (eye 2 m) the horizon {horizon:0} m off, a 10 m palm top first seen {palm:0} m off");
        Assert.That(horizon, Is.EqualTo(2828f).Within(1f));
        Assert.That(palm, Is.EqualTo(9153f).Within(2f));
        string json = PaceSettings.Default.ToJson();
        Assert.IsTrue(json.Contains("\"worldRadiusKm\""));
        var without = string.Join("\n", System.Array.FindAll(json.Split('\n'), l => !l.Contains("\"worldRadiusKm\"")));
        var read = PaceSettings.FromJson(without, PaceSettings.Default, out _);
        Assert.AreEqual(WorldShapes.NewGameKm, read[WorldRadius.Km], "a pace.json from before the dial: a new game's");
        var format = new SaveJson();
        var save = new SaveGame { version = SaveGame.Version, pace = PaceSettings.Default.Record, weather = PaceSettings.Default.Kept() };
        string written = format.Write(save);
        var made = SaveGame.Parse(written, format, out _);
        Assert.AreEqual(WorldShapes.NewGameKm, PaceSettings.Of(made.pace, made.weather)[WorldRadius.Km], "a new game's save keeps 2,000 km");
        var before = written.Replace("worldRadiusKm", "aSettingNotYetMade");
        Assert.IsFalse(before.Contains("worldRadiusKm"));
        var older = SaveGame.Parse(before, format, out string problem);
        Assert.AreEqual(WorldShapes.EarthKm, PaceSettings.Of(older.pace, older.weather)[WorldRadius.Km], "a save from before the dial keeps the earth's: " + problem);
        var flat = PaceSettings.Default;
        flat[WorldRadius.Km] = 0f;
        Assert.AreEqual(0f, PaceSettings.FromJson(flat.ToJson(), PaceSettings.Default, out _)[WorldRadius.Km], "flat kept in pace.json");
        Assert.AreEqual(0f, default(PaceSettings).WithKept(flat.Kept())[WorldRadius.Km], "flat kept in a save");
        Assert.AreEqual(0f, flat.Fit()[WorldRadius.Km], "flat fits");
        Assert.AreEqual(600f, PaceSettings.FromFlags(new[] { "-world-radius-km", "600" }, "-", PaceSettings.Default, out bool any)[WorldRadius.Km]);
        Assert.IsTrue(any);
        Assert.AreSame(WorldShapes.Flat, WorldShapes.Of(flat[WorldRadius.Km]));
    }

    [Test]
    public void TheDialStepsThroughTheRadiiToFlat()
    {
        var s = WorldRadius.Km;
        Assert.AreEqual(4000f, s.Down(WorldShapes.EarthKm));
        Assert.AreEqual(20000f, s.Up(WorldShapes.EarthKm));
        Assert.AreEqual(0f, s.Down(0.5f));
        Assert.AreEqual(0.5f, s.Up(0f));
        Assert.AreEqual(38f, s.Down(60f));
        Assert.AreEqual(600f, s.Up(300f));
        var inv = System.Globalization.CultureInfo.InvariantCulture;
        Assert.AreEqual("world 6,371 km", string.Format(inv, s.shown, 6371f));
        Assert.AreEqual("world 0.5 km", string.Format(inv, s.shown, 0.5f));
        Assert.AreEqual("world flat", string.Format(inv, s.shown, 0f));
    }

    [Test]
    public void ThePaceHandsItsRadiusToTheWorldsShape()
    {
        var was = Pace.Settings;
        Assert.AreEqual(was[WorldRadius.Km], WorldShapes.Km);
        var small = was;
        small[WorldRadius.Km] = 600f;
        try
        {
            Pace.Use(small);
            Assert.AreEqual(600f, WorldShapes.Km);
            Assert.AreEqual(600000f, WorldShapes.Now.Radius);
        }
        finally
        {
            Pace.Use(was);
        }
        Assert.AreEqual(was[WorldRadius.Km], WorldShapes.Km);
    }
}
