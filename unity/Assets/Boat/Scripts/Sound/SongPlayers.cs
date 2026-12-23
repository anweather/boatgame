using UnityEngine;

// The old song played on things (#1628): a shell blown at the shrine, and what each of five cities has kept it on, each from what that city is made of: flutes of bone whose last notes a second flute gives back, stilts struck in pairs (a lamp and its double), drums of cap skin that come at the tune sideways, a hull's ropes plucked in one long haggling run over the hull's own boom, and pipes the giant's breath blows, that end as a question. The same notes as the voices' (OldSong). Plain sums (D2), compiled by Unity and the core alike.
public static class SongPlayers
{
    const int Block = 32, Most = 24;
    const float Step = Block / (float)Noise.Rate;

    struct Blown
    {
        public float home, slide, attack, fades, falls, breath, narrow, waver, waverHz, scoop, sag, loose, swell, noiseUnder;
        public bool joined;
        public uint seed;
    }

    delegate float Weight(int harmonic, float hz, float loud);

    static float Pitch(float home, float degree) => home * Mathf.Pow(2f, degree / 12f);

    static Maker Seeded(uint seed)
    {
        var m = new Maker { state = seed * 2654435761u + 1u };
        for (int i = 0; i < 16; i++) m.White();
        return m;
    }

    static Vector2 Slow(float seconds)
    {
        float k = Mathf.Min(1f, Step / seconds);
        return new Vector2(k, Mathf.Sqrt((2f - k) / k) * 1.732f);
    }

