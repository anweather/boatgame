using System.Collections.Generic;
using UnityEngine;

// The valley isle's five places laid on its own ground (#1557, D28): each of ValleyIsleDress.places made by the island maker (SitePlaces) at its spot, turned (the mill, the keep and the stargazer's tower by Fronts, the tower south so its sighting stone looks at the pole; the temple's ruins down their slope; the mine into its slope, squared to the drawn ground's grid and set to the middle of one of its cells) and set at a level; the ground under them made ready (Ground, the isle's own ground with each place's pad in it, to be handed in as IslandWorld.ValleyGround in the dress's stead, the valley's square untouched); and where grass, plants, trees and rocks keep off (KeepsOff). Local is the isle's: metres east and north of its middle.
public sealed class PlacedSite
{
    public readonly ValleyPlace of;
    public readonly SitePlace place;
    public readonly Vector2 at;
    public readonly float yaw, level;
    readonly float sin, cos;

    public PlacedSite(ValleyPlace of, SitePlace place, Vector2 at, float yaw, float level)
    {
        this.of = of;
        this.place = place;
        this.at = at;
        this.yaw = yaw;
        this.level = level;
        sin = Mathf.Sin(yaw * Mathf.Deg2Rad);
        cos = Mathf.Cos(yaw * Mathf.Deg2Rad);
    }

    public Vector2 FromMiddle(Vector2 local) => Into(local - at, sin, cos);

    public Vector2 Local(Vector2 fromMiddle) => at + OutOf(fromMiddle, sin, cos);

    public Vector3 Corner
    {
        get
        {
            var c = Local(new Vector2(-place.side * 0.5f, -place.side * 0.5f));
            return new Vector3(c.x, level, c.y);
        }
    }

    public Quaternion Turn => Quaternion.Euler(0f, yaw, 0f);

    public Vector3 Stands(Vector3 inPlace) => Corner + Turn * inPlace;

    public static Vector2 Into(Vector2 d, float sin, float cos) => new Vector2(d.x * cos - d.y * sin, d.x * sin + d.y * cos);

    public static Vector2 OutOf(Vector2 p, float sin, float cos) => new Vector2(p.x * cos + p.y * sin, p.y * cos - p.x * sin);
}

public sealed class ValleyIslePlaces
{
    public const float GridStep = 4f, KeepOffPast = 1.5f, MineUnder = 2.7f, RuinsUnder = 0.3f, SlopeOver = 12f;

    static readonly Dictionary<string, float> Fronts = new() { { "windmill", 90f }, { "observatory", 180f }, { "keep", 0f } };

    public readonly ValleyIsleDress dress;
    public readonly List<PlacedSite> all = new();
    public readonly PlacedGround ground;

    public IMadeGround Ground => ground;

    public ValleyIslePlaces(ValleyIsleDress dress)
    {
        this.dress = dress;
        var natural = dress.Ground;
        foreach (var p in dress.places)
            if (p.site != null && SitePlaces.Has(p.site.id)) all.Add(Laid(p, natural));
        ground = new PlacedGround(natural, all);
    }

    public static ValleyIslePlaces Of(ValleyIsleDress dress) => new ValleyIslePlaces(dress);

    static PlacedSite Laid(ValleyPlace p, IsleFileGround natural)
    {
        var at = p.at;
        float yaw, level = natural.HeightAt(at);
        if (Fronts.TryGetValue(p.site.id, out float front)) yaw = front + 180f;
        else
        {
            var up = Uphill(natural, at);
            yaw = Mathf.Atan2(up.x, up.y) * Mathf.Rad2Deg;
        }
        if (p.site.id == "mine")
        {
            yaw = Mathf.Round(yaw / 90f) * 90f;
            float cell = GridStep, half = natural.w * natural.cell * 0.5f;
            float Middled(float v) => (Mathf.Floor((v + half) / cell) + 0.5f) * cell - half;
            at = Mathf.Abs(Mathf.Sin(yaw * Mathf.Deg2Rad)) < 0.5f ? new Vector2(Middled(at.x), at.y) : new Vector2(at.x, Middled(at.y));
            level = natural.HeightAt(at) - MineUnder;
        }
        if (p.site.id == "ruins") level -= RuinsUnder;
        yaw = Mathf.Repeat(yaw, 360f);
        float sin = Mathf.Sin(yaw * Mathf.Deg2Rad), cos = Mathf.Cos(yaw * Mathf.Deg2Rad);
        var place = SitePlaces.Make(p.site.id, q => natural.HeightAt(at + PlacedSite.OutOf(q, sin, cos)) - level, Warmth.Latitude(IslandPlan.ValleyCentre.y + at.y));
        return new PlacedSite(p, place, at, yaw, level);
    }

    static Vector2 Uphill(IsleFileGround natural, Vector2 at)
    {
        float dx = natural.HeightAt(at + new Vector2(SlopeOver, 0f)) - natural.HeightAt(at - new Vector2(SlopeOver, 0f));
        float dy = natural.HeightAt(at + new Vector2(0f, SlopeOver)) - natural.HeightAt(at - new Vector2(0f, SlopeOver));
        return new Vector2(dx, dy).normalized;
    }

    public bool KeepsOff(Vector2 local)
    {
        foreach (var p in all)
            if ((local - p.at).magnitude <= p.place.type.radius + KeepOffPast) return true;
        return false;
    }
}

public sealed class PlacedGround : IMadeGround, IStoneWears
{
    readonly IsleFileGround natural;
    readonly List<PlacedSite> sites;

    public PlacedGround(IsleFileGround natural, List<PlacedSite> sites)
    {
        this.natural = natural;
        this.sites = sites;
    }

    float Worked(Vector2 local, float height)
    {
        if (ValleyIsleDress.InTheValley(local)) return height;
        foreach (var s in sites)
            if ((local - s.at).sqrMagnitude < 60f * 60f) height = s.level + s.place.Ground(s.FromMiddle(local), height - s.level);
        return height;
    }

    public float HeightAt(Vector2 local) => Worked(local, natural.HeightAt(local));

    public float Shape(Vector2 local, out float coral, out float rock, out float ashore) => Worked(local, natural.Shape(local, out coral, out rock, out ashore));

    public MadeLook UnderAt(Vector2 local, out float sand) => natural.UnderAt(local, out sand);

    public Vector3 WayAt(Vector2 local) => natural.WayAt(local);

    public Color Look(MadeLook look) => natural.Look(look);

    public Color Look(MadeLook look, Vector2 local) => natural.Look(look, local);

    public Color LookAt(Vector2 local) => natural.LookAt(local);

    public MadeLook GroundAt(Vector2 local) => natural.GroundAt(local);

    public Color Stone(IslandRocks.Kind kind) => natural.Stone(kind);

    public StoneWear Wears(IslandRocks.Kind kind) => RockForm.WearOf(natural, kind);

    public float Peak => natural.Peak;

    public IReadOnlyList<WornPath> WornPaths(int seed) => natural.WornPaths(seed);
}
