using System.Collections.Generic;
using System.Globalization;
using System.Text;
using UnityEngine;

// The three places a big moment happens at, as whoever stands there tells them to the machine that decides (PlacesSeen), and what that machine makes of them though it stands kilometres off: where a singer sits on a city's quay and by its gangway, and from it what is seen of the crew there (QuayTold, SongSeen); how the crew's ship lies on the slip, and from it whether a raised hand launches her and where she will rest (SlipTold); the shore the village can be landed on and each one's place on its sand (LandingTold). Places are told in the world's own metres. A text that will not read is no place.
public readonly struct AtTheQuay
{
    public readonly int id;
    public readonly Vector3 feet;

    public AtTheQuay(int id, Vector3 feet)
    {
        this.id = id;
        this.feet = feet;
    }
}

public static class PlaceWords
{
    public static StringBuilder And(this StringBuilder s, float v) => s.Append(s.Length > 0 ? " " : "").Append(v.ToString("0.###", CultureInfo.InvariantCulture));

    public static StringBuilder And(this StringBuilder s, Vector3 v) => s.And(v.x).And(v.y).And(v.z);

    public static StringBuilder And(this StringBuilder s, Vector2 v) => s.And(v.x).And(v.y);

    public static float[] Numbers(string text, int many)
    {
        var words = (text ?? "").Split(' ');
        if (words.Length != many) return null;
        var n = new float[many];
        for (int k = 0; k < many; k++)
            if (!float.TryParse(words[k], NumberStyles.Float, CultureInfo.InvariantCulture, out n[k]) || float.IsNaN(n[k]) || float.IsInfinity(n[k])) return null;
        return n;
    }

    public static Vector3 Three(float[] n, int from) => new(n[from], n[from + 1], n[from + 2]);

    public static Vector2 Two(float[] n, int from) => new(n[from], n[from + 1]);
}

public sealed class PlaceRead<T>
{
    readonly System.Func<string, T> reads;
    string text;
    T made;

    public PlaceRead(System.Func<string, T> reads) => this.reads = reads;

    public T Of(string now)
    {
        if (now != text) made = reads(text = now);
        return made;
    }
}

public static class QuayTold
{
    public const float Ear = 16f, ByTheQuay = 45f;

    public static string Under(int seed) => "quay " + seed.ToString(CultureInfo.InvariantCulture) + " ";

    public static string Text(SingerStand s) => new StringBuilder().And(World.Of(s.seat)).And(s.seatTurn).And(World.Of(s.gangway)).And(s.gangwayTurn).ToString();

    public static SingerStand Read(string text) => PlaceWords.Numbers(text, 8) is { } n ? new SingerStand { seat = World.InScene(PlaceWords.Three(n, 0)), seatTurn = n[3], gangway = World.InScene(PlaceWords.Three(n, 4)), gangwayTurn = n[7] } : null;

    public static void Known(PlacesSeen told, int seed, SortedDictionary<int, SingerStand> into)
    {
        into.Clear();
        foreach (var (rest, text) in told.Under(Under(seed)))
            if (int.TryParse(rest, NumberStyles.Integer, CultureInfo.InvariantCulture, out int place) && Read(text) is { } stand) into[place] = stand;
    }

    static float Off(SingerStand s, Vector3 feet) => Mathf.Min((feet - s.seat).magnitude, (feet - s.gangway).magnitude);

    public static int Which(SortedDictionary<int, SingerStand> known, IReadOnlyList<AtTheQuay> crew, IReadOnlyList<Vector3> boats, int waits)
    {
        int best = SongKeeping.Nowhere;
        float least = float.PositiveInfinity;
        foreach (var (place, stand) in known)
        {
            float off = float.PositiveInfinity;
            foreach (var c in crew) off = Mathf.Min(off, Off(stand, c.feet));
            bool by = off < ByTheQuay;
            foreach (var b in boats) by |= (b - stand.gangway).magnitude < ByTheQuay;
            if (!by) continue;
            if (place == waits) return place;
            if (best == SongKeeping.Nowhere || off < least) (best, least) = (place, off);
        }
        return best;
    }

    public static SongSeen Seen(SongSeen s, int place, SingerStand stand, float hourThere, IReadOnlyList<AtTheQuay> crew, BundleIs bundle)
    {
        if (stand == null) return s;
        (s.quay, s.quayHour, s.bundle) = (place, hourThere, bundle);
        float nearest = float.PositiveInfinity;
        for (int k = 0; k < crew.Count; k++)
        {
            var c = crew[k];
            float off = Off(stand, c.feet);
            s.inEar |= off < Ear;
            if (off < nearest) (nearest, s.listener) = (off, c.id);
        }
        return s;
    }
}

