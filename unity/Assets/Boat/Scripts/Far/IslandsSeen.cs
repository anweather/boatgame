using System.Collections.Generic;
using UnityEngine;

// The islands as the far view, the sky and the sea see them (R40): an island (IslandSeen) is a handle on what the game's plan holds, read only through the face IIslandsSeen, which the game fills with its islands' plan once its assemblies load (Play/PlanFacesFilled) and a stand-in fills where there is no plan (core/Tests.Free); each play session begins unfilled (R31), and the islands read unfilled throw. An island's span (IslandBounds) is its extent's plain numbers; its trees and palms come as their tips and crowns. The far view, the sky and the sea name nothing of the plan.
public readonly struct IslandSeen : System.IEquatable<IslandSeen>
{
    public enum Kind
    {
        High,
        Atoll,
        Cay,
        Islet,
        Tall,
    }

    public struct Tree
    {
        public Vector3 tip;
        public bool standing, round;
        public float height;
        public Color leaf, bark;
        public Heap[] heaps;
    }

    public readonly struct Heap
    {
        public readonly Vector3 top;
        public readonly float half, deep;
        public readonly Vector3[] corners;

        public Heap(Vector3 top, float half, float deep, Vector3[] corners = null) => (this.top, this.half, this.deep, this.corners) = (top, half, deep, corners);
    }

    public struct Palm
    {
        public Vector2 Crown;
        public Vector3 at;
        public float height, crown, dip;
        public bool round, stone;
        public Heap[] heaps;
        public Color leaf, bark;
    }

    public struct Roof
    {
        public Vector2 at;
        public float turn, wide, deep, foot, eaves, top;
        public Color colour;
    }

    public readonly object plan;

    public IslandSeen(object plan) => this.plan = plan;

    static IIslandsSeen Plan => IslandsSeen.Plan;

    public bool Any => plan != null;
    public Vector2 centre => Plan.Centre(this);
    public float half => Plan.Half(this);
    public float landmark => Plan.Landmark(this);
    public int seed => Plan.Seed(this);
    public Kind kind => Plan.KindOf(this);
    public float peak => Plan.Peak(this);
    public float radius => Plan.Radius(this);
    public float stretch => Plan.Stretch(this);
    public float reefAt => Plan.ReefAt(this);
    public bool outline => Plan.Outline(this);
    public int Detail => Plan.Detail(this);
    public int FarPoints => Plan.FarPoints(this);
    public int FarDetail => Plan.FarDetail(this);
    public FarSmoke Smoke => Plan.Smoke(this);
    public float SmokeTop => Plan.SmokeTop(this);
    public bool BirdsWheel => Plan.BirdsWheel(this);
    public IslandSeen AsSeenFromAfar => Plan.AsSeenFromAfar(this);
    public bool Made => Plan.Made(this);
    public bool Tall => Plan.Tall(this);
    public float TallHighest => Plan.TallHighest(this);
    public Vector2 TallTop => Plan.TallTop(this);
    public Vector2 TallWeather => Plan.TallWeather(this);
    public bool Grown => Plan.Grown(this);
    public Vector2 GrownHighestAt => Plan.GrownHighestAt(this);
    public float GrownHighest => Plan.GrownHighest(this);
    public bool WoodsKnown => Plan.WoodsKnown(this);
    public bool WoodsGo => Plan.WoodsGo(this);
    public float CapBase => Plan.CapBase(this);
    public Vector2 DockHead => Plan.DockHead(this);
    public Vector2 Anchor => Plan.Anchor(this);
    public Vector2 Village => Plan.Village(this);
    public Vector2 VillageWay => Plan.VillageWay(this);
    public IslandBounds Extent => Plan.Extent(this);
    public IslandSeen Original => Plan.Original(this);

    public float Height(Vector2 xz) => Plan.Height(this, xz);

    public float Shape(Vector2 xz, out float coral, out float rock, out float ashore) => Plan.Shape(this, xz, out coral, out rock, out ashore);

    public IslandSeen Moved(float by) => Moved(new Vector2(by, 0f));

    public IslandSeen Moved(Vector2 by) => Plan.Moved(this, by);

    public Color MadeFar(Vector2 local, float mottle) => Plan.MadeFar(this, local, mottle);

    public float RockShare(Vector2 local) => Plan.RockShare(this, local);

    public int RockFiner => Plan.RockFiner(this);

    public Color RockLedge => Plan.RockLedge(this);

    public float RockEvened => Plan.RockEvened(this);

    public System.Func<Vector3, uint> RockMasses() => Plan.RockMasses(this);

    public Vector2 RockAside(Vector2 local) => Plan.RockAside(this, local);

    public Color RockFar(Vector2 local, Color ground) => Plan.RockFar(this, local, ground);

    public bool OwnGround => Plan.OwnGround(this);

    public Color[] GroundColours(int worldSeed, float[] heights, float[] rock, float[] cover, int n, float step) => Plan.GroundColours(this, worldSeed, heights, rock, cover, n, step);

    public List<Roof> Roofs() => Plan.Roofs(this);

    public ForestFar.Shape Kept(int worldSeed, System.Func<ForestFar.Shape> worked) => Plan.Kept(this, worldSeed, worked);

    public List<Tree> Trees() => Plan.Trees(this);

    public List<Palm> Palms(int worldSeed, bool woods = true) => Plan.Palms(this, worldSeed, woods);

    public Color WoodsFar(Vector2 local, Color ground) => Plan.WoodsFar(this, local, ground);

    public bool Equals(IslandSeen other) => ReferenceEquals(plan, other.plan);

    public override bool Equals(object other) => other is IslandSeen seen && Equals(seen);

    public override int GetHashCode() => plan == null ? 0 : System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(plan);

    public static bool operator ==(IslandSeen a, IslandSeen b) => a.Equals(b);

    public static bool operator !=(IslandSeen a, IslandSeen b) => !a.Equals(b);
}

