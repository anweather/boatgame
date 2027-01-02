// An island's ground with its river in it (#1756): the ground it had with the river's land laid over it (RiverLand), asked as every made ground is; its bed, bars and mud painted as what the water left (ILeftByWater), and its banks cut finer than the island's grid (IWorkedLand's fine areas along it). From afar the water is the river's colour; near by its bed is stones and the water is a sheet of its own (RiverWater).
using System.Collections.Generic;
using UnityEngine;

public sealed class RiverGround : IMadeGround, IStoneWears, ILeftByWater, IWorkedLand, IDarkFromAfar, IBareRock, IStreamsSeen
{
    public static RiverGround In(IMadeGround made) => made is BrookGround brook ? In(brook.before) : made as RiverGround;

    public static bool WetsDaily(IMadeGround made, Vector2 local) => In(made) is { } river && river.land.WaterNear(local, SandBeyond, 0.5f) || made is BrookGround brook && brook.InWater(local);

    public StreamsFromAfar Streams => (before as IStreamsSeen)?.Streams;

    public const float FineEvery = 9f, FineBeyond = 5.5f, SandBeyond = 4f, Off = 60f, WallBeside = 4.5f;
    const int WallPart = 5;
    static readonly IReadOnlyList<Vector3> None = new List<Vector3>();
    public static readonly Color Shingle = new(0.60f, 0.56f, 0.49f);
    static readonly Color Silt = new(0.36f, 0.32f, 0.25f), Loam = new(0.40f, 0.33f, 0.25f);

    public readonly IMadeGround before;
    public readonly RiverLand land;
    public readonly bool amongOthers;
    readonly Vector2 low, high;

    public RiverGround(IMadeGround before, RiverLand land, bool amongOthers = false)
    {
        this.amongOthers = amongOthers;
        this.before = before;
        this.land = land;
        (low, high) = (land.low - Vector2.one * 300f, land.high + Vector2.one * 300f);
    }

    sealed class Asked
    {
        public Vector2 at;
        public RiverHere here;
    }

    const int Lately = 256;
    readonly Asked[] lately = new Asked[Lately];

    RiverHere Here(Vector2 local)
    {
        int slot = (int)(local.x * 7f) * 31 + (int)(local.y * 7f) & Lately - 1;
        var known = lately[slot];
        if (known == null || known.at.x != local.x || known.at.y != local.y) lately[slot] = known = new Asked { at = local, here = UnderAll(local) };
        return known.here;
    }

    RiverHere UnderAll(Vector2 local)
    {
        var here = land.At(local);
        if (land.great == null) return here;
        float cut = land.great.Cut(local, here.ground);
        if (cut >= here.ground) return here;
        (here.ground, here.near, here.bare, here.face, here.gravel, here.mud) = (cut, true, 1f, 1f, 0f, 0f);
        return here;
    }

    public bool Beside(Vector2 local) => !Away(local) && !Dry(local) && Here(local).near;

    bool Dry(Vector2 p) => !land.Reached(p);

    bool Away(Vector2 p) => p.x < low.x || p.y < low.y || p.x > high.x || p.y > high.y;

    public float HeightAt(Vector2 local) => Away(local) ? before.Shape(local, out _, out _, out _) : Here(local).ground;

    public float Shape(Vector2 local, out float coral, out float rock, out float ashore)
    {
        float was = before.Shape(local, out coral, out rock, out ashore);
        if (Away(local)) return was;
        var here = Here(local);
        if (here.near) rock *= 1f - here.bare;
        if (here.ground - was > 1f) rock *= 0.2f;
        rock = Mathf.Max(rock, land.Rocky(local, here));
        return here.ground;
    }

    MadeLook Dry(MadeLook look, in RiverHere here) => amongOthers && !here.near ? look : look is MadeLook.River or MadeLook.Lake ? MadeLook.Low : look;

    public MadeLook UnderAt(Vector2 local, out float sand)
    {
        var look = before.UnderAt(local, out sand);
        if (Away(local)) return look;
        if (Dry(local)) return Dry(look, default);
        var here = Here(local);
        look = Dry(look, here);
        if (!here.near) return look;
        sand = Mathf.Max(sand, (here.sand - 0.5f) * 2f * MadeLooks.SandHeld);
        if (look == MadeLook.Sea && here.ground > -0.6f) sand = MadeLooks.SandHeld;
        if (here.sand > 0.5f) return MadeLook.Beach;
        if (land.Rocky(local, here) > 0.5f) return MadeLook.Cliff;
        return look == MadeLook.Road && !amongOthers ? MadeLook.Low : look == MadeLook.Sea && here.ground > -0.6f ? MadeLook.Beach : look;
    }

    public MadeLook GroundAt(Vector2 local)
    {
        var look = before.GroundAt(local);
        if (Away(local)) return look;
        if (Dry(local)) return Dry(look, default);
        var here = Here(local);
        look = Dry(look, here);
        if (!here.near || look == MadeLook.Sea && here.ground < 0.05f) return look;
        if (here.Deep > 0.1f) return here.still > 0.5f && here.quick < 0.05f ? MadeLook.Lake : MadeLook.River;
        return here.sand > 0.5f ? MadeLook.Beach : look == MadeLook.Sea || look == MadeLook.Road && !amongOthers ? MadeLook.Low : look;
    }

    public Vector3 WayAt(Vector2 local) => before.WayAt(local);

    public Color Look(MadeLook look) => look == MadeLook.Road && !amongOthers ? Loam : before.Look(look);

    public Color Look(MadeLook look, Vector2 local) => before.Look(look, local);

    public Color LookAt(Vector2 local) => Look(GroundAt(local), local);

