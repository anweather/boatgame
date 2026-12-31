// A chunk of an island's broken cliffs ready to be drawn or stood on (#1660), all plain arrays made on any thread: the broken skin at its fineness made light (LightSkin, flat faces as few triangles, its edge held so neighbours join), split where the rock's look or a sharp edge parts it, each corner with its way, its look (how lately it broke, its tone, its bed, how open it lies) and a curtain hung slanting past the chunk's edge into the stone, so no line of sky shows beside a neighbour of another fineness; its fallen stones; Core is the same rock's dark inside, the coarsest skin (worn land's before it is made lightest, or its wide faces would show through the finer ones) sunk a few metres into the stone, drawn behind the finer skins so that a pinhole at a seam shows rock and never sky; the ground left on top of the cliff kept apart, to be drawn as the rest of the island's ground is.
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;

public sealed partial class CliffPiece
{
    public const int CornerBytes = 20;

    [StructLayout(LayoutKind.Sequential)]
    public struct Corner
    {
        public Vector3 at;
        public Color32 look, way;
    }

    public sealed class Part
    {
        public Corner[] corners;
        public int[] tris;
        public int curtain;

        public bool Empty => tris.Length == 0;

        public Vector3 Way(int k) => new Vector3(corners[k].way.r - 127.5f, corners[k].way.g - 127.5f, corners[k].way.b - 127.5f).normalized;
    }

    public const byte Rock = 0, Column = 64, Soft = 128, Fallen = 255, Block = 16;
    public const float Crease = 0.8f, CreaseWorn = 0.6f;
    const float Crumb = 3f, OnAnEdge = 0.2f, NookLies = 0.82f, LipLies = 0.65f;
    const int Aged = 9;
    static readonly float[] Slack = { 0.45f, 0.16f, 0.06f, 0.025f };

    public CliffKey key;
    public Part rock, ground, core;
    public Vector3 lo, hi;
    public int raw;

    public bool Empty => rock.Empty && ground.Empty;

    public int Corners => rock.corners.Length + ground.corners.Length;

    public int Triangles => (rock.tris.Length + ground.tris.Length) / 3;

    public int Bytes => Corners * CornerBytes + Triangles * 6;

    public static (Vector3[] at, int[] tris, StoneFace[] faces) Skin(BrokenCliffs of, CliffKey key, out int raw, bool[] only = null) => Skin(of, key, out raw, out _, false, only);

    public static (Vector3[] at, int[] tris, StoneFace[] faces) Skin(BrokenCliffs of, CliffKey key, out int raw, out (Vector3[] at, int[] tris)? stood, bool stands = true, bool[] only = null)
    {
        var skin = BrokenSkin.Made(of, key.Cell, key.x, key.y, key.z, only: only);
        raw = skin.faces.Count;
        var tris = skin.tris.ToArray();
        var at = skin.at.ToArray();
        var edge = Edge(tris, at.Length);
        if (of.layers != null && of.layers.page.turfToTheRim) RimTurf.EndAtTheRim(of, skin.at, skin.tris, skin.faces, 0.25f + 0.15f * key.Cell);
        stood = null;
        var light = of.shut ? Worn(of, key, skin, at, tris, edge, stands, out stood) : Today(of, key, skin, at, tris, edge);
        if (of.Faced) light.Crumbs(Crumb * key.Cell);
        var (some, own) = light.Now(out var from);
        var faces = new StoneFace[from.Length];
        for (int k = 0; k < from.Length; k++) faces[k] = skin.faces[from[k]];
        if (of.layers != null && of.layers.page.turfToTheRim) RimTurf.EndAtTheRim(of, some, own, faces, 0.25f + 0.15f * key.Cell);
        if (of.shut) RimTurf.LieOnTheOldGround(of, some, own, faces);
        return (some, own, faces);
    }

    static LightSkin Today(BrokenCliffs of, CliffKey key, BrokenSkin skin, Vector3[] at, int[] tris, bool[] edge)
    {
        for (int f = 0; f < skin.faces.Count; f++)
        {
            if (!Turfed(of, skin.faces[f], FaceWay(at, tris, f).normalized)) continue;
            for (int c = 0; c < 3; c++) edge[tris[3 * f + c]] = true;
        }
        var light = new LightSkin(at, tris, v => edge[v]);
        light.Down(Slack[key.level] * (of.layers?.page.masses?.slack ?? 1f));
        return light;
    }

    public const float TurfFrom = 0.7f;

    public const float WornTurfFrom = 0.58f;

