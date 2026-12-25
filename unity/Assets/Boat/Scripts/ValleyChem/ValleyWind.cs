using System;
using System.Collections.Generic;
using Chem;
using UnityEngine;
using CellWorld = Chem.World;

// The wind over the valley isle's chemistry (I26a), as the rules can take it: on so many ticks in a thousand the world's wind is set along one of its four ways for a tick (Blow: shared between across and along as the true wind lies, half the ticks at HalfWind, never more than MostShare); and above EmberWind a fire's head throws embers ahead of itself (Throw), more often and further the harder it blows, each from one place of the front to a cell downwind that lights if it burns.
public sealed class ValleyWind
{
    readonly CellWorld world;
    readonly Action<int, int> lit;

    public ValleyWind(CellWorld world, Action<int, int> lit) => (this.world, this.lit) = (world, lit);

    public const float HalfWind = 4f;
    public const int Thousand = 1000, HalfShare = Thousand / 2, MostShare = 700;

    public Vector2 Toward { get; set; }

    int owedAcross, owedAlong;

    public static (int across, int along, int acrossDir, int alongDir) WindShares(Vector2 toward)
    {
        float speed = toward.magnitude;
        if (speed < 1e-3f) return (0, 0, -1, -1);
        int windy = WindyShare(speed);
        float east = Mathf.Abs(toward.x), north = Mathf.Abs(toward.y);
        int across = Mathf.RoundToInt(windy * east / (east + north));
        return (across, windy - across, toward.x >= 0 ? East : West, toward.y >= 0 ? North : South);
    }

    public static int WindyShare(float speed)
    {
        if (speed <= HalfWind) return Mathf.RoundToInt(HalfShare * speed / HalfWind);
        return Mathf.RoundToInt(MostShare - (MostShare - HalfShare) * HalfWind / speed);
    }

    public const int North = 0, East = 1, South = 2, West = 3;

    public void Blow()
    {
        if (world.Wind is { ticks: > 1 }) return;
        var (across, along, acrossDir, alongDir) = WindShares(Toward);
        owedAcross += across;
        owedAlong += along;
        if (owedAcross >= owedAlong && owedAcross >= Thousand)
        {
            owedAcross -= Thousand;
            world.Wind = (acrossDir, 1);
        }
        else if (owedAlong >= Thousand)
        {
            owedAlong -= Thousand;
            world.Wind = (alongDir, 1);
        }
        else world.Wind = null;
    }

    public const float EmberWind = HalfWind, EmberWindSpan = 72f;
    public const int EmberCellsPerMetre = 2;

    int owedEmbers;
    readonly Dictionary<int, (int ahead, int x, int y)> front = new Dictionary<int, (int ahead, int x, int y)>();
    readonly List<int> frontLines = new List<int>();

    public int EmbersThrown { get; private set; }
    public int EmbersLit { get; private set; }
    public int EmbersPastTheHead { get; private set; }
    public long EmbersAheadSum { get; private set; }

    public static int EmberShare(float speed) =>
        speed <= EmberWind ? 0 : Mathf.Min(Thousand - 1, Mathf.RoundToInt(Thousand * (speed - EmberWind) / EmberWindSpan));

    public static int EmberCells(float speed) => Mathf.RoundToInt(speed / EmberCellsPerMetre);

    public static (int east, int south) Downwind(Vector2 toward)
    {
        float speed = toward.magnitude;
        if (speed < 1e-3f) return (0, 0);
        return (Mathf.RoundToInt(Thousand * toward.x / speed), Mathf.RoundToInt(-Thousand * toward.y / speed));
    }

    static int Thousandths(long v) => (int)Math.Floor((v + HalfShare) / (double)Thousand);

    public void Throw()
    {
        if (world.Wind is { ticks: > 1 }) return;
        float speed = Toward.magnitude;
        owedEmbers += EmberShare(speed);
        if (owedEmbers < Thousand) return;
        owedEmbers -= Thousand;
        var (ux, uy) = Downwind(Toward);
        int most = Head(ux, uy);
        if (frontLines.Count == 0) return;
        frontLines.Sort();
        var from = front[frontLines[world.Chance.Below(ChanceSite.FireSpread, 0, 0, frontLines.Count)]];
        int near = EmberCells(speed);
        int along = near + world.Chance.Below(ChanceSite.FireSpread, 0, 0, near + 1);
        int across = world.Chance.Below(ChanceSite.FireSpread, 0, 0, near + 1) - near / 2;
        int lx = from.x + Thousandths((long)ux * along - (long)uy * across), ly = from.y + Thousandths((long)uy * along + (long)ux * across);
        EmbersThrown++;
        if (!world.IsActiveAt(lx, ly)) return;
        var lands = world.At(lx, ly);
        if (lands.Fire > 0 || !ValleyCells.Burns(lands.T)) return;
        world.Apply(lx, ly, ValleyChemistry.Fire, 1, -1, false);
        if (world.At(lx, ly).Fire <= 0) return;
        lit(lx, ly);
        EmbersLit++;
        EmbersAheadSum += along;
        if ((long)lx * ux + (long)ly * uy > most) EmbersPastTheHead++;
    }

    int Head(int ux, int uy)
    {
        int most = int.MinValue;
        front.Clear();
        frontLines.Clear();
        foreach (var (cx, cy) in world.ActiveChunks)
        {
            if (world.IsSettled(cx, cy)) continue;
            var all = world.ChunkCells(cx, cy);
            for (int i = 0; i < all.Length; i++)
            {
                if (all[i].Fire <= 0) continue;
                int x = (cx << Chunks.Shift) + (i & Chunks.Mask), y = (cy << Chunks.Shift) + (i >> Chunks.Shift);
                int ahead = x * ux + y * uy, line = (int)Math.Floor((y * ux - x * uy) / (double)Thousand);
                most = Math.Max(most, ahead);
                if (front.TryGetValue(line, out var held) && held.ahead >= ahead) continue;
                if (!front.ContainsKey(line)) frontLines.Add(line);
                front[line] = (ahead, x, y);
            }
        }
        return most;
    }
}
