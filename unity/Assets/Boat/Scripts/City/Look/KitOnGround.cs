using System.Collections.Generic;
using UnityEngine;

// A building's recipe set on the ground (C51): where a place of it lies from its corner, front and hand (Placed); how high it stands over the ground and the largest gap under it; its foot carried down to the ground in its own stuff, a bone as stacked vertebrae, never a plain plinth (CarryDown); sheared to a slope; and the highest ground under its rooms.
public static class KitOnGround
{
    public const float OnTheGround = 0.05f;

    public static Vector2 Placed(KitRecipe r, Vector3 corner, Vector2 front, bool mirrored, float x, float z)
    {
        var side = new Vector2(front.y, -front.x);
        return new Vector2(corner.x, corner.z) - side * (mirrored ? r.frontage - x : x) - front * z;
    }

    public static float Over(KitRecipe r, Vector3 corner, Vector2 front, bool mirrored, System.Func<Vector2, float> ground)
    {
        float most = 0f;
        foreach (var s in r.near)
        {
            s.Bounds(out var lo, out var hi);
            if (lo.y > OnTheGround) continue;
            for (int i = 0; i < 5; i++)
            {
                float x = i == 4 ? (lo.x + hi.x) * 0.5f : (i & 1) == 0 ? lo.x : hi.x, z = i == 4 ? (lo.z + hi.z) * 0.5f : (i & 2) == 0 ? lo.z : hi.z;
                most = Mathf.Max(most, corner.y + lo.y - ground(Placed(r, corner, front, mirrored, x, z)));
            }
        }
        return most;
    }

    public const float PileThick = 0.5f, PileHigh = 0.6f;

    static bool IsPile(Vector3 lo, Vector3 hi) => hi.x - lo.x <= PileThick && hi.z - lo.z <= PileThick && hi.y - lo.y >= PileHigh;

    public const float FloorWide = 2.5f, FloorThin = 0.6f;

    static bool IsFloor(Vector3 lo, Vector3 hi) => hi.x - lo.x >= FloorWide && hi.z - lo.z >= FloorWide && hi.y - lo.y <= FloorThin;

    public const float CarriedUnder = 0.3f, CarriedFrom = 0.004f;
    public const int CarriedCourses = 4;
    const float CarriedLeast = 0.5f;
    public const string Threshold = "kit.opening";

    public static int CarryDown(KitRecipe r, Vector3 corner, Vector2 front, bool mirrored, System.Func<Vector2, float> ground, bool pilesOnly = false, string footing = null)
    {
        var under = new List<KitSolid>();
        foreach (var s in r.near)
        {
            s.Bounds(out var lo, out var hi);
            if (lo.y > OnTheGround || pilesOnly && !IsPile(lo, hi)) continue;
            float low = float.MaxValue;
            for (int i = 0; i < 5; i++)
            {
                float x = i == 4 ? (lo.x + hi.x) * 0.5f : (i & 1) == 0 ? lo.x : hi.x, z = i == 4 ? (lo.z + hi.z) * 0.5f : (i & 2) == 0 ? lo.z : hi.z;
                low = Mathf.Min(low, ground(Placed(r, corner, front, mirrored, x, z)));
            }
            float drop = corner.y + lo.y - low;
            if (drop < CarriedFrom) continue;
            float from = lo.y - drop - CarriedUnder, to = lo.y;
            var size = new Vector3(hi.x - lo.x, 0f, hi.z - lo.z);
            var mid = new Vector3((lo.x + hi.x) * 0.5f, 0f, (lo.z + hi.z) * 0.5f);
            bool round = s.shape == SolidShape.Round || s.shape == SolidShape.Smooth || s.shape == SolidShape.Cone || s.shape == SolidShape.RoundThatch || s.shape == SolidShape.Dome;
            var bone = KitMesh.BoneOf(s.look);
            if (s.look == Threshold)
            {
                under.Add(new KitSolid(SolidShape.Box, CityBlocks.CarriedLook, s.part, new Vector3(mid.x, (from + to) * 0.5f, mid.z), new Vector3(size.x, to - from, size.z), Quaternion.identity, 0, 0f, BoneForm.AlongX));
                continue;
            }
            if (bone != KitMesh.Bone.None)
            {
                int n = Mathf.Clamp(Mathf.CeilToInt((to - from) / Mathf.Max(CarriedLeast, Mathf.Min(size.x, size.z))), 1, CarriedCourses);
                float each = (to - from) / n;
                for (int k = 0; k < n; k++)
                    under.Add(new KitSolid(SolidShape.Box, CityBlocks.CarriedLook, s.part, new Vector3(mid.x, to - each * (k + 0.5f), mid.z), new Vector3(size.x, each, size.z), Quaternion.identity, 0, 0f, BoneForm.AlongY));
                continue;
            }
            under.Add(new KitSolid(round ? SolidShape.Round : SolidShape.Box, footing != null && !round && IsFloor(lo, hi) ? footing : s.look, s.part, new Vector3(mid.x, (from + to) * 0.5f, mid.z), new Vector3(size.x, to - from, size.z), Quaternion.identity, 0, 0f, round ? BoneForm.Plain : BoneForm.InTheGround));
        }
        r.near.AddRange(under);
        return under.Count;
    }

