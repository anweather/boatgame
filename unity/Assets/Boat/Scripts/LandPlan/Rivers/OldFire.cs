// Somebody's old fire behind a great fall (646, -great-fall): in a nook the river ate deeper into the soft rock, a cold ring of stones with ash and three charred ends in it, sticks of driftwood laid ready in the ring over a handful of dry heather and more leant against the back wall, peat cut and stacked dry, and one page under a stone. Where each thing lies, as plain sums of the fall. Nobody tells of it and nothing marks it.
using System.Collections.Generic;
using UnityEngine;

public sealed class OldFire
{
    public const int Ring = 9, Laid = 5, Leant = 8, Lying = 3, PeatsWide = 3, PeatsHigh = 5;
    public const float Round = 0.46f, FromTheWall = 1.05f, StickThick = 0.032f;

    public readonly struct Peat
    {
        public readonly Vector3 at, size;
        public readonly float turn, tone;

        public Peat(Vector3 at, Vector3 size, float turn, float tone) => (this.at, this.size, this.turn, this.tone) = (at, size, turn, tone);
    }

    public readonly Vector3 at;
    public readonly Vector2 outward, along;
    public readonly List<RiverLies> stones = new();
    public readonly List<RiverTrunk> laid = new(), leant = new(), charred = new();
    public readonly List<Peat> peats = new();
    public readonly Vector3 page;
    readonly GreatFall of;
    readonly int seed;
    readonly float middle;

    public OldFire(GreatFall of)
    {
        (this.of, seed, middle) = (of, of.seed + 646, of.NookAt);
        outward = of.Turned(of.rim.Out(middle));
        along = new Vector2(outward.y, -outward.x);
        at = On(0f, 0f);
        Rings();
        Wood();
        Peats();
        page = On(0.92f, -0.22f) + Vector3.up * 0.012f;
        Stone(page + new Vector3(outward.x, 0f, outward.y) * 0.03f + Vector3.up * 0.045f, 0.13f, 40);
    }

    float U(int k, int what) => RiverNoise.Hash(seed, k, what);

    public Vector3 On(float aside, float ahead)
    {
        var p = of.Out(of.rim.Point(middle)) + outward * (of.Foot(middle) + FromTheWall + ahead) + along * aside;
        float ground = of.UnderTheBed(p, out float here, out float beyond) ? of.Floor(here, Mathf.Max(beyond, of.Foot(here))) : of.LedgeAt(middle);
        return new Vector3(p.x, ground + 0.02f, p.y);
    }

    void Stone(Vector3 where, float wide, int k) => stones.Add(new RiverLies { at = where, size = new Vector3(wide, wide * 0.62f, wide * Mathf.Lerp(0.7f, 0.95f, U(k, 1))), turn = U(k, 2), tip = 0.3f * (U(k, 3) - 0.5f), level = at.y - 3f, salt = seed + k * 7 });

    void Rings()
    {
        for (int k = 0; k < Ring; k++)
        {
            float turn = (k + 0.35f * (U(k, 4) - 0.5f)) / Ring * 6.2831853f, wide = Mathf.Lerp(0.19f, 0.31f, U(k, 5));
            Stone(On(Mathf.Cos(turn) * Round, Mathf.Sin(turn) * Round) + Vector3.up * (wide * 0.2f), wide, k);
        }
    }

    RiverTrunk Stick(Vector3 from, Vector3 to, float thick, int k) => new() { from = from, to = to, thick = thick, level = at.y - 3f, salt = seed + 90 + k };

    void Wood()
    {
        for (int k = 0; k < Laid; k++)
        {
            float turn = (k + 0.4f * U(k, 6)) / Laid * 6.2831853f;
            laid.Add(Stick(On(Mathf.Cos(turn) * 0.27f, Mathf.Sin(turn) * 0.27f) + Vector3.up * 0.03f, On(Mathf.Cos(turn) * -0.05f, Mathf.Sin(turn) * -0.05f) + Vector3.up * (0.3f + 0.05f * U(k, 7)), StickThick * Mathf.Lerp(0.8f, 1.25f, U(k, 8)), k));
        }
        for (int k = 0; k < 3; k++)
        {
            float turn = 0.7f + k * 2.2f;
            charred.Add(Stick(On(Mathf.Cos(turn) * 0.33f, Mathf.Sin(turn) * 0.33f) + Vector3.up * 0.04f, On(Mathf.Cos(turn) * 0.13f, Mathf.Sin(turn) * 0.13f) + Vector3.up * 0.035f, 0.035f, 20 + k));
        }
        for (int k = 0; k < Leant; k++)
        {
            float aside = -0.95f - 0.62f * U(k, 9), thick = Mathf.Lerp(0.018f, 0.052f, U(k, 13) * U(k, 18) * 1.6f), tall = Mathf.Lerp(0.6f, 1.45f, U(k, 12)), leans = 0.9f * (U(k, 11) - 0.5f);
            Vector3 foot = On(aside, -0.38f + 0.3f * U(k, 10)), head = On(aside + leans, -0.88f) + Vector3.up * tall;
            Crooked(foot, head, thick, 40 + 10 * k);
        }
        for (int k = 0; k < Lying; k++)
        {
            float aside = -1.0f - 0.5f * U(k, 21), ahead = -0.12f + 0.12f * k;
            Crooked(On(aside - 0.42f, ahead) + Vector3.up * 0.03f, On(aside + 0.4f, ahead + 0.3f * (U(k, 22) - 0.5f)) + Vector3.up * 0.05f, 0.03f + 0.02f * U(k, 23), 140 + 10 * k);
        }
    }

    void Crooked(Vector3 from, Vector3 to, float thick, int k)
    {
        Vector3 Strays(int what) => new Vector3(U(k, what) - 0.5f, 0.5f * (U(k, what + 1) - 0.5f), U(k, what + 2) - 0.5f) * (0.16f * (to - from).magnitude);
        Vector3 one = Vector3.Lerp(from, to, 0.34f) + Strays(24), two = Vector3.Lerp(from, to, 0.68f) + Strays(27);
        leant.Add(Stick(from, one, thick * 1.3f, k));
        leant.Add(Stick(one, two, thick * 0.6f, k + 1));
        leant.Add(Stick(two, to, thick * 0.28f, k + 2));
        leant.Add(Stick(two, two + (to - two) * 0.45f + Strays(30) * 1.6f, thick * 0.24f, k + 3));
    }

    void Peats()
    {
        var size = new Vector3(0.27f, 0.095f, 0.13f);
        float turn = Mathf.Atan2(along.y, along.x);
        for (int row = 0; row < PeatsHigh; row++)
            for (int k = 0; k < PeatsWide - (row == PeatsHigh - 1 ? 2 : 0); k++)
            {
                int own = row * 10 + k;
                peats.Add(new Peat(On(-0.18f + (k + 0.5f * (row & 1)) * 0.285f, -0.68f + 0.03f * (U(own, 14) - 0.5f)) + Vector3.up * (0.045f + row * 0.092f), Vector3.Scale(size, new Vector3(Mathf.Lerp(0.74f, 1.08f, U(own, 15)), Mathf.Lerp(0.86f, 1.06f, U(own, 18)), Mathf.Lerp(0.8f, 1.2f, U(own, 19)))), turn + 0.34f * (U(own, 16) - 0.5f), U(own, 17)));
            }
    }
}
