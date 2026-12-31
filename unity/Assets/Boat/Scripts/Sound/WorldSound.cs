using System.Collections.Generic;
using UnityEngine;

// The world's own sounds where they come from (B05): each of the village's fires, a crackle and a low roar by its size, banked low by day; the surf at the nearest water where the open sea's waves break (SurfHeard: a reef's crest even in a calm, never its lagoon), heard from 200 m off in a calm to 700 m in a metre's swell, a wash that crashes and runs out with the breaking waves' period there (Surf, the same numbers the waves are drawn and floated with), sheltered by a great city's land between the ears and it (Sounds.Shelter, S03); and the cries of the birds of a colony near the ears, each bird at moments fixed by the seed and the clock (D2), more often when alarmed and none on the roost at night; and on an island planted with -island-plants its wood in the wind (WoodVoices), each voice from where most of it stands, its loop made on another thread the first time a crew comes near one.
public class WorldSound : MonoBehaviour
{
    [System.NonSerialized] public ISky theSky = SkyInScene.Handed;

    [System.NonSerialized] public ISea theSea = SeaInScene.Handed;

    public const float FireLevel = WorldRecipes.FireLevel, BankedShare = WorldRecipes.BankedShare, SurfLevel = WorldRecipes.SurfLevel, CryLevel = WorldRecipes.CryLevel, CriesWithin = WorldRecipes.CriesWithin, ColoniesWithin = WorldRecipes.ColoniesWithin;
    const int CrowdCallers = 26;
    public const float FallsLevel = WorldRecipes.FallsLevel, FallsNear = WorldRecipes.FallsNear, FallsFar = WorldRecipes.FallsFar, FallsSteep = WorldRecipes.FallsSteep, StreamLevel = WorldRecipes.StreamLevel, StreamNear = WorldRecipes.StreamNear, StreamFar = WorldRecipes.StreamFar;

    readonly List<Voice> fires = new();
    Voice surf, surfRun, falls, stream, rookery;
    System.Threading.Tasks.Task<float[]> rookeryMade;
    TallLand fallsOf;
    Vector3? fallRoars;
    readonly List<IslandPlan> nearFalls = new();
    float nextFalls;
    float sheltered = 1f;
    Vector2 breakAt;
    readonly List<SurfBed> beds = new();
    bool breaking;
    float nextBreakLook, heardFar;
    AudioClip[] cries;
    readonly Voice[] wood = new Voice[WoodVoices.Count];
    readonly WoodVoices.Heard[] woodHeard = new WoodVoices.Heard[WoodVoices.Count];
    System.Threading.Tasks.Task<float[]>[] woodMade;
    AudioClip fireShared;
    readonly SandHeard sand = new();
    readonly RiverSound river = new();
    readonly List<Colony> colonies = new();
    readonly List<IslandPlan> islands = new();
    readonly Dictionary<long, long> cried = new();
    float nextColonies, nextCry;

    void OnEnable()
    {
        if (NewSounds.Ears)
        {
            Eared();
            return;
        }
        surf = Voices.Loop("Surf", RecordedSounds.Loop(RecordedParts.Surf, WorldRecipes.SurfPlayed), transform, true, 10f, 450f);
        surfRun = NewSounds.On && !NewSounds.Recorded ? Voices.Loop("Surf", Noise.Loop(WorldRecipes.SurfRun), transform, true, 10f, 450f) : null;
        falls = Voices.Loop("Falls", RecordedSounds.Loop(RecordedParts.Falls, WorldRecipes.FallsPlayed), transform, true, FallsNear, FallsFar);
        falls.fall = d => Voices.Fall(FallsNear, FallsFar, d, FallsSteep);
        falls.source.SetCustomCurve(AudioSourceCurveType.CustomRolloff, Voices.Curve(FallsNear, FallsFar, FallsSteep));
        stream = Voices.Loop("Stream", RecordedSounds.Loop(RecordedParts.Stream, WorldRecipes.StreamPlayed), transform, true, StreamNear, StreamFar);
        cries = System.Array.ConvertAll(WorldRecipes.CriesPlayed, r => Noise.Once(r));
    }

    void Eared()
    {
        falls = Voices.Loop("Falls", null, transform, true, FallsNear, FallsFar);
        falls.fall = d => Voices.Fall(FallsNear, FallsFar, d, FallsSteep);
        stream = Voices.Loop("Stream", null, transform, true, StreamNear, StreamFar);
    }

