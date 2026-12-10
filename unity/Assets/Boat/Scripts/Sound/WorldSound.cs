using System.Collections.Generic;
using UnityEngine;

// The world's own sounds where they come from (B05): each of the village's fires, a crackle and a low roar by its size, banked low by day; the surf at the nearest water where the open sea's waves break (SurfHeard: a reef's crest even in a calm, never its lagoon), heard from 200 m off in a calm to 700 m in a metre's swell, a wash that crashes and runs out with the breaking waves' period there (Surf, the same numbers the waves are drawn and floated with), sheltered by a great city's land between the ears and it (Sounds.Shelter, S03); and the cries of the birds of a colony near the ears, each bird at moments fixed by the seed and the clock (D2), more often when alarmed and none on the roost at night.
public class WorldSound : MonoBehaviour
{
    [System.NonSerialized] public ISky theSky = SkyInScene.Handed;

    [System.NonSerialized] public ISea theSea = SeaInScene.Handed;

    public const float FireLevel = 0.55f, BankedShare = 0.3f, SurfLevel = 1f, CryLevel = 0.35f, CriesWithin = 260f, ColoniesWithin = 2500f;
    public const float FallsLevel = 1f, FallsNear = 14f, FallsFar = 1400f, FallsSteep = 0.85f, StreamLevel = 0.3f, StreamNear = 3f, StreamFar = 90f;

    readonly List<Voice> fires = new();
    Voice surf, falls, stream;
    TallLand fallsOf;
    readonly List<IslandPlan> nearFalls = new();
    float nextFalls;
    float sheltered = 1f;
    Vector2 breakAt;
    readonly List<SurfBed> beds = new();
    bool breaking;
    float nextBreakLook, heardFar;
    AudioClip[] cries;
    readonly List<Colony> colonies = new();
    readonly List<IslandPlan> islands = new();
    readonly Dictionary<long, long> cried = new();
    float nextColonies, nextCry;

    void OnEnable()
    {
        surf = Voices.Loop("Surf", Noise.Loop("Surf", 8f, 211u, (ref Maker m) =>
        {
            float n = m.White();
            m.a += (n - m.a) * 0.3f;
            m.b += (n - m.b) * 0.02f;
            m.c += (m.b - m.c) * 0.05f;
            m.d += (m.White() - m.d) * 0.0008f;
            return (n - m.a) * 0.5f * (1f + m.d * 12f) + m.c * 3f;
        }), transform, true, 10f, 450f);
        falls = Voices.Loop("Falls", Noise.Loop("Falls", 9f, 241u, (ref Maker m) =>
        {
            float n = m.White();
            m.a += (n - m.a) * 0.45f;
            m.b += (n - m.b) * 0.03f;
            m.c += (m.b - m.c) * 0.04f;
            m.d += (m.White() - m.d) * 0.002f;
            return (n - m.a * 0.6f) * 0.35f * (1f + m.d * 6f) + m.b * 2.2f + m.c * 3.5f;
        }), transform, true, FallsNear, FallsFar);
        falls.fall = d => Voices.Fall(FallsNear, FallsFar, d, FallsSteep);
        falls.source.SetCustomCurve(AudioSourceCurveType.CustomRolloff, Voices.Curve(FallsNear, FallsFar, FallsSteep));
        stream = Voices.Loop("Stream", Noise.Loop("Stream", 7f, 251u, (ref Maker m) =>
        {
            float n = m.White();
            m.a += (n - m.a) * 0.6f;
            m.b += ((m.Unit() < 0.004f ? 1f : 0f) - m.b) * 0.01f;
            m.c += (m.b - m.c) * 0.08f;
            return (n - m.a) * (0.35f + 2.5f * m.c);
        }), transform, true, StreamNear, StreamFar);
        cries = new[]
        {
            Noise.Once("Cry: tern", 0.45f, 223u, (ref Maker m) =>
            {
                float hz = Mathf.Lerp(3100f, 2100f, m.t / 0.45f);
                m.a += hz / Noise.Rate;
                float body = Mathf.Sin(m.a * Mathf.PI * 2f) + 0.4f * Mathf.Sin(m.a * Mathf.PI * 4f) + 0.15f * m.White();
                float shape = Mathf.Sin(Mathf.Clamp01(m.t / 0.45f) * Mathf.PI) * (0.6f + 0.4f * Mathf.Sin(m.t * 60f));
                return body * shape;
            }),
            Noise.Once("Cry: booby", 0.5f, 227u, (ref Maker m) =>
            {
                m.a += 620f / Noise.Rate;
                m.b += (m.White() - m.b) * 0.25f;
                float body = Mathf.Sin(m.a * Mathf.PI * 2f) * (0.6f + m.b * 1.4f);
                float shape = Mathf.Sin(Mathf.Clamp01(m.t / 0.5f) * Mathf.PI) * (m.t % 0.25f < 0.18f ? 1f : 0.15f);
                return body * shape;
            }),
            Noise.Once("Cry: frigatebird", 0.6f, 229u, (ref Maker m) =>
            {
                float pulse = Mathf.Exp(-(m.t * 22f % 1f) * 6f);
                m.a += 300f / Noise.Rate;
                return (Mathf.Sin(m.a * Mathf.PI * 2f) * 0.7f + m.White() * 0.3f) * pulse * Mathf.Sin(Mathf.Clamp01(m.t / 0.6f) * Mathf.PI);
            }),
        };
    }

