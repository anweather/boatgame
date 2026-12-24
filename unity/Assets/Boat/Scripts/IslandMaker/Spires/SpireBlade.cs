using UnityEngine;

// One blade of a spire (brief 406) as a solid: the city mountain's own broken blade (PeakMountain.Blade: flat sides that meet in edges, a top broken aslant, split or with a piece fallen) in the size asked for, its face roughened, so that the great island and the small are cut by one hand. Its sides fall away steeply and nowhere hang, so nothing of it can end in the air; Heart is where it stands highest, and at every height under that it is stone. Metres from the island's middle, x east, y up from the sea, z north. Inside is above nought, about as many metres as to the nearest face. Plain sums, any thread.
public readonly struct SpireBlade
{
    public const float Drawn = 600f, Falls = 13f, Rugged = 12f, RuggedOver = 34f, Rough = 0.8f, Ends = 2400f, Under = 0.35f;
    const int Looks = 13, Ways = 12, Halvings = 12;

    public readonly Vector2 at, heart;
    public readonly float foot, top, scale, wide, fin, cos, sin, summit, thick, footRound, reaches;
    public readonly PeakMountain.Form form;

    public SpireBlade(Vector2 at, float foot, float top, float scale, float wide, float turn, float fin, PeakMountain.Form form) : this()
    {
        (this.at, this.foot, this.top, this.scale, this.wide, this.fin, this.form) = (at, foot, top, scale, wide, fin, form);
        (cos, sin) = (Mathf.Cos(turn), Mathf.Sin(turn));
        summit = float.MinValue;
        for (int k = 0; k < Looks * Looks; k++)
        {
            float a = (k % Looks * 2f / (Looks - 1) - 1f) * wide * fin * scale, b = (k / Looks * 2f / (Looks - 1) - 1f) * wide * scale;
            var p = at + new Vector2(a * cos - b * sin, a * sin + b * cos);
            float high = HighAt(p);
            if (high > summit) (summit, heart) = (high, p);
        }
        thick = 2f * MeanRound(Mathf.Lerp(foot, summit, 0.5f), out _);
        footRound = MeanRound(foot, out _);
        MeanRound(foot - Under * High, out float most);
        reaches = most + (heart - at).magnitude;
    }

    public float High => summit - foot;

    public float Ratio => High / thick;

    public float HighAt(Vector2 p)
    {
        float x = p.x - at.x, z = p.y - at.y;
        float a = (x * cos + z * sin) / (fin * scale), b = (-x * sin + z * cos) / scale;
        return top + scale * (PeakMountain.Blade(a, b, wide, form, 0f) - Rugged * Mathf.Abs(PeakRock.Noise((p.x + PeakMountain.TownHalf) / (RuggedOver * scale), 0f, (p.y + PeakMountain.TownHalf) / (RuggedOver * scale), 156)));
    }

    public float RoundAt(float y, Vector2 way)
    {
        float near = 0f, far = Ends * scale / 7f + 2f * wide * scale * Mathf.Max(fin, 1f);
        for (int k = 0; k < Halvings; k++)
        {
            float middle = 0.5f * (near + far);
            if (HighAt(heart + way * middle) > y) near = middle;
            else far = middle;
        }
        return near;
    }

    float MeanRound(float y, out float most)
    {
        float sum = 0f;
        most = 0f;
        for (int k = 0; k < Ways; k++)
        {
            float a = 2f * Mathf.PI * k / Ways, round = RoundAt(y, new Vector2(Mathf.Cos(a), Mathf.Sin(a)));
            sum += round;
            most = Mathf.Max(most, round);
        }
        return sum / Ways;
    }

    public float Inside(Vector3 p, bool plain = false)
    {
        var flat = new Vector2(p.x, p.z);
        float off = (flat - heart).magnitude - reaches;
        if (off > 20f) return -off;
        float inside = (HighAt(flat) - p.y) / Falls;
        return plain || Mathf.Abs(inside) > 3f ? inside : inside + Rough * Mathf.Min(1f, scale * 2f) * PeakRock.Noise(p.x / 7f, p.y / 60f, p.z / 7f, 158);
    }
}
