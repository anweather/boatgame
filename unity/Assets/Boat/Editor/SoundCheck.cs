using System.Linq;
using UnityEngine;

// The sound's checks for tools/sound.mjs (B05): a crew mate's voice made from numbers at a steady speaking level, played at a distance in front of the ears as a voice through Vivox is (NetVoice.Configure, VoiceMeter), plain or through the horn, and every sound the game makes alone at one metre at its loudest.
public static class SoundCheck
{
    public const float SpeechDb = -18f;

    static Voice speaker;

    public static AudioClip Speech()
    {
        var data = Noise.Make(Noise.Rate * 6, 501u, (ref Maker m) =>
        {
            float syllable = m.t * 4.2f;
            float within = syllable % 1f;
            int which = (int)syllable;
            bool pause = which % 7 == 6;
            float f0 = 125f + 18f * Mathf.Sin(m.t * 2.3f) - 10f * within;
            m.a += f0 / Noise.Rate;
            if (m.a >= 1f) m.a -= 1f;
            float formant = 500f + 350f * ((which * 7919) % 5) / 4f;
            float buzz = 0f;
            for (int k = 1; k <= 24; k++)
            {
                float hz = f0 * k;
                float near = Mathf.Exp(-Mathf.Pow((hz - formant) / 220f, 2f)) + 0.6f * Mathf.Exp(-Mathf.Pow((hz - formant * 2.6f) / 380f, 2f)) + 0.15f;
                buzz += Mathf.Sin(m.a * Mathf.PI * 2f * k) * near / k;
            }
            float shape = pause ? 0f : Mathf.Pow(Mathf.Sin(within * Mathf.PI), 0.6f);
            return buzz * shape + 0.02f * m.White() * shape;
        });
        float rms = Noise.Rms(data);
        float k2 = Noise.Amplitude(SpeechDb) / Mathf.Max(rms, 1e-6f);
        for (int i = 0; i < data.Length; i++) data[i] *= k2;
        return Noise.Clip("Speech", data);
    }

    public static string Speak(float distance, bool horn)
    {
        var cam = Camera.main;
        if (cam == null) return "no camera";
        if (speaker == null)
        {
            speaker = Voices.Loop("Voice", Speech(), cam.transform, false, NetVoice.Near, NetVoice.Far);
            speaker.source.gameObject.AddComponent<VoiceMeter>().Speaking = true;
            speaker.loud = NetVoice.Loud;
            var source = speaker.source;
            speaker.fall = d => NetVoice.Gain(source, d);
        }
        NetVoice.Configure(speaker.source, horn);
        speaker.source.GetComponent<VoiceMeter>().horn = horn;
        speaker.near = horn ? NetVoice.HornNear : NetVoice.Near;
        speaker.far = horn ? NetVoice.HornFar : NetVoice.Far;
        speaker.source.transform.localPosition = new Vector3(0f, 0f, distance);
        speaker.source.volume = Settings.Voices;
        return "speaking";
    }

    public static void Quiet()
    {
        Voices.Forget(speaker);
        speaker = null;
    }

    public static string Alone()
    {
        var inv = System.Globalization.CultureInfo.InvariantCulture;
        var sea = Object.FindFirstObjectByType<SeaSound>();
        float own = sea != null ? sea.volume : 0.7f;
        var loudest = new (string clip, string what, float volume)[]
        {
            ("Wind", "the wind in the ears, by the air's speed past them (a storm)", (SeaSound.WindFloor + SeaSound.WindTop) * own),
            ("Sea", "the sea's wash, by its height and breaking", 0.94f * own),
            ("Hull", "water along the hull, by the boat's speed", 0.6f * own),
            ("Rain", "rain, as it falls", 0.65f * own),
            ("Motor", "the motor canoe's motor, by its throttle", 0.7f * own),
            ("Creak", "the mast creaking, strained or in the gust's warning", 0.5f * own),
            ("Landing", "a hull landing off a crest or striking the ground", 0.8f * own),
            ("Thunder rumble", "thunder, a strike 2.2 km off or nearer, by the time sound takes", Lightning.ThunderLevel),
            ("Thunder crack", "a near strike's crack, within 700 m", Lightning.ThunderLevel),
            ("Fire", "the village's fire, lit at night (by day a third)", WorldSound.FireLevel),
            ("Surf", "the surf at the nearest shore, a 2.5 m breaker crashing", WorldSound.SurfLevel),
            ("Cry: tern", "a tern's cry, near a colony", WorldSound.CryLevel),
            ("Cry: booby", "a booby's cry", WorldSound.CryLevel),
            ("Cry: frigatebird", "a frigatebird's or a hawk's cry", WorldSound.CryLevel),
            ("Step: sand", "a footstep on sand, each 0.75 m walked (1 m run); a jump's landing 1.4 times", DeedSound.StepLevel * 1.4f),
            ("Step: boards", "a footstep on boards, the dock or a deck", DeedSound.StepLevel * 1.4f),
            ("Step: shallows", "a footstep in the shallows", DeedSound.StepLevel * DeedSound.ShallowsShare * 1.4f),
            ("Into the water", "going into the water from a deck, a jump or a dive (wading in, half)", DeedSound.WaterLevel),
            ("Out of the water", "coming out of the water", DeedSound.WaterLevel * 0.7f),
            ("Stroke", "a swimming stroke, each 1.1 m swum", DeedSound.StrokeLevel),
            ("Under", "the rumble under water", DeedSound.UnderLevel),
            ("Sail: flap", "the sail flapping while it luffs, by the wind on it", DeedSound.SailLevel),
            ("Sail: fill", "the sail filling after a luff", DeedSound.SailLevel),
            ("Sail: halyard", "the line as the sail is hauled up or let down", DeedSound.SailLevel * 0.7f),
            ("Oar: dip", "an oar's dip at the start of each stroke", DeedSound.OarLevel),
            ("Oar: pull", "an oar's pull through the water", DeedSound.OarLevel * 0.7f),
            ("Anchor: splash", "the anchor stone into the water", DeedSound.AnchorLevel),
            ("Anchor: line", "the anchor line running out (or hauled in)", DeedSound.AnchorLevel * 0.6f),
            ("Log: thud", "a log or the mast landing on sand", DeedSound.LogLevel),
            ("Log: knock", "a log landing on another", DeedSound.LogLevel),
            ("Log: splash", "a log falling into the water", DeedSound.LogLevel),
        };
        var clips = Resources.FindObjectsOfTypeAll<AudioClip>();
        var lines = new System.Text.StringBuilder();
        foreach (var (name, what, volume) in loudest)
        {
            var clip = clips.FirstOrDefault(c => c.name == name);
            if (clip == null)
            {
                lines.AppendLine(name + ": not made");
                continue;
            }
            var d = Voices.Data(clip);
            float rms = Noise.Rms(d), peak = d.Max(Mathf.Abs);
            lines.AppendLine(string.Format(inv, "{0}: {1:0} dB, peak {2:0} dB ({3:0.0} s{4}) | {5}", name, Noise.Db(rms * volume * Voices.Master), Noise.Db(peak * volume * Voices.Master),
                d.Length / (float)Noise.Rate, clip.name.StartsWith("Step") || clip.name.StartsWith("Cry") || clip.name.StartsWith("Log") || clip.name.StartsWith("Oar") || clip.name.Contains("splash") || clip.name.Contains("fill") || clip.name.Contains("water") || clip.name == "Stroke" || clip.name == "Landing" || clip.name.StartsWith("Thunder") ? ", once" : ", a loop", what));
        }
        return lines.ToString().TrimEnd();
    }
}
