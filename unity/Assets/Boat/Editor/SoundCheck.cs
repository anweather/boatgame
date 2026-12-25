using System.Linq;
using UnityEditor;
using UnityEngine;

// The sound's checks for tools/measure/sound/sound.mjs (B05): a crew mate's voice made from numbers at a steady speaking level, played at a distance in front of the ears as a voice through Vivox is (NetVoice.Configure, VoiceMeter), plain or through the horn, and every sound the game makes alone at one metre at its loudest; under water (B104), a place to swim over water of a depth, a watch on the dulling as it comes and goes, and a recording's largest jump between two samples (a click); the sounds aboard alone, as the game plays them, mixed into short wav files for a person to judge (B190).
public static class SoundCheck
{
    static readonly ISea theSea = SeaInScene.Handed;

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
            (Lightning.ThunderRumble, "thunder, a strike 2.2 km off or nearer, by the time sound takes", Lightning.ThunderLevel),
            (Lightning.ThunderCrack, "a near strike's crack, within 700 m", Lightning.ThunderLevel),
            ("Fire", "the village's fire, lit at night (by day a third)", WorldSound.FireLevel),
            ("Surf", "the surf at the nearest shore, a 2.5 m breaker crashing", WorldSound.SurfLevel),
            ("Cry: tern", "a tern's cry, near a colony", WorldSound.CryLevel),
            ("Cry: booby", "a booby's cry", WorldSound.CryLevel),
            ("Cry: frigatebird", "a frigatebird's or a hawk's cry", WorldSound.CryLevel),
            ("Step: sand", "a footstep on sand, each 0.75 m walked (1 m run); a jump's landing 1.4 times", DeedSound.StepLevel * 1.4f),
            ("Step: boards", "a footstep on boards, the dock or a deck", DeedSound.StepLevel * 1.4f),
            ("Step: creak", "a deck's creak under every fourth step on boards", DeedSound.StepLevel * DeedSound.CreakShare),
            ("Wade", "wading, a step's swish and slosh, waist deep (a jump's landing in it 1.4 times)", DeedSound.StepLevel * DeedSound.WadeDeep * 1.4f),
            ("Into the water", "going into the water from a deck, a jump or a dive (wading in, half)", DeedSound.WaterLevel),
            ("Out of the water", "coming out of the water", DeedSound.WaterLevel * 0.7f),
            ("Stroke", "a swimming stroke, each 1.1 m swum", DeedSound.StrokeLevel),
            ("Under", "the rumble and hum under water, before the ears' dulling (12 dB down)", DeedSound.UnderLevel),
            ("Bubbles", "one's own breath going out under water, each 2.8 to 4.2 s, before the ears' dulling", DeedSound.BubbleLevel),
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
        AskedSounds.Clip(Lightning.ThunderRumble);
        AskedSounds.Clip(Lightning.ThunderCrack);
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
                d.Length / (float)Noise.Rate, clip.name.StartsWith("Step") || clip.name == "Wade" || clip.name.StartsWith("Cry") || clip.name.StartsWith("Log") || clip.name.StartsWith("Oar") || clip.name.Contains("splash") || clip.name.Contains("fill") || clip.name.Contains("water") || clip.name == "Stroke" || clip.name == "Landing" || clip.name.StartsWith("Thunder") || clip.name == "Bubbles" ? ", once" : ", a loop", what));
        }
        return lines.ToString().TrimEnd();
    }

    public static string Wade(float depth)
    {
        var s = Sailor.Mine;
        var sea = theSea;
        var isles = Islands.Instance;
        if (s == null || !sea.Here || isles == null) return "no sailor, sea or islands";
        var from = s.transform.position;
        float Ground(Vector3 p) => isles.HeightAt(new Vector2(p.x, p.z));
        Vector3 best = from;
        float nearest = float.MaxValue;
        for (float r = 2f; r <= 120f; r += 2f)
            for (int k = 0; k < 72; k++)
            {
                float a = k * Mathf.PI * 2f / 72f;
                var p = from + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * r;
                float d = sea.Level - Ground(p);
                if (Mathf.Abs(d - depth) > 0.06f || Uphill(p, Ground).magnitude < 0.01f) continue;
                if (r < nearest) { nearest = r; best = p; }
            }
        if (nearest == float.MaxValue) return "no ground that deep within 120 m";
        best.y = Ground(best);
        var up = Uphill(best, Ground).normalized;
        var along = new Vector3(-up.z, 0f, up.x);
        s.Strand(best, Mathf.Atan2(along.x, along.z) * Mathf.Rad2Deg);
        s.TestLook(() =>
        {
            var p = s.transform.position;
            var u = Uphill(p, Ground).normalized;
            var t = new Vector3(-u.z, 0f, u.x);
            if (Vector3.Dot(t, s.transform.forward) < 0f) t = -t;
            float tooShallow = Mathf.Clamp(2f * (Ground(p) - (sea.Level - depth)), -1f, 1f);
            var way = (t - u * tooShallow).normalized;
            return p + way * 6f + Vector3.up * 1.4f;
        });
        s.TestMove(new Vector2(0f, 1f));
        return string.Format(System.Globalization.CultureInfo.InvariantCulture, "wading {0:0.00} m deep, {1:0} m from where it stood", sea.Level - best.y, nearest);
    }

    public static string SwimAt(float depth)
    {
        var s = Sailor.Mine;
        var sea = theSea;
        var isles = Islands.Instance;
        if (s == null || !sea.Here || isles == null) return "no sailor, sea or islands";
        var from = s.transform.position;
        float Ground(Vector3 p) => isles.HeightAt(new Vector2(p.x, p.z));
        Vector3 best = from;
        float nearest = float.MaxValue;
        for (float r = 4f; r <= 300f; r += 4f)
            for (int k = 0; k < 72; k++)
            {
                float a = k * Mathf.PI * 2f / 72f;
                var p = from + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * r;
                if (Mathf.Abs(sea.Level - Ground(p) - depth) > 0.15f || sea.Level - Ground(p + (p - from).normalized * 12f) < depth) continue;
                if (r < nearest) { nearest = r; best = p; }
            }
        if (nearest == float.MaxValue) return "no water that deep within 300 m";
        var away = best - from;
        best.y = sea.HeightAt(best) + s.headAbove - s.standHeight - 0.05f;
        s.Strand(best, Mathf.Atan2(away.x, away.z) * Mathf.Rad2Deg);
        s.TestLook(() => null);
        s.TestMove(Vector2.zero);
        return string.Format(System.Globalization.CultureInfo.InvariantCulture, "swimming over {0:0.0} m of water, {1:0} m from where it stood", sea.Level - Ground(best), nearest);
    }

    static readonly System.Collections.Generic.List<(float t, float eyes, bool under, float amount)> watched = new();
    static int turnsBefore;

    public static void Watch()
    {
        EditorApplication.update -= Look;
        watched.Clear();
        turnsBefore = UnderEar.Now.Turns;
        EditorApplication.update += Look;
    }

    static void Look()
    {
        var s = Sailor.Mine;
        if (!Application.isPlaying || s == null)
        {
            EditorApplication.update -= Look;
            return;
        }
        float t = GameClock.Time;
        if (watched.Count > 0 && watched[watched.Count - 1].t >= t) return;
        watched.Add((t, s.Under, UnderEar.Now.Under, UnderEar.Now.Amount));
    }

    public static string Watched()
    {
        EditorApplication.update -= Look;
        var inv = System.Globalization.CultureInfo.InvariantCulture;
        if (watched.Count < 2) return "nothing watched";
        float from = watched[0].t, to = watched[watched.Count - 1].t, underFor = 0f;
        float fully = -1f, wentUp = -1f, clear = -1f, wentDown = -1f;
        for (int i = 1; i < watched.Count; i++)
        {
            var (t, _, under, amount) = watched[i];
            if (under) underFor += t - watched[i - 1].t;
            if (under && !watched[i - 1].under && wentDown < 0f) wentDown = t;
            if (wentDown >= 0f && fully < 0f && amount > 0.9f) fully = t;
            if (!under && watched[i - 1].under) { wentUp = t; clear = -1f; }
            if (wentUp >= 0f && clear < 0f && amount < 0.05f) clear = t;
        }
        string said = string.Format(inv, "over {0:0.0} s of game time the dulling turned {1} times, under for {2:0.0} s, the eyes {3:0.00} to {4:0.00} m down",
            to - from, UnderEar.Now.Turns - turnsBefore, underFor, watched.Min(w => w.eyes), watched.Max(w => w.eyes));
        if (wentDown >= 0f) said += fully >= 0f ? string.Format(inv, "; went under {0:0.0} s in, 90% dulled {1:0.00} s after", wentDown - from, fully - wentDown) : string.Format(inv, "; went under {0:0.0} s in", wentDown - from);
        if (wentUp >= 0f) said += clear >= 0f ? string.Format(inv, "; came up {0:0.0} s in, clear (under 5%) {1:0.00} s after", wentUp - from, clear - wentUp) : string.Format(inv, "; came up {0:0.0} s in, still dulled at the end", wentUp - from);
        return said;
    }

    public static string Jumps(string path)
    {
        var bytes = System.IO.File.ReadAllBytes(path);
        int channels = System.BitConverter.ToInt16(bytes, 22), rate = System.BitConverter.ToInt32(bytes, 24);
        int frames = (bytes.Length - 44) / 2 / channels;
        var steps = new float[System.Math.Max(frames - 1, 1)];
        float most = 0f, before = 0f;
        int at = 0;
        for (int i = 0; i < frames; i++)
        {
            float v = System.BitConverter.ToInt16(bytes, 44 + i * channels * 2) / 32768f;
            if (i > 0)
            {
                steps[i - 1] = Mathf.Abs(v - before);
                if (steps[i - 1] > most) { most = steps[i - 1]; at = i; }
            }
            before = v;
        }
        var sorted = (float[])steps.Clone();
        System.Array.Sort(sorted);
        float usual = sorted[(int)(sorted.Length * 0.999f)];
        return string.Format(System.Globalization.CultureInfo.InvariantCulture, "the largest jump between two samples {0:0.000} at {1:0.00} s, against {2:0.000} for the largest in a thousand (a click would stand far over it)", most, at / (float)rate, usual);
    }

    public static float Depth()
    {
        var s = Sailor.Mine;
        if (s == null || !theSea.Here || Islands.Instance == null) return 0f;
        var p = s.transform.position;
        return theSea.HeightAt(p) - Islands.Instance.HeightAt(new Vector2(p.x, p.z));
    }

    static Vector3 Uphill(Vector3 p, System.Func<Vector3, float> ground)
    {
        const float h = 0.5f;
        return new Vector3(ground(p + Vector3.right * h) - ground(p - Vector3.right * h), 0f, ground(p + Vector3.forward * h) - ground(p - Vector3.forward * h)) / (2f * h);
    }

    public static string Bands(params string[] names)
    {
        var inv = System.Globalization.CultureInfo.InvariantCulture;
        var clips = Resources.FindObjectsOfTypeAll<AudioClip>();
        var lines = new System.Text.StringBuilder();
        foreach (var name in names)
            foreach (var clip in clips.Where(c => c.name == name).OrderBy(c => c.length))
            {
                var d = Voices.Data(clip);
                var (low, middle, high) = Spectrum(d, clip.frequency);
                lines.AppendLine(string.Format(inv, "{0} ({1:0.00} s): {2:0.0} dB, peak {3:0.0} dB; above 4 kHz {4:0.0} dB against below 1 kHz, {5:0.0}% of its energy above 4 kHz, {6:0.0}% from 1 to 4 kHz", name, clip.length, Noise.Db(Noise.Rms(d)), Noise.Db(d.Max(Mathf.Abs)), Over(high, low), 100f * high / Mathf.Max(low + middle + high, 1e-12f), 100f * middle / Mathf.Max(low + middle + high, 1e-12f)));
            }
        return lines.ToString().TrimEnd();
    }

    public static string BandsOfWav(string path)
    {
        var bytes = System.IO.File.ReadAllBytes(path);
        int channels = System.BitConverter.ToInt16(bytes, 22), rate = System.BitConverter.ToInt32(bytes, 24);
        int frames = (bytes.Length - 44) / 2 / channels;
        var d = new float[frames];
        for (int i = 0; i < frames; i++)
        {
            float sum = 0f;
            for (int c = 0; c < channels; c++) sum += System.BitConverter.ToInt16(bytes, 44 + (i * channels + c) * 2) / 32768f;
            d[i] = sum / channels;
        }
        var (low, middle, high) = Spectrum(d, rate);
        return string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0}: {1:0.0} dB, peak {2:0.0} dB; above 4 kHz {3:0.0} dB against below 1 kHz, {4:0.0}% of its energy above 4 kHz, {5:0.0}% from 1 to 4 kHz", System.IO.Path.GetFileName(path), Noise.Db(Noise.Rms(d)), Noise.Db(d.Max(Mathf.Abs)), Over(high, low), 100f * high / Mathf.Max(low + middle + high, 1e-12f), 100f * middle / Mathf.Max(low + middle + high, 1e-12f));
    }

    public static float Over(float high, float low) => 10f * Mathf.Log10(Mathf.Max(high, 1e-12f) / Mathf.Max(low, 1e-12f));

    public static (float low, float middle, float high) Spectrum(float[] d, int rate)
    {
        const int n = 512;
        double low = 0.0, middle = 0.0, high = 0.0;
        var re = new double[n];
        var cos = new double[n];
        var sin = new double[n];
        for (int i = 0; i < n; i++) { cos[i] = System.Math.Cos(2.0 * System.Math.PI * i / n); sin[i] = System.Math.Sin(2.0 * System.Math.PI * i / n); }
        for (int at = 0; at + n <= d.Length; at += n / 2)
        {
            for (int i = 0; i < n; i++) re[i] = d[at + i] * (0.5 - 0.5 * cos[i]);
            for (int k = 1; k < n / 2; k++)
            {
                double c = 0.0, sn = 0.0;
                for (int i = 0; i < n; i++) { int j = k * i & (n - 1); c += re[i] * cos[j]; sn += re[i] * sin[j]; }
                double hz = k * rate / (double)n, e = c * c + sn * sn;
                if (hz < 1000.0) low += e;
                else if (hz > 4000.0) high += e;
                else middle += e;
            }
        }
        return ((float)low, (float)middle, (float)high);
    }

    public static string Aboard(string folder, float strokePeriod)
    {
        var clips = Resources.FindObjectsOfTypeAll<AudioClip>();
        AudioClip[] Named(string name) => clips.Where(c => c.name == name).OrderBy(c => c.GetInstanceID()).ToArray();
        var lines = new System.Text.StringBuilder();
        var rowing = new System.Collections.Generic.List<(AudioClip clip, float at, float level, float pitch)>();
        var dip = Named("Oar: dip").FirstOrDefault();
        var pull = Named("Oar: pull").FirstOrDefault();
        for (int i = 0; i < 5; i++)
            for (int side = 0; side < 2; side++)
            {
                float start = 0.3f + i * strokePeriod;
                rowing.Add((dip, start, DeedSound.OarLevel, 0.95f + 0.1f * side));
                rowing.Add((pull, start + 0.12f * strokePeriod, DeedSound.OarLevel * 0.7f, 0.95f + 0.1f * side));
            }
        lines.AppendLine(Mix(System.IO.Path.Combine(folder, "rowing.wav"), rowing, 0.6f + 5f * strokePeriod));
        var sail = new System.Collections.Generic.List<(AudioClip clip, float at, float level, float pitch)>();
        var halyard = Named("Sail: halyard").FirstOrDefault();
        var fill = Named("Sail: fill").FirstOrDefault();
        for (float t = 0.3f; t < 4.3f; t += halyard != null ? halyard.length : 4f)
            sail.Add((halyard, t, DeedSound.SailLevel * DeedSound.HalyardShare, 1f));
        sail.Add((fill, 4.6f, DeedSound.SailLevel * 0.6f, 1f));
        lines.AppendLine(Mix(System.IO.Path.Combine(folder, "sail-up.wav"), sail, 6f, 0.3f, 4.3f));
        var steps = new System.Collections.Generic.List<(AudioClip clip, float at, float level, float pitch)>();
        var boards = Named("Step: boards");
        var creak = Named("Step: creak");
        var sand = Named("Step: sand");
        for (int i = 0; i < 8; i++)
        {
            float pitch = 0.95f + 0.05f * (i % 2);
            if (boards.Length > 0) steps.Add((boards[i % boards.Length], 0.3f + i * 0.55f, DeedSound.StepLevel, pitch));
            if (creak.Length > 0 && DeedSound.Creaks(i)) steps.Add((creak[i % creak.Length], 0.3f + i * 0.55f + 0.04f, DeedSound.StepLevel * DeedSound.CreakShare, pitch));
        }
        for (int i = 0; i < 5; i++)
            if (sand.Length > 0) steps.Add((sand[i % sand.Length], 5.2f + i * 0.55f, DeedSound.StepLevel * DeedSound.SandShare, 0.95f + 0.05f * (i % 2)));
        lines.AppendLine(Mix(System.IO.Path.Combine(folder, "steps-deck-then-sand.wav"), steps, 8.4f));
        return lines.ToString().TrimEnd();
    }

    static string Mix(string path, System.Collections.Generic.List<(AudioClip clip, float at, float level, float pitch)> events, float seconds, float loopFrom = -1f, float loopTo = -1f)
    {
        int rate = Noise.Rate;
        var mix = new float[(int)(seconds * rate)];
        foreach (var (clip, at, level, pitch) in events)
        {
            if (clip == null) continue;
            var d = Voices.Data(clip);
            int from = (int)(at * rate);
            for (int i = 0; from + i < mix.Length; i++)
            {
                float x = i * pitch;
                int k = (int)x;
                if (k + 1 >= d.Length) break;
                float v = Mathf.Lerp(d[k], d[k + 1], x - k);
                float t = (from + i) / (float)rate, edge = 1f;
                if (loopFrom >= 0f) edge = Mathf.Clamp01((t - loopFrom) / 0.15f) * Mathf.Clamp01((loopTo - t) / 0.15f);
                mix[from + i] += v * level * Voices.Master * edge;
            }
        }
        SoundMeter.Wav(path, mix, 1, rate);
        var (low, middle, high) = Spectrum(mix, rate);
        float all = Mathf.Max(low + middle + high, 1e-12f);
        return string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0}: {1:0.0} dB, peak {2:0.0} dB; energy below 1 kHz {3:0}%, 1 to 4 kHz {4:0}%, above 4 kHz {5:0}%",
            System.IO.Path.GetFileName(path), Noise.Db(Noise.Rms(mix)), Noise.Db(mix.Max(Mathf.Abs)), 100f * low / all, 100f * middle / all, 100f * high / all);
    }

    public static Vector3 PlacedSpeaker => speaker != null ? speaker.source.transform.position : Vector3.zero;

    public static void SpeakFrom(Vector3 at)
    {
        if (speaker != null) speaker.source.transform.position = at;
    }

    public static Vector3 NearestShallow(IslandPlan plan, Vector3 ear, float under, float within)
    {
        var from = new Vector2(ear.x, ear.z);
        float best = float.MaxValue;
        var found = ear;
        for (int a = 0; a < 720; a++)
        {
            var way = new Vector2(Mathf.Sin(a * 0.5f * Mathf.Deg2Rad), Mathf.Cos(a * 0.5f * Mathf.Deg2Rad));
            for (float d = 2f; d < within && d < best; d += 2f)
            {
                var p = from + way * d;
                if (plan.Height(p) <= -under) continue;
                best = d;
                found = new Vector3(p.x, 0f, p.y);
                break;
            }
        }
        return found;
    }

    public static Vector3 NearestShallowAny(Vector3 ear, float under, float within)
    {
        var found = ear;
        float best = float.MaxValue;
        foreach (var b in Islands.Instance.Raised)
        {
            var p = NearestShallow(b.plan, ear, under, within);
            float d = new Vector2(p.x - ear.x, p.z - ear.z).magnitude;
            if (p != ear && d < best)
            {
                best = d;
                found = p;
            }
        }
        return found;
    }

    public static string ShotHeard(string group)
    {
        var m = SoundMeter.Instance;
        float own = -120f;
        double rest = 0.0;
        if (m != null)
            foreach (var g in m.GroupsDb)
            {
                if (g.Key == group) own = g.Value;
                else rest += Mathf.Pow(10f, g.Value / 10f);
            }
        Vector3? at = null;
        float newest = float.NegativeInfinity;
        foreach (var s in Voices.Shots)
            if (s.group == group && s.placed && s.start > newest)
            {
                newest = s.start;
                at = s.at;
            }
        var inv = System.Globalization.CultureInfo.InvariantCulture;
        return string.Format(inv, "{0:0.0}|{1:0.0}|{2}|{3:0.0}|{4:0.0}|{5:0.0}", own, rest > 0 ? 10.0 * System.Math.Log10(rest) : -120.0, at.HasValue ? 1 : 0, at?.x ?? 0f, at?.z ?? 0f, newest);
    }

    public static string Bearing(string group, Vector3 truth)
    {
        var cam = Camera.main;
        if (cam == null) return "no camera";
        var ear = cam.transform.position;
        Voice loudest = null;
        float most = 0f;
        foreach (var v in Voices.Loops)
        {
            if (v.group != group || v.source == null) continue;
            float g = Voices.Gain(v, ear) * v.source.volume;
            if (loudest == null || g > most) { loudest = v; most = g; }
        }
        if (loudest == null) return group + ": no voice";
        var at = loudest.source.transform.position;
        float Way(Vector3 p) => Mathf.Atan2(p.x - ear.x, p.z - ear.z) * Mathf.Rad2Deg;
        float placed = Way(at), meant = Way(truth);
        var flat = new Vector3(at.x - ear.x, 0f, at.z - ear.z);
        float side = Mathf.DeltaAngle(cam.transform.eulerAngles.y, placed);
        return string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0}|{1:0}|{2:0}|{3:0.0}|{4:0}|{5:0}|{6:0.00}|{7:0.0}|{8:0}",
            group, Mathf.Repeat(placed, 360f), Mathf.Repeat(meant, 360f), Mathf.Abs(Mathf.DeltaAngle(placed, meant)), flat.magnitude,
            new Vector3(truth.x - ear.x, 0f, truth.z - ear.z).magnitude, loudest.source.spatialBlend, Noise.Db(Mathf.Max(most, 1e-6f)), side);
    }
}
