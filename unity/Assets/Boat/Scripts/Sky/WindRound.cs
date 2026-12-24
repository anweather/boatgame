using System.Collections.Generic;
using UnityEngine;

// What upright rock does to the wind close by (brief 427), one rule for needles and for a chasm (brief 421), joined on to the wind shadow of the high ground (WindShadow.round) and off with it: behind a needle the air lies nearly still for some four of its widths and is back by ten, its edges swinging from side to side as the wake sheds its whirls, slower the thicker the needle; at its flanks it blows a little harder; and between two walls (a Gap, laid by Between for two needles, by hand for a chasm, one after another where it bends) the wind is turned along the gap, blows harder the narrower the gap is and the straighter it blows in, and where it blows across a long gap there is next to none. Each gap has a note of its own, lower the wider it is, heard only in the wind (Sings). Plain sums of the places, the wind's way and the shared clock, nothing kept.
public sealed class WindRound
{
    public const float Depth = 0.72f, StillFor = 4f, BackBy = 10f, EdgeAtRock = 0.12f, EdgeWidens = 0.08f, EdgeGusts = 0.5f, EdgeTurns = 26f, ShedsAt = 1.6f, Whirl = 3.5f, Flank = 0.18f, FlankTo = 2.2f;
    public const float Harder = 0.7f, NarrowFrom = 90f, NarrowWhole = 14f, WideMost = 110f, PastTheEnds = 0.6f, WholeStreet = 1.6f, SoftWall = 0.2f;
    public const float LowestHz = 46f, HighestHz = 165f, HzAt = 400f, SingsFrom = 4f, SingsWhole = 15f, HeardTo = 260f;
    const float Cell = 256f;

    public readonly struct Post
    {
        public readonly Vector2 at;
        public readonly float round, high;

        public Post(Vector2 at, float round, float high) => (this.at, this.round, this.high) = (at, round, high);
    }

    public readonly struct Gap
    {
        public readonly Vector2 middle, along;
        public readonly float wide, half;

        public Gap(Vector2 middle, Vector2 along, float wide, float half) => (this.middle, this.along, this.wide, this.half) = (middle, along.normalized, wide, half);

        public float Hz => Mathf.Clamp(HzAt / Mathf.Sqrt(Mathf.Max(wide, 1f)), LowestHz, HighestHz);

        public float Reach => half * (1f + PastTheEnds) + wide;
    }

    public readonly List<Post> posts;
    public readonly List<Gap> gaps;
    readonly Dictionary<(int, int), (List<int> posts, List<int> gaps)> near = new();

    public WindRound(List<Post> posts, List<Gap> gaps)
    {
        (this.posts, this.gaps) = (posts, gaps);
        for (int k = 0; k < posts.Count; k++) Keep(posts[k].at, 2f * BackBy * posts[k].round, k, true);
        for (int k = 0; k < gaps.Count; k++) Keep(gaps[k].middle, gaps[k].Reach, k, false);
    }

    void Keep(Vector2 at, float reach, int k, bool post)
    {
        for (int j = Mathf.FloorToInt((at.y - reach) / Cell); j <= Mathf.FloorToInt((at.y + reach) / Cell); j++)
            for (int i = Mathf.FloorToInt((at.x - reach) / Cell); i <= Mathf.FloorToInt((at.x + reach) / Cell); i++)
            {
                if (!near.TryGetValue((i, j), out var some)) near[(i, j)] = some = (new List<int>(), new List<int>());
                (post ? some.posts : some.gaps).Add(k);
            }
    }

    public static WindRound Between(List<Post> posts)
    {
        var gaps = new List<Gap>();
        for (int a = 0; a < posts.Count; a++)
            for (int b = a + 1; b < posts.Count; b++)
            {
                var off = posts[b].at - posts[a].at;
                float apart = off.magnitude, wide = apart - posts[a].round - posts[b].round;
                if (wide < 1f || wide > WideMost) continue;
                var way = off / apart;
                var middle = posts[a].at + way * (posts[a].round + 0.5f * wide);
                if (!posts.Exists(c => (c.at - middle).magnitude < c.round)) gaps.Add(new Gap(middle, new Vector2(-way.y, way.x), wide, Mathf.Min(posts[a].round, posts[b].round)));
            }
        return new WindRound(posts, gaps);
    }

    static float S(float a, float b, float x)
    {
        float t = Mathf.Clamp01((x - a) / (b - a));
        return t * t * (3f - 2f * t);
    }

