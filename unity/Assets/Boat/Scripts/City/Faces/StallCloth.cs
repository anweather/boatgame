using System.Collections.Generic;
using UnityEngine;

// The cloth a stallholder throws over the goods when it rains (#578), for any city's stall: a sheet laid over what is on the counter (read off the stall's own shapes by City/Look/StallTops). It comes off a roll from the keeper's side to the street's (Lay), each stall at its own moment after the first drops and off again when it has stopped (Share), by the clock alone, so it is the same for everybody.
public sealed class StallCloth
{
    public const float Takes = 3.6f, Soonest = 2.5f, Latest = 9f, Stays = 14f, StaysMost = 40f, Reach = 1.7f;
    public const int Across = 13, Deep = 9, Points = Across * Deep, Triangles = (Across - 1) * (Deep - 1) * 4;
    const float Roll = 0.055f;
    const int Salt = 5791;

    public readonly Vector2 at, facing;
    readonly Vector3[] flat;
    readonly int number;

    public StallCloth(Vector2 at, Vector2 facing, int number, Vector3[] flat) => (this.at, this.facing, this.number, this.flat) = (at, facing, number, flat);

    float U(int what) => Seeded.Unit(number, what, Salt);

    public float Share(double world, double from, double until)
    {
        double began = from + Mathf.Lerp(Soonest, Latest, U(3)), lifted = until + Mathf.Lerp(Stays, StaysMost, U(4));
        return Mathf.Min(Mathf.Clamp01((float)((world - began) / Takes)), 1f - Mathf.Clamp01((float)((world - lifted) / Takes)));
    }

    public static bool Moves(float share) => share is > 0f and < 1f;

    public void Lay(float share, Vector3[] into)
    {
        float row = share * (Deep - 1);
        for (int j = 0; j < Deep; j++)
            for (int i = 0; i < Across; i++)
            {
                if (j <= row)
                {
                    into[j * Across + i] = flat[j * Across + i];
                    continue;
                }
                int from = Mathf.Min(Deep - 2, (int)row);
                var edge = Vector3.Lerp(flat[from * Across + i], flat[(from + 1) * Across + i], row - from);
                float turn = (j - row) * 1.9f, r = Roll * (0.6f + 0.1f * (Deep - 1 - row));
                into[j * Across + i] = edge + Vector3.up * (r * (1f - Mathf.Cos(turn))) + new Vector3(facing.x, 0f, facing.y).normalized * (r * Mathf.Sin(turn));
            }
    }

    public static int[] Both()
    {
        var t = new List<int>();
        for (int j = 0; j + 1 < Deep; j++)
            for (int i = 0; i + 1 < Across; i++)
            {
                int a = j * Across + i, b = a + 1, c = a + Across, d = c + 1;
                t.AddRange(new[] { a, c, b, b, c, d });
                a += Points; b += Points; c += Points; d += Points;
                t.AddRange(new[] { a, b, c, b, d, c });
            }
        return t.ToArray();
    }
}

public sealed class RainFound
{
    public List<(Vector2 at, Vector2 facing, int bay)> spots = new();
    public List<StallCloth> cloths = new();

    public RainFound() { }

    public RainFound((List<(Vector2 at, Vector2 facing, int bay)> spots, List<(Vector2 at, Vector2 facing, int number, Vector3[] sheet)> cloths) read)
    {
        spots = read.spots;
        cloths = read.cloths.ConvertAll(c => new StallCloth(c.at, c.facing, c.number, c.sheet));
    }

    public RainFound Where(List<(Vector2 at, Vector2 facing)> kept) => new() { spots = spots, cloths = cloths.FindAll(c => kept.Exists(k => (k.at - c.at).sqrMagnitude < 1e-4f)) };

    public StallCloth Before(Vector2 at)
    {
        StallCloth best = null;
        float least = StallCloth.Reach;
        foreach (var c in cloths)
            if ((c.at - at).magnitude is var m && m < least) (best, least) = (c, m);
        return best;
    }
}
