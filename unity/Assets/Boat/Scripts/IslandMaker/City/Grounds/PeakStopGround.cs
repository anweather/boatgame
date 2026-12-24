using System.Linq;
using UnityEngine;

// The ground of a place cut into the side of the mountain under the city above the clouds (PeakSeats): the harbour in the rain and the two landings of the lift, each in its own metres from its corner, up measured from the sea. It is the mountain's own slope with the shelves cut into it, half a metre fine, and at its edge it goes under the isle's coarser ground, so that no gap is left between the two.
public sealed class PeakStopGround : ITestGround
{
    public const float Dives = 9f, DivesBy = 5f;

    public static readonly MadePlace[] Places = PeakStops.All.Select(s => new MadePlace(s.key, s.Settlement, () => new PeakStopGround(s), PeakHangingGround.Places[0].kit)
    {
        folk = s.Folk, people = () => s.People, dress = PersonDress.Coat, begins = s.begins, quay = s.quay, eyes = s.eyes, standsOn = PeakHanging.Key,
        glows = new PlaceGlow[] { new(CityLooks.LampFlame, 1.1f), new(CityLooks.OiledLamp, 0.6f, 1.7f), new(CityLooks.Ember, 0.1f, burns: true) },
    }).ToArray();

    static readonly TestPalette Colours = new(new Color(0.24f, 0.33f, 0.16f), new Color(0.36f, 0.38f, 0.23f), new Color(0.5f, 0.48f, 0.38f), new Color(0.34f, 0.31f, 0.26f), new Color(0.27f, 0.26f, 0.23f), new Color(0.4f, 0.39f, 0.36f), new Color(0.22f, 0.24f, 0.23f), new Color(0.35f, 0.34f, 0.32f), new Color(0.7f, 0.7f, 0.68f), new Color(0.46f, 0.44f, 0.4f));

    readonly PeakStop stop;

    public PeakStopGround(PeakStop stop) => this.stop = stop;

    public string Key => stop.key;
    public float Size => stop.seat.size;
    public float Water => 0f;
    public float WaterAt(float x, float z) => 0f;
    public float Folded(float v) => v;
    public TestPalette Palette => Colours;

    public float Height(float x, float z)
    {
        float wx = stop.seat.corner.x + x, wz = stop.seat.corner.y + z, within = Mathf.Min(Mathf.Min(x, Size - x), Mathf.Min(z, Size - z));
        float high = PeakSeats.Cut(stop.seat, wx, wz, PeakMountain.Natural(wx, wz));
        return high - DivesBy * (1f - Mathf.SmoothStep(0f, 1f, within / Dives));
    }

    float Off(float x, float z) => stop.seat.shelves.Min(s => s.Off(stop.seat.corner.x + x, stop.seat.corner.y + z));

    public TestLook Look(float x, float z, float height, float slope, float hollow)
    {
        float trodden = Mathf.Clamp01(-Off(x, z) * 0.7f), bare = Mathf.Clamp01(Mathf.InverseLerp(1.1f, 2f, slope + 0.35f * PeakRock.Noise(x / 7f, 0f, z / 7f, 311)) + Mathf.InverseLerp(900f, 1500f, height));
        float earth = Mathf.Max(0.12f * (1f - bare), trodden * (0.5f + 0.3f * PeakRock.Noise(x / 3f, 0f, z / 3f, 312)));
        return new TestLook(0f, 0f, 0.3f * trodden, earth * (1f - 0.3f * trodden), 0.8f, 0.1f * (1f - bare), bare * (1f - trodden));
    }

    public TestGroundScatter Scatter() => new();
}