    static float[] Blow(in Blown p, Sung[] notes, float seconds, Weight weigh)
    {
        int n = (int)(seconds * Noise.Rate), blocks = n / Block + 2;
        var m = Seeded(p.seed);
        float[] want = new float[blocks], loud = new float[blocks], chiff = new float[blocks];
        for (int b = 0; b < blocks; b++) want[b] = notes[0].note.degree;
        for (int k = 0; k < notes.Length; k++)
        {
            var s = notes[k];
            bool follows = k + 1 < notes.Length, joins = p.joined && follows && !notes[k + 1].first, joined = p.joined && !s.first;
            float off = p.loose * m.White(), size = 0.86f + 0.2f * m.Unit() + 0.02f * s.note.degree, ends = joins ? notes[k + 1].at : s.Ends - 0.06f, until = follows ? notes[k + 1].at - 0.02f : seconds;
            for (int b = Mathf.Max(0, (int)((s.at - 0.01f) / Step)); b < blocks && b * Step < Mathf.Max(until, ends); b++)
            {
                float t = b * Step - s.at, left = ends - b * Step, u = Mathf.Clamp01(t / Mathf.Max(0.1f, ends - s.at));
                want[b] = s.note.degree + off - (joined ? 0f : p.scoop * Mathf.Exp(-Mathf.Max(0f, t) / 0.07f)) - (s.last ? p.sag * Mathf.Clamp01(1f - left / 0.35f) : 0f);
                float body = size * Mathf.Lerp(1f, 0.75f + 0.4f * Mathf.Sin(Mathf.PI * Mathf.Pow(u, 0.8f)), p.swell);
                if (!joined) body *= 1f - Mathf.Exp(-Mathf.Max(0f, t) / p.attack);
                else body *= 1f - 0.25f * Mathf.Exp(-(t / 0.05f) * (t / 0.05f));
                if (!joins) body *= Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(left / p.fades));
                loud[b] = left > -0.001f ? body : 0f;
                chiff[b] = joined ? 0.4f * Mathf.Exp(-Mathf.Max(0f, t) / 0.04f) : Mathf.Exp(-Mathf.Max(0f, t) / 0.07f);
            }
        }
        float[] made = new float[n], gain = new float[Most + 1], step = new float[Most + 1], own = new float[Most + 1], pipes = new float[3 * 4];
        Vector2 slow = Slow(0.9f), quick = Slow(0.02f), each = Slow(0.12f);
        float at = want[0], drift = 0f, grain = 0f, turned = 0f, puff = 0f, air = 0f, heardAt = 0f;
        double phase = 0.0;
        for (int b = 0; b * Block < n; b++)
        {
            at += (want[b] - at) * (1f - Mathf.Exp(-Step / p.slide));
            drift += (m.White() - drift) * slow.x;
            grain += (m.White() - grain) * quick.x;
            puff += (m.White() - puff) * slow.x;
            turned += p.waverHz * Step * (1f + 0.1f * drift * slow.y);
            float shake = Mathf.Sin(turned * 2f * Mathf.PI), l = loud[b] * (1f + p.waver * (0.6f * shake + 0.5f * Mathf.Clamp(puff * slow.y, -2f, 2f)) + 0.03f * grain * quick.y);
            float hz = Pitch(p.home, at + 0.05f * Mathf.Clamp(drift * slow.y, -2.5f, 2.5f) + 0.035f * grain * quick.y + 0.25f * p.waver * shake);
            int many = Mathf.Min(Most, (int)(8000f / hz));
            for (int k = 1; k <= Most; k++)
            {
                own[k] += (m.White() - own[k]) * each.x;
                float to = k <= many ? l * weigh(k, hz * k, l) * (1f + 0.06f * own[k] * each.y) : 0f;
                step[k] = (to - gain[k]) / Block;
            }
            for (int k = 0; k < 3; k++)
            {
                float f = hz * (k + 1), r = Mathf.Exp(-Mathf.PI * p.narrow * (1f + k) / Noise.Rate);
                pipes[k * 4 + 2] = 2f * r * Mathf.Cos(2f * Mathf.PI * Mathf.Min(f, 9000f) / Noise.Rate);
                pipes[k * 4 + 3] = r * r;
            }
            float blows = p.breath * (loud[b] + 0.9f * chiff[b] * Mathf.Min(1f, loud[b] * 3f + 0.1f)), across = Mathf.Sqrt(p.narrow / Noise.Rate) * 3f;
            for (int i = b * Block, end = Mathf.Min(n, i + Block); i < end; i++)
            {
                phase += hz / Noise.Rate;
                if (phase >= 1.0) phase -= 1.0;
                float turn = (float)(phase * 2.0 * System.Math.PI), c1 = Mathf.Cos(turn), s1 = Mathf.Sin(turn), c = 1f, s = 0f, sum = 0f;
                for (int k = 1; k <= many; k++)
                {
                    float cn = c * c1 - s * s1;
                    s = c * s1 + s * c1;
                    c = cn;
                    gain[k] += step[k];
                    sum += gain[k] * s;
                }
                air += (blows - air) * 0.004f;
                float w = m.White() * air, through = 0f;
                for (int k = 0; k < 3; k++)
                {
                    int q = k * 4;
                    float y = pipes[q + 2] * pipes[q] - pipes[q + 3] * pipes[q + 1] + w * across * Mathf.Sin(2f * Mathf.PI * Mathf.Min(hz * (k + 1), 9000f) / Noise.Rate) / (1f + k);
                    pipes[q + 1] = pipes[q];
                    pipes[q] = y;
                    through += y;
                }
                heardAt += (w - heardAt) * 0.35f;
                made[i] = sum + through + heardAt * p.noiseUnder;
            }
            for (int k = many + 1; k <= Most; k++) gain[k] = 0f;
        }
        return made;
    }

    public static float[] Shell(Sung[] notes, float home, float seconds, uint seed)
    {
        var p = new Blown { home = home, slide = 0.055f, attack = 0.11f, fades = 0.3f, breath = 0.16f, narrow = 60f, waver = 0.05f, waverHz = 4.3f, scoop = 1.8f, sag = 0.8f, loose = 0.12f, swell = 0.9f, noiseUnder = 0.25f, joined = true, seed = seed };
        return Blow(p, notes, seconds, (k, f, l) =>
        {
            float bell = 0.75f + 0.9f * Mathf.Exp(-(f - 560f) * (f - 560f) / (2f * 230f * 230f));
            return 0.5f * bell * Mathf.Exp(-(k - 1) * (1.35f - 0.75f * Mathf.Clamp01(l)));
        });
    }

    public static float[] Flute(Sung[] notes, float home, float seconds, uint seed) =>
        Blow(new Blown { home = home, slide = 0.03f, attack = 0.07f, fades = 0.2f, breath = 0.13f, narrow = 34f, waver = 0.09f, waverHz = 4.6f, scoop = 0.6f, sag = 0.45f, loose = 0.09f, swell = 0.7f, noiseUnder = 0.1f, joined = true, seed = seed }, notes, seconds,
            (k, f, l) => k switch { 1 => 0.5f, 2 => 0.09f * l, 3 => 0.035f * l, 4 => 0.012f * l, _ => 0f });

    public static float[] Pipes(Sung[] notes, float home, float seconds, uint seed)
    {
        var made = Blow(new Blown { home = home, slide = 0.09f, attack = 0.35f, fades = 0.5f, breath = 0.32f, narrow = 13f, waver = 0.1f, waverHz = 2.1f, scoop = 0.5f, sag = -1.3f, loose = 0.07f, swell = 1f, noiseUnder = 0.05f, joined = true, seed = seed }, notes, seconds,
            (k, f, l) => 0.26f * Mathf.Exp(-(k - 1) * 0.95f) * ((k & 1) == 1 ? 1f : 0.45f));
        var above = Blow(new Blown { home = home * 2f, slide = 0.12f, attack = 0.5f, fades = 0.6f, breath = 0.25f, narrow = 16f, waver = 0.16f, waverHz = 1.7f, scoop = 0.3f, sag = -1.3f, loose = 0.1f, swell = 1f, noiseUnder = 0.03f, joined = true, seed = seed + 5u }, notes, seconds,
            (k, f, l) => k == 1 ? 0.16f : k == 2 ? 0.03f : 0f);
        for (int i = 0; i < made.Length; i++) made[i] += 0.5f * above[i];
        return made;
    }

    public static float[] Breath(Sung[] notes, float seconds, uint seed)
    {
        var made = new float[(int)(seconds * Noise.Rate)];
        var m = Seeded(seed);
        float a = 0f, b = 0f, c = 0f, loud = 0f, darkness = Noise.Pass(420f);
        int k = 0, starts = 0;
        for (int i = 0; i < made.Length; i++)
        {
            float t = i / (float)Noise.Rate;
            while (k < notes.Length && notes[k].Ends < t) k++;
            if (k < notes.Length && notes[k].first) starts = k;
            int next = k;
            while (next < notes.Length && !notes[next].first) next++;
            float to = next < notes.Length ? notes[next].at - t : 9f, draws = to < 1.5f && to > 0.1f ? Mathf.Sin(Mathf.PI * (1.5f - to) / 1.4f) : 0f, lets = k < notes.Length && t > notes[starts].at ? 0.4f : 0f;
            loud += (Mathf.Max(draws, lets) - loud) * 0.0003f;
            float w = m.White(), shut = darkness * (0.6f + 0.9f * loud);
            Noise.Low(ref b, Noise.Low(ref a, w, shut), shut);
            Noise.Low(ref c, b, 0.012f);
            made[i] = (b - c) * loud;
        }
        return made;
    }

    static void Strike(float[] made, float at, float hz, float loud, float hard, float falls, float[] ratio, float[] dies, float[] share, ref Maker m)
    {
        int from = (int)(at * Noise.Rate);
        if (from < 0) return;
        float longest = 0f;
        foreach (float d in dies) longest = Mathf.Max(longest, d);
        int last = Mathf.Min(made.Length, from + (int)(longest * 7f * Noise.Rate));
        for (int k = 0; k < ratio.Length; k++)
        {
            float f = hz * ratio[k] * (1f + 0.004f * m.White()), g = loud * share[k] * (0.85f + 0.3f * m.Unit()), phase = 0f, die = Mathf.Exp(-1f / (dies[k] * (0.9f + 0.2f * m.Unit()) * Noise.Rate)), held = 1f;
            if (f > 9000f) continue;
            for (int i = from; i < last; i++)
            {
                float t = (i - from) / (float)Noise.Rate;
                phase += f * (1f + falls * Mathf.Exp(-t / 0.045f)) / Noise.Rate;
                if (phase >= 1f) phase -= 1f;
                held *= die;
                made[i] += g * held * (1f - Mathf.Exp(-t / hard)) * Mathf.Sin(phase * 2f * Mathf.PI);
            }
        }
        float low = 0f, under = 0f, shut = Noise.Pass(0.35f / hard);
        for (int i = from; i < Mathf.Min(made.Length, from + (int)(0.05f * Noise.Rate)); i++)
        {
            float t = (i - from) / (float)Noise.Rate;
            Noise.Low(ref low, m.White(), shut);
            Noise.Low(ref under, low, shut * 0.2f);
            made[i] += (low - under) * loud * 1.1f * Mathf.Exp(-t / 0.007f) * Mathf.Clamp01(t / (hard * 0.5f));
        }
    }

    static readonly float[] stiltRatio = { 1f, 2.71f, 5.15f }, stiltDies = { 0.3f, 0.09f, 0.035f }, stiltShare = { 0.5f, 0.13f, 0.06f };
    static readonly float[] twinRatio = { 1f, 2.02f, 2.71f }, twinDies = { 0.38f, 0.12f, 0.05f }, twinShare = { 0.5f, 0.07f, 0.04f };
    static readonly float[] capRatio = { 1f, 1.5f, 1.98f, 2.44f }, capDies = { 0.42f, 0.24f, 0.13f, 0.07f }, capShare = { 0.55f, 0.2f, 0.09f, 0.05f };
    static readonly float[] hullRatio = { 1f, 1.57f, 2.23f, 3.4f }, hullDies = { 0.32f, 0.2f, 0.11f, 0.05f }, hullShare = { 0.6f, 0.3f, 0.18f, 0.08f };
    static readonly float[] woodRatio = { 1f, 1.83f, 2.9f }, woodDies = { 0.045f, 0.03f, 0.016f }, woodShare = { 0.4f, 0.25f, 0.15f };
    static readonly float[] skinRatio = { 1f, 1.59f, 2.14f }, skinDies = { 0.5f, 0.25f, 0.12f }, skinShare = { 0.6f, 0.22f, 0.1f };

    public static float[] Stilts(Sung[] notes, float home, float seconds, float bar, uint seed)
    {
        var made = new float[(int)(seconds * Noise.Rate)];
        var m = Seeded(seed);
        float eighth = bar / OldSong.EighthsPerBar;
        foreach (var s in notes)
        {
            float hz = Pitch(home, s.note.degree), strong = s.eighth == 0 ? 1f : 0.78f;
            for (int pair = 0; pair * 2 < s.note.eighths || pair == 0; pair++)
            {
                float at = s.at + pair * 2f * eighth, soft = pair == 0 ? 1f : 0.45f, second = s.note.eighths == 1 ? 0.5f : 1f;
                Strike(made, at + 0.006f * m.White(), hz, strong * soft * (0.9f + 0.2f * m.Unit()), 0.0016f, 0f, stiltRatio, stiltDies, stiltShare, ref m);
                Strike(made, at + second * eighth + 0.009f * m.White(), hz * 0.996f, 0.42f * strong * soft * (0.85f + 0.3f * m.Unit()), 0.005f, 0.012f, twinRatio, twinDies, twinShare, ref m);
            }
        }
        for (float at = notes[0].at; at < notes[notes.Length - 1].Ends; at += bar * 0.5f)
            Strike(made, at + 0.01f * m.White(), 74f * (1f + 0.03f * m.White()), 0.3f + 0.1f * m.White(), 0.006f, 0.1f, woodRatio, woodDies, woodShare, ref m);
        return made;
    }

    public static float[] Caps(Sung[] notes, float home, float seconds, float bar, uint seed)
    {
        var made = new float[(int)(seconds * Noise.Rate)];
        var m = Seeded(seed);
        float eighth = bar / OldSong.EighthsPerBar;
        for (int k = 0; k < notes.Length; k++)
        {
            var s = notes[k];
            float strong = s.eighth == 0 ? 1f : 0.75f, late = 0.03f + 0.02f * m.White();
            int near = s.note.degree + ((k & 1) == 0 ? 2 : -3);
            if (s.note.eighths > 1) Strike(made, s.at - eighth * 0.33f, Pitch(home, near), 0.22f * strong, 0.007f, 0.05f, capRatio, capDies, capShare, ref m);
            Strike(made, s.at + late, Pitch(home, s.note.degree), strong * (0.88f + 0.2f * m.Unit()), 0.005f, 0.045f, capRatio, capDies, capShare, ref m);
            for (int again = 2; again < s.note.eighths; again++)
                Strike(made, s.at + again * eighth + late + 0.012f * m.White(), Pitch(home, s.note.degree), (0.34f - 0.06f * again) * strong, 0.007f, 0.04f, capRatio, capDies, capShare, ref m);
        }
        int beat = 0;
        for (float at = notes[0].at; at < notes[notes.Length - 1].Ends; at += eighth, beat++)
        {
            int into = beat % 8;
            if (into == 0 || into == 3 || into == 6) Strike(made, at + 0.012f * m.White(), 66f, into == 0 ? 0.55f : 0.3f, 0.009f, 0.12f, capRatio, capDies, capShare, ref m);
            if (into == 2 || into == 5 || into == 7) Strike(made, at + 0.012f * m.White(), 410f * (1f + 0.1f * m.White()), 0.12f * (0.7f + 0.6f * m.Unit()), 0.003f, 0.03f, woodRatio, woodDies, woodShare, ref m);
        }
        return made;
    }

    static void Pluck(float[] made, float at, float hz, float loud, float dies, float soft, ref Maker m)
    {
        int from = (int)(at * Noise.Rate);
        float whole = Noise.Rate / hz - 0.5f;
        int size = (int)whole;
        float part = whole - size, keep = Mathf.Pow(10f, -3f / (hz * dies)), low = 0f, last = 0f, passed = 0f, mean = 0f;
        var rope = new float[size + 1];
        for (int i = 0; i <= size; i++)
        {
            float u = i / (float)size, bent = u < 0.17f ? u / 0.17f : (1f - u) / 0.83f;
            Noise.Low(ref low, m.White(), soft);
            rope[i] = bent + low * 0.5f;
            mean += rope[i] / (size + 1);
        }
        for (int i = 0; i <= size; i++) rope[i] -= mean;
        int k = 0;
        for (int i = Mathf.Max(0, from), end = Mathf.Min(made.Length, from + (int)(dies * Noise.Rate)); i < end; i++)
        {
            float x = rope[k], y = rope[(k + 1) % (size + 1)], read = x + (y - x) * (1f - part), t = (i - from) / (float)Noise.Rate;
            float next = keep * (0.5f * read + 0.5f * last);
            last = read;
            rope[k] = next;
            k = (k + 1) % (size + 1);
            passed += (read - passed) * 0.5f;
            made[i] += passed * loud * Mathf.Clamp01(t / 0.003f) * Mathf.Clamp01((dies - t) / (dies * 0.3f));
        }
    }

    public static float[] Ropes(Sung[] notes, float home, float seconds, float bar, uint seed)
    {
        var made = new float[(int)(seconds * Noise.Rate)];
        var m = Seeded(seed);
        float eighth = bar / OldSong.EighthsPerBar;
        foreach (var s in notes)
        {
            float strong = s.eighth == 0 ? 1f : 0.75f, hz = Pitch(home, s.note.degree);
            Pluck(made, s.at, hz, 0.42f * strong * (0.9f + 0.2f * m.Unit()), 1.5f, 0.25f, ref m);
            Pluck(made, s.at + 0.012f + 0.008f * m.Unit(), hz * 2.004f, 0.2f * strong, 0.9f, 0.4f, ref m);
            for (int again = 1; again < s.note.eighths; again++)
                Pluck(made, s.at + again * eighth + 0.008f * m.White(), hz * (again % 2 == 1 ? 1f : 2.003f), 0.17f * (0.8f + 0.4f * m.Unit()), 0.7f, 0.3f, ref m);
        }
        int beat = 0;
        for (float at = notes[0].at; at < notes[notes.Length - 1].Ends; at += eighth, beat++)
        {
            int into = beat % 4;
            if (into == 0) Strike(made, at + 0.008f * m.White(), 61f, 0.85f, 0.006f, 0.06f, hullRatio, hullDies, hullShare, ref m);
            else if (into == 2) Strike(made, at + 0.008f * m.White(), 97f, 0.4f, 0.004f, 0.04f, hullRatio, hullDies, hullShare, ref m);
            if (into == 3 || beat % 16 == 13) Strike(made, at + 0.012f * m.White(), 330f * (1f + 0.08f * m.White()), 0.2f, 0.0018f, 0f, woodRatio, woodDies, woodShare, ref m);
        }
        return made;
    }

    public static float[] Drum(float[] at, float hz, float loud, float seconds, uint seed)
    {
        var made = new float[(int)(seconds * Noise.Rate)];
        var m = Seeded(seed);
        foreach (float t in at) Strike(made, t + 0.01f * m.White(), hz, loud * (0.85f + 0.3f * m.Unit()), 0.011f, 0.09f, skinRatio, skinDies, skinShare, ref m);
        return made;
    }
}
