using System.Collections.Generic;
using UnityEngine;

// Where everything of a trade lies (#1560, #1564), in the frame of the board or the stall it belongs to (TradeFrame: its foot on the ground, +z toward whoever stands before it, +x to its right as it faces them): the pegs the day's tokens hang on, the dish the pay lies in, the giving mat; the counter's places for what is for sale and where each price lies before it, the trading mat, and where the coins of an answer lie beside the things. A mat lies over the ground as it is (TradeMat.Up). Every hand's aim, every picture and every test reads these numbers and no others.
public readonly struct TradeFrame
{
    public readonly Vector3 at;
    public readonly float turn;

    public TradeFrame(Vector3 at, float turn)
    {
        this.at = at;
        this.turn = turn;
    }

    public Quaternion Way => Quaternion.Euler(0f, turn, 0f);

    public Vector3 Point(Vector3 local) => at + Way * local;

    public Vector3 Local(Vector3 world) => Quaternion.Inverse(Way) * (world - at);
}

public readonly struct TradeMat
{
    public readonly Vector3 middle;
    public readonly float wide, deep;
    readonly System.Func<float, float, float> ground;

    public TradeMat(Vector3 middle, float wide, float deep, System.Func<float, float, float> ground = null)
    {
        this.ground = ground;
        this.middle = middle;
        this.wide = wide;
        this.deep = deep;
    }

    public float Up(float x, float z) => ground != null ? ground(x, z) : 0f;

    public bool Holds(Vector3 local, float slack = 0.06f) =>
        Mathf.Abs(local.x - middle.x) <= wide * 0.5f + slack && Mathf.Abs(local.z - middle.z) <= deep * 0.5f + slack && local.y - Up(local.x, local.z) is > -0.35f and < 0.7f;

    public Vector3 Clamped(Vector3 local, float inside) => new(
        Mathf.Clamp(local.x, middle.x - wide * 0.5f + inside, middle.x + wide * 0.5f - inside), local.y,
        Mathf.Clamp(local.z, middle.z - deep * 0.5f + inside, middle.z + deep * 0.5f - inside));
}

public static class TradePlaces
{
    public const int Pegs = 8, PegsARow = 4;
    public const float PegPitch = 0.42f, TopPeg = 1.68f, LowPeg = 1.26f, PegOut = 0.11f, ReachesToken = 0.17f, TokenSize = 1.5f, CoinSize = 1.6f;
    public const float CounterUp = 0.83f, StallBack = 0.25f, StallFront = 1.05f, StallHalf = 1.5f, PricesAt = 0.93f, ThingsAt = 0.55f, PostBlock = 0.36f;
    public const float Beside = 0.4f, CoinsRound = 0.13f, NearStallKeptWithin = 700f;

    public static bool StandsNear(bool raisedHere, bool keeper, float nearestOfTheCrew)
    {
        if (raisedHere) return true;
        return keeper && nearestOfTheCrew < NearStallKeptWithin;
    }

    public static readonly TradeMat Giving = new(new Vector3(-0.55f, 0.02f, 1.45f), 1.9f, 1.5f);
    public static readonly TradeMat Trading = new(new Vector3(0f, 0.02f, 1.72f), 1.8f, 1f);
    public static readonly Vector3 Dish = new(-0.62f, 0.62f, 0.26f);
    public static readonly Vector3 Keeper = new(-0.2f, 0f, -0.35f);
    public static readonly Vector3 GullPerch = new(1.3f, CounterUp, 0.45f);

    public static Vector3 Peg(int k) => new((k % PegsARow - (PegsARow - 1) * 0.5f) * PegPitch, k < PegsARow ? TopPeg : LowPeg, PegOut);

    public static Vector3 TokenMiddle(int k) => Peg(k) + Vector3.down * ((AskToken.Drop + AskToken.High * 0.5f) * TokenSize);

    public static (Vector3 thing, float turn, Vector3 coins) Offer(string good) => good switch
    {
        HomeStall.Sail => (new Vector3(-0.62f, CounterUp + 0.12f, ThingsAt), 90f, new Vector3(-0.62f, CounterUp, PricesAt)),
        RaftEarned.RackGood => (new Vector3(1.78f, 0.62f, 0.62f), 0f, new Vector3(1.72f, PostBlock, 1f)),
        RaftEarned.ShelterGood => (new Vector3(-1.78f, 0.66f, 0.62f), 0f, new Vector3(-1.72f, PostBlock, 1f)),
        AskPlaces.CoconutGood => (new Vector3(0.48f, CounterUp + 0.1f, ThingsAt), 0f, new Vector3(0.48f, CounterUp, PricesAt)),
        AskPlaces.FlaxGood => (new Vector3(0.36f, CounterUp + 0.06f, ThingsAt), 0f, new Vector3(0.1f, CounterUp, PricesAt)),
        _ => (new Vector3(0.98f, CounterUp + 0.05f, ThingsAt), 60f, new Vector3(0.98f, CounterUp, PricesAt)),
    };

    public static (Vector3 thing, float turn, Vector3 coins) OfferAt(string good, TradeMat mat)
    {
        var (thing, turn, coins) = Offer(good);
        if (!Stands(good)) return (thing, turn, coins);
        var up = Vector3.up * mat.Up(thing.x, thing.z);
        return (thing + up, turn, coins + up);
    }

    public static bool Stands(string good) => good is RaftEarned.RackGood or RaftEarned.ShelterGood;

    public static Vector3 WithAt(Vector3 coins, int k) => coins + new Vector3(-0.075f + 0.03f * k, 0.004f, -0.09f);

    public static Vector3 AnswerAt(TradeMat mat, IReadOnlyList<Vector3> things)
    {
        var nearest = things[0];
        foreach (var t in things)
            if (t.z < nearest.z) nearest = t;
        float side = nearest.x > mat.middle.x + mat.wide * 0.5f - Beside - CoinsRound ? -1f : 1f;
        var at = nearest + new Vector3(side * Beside, 0f, 0.08f);
        at = mat.Clamped(at, CoinsRound * 0.6f);
        for (int tries = 0; tries < 6; tries++)
        {
            bool under = false;
            foreach (var t in things) under |= new Vector2(t.x - at.x, t.z - at.z).magnitude < CoinsRound * 1.3f;
            if (!under) break;
            at = mat.Clamped(at + new Vector3(side * 0.09f, 0f, tries % 2 == 0 ? 0.1f : -0.05f), CoinsRound * 0.6f);
        }
        at.y = mat.middle.y + mat.Up(at.x, at.z) + 0.012f;
        return at;
    }

    public static Vector3 BoughtAt(TradeMat trading)
    {
        var at = trading.middle + new Vector3(-trading.wide * 0.5f - 0.38f, 0f, 0.05f);
        return at + Vector3.up * (trading.Up(at.x, at.z) + 0.14f);
    }

    public static Vector3 HandedAt(TradeMat giving)
    {
        var at = giving.middle + new Vector3(0.62f, 0f, 0.3f);
        return at + Vector3.up * (giving.Up(at.x, at.z) + 0.1f);
    }
}
