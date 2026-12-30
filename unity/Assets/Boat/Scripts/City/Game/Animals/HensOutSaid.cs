using System.Globalization;
using UnityEngine;

// What the three hens that are out in the dark are doing (-first-evening), as the machine that keeps the world says it and every other hears it: how far the evening is, and of each hen what she does, since when on the world's clock, from where to where and how fast, in whose hands and how much she minds it. Where she is at any moment is a sum of these alone (At), so a friend, one who comes late and a save all have the same hens. Its text is what is sent and kept.
public enum HensEvening { Not, Creaks, Out, In, Over }

public enum HenDoes { Roosts, Flies, Sits, Stares, Held, Comes }

public struct HenSaid
{
    public const float Turns = 5f;

    public HenDoes does;
    public double since;
    public Vector2 from, to;
    public float pace, faces, facedAt, minds, went;
    public int who, tired;

    public bool Out => does != HenDoes.Roosts;

    public bool AtRest => does is HenDoes.Sits or HenDoes.Stares;

    float Along(double clock) => Mathf.Min((float)System.Math.Max(0.0, clock - since) * pace, (to - from).magnitude);

    public Vector2 At(double clock) => (to - from).sqrMagnitude < 1e-6f ? from : from + (to - from).normalized * Along(clock);

    public bool Arrived(double clock) => (to - from).magnitude - Along(clock) < 0.02f;

    public float Went(double clock) => went + Along(clock);

    public float Facing(double clock)
    {
        float most = Turns * (float)System.Math.Max(0.0, clock - since);
        return facedAt + Mathf.Clamp(Mathf.DeltaAngle(facedAt * Mathf.Rad2Deg, faces * Mathf.Rad2Deg) * Mathf.Deg2Rad, -most, most);
    }
}

public sealed class HensOutSaid
{
    public const int Version = 1, Hens = 3, Head = 5, Fields = 13;

    public HensEvening evening;
    public int day = -1, brought;
    public double since, until;
    public readonly HenSaid[] hens = new HenSaid[Hens];

    public bool Shown => evening is HensEvening.Creaks or HensEvening.Out or HensEvening.In;

    static string N(double v) => v.ToString("0.###", CultureInfo.InvariantCulture);

    public string Text
    {
        get
        {
            if (evening == HensEvening.Not) return "";
            var text = new System.Text.StringBuilder(string.Join(" ", N(Version), N((int)evening), N(day), N(brought), N(since), N(until)));
            foreach (var h in hens)
                foreach (double v in new[] { (int)h.does, h.since, h.from.x, h.from.y, h.to.x, h.to.y, h.pace, h.faces, h.facedAt, h.minds, h.went, h.who, h.tired }) text.Append(' ').Append(N(v));
            return text.ToString();
        }
    }

    public static HensOutSaid Read(string text)
    {
        if (string.IsNullOrEmpty(text)) return new HensOutSaid();
        var w = text.Split(' ');
        if (w.Length != 1 + Head + Hens * Fields) return null;
        var n = new double[w.Length];
        for (int i = 0; i < w.Length; i++)
            if (!double.TryParse(w[i], NumberStyles.Float, CultureInfo.InvariantCulture, out n[i]) || double.IsNaN(n[i]) || double.IsInfinity(n[i])) return null;
        if (n[0] != Version || n[1] < 0 || n[1] > (int)HensEvening.Over) return null;
        var said = new HensOutSaid { evening = (HensEvening)(int)n[1], day = (int)n[2], brought = (int)n[3], since = n[4], until = n[5] };
        for (int k = 0; k < Hens; k++)
        {
            int i = 1 + Head + k * Fields;
            if (n[i] < 0 || n[i] > (int)HenDoes.Comes) return null;
            said.hens[k] = new HenSaid
            {
                does = (HenDoes)(int)n[i], since = n[i + 1], from = new((float)n[i + 2], (float)n[i + 3]), to = new((float)n[i + 4], (float)n[i + 5]), pace = (float)n[i + 6],
                faces = (float)n[i + 7], facedAt = (float)n[i + 8], minds = (float)n[i + 9], went = (float)n[i + 10], who = (int)n[i + 11], tired = (int)n[i + 12],
            };
        }
        return said;
    }
}
