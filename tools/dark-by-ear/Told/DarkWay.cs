using System;
using System.Collections.Generic;
using UnityEngine;

// The way into the hollow as the ear needs it (brief 320): sea cave, dive with one pocket of air, passage beside a stream, crawl, tall crack, a shaft, a dead end, the way down, and the great hall by the numbers of docs/design/cities/hollow (300 m across, 90 m high, a ledge 30 m over a black lake), its far side one smooth white wall that curves about the ledge: ways and rooms joined into one distance, each spot of wall known as what it is. A stand-in until the way in that is drawn (brief 314) hands over its own rock: everything after this file asks only Hollow and Wall.
public static class DarkWay
{
    sealed class Way
    {
        public float ax, ay, az, bx, by, bz, wide, tall, under;
        public bool straight;
        public int wall;
    }

    sealed class Room
    {
        public float x, y, z, rx, ry, rz, floor;
        public int wall;
    }

    public const float Lake = -42f, LedgeFloor = -12f, LedgeEnds = 184f, ShaftBottom = -35f, HallX = 24f, HallY = -12f, HallZ = 303.5f, HallRound = 150f, HallTall = 60f, WhiteFar = 262f, WhiteX = 24f, WhiteY = -10.4f, WhiteZ = 181.5f, Niche = 7f;

    static readonly List<Way> ways = new()
    {
        new Way { ax = 0, ay = 2.4f, az = -30, bx = 0, by = 2.6f, bz = 20, wide = 7, tall = 5, under = 2.2f, wall = CaveWalls.Wet },
        new Way { ax = 0, ay = 1.2f, az = 20, bx = 0, by = 0.6f, bz = 27, wide = 2.6f, tall = 1.8f, under = 1.8f, wall = CaveWalls.Wet },
        new Way { ax = 0.4f, ay = 1f, az = 43.5f, bx = 1.2f, by = 1.6f, bz = 48, wide = 1.5f, tall = 1.7f, under = 1.1f, wall = CaveWalls.Wet },
        new Way { ax = 1.2f, ay = 1.9f, az = 48, bx = 3, by = 2.3f, bz = 58, wide = 1.5f, tall = 2.1f, under = 1.5f, wall = CaveWalls.Wet },
        new Way { ax = 3, ay = 2.3f, az = 58, bx = -2, by = 2.9f, bz = 72, wide = 1.4f, tall = 2f, under = 1.5f, wall = CaveWalls.Wet },
        new Way { ax = -2, ay = 2.05f, az = 72, bx = -2, by = 2.3f, bz = 85, wide = 0.42f, tall = 0.36f, under = 0.3f, wall = CaveWalls.Clay },
        new Way { ax = -2, ay = 12.4f, az = 85.4f, bx = 4, by = 13f, bz = 105, wide = 0.38f, tall = 11f, under = 10.2f, straight = true, wall = CaveWalls.Wet },
        new Way { ax = 8.5f, ay = 4f, az = 112, bx = 8.5f, by = ShaftBottom, bz = 112, wide = 1.7f, tall = 1.7f, under = 99f, wall = CaveWalls.Wet },
        new Way { ax = 4, ay = 4.1f, az = 113, bx = -1, by = 4.3f, bz = 121, wide = 0.8f, tall = 1f, under = 0.9f, wall = CaveWalls.Clay },
        new Way { ax = -1, ay = 4.3f, az = 121, bx = -7, by = 4.3f, bz = 126, wide = 0.9f, tall = 1f, under = 0.9f, wall = CaveWalls.Clay },
        new Way { ax = 11, ay = 4.2f, az = 113, bx = 20, by = 1.4f, bz = 130, wide = 1.5f, tall = 2f, under = 1.4f, wall = CaveWalls.Wet },
        new Way { ax = 20, ay = 1.4f, az = 130, bx = 27, by = -4.6f, bz = 150, wide = 1.6f, tall = 2.1f, under = 1.4f, wall = CaveWalls.Wet },
        new Way { ax = 27, ay = -4.6f, az = 150, bx = 24, by = -10.4f, bz = 180, wide = 2.2f, tall = 2.6f, under = 1.6f, wall = CaveWalls.Wet },
    };

    static readonly List<Room> rooms = new()
    {
        new Room { x = 0, y = 0.1f, z = 34, rx = 1.2f, ry = 0.95f, rz = 1.3f, floor = 0f, wall = CaveWalls.Wet },
        new Room { x = 7.5f, y = 4.6f, z = 110, rx = 5f, ry = 4f, rz = 5f, floor = 2.9f, wall = CaveWalls.Wet },
    };

