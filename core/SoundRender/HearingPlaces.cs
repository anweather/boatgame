using System;
using System.Collections.Generic;
using UnityEngine;

// What is always there at the places the new sounds are heard from (what one hears), mixed at the game's own levels and falls: the wind in the ears, the sea's wash from a deck or the shore, the surf so many metres off, the leaves, a fire, rain. By day and by night, so each new sound's loudness is held to both.
public sealed class HearingPlace
{
    public string name;
    public float wind, waves, surf = -1f, leaves, grass, fire = -1f, rain, birds;
    public bool afloat, still;

    static readonly Dictionary<string, Lazy<float[]>> clips = new();

    static float[] Clip(string name, Func<float[]> make)
    {
        Lazy<float[]> one;
        lock (clips)
            if (!clips.TryGetValue(name, out one)) clips[name] = one = new Lazy<float[]>(make);
        return one.Value;
    }

    const float SeaVolume = 0.7f, SurfPeriod = 9f;

    public Track Bed(float seconds, Func<double, float> blows = null, Func<double, float> pours = null)
    {
        blows ??= t => wind * (1f + 0.14f * Mathf.Sin((float)t * 0.7f) * Mathf.Sin((float)t * 0.23f + 1f));
        pours ??= _ => rain;
        var track = new Track(seconds);
        if (!still) track.Loop(Clip("wind", () => SeaRecipes.WindPlayed.Looped()), t => Mathf.Clamp01(SeaRecipes.WindLoud(blows(t))) * SeaVolume, t => SeaRecipes.WindPitch(blows(t)), 3.0);
        track.Loop(Clip("sea", () => SeaRecipes.SeaPlayed.Looped()), SeaRecipes.WashLoud(waves, SeaRecipes.Breaking(wind / 6f), afloat ? 1f : SeaRecipes.AshoreShare) * SeaVolume, 1f);
        if (surf >= 0f)
        {
            float near = Voices(10f, SurfHeard.Far(waves), surf);
            track.Loop(Clip("surf", () => WorldRecipes.SurfPlayed.Looped()), t => WorldRecipes.SurfLevel * near * SurfHeard.Heard(SurfHeard.Crash((float)(t / SurfPeriod % 1.0) - 0.3f), NewSounds.Recorded), _ => SurfHeard.Pitch(waves));
        }
        if (leaves > 0f) track.Loop(Clip("leaves", () => WoodRecipes.Leaves.Looped()), t => leaves * WoodRecipes.Level * WoodVoices.Worked(WoodVoices.Voice.Leaves, blows(t)), _ => WoodRecipes.Pitch(wind));
        if (grass > 0f) track.Loop(Clip("grass", () => WoodRecipes.Grass.Looped()), t => grass * WoodRecipes.Level * WoodVoices.Worked(WoodVoices.Voice.Grass, blows(t)), _ => WoodRecipes.Pitch(wind));
        if (fire >= 0f) track.Loop(Clip("fire", () => (NewSounds.On ? WorldRecipes.Fire2 : WorldRecipes.Fire(0)).Looped()), WorldRecipes.FireLevel * Voices(1.5f, 70f, fire), 1f);
        if (rain > 0f) track.Loop(Clip("rain", () => SeaRecipes.RainPlayed.Looped()), t => Mathf.Clamp01(SeaRecipes.RainLoud(pours(t))) * SeaVolume, _ => 1f);
        if (birds > 0f) track.Loop(Clip("rookery", () => HereRecipes.Rookery.Looped()), birds, 1f);
        return track;
    }

    public static float Voices(float near, float far, float metres) => WhaleHeard.Fall(metres, near, far);

    public static readonly HearingPlace JungleDay = new() { name = "the jungle's path by day", wind = 6f, waves = 0.8f, surf = 260f, leaves = 0.7f }, JungleDusk = new() { name = "the jungle's path at dusk", wind = 3f, waves = 0.5f, surf = 260f, leaves = 0.7f };
    public static readonly HearingPlace BirdsDay = new() { name = "the birds' hill by day", wind = 7f, waves = 1f, surf = 180f, grass = 0.9f }, BirdsNight = new() { name = "the birds' hill by night", wind = 4f, waves = 0.7f, surf = 180f, grass = 0.9f };
    public static readonly HearingPlace SeaDay = new() { name = "a raft's deck half way, by day", wind = 6.5f, waves = 0.9f, afloat = true }, SeaNight = new() { name = "a raft's deck half way, by night", wind = 3.5f, waves = 0.45f, afloat = true };
    public static readonly HearingPlace BeachDay = new() { name = "a beach by day", wind = 5f, waves = 0.6f, surf = 45f }, BeachNight = new() { name = "a beach by night", wind = 2.5f, waves = 0.4f, surf = 45f };
    public static readonly HearingPlace Hill = new() { name = "the hill in the great storm", wind = 28f, waves = 3.5f, surf = 260f, rain = 1f }, HillLull = new() { name = "the hill in a lull of the storm", wind = 23f, waves = 3.5f, surf = 260f, rain = 1f };
    public static readonly HearingPlace Morning = new() { name = "the village on the morning after", wind = 0.2f, waves = 0.5f, surf = 120f, still = true }, MorningLater = new() { name = "the village at noon of that day", wind = 2f, waves = 0.4f, surf = 120f };
    public static readonly HearingPlace DeckDay = new() { name = "the ship's deck by day", wind = 5f, waves = 0.4f, afloat = true }, DeckNight = new() { name = "the ship's deck by night, at anchor", wind = 1.5f, waves = 0.15f, afloat = true };
    public static readonly HearingPlace HomeDay = new() { name = "the bay of the new home by day", wind = 4f, waves = 0.25f, surf = 60f }, HomeNight = new() { name = "the bay of the new home by night", wind = 2f, waves = 0.2f, surf = 60f, fire = 12f };
    public static readonly HearingPlace SquareDay = new() { name = "home's square by day", wind = 4f, waves = 0.4f, surf = 110f }, SquareNight = new() { name = "home's square in the evening", wind = 2f, waves = 0.3f, surf = 110f, fire = 6f };
    public static readonly HearingPlace BankDay = new() { name = "a pool's bank by day", wind = 4f, waves = 0.6f, surf = 300f, leaves = 0.4f }, BankNight = new() { name = "a pool's bank after dark", wind = 2f, waves = 0.4f, surf = 300f, leaves = 0.4f };
}
