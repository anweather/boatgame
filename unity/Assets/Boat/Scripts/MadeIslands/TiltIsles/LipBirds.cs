using UnityEngine;

// The birds that hang along an edge while the wind comes up it (brief 441, LipWind): each in its own place in one line, an arm's length or a few before the lip and about as high as whoever lies there, facing the wind, where the air rises as fast as a bird sinks; it slides a hand's width and beats no wing. In less wind than lifts them they are not there, and from a gale on they lie lower, under the lip. Where bird k is, by the wind and the shared clock.
public sealed class LipBirds
{
    public const float Sinks = 0.9f, HangsFrom = 1.3f, Apart = 17f, Sways = 0.12f;

    readonly TiltIsle isle;
    readonly LipWind wind;

    public LipBirds(TiltIsle isle, LipWind wind) => (this.isle, this.wind) = (isle, wind);

    public int Many => Mathf.FloorToInt(1.5f * isle.wide / Apart);

    public bool Hangs(int k, Vector2 open, double now, out Vector3 at, out float heading)
    {
        float Own(int c) => Seeded.Unit(isle.seed, k, c, 4417);
        float z = isle.lip.y + (k - Many / 2) * Apart + (k == Many / 2 ? 1.4f : (Own(0) - 0.5f) * 0.7f * Apart);
        var lip = new Vector2(isle.West(z), z);
        var way = isle.Outward(lip);
        if (k == Many / 2) lip = isle.lip;
        float before = k == Many / 2 ? 2.9f : Mathf.Lerp(1.2f, 6f, Own(1) * Own(1)), t = (float)(now % 3600.0), sway = Sways * Mathf.Sin(t * Mathf.Lerp(0.5f, 0.9f, Own(2)) + 6.28f * Own(3));
        var flat = lip + way * (before + 0.5f * sway);
        float over = k == Many / 2 ? 0.55f : Mathf.Lerp(0.7f, 5f, Own(4));
        at = new Vector3(flat.x, isle.LipOver(flat) + over + sway, flat.y);
        heading = IslandShape.Bearing(-open);
        return Mathf.Abs(z) < 0.85f * isle.wide && wind.At(at, open).y > HangsFrom * Sinks;
    }
}
