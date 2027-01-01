using System.Collections.Generic;
using UnityEngine;

// Where the islands come from when the island maker makes them (K02, D26, D33): a source of islands for a square of the map, and the ground an island takes from it, so the islands' plan answers every question with the made island's own heights, reef, rock and shore. With no source installed the plan's own squares are used, as before. Its land's looks drawn toned to the hand-made islands' brightness (F42, MadeLooks.Toned: three quarters of their colour, half their light) on the ground, the blades and the far shape alike, but the beach, the water and a white look (Pale: chalk, snow, salt, bone) kept as they are.
public interface IIslandSource
{
    void In(int worldSeed, int i, int j, List<IslandPlan> into);
}

public enum MadeLook
{
    Beach,
    Low,
    Mid,
    High,
    Cliff,
    Road,
    Lake,
    River,
    Field,
    Sea,
}

public interface IMadeGround
{
    float Shape(Vector2 local, out float coral, out float rock, out float ashore);

    MadeLook UnderAt(Vector2 local, out float sand);

    Vector3 WayAt(Vector2 local);

    Color Look(MadeLook look);

    Color Look(MadeLook look, Vector2 local);

    Color LookAt(Vector2 local);

    MadeLook GroundAt(Vector2 local);

    Color Stone(IslandRocks.Kind kind);

    float Peak { get; }

    IReadOnlyList<WornPath> WornPaths(int seed);
}

public interface IValleyLines
{
    IReadOnlyList<List<Vector3>> ValleyLines { get; }
}

public readonly struct IslandSmoke
{
    public readonly Vector2 at;
    public readonly float foot, top, wide, stormHides;
    public readonly bool burns;
    public readonly Vector3[] lamps;
    public readonly bool atHearth;

    public IslandSmoke(Vector2 at, float foot, float top, float wide, float stormHides, bool burns, Vector3[] lamps = null, bool atHearth = false)
    {
        this.at = at;
        this.foot = foot;
        this.top = top;
        this.wide = wide;
        this.stormHides = stormHides;
        this.burns = burns;
        this.lamps = lamps;
        this.atHearth = atHearth;
    }

    public bool Any => top > 0f;
}

public interface ILeftByWater
{
    bool Left { get; }

    Color LeftOver(Vector2 local, MadeLook look, Color drawn, ref float sand, out Vector2 lies);

    IReadOnlyList<Vector3> StonesLeft { get; }

    DirtAt Lies(Vector2 local);

    float OpenMud(Vector2 local);

    float KeptBare(Vector2 local);

    bool InWater(Vector2 local);

    Vector2 Open(Vector2 local);

    IReadOnlyList<Vector3> Channels { get; }

    void OpenLooks(out Color gravel, out Color mud, out Color water);
}

public interface IStonyBeach
{
    bool StonyBeach { get; }
}

public interface IBareRock
{
    bool Bare(MadeLook look);
}

public interface IDarkFromAfar
{
    Color Darkened(Vector2 local, Color look);
}

public static class MadeLooks
{
    public const float FarShade = 0.9f;

    public static bool Water(MadeLook look) => look == MadeLook.Lake || look == MadeLook.River;

    public const float SandShown = 8f, SandHeld = 7.5f, WayShown = 8f;

    public const float TonedBright = 0.5f, TonedColour = 0.75f, PaleFrom = 0.75f, PaleColour = 0.2f;

    public static bool Pale(Color look)
    {
        float most = Mathf.Max(look.r, Mathf.Max(look.g, look.b)), least = Mathf.Min(look.r, Mathf.Min(look.g, look.b));
        return Luma(look) >= PaleFrom && most > 0f && (most - least) / most <= PaleColour;
    }

    public static bool Grained(MadeLook look, Color colour) => look != MadeLook.Beach && look != MadeLook.Sea && !Water(look) && !Pale(colour);

    public static Color Toned(Color look)
    {
        var c = look.linear;
        if (Pale(look)) return c;
        float luma = Luma(c);
        return new Color((luma + (c.r - luma) * TonedColour) * TonedBright, (luma + (c.g - luma) * TonedColour) * TonedBright, (luma + (c.b - luma) * TonedColour) * TonedBright, c.a);
    }

    public const float TurfLush = 0.3f, TurfDry = 0.22f, TurfGreen = 0.28f, TurfLit = 1.24f;

