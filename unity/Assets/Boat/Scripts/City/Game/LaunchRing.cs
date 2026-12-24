using UnityEngine;

// One of the waves that open round the crew's ship as she takes the water (-ship-on-the-slip, #1655), in the sea as a meteor's ring is (SeaHeightSources): hulls near by lift on it and the sea's shader draws it. Its way out and its height are the launch's own (SlipLaunch.Ring), from where her stern met the water and when, by the world's clock, so every machine has the same one. It breaks nothing and brings nothing aboard.
public sealed class LaunchRing : ISeaHeightSource
{
    public const int Many = 3;
    public const float Half = 5f, Length = 7f, ShallowTo = 1.2f, Least = 0.01f;
    const double Lasts = 60.0;

    readonly Vector3 middle;
    readonly double wet;
    readonly int number;

    public LaunchRing(Vector3 middle, double wet, int number)
    {
        this.middle = middle;
        this.wet = wet;
        this.number = number;
    }

    public float BreaksOver => 0f;
    public Vector3 CrestVelocity => Vector3.zero;
    public DeckBreak Deck => default;

    public bool Over(double world) => world - wet > Lasts;

    float Raised(float far, double world, out float slope)
    {
        slope = 0f;
        var (out_, high) = SlipLaunch.Ring((float)(world - wet), number);
        float off = far - out_;
        if (high <= 0f || Mathf.Abs(off) >= Half) return 0f;
        float k = 2f * Mathf.PI / Length, wide = Mathf.PI / Half, ring = 0.5f + 0.5f * Mathf.Cos(wide * off);
        slope = high * (-0.5f * wide * Mathf.Sin(wide * off) * Mathf.Cos(k * off) - ring * k * Mathf.Sin(k * off));
        return high * ring * Mathf.Cos(k * off);
    }

    float Far(Vector3 at) => new Vector2(at.x - middle.x, at.z - middle.z).magnitude;

    static float Shallows(float ground, float level) => Mathf.Clamp01((level - ground) / ShallowTo);

    float Shallows(Vector3 at) => Islands.Instance == null ? 1f : Shallows(Islands.Instance.HeightAt(new Vector2(at.x, at.z)), middle.y);

    public float HeightAt(Vector3 at, double world)
    {
        float h = Raised(Far(at), world, out _);
        return h == 0f ? 0f : h * Shallows(at);
    }

    public Vector3 FlowAt(Vector3 at, double world)
    {
        const double moment = 0.05;
        return Vector3.up * (HeightAt(at, world + moment) - HeightAt(at, world - moment)) / (float)(2.0 * moment);
    }

    public float SteepnessAt(Vector3 at, double world)
    {
        Raised(Far(at), world, out float slope);
        return Mathf.Abs(slope);
    }

    public void AddAt(Vector3 at, double world, ref SeaSourceSample sample)
    {
        float h = Raised(Far(at), world, out _);
        if (h == 0f) return;
        if (!sample.groundKnown && Islands.Instance != null)
        {
            sample.ground = Islands.Instance.HeightAt(new Vector2(at.x, at.z));
            sample.groundKnown = true;
        }
        float kept = sample.groundKnown ? Shallows(sample.ground, middle.y) : 1f;
        const double moment = 0.05;
        sample.height += h * kept;
        sample.flow += Vector3.up * ((Raised(Far(at), world + moment, out _) - Raised(Far(at), world - moment, out _)) / (float)(2.0 * moment) * kept);
    }

    public bool Misses(Vector3 least, Vector3 most, double world)
    {
        var (out_, high) = SlipLaunch.Ring((float)(world - wet), number);
        if (high < Least) return true;
        var near = new Vector3(Mathf.Clamp(middle.x, least.x, most.x), 0f, Mathf.Clamp(middle.z, least.z, most.z));
        var far = new Vector3(Mathf.Max(Mathf.Abs(least.x - middle.x), Mathf.Abs(most.x - middle.x)), 0f, Mathf.Max(Mathf.Abs(least.z - middle.z), Mathf.Abs(most.z - middle.z)));
        return Far(near) > out_ + Half + 0.5f || far.magnitude < out_ - Half - 0.5f;
    }

    public bool DrawnRing(double world, out Vector4 place, out Vector4 crest, out Vector4 way, out Vector4 more, out float white)
    {
        var (out_, high) = SlipLaunch.Ring((float)(world - wet), number);
        place = new Vector4(middle.x, middle.z, out_, Half);
        crest = new Vector4(high, 2f * Mathf.PI / Length, out_, 0f);
        way = Vector4.zero;
        more = new Vector4(ShallowTo, 0f, 0f, 0f);
        white = 0f;
        return high >= Least && !Over(world);
    }
}
