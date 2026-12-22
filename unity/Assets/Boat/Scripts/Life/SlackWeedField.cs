// Slack weed (#1324, behind -slack-weed): floating weed in rows along the belt's wind, with a few fronds, coconuts and planks, lying in the slack between two wind belts; laid by the seed in square cells, thickest over the belts' edge and fading to none a kilometre past the slack into each belt; ported from the trial in core/Experiments/E1324. A row is a line of clumps a few metres long, so each rides the sea at its own point. Where it lies hangs on the seed and the place alone.
using System.Collections.Generic;
using UnityEngine;

public sealed class SlackWeedField
{
    public const string Flag = "-slack-weed";

    public const float Cell = 200f, Fades = 1000f, Within = LitterRound.Within, LongestRow = 60f, ClumpLong = 5f;
    public const int Tries = 8;
    const int Salt = 7919 * 1324;

    public sealed class Strewn
    {
        public AdriftKind kind;
        public float perKm2, shortest, longest, wide;
        public bool row;
    }

    public static readonly Strewn[] Kinds =
    {
        new() { kind = AdriftKind.Weed, perKm2 = 8f, shortest = 20f, longest = LongestRow, row = true },
        new() { kind = AdriftKind.Frond, perKm2 = 10f, shortest = 1f, longest = 3f, wide = 0.3f },
        new() { kind = AdriftKind.Coconut, perKm2 = 5f, shortest = 0.28f, longest = 0.28f, wide = 1f },
        new() { kind = AdriftKind.Plank, perKm2 = 3f, shortest = 1.5f, longest = 4f, wide = 0.08f },
    };

    public readonly int seed;
    public readonly WindBelts belts;
    readonly List<AdriftPiece> round = new(), laid = new();
    (int, int)? laidRound;

    public SlackWeedField(int seed, WindBelts belts)
    {
        this.seed = seed;
        this.belts = belts;
    }

    public static float Profile(float fromEdge) => 1f - Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(fromEdge / (WindBelts.Slack + Fades)));

    public float Thickness(Vector2 at) => Profile(belts.FromEdge(at)) * (1f - WindBelts.EdgeShare(at));

    float U(int i, int j, int k) => Seeded.Unit(seed + Salt, i, j, k);

    public void Lay(int column, int row, List<AdriftPiece> into)
    {
        int i = (int)World.Column(column, 0.0, Cell, World.CellsAround(Cell)), j = row;
        for (int k = 0; k < Kinds.Length; k++)
        {
            var kind = Kinds[k];
            float each = kind.perKm2 * Cell * Cell / 1e6f / Tries;
            for (int n = 0; n < Tries; n++)
            {
                int salt = k * 100 + n * 10;
                float keep = U(i, j, salt);
                if (keep >= each) continue;
                var at = new Vector2((i + U(i, j, salt + 1)) * Cell, (j + U(i, j, salt + 2)) * Cell);
                if (keep >= each * Thickness(at)) continue;
                float length = Mathf.Lerp(kind.shortest, kind.longest, U(i, j, salt + 3)), turned = U(i, j, salt + 4), wide = U(i, j, salt + 5);
                into.Add(new AdriftPiece
                {
                    kind = kind.kind,
                    at = at,
                    length = length,
                    turn = kind.row ? RowTurn(at) + (turned - 0.5f) * 30f : turned * 180f,
                    width = kind.row ? Mathf.Lerp(1.5f, 3f, wide) : length * kind.wide * Mathf.Lerp(0.7f, 1.3f, wide),
                });
            }
        }
    }

    float RowTurn(Vector2 at)
    {
        var w = belts.BeltWind(at);
        return w.sqrMagnitude > 1e-4f ? IslandPlan.BearingOf(w) : 90f;
    }

    public static void Clumps(AdriftPiece row, List<AdriftPiece> into)
    {
        int count = Mathf.Max(1, Mathf.RoundToInt(row.length / ClumpLong)), key = Mathf.RoundToInt(row.at.x * 7f) ^ Mathf.RoundToInt(row.at.y * 13f);
        float each = row.length / count;
        var along = row.Along;
        var across = new Vector2(along.y, -along.x);
        for (int c = 0; c < count; c++)
        {
            float aside = (Seeded.Unit(Salt, key, c, 0) - 0.5f) * 0.4f * row.width;
            into.Add(new AdriftPiece
            {
                kind = row.kind,
                at = row.at + along * ((c + 0.5f) * each - 0.5f * row.length) + across * aside,
                length = each * Mathf.Lerp(0.8f, 1.2f, Seeded.Unit(Salt, key, c, 1)),
                width = row.width * Mathf.Lerp(0.6f, 1.2f, Seeded.Unit(Salt, key, c, 2)),
                turn = row.turn + (Seeded.Unit(Salt, key, c, 3) - 0.5f) * 20f,
            });
        }
    }

    public void Near(Vector2 eye, List<AdriftPiece> into)
    {
        int column = Mathf.FloorToInt(eye.x / Cell), row = Mathf.FloorToInt(eye.y / Cell);
        if (laidRound != (column, row)) LayRound(column, row);
        foreach (var each in round)
        {
            var piece = each;
            piece.at = World.Near(piece.at, eye);
            if ((piece.at - eye).sqrMagnitude <= Within * Within) into.Add(piece);
        }
    }

    void LayRound(int column, int row)
    {
        laidRound = (column, row);
        laid.Clear();
        round.Clear();
        int reach = Mathf.CeilToInt((Within + LongestRow) / Cell);
        for (int j = row - reach; j <= row + reach; j++)
            for (int i = column - reach; i <= column + reach; i++) Lay(i, j, laid);
        foreach (var piece in laid)
            if (piece.kind == AdriftKind.Weed) Clumps(piece, round);
            else round.Add(piece);
    }
}
