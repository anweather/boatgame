using System;
using System.Collections.Generic;
using UnityEngine;

// What the great storm has taken from one house of the home village and what it has left standing (S10, D8), part by part and never a roll of its own: every question a house's own recipe asks as it is laid again (HomeRoof, HomeWall, HomeVillageKit) is answered here from which wall faces the wind, how high the part stands and the house's own seed, so a house is broken where the wind came from and no two alike. Thatch goes first, from the weather side and the ridge down; then the rafters there and the mats off the walls; last the posts break or lean, away from the wind that took them. The first wind and the wind back after the eye each take from their own side, so nothing the eye still shows is found again that was gone before. What is taken is counted as it goes (taken), for what lies about in the morning to be that and nothing else.
public enum HomePart { Thatch, Rafter, Mat, Post, Board, Shell }

public readonly struct HomeTaken
{
    public readonly HomePart part;
    public readonly string look;
    public readonly float length;
    public readonly bool second;

    public HomeTaken(HomePart part, string look, float length, bool second)
    {
        this.part = part;
        this.look = look;
        this.length = length;
        this.second = second;
    }
}

public sealed class HomeBroken
{
    public const float ThatchAPiece = 1.6f, Stump = 0.32f, WholePost = 0.94f;
    static readonly float[] thatchFrom = { 0.8f, 0.44f, 0.2f, 0f }, rafterFrom = { 9f, 0.93f, 0.66f, 0f }, matFrom = { 0.94f, 0.68f, 0.36f, 0f };

    public readonly int seed;
    public readonly HomeLeft first, left;
    public readonly Vector2 wind;
    public readonly List<HomeTaken> taken = new();

    public HomeBroken(int seed, HomeLeft first, HomeLeft left, Vector2 wind)
    {
        this.seed = seed;
        this.first = first;
        this.left = left;
        this.wind = wind.normalized;
    }

    public bool Down => left == HomeLeft.Down;

    public bool Framed => left == HomeLeft.Bare;

    public bool Furnished => left <= HomeLeft.Torn;

    public bool Second => left > first;

    public Vector2 Blew => Second ? -wind : wind;

    float U(int k, int salt) => HomeParts.U(seed * 13 + 7, k, salt);

    float Score(Vector2 way, Vector2 blows, float run, float high, int salt)
    {
        float faces = 0.5f - 0.5f * Vector2.Dot(way, blows), patch = 0.5f + 0.5f * KitNoise.Noise(run * 0.5f + seed * 5.3f, high * 2.6f, salt), fine = 0.5f + 0.5f * KitNoise.Noise(run * 1.7f, high * 7f + seed, salt + 1);
        return 0.46f * faces + 0.34f * patch + 0.1f * fine + 0.1f * high;
    }

    bool Takes(float[] from, Vector2 way, float run, float high, int salt) =>
        Score(way, wind, run, high, salt) > from[(int)first] || Second && Score(way, -wind, run, high, salt) > from[(int)left];

    public bool Thatch(Vector2 way, float run, float v) => Down || Takes(thatchFrom, way, run, v, 8601);

    public bool Rafter(Vector2 way, float run, int k) => Down || left > HomeLeft.Whole && (Takes(rafterFrom, way, run, 0.5f, 8605) || U(k, 8611) < (Framed ? 0.16f : 0.05f));

    public HomeBay Bay(Vector2 way, float run, int k, HomeBay was)
    {
        if (left == HomeLeft.Whole) return was == HomeBay.Propped && Takes(matFrom, way, run, 0.3f, 8607) ? HomeBay.Open : was;
        if (Takes(matFrom, way, run, 0.3f, 8607)) return HomeBay.Gone;
        if (Down) return U(k, 8613) < 0.8f ? HomeBay.Gone : HomeBay.Torn;
        return U(k, 8615) < (Framed ? 0.45f : 0.16f) ? HomeBay.Torn : was == HomeBay.Propped ? HomeBay.Open : was;
    }

    public (float share, Vector2 lean) Post(int k)
    {
        if (!Down)
        {
            float little = Framed ? 0.05f * U(k, 8621) : 0f;
            return (1f, Blew * little);
        }
        float roll = U(k, 8623), share = roll < 0.42f ? 1f : roll < 0.6f ? 0.45f + 0.4f * U(k, 8625) : Stump * (0.6f + 0.7f * U(k, 8625));
        var aside = new Vector2(Blew.y, -Blew.x) * (0.1f * (U(k, 8627) - 0.5f));
        return (share, (Blew * (0.04f + 0.2f * U(k, 8629) * U(k, 8631)) + aside) * share);
    }

    public bool Board(int k, int n)
    {
        if (!Down) return false;
        float at = (k + 0.5f) / n, rag = 0.5f + 0.5f * KitNoise.Noise(k * 0.55f, seed * 2.7f, 8633);
        return rag > 0.72f || U(k, 8635) < 0.1f || at > 0.9f && U(k, 8637) < 0.5f;
    }

    public void Takes(HomePart part, string look, float length) => taken.Add(new HomeTaken(part, look, length, Second && U(taken.Count, 8641) < 0.6f));
}