    void OnDisable()
    {
        foreach (var f in fires) Voices.Forget(f);
        fires.Clear();
        foreach (var v in new[] { falls, stream })
        {
            if (v == null) continue;
            if (v.source != null && v.source.clip != null) Destroy(v.source.clip);
            Voices.Forget(v);
        }
        falls = stream = null;
        if (surf != null)
        {
            if (surf.source != null && surf.source.clip != null) Destroy(surf.source.clip);
            Voices.Forget(surf);
            surf = null;
        }
        if (cries != null) foreach (var c in cries) if (c != null) Destroy(c);
    }

    void Update()
    {
        using var cost = Cost.Of("WorldSound.Update");
        var cam = Camera.main;
        if (cam == null || surf == null) return;
        var ear = cam.transform.position;
        Fires();
        Surfing(ear);
        Falls(ear);
        Birds(ear);
    }

    void Fires()
    {
        var village = Village.Instance;
        if (village == null) return;
        while (fires.Count < village.FireCount)
        {
            int i = fires.Count;
            var (at, size) = village.FireAt(i);
            var clip = Noise.Loop("Fire", 6f, 131u + (uint)i, (ref Maker m) =>
            {
                m.a += (m.White() - m.a) * 0.02f;
                m.b += (m.a - m.b) * 0.05f;
                float roar = m.b * 4f * (0.75f + 0.25f * Mathf.Sin(m.t * Mathf.PI * 2f * 0.7f));
                if (m.Unit() < 0.0007f) m.c = 0.5f + 0.9f * m.Unit();
                m.c *= 0.989f;
                if (m.Unit() < 0.00008f) m.d = 1.2f;
                m.d *= 0.996f;
                return roar + (m.c + m.d) * m.White();
            });
            var v = Voices.Loop("Fire", clip, transform, false, 1.5f * Mathf.Max(size, 0.4f), 70f * Mathf.Max(size, 0.4f));
            v.source.transform.position = at;
            fires.Add(v);
        }
        for (int i = 0; i < fires.Count; i++)
        {
            if (i >= village.FireCount)
            {
                fires[i].source.volume = 0f;
                continue;
            }
            var (at, size) = village.FireAt(i);
            fires[i].source.transform.position = at;
            fires[i].source.volume = FireLevel * size * (i >= village.Hearths || village.Lit ? 1f : BankedShare);
        }
    }

    void Surfing(Vector3 ear)
    {
        var sea = theSea.InScene;
        var isles = Islands.Instance;
        if (sea == null || isles == null)
        {
            surf.source.volume = 0f;
            return;
        }
        var xz = new Vector2(ear.x, ear.z);
        var s = sea.Waves.SurfNow(sea.level);
        float far = SurfHeard.Far(s.hs);
        float open = Surf.Height0(s.hs, sea.Rough(ear));
        isles.BedsNear(xz, far, beds);
        if (GameClock.Reached(nextBreakLook))
        {
            nextBreakLook = GameClock.Next(SurfHeard.LookEvery);
            float level = sea.level;
            breaking = false;
            float best = far;
            foreach (var each in beds)
            {
                var bed = each;
                if (!SurfHeard.Nearest(xz, best, p => Breaks(bed, p, level, open), out var found)) continue;
                breaking = true;
                breakAt = found;
                best = (found - xz).magnitude;
            }
            if (breaking) sheltered = Sounds.Shelter(ear, new Vector3(breakAt.x, level, breakAt.y));
        }
        float k = 1f - Mathf.Exp(-GameClock.Step / 0.08f);
        var breakBed = Holding(beds, breakAt);
        if (!breaking || !breakBed.present)
        {
            surf.source.volume = Mathf.Lerp(surf.source.volume, 0f, k);
            return;
        }
        if (far != heardFar) Reaches(far);
        var at = new Unity.Mathematics.float2(breakAt.x, breakAt.y);
        var cell = breakBed.At(at);
        float h0 = Surf.Height0Here(breakBed, at, open, s.toward);
        float wobble = Surf.Wobble(at);
        float crash = Mathf.Lerp(Crash(Surf.Behind(cell.y, s.periodA, s.phaseA, wobble)), Crash(Surf.Behind(cell.y, s.periodB, s.phaseB, wobble)), s.blend);
        surf.source.transform.position = new Vector3(breakAt.x, sea.level + 0.5f, breakAt.y);
        float want = SurfLevel * (0.3f + 0.7f * crash) * sheltered;
        surf.source.volume = Mathf.Lerp(surf.source.volume, want, k);
        surf.source.pitch = 0.85f + 0.25f * Mathf.Clamp01(h0 / 3f);
    }

