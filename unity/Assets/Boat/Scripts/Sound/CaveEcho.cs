using System;
using UnityEngine;

// What a hollow gives back to an ear in it, worked out from the rock itself (brief 320): the hollow is handed over as a distance (positive in the air, never more than the true one, as CaveField's) and what each spot of its wall is; rays leave the mouth or the hand that made the sound, lose at every wall what that wall drinks, scatter by a fixed count and never by a roll, and what comes back to the ear is kept by when, from which side and how low or high. From that: how long it dies, when the far wall answers and how clearly, how close the walls are, how large the hollow one can hear is, and whether two near walls sing. Plain sums on numbers, for the game and the page alike.
public delegate float CaveHollow(float x, float y, float z);

public delegate int CaveWall(float x, float y, float z, float up);

public static class CaveWalls
{
    public const int Dry = 0, Wet = 1, Clay = 2, Water = 3, Open = 4, Flowstone = 5, Broken = 6;

    static readonly float[] drinks = { 0.03f, 0.05f, 0.09f, 0.03f, 0.04f, 0.07f, 0.16f, 0.34f, 0.55f, 0.008f, 0.012f, 0.02f, 1f, 1f, 1f, 0.02f, 0.03f, 0.05f, 0.3f, 0.45f, 0.6f };
    static readonly float[] scatters = { 0.45f, 0.3f, 0.7f, 0.05f, 0f, 0.12f, 0.8f };

    public static float Drinks(int wall, int band) => drinks[wall * CaveEcho.Bands + band];

    public static float Scatters(int wall) => scatters[wall];
}

public sealed class CaveHeard
{
    public readonly float[][] left, right;
    public float hollow, wall, nearest, lost, open, singsHz, singsSeconds;

    public CaveHeard(int bins)
    {
        left = new float[CaveEcho.Bands][];
        right = new float[CaveEcho.Bands][];
        for (int b = 0; b < CaveEcho.Bands; b++)
        {
            left[b] = new float[bins];
            right[b] = new float[bins];
        }
    }

    public int Bins => left[0].Length;

    public float At(int band, int bin) => left[band][bin] + right[band][bin];

    public float Between(int band, float from, float to)
    {
        float sum = 0f;
        for (int k = Mathf.Max(0, (int)(from / CaveEcho.Bin)); k < Mathf.Min(Bins, (int)(to / CaveEcho.Bin)); k++) sum += At(band, k);
        return sum;
    }

    public float Close => Between(1, 0f, 0.02f);

    public float Late => Between(1, 0.08f, Bins * CaveEcho.Bin);

    public float Dies(int band)
    {
        float all = Between(band, 0f, Bins * CaveEcho.Bin);
        if (all <= 0f) return 0f;
        float left = all, from = -1f;
        for (int k = 0; k < Bins; k++)
        {
            left -= At(band, k);
            float share = Mathf.Max(left, 0f) / all;
            if (from < 0f && share < 0.3162f) from = k * CaveEcho.Bin;
            if (share < 0.00316f) return Mathf.Max(CaveEcho.Bin, k * CaveEcho.Bin - from) * 3f;
        }
        return Bins * CaveEcho.Bin;
    }

    public (float at, float stands) Answer(float after)
    {
        const int Wide = 4, Round = 25;
        float best = 0f, at = 0f;
        for (int k = Mathf.Max(Round, (int)(after / CaveEcho.Bin)); k + Wide + Round < Bins; k++)
        {
            float peak = 0f, before = 0f;
            for (int i = 0; i < Wide; i++) peak += At(1, k + i);
            for (int i = 1; i <= Round; i++) before += At(1, k - i);
            float stands = peak / Wide / (before / Round + CaveEcho.Faintest);
            if (peak < CaveEcho.Faintest * 20f || stands <= best) continue;
            best = stands;
            int loudest = k;
            for (int i = 1; i < Wide; i++)
                if (At(1, k + i) > At(1, loudest)) loudest = k + i;
            at = (loudest + 0.5f) * CaveEcho.Bin;
        }
        return (at, best);
    }
}

public static class CaveEcho
{
    public const int Bands = 3, Rays = 384, Bounces = 160;
    public const float Speed = 343f, Bin = 0.01f, Most = 6f, Touch = 0.02f, Head = 0.12f, BodyRound = 0.32f, BodyDrinks = 0.65f, Faintest = 1e-9f, EarSpread = 4f, NearestEar = 0.35f, OpenPast = 30f;
    public const float AirDrinksLow = 0.00003f, AirDrinksMiddle = 0.0004f, AirDrinksHigh = 0.004f;
    public const float SingsUnder = 1.6f, SingsTall = 3f, SingsAlike = 0.8f;
    const float Golden = 2.39996323f;

