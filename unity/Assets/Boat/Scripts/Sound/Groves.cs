using System.Collections.Generic;
using UnityEngine;

// The woods and groves of an island as the wind finds them (-ears, #1514): its plants gathered into stands 20 m wide of one kind of voice each (dry palm, leaf, reed, grass, needles), and from where one listens the loudest few of them, each as loud as it is big and near and as the gust that is over it now works it, so a gust is heard in the trees upwind before it is felt. A stand keeps its voice while it is heard.
public sealed class Groves
{
    public enum Kind { Palm, Leaf, Reed, Grass, Needle }

    public const int Kinds = 5, Most = 6;
    public const float Wide = 20f, Within = 170f, Near = 7f, Fills = 16f, Full = 12f, Keeps = 1.35f, Rises = 0.25f, Dies = 1.3f;

    public sealed class Stand
    {
        public Kind kind;
        public Vector2 at;
        public float amount, wide;
    }

    public struct Heard
    {
        public Stand stand;
        public float loud, worked;
    }

    public readonly List<Stand> stands = new();

    static readonly float[] stirs = { 1f, 1.2f, 0.9f, 0.5f, 1.6f };

    public static Kind Of(IslandPlant plant, WoodVoices.Voice voice) => plant switch
    {
        IslandPlant.Bamboo or IslandPlant.BambooStand or IslandPlant.Nipa or IslandPlant.DuneGrass or IslandPlant.Marram => Kind.Reed,
        _ => voice switch
        {
            WoodVoices.Voice.Leaves => Kind.Leaf,
            WoodVoices.Voice.Needles => Kind.Needle,
            WoodVoices.Voice.Fronds => Kind.Palm,
            _ => Kind.Grass,
        },
    };

    readonly Dictionary<long, Stand> cells = new();

    public void Add(Kind kind, Vector2 at, float amount)
    {
        if (amount <= 0f) return;
        long key = ((long)Mathf.FloorToInt(at.x / Wide) << 34) ^ ((long)(Mathf.FloorToInt(at.y / Wide) & 0x7fffffff) << 3) ^ (long)kind;
        if (!cells.TryGetValue(key, out var s))
        {
            cells[key] = s = new Stand { kind = kind, at = at };
            stands.Add(s);
        }
        s.amount += amount;
        s.at += (at - s.at) * (amount / s.amount);
    }

    public static Groves From(List<PlantedPiece> pieces)
    {
        var g = new Groves();
        foreach (var p in pieces)
        {
            var (voice, amount) = WoodVoices.Of(p.kind);
            g.Add(Of(p.kind, voice), new Vector2(p.at.x, p.at.z), amount * p.size);
        }
        return g;
    }

    public const float Level = 1.35f, High = 4f, APalm = 0.45f;

    public static float Pitch(float worked) => 0.92f + 0.14f * worked;

    public static float Worked(Kind kind, float wind) => Mathf.Pow(Mathf.Clamp01(Mathf.InverseLerp(stirs[(int)kind], Full, wind)), 1.1f);

    public static float Size(Stand s) => 1f - Mathf.Exp(-s.amount / Fills);

    public static float Fall(float away) => away >= Within ? 0f : Near / Mathf.Max(away, Near) * (1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(Within * 0.6f, Within, away)));

    public float Leafy(Vector2 ear)
    {
        float round = 0f;
        foreach (var s in stands)
        {
            if (s.kind == Kind.Grass) continue;
            float away = (s.at - ear).magnitude;
            if (away < Wide * 1.6f) round += Size(s) * (1f - away / (Wide * 1.6f));
        }
        return Mathf.Clamp01(round / 1.6f);
    }

    public void Choose(Vector2 ear, Heard[] held)
    {
        for (int i = 0; i < held.Length; i++)
            if (held[i].stand != null && (held[i].stand.at - ear).magnitude > Within && held[i].worked <= 0.001f) held[i] = default;
        var best = new List<(float loud, Stand stand)>();
        foreach (var s in stands)
        {
            float away = (s.at - ear).magnitude;
            if (away >= Within) continue;
            float loud = Size(s) * Fall(away);
            foreach (var h in held) if (h.stand == s) loud *= Keeps;
            best.Add((loud, s));
        }
        best.Sort((a, b) => b.loud.CompareTo(a.loud));
        var kinds = new int[Kinds];
        var chosen = new List<Stand>();
        foreach (var (_, s) in best)
        {
            if (chosen.Count == held.Length) break;
            if (kinds[(int)s.kind] >= 3) continue;
            kinds[(int)s.kind]++;
            chosen.Add(s);
        }
        for (int i = 0; i < held.Length; i++)
            if (held[i].stand != null && !chosen.Remove(held[i].stand)) held[i].loud = -1f;
        foreach (var s in chosen)
            for (int i = 0; i < held.Length; i++)
                if (held[i].stand == null)
                {
                    held[i] = new Heard { stand = s };
                    break;
                }
    }

    public static void Blow(Heard[] held, System.Func<Vector2, float> windAt, float dt)
    {
        for (int i = 0; i < held.Length; i++)
        {
            var s = held[i].stand;
            if (s == null) continue;
            bool goes = held[i].loud < 0f;
            float want = goes ? 0f : Worked(s.kind, windAt(s.at)) * Size(s);
            held[i].worked = Mathf.Lerp(held[i].worked, want, 1f - Mathf.Exp(-dt / (want > held[i].worked ? Rises : goes ? 0.4f : Dies)));
            if (goes && held[i].worked < 0.002f) held[i] = default;
        }
    }
}