    void Falls(Vector3 ear)
    {
        if (falls == null) return;
        var xz = new Vector2(ear.x, ear.z);
        if (GameClock.Reached(nextFalls))
        {
            nextFalls = GameClock.Next(2f);
            int seed = global::Birds.Instance != null ? global::Birds.Instance.seed : 1;
            IslandPlan.Near(seed, xz, FallsFar + 600f, nearFalls);
            fallsOf = null;
            foreach (var plan in nearFalls) if (plan.tall != null) fallsOf = plan.tall;
        }
        float k = 1f - Mathf.Exp(-GameClock.Step / 0.3f);
        if (fallsOf == null)
        {
            falls.source.volume = Mathf.Lerp(falls.source.volume, 0f, k);
            stream.source.volume = Mathf.Lerp(stream.source.volume, 0f, k);
            return;
        }
        var t = fallsOf;
        falls.source.transform.position = new Vector3(t.Pool.x, t.poolLevel + 3f, t.Pool.y);
        falls.source.volume = Mathf.Lerp(falls.source.volume, FallsLevel, k);
        var near = FallsHeard.NearestOnStream(t, xz, out float level);
        stream.source.transform.position = new Vector3(near.x, level + 0.2f, near.y);
        stream.source.volume = Mathf.Lerp(stream.source.volume, (near - xz).magnitude < StreamFar ? StreamLevel : 0f, k);
    }

    static SurfBed Holding(List<SurfBed> beds, Vector2 at)
    {
        foreach (var bed in beds)
        {
            var g = (new Unity.Mathematics.float2(at.x, at.y) - bed.corner) / bed.step;
            if (g.x >= 0f && g.y >= 0f && g.x <= bed.n && g.y <= bed.n) return bed;
        }
        return default;
    }

    void Reaches(float far)
    {
        heardFar = far;
        surf.near = SurfHeard.Near;
        surf.far = far;
        surf.fall = d => Voices.Fall(SurfHeard.Near, far, d, SurfHeard.Steep);
        surf.source.minDistance = SurfHeard.Near;
        surf.source.maxDistance = far;
        surf.source.SetCustomCurve(AudioSourceCurveType.CustomRolloff, Voices.Curve(SurfHeard.Near, far, SurfHeard.Steep));
    }

    static bool Breaks(SurfBed bed, Vector2 p, float level, float open)
    {
        var w = new Unity.Mathematics.float2(p.x, p.y);
        float depth = level - bed.At(w).x;
        return depth > 0f && depth < SurfHeard.BreaksUnder(open, bed.ShelterAt(w));
    }

    static float Crash(float behind) => behind >= 0f ? Mathf.Exp(-behind / 0.22f) : Mathf.Exp(behind / 0.04f);

    void Birds(Vector3 ear)
    {
        if (!GameClock.Reached(nextCry)) return;
        nextCry = GameClock.Next(0.25f);
        var xz = new Vector2(ear.x, ear.z);
        int seed = global::Birds.Instance != null ? global::Birds.Instance.seed : 1;
        if (GameClock.Reached(nextColonies))
        {
            nextColonies = GameClock.Next(5f);
            IslandPlan.Near(seed, xz, ColoniesWithin, islands);
            colonies.Clear();
            foreach (var island in islands) Colony.Of(island, colonies);
        }
        float hour = global::Birds.Hour;
        double clock = GameClock.World;
        foreach (var colony in colonies)
        {
            float storm = theSky.Here ? theSky.StormAt(new Vector2(colony.roost.x, colony.roost.z)) : 0f;
            int n = Mathf.Min(colony.count, 10);
            for (int i = 0; i < n; i++)
            {
                uint h = Hash((uint)colony.seed, (uint)i);
                float every = 5f + 14f * (h % 1000u) / 1000f;
                float offset = every * ((h >> 10) % 1000u) / 1000f;
                long beat = (long)System.Math.Floor((clock + offset) / every);
                long key = ((long)colony.seed << 8) ^ i;
                bool seen = cried.TryGetValue(key, out var was);
                if (seen && was == beat) continue;
                cried[key] = beat;
                if (!seen) continue;
                var at = colony.At(i, hour, clock, storm);
                if (at.doing == BirdDoing.Roosting || at.doing == BirdDoing.Sheltering) continue;
                if ((at.at - ear).magnitude > CriesWithin) continue;
                if (at.doing != BirdDoing.Alarmed && (h >> 20) % 3u == beat % 3) continue;
                int kind = colony.kind.name.Contains("frigate") || colony.kind.hunter ? 2 : colony.kind.name.Contains("booby") ? 1 : 0;
                float pitch = 0.9f + 0.2f * ((h >> 4) % 100u) / 100f;
                Voices.Play("Birds", cries[kind], at.at, CryLevel, pitch, 4f, CriesWithin);
            }
        }
    }

    static uint Hash(uint a, uint b)
    {
        uint h = a * 374761393u + b * 668265263u;
        h = (h ^ (h >> 13)) * 1274126177u;
        return h ^ (h >> 16);
    }
}
