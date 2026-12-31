using System.Collections.Generic;
using UnityEngine;

// The sounds that belong to a place, behind -ears: the surf from five points along its breaking line (SurfLine, #1512), the groves and woods as the gust reaches each (Groves, #1514) and the rain on what is near with the drip after (RainOn, #1430); their loops asked for the first time one is near (LoopsHeld), the rain's let go a minute after the last drip. On the listener, put there by EarsHeard. Unity's thin side: the sums are in the plain files.
public class PlacesSound : MonoBehaviour
{
    [System.NonSerialized] public ISea theSea = SeaInScene.Handed;

    [System.NonSerialized] public ISky theSky = SkyInScene.Handed;

    public const float ChooseEvery = 0.5f, LetsGoAfter = 60f;

    public float Leafy { get; private set; }

    readonly SurfLine line = new();
    readonly Voice[] surf = new Voice[SurfLine.Parts], stands = new Voice[Groves.Most], rains = new Voice[RainOn.Count];
    readonly Groves.Stand[] stoodAt = new Groves.Stand[Groves.Most];
    readonly Groves.Heard[] held = new Groves.Heard[Groves.Most];
    readonly RainOn rainOn = new();
    readonly GapsHeard gaps = new();
    readonly List<SurfBed> beds = new();
    readonly Dictionary<RaisedIsland, Groves> planted = new();
    readonly List<RaisedIsland> gone = new();
    Groves groves;
    Vector2 centre;
    float nextLook, nextChoose, surfFar = -1f;
    readonly float[] landBetween = { 1f, 1f, 1f, 1f, 1f };
    int sheltering;
    float dry;
    readonly AudioHighPassFilter[] lows = new AudioHighPassFilter[SurfLine.Parts];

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
        planted.Clear();
        gaps.Forget();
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
        gaps.Hear(ear, sea);
    }

    static void Loop(Voice voice, PartsPlan plan, int seed)
    {
        LoopsHeld.Into(voice, plan, RecordedParts.Folder + RecordedParts.PlacesFolder, seed, bank => RecordedParts.PlaceLoop(plan, bank, Noise.Rate));
    }

    float breaksAt, breaksOpen, windNow;
    Sea seaNow;
    System.Func<Vector2, bool> breaks;
    System.Func<Vector2, float> blows;

    bool Breaks(Vector2 p)
    {
        foreach (var bed in beds) if (WorldSound.Breaks(bed, p, breaksAt, breaksOpen)) return true;
        return false;
    }

    float Blows(Vector2 p) => windNow * seaNow.Gust(new Vector3(p.x + centre.x, 0f, p.y + centre.y));

    void Surfing(Vector3 ear, Sea sea, Islands isles)
    {
        using var cost = Cost.Of("PlacesSound.Surf");
        var flat = new Vector2(ear.x, ear.z);
        var s = sea.Waves.SurfNow(sea.level);
        float far = SurfHeard.Far(s.hs), open = Surf.Height0(s.hs, sea.Rough(ear));
        isles.BedsNear(flat, far, beds);
        bool looks = GameClock.Reached(nextLook);
        if (looks || line.Searching)
        {
            (breaksAt, breaksOpen) = (sea.level, open);
            line.Search(flat, SurfHeard.Reach(s.hs), breaks ??= Breaks);
        }
        if (looks)
        {
            nextLook = GameClock.Next(SurfLine.LookEvery);
            sheltering = (sheltering + 1) % SurfLine.Parts;
            var from = line.points[sheltering].at;
            landBetween[sheltering] = Sounds.Shelter(ear, new Vector3(from.x, sea.level, from.y));
        }
        line.Move(flat, far, GameClock.Step, SurfHeard.SteepBy(open));
        for (int i = 0; i < SurfLine.Parts; i++)
        {
            var p = line.points[i];
            if (surf[i] == null)
            {
                if (p.share <= 0f) continue;
                surf[i] = Voices.Loop("Surf", null, null, true, SurfLine.Near, far);
                LoopsHeld.Into(surf[i], RecordedParts.Surf, RecordedParts.Folder, 40 + i);
                surf[i].fall = _ => 1f;
                lows[i] = surf[i].source.gameObject.AddComponent<AudioHighPassFilter>();
            }
            if (surfFar != far) Voices.Reaches(surf[i], SurfLine.Near, far);
            surf[i].source.transform.position = new Vector3(p.at.x, sea.level + 0.5f, p.at.y);
            surf[i].source.volume = Mathf.Clamp01(p.share * landBetween[i] * EarsHeard.Reaches.sea * SurfHeard.Volume(Crash(p.at, s), open) * EarLevels.Of("Surf"));
            surf[i].source.pitch = RecordedParts.Pitch(SurfHeard.Pitch(open));
            lows[i].cutoffFrequency = SurfHeard.LowCut(open);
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

    Groves Near(Islands isles, Vector2 ear, out Vector2 middle)
    {
        middle = centre;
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
        middle = on.plan.centre;
        if (planted.TryGetValue(on, out var known)) return known;
        if (IslandPlantsStep.HeardOnceMade(on) is not { } heard) return null;
        gone.Clear();
        foreach (var p in planted.Keys) if (p.root == null) gone.Add(p);
        foreach (var g in gone) planted.Remove(g);
        var made = heard.wood != null ? Groves.From(heard.wood) : new Groves();
        if (heard.palms != null)
            foreach (var p in heard.palms) made.Add(Groves.Kind.Palm, p.Foot, Groves.APalm * p.height);
        return planted[on] = made;
    }

    void Woods(Vector3 ear, Sea sea, Islands isles)
    {
        using var cost = Cost.Of("PlacesSound.Woods");
        var flat = new Vector2(ear.x, ear.z);
        if (GameClock.Reached(nextChoose))
        {
            nextChoose = GameClock.Next(ChooseEvery);
            var found = Near(isles, flat, out var middle);
            if (found == groves || !Groves.Leaves(held))
            {
                (groves, centre) = (found, middle);
                groves?.Choose(flat - centre, held);
            }
        }
        Leafy = Mathf.Lerp(Leafy, groves?.Leafy(flat - centre) ?? 0f, EarPlace.Share(GameClock.Step));
        (seaNow, windNow) = (sea, sea.weather.Wind.magnitude);
        Groves.Blow(held, blows ??= Blows, GameClock.Step);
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
                stands[i] = Voices.Loop("Wood", null, null, true, Groves.Near, Groves.Within);
                if (stand.kind == Groves.Kind.Needle) LoopsHeld.Into(stands[i], WoodRecipes.Needles, 80 + i);
                else Loop(stands[i], RecordedParts.OfGrove(stand.kind), 80 + i);
                stands[i].fall = Groves.Fall;
                var at = stand.at + centre;
                stands[i].source.transform.position = new Vector3(at.x, Mathf.Max(isles.HeightAt(at), sea.level) + Groves.High, at.y);
            }
            stands[i].source.volume = Mathf.Clamp01(Groves.Level * held[i].worked * Groves.Flutters(i, GameClock.TimeAsDouble, held[i].worked) * Truly.Share("Wood"));
            Creaks(i, stand, isles);
            stands[i].source.pitch = Groves.Pitch(held[i].worked);
        }
    }

    readonly double[] creaked = new double[Groves.Most];
    readonly List<TouchLaid> laid = new();

    void Creaks(int i, Groves.Stand stand, Islands isles)
    {
        if (!Groves.Creaks(stand, held[i].worked, GameClock.TimeAsDouble, ref creaked[i], out int nth)) return;
        laid.Clear();
        Groves.Creak(laid, nth);
        TouchSounds.Play("Wood", laid, stands[i].source.transform.position, Groves.CreakLoud * held[i].worked, 1f, Groves.Near, Groves.Within);
    }

    void Dry()
    {
        for (int k = 0; k < rains.Length; k++)
        {
            if (rains[k] == null) continue;
            Voices.Forget(rains[k]);
            rains[k] = null;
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
        if (falling > 0f || rainOn.Soaked > 0f) dry = 0f;
        else if ((dry += GameClock.Step) > LetsGoAfter)
        {
            Dry();
            return;
        }
        for (int k = 0; k < RainOn.Count; k++)
        {
            float loud = Mathf.Clamp01(rainOn.loud[k] * EarsHeard.Reaches.sky * Truly.RainOnThings * EarLevels.Of("Rain"));
            if (rains[k] == null)
            {
                if (loud < 0.004f) continue;
                var on = (RainOn.On)k;
                rains[k] = Voices.Loop("Rain", null, null, true);
                Loop(rains[k], RecordedParts.OfRain(on), 90 + k);
                rains[k].onThings = true;
                rains[k].topHz = RainOn.HzOf(on);
            }
            rains[k].from = rainOn.from[k];
            rains[k].source.volume = Mathf.Lerp(rains[k].source.volume, loud, 1f - Mathf.Exp(-GameClock.Step / 0.3f));
            rains[k].source.pitch = RainOn.PitchOf((RainOn.On)k);
        }
    }
}