    bool fallsAsked;

    void FallsComeNear()
    {
        if (!NewSounds.Ears || fallsAsked) return;
        fallsAsked = true;
        LoopsHeld.Into(falls, RecordedParts.Falls, RecordedParts.Folder, 25);
        LoopsHeld.Into(stream, RecordedParts.Stream, RecordedParts.Folder, 26);
    }

    Voice Fire(int i, float size)
    {
        var v = Voices.Loop("Fire", null, transform, false, 1.5f * Mathf.Max(size, 0.4f), 70f * Mathf.Max(size, 0.4f));
        LoopsHeld.Into(v, RecordedParts.Fire, RecordedParts.Folder, i + 1);
        return v;
    }

    void OnDisable()
    {
        foreach (var f in fires) Voices.Forget(f);
        fires.Clear();
        for (int v = 0; v < wood.Length; v++)
        {
            if (wood[v] == null) continue;
            if (wood[v].source != null && wood[v].source.clip != null) Destroy(wood[v].source.clip);
            Voices.Forget(wood[v]);
            wood[v] = null;
        }
        woodMade = null;
        foreach (var v in new[] { falls, stream, surfRun, rookery })
        {
            if (v == null) continue;
            if (v.source != null && v.source.clip != null) Destroy(v.source.clip);
            Voices.Forget(v);
        }
        falls = stream = surfRun = rookery = null;
        sand.Forget();
        river.Forget();
        rookeryMade = null;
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
        if (cam == null || falls == null) return;
        var ear = cam.transform.position;
        Fires();
        if (!NewSounds.Ears) Surfing(ear);
        Falls(ear);
        river.Hear(ear, transform, theSea.InScene is { } around ? around.weather.Wind : default);
        Birds(ear);
        Rookery(ear);
        if (!NewSounds.Ears) Wood(ear);
        if (RunningSandStep.On) sand.Hear(ear, theSea.InScene, transform);
    }

    void Fires()
    {
        using var cost = Cost.Of("WorldSound.Fires");
        var village = Village.Instance;
        if (village == null) return;
        while (fires.Count < village.FireCount)
        {
            int i = fires.Count;
            var (at, size) = village.FireAt(i);
            if (NewSounds.Ears)
            {
                fires.Add(Fire(i, size));
                continue;
            }
            bool shared = NewSounds.On || NewSounds.Recorded;
            if (shared && fireShared == null) fireShared = RecordedSounds.Loop(RecordedParts.Fire, WorldRecipes.Fire2);
            var clip = shared ? fireShared : Noise.Loop(WorldRecipes.Fire(i));
            var v = Voices.Loop("Fire", clip, transform, false, 1.5f * Mathf.Max(size, 0.4f), 70f * Mathf.Max(size, 0.4f));
            if (shared) v.source.timeSamples = (int)(clip.samples * WorldRecipes.FireStart(i));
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
            fires[i].source.volume = FireLevel * size * (i >= village.Hearths || village.Lit ? 1f : BankedShare) * (i == 0 ? Mathf.Lerp(1f, Village.LidHush, Village.Lid) : 1f) * Truly.Share("Fire");
        }
    }

    void Surfing(Vector3 ear)
    {
        using var cost = Cost.Of("WorldSound.Surfing");
        var sea = theSea.InScene;
        var isles = Islands.Instance;
        if (sea == null || isles == null)
        {
            surf.source.volume = 0f;
            if (surfRun != null) surfRun.source.volume = 0f;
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
            if (surfRun != null) surfRun.source.volume = Mathf.Lerp(surfRun.source.volume, 0f, k);
            return;
        }
        if (far != heardFar) Reaches(far);
        var at = new Unity.Mathematics.float2(breakAt.x, breakAt.y);
        var cell = breakBed.At(at);
        float h0 = Surf.Height0Here(breakBed, at, open, s.toward);
        float wobble = Surf.Wobble(at);
        float behindA = Surf.Behind(cell.y, s.periodA, s.phaseA, wobble), behindB = Surf.Behind(cell.y, s.periodB, s.phaseB, wobble);
        float crash = Mathf.Lerp(SurfHeard.Crash(behindA), SurfHeard.Crash(behindB), s.blend);
        surf.source.transform.position = new Vector3(breakAt.x, sea.level + 0.5f, breakAt.y);
        float want = SurfLevel * SurfHeard.Heard(crash, NewSounds.Recorded) * sheltered * HumsHeard.Room;
        surf.source.volume = Mathf.Lerp(surf.source.volume, want, k);
        surf.source.pitch = RecordedParts.Pitch(SurfHeard.Pitch(h0));
        if (surfRun == null) return;
        surfRun.source.transform.position = surf.source.transform.position;
        surfRun.source.volume = Mathf.Lerp(surfRun.source.volume, SurfLevel * Mathf.Lerp(SurfHeard.RunLoud(behindA, NewSounds.On), SurfHeard.RunLoud(behindB, NewSounds.On), s.blend) * sheltered * HumsHeard.Room, k);
        surfRun.source.pitch = SurfHeard.Pitch(h0) * Mathf.Lerp(SurfHeard.RunPitch(behindA), SurfHeard.RunPitch(behindB), s.blend);
    }