public readonly struct IslandBounds
{
    public readonly Vector2 centre;
    public readonly float radius, stretch, turn, rough, reefAt, peak;

    public IslandBounds(Vector2 centre, float radius, float stretch, float turn, float rough, float reefAt, float peak)
    {
        this.centre = centre;
        this.radius = radius;
        this.stretch = stretch;
        this.turn = turn;
        this.rough = rough;
        this.reefAt = reefAt;
        this.peak = peak;
    }

    public float ShoreRadius => radius > 0f ? radius : reefAt;

    public float LandReach => radius * stretch * (1f + rough);

    public Vector2 Local(Vector2 xz)
    {
        var d = xz - centre;
        float ct = Mathf.Cos(turn), st = Mathf.Sin(turn);
        return new Vector2((d.x * ct + d.y * st) / stretch, -d.x * st + d.y * ct);
    }
}

public interface IIslandsSeen
{
    int FocusSeed { get; }
    int AnySeed { get; }
    int Sources { get; }
    int Changes { get; }
    void Near(int worldSeed, Vector2 xz, float range, List<IslandSeen> into);
    void NearInWorld(int worldSeed, Vector2 xz, float range, List<IslandSeen> into);
    IslandSeen For(int worldSeed, int i, int j);
    IslandSeen Home(int worldSeed);
    void Landmarks(int worldSeed, List<IslandSeen> into) { }
    IslandSeen Forest(int worldSeed);
    Vector2 ForestCentre(int worldSeed);
    Vector2 Compass(float bearing);
    Vector2 Centre(IslandSeen island);
    float Half(IslandSeen island);
    float Landmark(IslandSeen island) => 0f;
    int Seed(IslandSeen island);
    IslandSeen.Kind KindOf(IslandSeen island);
    float Peak(IslandSeen island);
    float Radius(IslandSeen island);
    float Stretch(IslandSeen island);
    float ReefAt(IslandSeen island);
    bool Outline(IslandSeen island);
    int Detail(IslandSeen island);
    int FarPoints(IslandSeen island);
    int FarDetail(IslandSeen island);
    FarSmoke Smoke(IslandSeen island);
    float SmokeTop(IslandSeen island) => Smoke(island).top;
    bool BirdsWheel(IslandSeen island);
    IslandSeen AsSeenFromAfar(IslandSeen island);
    bool Made(IslandSeen island);
    bool Tall(IslandSeen island);
    float TallHighest(IslandSeen island);
    Vector2 TallTop(IslandSeen island);
    Vector2 TallWeather(IslandSeen island);
    bool Grown(IslandSeen island);
    Vector2 GrownHighestAt(IslandSeen island);
    float GrownHighest(IslandSeen island);
    bool WoodsKnown(IslandSeen island);
    bool WoodsGo(IslandSeen island) => false;
    float CapBase(IslandSeen island);
    Vector2 DockHead(IslandSeen island);
    Vector2 Anchor(IslandSeen island);
    Vector2 Village(IslandSeen island);
    Vector2 VillageWay(IslandSeen island);
    IslandBounds Extent(IslandSeen island);
    IslandSeen Original(IslandSeen island);
    float Height(IslandSeen island, Vector2 xz);
    float Shape(IslandSeen island, Vector2 xz, out float coral, out float rock, out float ashore);
    IslandSeen Moved(IslandSeen island, Vector2 by);
    Color MadeFar(IslandSeen island, Vector2 local, float mottle);
    float RockShare(IslandSeen island, Vector2 local) => 0f;
    int RockFiner(IslandSeen island) => 1;
    Color RockLedge(IslandSeen island) => default;
    float RockEvened(IslandSeen island) => 0f;
    System.Func<Vector3, uint> RockMasses(IslandSeen island) => _ => 0u;
    Vector2 RockAside(IslandSeen island, Vector2 local) => Vector2.zero;
    Color RockFar(IslandSeen island, Vector2 local, Color ground) => ground;
    bool OwnGround(IslandSeen island);
    Color[] GroundColours(IslandSeen island, int worldSeed, float[] heights, float[] rock, float[] cover, int n, float step);
    List<IslandSeen.Roof> Roofs(IslandSeen island);
    ForestFar.Shape Kept(IslandSeen island, int worldSeed, System.Func<ForestFar.Shape> worked);
    List<IslandSeen.Tree> Trees(IslandSeen island);
    List<IslandSeen.Palm> Palms(IslandSeen island, int worldSeed, bool woods = true);
    Color WoodsFar(IslandSeen island, Vector2 local, Color ground) => ground;
}

