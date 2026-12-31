using System.Collections.Generic;
using UnityEngine;

// The island with a dam and the lake behind it (701), whole: its ground, what is built, what is drowned, what grows, what is firm, how much water the lake holds at each level, and the stream below. Made from numbers in about a second; no Unity component is in it.
public sealed class DamIsle
{
    public readonly DamLand land = new();
    public readonly DamWall wall;
    public readonly DamGatehouse gate = new();
    public readonly DamDrowned drowned;
    public readonly DamWoods woods;
    public readonly DamCrags crags;
    public readonly DamCover cover;
    public readonly DamLeft left;
    public readonly CastleShape overflow, boat = DamBoats.Small(), barge = DamBoats.Barge();
    public readonly float[] stored;
    public const float BargeLies = 34f;

    public DamIsle()
    {
        wall = new DamWall(land);
        overflow = new DamOverflow(land).shape;
        drowned = new DamDrowned(land);
        crags = new DamCrags(land);
        cover = new DamCover(land);
        left = new DamLeft(land);
        woods = new DamWoods(land, wall);
        stored = Store();
    }

    public IEnumerable<(string name, CastleShape shape)> Built()
    {
        yield return ("face", wall.face);
        yield return ("lakeside", wall.lakeside);
        yield return ("crest", wall.crest);
        yield return ("stair", wall.stair);
        yield return ("overflow", overflow);
        yield return ("gatehouse", gate.house);
        yield return ("horn", gate.horn);
        yield return ("houses", drowned.houses);
        yield return ("trees", drowned.trees);
        yield return ("left behind", left.things);
        yield return ("fallen timber", left.timber);
        yield return ("crags", crags.shape);
    }

    public List<(string name, CastleShape shape)> InGame()
    {
        var all = new List<(string, CastleShape)>(Built());
        all.RemoveAll(b => b.Item1 == "crags");
        return all;
    }

    public List<CastleSolid> FirmInGame()
    {
        var all = new List<CastleSolid>();
        foreach (var (_, shape) in InGame()) all.AddRange(shape.solids);
        return all;
    }

    public List<CastleSolid> Solids()
    {
        var all = new List<CastleSolid>();
        foreach (var (_, shape) in Built()) all.AddRange(shape.solids);
        return all;
    }

    public float[] SolidNumbers()
    {
        var all = new List<float>();
        foreach (var s in Solids()) all.AddRange(new[] { s.x, s.z, s.halfX, s.halfZ, s.cos, s.sin, s.low, s.high, s.rise });
        return all.ToArray();
    }

    public float[] StreamNumbers()
    {
        var all = new List<float>();
        foreach (var p in land.stream.at) all.AddRange(new[] { p.x, p.y, p.z, land.stream.half });
        return all.ToArray();
    }

    float[] Store()
    {
        const int Many = 84;
        var area = new float[Many];
        for (int j = -126 + DamLand.Half; j < 130 + DamLand.Half; j++)
            for (int i = -110 + DamLand.Half; i < 110 + DamLand.Half; i++)
            {
                if (!DamBody.InLake(i - DamLand.Half, j - DamLand.Half)) continue;
                float h = land.high[j * DamLand.Wide + i];
                for (int k = 0; k < Many; k++) area[k] += Mathf.Clamp01((DamWater.Lowest + (k + 0.5f) * DamWater.Each - h) / 0.5f + 0.5f);
            }
        var sum = new float[Many + 1];
        for (int k = 0; k < Many; k++) sum[k + 1] = sum[k] + Mathf.Max(1f, area[k]) * DamWater.Each;
        return sum;
    }
}