    public static bool Turfed(BrokenCliffs of, in StoneFace face, Vector3 way) => face.side == RockSide.Ground && !face.fresh && way.y > (of.shut ? WornTurfFrom : TurfFrom);

    static Vector3 FaceWay(Vector3[] at, int[] tris, int f) => Vector3.Cross(at[tris[3 * f + 1]] - at[tris[3 * f]], at[tris[3 * f + 2]] - at[tris[3 * f]]);

    static bool[] Edge(int[] tris, int points)
    {
        var edge = new bool[points];
        foreach (var (a, b) in Open(tris).Keys) edge[a] = edge[b] = true;
        return edge;
    }

    public static Dictionary<(int, int), int> Open(int[] tris)
    {
        var open = new Dictionary<(int, int), int>();
        for (int k = 0; k < tris.Length; k++)
        {
            int a = tris[k], b = tris[k - k % 3 + (k + 1) % 3];
            if (!open.Remove((b, a))) open[(a, b)] = k;
        }
        return open;
    }

    static byte LookOf(in StoneFace f, out byte tone, out byte kind)
    {
        tone = (byte)(f.tone * 255 / 7);
        kind = f.side == RockSide.Heap ? Fallen : f.column ? Column : f.soft ? Soft : Rock;
        return (byte)(f.fresh ? 255 : f.scar ? Mathf.Min(4, f.young) * Aged : 0);
    }

    const float LeastTurf = 3f;

    static void DropSmallTurfs(int points, int[] tris, Vector3[] ways, bool[] turfs)
    {
        var up = new int[points];
        for (int k = 0; k < points; k++) up[k] = k;
        int Root(int k)
        {
            while (up[k] != k) k = up[k] = up[up[k]];
            return k;
        }
        for (int k = 0; k < tris.Length; k++)
            if (turfs[k / 3]) up[Root(tris[k])] = Root(tris[k - k % 3]);
        var wide = new float[points];
        for (int f = 0; f < turfs.Length; f++)
            if (turfs[f]) wide[Root(tris[3 * f])] += 0.5f * ways[f].magnitude;
        for (int f = 0; f < turfs.Length; f++) turfs[f] &= wide[Root(tris[3 * f])] >= LeastTurf;
    }

    public static CliffPiece Made(BrokenCliffs of, CliffOpen open, CliffKey key) => Made(of, open, key, Skin(of, key, out int raw), raw);