    public static float Hollow(float x, float y, float z)
    {
        float best = -1e9f;
        foreach (var w in ways) best = Mathf.Max(best, In(w, x, y, z));
        foreach (var r in rooms) best = Mathf.Max(best, In(r, x, y, z));
        if (z > 160f) best = Mathf.Max(best, Hall(x, y, z));
        float rough = Mathf.Min(0.05f, 0.1f * Mathf.Abs(best) + 0.015f);
        if (z > 176f) return best * 0.72f;
        return (best - rough * (Mathf.Sin(5.1f * x + 1.3f) * Mathf.Sin(4.3f * y) + Mathf.Sin(4.7f * z + 2f * y) * 0.6f)) * 0.72f;
    }

    static float Hall(float x, float y, float z)
    {
        float qx = (x - HallX) / HallRound, qy = (y - HallY) / HallTall, qz = (z - HallZ) / HallRound, k = Mathf.Sqrt(qx * qx + qy * qy + qz * qz);
        float gx = qx / HallRound, gy = qy / HallTall, gz = qz / HallRound, g = Mathf.Sqrt(gx * gx + gy * gy + gz * gz);
        float dome = g < 1e-6f ? HallTall : (1f - k) * k / g;
        if (k < 0.5f) dome = (1f - k) * HallTall;
        float folds = 1.6f * Mathf.Sin(x * 0.11f) * Mathf.Sin(y * 0.17f + 1f) + 1.1f * Mathf.Sin(z * 0.19f + x * 0.07f);
        float ground = z < LedgeEnds ? LedgeFloor : Lake, cliff = z - LedgeEnds;
        float over = z < LedgeEnds ? y - LedgeFloor : y > LedgeFloor ? Mathf.Sqrt(cliff * cliff + (y - LedgeFloor) * (y - LedgeFloor)) : cliff;
        over = Mathf.Min(over, y - (z < LedgeEnds ? ground : Lake));
        if (z < LedgeEnds) dome = Mathf.Min(dome, Niche - Off(x, y, z));
        return Mathf.Min(Mathf.Min(dome * (z < LedgeEnds ? 1f : 0.8f) + folds * (z < LedgeEnds + 10f ? 0f : Mathf.Clamp01(1f - dome / 12f)), White(x, y, z)), over);
    }

    static float White(float x, float y, float z) => WhiteFar - Off(x, y, z);

    static float Off(float x, float y, float z) => Mathf.Sqrt((x - WhiteX) * (x - WhiteX) + (y - WhiteY) * (y - WhiteY) + (z - WhiteZ) * (z - WhiteZ));

    static float In(Way w, float x, float y, float z)
    {
        float dx = w.bx - w.ax, dz = w.bz - w.az, flat = dx * dx + dz * dz;
        if (flat < 0.01f)
        {
            float round = Mathf.Sqrt((x - w.ax) * (x - w.ax) + (z - w.az) * (z - w.az));
            return Mathf.Min(w.wide - round, Mathf.Min(w.ay - y, y - w.by));
        }
        float t = Mathf.Clamp01(((x - w.ax) * dx + (z - w.az) * dz) / flat);
        float ox = x - w.ax - dx * t, oz = z - w.az - dz * t, aside = Mathf.Sqrt(ox * ox + oz * oz), middle = w.ay + (w.by - w.ay) * t, up = y - middle;
        float inside = w.straight ? Mathf.Min(w.wide - aside, w.tall - Mathf.Abs(up)) : (1f - Mathf.Sqrt(aside * aside / (w.wide * w.wide) + up * up / (w.tall * w.tall))) * Mathf.Min(w.wide, w.tall);
        return Mathf.Min(inside, up + w.under);
    }

    static float In(Room r, float x, float y, float z)
    {
        float a = (x - r.x) / r.rx, b = (y - r.y) / r.ry, c = (z - r.z) / r.rz;
        return Mathf.Min((1f - Mathf.Sqrt(a * a + b * b + c * c)) * Mathf.Min(r.rx, Mathf.Min(r.ry, r.rz)), y - r.floor);
    }

    public static int Wall(float x, float y, float z, float up)
    {
        if (z < -8f) return CaveWalls.Open;
        if (z < 45f && y < 0.35f && up > 0.6f) return z > 8f && z < 21f ? CaveWalls.Dry : CaveWalls.Water;
        if (z > LedgeEnds && up > 0.6f && y < Lake + 1f) return Town(x, z) ? CaveWalls.Dry : CaveWalls.Water;
        if (z > LedgeEnds + 60f && White(x, y, z) < 0.5f) return CaveWalls.Flowstone;
        if (z > 172f && z <= LedgeEnds + 1f && Off(x, y, z) > Niche - 1f) return CaveWalls.Flowstone;
        if (z > LedgeEnds + 1f) return CaveWalls.Broken;
        if (y < ShaftBottom + 0.6f && z < 120f) return CaveWalls.Water;
        float best = -1e9f;
        int wall = CaveWalls.Wet;
        foreach (var w in ways)
        {
            float d = In(w, x, y, z);
            if (d > best) (best, wall) = (d, w.wall);
        }
        return wall;
    }

    public static bool Town(float x, float z) => (x - 34f) * (x - 34f) / 6400f + (z - 335f) * (z - 335f) / 5000f < 1f;
}
