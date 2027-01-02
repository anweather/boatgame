// An island's ground with its brooks in it (#1819, -gravel-streams): the ground it had with their notches cut (BrookLand), asked as every made ground is, drawn finer beside them (IWorkedLand), and where the island maker had painted its broad stream the turf that would grow there. What the ground before said of what water left is handed on as it was.
using System.Collections.Generic;
using UnityEngine;

public interface IDryGround
{
    MadeLook DryAt(Vector2 local);
}

public sealed class BrookGround : IMadeGround, IStoneWears, ILeftByWater, IWorkedLand, IDarkFromAfar, IBareRock, IStreamsSeen
{
    public StreamsFromAfar Streams => (before as IStreamsSeen)?.Streams;

    public const float FineEvery = 4f, FineBeyond = 2.2f, BareBeyond = 0f;
    static readonly IReadOnlyList<Vector3> None = new List<Vector3>();

    public readonly IMadeGround before;
    public readonly BrookLand land;
    readonly IDryGround dry;
    readonly ILeftByWater left;

    public BrookGround(IMadeGround before, BrookLand land, IDryGround dry)
    {
        (this.before, this.land, this.dry) = (before, land, dry);
        left = before is ILeftByWater { Left: true } said ? said : null;
    }

    public BrookGround With(BrookLand laid) => new(before, laid, dry);

    public bool StreetWithin(Vector2 local, float away) => before is IWorkedLand worked && worked.StreetWithin(local, away);

    public float Shape(Vector2 local, out float coral, out float rock, out float ashore)
    {
        float was = before.Shape(local, out coral, out rock, out ashore);
        if (!land.Beside(local, out var here)) return was;
        rock *= Mathf.Clamp01(here.beyond);
        return land.At(local).ground;
    }

    public static float Sandy(IMadeGround before, Vector2 local)
    {
        int sand = 0, all = 0;
        for (int k = 0; k < 16; k++)
        {
            float turn = k % 8 / 8f, far = k < 8 ? 4f : 7f;
            var look = before.UnderAt(local + new Vector2(RiverNoise.Wave(turn + 0.25f), RiverNoise.Wave(turn)) * far, out float over);
            if (look == MadeLook.River) continue;
            all++;
            if (over > 0f || look is MadeLook.Beach or MadeLook.Sea) sand++;
        }
        return all == 0 ? 0f : sand / (float)all;
    }

    bool Dries(Vector2 local) => left == null || before is RiverGround river && !river.Beside(local);

    MadeLook Dry(Vector2 local, out float sand)
    {
        float share = Sandy(before, local);
        sand = (share - 0.5f) * 2f * MadeLooks.SandHeld;
        return share > 0.5f ? MadeLook.Beach : dry.DryAt(local);
    }

    public MadeLook UnderAt(Vector2 local, out float sand)
    {
        var look = before.UnderAt(local, out sand);
        return look == MadeLook.River && Dries(local) ? Dry(local, out sand) : look;
    }

    public MadeLook GroundAt(Vector2 local) => before.GroundAt(local) is var look && look == MadeLook.River && Dries(local) ? Dry(local, out _) : look;

    public Vector3 WayAt(Vector2 local) => before.WayAt(local);

    public Color Look(MadeLook look) => before.Look(look);

    public Color Look(MadeLook look, Vector2 local) => before.Look(look, local);

    public Color LookAt(Vector2 local) => Look(GroundAt(local), local);

    public Color Stone(IslandRocks.Kind kind) => before.Stone(kind);

    public StoneWear Wears(IslandRocks.Kind kind) => RockForm.WearOf(before, kind);

    public float Peak => before.Peak;

    public IReadOnlyList<WornPath> WornPaths(int seed) => before.WornPaths(seed);

    public Color Darkened(Vector2 local, Color look) => before is IDarkFromAfar dark ? dark.Darkened(local, look) : look;

    public bool Bare(MadeLook look) => before is IBareRock rock && rock.Bare(look);

    public bool Left => left != null;

    public IReadOnlyList<Vector3> StonesLeft => left?.StonesLeft ?? None;

    public IReadOnlyList<Vector3> Channels => left?.Channels ?? None;

    public DirtAt Lies(Vector2 local) => left?.Lies(local) ?? default;

    public float OpenMud(Vector2 local) => left?.OpenMud(local) ?? 0f;

    public float KeptBare(Vector2 local) => left?.KeptBare(local) ?? 0f;

    public bool InWater(Vector2 local) => land.Grows(local, 0f) || left != null && left.InWater(local);

    public Vector2 Open(Vector2 local) => left?.Open(local) ?? Vector2.zero;

    public void OpenLooks(out Color gravel, out Color mud, out Color water)
    {
        if (left == null) gravel = mud = water = Color.black;
        else left.OpenLooks(out gravel, out mud, out water);
    }

    public Color LeftOver(Vector2 local, MadeLook look, Color drawn, ref float sand, out Vector2 lies)
    {
        lies = Vector2.zero;
        return left == null ? drawn : left.LeftOver(local, look, drawn, ref sand, out lies);
    }

    public List<FineArea> Fine(Vector2 centre)
    {
        var areas = before is IWorkedLand worked ? worked.Fine(centre) : new List<FineArea>();
        areas.AddRange(Beside(centre));
        return areas;
    }

    public List<FineArea> Beside(Vector2 centre)
    {
        var areas = new List<FineArea>();
        int every = Mathf.RoundToInt(FineEvery / Brook.Every);
        foreach (var brook in land.brooks)
            for (int from = 0; from < brook.steps.Length - 1; from += every)
            {
                int to = Mathf.Min(from + every, brook.steps.Length - 1);
                BrookStep a = brook.steps[from], b = brook.steps[to], middle = brook.steps[(from + to) / 2];
                var ahead = b.at - a.at;
                float turn = Mathf.Atan2(ahead.x, ahead.y) * Mathf.Rad2Deg, wide = 2f * (middle.half + BareBeyond);
                var at = centre + (a.at + b.at) * 0.5f;
                areas.Add(new FineArea(at, wide, ahead.magnitude + 0.2f, turn, false, 1, true));
                areas.Add(new FineArea(at, wide + 2f * FineBeyond, ahead.magnitude + 1f, turn, true));
            }
        return areas;
    }
}
