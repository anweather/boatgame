using System;
using UnityEngine;

// Where nothing that lies near the eye can be on an island's ground (#1709, UnderfootCells): the sea's bed and the low, flat sand under any grass, mud and shells, off the worn ways and the village's own ground. The numbers are the land's shader's own (Land.shader's bareSandHere, GroundLayers.hlsl's GroundGreen and GroundBare), each at its worst over a whole triangle (the grass's two noises asked at the middle, with the most they can climb from there to a corner, and again in the triangle's four parts where that leaves it open), so both of the ground's materials show the same picture there (Nothing); above DryTo rain darkens such sand, so there it is so only while the ground is dry (OnlyRain). Tests: core/Tests.Look/UnderfootBareTests.cs.
public enum UnderfootLies
{
    Something,
    OnlyRain,
    Nothing,
}

public sealed class UnderfootBare
{
    public const float GrassFrom = 1.7f, GrassPatches = 2.2f, GrassRough = 0.8f, PatchSize = 0.06f, RoughWide = 0.35f, RoughFine = 1.7f, RoughWideShare = 0.6f, MudFrom = -0.35f, ShellsFrom = 0.5f, DryTo = 1.2f, FaceUp = 0.66f, CornerUp = 0.76f;
    const float Slack = 0.02f, Steepest = 1.5f * 1.4143f, Smallest = 0.12f;
    const float Climbs = Steepest * (GrassPatches * PatchSize + GrassRough * (RoughWideShare * RoughWide + (1f - RoughWideShare) * RoughFine));

    readonly float highest;
    readonly Vector2 shift;
    readonly Func<Vector2, Vector2, bool> worn;

    public UnderfootBare(UnderfootFloor floor, Vector2 shift, Func<Vector2, Vector2, bool> worn)
    {
        highest = (floor.mud > 0f ? MudFrom : floor.shells > 0f ? ShellsFrom : GrassFrom + GrassPatches) - Slack;
        (this.shift, this.worn) = (shift, worn);
    }

    UnderfootBare(UnderfootBare of, Func<Vector2, Vector2, bool> beside) => (highest, shift, worn) = (of.highest, of.shift, (lo, hi) => of.worn(lo, hi) || beside(lo, hi));

    public UnderfootBare ButBeside(Func<Vector2, Vector2, bool> beside) => new(this, beside);

    public static UnderfootBare Of(IslandPlan plan, Func<Vector2, Vector2, bool> worn)
    {
        var look = GrownGroundLook.Of(plan);
        return new UnderfootBare(UnderfootFloor.Of(plan), new Vector2(look.z, look.w), worn);
    }

    public Func<int, int, int, UnderfootLies> Among(Vector3[] at, Vector3[] normals, Color[] colors) => (a, b, c) => Lies(at[a], at[b], at[c],
        Mathf.Min(normals[a].y, Mathf.Min(normals[b].y, normals[c].y)), Mathf.Max(colors[a].g, Mathf.Max(colors[b].g, colors[c].g)));

    public UnderfootLies Lies(Vector3 a, Vector3 b, Vector3 c, float leastUp, float mostRock)
    {
        float top = Mathf.Max(a.y, Mathf.Max(b.y, c.y));
        if (top > highest || leastUp < CornerUp || mostRock > 0f || Face(a, b, c) < FaceUp) return UnderfootLies.Something;
        if (top + 0.5f * (GrassPatches + GrassRough) > GrassFrom - Slack && Grass(a, b, c)) return UnderfootLies.Something;
        Vector2 lo = new(Mathf.Min(a.x, Mathf.Min(b.x, c.x)), Mathf.Min(a.z, Mathf.Min(b.z, c.z))), hi = new(Mathf.Max(a.x, Mathf.Max(b.x, c.x)), Mathf.Max(a.z, Mathf.Max(b.z, c.z)));
        return worn(lo, hi) ? UnderfootLies.Something : top > DryTo - Slack ? UnderfootLies.OnlyRain : UnderfootLies.Nothing;
    }

    static float Face(Vector3 a, Vector3 b, Vector3 c)
    {
        var across = Vector3.Cross(b - a, c - a);
        return Mathf.Abs(across.y) / Mathf.Max(across.magnitude, 1e-6f);
    }

    bool Grass(Vector3 a, Vector3 b, Vector3 c)
    {
        var middle = (a + b + c) / 3f;
        var at = new Vector2(middle.x, middle.z) - shift;
        float grows = GrassPatches * (Noise(at * PatchSize) - 0.5f) + GrassRough * (Noise(at * RoughWide) * RoughWideShare + Noise(at * RoughFine) * (1f - RoughWideShare) - 0.5f);
        if (middle.y + grows > GrassFrom - Slack) return true;
        float reach = Mathf.Sqrt(Mathf.Max(Flat(a - middle), Mathf.Max(Flat(b - middle), Flat(c - middle))));
        if (Mathf.Max(a.y, Mathf.Max(b.y, c.y)) + grows + Climbs * reach <= GrassFrom - Slack) return false;
        if (reach < Smallest) return true;
        Vector3 ab = (a + b) * 0.5f, bc = (b + c) * 0.5f, ca = (c + a) * 0.5f;
        return Grass(a, ab, ca) || Grass(ab, b, bc) || Grass(ca, bc, c) || Grass(ab, bc, ca);
    }

    static float Flat(Vector3 from) => from.x * from.x + from.z * from.z;

    public static float Noise(Vector2 p)
    {
        var i = new Vector2(Mathf.Floor(p.x), Mathf.Floor(p.y));
        float x = p.x - i.x, z = p.y - i.y;
        (x, z) = (x * x * (3f - 2f * x), z * z * (3f - 2f * z));
        return Mathf.Lerp(Mathf.Lerp(Hash(i.x, i.y), Hash(i.x + 1f, i.y), x), Mathf.Lerp(Hash(i.x, i.y + 1f), Hash(i.x + 1f, i.y + 1f), x), z);
    }

    static float Hash(float x, float y)
    {
        (x, y) = (Fraction(x * 0.1031f), Fraction(y * 0.1030f));
        float more = x * (y + 33.33f) + y * (x + 33.33f);
        (x, y) = (x + more, y + more);
        return Fraction((x + y) * y);
    }

    static float Fraction(float of) => of - Mathf.Floor(of);
}
