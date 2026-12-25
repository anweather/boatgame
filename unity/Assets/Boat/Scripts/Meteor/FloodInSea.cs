using System.Collections.Generic;
using UnityEngine;

// A great wave's run up the beach put into the sea beside the wave itself (SeaFlood; SeaHeightSources), so whatever floats, wades or lies ashore there has its water; found once where the wave first meets land (SeaLandfall). Kept as long as it runs, for whoever has boats lying on that shore (BoatsLeftAshore).
public sealed class FloodInSea : ISeaHeightSource
{
    public const float RingReach = 110f, RingWide = 70f, RogueReach = 260f, RogueWide = 95f, RogueHalf = 60f, Looks = 90f;

    public readonly SeaFlood flood;

    readonly RingInSea ring;

    FloodInSea(SeaFlood flood, RingInSea ring)
    {
        this.flood = flood;
        this.ring = ring;
    }

    public static void Of(RingInSea ring)
    {
        var islands = Islands.Instance;
        if (islands == null) return;
        var wave = ring.Rise.Wave;
        float Ground(Vector2 p) => islands.HeightAt(p) is var h && h > -200f ? h : -200f;
        var from = new Vector2((float)wave.X, (float)wave.Z);
        Vector2? shore;
        if (wave.RunsIn)
        {
            var way = new Vector2((float)wave.Focus.WayX, (float)wave.Focus.WayZ);
            shore = SeaLandfall.Ahead(Ground, from + way * ((float)wave.StartRadius * 0.3f), -way, RogueHalf, RogueReach);
        }
        else shore = SeaLandfall.Nearest(Ground, from, RingReach);
        if (shore is not { } at) return;
        double begins = wave.StartTick / (double)wave.TicksPerSecond, ends = Mathf.Min((float)(wave.EndSeconds - begins), Looks) + begins;
        var flood = SeaLandfall.Of(Ground, at, from, Mathf.Max(1f, ring.ShallowDepth), wave.RunsIn ? RogueWide : RingWide, (p, t) => (float)ring.Rise.HeightAt(p.x, p.y, t), begins, ends, wave.RunsIn, (float)wave.PhaseSpeed);
        if (!flood.Any) return;
        SeaHeightSources.Add(new FloodInSea(flood, ring));
        SeaFloods.Told(flood);
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "FLOOD comes ashore at ({0:0}, {1:0}), {2:0.0} m high at {3:0.0} s", at.x, at.y, flood.high, flood.peaks));
    }

    static (float offshore, Vector2 shoreward) Shore(Vector2 p)
    {
        var islands = Islands.Instance;
        var bed = islands != null ? islands.BedAt(p) : default;
        return bed.present ? bed.ShoreAt(p) : (1000f, Vector2.zero);
    }

    public bool Over(double world) => flood.Over(world);

    bool Reaches(Vector3 at, double world) => world >= flood.Begins && (new Vector2(at.x, at.z) - flood.at).sqrMagnitude <= flood.Reach * flood.Reach;

    public float HeightAt(Vector3 at, double world) => Reaches(at, world) ? Over(at, world, ring.HeightAt(at, world)) : 0f;

    float Over(Vector3 at, double world, float wave)
    {
        var p = new Vector2(at.x, at.z);
        return flood.HeightAt(p, Shore(p).offshore, world, wave);
    }

    public Vector3 FlowAt(Vector3 at, double world)
    {
        if (!Reaches(at, world)) return Vector3.zero;
        var p = new Vector2(at.x, at.z);
        var (offshore, shoreward) = Shore(p);
        var flow = flood.FlowAt(p, offshore, shoreward, world);
        return new Vector3(flow.x, 0f, flow.y);
    }

    public void AddAt(Vector3 at, double world, ref SeaSourceSample sample)
    {
        if (!Reaches(at, world)) return;
        sample.height += Over(at, world, sample.height);
        sample.flow += FlowAt(at, world);
    }

    public bool Misses(Vector3 least, Vector3 most, double world) =>
        world < flood.Begins || flood.Over(world) || most.x < flood.at.x - flood.Reach || least.x > flood.at.x + flood.Reach || most.z < flood.at.y - flood.Reach || least.z > flood.at.y + flood.Reach;

    public bool DrawnRing(double world, out Vector4 place, out Vector4 crest, out Vector4 way, out Vector4 more, out float white)
    {
        place = crest = way = more = Vector4.zero;
        white = 0f;
        return false;
    }

    public float SteepnessAt(Vector3 at, double world) => 0f;

    public float BreaksOver => 0f;

    public Vector3 CrestVelocity => Vector3.zero;

    public DeckBreak Deck => default;
}
