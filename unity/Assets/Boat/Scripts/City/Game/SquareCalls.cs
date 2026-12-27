using System.Collections.Generic;
using UnityEngine;

// Whom a city's squares call for and when (#1790): a keeper behind every open counter through the morning and noon, buyers before the market's in turns so that some stand there at any hour of it, somebody at each fountain now and then from morning to evening, somebody on a seat at noon and at dusk. TownCalls finds who goes.
public static class SquareCalls
{
    public const float OpenFrom = 9.5f, OpenTo = 14f, KeeperBehind = 1.05f, BuyerBefore = 1.2f, KioskIn = 0.95f, BuyerStays = 2.75f, AtTheSpout = 1.25f;

    public static Vector2 AtTheWater(in SquareThing t, float turn)
    {
        if (t.kind == SquareKind.WallFountain) return t.on.At(0.55f * Mathf.Sign(turn + 0.01f), 1f) + t.on.front * 0.35f;
        float a = Mathf.Atan2(t.on.front.y, t.on.front.x) + turn;
        return t.on.mid + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * (SquareSizes.Of(SquareKind.Fountain).x * 0.5f + 0.05f);
    }

    public static void Of(SquaresKnown squares, TalkTown town)
    {
        var calls = town.ground.calls;
        var order = new List<SquareLaid>(squares.squares);
        int market0 = order.FindIndex(q => q.site.use == SquareUse.Market);
        if (market0 > 0) (order[0], order[market0]) = (order[market0], order[0]);
        foreach (var q in order)
        {
            Counters(q, town, calls);
            foreach (var t in q.things)
                if (t.kind == SquareKind.Fountain || t.kind == SquareKind.WallFountain) Water(t, calls);
            var seats = q.things.FindAll(t => t.kind == SquareKind.WallBench || t.kind == SquareKind.TreeBench);
            int most = Mathf.Clamp(Mathf.RoundToInt(q.site.radius * 0.2f), 1, 5);
            for (int k = 0; k < seats.Count && k < most; k++) Seat(seats[k], calls);
        }
    }

    static void Counters(SquareLaid q, TalkTown town, List<TownCall> calls)
    {
        bool market = q.site.use == SquareUse.Market;
        var spot = market ? town.Spot(TalkSpotKind.Market) : null;
        int n = 0;
        foreach (var t in q.things)
        {
            bool kiosk = t.kind == SquareKind.Kiosk;
            if (!kiosk && (t.kind != SquareKind.ClothStall || t.shut)) continue;
            var counter = t.on.mid + t.on.front * (kiosk ? KioskIn : SquaresTold.CounterIn);
            calls.Add(new TownCall { stand = counter - t.on.front * KeeperBehind, heading = t.on.front, from = OpenFrom, to = OpenTo, doing = Doing.Work, pose = CrowdPose.Keeping, keeps = true, why = "market", spot = spot });
            for (int k = 0; k < (market ? 2 : 1); k++, n++)
            {
                float begins = !market ? 11f + 0.5f * (n % 3) : n % 4 == 0 ? OpenFrom : 10.75f + 0.25f * (n % 5), aside = (n % 2 == 0 ? 0.5f : -0.55f) * (kiosk ? 0.8f : 1f);
                calls.Add(new TownCall { stand = counter + t.on.front * (BuyerBefore + 0.12f * (n % 3)) + t.on.Side * aside, heading = (-t.on.front - t.on.Side * aside * 0.25f).normalized, from = begins, to = begins + BuyerStays, doing = Doing.Market, pose = CrowdPose.Buying, why = "market", spot = spot });
            }
        }
    }

    static void Water(in SquareThing t, List<TownCall> calls)
    {
        foreach (var (from, turn) in new[] { (11.5f, 0.35f), (8f, -0.6f), (16.75f, 1.3f) })
        {
            var at = AtTheWater(t, turn);
            calls.Add(new TownCall { stand = at, heading = (t.on.mid - at).normalized, from = from, to = from + AtTheSpout, doing = Doing.Errand, pose = CrowdPose.AtWork, why = "errand" });
        }
    }

    static void Seat(in SquareThing t, List<TownCall> calls)
    {
        bool tree = t.kind == SquareKind.TreeBench;
        foreach (var (from, hand) in new[] { (11.25f, -1f), (17.25f, 1f) })
        {
            var way = tree && hand > 0f ? t.on.Side : t.on.front;
            var seat = tree ? t.on.mid + way * 1.36f : t.on.mid + t.on.Side * (hand * 0.42f) + way * 0.12f;
            calls.Add(new TownCall { stand = seat, heading = way, from = from, to = from + 2f, doing = Doing.Linger, pose = CrowdPose.Sitting, seated = true, why = "rest" });
        }
    }
}