    public Color Stone(IslandRocks.Kind kind) => before.Stone(kind);

    public StoneWear Wears(IslandRocks.Kind kind) => RockForm.WearOf(before, kind);

    public float Peak => before.Peak;

    public IReadOnlyList<WornPath> WornPaths(int seed) => before.WornPaths(seed);

    public Color Darkened(Vector2 local, Color look) => before is IDarkFromAfar dark ? dark.Darkened(local, look) : look;

    public bool Bare(MadeLook look) => before is IBareRock rock && rock.Bare(look);

    public bool Left => true;

    public IReadOnlyList<Vector3> StonesLeft => None;

    public IReadOnlyList<Vector3> Channels => None;

    public DirtAt Lies(Vector2 local)
    {
        if (Dry(local)) return default;
        var here = Here(local);
        return new DirtAt(here.coarse * here.gravel * 0.4f, here.gravel * 0.5f, here.mud * 0.8f);
    }

    public float OpenMud(Vector2 local) => Dry(local) ? 0f : Here(local) is { near: true } here && here.Deep < 0.3f ? here.mud : 0f;

    public float KeptBare(Vector2 local) => Dry(local) ? 0f : Here(local).bare;

    public bool InWater(Vector2 local) => !Dry(local) && Here(local).Deep > 0.02f;

    public Vector2 Open(Vector2 local) => Dry(local) ? Vector2.zero : Opened(Here(local));

    static Vector2 Opened(in RiverHere here)
    {
        float gravel = here.gravel * (1f - 0.8f * here.mud) * (1f - here.sand);
        return new Vector2(gravel * (1f + here.coarse), here.mud * (1f - here.sand));
    }

    public void OpenLooks(out Color gravel, out Color mud, out Color water) => (gravel, mud, water) = (Shingle.linear, Silt.linear, Look(MadeLook.River).linear);

    public Color LeftOver(Vector2 local, MadeLook look, Color drawn, ref float sand, out Vector2 lies)
    {
        lies = Vector2.zero;
        if (Dry(local)) return drawn;
        var here = Here(local);
        if (!here.near) return drawn;
        lies = Opened(here);
        float cover = Mathf.Clamp01(Mathf.Min(lies.x, 1f) + lies.y), muddy = lies.y / Mathf.Max(Mathf.Min(lies.x, 1f) + lies.y, 1e-3f);
        if (cover <= 0f) return drawn;
        var c = Color.Lerp(drawn, Color.Lerp(Shingle.linear, Silt.linear, muddy), cover);
        c.a = Mathf.Lerp(drawn.a, 1f, cover);
        sand = Mathf.Lerp(sand, -2f, cover);
        return c;
    }

    const float KeptBeside = 6f;

    public bool StreetWithin(Vector2 local, float away) => land.Grows(local, KeptBeside + away) || before is IWorkedLand worked && worked.StreetWithin(local, away);

    public List<FineArea> Fine(Vector2 centre)
    {
        var areas = before is IWorkedLand worked ? worked.Fine(centre) : new List<FineArea>();
        foreach (var course in land.courses)
        {
            int every = course.plain && !course.finely ? 2 : 1;
            for (float s = 0f; s < course.Length; s += FineEvery)
            {
                RiverStep from = course.At(s), to = course.At(Mathf.Min(s + FineEvery, course.Length)), middle = course.At(Mathf.Min(s + FineEvery * 0.5f, course.Length));
                var ahead = to.at - from.at;
                float turn = Turn(ahead), wide = 2f * middle.half;
                var at = centre + (from.at + to.at) * 0.5f;
                areas.Add(new FineArea(at, wide * 0.8f, ahead.magnitude, turn, false, every, true));
                areas.Add(new FineArea(at, wide + 2f * (FineBeyond + 2.5f * Mathf.Abs(middle.bend) + SandBeyond * middle.sand), ahead.magnitude + 5f, turn, true, every));
            }
        }
        if (land.great is { } great)
            foreach (var (at, wide, along, way) in great.Fine()) areas.Add(new FineArea(centre + at, wide, along, Turn(way), true));
        if (amongOthers) UnderTheWalls(centre, areas);
        foreach (var still in land.stills)
        {
            if (still.kind == RiverStill.Kind.Lake)
            {
                for (int k = 0; k < 36; k++)
                {
                    var way = new Vector2(RiverNoise.Wave(k / 36f + 0.25f), RiverNoise.Wave(k / 36f));
                    areas.Add(new FineArea(centre + still.at + new Vector2(way.x * still.half.x, way.y * still.half.y), 13f, 17f, Turn(new Vector2(-way.y * still.half.x, way.x * still.half.y)), true, 2));
                }
                continue;
            }
            areas.Add(new FineArea(centre + still.at, still.half.x * 1.2f, still.half.y * 1.2f, 0f));
            areas.Add(new FineArea(centre + still.at, still.half.x * 2f + 9f, still.half.y * 2f + 9f, 0f, true));
        }
        return areas;
    }

    void UnderTheWalls(Vector2 centre, List<FineArea> areas)
    {
        foreach (var wall in land.walls)
            for (int k = 0; wall.great == null && k + 1 < wall.line.Count; k += WallPart)
            {
                Vector2 from = wall.line[k], to = wall.line[Mathf.Min(k + WallPart, wall.line.Count - 1)];
                areas.Add(new FineArea(centre + (from + to) * 0.5f, 2f * WallBeside, (to - from).magnitude + 2f, Turn(to - from), true, 2));
            }
    }

    static float Turn(Vector2 ahead) => Mathf.Atan2(ahead.x, ahead.y) * Mathf.Rad2Deg;
}
