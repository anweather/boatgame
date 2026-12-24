// The sea as the whole voyage's crew finds it (TheVoyage): the seed's own islands (KnownIsles), its weather read where the boat is (WeatherAhead, Storms), how fast the raft and the ship make good over it in that wind by the speeds measured in the game's own water (docs/research/evenings-to-the-ship/raft-speeds.txt, docs/research/ship-to-the-door/ship-speeds.txt), and how much the hurry may shorten it so near to land (Hurry).
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public sealed class VoyageSea
{
    public const float Knot = 0.5144f, StormWaits = 60f;
    static readonly float[] offs = { 40f, 45f, 50f, 60f, 75f, 90f, 135f, 180f };
    static readonly float[][] raft = { new[] { 0.33f, 1.41f, 2.17f, 3.06f, 3.79f, 4.21f, 4.66f, 3.90f }, new[] { 2.76f, 3.23f, 3.59f, 4.21f, 4.92f, 6.80f, 8f, 8.37f }, new[] { 2.90f, 3.58f, 4.18f, 5.57f, 6.31f, 8.26f, 9.90f, 9.18f } };
    static readonly float[][] ship = { new[] { 1.64f, 2.14f, 2.68f, 3.93f, 5.90f, 7.62f, 8.14f, 5.18f }, new[] { 3.61f, 4.08f, 5.14f, 7.56f, 11.61f, 15f, 16.6f, 12.54f }, new[] { 5.31f, 6.46f, 8.59f, 12.37f, 18.68f, 22.24f, 21.91f, 15.78f } };
    static readonly float[] raftRowed = { 5.68f, 5.15f, 4.29f, 3.51f, 0f }, shipRowed = { 9.8f, 9.46f, 6.23f, 4.18f, 0f };

    static readonly System.Collections.Concurrent.ConcurrentDictionary<int, Lazy<KnownIsles>> known = new();

    public readonly int seed;
    public readonly KnownIsles isles;
    public PaceSettings pace;
    readonly WeatherCells.Systems systems = new();

    public VoyageSea(int seed, PaceSettings pace)
    {
        this.seed = seed;
        this.pace = pace;
        isles = known.GetOrAdd(seed, s => new Lazy<KnownIsles>(() => new KnownIsles(s, PaceSettings.Default))).Value;
    }

    static float Table(float[] row, float off)
    {
        if (off <= offs[0]) return row[0];
        for (int k = 1; k < offs.Length; k++)
            if (off <= offs[k]) return Mathf.Lerp(row[k - 1], row[k], (off - offs[k - 1]) / (offs[k] - offs[k - 1]));
        return row[^1];
    }

    static float Sailed(float[][] rows, float level, float off)
    {
        float best = 0f;
        for (float way = Mathf.Max(off, offs[0]); way <= 180f; way += 5f)
        {
            float at = level < 1f ? level * Table(rows[0], way) : Mathf.Lerp(Table(rows[Mathf.Min(2, (int)level - 1)], way), Table(rows[Mathf.Min(2, (int)level)], way), Mathf.Clamp01(level - (int)level));
            best = Mathf.Max(best, at * Mathf.Cos((way - off) * Mathf.Deg2Rad));
        }
        return best;
    }

    public (float metres, float level) Speed(AskBoat boat, Vector2 at, Vector2 heading, double world)
    {
        var m = WeatherAhead.At(seed, at, world, pace, 0f, Sky.DefaultLatitude, systems);
        var from = m.wind.sqrMagnitude > 1e-6f ? -m.wind.normalized : Vector2.up;
        var oars = boat == AskBoat.Ship ? shipRowed : raftRowed;
        int l = Mathf.Min((int)m.strength, oars.Length - 2);
        float rowed = Mathf.Lerp(oars[l], oars[l + 1], m.strength - l);
        return (Mathf.Max(rowed, Sailed(boat == AskBoat.Ship ? ship : raft, Mathf.Min(m.strength, 3f), Vector2.Angle(heading, from))) * Knot, m.strength);
    }

    public bool StormOver(Vector2 at, double world) => Storms.Weather.Here(seed, at, world, pace, 0f, systems) >= Storms.Weather.Over;

    public float HourAt(double world) => pace.HourAt(world, 0f, World.HomeCentre);

    public int Day(double world) => (int)TalkSettings.Default.Day(world, World.HomeCentre);

    public float Shore(Vector2 at, IEnumerable<KnownIsles.Isle> near)
    {
        float least = float.PositiveInfinity;
        foreach (var i in near) least = Mathf.Min(least, Mathf.Max(0f, KnownIsles.FromShore(i, at)));
        return least;
    }

    public List<KnownIsles.Isle> Along(Vector2 from, Vector2 way)
    {
        float far = way.magnitude * 0.5f + 20000f;
        return isles.isles.Where(i => World.Distance(i.centre, World.Wrap(from + way * 0.5f)) < far + i.half).ToList();
    }
}
