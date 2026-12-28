using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The hanging side of the city above the clouds as a place in the list: there is no ground under it, so its test ground is an even floor far below that nobody sees or reaches, and what one walks on is PeakRock's stone and the works.
public sealed class PeakHangingGround : ITestGround
{
    public const float Nothing = -60f, Highest = 70f, LostUnder = -9f;
    readonly Dictionary<(int, int), float> stands = new();

    public static readonly Vector3[] Eyes =
    {
        new(153.9f, 4.04f, 87.6f), new(141.5f, 4.04f, 92.4f), new(105.2f, 12.04f, 89.2f), new(75f, 24f, 92.6f), new(78f, 14f, 98.4f),
        new(48.4f, 18.4f, 107.6f), new(26f, 20.03f, 111.2f), new(66.5f, 24.8f, 81f), new(61.4f, 27f, 70.6f), new(155f, 17f, 94f),
    };

    public static readonly PlaceWings Wings = new(new Vector3(40.55f, 20.03f, 106.75f), 270f, new Vector3(33.4f, 20.05f, 111.2f), new Vector3(22f, 20f, 111.2f), new Vector3(20f, 18.5f, 104f), new Vector3(43.5f, 25f, 118.5f), 36.6f, new Vector2(30f, 111f), Vector2.right);

    public static readonly MadePlace[] Places =
    {
        new(PeakHanging.Key, PeakHanging.Settlement, () => new PeakHangingGround(), new PlaceKit(PeakHangingKit.Kinds, PeakHangingKit.Make, PeakHangingKit.Said, PeakHangingKit.Features))
        {
            ways = () => PeakWays.All.Select(w => (w.name, w.line.Select(p => new Vector2(p.x, p.z)).ToArray(), w.half)), heights = () => PeakWays.All.Select(w => (w.name, w.line, w.half)),
            folk = PeakFolk.At, people = () => PeakFolk.Count, dress = PersonDress.Coat, isle = () => new PeakMountain(), begins = (PeakHanging.Again, PeakHanging.AgainFaces), lostUnder = LostUnder,
            lift = new PlaceLift(PeakHangingWorks.BasketPiece, PeakHanging.BasketAt, PeakHangingWorks.BarrelPiece, PeakHanging.BarrelAt, PeakHanging.Axle, PeakHanging.WheelRound, PeakHangingWorks.BasketHalf),
            eyes = Eyes, wings = Wings, colours = PeakColours.All,
            glows = new PlaceGlow[] { new(CityLooks.LampFlame, 1.1f), new(CityLooks.OiledLamp, 0.6f, 11f, reach: 13f), new(CityLooks.Ember, 0.1f, burns: true) },
        },
    };

    static readonly TestPalette Colours = new(new Color(0.4f, 0.42f, 0.26f), new Color(0.6f, 0.54f, 0.36f), new Color(0.7f, 0.63f, 0.48f), new Color(0.52f, 0.47f, 0.38f), new Color(0.44f, 0.4f, 0.33f), new Color(0.46f, 0.43f, 0.37f), new Color(0.26f, 0.27f, 0.25f), new Color(0.4f, 0.38f, 0.34f), new Color(0.8f, 0.77f, 0.7f), new Color(0.66f, 0.61f, 0.52f));

    public string Key => PeakHanging.Key;
    public float Size => 220f;
    public float Water => -20f;
    public float WaterAt(float x, float z) => float.NegativeInfinity;
    public float Folded(float v) => v;
    public TestPalette Palette => Colours;
    public float Height(float x, float z) => Nothing;

    public float Stands(float x, float z)
    {
        var at = (Mathf.RoundToInt(x * 0.5f), Mathf.RoundToInt(z * 0.5f));
        if (stands.TryGetValue(at, out float known)) return known;
        float y = Highest;
        while (y > Nothing && PeakRock.Rock(new Vector3(at.Item1 * 2f, y, at.Item2 * 2f)) <= 0f) y -= 1f;
        return stands[at] = Mathf.Max(y, Nothing);
    }

    public TestLook Look(float x, float z, float height, float slope, float hollow) => new(0f, 0f, 1f, 0f, 0f);
    public TestGroundScatter Scatter() => new();
}