    public static float Luck(int ray, int bounce, int salt)
    {
        unchecked
        {
            uint h = (uint)ray * 374761393u ^ (uint)bounce * 668265263u ^ (uint)salt * 1274126177u;
            h = (h ^ (h >> 15)) * 2246822519u;
            h = (h ^ (h >> 13)) * 3266489917u;
            return ((h ^ (h >> 16)) >> 8) / 16777216f;
        }
    }

    public static float Reach(CaveHollow rock, float x, float y, float z, float dx, float dy, float dz, float far)
    {
        float gone = 0f;
        for (int k = 0; k < 400; k++)
        {
            float d = rock(x + dx * gone, y + dy * gone, z + dz * gone);
            if (d < Touch) return gone;
            gone += d;
            if (gone >= far) return far;
        }
        return gone;
    }

    public static bool Sees(CaveHollow rock, float x, float y, float z, float tx, float ty, float tz)
    {
        float dx = tx - x, dy = ty - y, dz = tz - z, far = Mathf.Sqrt(dx * dx + dy * dy + dz * dz);
        if (far < 0.05f) return true;
        return Reach(rock, x, y, z, dx / far, dy / far, dz / far, far) >= far;
    }

    public static CaveHeard Heard(CaveHollow rock, CaveWall wall, float[] from, float[] ear, float[] way, float seconds, float outside) => Heard(rock, wall, from, ear, way, seconds, outside, Rays);

    public static CaveHeard Heard(CaveHollow rock, CaveWall wall, float[] from, float[] ear, float[] way, float seconds, float outside, int rays)
    {
        var made = new CaveHeard((int)(Mathf.Min(seconds, Most) / Bin));
        made.nearest = float.MaxValue;
        var ray = new Ray(rock, wall, ear, way, made, outside, rays);
        for (int i = 0; i < rays; i++)
        {
            ray.Begins(i, from);
            for (int k = 0; k < Bounces; k++)
                if (!ray.Goes(k)) break;
        }
        made.hollow = ray.hollow / rays * 4f / 3f * Mathf.PI;
        made.wall = ray.walls / rays * 4f * Mathf.PI;
        made.lost = ray.lost / rays;
        made.open = ray.open / rays;
        (made.singsHz, made.singsSeconds) = Sings(rock, ear);
        return made;
    }

    sealed class Ray
    {
        readonly CaveHollow rock;
        readonly CaveWall wall;
        readonly float[] ear, left = new float[Bands];
        readonly CaveHeard made;
        readonly float far, outside, rx, rz;
        readonly int rays;
        int number;
        float x, y, z, dx, dy, dz, nx, ny, nz, path, since;
        bool mirrored;
        public float hollow, walls, lost, open;

        public Ray(CaveHollow rock, CaveWall wall, float[] ear, float[] way, CaveHeard made, float outside, int rays)
        {
            (this.rock, this.wall, this.ear, this.made, this.outside, this.rays) = (rock, wall, ear, made, outside, rays);
            far = made.Bins * Bin * Speed;
            float aside = Mathf.Max(1e-4f, Mathf.Sqrt(way[0] * way[0] + way[2] * way[2]));
            rx = way[2] / aside;
            rz = -way[0] / aside;
        }

        public void Begins(int i, float[] from)
        {
            number = i;
            float up = 1f - 2f * (i + 0.5f) / rays, flat = Mathf.Sqrt(1f - up * up), turn = i * Golden;
            (dx, dy, dz) = (flat * Mathf.Cos(turn), up, flat * Mathf.Sin(turn));
            (x, y, z) = (from[0], from[1], from[2]);
            path = since = 0f;
            mirrored = false;
            for (int b = 0; b < Bands; b++) left[b] = 1f / rays;
        }

        public bool Goes(int k)
        {
            float gone = Reach(rock, x, y, z, dx, dy, dz, far - path);
            Passes(k, gone);
            x += dx * gone;
            y += dy * gone;
            z += dz * gone;
            path += gone;
            since += gone;
            if (path >= far || path > outside && k == 0) return Lost(k);
            if (!Faces()) return false;
            int kind = wall(x, y, z, ny);
            if (k == 0) Measures(gone);
            if (kind == CaveWalls.Open) return Lost(k);
            for (int b = 0; b < Bands; b++) left[b] *= (1f - CaveWalls.Drinks(kind, b)) * Mathf.Exp(-AirDrinks(b) * gone);
            x += nx * Touch * 1.5f;
            y += ny * Touch * 1.5f;
            z += nz * Touch * 1.5f;
            float scatters = CaveWalls.Scatters(kind);
            Scatters(scatters);
            if (left[0] < 1e-9f) return false;
            Turns(k, scatters);
            return true;
        }

        void Passes(int k, float gone)
        {
            float ex = ear[0] - x, ey = ear[1] - y, ez = ear[2] - z, along = Mathf.Clamp(ex * dx + ey * dy + ez * dz, 0f, gone);
            float ox = ex - dx * along, oy = ey - dy * along, oz = ez - dz * along, off = ox * ox + oy * oy + oz * oz;
            if (mirrored && along > 0f)
            {
                float whole = since + along, spread = whole * whole * EarSpread / rays;
                if (off < spread) Give(made, left, path + along, 4f / Mathf.Max(spread, NearestEar * NearestEar), -(dx * rx + dz * rz));
            }
            if (k > 0 && off < BodyRound * BodyRound)
                for (int b = 0; b < Bands; b++) left[b] *= 1f - BodyDrinks;
        }

