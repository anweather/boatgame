using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The stilt quarter's watch and its long houses (StiltTownKit).
public static class StiltTownHalls
{
    const string Mangrove = StiltParts.Mangrove, Black = StiltParts.Black, Nipa = StiltParts.Nipa, Mud = StiltParts.Mud, Shell = StiltParts.Shell, Tannin = StiltParts.Tannin, Mat = StiltParts.Mat, Grey = StiltParts.GreyPole, Pale = StiltParts.Pale;

    static float U(int seed, int k, int salt) => StiltParts.U(seed, k, salt);

    internal static void WatchOf(KitRecipe r, SettlementBuilding h, Func<Vector2, float> below, float sea)
    {
        int seed = h.seed;
        float w = h.wide, d = h.deep, mid = w * 0.5f, cz = d * 0.5f + 0.2f, up = StiltTownKit.WatchUp, half = 2.05f;
        StiltParts.Under(r, 0.1f, 0.05f, w - 0.1f, d - 0.05f, 0f, below, sea, seed, 2.5f, 0.24f, false, 0.3f);
        StiltParts.Deck(r, 0f, 0f, w, d, 0f, true, seed, 0.3f);
        WatchLegs(r, h, below, sea, mid, cz, up);
        WatchFloor(r, mid, cz, up, half, seed);
        WatchStairs(r, mid, cz, up, seed);
        WatchRails(r, mid, cz, up, half, seed);
        var (eaves, rise) = WatchRoof(r, h, mid, cz, up, half);
        ShellBell(r, mid, cz, up);
        r.Begin(KitPart.Plank, Pale);
        StiltParts.Slat(r, Pale, new Vector3(mid - 1.6f, up + 0.46f, cz + 1.65f), new Vector3(mid + 0.4f, up + 0.46f, cz + 1.65f), 0.4f, 0.07f, Vector3.up);
        StiltParts.Bar(r, Mangrove, new Vector3(mid - 0.6f, up, cz + 1.65f), new Vector3(mid - 0.6f, up + 0.44f, cz + 1.65f), 0.3f);
        StiltParts.Lamp(r, new Vector3(mid - 1.7f, 2.9f, 0.3f), 0.5f, seed + 1);
        StiltParts.Bar(r, Mangrove, new Vector3(mid - 2.3f, 2.9f, 0.45f), new Vector3(mid - 1.6f, 2.95f, 0.28f), 0.08f);
        StiltTownKit.Entered(r, mid, 1.6f, 2.1f, 0f, new Vector3(mid - 0.7f, 0f, 0.3f), new Vector3(mid + 0.5f, 2.1f, 1.2f), false);
        r.Block(SolidShape.Pyramid, Nipa, new Vector3(mid - 2.8f, eaves - 0.3f, cz - 2.8f), new Vector3(mid + 2.8f, eaves + rise, cz + 2.8f));
        r.Block(SolidShape.Box, Mangrove, new Vector3(mid - 1.9f, up - 0.2f, cz - 1.9f), new Vector3(mid + 1.9f, up + 1f, cz + 1.9f));
    }

    static void WatchLegs(KitRecipe r, SettlementBuilding h, Func<Vector2, float> below, float sea, float mid, float cz, float up)
    {
        int seed = h.seed;
        float w = h.wide, d = h.deep;
        r.Begin(KitPart.Post, Mangrove);
        foreach (float sx in new[] { -1f, 1f })
            foreach (float sz in new[] { -1f, 1f })
            {
                Vector3 foot = new(mid + sx * (w * 0.5f - 0.2f), 0f, cz + sz * (d * 0.5f - 0.45f)), head = new(mid + sx * 1.6f, up + 2.3f, cz + sz * 1.6f);
                StiltParts.Stilt(r, foot + (foot - head) * 0.24f + Vector3.up * (below(new Vector2(foot.x, foot.z)) - (foot.y + (foot - head).y * 0.24f) - 0.4f), foot, 0.36f, sea, seed + (int)(sx + 2f * sz), true);
                StiltParts.Bar(r, Mangrove, foot, head, 0.32f);
                foreach (float y in new[] { 1.9f, 2.3f, 2.7f }) r.Add(SolidShape.Round, y == 2.3f ? Tannin : Shell, Vector3.Lerp(foot, head, y / (up + 2.3f)), new Vector3(0.44f, 0.24f, 0.44f), Quaternion.identity);
            }
        for (int k = 0; k < 4; k++)
        {
            float a = (90f * k + 45f) * Mathf.Deg2Rad, b = a + Mathf.PI * 0.5f;
            foreach (float y in new[] { 3.5f, up - 0.35f })
            {
                float o = Mathf.Lerp(w * 0.5f - 0.2f, 1.6f, y / (up + 2.3f)) * 1.41f;
                StiltParts.Bar(r, Mangrove, new Vector3(mid + Mathf.Cos(a) * o, y, cz + Mathf.Sin(a) * o), new Vector3(mid + Mathf.Cos(b) * o, y, cz + Mathf.Sin(b) * o), 0.16f);
            }
        }
    }