    public static CliffPiece Made(BrokenCliffs of, CliffOpen open, CliffKey key, (Vector3[] at, int[] tris, StoneFace[] faces) skin, int raw)
    {
        var (at, tris, faces) = skin;
        var piece = new CliffPiece { key = key, raw = raw, lo = Vector3.one * float.MaxValue, hi = Vector3.one * float.MinValue };
        foreach (var p in at)
        {
            piece.lo = Vector3.Min(piece.lo, p);
            piece.hi = Vector3.Max(piece.hi, p);
        }
        var ways = new Vector3[faces.Length];
        var turfs = new bool[faces.Length];
        for (int f = 0; f < faces.Length; f++)
        {
            ways[f] = FaceWay(at, tris, f);
            turfs[f] = Turfed(of, faces[f], ways[f].normalized);
            if (of.feet && !turfs[f] && RimTurf.AtTheFoot(of, faces[f], at, tris, f, ways[f].normalized)) faces[f] = new StoneFace { side = RockSide.Heap };
        }
        if (of.layers?.page.masses != null && RimTurf.FewTurfs(ways, turfs) < RimTurf.SmallTurf * key.Cell * key.Cell) System.Array.Clear(turfs, 0, turfs.Length);
        if (of.Faced) DropSmallTurfs(at.Length, tris, ways, turfs);
        float crease = of.Faced && key.Cell <= 1f ? CreaseWorn : Crease;
        var round = new List<int>[at.Length];
        for (int k = 0; k < tris.Length; k++) (round[tris[k]] ??= new List<int>(6)).Add(k);
        var eye = new CliffOpen.Eye();
        var parts = new[] { new Making(), new Making() };
        var place = new int[tris.Length];
        var seen = new BrokenCliffs.Seen();
        for (int v = 0; v < at.Length; v++)
        {
            var mine = round[v];
            if (mine == null) continue;
            var middle = Vector3.zero;
            var toward = Vector3.zero;
            foreach (int c in mine)
            {
                middle += ways[c / 3].normalized;
                toward += at[tris[c - c % 3 + (c + 1) % 3]] + at[tris[c - c % 3 + (c + 2) % 3]] - at[v] * 2f;
            }
            middle = middle.normalized;
            bool lip = Vector3.Dot(toward.normalized, middle) < -OnAnEdge, nook = Vector3.Dot(toward.normalized, middle) > OnAnEdge;
            float midOpen = -1f;
            for (int i = 0; i < mine.Count; i++)
            {
                int c = mine[i];
                if (c < 0) continue;
                int f = c / 3;
                bool turf = turfs[f];
                var into = parts[turf ? 1 : 0];
                var way = ways[f];
                var facing = way.normalized;
                byte fresh = LookOf(faces[f], out byte tone, out byte kind);
                place[c] = into.corners.Count;
                for (int j = i + 1; j < mine.Count; j++)
                {
                    int o = mine[j];
                    if (o < 0) continue;
                    ref readonly var other = ref faces[o / 3];
                    if (turfs[o / 3] != turf) continue;
                    if (!turf && (LookOf(other, out byte t, out byte s) != fresh || t != tone || s != kind)) continue;
                    if (Vector3.Dot(ways[o / 3].normalized, facing) < crease) continue;
                    way += ways[o / 3];
                    place[o] = into.corners.Count;
                    mine[j] = -1;
                }
                way = way.sqrMagnitude > 0f ? way.normalized : Vector3.up;
                into.corners.Add(new Corner { at = at[v], way = of.feet ? Shared(way, kind == Fallen ? of.HeapShare(at[v].x, at[v].z) : 1f) : Packed(way), look = new Color32(fresh, tone, kind, (byte)(255f * Lies(at[v], way, middle, lip, nook, ref midOpen))) });
            }
        }
        for (int f = 0; f < faces.Length; f++)
        {
            var into = parts[turfs[f] ? 1 : 0];
            for (int c = 0; c < 3; c++) into.tris.Add(place[3 * f + c]);
        }
        float Lies(Vector3 p, Vector3 way, Vector3 middle, bool lip, bool nook, ref float midOpen)
        {
            float lies = open.At(p, way, eye);
            if (nook) return NookLies * lies;
            if (!lip || Vector3.Dot(way, middle) > Crease) return lies;
            if (midOpen < 0f) midOpen = open.At(p, middle, eye);
            return Mathf.Max(lies, Mathf.Lerp(lies, midOpen, LipLies));
        }
        foreach (var stone in StonesDrawn(of, key, at, tris)) parts[0].Lay(stone, of.feet ? CliffBlocks.Of(stone.shape, stone.size, key.level == CliffKey.Finest) : null, open, eye, of.Faced);
        foreach (var part in parts) part.curtain = part.tris.Count;
        var outward = new Vector3[at.Length];
        var edges = Open(tris);
        foreach (var ((a, b), c) in edges)
        {
            var past = Vector3.Cross(at[b] - at[a], ways[c / 3].normalized);
            outward[a] += past;
            outward[b] += past;
        }
        bool hidden = of.layers != null && of.layers.page.turfToTheRim;
        if (of.shut) HungInLines(of, seen, parts, turfs, tris, place, edges, outward, key.Cell, hidden);
        else foreach (var ((a, b), c) in edges)
            parts[turfs[c / 3] ? 1 : 0].Hang(of, seen, place[c], place[c - c % 3 + (c + 1) % 3], outward[a].normalized, outward[b].normalized, key.Cell, hidden);
        foreach (var c in parts[0].corners)
        {
            piece.lo = Vector3.Min(piece.lo, c.at);
            piece.hi = Vector3.Max(piece.hi, c.at);
        }
        piece.rock = parts[0].Done();
        piece.ground = parts[1].Done();
        return piece;
    }

    public static readonly float[] StonesFrom = { 1.6f, 0.9f, 0f, 0.22f };

    static readonly float[] FeetFrom = { 2.45f, 1.3f, 0.6f, 0.22f };

    static float StonesShown(BrokenCliffs of, int level) => (of.feet ? FeetFrom : StonesFrom)[level];

    public static List<CliffStone> StonesDrawn(BrokenCliffs of, CliffKey key, Vector3[] at, int[] tris)
    {
        var laid = StonesOf(of, key, StonesShown(of, key.level));
        if (key.level == CliffKey.Finest) laid.AddRange(GravelOf(of, key, at, tris));
        float least = of.shut && !of.feet && key.level == CliffKey.Coarsest ? WornStonesAfar : StonesShown(of, key.level);
        laid.RemoveAll(s => s.size < least);
        return laid;
    }