    void Falls(Vector3 ear)
    {
        using var cost = Cost.Of("WorldSound.Falls");
        if (falls == null) return;
        var xz = new Vector2(ear.x, ear.z);
        if (GameClock.Reached(nextFalls))
        {
            nextFalls = GameClock.Next(2f);
            int seed = global::Birds.Instance != null ? global::Birds.Instance.seed : 1;
            IslandPlan.Near(seed, xz, FallsFar + 600f, nearFalls);
            fallsOf = null;
            fallRoars = null;
            foreach (var plan in nearFalls)
                if (plan.tall != null)
                {
                    fallsOf = plan.tall;
                    fallRoars = new Vector3(plan.tall.Pool.x, plan.tall.poolLevel + 3f, plan.tall.Pool.y);
                }
                else if (FallingHanded.Of(plan) is { } fall) fallRoars = fall.Roars(plan.centre);
        }
        float k = 1f - Mathf.Exp(-GameClock.Step / 0.3f);
        var roars = fallRoars ?? (GorgeHeard.Nearest(ear, FallsFar, out var foot) ? foot + Vector3.up * 3f : null);
        if (roars is { } at)
        {
            FallsComeNear();
            falls.source.transform.position = at;
        }
        falls.source.volume = Mathf.Lerp(falls.source.volume, roars != null ? FallsLevel * Truly.Share("Falls") : 0f, k);
        if (fallsOf == null)
        {
            stream.source.volume = Mathf.Lerp(stream.source.volume, StreamsHigh.Loud(stream.source, ear), k);
            return;
        }
        var near = FallsHeard.NearestOnStream(fallsOf, xz, out float level);
        stream.source.transform.position = new Vector3(near.x, level + 0.2f, near.y);
        stream.source.volume = Mathf.Lerp(stream.source.volume, (near - xz).magnitude < StreamFar ? StreamLevel * Truly.Share("Stream") : 0f, k);
    }

    void Rookery(Vector3 ear)
    {
        Colony crowd = null;
        float least = BirdsMurmur.Far;
        foreach (var colony in colonies)
            if (colony.crowd > 1 && (colony.roost - ear).magnitude is var off && off < least) (crowd, least) = (colony, off);
        if (crowd == null && rookery == null) return;
        using var cost = Cost.Of("WorldSound.Rookery");
        if (NewSounds.Ears && rookery == null)
        {
            rookery = Voices.Loop("Birds", null, transform, true, BirdsMurmur.Near, BirdsMurmur.Far);
            LoopsHeld.IntoKept(rookery, HereRecipes.Rookery, 27);
        }
        if (!NewSounds.Ears) rookeryMade ??= System.Threading.Tasks.Task.Run(() => HereRecipes.Rookery.Looped());
        if (rookery == null)
        {
            if (!rookeryMade.IsCompletedSuccessfully) return;
            rookery = Voices.Loop("Birds", Noise.Clip(HereRecipes.Rookery.name, rookeryMade.Result), transform, true, BirdsMurmur.Near, BirdsMurmur.Far);
        }
        double clock = GameClock.World;
        float want = 0f;
        if (crowd != null)
        {
            float storm = theSky.Here ? theSky.StormAt(new Vector2(crowd.roost.x, crowd.roost.z)) : 0f;
            want = BirdsMurmur.Now(global::Birds.Hour, Hushes.Over(crowd.island, clock), clock, storm) * HumsHeard.Room * NewSounds.Unlifted * EarLevels.Of("Birds");
            rookery.source.transform.position = BirdsMurmur.From(crowd.roost, ear);
        }
        rookery.source.volume = Mathf.Lerp(rookery.source.volume, want, 1f - Mathf.Exp(-GameClock.Step / 0.12f));
    }