    static void WatchFloor(KitRecipe r, float mid, float cz, float up, float half, int seed)
    {
        r.Begin(KitPart.Decking, Black);
        for (int k = 0; k < 14; k++)
        {
            float z = cz - half + (k + 0.5f) * half * 2f / 14f;
            bool well = z < cz + 0.75f;
            r.Box(StiltParts.BoardLook(seed, k, 0.35f), new Vector3(mid - half, up - StiltParts.Board, z - 0.14f), new Vector3(well ? mid + 0.55f : mid + half, up, z + 0.14f));
        }
    }

    static void WatchStairs(KitRecipe r, float mid, float cz, float up, int seed)
    {
        void Flight(float x, float za, float zb, float ya, float yb, int n)
        {
            r.Begin(KitPart.Stair, Black);
            for (int k = 1; k <= n; k++)
            {
                float t = k / (float)n;
                r.Box(StiltParts.BoardLook(seed, k + 40, 0.5f), new Vector3(x - 0.42f, Mathf.Lerp(ya, yb, t) - 0.06f, Mathf.Lerp(za, zb, t) - 0.15f), new Vector3(x + 0.42f, Mathf.Lerp(ya, yb, t), Mathf.Lerp(za, zb, t) + 0.13f));
            }
            foreach (float s in new[] { -0.46f, 0.46f })
            {
                StiltParts.Slat(r, Mangrove, new Vector3(x + s, ya - 0.05f, za), new Vector3(x + s, yb - 0.05f, zb), 0.07f, 0.22f, Vector3.right);
                StiltParts.Bar(r, Grey, new Vector3(x + s, ya + 0.95f, za), new Vector3(x + s, yb + 0.95f, zb), 0.06f);
            }
        }
        float turn = up * 0.5f, back = cz + 1.75f;
        Flight(mid + 0.1f, cz - 1.45f, back - 0.55f, 0f, turn, 19);
        r.Box(Black, new Vector3(mid - 0.45f, turn - 0.12f, back - 0.5f), new Vector3(mid + 1.75f, turn, back + 0.55f));
        StiltParts.Rail(r, new Vector3(mid - 0.45f, turn, back + 0.5f), new Vector3(mid + 1.75f, turn, back + 0.5f), 0.95f, seed);
        Flight(mid + 1.15f, back - 0.5f, cz - 1.55f, turn, up, 19);
    }

    static void WatchRails(KitRecipe r, float mid, float cz, float up, float half, int seed)
    {
        foreach (var (x0, z0, x1, z1) in new[] { (-half, -half, -half, half), (-half, half, half, half), (-half, -half, half, -half), (half, 0.8f, half, half), (half, -half, half, 0.8f), (0.58f, -0.9f, 0.58f, 0.75f) })
            StiltParts.Rail(r, new Vector3(mid + x0, up, cz + z0), new Vector3(mid + x1, up, cz + z1), 1f, seed);
        foreach (float s in new[] { -1f, 1f })
        {
            r.Begin(KitPart.Panel, Mat);
            r.Box(Mat, new Vector3(mid + s * half - 0.03f, up + 0.1f, cz - half), new Vector3(mid + s * half + 0.03f, up + 0.86f, cz + half));
            r.Box(Mat, new Vector3(mid - half, up + 0.1f, cz + s * half - 0.03f), new Vector3(mid + half, up + 0.86f, cz + s * half + 0.03f));
        }
    }

