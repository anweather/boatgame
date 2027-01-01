using System.Collections.Generic;
using UnityEngine;

// Soft sand's numbers (B209, GLOSSARY: soft sand): where the live square of sand round a player lies and when it moves, the lasting squares behind it, and the shape each touch stamps (a print, the heap a scoop makes and the moat round it it was dug from, a keel's furrow) so that a scoop moves sand and makes none, and a print presses its sand into its rim on the square's own texels. EverDrawn: which mixes of the land shader's keywords the game can meet, for the build to leave the others out: the soft sand's own mesh is drawn only while its square is live, by no fading far copy and with no shadow. SandPatch does the drawing and the GPU's part.
public static class SandPatchPlan
{
    public const int Texels = 1024;
    public const float Texel = 1f / 32f;
    public const float Side = Texels * Texel;
    public const float MovesPast = 4f;
    public const float TileSide = 32f;
    public const int TileTexels = 320;
    public const float Talus = 0.67f;
    public const float SeaSmooths = 5f;
    public const float LastingWears = 1800f;
    public const float PrintDeep = 0.018f, PrintRim = 0.3f, PrintHalfWide = 0.055f, PrintHalfLong = 0.135f, PrintToeIn = 0.012f;
    public const float ScoopReach = 0.4f, MoatHalfWidth = 0.3f, MoatEven = 0.2875f, ScoopsSpread = 110f, HeapsToward = 0.1f;

    public const string PatchKeyword = "_SAND_PATCH", OverlayKeyword = "_SAND_OVERLAY";

    public static bool EverDrawn(bool patch, bool overlay, bool fading, bool casting) => !overlay || (patch && !fading && !casting);

    public enum Kind { Print = 0, Hollow = 1, Heap = 2, Furrow = 3, Moat = 4 }

    public struct Stamp
    {
        public Vector2 at, way;
        public float radius, amount, rim;
        public Kind kind;
        public bool left;
    }

    public static Vector2 Corner(Vector2 middle) => new(Snap(middle.x - Side * 0.5f), Snap(middle.y - Side * 0.5f));

    static float Snap(float v) => Mathf.Round(v / (Texel * 2f)) * Texel * 2f;

    public static bool Moves(Vector2 corner, Vector2 focus)
    {
        var middle = corner + Vector2.one * (Side * 0.5f);
        return Mathf.Abs(focus.x - middle.x) > MovesPast || Mathf.Abs(focus.y - middle.y) > MovesPast;
    }

    public static Vector2Int TileOf(Vector2 at) => new(Mathf.FloorToInt(at.x / TileSide), Mathf.FloorToInt(at.y / TileSide));

    public static Vector2 TileCorner(Vector2Int tile) => new(tile.x * TileSide, tile.y * TileSide);

    public static void TilesUnder(Vector2 corner, List<Vector2Int> into)
    {
        into.Clear();
        var a = TileOf(corner);
        var b = TileOf(corner + Vector2.one * (Side - 1e-3f));
        for (int x = a.x; x <= b.x; x++)
            for (int y = a.y; y <= b.y; y++) into.Add(new Vector2Int(x, y));
    }

    public static float Kept(float ago, bool seaReaches) => seaReaches ? Mathf.Exp(-Mathf.Max(ago, 0f) / LastingWears) : 1f;

    public static float BowlVolume(float radius, float depth) => Mathf.PI * radius * radius * depth / 3f;

    public static float MoundVolume(float height) => BowlVolume(SandcastleBook.Radius(height), height);

    public static float BowlAt(float radius, float r)
    {
        float t = Mathf.Clamp01(r / radius);
        float u = 1f - t * t;
        return u * u;
    }

    public static float RingVolume(float ring, float depth) => 2f * Mathf.PI * ring * MoatHalfWidth * (16f / 15f) * depth * MoatEven;