    public static void Sheared(KitRecipe r, float fall)
    {
        foreach (var list in new[] { r.near, r.inside })
            for (int i = 0; i < list.Count; i++)
            {
                var s = list[i];
                list[i] = new KitSolid(s.shape, s.look, s.part, s.at - Vector3.up * (s.at.z * fall), s.size, s.turn, s.tris, s.course, s.bone);
            }
    }

    public static float Gap(KitRecipe r, Vector3 corner, Vector2 front, bool mirrored, System.Func<Vector2, float> ground)
    {
        var los = new List<Vector3>();
        var his = new List<Vector3>();
        var below = new List<int>();
        foreach (var s in r.near)
        {
            s.Bounds(out var lo, out var hi);
            if (lo.y < -OnTheGround) below.Add(los.Count);
            los.Add(lo);
            his.Add(hi);
        }
        float most = 0f;
        for (int j = 0; j < los.Count; j++)
        {
            var lo = los[j];
            var hi = his[j];
            if (lo.y > OnTheGround || lo.y < -OnTheGround) continue;
            for (int i = 0; i < 5; i++)
            {
                float x = i == 4 ? (lo.x + hi.x) * 0.5f : (i & 1) == 0 ? lo.x : hi.x, z = i == 4 ? (lo.z + hi.z) * 0.5f : (i & 2) == 0 ? lo.z : hi.z;
                float bottom = lo.y, was;
                do
                {
                    was = bottom;
                    foreach (int u in below)
                        if (los[u].y < bottom && his[u].y >= bottom - 0.01f && x >= los[u].x - 0.01f && x <= his[u].x + 0.01f && z >= los[u].z - 0.01f && z <= his[u].z + 0.01f) bottom = los[u].y;
                } while (bottom < was);
                most = Mathf.Max(most, corner.y + bottom - ground(Placed(r, corner, front, mirrored, x, z)));
            }
        }
        return most;
    }

    public static float HighOf(KitRecipe r)
    {
        float high = 0f;
        foreach (var b in r.block) high = Mathf.Max(high, b.at.y + b.size.y * 0.5f);
        return high;
    }

    public const float OverRoom = 0.02f, GroundEvery = 0.5f;

    static IEnumerable<Vector2> Over(KitRoom q)
    {
        for (float x = q.lo.x; ; x += GroundEvery)
        {
            float cx = Mathf.Min(x, q.hi.x);
            for (float z = q.lo.z; ; z += GroundEvery)
            {
                float cz = Mathf.Min(z, q.hi.z);
                yield return new Vector2(cx, cz);
                if (cz >= q.hi.z) break;
            }
            if (cx >= q.hi.x) break;
        }
    }

    public static float RoomGround(KitRecipe r, Vector3 corner, Vector2 front, bool mirrored, System.Func<Vector2, float> ground)
    {
        float most = float.MinValue;
        foreach (var q in r.rooms)
            foreach (var at in Over(q)) most = Mathf.Max(most, ground(Placed(r, corner, front, mirrored, at.x, at.y)));
        foreach (var t in r.thresholds)
        {
            var inside = new KitRoom(new Vector3(t.lo.x, t.lo.y, Mathf.Max(t.lo.z, t.Face)), t.hi, true);
            foreach (var at in Over(inside)) most = Mathf.Max(most, ground(Placed(r, corner, front, mirrored, at.x, at.y)));
        }
        return most;
    }
}