    void Wood(Vector3 ear)
    {
        using var cost = Cost.Of("WorldSound.Wood");
        var isles = Islands.Instance;
        var sea = theSea.InScene;
        if (isles == null || sea == null) return;
        var xz = new Vector2(ear.x, ear.z);
        var near = IslandPlantsStep.WoodNear(isles, xz, out var on);
        if (near == null && woodMade == null) return;
        woodMade ??= System.Array.ConvertAll(new[] { WoodRecipes.Leaves, WoodRecipes.Needles, WoodRecipes.Fronds, WoodRecipes.Grass }, r => System.Threading.Tasks.Task.Run(() => r.Looped()));
        float wind = (sea.weather.Wind * sea.Gust(ear)).magnitude;
        if (near != null) near.At(xz - on.plan.centre, wind, woodHeard);
        float k = 1f - Mathf.Exp(-GameClock.Step / 0.5f);
        for (int v = 0; v < wood.Length; v++)
        {
            if (wood[v] == null)
            {
                if (!woodMade[v].IsCompletedSuccessfully) continue;
                string named = WoodRecipes.Of((WoodVoices.Voice)v).name;
                wood[v] = Voices.Loop("Wood", Noise.Clip(named, woodMade[v].Result), transform, true, WoodVoices.HeardWithin, WoodVoices.HeardWithin * 3f);
                wood[v].source.volume = 0f;
            }
            float want = near != null ? woodHeard[v].loud * WoodRecipes.Level * HumsHeard.Room : 0f;
            wood[v].source.volume = Mathf.Lerp(wood[v].source.volume, want, k);
            if (near == null) continue;
            var from = woodHeard[v].from + on.plan.centre;
            wood[v].source.transform.position = Vector3.Lerp(wood[v].source.transform.position, new Vector3(from.x, ear.y + 2f, from.y), k);
            wood[v].source.pitch = WoodRecipes.Pitch(wind);
        }
    }

    public static SurfBed Holding(List<SurfBed> beds, Vector2 at)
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
        foreach (var v in new[] { surf, surfRun })
        {
            if (v == null) continue;
            v.near = SurfHeard.Near;
            v.far = far;
            v.fall = d => Voices.Fall(SurfHeard.Near, far, d, SurfHeard.Steep);
            v.source.minDistance = SurfHeard.Near;
            v.source.maxDistance = far;
            v.source.SetCustomCurve(AudioSourceCurveType.CustomRolloff, Voices.Curve(SurfHeard.Near, far, SurfHeard.Steep));
        }
    }

    public static bool Breaks(SurfBed bed, Vector2 p, float level, float open)
    {
        var w = new Unity.Mathematics.float2(p.x, p.y);
        float depth = level - bed.At(w).x;
        return depth > 0f && depth < SurfHeard.BreaksUnder(open, bed.ShelterAt(w));
    }

    void Birds(Vector3 ear)
    {
        using var cost = Cost.Of("WorldSound.Birds");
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
            int n = Mathf.Min(colony.count, colony.crowd > 1 ? CrowdCallers : 10), first = colony.crowd > 1 ? colony.count - n : 0;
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
                var at = colony.At(first + i, hour, clock, storm, colony.Now(hour, clock, storm, null, Hushes.Over(colony.island, clock)));
                if (at.doing == BirdDoing.Roosting || at.doing == BirdDoing.Sheltering || at.doing == BirdDoing.Silent || at.doing == BirdDoing.Flat) continue;
                if ((at.at - ear).magnitude > CriesWithin) continue;
                if (at.doing != BirdDoing.Alarmed && (h >> 20) % 3u == beat % 3) continue;
                int kind = colony.kind.name.Contains("frigate") || colony.kind.hunter ? 2 : colony.kind.name.Contains("booby") ? 1 : 0;
                float pitch = 0.9f + 0.2f * ((h >> 4) % 100u) / 100f;
                if (NewSounds.Ears) OneShots.Play("Birds", WorldRecipes.CriesPlayed[kind], at.at, CryLevel, pitch, 4f, CriesWithin);
                else Voices.Play("Birds", cries[kind], at.at, CryLevel, pitch, 4f, CriesWithin);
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
