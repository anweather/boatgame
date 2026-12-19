using System;

// The plain mixer of the sounds made from real recordings (T181, D58): a sound's bank (pieces cut from free recordings, laid end to end in one clip) and its plan (each piece's length, how many layers, how long a span, how long the fades, the seed) made into one loop whose end fades into its start; each layer a seeded run of spans, each span a stretch of one piece faded in and out at equal power over the last, each layer its own pieces when there are enough, no piece again until three others (or all the others) have played, the same every time from the seed (D2).
public readonly struct PartsPlan
{
    public readonly string name;
    public readonly int[] pieces;
    public readonly float seconds;
    public readonly int layers;
    public readonly float fade;
    public readonly float shortest;
    public readonly float longest;
    public readonly int seed;
    public readonly float rms;

    public PartsPlan(string name, int[] pieces, float seconds, int layers, float fade, float shortest, float longest, int seed, float rms)
    {
        this.name = name;
        this.pieces = pieces;
        this.seconds = seconds;
        this.layers = layers;
        this.fade = fade;
        this.shortest = shortest;
        this.longest = longest;
        this.seed = seed;
        this.rms = rms;
    }

    public int Starts(int piece)
    {
        int at = 0;
        for (int i = 0; i < piece; i++) at += pieces[i];
        return at;
    }
}

public readonly struct PartsSpan
{
    public readonly int layer, piece, from, at, length;

    public PartsSpan(int layer, int piece, int from, int at, int length)
    {
        this.layer = layer;
        this.piece = piece;
        this.from = from;
        this.at = at;
        this.length = length;
    }
}

public static class PartsMixer
{
    public static int Length(PartsPlan plan, int rate) => (int)(plan.seconds * rate);

    public static PartsSpan[] Spans(PartsPlan plan, int rate)
    {
        int n = Length(plan, rate), lap = (int)(plan.fade * rate);
        int least = Math.Max((int)(plan.shortest * rate), 2 * lap + 1);
        var spans = new System.Collections.Generic.List<PartsSpan>();
        for (int layer = 0; layer < plan.layers; layer++)
        {
            int at = (int)(Seeded.Unit(plan.seed, layer, 0) * n), end = at + n, k = 0;
            var recent = new System.Collections.Generic.List<int>();
            while (at < end - lap)
            {
                int piece = Pick(plan, layer, k, recent);
                int most = Math.Min((int)(plan.longest * rate), plan.pieces[piece]);
                int length = least + (int)(Seeded.Unit(plan.seed, layer, k, 1) * Math.Max(0, most - least));
                int left = end + lap - at;
                if (left <= most) length = Math.Min(left, plan.pieces[piece]);
                else if (left - length < least) length = left - least;
                length = Math.Max(Math.Min(length, plan.pieces[piece]), 2 * lap + 1);
                int from = (int)(Seeded.Unit(plan.seed, layer, k, 2) * (plan.pieces[piece] - length));
                spans.Add(new PartsSpan(layer, piece, from, at % n, length));
                at += length - lap;
                recent.Add(piece);
                if (recent.Count > Recent(plan)) recent.RemoveAt(0);
                k++;
            }
        }
        return spans.ToArray();
    }

    public static int Recent(PartsPlan plan) => Math.Min(Pool(plan) - 1, AvoidedAtMost);

    public const int AvoidedAtMost = 3;

    public static bool Shares(PartsPlan plan) => plan.pieces.Length < 2 * plan.layers;

    public static bool InLayer(PartsPlan plan, int piece, int layer) => Shares(plan) || piece % plan.layers == layer;

    static int Pool(PartsPlan plan) => Shares(plan) ? plan.pieces.Length : plan.pieces.Length / plan.layers;

    static int Pick(PartsPlan plan, int layer, int k, System.Collections.Generic.List<int> recent)
    {
        var free = new System.Collections.Generic.List<int>();
        for (int piece = 0; piece < plan.pieces.Length; piece++)
            if (InLayer(plan, piece, layer) && !recent.Contains(piece)) free.Add(piece);
        return free[Math.Min((int)(Seeded.Unit(plan.seed, layer, k, 0) * free.Count), free.Count - 1)];
    }

    public static float[] Loop(PartsPlan plan, float[] bank, int rate)
    {
        int n = Length(plan, rate), lap = (int)(plan.fade * rate);
        var loop = new float[n];
        var starts = new int[plan.pieces.Length];
        for (int i = 1; i < starts.Length; i++) starts[i] = starts[i - 1] + plan.pieces[i - 1];
        float layered = 1f / (float)Math.Sqrt(plan.layers);
        foreach (var s in Spans(plan, rate))
            for (int i = 0; i < s.length; i++)
            {
                int source = starts[s.piece] + s.from + i;
                if (source >= bank.Length) break;
                loop[(s.at + i) % n] += bank[source] * Fade(i, s.length, lap) * layered;
            }
        return plan.rms > 0f ? Scaled(loop, plan.rms) : loop;
    }

    public static float Fade(int i, int length, int lap)
    {
        if (lap <= 0) return 1f;
        float x = Math.Min(Math.Min(i + 0.5f, length - i - 0.5f) / lap, 1f);
        return (float)Math.Sin(0.5 * Math.PI * x);
    }

    public static float Rms(float[] x)
    {
        double sum = 0.0;
        foreach (float v in x) sum += v * v;
        return x.Length > 0 ? (float)Math.Sqrt(sum / x.Length) : 0f;
    }

    static float[] Scaled(float[] x, float rms)
    {
        float now = Rms(x);
        if (now <= 0f) return x;
        float k = rms / now;
        for (int i = 0; i < x.Length; i++) x[i] = Soft(x[i] * k);
        return x;
    }

    public static float Soft(float v) => Math.Abs(v) <= 0.9f ? v : Math.Sign(v) * (0.9f + 0.1f * (float)Math.Tanh((Math.Abs(v) - 0.9f) / 0.1f));
}
