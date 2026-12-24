using System.Linq;
using UnityEngine;

// The ground of a place cut into the side of the mountain under the city above the clouds (PeakSeats): the harbour in the rain and the two landings of the lift, each in its own metres from its corner, up measured from the sea. It is the mountain's own slope with the shelves cut into it, half a metre fine, and at its edge it goes under the isle's coarser ground, so that no gap is left between the two. The stair's squares are worked out, and so handed to the list of places, only when somebody asks for the way up (HandStairs).
public sealed class PeakStopGround : ITestGround
{
    public const float Dives = 9f, DivesBy = 5f, Apart = 0.04f, Beds = 3.1f;

    public static readonly MadePlace[] Places = PeakStops.All.Select(Made).ToArray();

    static MadePlace Made(PeakStop s) => new(s.key, s.Settlement, () => new PeakStopGround(s), PeakHangingGround.Places[0].kit)
    {
        folk = s.Folk, people = () => s.People, dress = PersonDress.Coat, begins = s.begins, meets = s.run < 0 ? _ => true : look => look is not (WayUpLooks.Needle or WayUpLooks.Fern or WayUpLooks.FernPale or WayUpLooks.Beard), quay = s.quay, eyes = s.eyes, standsOn = PeakHanging.Key, further = s.run < 0 ? (PeakStops.StairKey, () => HandStairs()) : null, sheer = s.run >= 0,
        glows = new PlaceGlow[] { new(CityLooks.LampFlame, 1.1f), new(CityLooks.OiledLamp, 0.6f, 1.7f), new(CityLooks.Ember, 0.1f, burns: true) },
    };

    static readonly System.Lazy<int> handed = new(() =>
    {
        foreach (var s in PeakStops.Reaches) PlaceList.Hand(Made(s));
        return PeakStops.Reaches.Length;
    });

    public static int HandStairs() => handed.Value;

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
        float high = PeakSeats.Made(wx, wz);
        high += Rough(wx, wz, high);
        return high - Apart * ((stop.run + 1) % 3) - DivesBy * (1f - Mathf.SmoothStep(0f, 1f, within / Dives));
    }

    static float Rough(float x, float z, float high)
    {
        float off = PeakStair.Off(x, z, out _) - PeakStair.AtATurn;
        foreach (var s in PeakSeats.All)
            if (s.Within(x, z) > 0f) foreach (var shelf in s.shelves) off = Mathf.Min(off, shelf.Off(x, z));
        foreach (var n in PeakStair.Niches) off = Mathf.Min(off, new Vector2(n.at.x - x, n.at.z - z).magnitude - PeakStair.NicheRound);
        float much = Mathf.Clamp01((off - 0.2f) / 2.2f);
        if (much <= 0f) return 0f;
        float turned = high + 1.4f * PeakRock.Noise(x / 11f, 0f, z / 11f, 313), bed = turned / Beds, part = bed - Mathf.Floor(bed), ledge = (Mathf.SmoothStep(0f, 1f, (part - 0.5f) / 0.5f) - part) * Beds;
        return much * Mathf.Max(-0.4f, 0.75f * ledge + 0.7f + 0.8f * PeakRock.Noise(x / 3.7f, 0f, z / 3.7f, 314) + 0.35f * PeakRock.Noise(x / 1.4f, 0f, z / 1.4f, 315));
    }

    float Off(float x, float z) => stop.run >= 0 ? PeakStair.Off(stop.seat.corner.x + x, stop.seat.corner.y + z, out _) - PeakStair.Half : stop.seat.shelves.Min(s => s.Off(stop.seat.corner.x + x, stop.seat.corner.y + z));

    public TestLook Look(float x, float z, float height, float slope, float hollow)
    {
        float trodden = Mathf.Clamp01(stop.run < 0 ? -Off(x, z) * 0.7f : (0.4f - Off(x, z)) * 2.5f), bare = Mathf.Clamp01(Mathf.InverseLerp(1.1f, 2f, slope + 0.35f * PeakRock.Noise(x / 7f, 0f, z / 7f, 311)) + Mathf.InverseLerp(900f, 1500f, height));
        float worn = Mathf.Clamp01(trodden * (stop.run < 0 ? 0.85f + 0.4f * PeakRock.Noise(x / 3f, 0f, z / 3f, 312) : 1f));
        return new TestLook(0f, 0f, 0.35f * worn, Mathf.Max(0.12f * (1f - bare) * (1f - worn), 0.65f * worn), 0.8f, 0.1f * (1f - bare), bare * (1f - worn));
    }

    public TestGroundScatter Scatter() => new();
}