    public (float share, float turn, float shade) At(Vector2 xz, Vector2 toward, double now)
    {
        if (!near.TryGetValue((Mathf.FloorToInt(xz.x / Cell), Mathf.FloorToInt(xz.y / Cell)), out var some)) return (1f, 0f, 0f);
        float open = 1f, beside = 0f, gust = 0f, turn = 0f;
        foreach (int k in some.posts) Behind(posts[k], xz, toward, now, ref open, ref beside, ref gust, ref turn);
        float blown = open * (1f + beside) * (1f + EdgeGusts * Mathf.Clamp(gust, -1f, 1f));
        foreach (int k in some.gaps) Through(gaps[k], xz, toward, ref blown, ref turn);
        return (blown, Mathf.Clamp(turn, -80f, 80f), 1f - open);
    }

    static void Behind(in Post p, Vector2 xz, Vector2 toward, double now, ref float open, ref float beside, ref float gust, ref float turn)
    {
        var d = xz - p.at;
        float along = Vector2.Dot(d, toward), across = toward.x * d.y - toward.y * d.x, off = Mathf.Abs(across), thick = 2f * p.round;
        beside += Flank * S(-1.5f * p.round, 0f, along) * S(2.5f * p.round, 0f, along) * S(FlankTo * p.round, 1.2f * p.round, off) * S(0.9f * p.round, 1.1f * p.round, off);
        if (along <= 0f || along >= BackBy * thick) return;
        double turns = ShedsAt / thick * now - along / (Whirl * thick);
        float whirls = Mathf.Sin((float)((turns - System.Math.Floor(turns)) * 2.0 * System.Math.PI));
        float edge = EdgeAtRock * p.round + EdgeWidens * along, swung = across - 0.5f * edge * whirls;
        float behind = S(0f, 0.8f * p.round, along) * S(BackBy * thick, StillFor * thick, along), inside = S(p.round + edge, p.round - edge, Mathf.Abs(swung)), border = 4f * inside * (1f - inside) * behind;
        open *= 1f - Depth * behind * inside;
        gust -= border * whirls * Mathf.Sign(across);
        turn += border * EdgeTurns * whirls;
    }

    static float Within(in Gap g, Vector2 xz)
    {
        var d = xz - g.middle;
        float along = Mathf.Abs(Vector2.Dot(d, g.along)), off = Mathf.Abs(g.along.x * d.y - g.along.y * d.x);
        return S(g.half * (1f + PastTheEnds) + 0.5f * g.wide, 0.8f * g.half, along) * S(0.5f * g.wide * (1f + SoftWall), 0.5f * g.wide * (1f - SoftWall), off);
    }

    public static float Narrow(in Gap g) => S(NarrowFrom, NarrowWhole, g.wide);

    static void Through(in Gap g, Vector2 xz, Vector2 toward, ref float blown, ref float turn)
    {
        float held = Within(g, xz) * Mathf.Clamp01(2f * g.half / g.wide / WholeStreet);
        if (held <= 0f) return;
        float straight = Vector2.Dot(toward, g.along), through = Mathf.Abs(straight);
        var way = straight < 0f ? -g.along : g.along;
        blown = Mathf.Lerp(blown, through * (1f + Harder * Narrow(g)), held);
        turn = Mathf.Lerp(turn, Vector2.SignedAngle(toward, way), held);
    }

    public static float Sings(in Gap g, Vector2 toward, float speed)
    {
        float through = Mathf.Abs(Vector2.Dot(toward, g.along));
        return S(SingsFrom, SingsWhole, speed * through * (1f + Harder * Narrow(g))) * Mathf.Clamp01(2f * g.half / g.wide);
    }

    public static float Heard(in Gap g, Vector2 ear, Vector2 toward, float speed)
    {
        float off = Mathf.Max(0f, (ear - g.middle).magnitude - 0.5f * g.wide), near = Mathf.Clamp01(1f - off / HeardTo);
        return near * near * Sings(g, toward, speed);
    }

    public void Loudest(Vector2 ear, Vector2 toward, float speed, (int gap, float loud)[] into)
    {
        for (int i = 0; i < into.Length; i++) into[i] = (-1, 0f);
        for (int k = 0; k < gaps.Count; k++)
        {
            float loud = Heard(gaps[k], ear, toward, speed);
            for (int i = 0; i < into.Length && loud > 0f; i++)
            {
                if (loud <= into[i].loud) continue;
                for (int j = into.Length - 1; j > i; j--) into[j] = into[j - 1];
                into[i] = (k, loud);
                break;
            }
        }
    }
}
