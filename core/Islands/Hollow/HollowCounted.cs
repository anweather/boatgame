using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// What the kept hollow costs, counted as it is drawn (HollowLaid's distances and draws): in all, its memory on the graphics card, and what is in sight from an eye.
public static class HollowCounted
{
    public const int KitCorner = 40, RockCorner = 36, Half = 38;

    public struct Seen
    {
        public long rock, town, small, mirrored;
        public int draws, mirroredDraws;

        public long Triangles => rock + town + small + mirrored;
        public int Draws => draws + mirroredDraws;
    }

    public static string Whole(HollowKept k)
    {
        long rock = k.rock.Sum(p => p.near.tris.Length / 3L), far = k.rock.Sum(p => p.far.tris.Length / 3L), bed = k.rock.Sum(p => p.bed.tris.Length / 3L);
        long near = k.cells.Sum(c => c.town.near.Sum(l => (long)l.shape.Triangles)), rooms = k.cells.Sum(c => c.town.rooms.Sum(l => (long)l.shape.Triangles)), plain = k.cells.Sum(c => c.town.plain?.shape.Triangles ?? 0L), glows = k.cells.Sum(c => c.town.Of(TownPart.Glows).Sum(s => (long)s.Triangles)), solid = k.cells.Sum(c => c.town.solidTriangles.Length / 3L);
        return FormattableString.Invariant($"thousands of triangles: rock {rock / 1000}, from far {far / 1000}, under the lake {bed / 1000}; town {near / 1000}, its small things {rooms / 1000}, what glows {glows / 1000}, from far {plain / 1000}, stood on {solid / 1000}; {k.rock.Count} cubes of rock, {k.cells.Count} cells; on the graphics card {Bytes(k) / 1e6:0} MB, for standing {Solid(k) / 1e6:0} MB before cooking");
    }

    public const float SeenFrom = 20f / 255f, Stone = 0.3f, HalfTurned = 0.5f;

    public static float Shown(DarkBox box, Vector3 foot)
    {
        Laid eye = box.At(foot + Vector3.up * 1.62f), ground = box.At(foot + Vector3.up * 0.8f);
        float opens = EyeOpens.Wanted(1f, eye.sky, LaidLight.Bright(eye.Lamps) / 3f * HollowLaying.LampsWeigh, HollowLaying.EyeOpensTo);
        return Mathf.Pow(EyeOpens.Sunk(ground.Lamps.x * HalfTurned * Stone * opens, HollowLaying.Blackness), 1f / 2.2f);
    }

    public static (int metres, int dark, string darkest) Walked(HollowKept k)
    {
        int metres = 0, dark = 0;
        var worst = new Dictionary<string, int>();
        foreach (var way in HollowPlan.Ways)
            for (int i = 1; i < way.at.Length; i++)
            {
                int many = Mathf.Max(1, Mathf.RoundToInt((way.at[i] - way.at[i - 1]).magnitude));
                for (int m = 0; m < many; m++)
                {
                    metres++;
                    if (Shown(k.box, Vector3.Lerp(way.at[i - 1], way.at[i], (m + 0.5f) / many)) >= SeenFrom) continue;
                    dark++;
                    worst[way.name] = worst.GetValueOrDefault(way.name) + 1;
                }
            }
        return (metres, dark, string.Join(", ", worst.OrderByDescending(w => w.Value).Take(5).Select(w => $"{w.Key} {w.Value}")));
    }

    public static long Bytes(HollowKept k) => k.rock.Sum(p => (p.near.at.Length + p.far.at.Length) * (long)RockCorner + (p.near.tris.Length + p.far.tris.Length) * 2L) + k.cells.Sum(c => Lots(c).Sum(l => l.shape.vertices.Count * (long)KitCorner + l.shape.triangles.Count * (l.shape.vertices.Count > 65000 ? 4L : 2L))) + (k.box?.Count ?? 0) * (long)DarkBox.BytesACell;

