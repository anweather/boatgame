using UnityEngine;

// The stretch of distances over which a square of plants stays drawn as it is (IslandPlantStand): once every share of it is what its distance asks (TreeLevels.Goal), its levels are not worked out again until the eye has crossed the next place where a lot of its plants goes over, or its shadow's line.
public readonly struct CalmBand
{
    const float Sliver = 0.0001f;

    readonly float from, to;

    CalmBand(float from, float to) => (this.from, this.to) = (from, to);

    public bool Holds(float away) => away >= from && away < to;

    public float Room(float away) => Mathf.Min(away - from, to - away);

    public static CalmBand Of(float away, (float share, float line) shown, (float share, float line) whole, (float share, float line) distant, float shadeTo, float least = 0f, float most = 0f)
    {
        bool still = shown.share == TreeLevels.Goal(away, shown.line) && whole.share == TreeLevels.Goal(away, whole.line) && distant.share == 1f - TreeLevels.Goal(away, distant.line);
        return still ? new CalmBand(0f, float.PositiveInfinity).Lots(away, shown.line).Lots(away, whole.line).Lots(away, distant.line).Line(away, shadeTo).Line(away, least).Line(away, most) : default;
    }

    CalmBand Lots(float away, float line)
    {
        var band = Near(away, line);
        for (int lot = 0; lot < TreeLevels.Lots; lot++) band = band.Near(away, TreeLevels.Step(line, lot));
        return band;
    }

    CalmBand Near(float away, float line) => Mathf.Abs(away - line) <= line * Sliver ? default : Line(away, line * (1f - Sliver)).Line(away, line * (1f + Sliver));

    CalmBand Line(float away, float line) => line <= away ? new CalmBand(Mathf.Max(from, line), to) : new CalmBand(from, Mathf.Min(to, line));
}