    static (float eaves, float rise) WatchRoof(KitRecipe r, SettlementBuilding h, float mid, float cz, float up, float half)
    {
        int seed = h.seed;
        float eaves = up + 2.3f, rise = h.floor + h.eaves + h.rise - h.floor - eaves + 0.4f;
        StiltParts.Hat(r, new Vector3(mid, eaves - 0.3f, cz), v => (3f * Mathf.Pow(1f - 0.96f * v, 1.35f), rise * (0.5f * v + 0.5f * v * v)), 16, 0.35f, seed, 0.3f, 0.46f, 0.8f, true, 90);
        var tip = new Vector3(mid, eaves + rise, cz);
        KitParts.Post(r, Mangrove, tip - Vector3.up * 0.3f, 1.2f, 0.1f);
        StiltParts.Pennant(r, tip, 2.2f, new Vector2(0.95f, 0.3f), CityLooks.Madder, seed);
        StiltParts.Bar(r, Mangrove, new Vector3(mid - 1.4f, eaves - 0.35f, cz + half), new Vector3(mid - 1.4f, eaves - 0.2f, cz + half + 1.7f), 0.14f);
        StiltParts.Lamp(r, new Vector3(mid - 1.4f, eaves - 0.2f, cz + half + 1.55f), 0.9f, seed);
        r.Glow(SolidShape.Round, CityLooks.Glow, new Vector3(mid - 1.4f, eaves - 0.98f, cz + half + 1.55f), new Vector3(0.5f, 0.6f, 0.5f), Quaternion.identity);
        return (eaves, rise);
    }

    static void ShellBell(KitRecipe r, float mid, float cz, float up)
    {
        var bell = new Vector3(mid - 1.3f, up + 1.75f, cz - 1.2f);
        StiltParts.Bar(r, CityLooks.Rope, bell + Vector3.up * 0.5f, bell, 0.04f);
        r.Handled(HandWords.ShellBell, () => r.Add(SolidShape.Cone, Shell, bell - Vector3.up * 0.28f, new Vector3(0.62f, 0.62f, 0.62f), Quaternion.identity));
        StiltParts.Bar(r, Mangrove, bell - Vector3.up * 0.3f, bell - Vector3.up * 0.78f, 0.07f);
    }

