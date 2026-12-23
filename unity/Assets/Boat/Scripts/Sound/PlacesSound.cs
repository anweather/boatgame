using System.Collections.Generic;
using UnityEngine;

// The sounds that belong to a place, behind -ears: the surf from five points along its breaking line (SurfLine, #1512), the groves and woods as the gust reaches each (Groves, #1514) and the rain on what is near with the drip after (RainOn, #1430); their loops made from the recordings on another thread the first time one is near. On the listener, put there by EarsHeard. Unity's thin side: the sums are in the plain files.
public class PlacesSound : MonoBehaviour
{
    [System.NonSerialized] public ISea theSea = SeaInScene.Handed;

    [System.NonSerialized] public ISky theSky = SkyInScene.Handed;

    public const float ChooseEvery = 0.5f;

    public float Leafy { get; private set; }

    readonly SurfLine line = new();
    readonly Voice[] surf = new Voice[SurfLine.Parts], stands = new Voice[Groves.Most], rains = new Voice[RainOn.Count];
    readonly Groves.Stand[] stoodAt = new Groves.Stand[Groves.Most];
    readonly Groves.Heard[] held = new Groves.Heard[Groves.Most];
    readonly RainOn rainOn = new();
    readonly List<SurfBed> beds = new();
    readonly Dictionary<string, System.Threading.Tasks.Task<float[]>> making = new();
    readonly Dictionary<string, AudioClip> clips = new();
    readonly Dictionary<RaisedIsland, Groves> planted = new();
    readonly List<RaisedIsland> gone = new();
    Groves groves;
    Vector2 centre;
    float nextLook, nextChoose, surfFar = -1f;
    readonly float[] landBetween = { 1f, 1f, 1f, 1f, 1f };
    int sheltering;

    void OnDisable()
    {
        foreach (var many in new[] { surf, stands, rains })
            for (int i = 0; i < many.Length; i++)
            {
                Voices.Forget(many[i]);
                many[i] = null;
            }
        System.Array.Clear(stoodAt, 0, stoodAt.Length);
        System.Array.Clear(held, 0, held.Length);
        foreach (var clip in clips.Values) if (clip != null) Destroy(clip);
        clips.Clear();
        making.Clear();
        planted.Clear();
        surfFar = -1f;
    }

    void Update()
    {
        using var cost = Cost.Of("PlacesSound.Update");
        var cam = Camera.main;
        var sea = theSea.InScene;
        var isles = Islands.Instance;
        if (cam == null || sea == null || isles == null) return;
        var ear = cam.transform.position;
        Surfing(ear, sea, isles);
        Woods(ear, sea, isles);
        Raining(sea);
    }

    AudioClip Made(PartsPlan plan)
    {
        if (clips.TryGetValue(plan.name, out var clip)) return clip;
        if (!making.TryGetValue(plan.name, out var made))
        {
            var bank = Resources.Load<AudioClip>(RecordedParts.Folder + RecordedParts.PlacesFolder + plan.name);
            if (bank == null || bank.channels != 1 || bank.frequency != Noise.Rate || !bank.LoadAudioData())
            {
                Debug.LogWarning($"PlacesSound: no mono {Noise.Rate} Hz bank {plan.name}; it is not heard");
                clips[plan.name] = null;
                return null;
            }
            var data = new float[bank.samples];
            bank.GetData(data, 0);
            Resources.UnloadAsset(bank);
            making[plan.name] = System.Threading.Tasks.Task.Run(() => RecordedParts.PlaceLoop(plan, data, Noise.Rate));
            return null;
        }
        if (!made.IsCompletedSuccessfully) return null;
        making.Remove(plan.name);
        return clips[plan.name] = Noise.Clip(plan.name, made.Result);
    }

    AudioClip Needles()
    {
        const string name = "needles";
        if (clips.TryGetValue(name, out var clip)) return clip;
        if (!making.TryGetValue(name, out var made)) making[name] = made = System.Threading.Tasks.Task.Run(() => WoodRecipes.Needles.Looped());
        if (!made.IsCompletedSuccessfully) return null;
        making.Remove(name);
        return clips[name] = Noise.Clip(name, made.Result);
    }

    void Surfing(Vector3 ear, Sea sea, Islands isles)
    {
        using var cost = Cost.Of("PlacesSound.Surf");
        var flat = new Vector2(ear.x, ear.z);
        var s = sea.Waves.SurfNow(sea.level);
        float far = SurfHeard.Far(s.hs), open = Surf.Height0(s.hs, sea.Rough(ear));
        if (GameClock.Reached(nextLook))
        {
            nextLook = GameClock.Next(SurfLine.LookEvery);
            isles.BedsNear(flat, far, beds);
            line.Look(flat, SurfHeard.Reach(s.hs), p =>
            {
                foreach (var bed in beds) if (WorldSound.Breaks(bed, p, sea.level, open)) return true;
                return false;
            });
            sheltering = (sheltering + 1) % SurfLine.Parts;
            var from = line.points[sheltering].at;
            landBetween[sheltering] = Sounds.Shelter(ear, new Vector3(from.x, sea.level, from.y));
        }
        line.Move(flat, far, GameClock.Step);
        for (int i = 0; i < SurfLine.Parts; i++)
        {
            var p = line.points[i];
            if (surf[i] == null)
            {
                if (p.share <= 0f) continue;
                surf[i] = Voices.Loop("Surf", Voices.Another(RecordedSounds.Loop(RecordedParts.Surf, WorldRecipes.SurfPlayed), 40 + i), null, true, SurfLine.Near, far);
                surf[i].fall = _ => 1f;
            }
            if (surfFar != far) Voices.Reaches(surf[i], SurfLine.Near, far);
            surf[i].source.transform.position = new Vector3(p.at.x, sea.level + 0.5f, p.at.y);
            surf[i].source.volume = Mathf.Clamp01(p.share * landBetween[i] * SurfHeard.Volume(Crash(p.at, s), open) * EarLevels.Of("Surf"));
            surf[i].source.pitch = RecordedParts.Pitch(SurfHeard.Pitch(open));
        }
        surfFar = far;
    }

