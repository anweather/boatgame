using System.Collections.Generic;
using UnityEngine;

// An island's ground with the pass through broken ledges in it (704): the ground it had, led into the pass's own between Within and Beyond of its way (LedgesSpot), cut fine where the rock stands and finest along the way, bare of sand; everything else is answered by the ground it had. The way is one of the island's worn paths.
public sealed class LedgesGround : IMadeGround, IStoneWears, IWorkedLand, IDarkFromAfar, IBareRock, IStreamsSeen
{
    public const int Maker = -69904;
    public const float WayFine = 9f, WayFineEvery = 7f, FloorWear = 1f, FloorFrom = 2f, FloorTo = 40f;

    public readonly IMadeGround before;
    public readonly LedgesPass pass;
    public readonly LedgesSpot spot;
    public readonly LedgesKept kept;
    readonly ILaidLand laid;

    public LedgesGround(IMadeGround before, LedgesKept kept, LedgesPass pass, LedgesSpot spot, ILaidLand laid)
    {
        (this.before, this.kept, this.pass, this.spot, this.laid) = (before, kept, pass, spot, laid);
    }

    public static LedgesGround In(IMadeGround made) => made switch { BrookGround brook => In(brook.before), RiverGround river => In(river.before), _ => made as LedgesGround };

    public StreamsFromAfar Streams => (before as IStreamsSeen)?.Streams;

    public float Share(Vector2 local) => spot.Share(pass, local);

    public float Stands(Vector2 local) => spot.level + pass.Bare(spot.Local(local));

    public Vector3 Placed(Vector3 own)
    {
        var at = spot.World(new Vector2(own.x, own.z));
        return new Vector3(at.x, own.y + spot.level, at.y);
    }

    public Vector3 Turned(Vector3 way)
    {
        float c = Mathf.Cos(spot.turn), s = Mathf.Sin(spot.turn);
        return new Vector3(way.x * c + way.z * s, way.y, way.z * c - way.x * s);
    }

    public float Shape(Vector2 local, out float coral, out float rock, out float ashore)
    {
        float was = before.Shape(local, out coral, out rock, out ashore), share = Share(local);
        if (share <= 0f) return was;
        coral *= 1f - share;
        rock *= 1f - share;
        return Mathf.Lerp(was, Stands(local), share);
    }

    static MadeLook Soil(MadeLook look) => look is MadeLook.Cliff or MadeLook.High or MadeLook.Beach ? MadeLook.Mid : look;

    public MadeLook UnderAt(Vector2 local, out float sand)
    {
        var look = before.UnderAt(local, out sand);
        if (Share(local) < 0.5f) return look;
        sand = Mathf.Min(sand, 0f);
        return Soil(look);
    }

    public MadeLook GroundAt(Vector2 local) => Share(local) < 0.5f ? before.GroundAt(local) : Soil(before.GroundAt(local));

    public Vector3 WayAt(Vector2 local) => before.WayAt(local);

    public Color Look(MadeLook look) => before.Look(look);

    public Color Look(MadeLook look, Vector2 local) => before.Look(look, local);

    public Color LookAt(Vector2 local) => Share(local) < 0.5f ? before.LookAt(local) : before.Look(GroundAt(local), local);

    public Color Stone(IslandRocks.Kind kind) => before.Stone(kind);

    public StoneWear Wears(IslandRocks.Kind kind) => RockForm.WearOf(before, kind);

    public Color Darkened(Vector2 local, Color look) => before is IDarkFromAfar dark ? dark.Darkened(local, look) : look;

    public bool Bare(MadeLook look) => before is IBareRock rock && rock.Bare(look);

    public float Peak => before.Peak;

    public WornPath Way(int seed)
    {
        var way = new WornPath { wear = 1f, ground = PathGround.Mould, seed = seed + 704, maker = Maker };
        for (int k = 0; k < pass.path.line.Count; k++)
        {
            way.line.Add(spot.World(pass.path.line[k]));
            way.halfWide.Add(pass.path.halfWide[k]);
        }
        return way;
    }

    public IReadOnlyList<WornPath> WornPaths(int seed) => new List<WornPath>(before.WornPaths(seed)) { Floor(seed), Way(seed) };

    WornPath Floor(int seed)
    {
        var floor = new WornPath { wear = FloorWear, ground = PathGround.Mould, seed = seed + 705, maker = Maker };
        foreach (var at in pass.path.line)
        {
            float along = pass.AlongAt(at);
            if (along < FloorFrom || along > FloorTo) continue;
            floor.line.Add(spot.World(at));
            floor.halfWide.Add(PathNear.MostHalfWide);
        }
        return floor;
    }

    public List<FineArea> Fine(Vector2 centre)
    {
        var areas = (laid as IWorkedLand ?? before as IWorkedLand)?.Fine(centre) ?? new List<FineArea>();
        float turn = spot.turn * Mathf.Rad2Deg;
        areas.Add(new FineArea(centre + spot.World(new Vector2(3.5f, 18f)), 68f, 62f, turn, true, 2));
        float next = 0f, gone = 0f;
        var line = pass.path.line;
        for (int k = 1; k < line.Count; k++)
        {
            gone += (line[k] - line[k - 1]).magnitude;
            if (gone < next) continue;
            next = gone + WayFineEvery * 0.5f;
            areas.Add(new FineArea(centre + spot.World(line[k]), WayFine, WayFine, turn, true));
        }
        return areas;
    }

    public IEnumerable<Vector2> Within(float every, float off)
    {
        for (float z = -14f; z < 48f; z += every)
            for (float x = -30f; x < 38f; x += every)
                if (pass.Off(new Vector2(x, z)) < off) yield return spot.World(new Vector2(x, z));
    }
}