    internal static void LongOf(KitRecipe r, SettlementBuilding h, Func<Vector2, float> below, float sea)
    {
        int seed = h.seed;
        float w = h.wide, d = h.deep, zf = 1.75f, x0 = 0.35f, x1 = w - 0.35f, zb = d - 0.8f, top = h.eaves, bay = (x1 - x0) / 3f, mid = w * 0.5f;
        StiltParts.Under(r, 0.05f, 0.05f, w - 0.05f, d - 0.05f, 0f, below, sea, seed, 2.4f, 0.22f, false, 0.5f);
        StiltParts.Deck(r, 0f, 0f, w, d, 0f, true, seed, 0.4f);
        StiltParts.Slat(r, Black, new Vector3(0f, -0.2f, 0.04f), new Vector3(w, -0.2f, 0.04f), 0.08f, 0.24f, Vector3.forward);
        var entry = new StiltParts.Hole(mid, 0f, 1.05f, StiltTownKit.Head);
        var front = new List<StiltParts.Hole> { entry };
        for (int b = 0; b < 3; b += 2)
        {
            float c = x0 + bay * (b + 0.5f), o = b == 0 ? 0.75f : -0.75f;
            front.Add(new StiltParts.Hole(c + o, 0.03f, 0.95f, StiltTownKit.Head - 0.05f));
            front.Add(new StiltParts.Hole(c - o, 0.85f, 0.95f, 0.8f));
        }
        StiltParts.Daubed(r, true, x0, x1, zf, -1, 0f, top, Mud, 0f, front, seed);
        foreach (var p in front) StiltParts.Framed(r, true, zf, -1, p, p.y > 0.3f, 20f + 30f * U(seed, (int)(p.x * 7f), 7241), seed);
        foreach (var p in front)
            if (p.y > 0f && p.y < 0.3f) StiltParts.Slat(r, p.x < mid ? Tannin : CityLooks.OldLimewash, new Vector3(p.Middle, p.high, zf - 0.12f), new Vector3(p.Middle, 0.2f, zf - 0.17f), 0.92f, 0.03f, Vector3.back);
        var back = new List<StiltParts.Hole> { new(x0 + bay * 0.5f, 0.9f, 0.9f, 0.8f), new(x1 - bay * 0.5f, 0.9f, 0.9f, 0.8f) };
        StiltParts.Daubed(r, true, x0, x1, zb, 1, 0f, top, Mud, 0f, back, seed + 1);
        for (int s = 0; s < 2; s++) StiltParts.Daubed(r, false, zf, zb, s == 0 ? x0 : x1, s == 0 ? -1 : 1, 0f, top, Mud, 0f, new List<StiltParts.Hole> { new((zf + zb) * 0.5f, 0.9f, 0.95f, 0.8f) }, seed + 2 + s);
        LongEnds(r, h, zf, x0, x1, zb);
        LongFrame(r, h, zf, x0, zb, bay);
        LongRoofs(r, h, zf, x0, zb, bay);
        AtTheLongFront(r, h, below, sea, zf, x0, x1, bay);
        r.Within = true;
        r.Box(CityLooks.OldPlank, new Vector3(x0 + 0.07f, 0f, zf + 0.07f), new Vector3(x1 - 0.07f, 0.015f, zb - 0.07f));
        r.Within = false;
        float body = KitRecipe.Body + 0.12f;
        StiltTownKit.Entered(r, mid, 1.05f, StiltTownKit.Head, zf - 0.07f, new Vector3(x0 + body, 0f, zf + 0.12f + body), new Vector3(x1 - body, StiltTownKit.Head, zb - body), true);
        TimberParts.Hang(r, CityLooks.WornPlank, mid, zf + 0.08f + TimberParts.LeafThick, 1.05f, StiltTownKit.Head, 0f, zf - 0.07f, 1, false);
        var side = new StiltParts.Hole((zf + zb) * 0.5f, 0.9f, 0.95f, 0.8f);
        var windows = front.Skip(1).Select(o => (StiltRoom.Front, o)).Concat(back.Select(o => (StiltRoom.Back, o))).Append((StiltRoom.Left, side)).Append((StiltRoom.Right, side)).ToList();
        StiltInside.Furnish(r, h, () =>
        {
            StiltInside.Long(r, h, x0, zf, x1, zb, mid, 1.05f, top, windows);
            return StiltInside.Left();
        });
        r.Block(SolidShape.Box, Mud, new Vector3(x0, 0f, zf), new Vector3(x1, top, zb));
        for (int b = 0; b < 3; b++) r.Block(SolidShape.Prism, Nipa, new Vector3(x0 + bay * b - 0.1f, top - 0.2f, 0f), new Vector3(x0 + bay * (b + 1f) + 0.1f, top + h.rise, d));
    }

    static void LongEnds(KitRecipe r, SettlementBuilding h, float zf, float x0, float x1, float zb)
    {
        int seed = h.seed;
        float top = h.eaves;
        for (int s = 0; s < 2; s++)
        {
            float x = s == 0 ? x0 : x1, o = s == 0 ? -1f : 1f, z = (zf + zb) * 0.5f;
            StiltParts.Framed(r, false, x, (int)o, new StiltParts.Hole(z, 0.9f, 0.95f, 0.8f), true, 34f, seed + s);
            StiltParts.Bar(r, Grey, new Vector3(x + o * 0.16f, top - 0.32f, zf + 0.2f), new Vector3(x + o * 0.16f, top - 0.32f, z - 0.75f), 0.07f);
            StiltParts.Netted(r, new Vector3(x + o * 0.17f, top - 0.34f, zf + 0.25f), new Vector3(x + o * 0.17f, top - 0.34f, z - 0.8f), 1.5f, 0.05f, seed + s, 0.3f);
            for (int k = 0; k < 4; k++) StiltParts.Fish(r, new Vector3(x + o * 0.16f, top - 0.3f, z + 0.85f + 0.28f * k), 0.42f, 90f, k % 2 == 0 ? CityLooks.Smoked : CityLooks.Stockfish);
        }
    }