    public static int Heaped(Vector3 heap, float was, float now, Vector3 scooper, List<Stamp> into)
    {
        if (now <= was) return 0;
        var middle = new Vector2(heap.x, heap.z);
        var from = new Vector2(scooper.x, scooper.z) - middle;
        var toScooper = from.sqrMagnitude > 1e-4f ? from.normalized : Vector2.up;
        int scoop = Mathf.RoundToInt(now / SandcastleBook.ScoopAdds);
        float turn = ((scoop * 0.618034f) % 1f - 0.5f) * ScoopsSpread * Mathf.Deg2Rad;
        var way = new Vector2(toScooper.x * Mathf.Cos(turn) - toScooper.y * Mathf.Sin(turn), toScooper.x * Mathf.Sin(turn) + toScooper.y * Mathf.Cos(turn));
        into.Add(new Stamp { kind = Kind.Heap, at = middle + way * HeapsToward, radius = SandcastleBook.Radius(now), amount = now, way = new Vector2(was, 0f) });
        float moved = MoundVolume(now) - MoundVolume(was);
        float ring = SandcastleBook.Radius(SandcastleBook.Tallest) + ScoopReach + ((scoop * 0.381966f) % 1f - 0.5f) * 0.16f;
        into.Add(new Stamp { kind = Kind.Moat, at = middle, radius = ring, amount = moved / RingVolume(ring, 1f), way = way });
        return 2;
    }

    public static Stamp Print(Vector3 at, Vector3 forward, bool left)
    {
        var way = new Vector2(forward.x, forward.z);
        return new Stamp { kind = Kind.Print, at = new Vector2(at.x, at.z), way = way.sqrMagnitude > 1e-6f ? way.normalized : Vector2.up, radius = 0.15f, amount = PrintDeep, left = left };
    }

    public static float Smooth(float from, float to, float x)
    {
        float t = Mathf.Clamp01((x - from) / (to - from));
        return t * t * (3f - 2f * t);
    }

    public static float PrintPressed(Vector2 d, Vector2 way, bool left, out float rim)
    {
        var side = new Vector2(-way.y, way.x);
        var local = new Vector2(Vector2.Dot(d, side) - (left ? PrintToeIn : -PrintToeIn), Vector2.Dot(d, way));
        float e = new Vector2(local.x / PrintHalfWide, local.y / PrintHalfLong).magnitude;
        rim = Smooth(1f, 1.12f, e) * Smooth(1.45f, 1.12f, e);
        return Smooth(1f, 0.55f, e) * (0.75f + 0.25f * Smooth(0.2f, 0.9f, Mathf.Abs(local.y) / PrintHalfLong));
    }

    public static Vector2Int TexelsFrom(in Stamp s, Vector2 corner, out int size)
    {
        float reach = Reach(s);
        size = Mathf.CeilToInt(reach * 2f / Texel) + 1;
        return new Vector2Int(Mathf.FloorToInt((s.at.x - reach - corner.x) / Texel), Mathf.FloorToInt((s.at.y - reach - corner.y) / Texel));
    }

    public static float PrintRimFor(in Stamp s, Vector2 corner)
    {
        var from = TexelsFrom(s, corner, out int size);
        double pressed = 0.0, rims = 0.0;
        for (int x = Mathf.Max(from.x, 0); x < Mathf.Min(from.x + size, Texels); x++)
            for (int z = Mathf.Max(from.y, 0); z < Mathf.Min(from.y + size, Texels); z++)
            {
                var w = new Vector2(corner.x + (x + 0.5f) * Texel, corner.y + (z + 0.5f) * Texel);
                pressed += PrintPressed(w - s.at, s.way, s.left, out float rim);
                rims += rim;
            }
        return rims > 1e-9 ? (float)(pressed / rims) : 0f;
    }

    public const float FurrowDeep = 0.08f, FurrowOverSea = 0.03f;

    public static bool FurrowSeen(float ground, float sea, float river) => ground > Mathf.Max(sea, river) + FurrowOverSea;

    public static float FurrowTo(float keel, float ground, float sea) => Mathf.Max(Mathf.Max(keel, ground - FurrowDeep), Mathf.Min(ground, sea + FurrowOverSea));

    public static Stamp Furrow(Vector3 keel, Vector3 forward, float beam) => new()
    {
        kind = Kind.Furrow,
        at = new Vector2(keel.x, keel.z),
        way = new Vector2(forward.x, forward.z).normalized,
        radius = Mathf.Max(beam * 0.25f, 0.12f),
        amount = keel.y,
    };

    public static float Reach(in Stamp s) => s.kind switch
    {
        Kind.Print => s.radius * (1f + PrintRim) + Texel * 2f,
        Kind.Moat => s.radius + MoatHalfWidth + Texel * 2f,
        _ => s.radius + Texel * 2f,
    };
}
