// How a made island's land is painted (F42, K02), near and far: its water drawn as water and its sea floor as none of its land, its grass and fields toned to the hand-made islands' softer light, but a beach and a pale rock (chalk, snow, salt, bone) as they are, its paths and its sand's edge handed on, and the same colour from afar as from near.
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class MadeLooksTests
{
    sealed class OneLook : IMadeGround
    {
        public MadeLook look;
        public Color colour;
        public float sand;
        public Vector3 way;

        public float Shape(Vector2 local, out float coral, out float rock, out float ashore) => coral = rock = ashore = 0f;
        public MadeLook UnderAt(Vector2 local, out float at) { at = sand; return look; }
        public Vector3 WayAt(Vector2 local) => way;
        public Color Look(MadeLook l) => colour;
        public Color Look(MadeLook l, Vector2 local) => colour;
        public Color LookAt(Vector2 local) => colour;
        public MadeLook GroundAt(Vector2 local) => look;
        public Color Stone(IslandRocks.Kind kind) => colour;
        public float Peak => 10f;
        public IReadOnlyList<WornPath> WornPaths(int seed) => new List<WornPath>();
    }

    static readonly Color Grass = new(0.35f, 0.6f, 0.2f, 1f), Chalk = new(0.95f, 0.94f, 0.9f, 1f), Yellow = new(1f, 0.9f, 0.3f, 1f);

    static float Light(Color c) => 0.2126f * c.r + 0.7152f * c.g + 0.0722f * c.b;

    static void Alike(Color asked, Color got, string what)
    {
        Assert.AreEqual(asked.r, got.r, 1e-4f, what);
        Assert.AreEqual(asked.g, got.g, 1e-4f, what);
        Assert.AreEqual(asked.b, got.b, 1e-4f, what);
    }

    static Color Near(MadeLook look, Color colour, out bool water, out Vector4 over, float sand = 0f, Vector3 way = default) =>
        MadeLooks.Drawn(new OneLook { look = look, colour = colour, sand = sand, way = way }, Vector2.zero, out water, out over);

    [Test]
    public void AFootpathIsThePathKitsToDrawAndAStreetTheGrounds()
    {
        Near(MadeLook.Low, Grass, out _, out var path, 0f, new Vector3(1f, 0f, 1.2f));
        Assert.AreEqual(0f, path.z, "no second path is painted, halfway between two legs of a hairpin");
        Near(MadeLook.Low, Grass, out _, out var street, 0f, new Vector3(1f, 0f, 3f));
        Assert.AreEqual(3f + MadeLooks.WayShown, street.z, 1e-4f);
    }

    [Test]
    public void ALakeAndARiverAreWaterAndNothingElseIs()
    {
        foreach (MadeLook look in System.Enum.GetValues(typeof(MadeLook)))
        {
            Near(look, Grass, out bool water, out _);
            Assert.AreEqual(look == MadeLook.Lake || look == MadeLook.River, water, look.ToString());
        }
    }

    [Test]
    public void GrassIsTonedToHalfItsLightAndKeepsItsHue()
    {
        Color own = Grass.linear, drawn = Near(MadeLook.Low, Grass, out _, out _);
        Assert.AreEqual(Light(own) * 0.5f, Light(drawn), 1e-3f, "half its light");
        Assert.Greater(drawn.g, drawn.r);
        Assert.Greater(drawn.r, drawn.b);
        Assert.Less((drawn.g - drawn.b) / Light(drawn), (own.g - own.b) / Light(own), "a little greyer");
        Assert.Greater((drawn.g - drawn.b) / Light(drawn), (own.g - own.b) / Light(own) * 0.6f, "still green");
    }

    [Test]
    public void ABeachWaterAndPaleRockKeepTheirOwnColour()
    {
        Alike(Yellow.linear, Near(MadeLook.Beach, Yellow, out _, out _), "a beach");
        Alike(Grass.linear, Near(MadeLook.Lake, Grass, out _, out _), "a lake");
        Alike(Chalk.linear, Near(MadeLook.Cliff, Chalk, out _, out _), "a chalk cliff");
        Assert.IsTrue(MadeLooks.Pale(Chalk));
        Assert.IsFalse(MadeLooks.Pale(Yellow), "a bright yellow is not pale");
        Assert.IsFalse(MadeLooks.Pale(new Color(0.5f, 0.5f, 0.5f, 1f)), "a grey stone is not pale");
    }

    [Test]
    public void OnlyTheLandIsPaintedAndOnlyTheGrainedLandGrained()
    {
        Assert.AreEqual(0f, Near(MadeLook.Sea, Grass, out _, out _).a, "the sea's floor is no land's colour");
        Assert.AreEqual(1f, Near(MadeLook.Beach, Yellow, out _, out _).a);
        Assert.AreEqual(1f, Near(MadeLook.Cliff, Chalk, out _, out _).a);
        Assert.AreEqual(2f, Near(MadeLook.Low, Grass, out _, out _).a);
    }

    [Test]
    public void ItsPathsAndTheEdgeOfItsSandAreHandedOn()
    {
        Near(MadeLook.Low, Grass, out _, out var over, 2f, new Vector3(0.3f, 0.4f, 2.5f));
        Assert.AreEqual(0.3f, over.x, 1e-6f);
        Assert.AreEqual(0.4f, over.y, 1e-6f);
        Assert.AreEqual(2.5f + MadeLooks.WayShown, over.z, 1e-6f);
        Assert.AreEqual(2f + MadeLooks.SandShown, over.w, 1e-6f);
        Near(MadeLook.Low, Grass, out _, out var none, 500f);
        Assert.AreEqual(0f, none.z, "no path here");
        Assert.AreEqual(MadeLooks.SandHeld + MadeLooks.SandShown, none.w, 1e-6f);
        Near(MadeLook.Low, Grass, out _, out var out2, -500f);
        Assert.Greater(out2.w, 0f, "far from any sand still says so");
    }

    [Test]
    public void FromAfarItIsItsOwnColourAShadeDarkerAndItsGrassAsTheTurfIsLit()
    {
        foreach (var (look, colour) in new[] { (MadeLook.Low, Grass), (MadeLook.Cliff, Chalk), (MadeLook.Beach, Yellow) })
        {
            var near = Near(look, colour, out _, out _);
            var far = MadeLooks.Far(new OneLook { look = look, colour = colour }, Vector2.zero);
            if (MadeLooks.Grained(look, colour)) near = MadeLooks.Turfed(near);
            Alike(new Color(near.r * MadeLooks.FarShade, near.g * MadeLooks.FarShade, near.b * MadeLooks.FarShade), far, look.ToString());
            Assert.AreEqual(1f, far.a);
        }
    }
}