    static void LongFrame(KitRecipe r, SettlementBuilding h, float zf, float x0, float zb, float bay)
    {
        float w = h.wide, d = h.deep, top = h.eaves;
        for (int k = 0; k <= 3; k++)
        {
            float x = x0 + bay * k;
            foreach (float z in new[] { zf, zb }) KitParts.Post(r, Grey, new Vector3(x, 0f, z), top, 0.18f);
            KitParts.Post(r, Grey, new Vector3(x, 0f, 0.18f), top, 0.16f);
            r.Begin(KitPart.Beam, Mangrove);
            StiltParts.Bar(r, Mangrove, new Vector3(x, top, 0f), new Vector3(x, top, d - 0.3f), 0.18f);
        }
        StiltParts.Bar(r, Mangrove, new Vector3(0f, top - 0.02f, 0.18f), new Vector3(w, top - 0.02f, 0.18f), 0.15f);
    }

    static void LongRoofs(KitRecipe r, SettlementBuilding h, float zf, float x0, float zb, float bay)
    {
        int seed = h.seed;
        float d = h.deep, top = h.eaves;
        for (int b = 0; b < 3; b++)
        {
            float a0 = x0 + bay * b, a1 = a0 + bay, rise = h.rise * (b == 1 ? 1.18f : b == 0 ? 0.98f : 0.88f);
            var f = new StiltParts.Roof(true, a0 + 0.1f, a1 - 0.1f, 0.15f, zb, top + 0.06f, rise, 0.1f, 0.35f + (b == 1 ? 0.25f : 0f), 0.5f, 0.24f, b == 1 ? 0.95f : 0.6f, 0.4f);
            StiltParts.Gabled(r, f, seed + b * 13, b == 2 ? 0.45f : 0.78f, true, 0.46f, 1.3f);
            StiltParts.Gable(r, f, zf - 0.02f, top, seed + b, b == 1, b == 1 ? CityLooks.Plait : Mat);
            StiltParts.Gable(r, f, zb + 0.02f, top, seed + b, false);
            StiltParts.Lamp(r, new Vector3(a0 + bay * 0.5f + (b == 1 ? 0.9f : 0f), top, 0.3f), 0.42f, seed + b);
        }
        for (int k = 0; k < 2; k++)
        {
            r.Begin(KitPart.Beam, Pale);
            float x = x0 + bay * (k + 1f);
            StiltParts.Slat(r, Pale, new Vector3(x, top + 0.02f, -0.25f), new Vector3(x, top + 0.12f, d + 0.1f), 0.34f, 0.08f, Vector3.up);
            StiltParts.Jar(r, new Vector3(x, 0f, 0.55f), 0.66f, 0.95f, CityLooks.OldPlank, Black, seed + k);
            StiltParts.Slat(r, Grey, new Vector3(x, top, -0.2f), new Vector3(x, 1f, 0.5f), 0.1f, 0.05f, Vector3.right);
        }
    }

    static void AtTheLongFront(KitRecipe r, SettlementBuilding h, Func<Vector2, float> below, float sea, float zf, float x0, float x1, float bay)
    {
        int seed = h.seed;
        float w = h.wide, d = h.deep;
        StiltParts.Rail(r, new Vector3(0.1f, 0f, 0.12f), new Vector3(x0 + 0.55f, 0f, 0.12f), 0.82f, seed);
        StiltParts.Rail(r, new Vector3(w - 0.9f, 0f, 0.12f), new Vector3(w - 0.1f, 0f, 0.12f), 0.82f, seed);
        StiltParts.Slat(r, Pale, new Vector3(x1 - bay + 0.9f, 0.44f, zf - 0.32f), new Vector3(x1 - bay + 1.75f, 0.44f, zf - 0.32f), 0.38f, 0.07f, Vector3.up);
        StiltParts.Basket(r, new Vector3(x0 + 0.5f, 0f, zf - 0.45f), 0.6f, 0.42f, CityLooks.Smoked, seed);
        StiltParts.Ladder(r, new Vector3(w - 0.9f, 0f, d + 0.02f), new Vector3(w - 0.9f, below(new Vector2(w - 0.9f, d)) - 0.15f, d + 0.5f), 0.62f, sea, seed);
    }
}
