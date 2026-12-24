using UnityEngine;

// The gaps between upright rock heard in the wind (brief 427): of all there are (Sea.windRound, WindRound) the two that sing loudest at the ears, each from its own middle and at its own note, coming and going slowly; nothing is made or played until some rock is laid.
public sealed class GapsHeard
{
    const float Eases = 0.6f;

    readonly Voice[] voices = new Voice[2];
    readonly (int gap, float loud)[] loudest = new (int, float)[2];
    readonly int[] sings = { -1, -1 };
    readonly float[] now = new float[2];
    WindRound of;
    AudioClip note;

    public void Hear(Vector3 ear, Sea sea)
    {
        if (sea.windRound != of) Forget();
        of = sea.windRound;
        if (of == null) return;
        var flat = new Vector2(ear.x, ear.z);
        of.Loudest(flat, sea.weather.windToward.normalized, sea.weather.WindSpeed * sea.Gust(ear), loudest);
        float share = 1f - Mathf.Exp(-GameClock.Step / Eases);
        for (int i = 0; i < voices.Length; i++) Sing(i, ear, share);
    }

    void Sing(int i, Vector3 ear, float share)
    {
        int other = sings[1 - i], wants = loudest[0].gap == other ? 1 : loudest[1].gap == other ? 0 : i;
        var (gap, loud) = loudest[wants];
        if (gap != sings[i]) loud = 0f;
        now[i] = Mathf.Lerp(now[i], loud, share);
        if (now[i] < 0.004f && gap != sings[i]) sings[i] = gap;
        if (sings[i] < 0)
        {
            if (voices[i] != null) voices[i].source.volume = 0f;
            return;
        }
        if (voices[i] == null)
        {
            if (note == null) note = Noise.Loop(GapRecipes.Note);
            voices[i] = Voices.Loop("Wind", note, null, true, 1f, WindRound.HeardTo);
            voices[i].fall = _ => 1f;
        }
        var g = of.gaps[sings[i]];
        voices[i].source.transform.position = new Vector3(g.middle.x, ear.y + 4f, g.middle.y);
        voices[i].source.pitch = g.Hz / GapRecipes.Hz;
        voices[i].source.volume = Mathf.Clamp01(GapRecipes.Level * now[i]);
    }

    public void Forget()
    {
        for (int i = 0; i < voices.Length; i++)
        {
            Voices.Forget(voices[i]);
            (voices[i], sings[i], now[i]) = (null, -1, 0f);
        }
    }
}