public static class IslandsSeen
{
    static IIslandsSeen plan;

    public static bool Filled => plan != null;

    public static void Fill(IIslandsSeen plan) => IslandsSeen.plan = plan ?? throw new System.ArgumentNullException(nameof(plan));

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    public static void Reset() => plan = null;

    public static IIslandsSeen Plan => plan ?? throw new System.InvalidOperationException("IslandsSeen.Plan is read before the game filled it (Play/PlanFacesFilled.Fill); a test that reset the faces fills them again");

    public static int FocusSeed => Plan.FocusSeed;
    public static int AnySeed => Plan.AnySeed;
    public static int Sources => Plan.Sources;
    public static int Changes => Plan.Changes;

    public static void Near(int worldSeed, Vector2 xz, float range, List<IslandSeen> into) => Plan.Near(worldSeed, xz, range, into);

    public static void NearInWorld(int worldSeed, Vector2 xz, float range, List<IslandSeen> into) => Plan.NearInWorld(worldSeed, xz, range, into);

    public static IslandSeen For(int worldSeed, int i, int j) => Plan.For(worldSeed, i, j);

    public static IslandSeen Home(int worldSeed) => Plan.Home(worldSeed);

    public static void Landmarks(int worldSeed, List<IslandSeen> into) => Plan.Landmarks(worldSeed, into);

    public static IslandSeen Forest(int worldSeed) => Plan.Forest(worldSeed);

    public static Vector2 ForestCentre(int worldSeed) => Plan.ForestCentre(worldSeed);

    public static Vector2 Compass(float bearing) => Plan.Compass(bearing);
}
