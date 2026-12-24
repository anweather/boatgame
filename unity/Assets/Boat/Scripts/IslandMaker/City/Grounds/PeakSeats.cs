using System.Collections.Generic;
using UnityEngine;

// Where people cut themselves a place to stand on the side of the mountain under the city above the clouds (PeakMountain), in the town's own metres across and metres over the sea: the harbour's three shelves at its foot, and a round shelf at each of the two landings. Each is cut into the slope behind it and walled up before it (Shelved), and the stair between them (PeakStair) into what is left (Made). The isle's own ground is drawn coarsely, so under a place that lays a fine ground of its own (PeakStops) it is kept lower than anything near it (Sunk), and comes up again to the mountain at the place's edge.
public static class PeakSeats
{
    public readonly struct Shelf
    {
        public readonly float x0, x1, z0, z1, high, round;

        public Shelf(float x0, float x1, float z0, float z1, float high, float round = 0f) => (this.x0, this.x1, this.z0, this.z1, this.high, this.round) = (x0, x1, z0, z1, high, round);

        public static Shelf Round(Vector2 middle, float round, float high) => new(middle.x, middle.x, middle.y, middle.y, high, round);

        public float Off(float x, float z)
        {
            float ex = Mathf.Max(x0 - x, x - x1), ez = Mathf.Max(z0 - z, z - z1);
            return new Vector2(Mathf.Max(ex, 0f), Mathf.Max(ez, 0f)).magnitude + Mathf.Min(0f, Mathf.Max(ex, ez)) - round;
        }
    }

    public readonly struct Seat
    {
        public readonly Vector2 corner;
        public readonly float size;
        public readonly Shelf[] shelves;

        public Seat(Vector2 corner, float size, params Shelf[] shelves) => (this.corner, this.size, this.shelves) = (corner, size, shelves);

        public float Within(float x, float z) => Mathf.Min(Mathf.Min(x - corner.x, corner.x + size - x), Mathf.Min(z - corner.y, corner.y + size - z));
    }

    public const float CutSteep = 2.4f, WalledSteep = 4.5f, Coarse = 10.5f, SunkBy = 1.4f, Rises = 14f, RisesFrom = 6f, Landing = 13f;

    public static readonly Vector2 HarbourCorner = new(-408f, -1109f), Low = new(-390f, -730f), High = new(-260f, -340f);
    public const float LowHigh = 663f, HighHigh = 1291f, HarbourSize = 160f, LandingSize = 96f;

    static Shelf Quay(float x0, float x1, float z0, float z1, float high) => new(HarbourCorner.x + x0, HarbourCorner.x + x1, HarbourCorner.y + z0, HarbourCorner.y + z1, high);

    public static readonly Seat Harbour = new(HarbourCorner, HarbourSize, Quay(57f, 126f, 41.6f, 62.6f, 1.7f), Quay(60f, 122f, 62.6f, 73.4f, 5.3f), Quay(66f, 112f, 73.4f, 84.4f, 9.6f));
    public static readonly Seat LowLanding = Round(Low, LowHigh), HighLanding = Round(High, HighHigh);
    public static readonly Seat[] All = { Harbour, LowLanding, HighLanding };

    static Seat Round(Vector2 middle, float high) => new(middle - Vector2.one * (LandingSize * 0.5f), LandingSize, Shelf.Round(middle, Landing, high - 0.2f));

    public static float Shelved(in Seat seat, float x, float z, float natural)
    {
        bool first = true;
        float walls = float.MinValue, digs = float.MaxValue;
        foreach (var s in seat.shelves)
        {
            float off = s.Off(x, z);
            if (off <= 0f) return s.high;
            walls = Mathf.Max(walls, s.high - WalledSteep * off);
            digs = first ? s.high + CutSteep * off : Mathf.Min(digs, s.high + CutSteep * off);
            first = false;
        }
        return Mathf.Max(Mathf.Min(natural, digs), walls);
    }

    public static float Made(float x, float z)
    {
        float high = PeakMountain.Natural(x, z);
        bool level = false;
        foreach (var s in All)
        {
            if (s.Within(x, z) <= 0f) continue;
            high = Shelved(s, x, z, high);
            foreach (var shelf in s.shelves) level |= shelf.Off(x, z) <= 0f;
        }
        return PeakStair.Cut(x, z, high, level);
    }

    static float Inside(float x, float z)
    {
        float most = 0f;
        foreach (var s in All) most = Mathf.Max(most, s.Within(x, z));
        foreach (var s in PeakStair.Reaches) most = Mathf.Max(most, s.Within(x, z));
        return most;
    }

    public static float Sunk(float x, float z)
    {
        float within = Inside(x, z), natural = PeakMountain.Natural(x, z);
        if (within <= RisesFrom) return natural;
        float least = Made(x, z);
        for (int k = 0; k < 8; k++) least = Mathf.Min(least, Made(x + Coarse * Mathf.Cos(k * Mathf.PI * 0.25f), z + Coarse * Mathf.Sin(k * Mathf.PI * 0.25f)));
        return Mathf.Lerp(natural, least - SunkBy, Mathf.SmoothStep(0f, 1f, (within - RisesFrom) / Rises));
    }
}