    public static long Solid(HollowKept k) => k.rock.Sum(p => (p.near.at.Length + p.bed.at.Length) * 12L + (p.near.tris.Length + p.bed.tris.Length) * 2L) + k.cells.Sum(c => c.town.solid.Length * 12L + c.town.solidTriangles.Length * 4L);

    static IEnumerable<TownLot> Lots(HollowCell c) => c.town.near.Concat(c.town.rooms).Concat(c.town.plain != null ? new[] { c.town.plain } : Array.Empty<TownLot>());

    public static bool InSight(Vector3 middle, float round, Vector3 eye, Quaternion turn, float high, float aspect)
    {
        var p = Quaternion.Inverse(turn) * (middle - eye);
        float t = Mathf.Tan(high * 0.5f * Mathf.Deg2Rad), w = t * aspect;
        if (p.z < -round) return false;
        return Mathf.Abs(p.x) - round * Mathf.Sqrt(1f + w * w) < Mathf.Max(0f, p.z) * w && Mathf.Abs(p.y) - round * Mathf.Sqrt(1f + t * t) < Mathf.Max(0f, p.z) * t;
    }

    public static Seen From(HollowKept k, Vector3 eye, Vector3 look, float high = 60f, float aspect = 16f / 9f, bool opened = false, bool low = false)
    {
        var s = new Seen();
        var turn = Quaternion.LookRotation(look);
        bool lake = opened || k.lake == null || k.lake.From(eye);
        void Rock(HollowRockPiece p, Vector3 foot, bool under)
        {
            float half = HollowRock.Cube * 0.5f;
            if (!InSight(foot, half * 1.5f, eye, turn, high, aspect)) return;
            bool near = !under && Away(foot, half, half, eye) < StandIns.To(HollowLaying.RockNearTo, low);
            var part = near ? p.near : p.far;
            if (part.Empty) return;
            if (under) (s.mirrored, s.mirroredDraws) = (s.mirrored + part.tris.Length / 3, s.mirroredDraws + 1);
            else (s.rock, s.draws) = (s.rock + part.tris.Length / 3, s.draws + 1);
        }
        void Town(HollowCell c, Vector3 foot, bool under)
        {
            if (!InSight(foot, 24f, eye, turn, high, aspect)) return;
            float away = Away(foot, HollowMade.Cell * 0.5f, HollowMade.Floors * 0.5f, eye);
            if (under || away >= StandIns.To(HollowLaying.NearTo, low))
            {
                var glows = c.town.Of(TownPart.FarGlows);
                long all = (c.town.plain?.shape.Triangles ?? 0) + glows.Sum(g => g.Triangles);
                int draws = (c.town.plain != null ? 1 : 0) + glows.Count;
                if (under) (s.mirrored, s.mirroredDraws) = (s.mirrored + all, s.mirroredDraws + draws);
                else (s.town, s.draws) = (s.town + all, s.draws + draws);
                return;
            }
            s.town += c.town.near.Sum(l => l.shape.Triangles) + c.town.Of(TownPart.Glows).Sum(g => g.Triangles);
            s.draws += c.town.near.Length + c.town.Of(TownPart.Glows).Count;
            if (away >= StandIns.Till(HollowLaying.SmallTo, low, true, true)) return;
            s.small += c.town.rooms.Sum(l => l.shape.Triangles);
            s.draws += c.town.rooms.Length;
        }
        foreach (var p in k.rock)
        {
            Rock(p, p.foot, false);
            if (lake && p.foot.y > 0f) Rock(p, new Vector3(p.foot.x, -p.foot.y, p.foot.z), true);
        }
        foreach (var c in k.cells)
        {
            Town(c, c.town.foot, false);
            if (lake && c.town.foot.y > 0f) Town(c, new Vector3(c.town.foot.x, -c.town.foot.y, c.town.foot.z), true);
        }
        return s;
    }

    static float Away(Vector3 foot, float half, float high, Vector3 eye) => (foot - eye).magnitude;
}