    float Crash(Vector2 at, SurfSea s)
    {
        var bed = WorldSound.Holding(beds, at);
        if (!bed.present) return 0f;
        var here = new Unity.Mathematics.float2(at.x, at.y);
        float travel = bed.At(here).y, wobble = Surf.Wobble(here);
        return Mathf.Lerp(SurfHeard.Crash(Surf.Behind(travel, s.periodA, s.phaseA, wobble)), SurfHeard.Crash(Surf.Behind(travel, s.periodB, s.phaseB, wobble)), s.blend);
    }

    Groves Near(Islands isles, Vector2 ear)
    {
        RaisedIsland on = null;
        float best = Groves.Within;
        foreach (var b in isles.Raised)
        {
            float away = (ear - b.plan.centre).magnitude - b.plan.half * 1.5f;
            if (away >= best) continue;
            best = away;
            on = b;
        }
        if (on == null) return null;
        centre = on.plan.centre;
        if (planted.TryGetValue(on, out var known)) return known;
        var palms = on.Of<PalmsStep.Made>().palms;
        var planting = on.Of<IslandPlantsStep.Made>().planting;
        if (palms == null && planting == null) return null;
        gone.Clear();
        foreach (var p in planted.Keys) if (p.root == null) gone.Add(p);
        foreach (var g in gone) planted.Remove(g);
        var made = planting != null ? Groves.From(planting.pieces) : new Groves();
        if (palms != null)
            foreach (var p in palms) made.Add(Groves.Kind.Palm, p.Foot, Groves.APalm * p.height);
        return planted[on] = made;
    }

    void Woods(Vector3 ear, Sea sea, Islands isles)
    {
        using var cost = Cost.Of("PlacesSound.Woods");
        var flat = new Vector2(ear.x, ear.z);
        if (GameClock.Reached(nextChoose))
        {
            nextChoose = GameClock.Next(ChooseEvery);
            var found = Near(isles, flat);
            if (found != groves) System.Array.Clear(held, 0, held.Length);
            groves = found;
            groves?.Choose(flat - centre, held);
        }
        Leafy = Mathf.Lerp(Leafy, groves?.Leafy(flat - centre) ?? 0f, EarPlace.Share(GameClock.Step));
        float wind = sea.weather.Wind.magnitude;
        Groves.Blow(held, p => wind * sea.Gust(new Vector3(p.x + centre.x, 0f, p.y + centre.y)), GameClock.Step);
        for (int i = 0; i < held.Length; i++)
        {
            var stand = held[i].stand;
            if (stand != stoodAt[i])
            {
                Voices.Forget(stands[i]);
                stands[i] = null;
                stoodAt[i] = stand;
            }
            if (stand == null) continue;
            if (stands[i] == null)
            {
                var clip = stand.kind == Groves.Kind.Needle ? Needles() : Made(RecordedParts.OfGrove(stand.kind));
                if (clip == null) continue;
                stands[i] = Voices.Loop("Wood", clip, null, true, Groves.Near, Groves.Within);
                stands[i].fall = Groves.Fall;
                stands[i].source.timeSamples = (int)((long)clip.samples * i / held.Length);
                var at = stand.at + centre;
                stands[i].source.transform.position = new Vector3(at.x, Mathf.Max(isles.HeightAt(at), sea.level) + Groves.High, at.y);
            }
            stands[i].source.volume = Mathf.Clamp01(Groves.Level * held[i].worked * Truly.Share("Wood"));
            stands[i].source.pitch = Groves.Pitch(held[i].worked);
        }
    }

    void Raining(Sea sea)
    {
        using var cost = Cost.Of("PlacesSound.Rain");
        var ears = EarsHeard.Instance;
        var sky = theSky.InScene;
        if (ears == null) return;
        float falling = sky != null ? Mathf.Max(sky.Here.Rain, sky.Here.rainSheet) : 0f;
        rainOn.Hear(ears.hits, EarsHeard.Now, falling, GameClock.Step);
        for (int k = 0; k < RainOn.Count; k++)
        {
            float loud = Mathf.Clamp01(rainOn.loud[k] * Truly.RainOnThings * EarLevels.Of("Rain"));
            if (rains[k] == null)
            {
                if (loud < 0.004f) continue;
                var on = (RainOn.On)k;
                var clip = Made(RecordedParts.OfRain(on));
                if (clip == null) continue;
                rains[k] = Voices.Loop("Rain", clip, null, true);
                rains[k].onThings = true;
                rains[k].topHz = RainOn.HzOf(on);
                rains[k].source.timeSamples = (int)((long)clip.samples * k / RainOn.Count);
            }
            rains[k].from = rainOn.from[k];
            rains[k].source.volume = Mathf.Lerp(rains[k].source.volume, loud, 1f - Mathf.Exp(-GameClock.Step / 0.3f));
            rains[k].source.pitch = RainOn.PitchOf((RainOn.On)k);
        }
    }
}