    public static Color Turfed(Color toned)
    {
        float r = toned.r * Mathf.Lerp(1f, 0.62f, TurfLush) * Mathf.Lerp(1f, 1.3f, TurfDry), g = toned.g * Mathf.Lerp(1f, 0.8f, TurfLush) * Mathf.Lerp(1f, 1.12f, TurfDry), b = toned.b * Mathf.Lerp(1f, 0.72f, TurfLush) * Mathf.Lerp(1f, 0.62f, TurfDry);
        float grey = 0.3f * r + 0.59f * g + 0.11f * b;
        return new Color(Mathf.Lerp(r, grey * 0.8f, TurfGreen) * TurfLit, Mathf.Lerp(g, grey * 1.32f, TurfGreen) * TurfLit, Mathf.Lerp(b, grey * 0.4f, TurfGreen) * TurfLit, toned.a);
    }

    static float Luma(Color c) => 0.2126f * c.r + 0.7152f * c.g + 0.0722f * c.b;

    public static Color Drawn(IMadeGround ground, Vector2 local, out bool water, out Vector4 over)
    {
        var look = ground.UnderAt(local, out float sand);
        water = Water(look);
        var colour = ground.Look(look, local);
        bool grained = Grained(look, colour) && !Bare(ground, look);
        var c = grained ? Toned(colour) : colour.linear;
        c.a = look == MadeLook.Sea ? 0f : grained ? 2f : 1f;
        if (look == MadeLook.River && ground is IStreamBanks { Graveled: true } banks && banks.InlandAt(local) > 0f)
        {
            banks.Looks(out _, out var stain);
            c = new Color(stain.r, stain.g, stain.b, 1f);
        }
        var lies = Vector2.zero;
        if (ground is ILeftByWater { Left: true } left) c = left.LeftOver(local, look, c, ref sand, out lies);
        var way = ground.WayAt(local);
        if (way.z <= PlantedIsland.PathDrawnWide) way = Vector3.zero;
        if (way == Vector3.zero) way = lies;
        over = new Vector4(way.x, way.y, way.z > 0f ? way.z + WayShown : 0f, SandShown + Mathf.Clamp(sand, -SandHeld, SandHeld));
        return c;
    }

    public static Color Bladed(IMadeGround ground, Vector2 local)
    {
        if (ground is not IStreamBanks { Graveled: true } banks || ground.UnderAt(local, out _) != MadeLook.River || banks.InlandAt(local) <= 0f) return Drawn(ground, local, out _, out _);
        return banks.TurfAt(local);
    }

    public const float GrassOnStones = 0.25f;

    public static float GrassLeft(IMadeGround ground, Vector2 local)
    {
        if (ground is not ILeftByWater { Left: true } left) return 1f;
        var look = ground.UnderAt(local, out float sand);
        left.LeftOver(local, look, new Color(0f, 0f, 0f, 2f), ref sand, out var lies);
        return (1f - Mathf.Clamp01(Mathf.Min(lies.x, 1f) * (1f - GrassOnStones) + lies.y)) * (1f - Mathf.Clamp01(left.KeptBare(local) * 1.6f));
    }

    static bool Bare(IMadeGround ground, MadeLook look) => ground is IBareRock rock && rock.Bare(look);

    public static bool Turf(IMadeGround ground, Vector2 local)
    {
        var look = ground.GroundAt(local);
        return look != MadeLook.Cliff && look != MadeLook.Road && Grained(look, ground.Look(look, local));
    }

    public static Color Far(IMadeGround ground, Vector2 local, float mottle = 1f, float square = 8f, bool brokenCliffs = false)
    {
        if (ground is BrookGround { Streams: not null } brooked) ground = brooked.before;
        if (ground is RiverGround { amongOthers: true } rivered) ground = rivered.before;
        var look = ground.GroundAt(local);
        if (brokenCliffs && look == MadeLook.Cliff) look = ground.UnderAt(local, out _);
        var streams = look is MadeLook.Sea or MadeLook.Lake ? null : (ground as IStreamsSeen)?.Streams;
        if (streams != null && look == MadeLook.River) look = StreamsFromAfar.LandBeside(ground, local);
        var colour = ground.Look(look, local);
        var c = Grained(look, colour) && !Bare(ground, look) ? Turfed(Toned(colour)) : colour.linear;
        if (ground is IDarkFromAfar dark && !Water(look) && look != MadeLook.Sea) c = dark.Darkened(local, c);
        if (streams != null) c = streams.Over(local, square, c);
        c *= FarShade * mottle;
        c.a = 1f;
        return c;
    }
}