    public static List<CliffStone> StonesOf(BrokenCliffs of, CliffKey key, float least = 0f)
    {
        var lo = key.Lo;
        float size = key.Size;
        var laid = CliffStones.Near(of, lo.x, lo.z, lo.x + size, lo.z + size, least);
        laid.RemoveAll(s => s.at.y < lo.y || s.at.y >= lo.y + size);
        return laid;
    }

    public static List<CliffStone> GravelOf(BrokenCliffs of, CliffKey key, Vector3[] at, int[] tris)
    {
        var skin = new SkinBed();
        skin.Add(at, tris);
        Vector3 lo = key.Lo, hi = lo + Vector3.one * key.Size;
        return CliffStones.Gravel(of, lo.x, lo.z, hi.x, hi.z, lo.y, hi.y, skin);
    }

    static Color32 Shared(Vector3 way, float share)
    {
        var packed = Packed(way);
        packed.a = (byte)Mathf.RoundToInt(255f * share);
        return packed;
    }

    public static Color32 Packed(Vector3 way) => new((byte)Mathf.RoundToInt(way.x * 127.5f + 127.5f), (byte)Mathf.RoundToInt(way.y * 127.5f + 127.5f), (byte)Mathf.RoundToInt(way.z * 127.5f + 127.5f), 255);

    static readonly (float past, float deep)[] Hung = { (1.9f, 1.1f), (1.4f, 1.6f), (0.8f, 1.9f), (0.3f, 2f), (0f, 1f), (0f, 0.5f) };

    const int Asked = 5;
    const float Within = 0.9f;

    static readonly float[] Sunk = { 3.4f, 2.4f, 1.5f };

    public static Part Core(BrokenCliffs of, CliffKey key)
    {
        var (at, tris) = Underfoot(of, key);
        return Core(of, at, tris);
    }

    public static Part Core(BrokenCliffs of, Vector3[] at, int[] tris)
    {
        var way = new Vector3[at.Length];
        for (int t = 0; t < tris.Length; t += 3)
        {
            var n = Vector3.Cross(at[tris[t + 1]] - at[tris[t]], at[tris[t + 2]] - at[tris[t]]);
            for (int c = 0; c < 3; c++) way[tris[t + c]] += n;
        }
        var seen = new BrokenCliffs.Seen();
        bool Whole(Vector3 p) => of.At(p, seen, out _) != RockSide.Air;
        bool WellInside(Vector3 a, Vector3 b, Vector3 c)
        {
            var outward = Vector3.Cross(b - a, c - a).normalized;
            for (int i = 0; i <= Asked; i++)
                for (int j = 0; j <= Asked - i; j++)
                {
                    var p = (a * i + b * j + c * (Asked - i - j)) / Asked;
                    if (!Whole(p + outward * Within) || !Whole(p - outward * Within)) return false;
                }
            return true;
        }
        var corners = new Corner[at.Length];
        var sunk = new bool[at.Length];
        for (int v = 0; v < at.Length; v++)
        {
            var n = way[v].normalized;
            corners[v] = new Corner { at = at[v], way = Packed(n), look = new Color32(0, 0, CliffPiece.Rock, 0) };
            foreach (float deep in Sunk)
            {
                if (!Whole(at[v] - n * deep) || !Whole(at[v] - n * (deep * 0.6f))) continue;
                corners[v].at = at[v] - n * deep;
                sunk[v] = true;
                break;
            }
        }
        var kept = new List<int>(tris.Length);
        for (int t = 0; t < tris.Length; t += 3)
        {
            int i = tris[t], j = tris[t + 1], k = tris[t + 2];
            if (!sunk[i] || !sunk[j] || !sunk[k]) continue;
            Vector3 a = corners[i].at, b = corners[j].at, c = corners[k].at;
            if (!Whole((a + b + c) / 3f) || !Whole((a + b) * 0.5f) || !Whole((b + c) * 0.5f) || !Whole((c + a) * 0.5f)) continue;
            if (of.Faced && !WellInside(a, b, c)) continue;
            kept.Add(i);
            kept.Add(j);
            kept.Add(k);
        }
        return new Part { corners = corners, tris = kept.ToArray(), curtain = kept.Count };
    }

    const byte AloneLies = 215, AloneTone = 128;

