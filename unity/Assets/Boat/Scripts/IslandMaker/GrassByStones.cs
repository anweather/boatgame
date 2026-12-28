using System.Collections.Generic;
using UnityEngine;

// Grass beside the small stones laid on a village's ground (#1709): the map the grass is kept off by (VillageGroundMap.bare, half a metre a cell) knew nothing of them, so blades stood up through the white stones along the street. Here it is laid again Finer cells to the old one, the same everywhere else, with every stone's round shut to its edge, and on the side away from the way a tuft let grow against about half of them, by the stone's own place, so the same ones have it each time.
public static class GrassByStones
{
    public readonly struct Stone
    {
        public readonly Vector2 at, away;
        public readonly float round;

        public Stone(Vector2 at, float round, Vector2 away) => (this.at, this.round, this.away) = (at, round, away);

        public Stone From(Vector2 middle) => new(at - middle, round, away);
    }

    public const int Finer = 4;
    public const float Shuts = 0.05f, Beside = 0.11f, AtItsEdge = 0.8f, TuftShare = 0.6f, TuftRound = 0.2f, TuftOut = 0.12f, TuftTurn = 50f;
    const int Salt = 17091;

    public static KeptGround Laid(KeptGround bare, IReadOnlyList<Stone> stones)
    {
        if (stones.Count == 0) return bare;
        float cell = bare.cell / Finer;
        var span = new Vector2(bare.wide - 1, bare.deep - 1) * bare.cell;
        var lo = bare.from + Vector2.one * (cell * 2f);
        var laid = new KeptGround(lo, lo + span - Vector2.one * (cell * 4f), cell);
        LowWork.For(0, laid.deep, z =>
        {
            for (int x = 0; x < laid.wide; x++) laid.cells[z * laid.wide + x] = Byte(bare.Sampled(At(laid, x, z)));
        });
        foreach (var s in stones)
            if (Tuft(s) is { } tuft) Each(laid, tuft, TuftRound, (k, d) => laid.cells[k] = (byte)Mathf.Min(laid.cells[k], Byte(d / TuftRound * 2f - 1f)));
        foreach (var s in stones) Each(laid, s.at, s.round + Beside, (k, d) => laid.cells[k] = (byte)Mathf.Max(laid.cells[k], Byte(Shut(d - s.round))));
        return laid;
    }

    public static float Shut(float past) => past <= Shuts ? 1f : AtItsEdge * Mathf.Clamp01(1f - (past - Shuts) / (Beside - Shuts));

    public static Vector2? Tuft(Stone s)
    {
        int x = Mathf.RoundToInt(s.at.x * 100f), z = Mathf.RoundToInt(s.at.y * 100f), own = x * 7919 + z;
        if (Seeded.Unit(own, Salt) >= TuftShare) return null;
        float turn = (Seeded.Unit(own, Salt + 1) * 2f - 1f) * TuftTurn * Mathf.Deg2Rad;
        var away = new Vector2(s.away.x * Mathf.Cos(turn) - s.away.y * Mathf.Sin(turn), s.away.x * Mathf.Sin(turn) + s.away.y * Mathf.Cos(turn));
        return s.at + away * (s.round + TuftOut);
    }

    static Vector2 At(KeptGround g, int x, int z) => g.from + new Vector2(x, z) * g.cell;

    static byte Byte(float v) => (byte)Mathf.RoundToInt(Mathf.Clamp01(v) * 255f);

    static void Each(KeptGround g, Vector2 at, float reach, System.Action<int, float> cell)
    {
        int x0 = Mathf.Max(0, Mathf.CeilToInt((at.x - reach - g.from.x) / g.cell)), x1 = Mathf.Min(g.wide - 1, Mathf.FloorToInt((at.x + reach - g.from.x) / g.cell));
        int z0 = Mathf.Max(0, Mathf.CeilToInt((at.y - reach - g.from.y) / g.cell)), z1 = Mathf.Min(g.deep - 1, Mathf.FloorToInt((at.y + reach - g.from.y) / g.cell));
        for (int z = z0; z <= z1; z++)
            for (int x = x0; x <= x1; x++)
                if ((At(g, x, z) - at).magnitude is var d && d <= reach) cell(z * g.wide + x, d);
    }
}
