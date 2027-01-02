using System;
using System.Collections.Generic;
using UnityEngine;

// A made ground that is made when somebody first stands near enough to ask for it (brief 407): until then an island of its kind costs its place and its outline alone.
public sealed class GroundWhenAsked : IMadeGround, IStoneWears, IDarkFromAfar, IBareRock, ICutGround
{
    readonly Lazy<IMadeGround> ground;
    readonly Func<IReadOnlyList<GroundOpening>> openings;

    public GroundWhenAsked(Lazy<IMadeGround> ground, Func<IReadOnlyList<GroundOpening>> openings) => (this.ground, this.openings) = (ground, openings);

    public IMadeGround Ground => ground.Value;

    public bool AlreadyMade => ground.IsValueCreated;

    public float Shape(Vector2 local, out float coral, out float rock, out float ashore) => Ground.Shape(local, out coral, out rock, out ashore);

    public MadeLook UnderAt(Vector2 local, out float sand) => Ground.UnderAt(local, out sand);

    public Vector3 WayAt(Vector2 local) => Ground.WayAt(local);

    public Color Look(MadeLook look) => Ground.Look(look);

    public Color Look(MadeLook look, Vector2 local) => Ground.Look(look, local);

    public Color LookAt(Vector2 local) => Ground.LookAt(local);

    public MadeLook GroundAt(Vector2 local) => Ground.GroundAt(local);

    public Color Stone(IslandRocks.Kind kind) => Ground.Stone(kind);

    public StoneWear Wears(IslandRocks.Kind kind) => RockForm.WearOf(Ground, kind);

    public float Peak => Ground.Peak;

    public IReadOnlyList<WornPath> WornPaths(int seed) => Ground.WornPaths(seed);

    public Color Darkened(Vector2 local, Color look) => Ground is IDarkFromAfar dark ? dark.Darkened(local, look) : look;

    public bool Bare(MadeLook look) => Ground is IBareRock rock && rock.Bare(look);

    public IReadOnlyList<GroundOpening> Openings => openings?.Invoke() ?? Array.Empty<GroundOpening>();
}
