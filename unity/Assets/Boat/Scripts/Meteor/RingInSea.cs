using UnityEngine;

// A wave group on a ring put into the sea (SeaHeightSources: a meteor's ring, D41, or a rogue wave, X23): the hulls float on its RingRise and the sea's shader draws it. Where the water is shallower than ShallowShare of its length the group's height is taken down with the depth, to nothing on the shore, so it dies in the shallows and never stands on dry land (the user, 2026-11-30: no flood on land for now); the shader does the same by the depth it draws over. A rogue says how steep it stands and the steepness it breaks over (BreaksOver), and its crests' speed and way, so its white water is the boat's as a storm crest's is (Breakers, B286); a meteor's ring breaks nothing alone. A rogue's break comes aboard a deck as its DeckBreak says (X23's steeper wall). The ground under a place is read once a quarter-metre cell and kept while the same islands stand (GroundAt, B378: the island's shape, read twice a sample, was a hull's dearest sum while a ring passed her).
public sealed class RingInSea : ISeaHeightSource
{
    readonly ISea theSea = SeaInScene.Handed;

    public readonly RingRise Rise;
    public readonly float ShallowShare;

    public RingInSea(RingRise rise, double shallowShare, DeckBreak deck = default)
    {
        Rise = rise;
        ShallowShare = (float)shallowShare;
        Deck = deck;
    }

    public DeckBreak Deck { get; }

    public float ShallowDepth => ShallowShare * (float)Rise.Wave.Length;

    public float BreaksOver => Rise.Wave.RunsIn ? (float)Rise.Wave.Focus.BreaksOver : 0f;

    public Vector3 CrestVelocity
    {
        get
        {
            var (x, z) = Rise.CrestVelocity;
            return new Vector3((float)x, 0f, (float)z);
        }
    }

    public bool Over(double world) => Rise.Over(world);

    public float Shallows(Vector3 at)
    {
        var islands = Islands.Instance;
        if (islands == null || ShallowDepth <= 0f) return 1f;
        float ground = GroundAt(islands, at);
        float level = theSea.Level;
        return Mathf.Clamp01((level - ground) / ShallowDepth);
    }

    float Shallows(Vector3 at, ref SeaSourceSample sample)
    {
        var islands = Islands.Instance;
        if (islands == null || ShallowDepth <= 0f) return 1f;
        if (!sample.groundKnown)
        {
            sample.ground = GroundAt(islands, at);
            sample.groundKnown = true;
        }
        return Mathf.Clamp01((theSea.Level - sample.ground) / ShallowDepth);
    }

    public const float GroundCell = 0.25f;
    public const int GroundsKept = 1 << 16;

    static readonly System.Collections.Generic.Dictionary<long, float> grounds = new();
    static Islands groundsOf;
    static int groundsBuilt = -1;

    public static float GroundAt(Islands islands, Vector3 at)
    {
        if (islands != groundsOf || islands.Built != groundsBuilt || grounds.Count >= GroundsKept)
        {
            grounds.Clear();
            groundsOf = islands;
            groundsBuilt = islands.Built;
        }
        long ix = (long)Mathf.Floor(at.x / GroundCell), iz = (long)Mathf.Floor(at.z / GroundCell);
        long key = (ix << 32) ^ (iz & 0xFFFFFFFFL);
        if (grounds.TryGetValue(key, out float ground)) return ground;
        using var cost = Cost.Of("RingInSea.Ground");
        ground = islands.HeightAt(new Vector2((ix + 0.5f) * GroundCell, (iz + 0.5f) * GroundCell));
        grounds[key] = ground;
        return ground;
    }

    public void AddAt(Vector3 at, double world, ref SeaSourceSample sample)
    {
        double exact = Rise.HeightAt(at.x, at.z, world);
        float h = (float)exact;
        sample.height += h == 0f ? 0f : h * Shallows(at, ref sample);
        if (!Rise.Started(world)) return;
        var (x, y, z) = Rise.FlowAt(at.x, at.z, world, exact);
        if (x == 0.0 && y == 0.0 && z == 0.0) return;
        sample.flow += new Vector3((float)x, (float)y, (float)z) * Shallows(at, ref sample);
    }

    public bool Misses(Vector3 least, Vector3 most, double world) =>
        Rise.Wave.Misses(least.x, least.z, most.x, most.z, Rise.TickAt(world - RingRise.Moment), Rise.TickAt(world + RingRise.Moment));

    public float HeightAt(Vector3 at, double world)
    {
        float h = (float)Rise.HeightAt(at.x, at.z, world);
        return h == 0f ? 0f : h * Shallows(at);
    }

    public float SteepnessAt(Vector3 at, double world)
    {
        float s = (float)Rise.SteepnessAt(at.x, at.z, world);
        return s == 0f ? 0f : s * Shallows(at);
    }

    public Vector3 FlowAt(Vector3 at, double world)
    {
        if (!Rise.Started(world)) return Vector3.zero;
        var (x, y, z) = Rise.FlowAt(at.x, at.z, world);
        if (x == 0.0 && y == 0.0 && z == 0.0) return Vector3.zero;
        return new Vector3((float)x, (float)y, (float)z) * Shallows(at);
    }

    public bool DrawnRing(double world, out Vector4 place, out Vector4 crest, out Vector4 way, out Vector4 more)
    {
        bool drawn = Rise.Drawn(world, out var p, out var c, out var w);
        place = new Vector4((float)p.x, (float)p.z, (float)p.middle, (float)p.halfWidth);
        crest = new Vector4((float)c.height, (float)c.perMetre, (float)c.shift, Rise.Wave.RunsIn ? (float)Rise.Wave.Focus.BendRadius : 0f);
        way = new Vector4((float)w.x, (float)w.z, (float)w.tan, (float)w.waist);
        var f = Rise.Wave.Focus;
        float taperFrom = Rise.Wave.RunsIn ? Mathf.Tan((float)((f.SectorDegrees - f.TaperDegrees) * System.Math.PI / 180.0)) / Mathf.Max(1e-6f, (float)w.tan) : 0f;
        more = new Vector4(ShallowDepth, BreaksOver, taperFrom, Rise.Wave.FrontShare < 0.5 ? (float)Rise.Wave.FrontShare : 0f);
        return drawn;
    }
}