        bool Lost(int k)
        {
            if (k == 0) lost++;
            return false;
        }

        bool Faces()
        {
            nx = rock(x + Touch, y, z) - rock(x - Touch, y, z);
            ny = rock(x, y + Touch, z) - rock(x, y - Touch, z);
            nz = rock(x, y, z + Touch) - rock(x, y, z - Touch);
            float n = Mathf.Sqrt(nx * nx + ny * ny + nz * nz);
            if (n < 1e-6f) return false;
            nx /= n;
            ny /= n;
            nz /= n;
            return true;
        }

        void Measures(float gone)
        {
            float against = Mathf.Max(0.05f, -(dx * nx + dy * ny + dz * nz)), seen = Mathf.Min(gone, outside);
            if (gone > OpenPast) open++;
            hollow += seen * seen * seen;
            walls += seen * seen / against;
            made.nearest = Mathf.Min(made.nearest, gone);
        }

        void Scatters(float scatters)
        {
            float ex = ear[0] - x, ey = ear[1] - y, ez = ear[2] - z;
            float to = Mathf.Sqrt(ex * ex + ey * ey + ez * ez), faces = (ex * nx + ey * ny + ez * nz) / Mathf.Max(to, 1e-4f);
            if (faces > 0f && path + to < far && left[1] > 1e-12f && Sees(rock, x, y, z, ear[0], ear[1], ear[2]))
                Give(made, left, path + to, 4f * scatters * faces / Mathf.Max(to * to, NearestEar * NearestEar), -(ex * rx + ez * rz) / Mathf.Max(to, 1e-4f));
        }

        void Turns(int k, float scatters)
        {
            mirrored = Luck(number, k, 1) >= scatters;
            if (mirrored)
            {
                float into = 2f * (dx * nx + dy * ny + dz * nz);
                dx -= into * nx;
                dy -= into * ny;
                dz -= into * nz;
            }
            else
            {
                float ux = 2f * Luck(number, k, 2) - 1f, round = 2f * Mathf.PI * Luck(number, k, 3), ring = Mathf.Sqrt(1f - ux * ux);
                dx = nx + ring * Mathf.Cos(round);
                dy = ny + ux;
                dz = nz + ring * Mathf.Sin(round);
                since = 0f;
            }
            float size = Mathf.Max(1e-4f, Mathf.Sqrt(dx * dx + dy * dy + dz * dz));
            dx /= size;
            dy /= size;
            dz /= size;
        }
    }

    static float AirDrinks(int band) => band == 0 ? AirDrinksLow : band == 1 ? AirDrinksMiddle : AirDrinksHigh;

    static void Give(CaveHeard made, float[] left, float path, float share, float side)
    {
        int bin = (int)(path / Speed / Bin);
        if (bin >= made.Bins) return;
        float r = 0.5f + 0.42f * Mathf.Clamp(side, -1f, 1f);
        for (int b = 0; b < Bands; b++)
        {
            float[] onRight = made.right[b], onLeft = made.left[b];
            onRight[bin] += left[b] * share * r;
            onLeft[bin] += left[b] * share * (1f - r);
        }
    }

    public static (float hz, float seconds) Sings(CaveHollow rock, float[] at)
    {
        const int Ways = 24;
        float best = 0f, hz = 0f, seconds = 0f;
        float tall = Reach(rock, at[0], at[1], at[2], 0f, 1f, 0f, 60f);
        for (int k = 0; k < Ways; k++)
        {
            float a = k * Mathf.PI / Ways, dx = Mathf.Cos(a), dz = Mathf.Sin(a);
            float one = Reach(rock, at[0], at[1], at[2], dx, 0f, dz, SingsUnder + 1f), other = Reach(rock, at[0], at[1], at[2], -dx, 0f, -dz, SingsUnder + 1f), wide = one + other;
            if (wide > SingsUnder || tall < wide * SingsTall) continue;
            float alike = 0f;
            for (int up = 0; up < 4; up++)
            {
                float y = at[1] + up * wide * 0.7f, w = Reach(rock, at[0], y, at[2], dx, 0f, dz, 4f) + Reach(rock, at[0], y, at[2], -dx, 0f, -dz, 4f);
                alike += 0.25f * Mathf.Clamp01(1f - 2f * Mathf.Abs(w - wide) / wide);
            }
            if (alike < SingsAlike || alike / wide <= best) continue;
            best = alike / wide;
            hz = Speed / (2f * wide);
            seconds = 6.9f * wide / Speed / (0.07f + 0.5f * (1f - alike));
        }
        return (hz, seconds);
    }
}
