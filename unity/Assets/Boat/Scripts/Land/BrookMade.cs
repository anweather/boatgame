// All that an island's brooks are drawn and stood on by (#1819), made from their land alone on a worker: the water, the bed, the stones and planks near by and the greater ones farther off, in stretches along each brook, and what grows at them.
using System.Collections.Generic;
using UnityEngine;

public sealed class BrookMade
{
    public const float NearTo = 38f, FarTo = 260f;
    public const float FarLeast = 0.34f;

    public sealed class Stretch
    {
        public Vector3 middle;
        public readonly RiverPieces.Piece near = new(), far = new();
    }

    public readonly BrookLand land;
    public readonly List<RiverWater.Piece> water;
    public readonly BrookThings things;
    public readonly List<Stretch> stretches = new();
    public readonly List<PlantedPiece> grown;

    public BrookMade(BrookLand land, Color rock, Color turf, RiverClad clad)
    {
        this.land = land;
        things = new BrookThings(land);
        var pouring = LowWork.Run(() => BrookWater.Of(land));
        var growing = LowWork.Run(() => BrookGrowth.Grow(land, things, clad));
        var where = new List<(Brook brook, int from, int to)>();
        foreach (var brook in land.brooks)
            for (int from = 0; from < brook.steps.Length - 1; from += BrookWater.PieceSteps)
            {
                int to = Mathf.Min(from + BrookWater.PieceSteps, brook.steps.Length - 1);
                var s = brook.steps[(from + to) / 2];
                where.Add((brook, from, to));
                stretches.Add(new Stretch { middle = new Vector3(s.at.x, s.level, s.at.y) });
            }
        LowWork.For(0, where.Count, k =>
        {
            BrookBed.Into(stretches[k].near, land, where[k].brook, where[k].from, where[k].to, 1, turf);
            BrookBed.Into(stretches[k].far, land, where[k].brook, where[k].from, where[k].to, 3, turf);
        });
        foreach (var stone in things.stones)
        {
            var into = Nearest(stone.at);
            float wide = Mathf.Max(stone.size.x, stone.size.z);
            Stone(into.near, stone, wide > 0.5f ? 2 : wide > 0.16f ? 1 : 0, rock);
            if (wide > FarLeast) Stone(into.far, stone, 0, rock);
        }
        foreach (var plank in things.planks)
        {
            BrookBed.Into(Nearest(plank.at).near, plank);
            BrookBed.Into(Nearest(plank.at).far, plank);
        }
        (grown, water) = (growing.Result, pouring.Result);
    }

    static void Stone(RiverPieces.Piece piece, in RiverLies stone, int cut, Color rock)
    {
        const float Mossed = 0.42f, Dark = 0.55f;
        int from = piece.at.Count;
        RiverStoneShape.Into(piece, stone, cut, rock);
        for (int k = from; k < piece.at.Count; k++)
        {
            Vector4 c = piece.tint[k], m = piece.more[k];
            piece.tint[k] = new Vector4(c.x * Dark, c.y * Dark, c.z * Dark, c.w);
            piece.more[k] = new Vector4(m.x, m.y, stone.stepping ? m.z : m.z + Mossed, m.w);
        }
    }

    Stretch Nearest(Vector3 at)
    {
        Stretch best = null;
        float least = float.MaxValue;
        foreach (var s in stretches)
        {
            float far = (s.middle - at).sqrMagnitude;
            if (far < least) (least, best) = (far, s);
        }
        return best;
    }

    public static int LevelAt(Vector3 middle, Vector3 eye)
    {
        const float Round = BrookWater.PieceSteps * Brook.Every * 0.5f;
        float away = (eye - middle).magnitude - Round;
        return away < NearTo ? 0 : away < FarTo ? 1 : -1;
    }
}