    public static Part StoneAlone(int shape, bool fresh)
    {
        var (points, faces) = CliffSolid.Shape(shape);
        var corners = new Corner[faces.Length];
        var tris = new int[faces.Length];
        for (int k = 0; k < faces.Length; k++)
        {
            int f = k - k % 3;
            var way = Vector3.Cross(points[faces[f + 1]] - points[faces[f]], points[faces[f + 2]] - points[faces[f]]).normalized;
            corners[k] = new Corner { at = points[faces[k]], way = Packed(way), look = new Color32((byte)(fresh ? 255 : 0), AloneTone, Rock, AloneLies) };
            tris[k] = k;
        }
        return new Part { corners = corners, tris = tris, curtain = tris.Length };
    }

    sealed partial class Making
    {
        public readonly List<Corner> corners = new();
        public readonly List<int> tris = new();
        readonly Dictionary<int, int> under = new();
        public int curtain;

        int Under(BrokenCliffs of, BrokenCliffs.Seen seen, int k, Vector3 outward, float cell, bool hidden)
        {
            if (under.TryGetValue(k, out int known)) return known;
            var c = corners[k];
            var way = WayOf(k);
            var to = c.at - way * ((hidden ? 0.15f : 0.3f) * cell);
            foreach (var (past, deep) in Hung)
            {
                var end = c.at + outward * (past * cell) - way * (deep * cell);
                if (of.At(end, seen, out _) == RockSide.Air) continue;
                if (hidden && (NearAir(Vector3.Lerp(c.at, end, 0.5f)) || NearAir(end))) continue;
                to = end;
                break;
            }
            c.at = to;
            bool NearAir(Vector3 p)
            {
                float round = 0.6f * cell;
                return Open(p + Vector3.right * round) || Open(p - Vector3.right * round) || Open(p + Vector3.forward * round) || Open(p - Vector3.forward * round);
            }
            bool Open(Vector3 p) => of.At(p, seen, out _) == RockSide.Air;
            corners.Add(c);
            return under[k] = corners.Count - 1;
        }

        public void Hang(BrokenCliffs of, BrokenCliffs.Seen seen, int a, int b, Vector3 pastA, Vector3 pastB, float cell, bool hidden)
        {
            int c = Under(of, seen, a, pastA, cell, hidden), d = Under(of, seen, b, pastB, cell, hidden);
            var toward = WayOf(a) + WayOf(b) + pastA + pastB;
            Outward(b, a, c, toward);
            Outward(b, c, d, toward);
        }

        Vector3 WayOf(int k) => new Vector3(corners[k].way.r - 127.5f, corners[k].way.g - 127.5f, corners[k].way.b - 127.5f).normalized;

        void Outward(int a, int b, int c, Vector3 toward)
        {
            bool turned = Vector3.Dot(Vector3.Cross(corners[b].at - corners[a].at, corners[c].at - corners[a].at), toward) < 0f;
            tris.Add(a);
            tris.Add(turned ? c : b);
            tris.Add(turned ? b : c);
        }

        public void Lay(CliffStone stone, CliffBlocks block, CliffOpen open, CliffOpen.Eye eye, bool blunt)
        {
            var (points, faces) = block == null ? CliffSolid.Shape(stone.shape) : (block.at, block.tris);
            var turned = block?.ways ?? new Vector3[points.Length];
            for (int k = 0; k < faces.Length && block == null; k += 3)
                turned[faces[k]] = turned[faces[k + 1]] = turned[faces[k + 2]] = Vector3.Cross(points[faces[k + 1]] - points[faces[k]], points[faces[k + 2]] - points[faces[k]]).normalized;
            int first = corners.Count;
            byte tone = (byte)(Seeded.Unit(stone.shape, Mathf.FloorToInt(stone.at.x * 8f), Mathf.FloorToInt(stone.at.z * 8f), StoneTone) * 255f), lies = (byte)(255f * open.At(stone.at, Vector3.up, eye));
            for (int v = 0; v < points.Length; v++)
            {
                var n = turned[v];
                if (blunt) n = (n + points[v].normalized).normalized;
                var way = stone.right * n.x + stone.up * n.y + stone.ahead * n.z;
                corners.Add(new Corner { at = stone.Place(points[v]), way = Packed(way), look = new Color32((byte)(stone.fresh ? 255 : 0), tone, block == null ? Rock : Block, (byte)(lies * (0.75f + 0.25f * way.y))) });
            }
            foreach (int f in faces) tris.Add(first + f);
        }

        const int StoneTone = 16690;

        public Part Done() => new() { corners = corners.ToArray(), tris = tris.ToArray(), curtain = curtain };
    }
}