public sealed class SlipTold
{
    public const float RaisedWithin = 45f, RaisedFor = 0.8f;

    readonly float headHeight, grade, bed, footDepth;
    public readonly Vector3 at;
    public readonly float turn;
    public readonly SlipLie lie;
    SlipLaunch way;
    float raisedSince = -1f;

    public SlipTold(float headHeight, float grade, float bed, float footDepth, Vector3 at, float turn)
    {
        (this.headHeight, this.grade, this.bed, this.footDepth, this.at, this.turn) = (headHeight, grade, bed, footDepth, at, turn);
        lie = SlipLie.InAYard(headHeight, grade, bed, footDepth);
    }

    public static string Key(int seed) => "slip " + seed.ToString(CultureInfo.InvariantCulture);

    public string Text() => string.Join(" ", System.Array.ConvertAll(new[] { headHeight, grade, bed, footDepth }, v => v.ToString("R", CultureInfo.InvariantCulture))) + " " + new StringBuilder().And(World.Of(at)).And(turn);

    public static SlipTold Read(string text) => PlaceWords.Numbers(text, 8) is { } n && n[1] > 0f ? new SlipTold(n[0], n[1], n[2], n[3], World.InScene(PlaceWords.Three(n, 4)), n[7]) : null;

    static readonly PlaceRead<SlipTold> kept = new(Read);

    public static SlipTold Heard(PlacesSeen told, int seed) => kept.Of(told.Of(Key(seed)));

    public SlipLaunch Way => way ??= new SlipLaunch(lie);

    public Quaternion Facing => Quaternion.Euler(0f, turn, 0f);

    public Vector3 Her => at + Facing * lie.World(Vector3.zero);

    public Vector3 Bench => at + Facing * lie.World(SlipTallies.CoinsAt);

    public Vector3 Rests => at + Facing * Way.Last.at;

    public (Vector3 at, Quaternion turn) Pose(float t)
    {
        var p = Way.At(t);
        return (at + Facing * p.at, Facing * p.Turn);
    }

    public bool Launches(ShipStory story, bool whole, float hourThere, double now, float clock, IEnumerable<Vector3> raised)
    {
        bool up = false;
        if (SlipGrowth.MayLaunch(story, whole, hourThere))
            foreach (var feet in raised) up |= (feet - Her).magnitude < RaisedWithin;
        if (!up)
        {
            raisedSince = -1f;
            return false;
        }
        if (raisedSince < 0f) raisedSince = clock;
        return clock - raisedSince >= RaisedFor && story.Launch(now, Rests, turn);
    }
}

public sealed class LandingTold
{
    public const float SameWithin = 0.1f;

    public LandedBy land;
    public Vector3[] at;
    public float[] turn;

    public static string Key(int seed) => "shore " + seed.ToString(CultureInfo.InvariantCulture);

    public string Text()
    {
        var s = new StringBuilder().And(land.side).And(land.shore).And(land.inland);
        for (int i = 0; i < at.Length; i++) s.And(World.Of(at[i])).And(turn[i]);
        return s.ToString();
    }

    public static LandingTold Read(string text)
    {
        if (PlaceWords.Numbers(text, 5 + 4 * CarryPlan.Everybody) is not { } n) return null;
        var read = new LandingTold { land = new LandedBy { there = true, side = n[0] < 0f ? -1 : 1, shore = PlaceWords.Two(n, 1), inland = PlaceWords.Two(n, 3) }, at = new Vector3[CarryPlan.Everybody], turn = new float[CarryPlan.Everybody] };
        for (int i = 0; i < read.at.Length; i++) (read.at[i], read.turn[i]) = (World.InScene(PlaceWords.Three(n, 5 + 4 * i)), n[8 + 4 * i]);
        return read;
    }

    static readonly PlaceRead<LandingTold> kept = new(Read);

    public static LandingTold Heard(PlacesSeen told, int seed) => kept.Of(told.Of(Key(seed)));

    public static LandingTold Of(LandedBy land, System.Func<Vector2, float> ground)
    {
        var told = new LandingTold { land = land, at = new Vector3[CarryPlan.Everybody], turn = new float[CarryPlan.Everybody] };
        var here = land;
        here.shore = World.InScene(land.shore);
        AshoreWay.Places(here, ground, told.at, told.turn);
        return told;
    }

    public bool Is(LandedBy other) => other.there && (other.shore - land.shore).magnitude < SameWithin;

    public bool Within(Vector2 shipInTheWorld) => World.Distance(shipInTheWorld, land.shore) < AshoreWay.Farthest;
}
