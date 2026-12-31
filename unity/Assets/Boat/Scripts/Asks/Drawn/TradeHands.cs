using System.Collections.Generic;
using UnityEngine;

// What an empty hand is on at a board, a stall or a heap of fallen coins (#1560, #1564, D7): of all that can be closed on within reach, the one the look passes nearest for its size, the aim ring on it; the hand that closes tells the host what it saw (TradeDeed). Nothing here knows a button or writes a word. A loose thing the look passes nearer keeps the hand (LooseThings.Others), and a full hand, or one that holds its purse open, is on nothing. What moves (a friend's palm, a villager's, the ship's strongbox) is handed in each frame; aboard, only what is aboard counts.
public sealed class TradeHands
{
    public const float Reach = 1f;

    public readonly struct On
    {
        public readonly Vector3 at;
        public readonly float round;
        public readonly TradeDeed deed;
        public readonly bool aboard;

        public On(Vector3 at, float round, TradeDeed deed, bool aboard = false)
        {
            this.aboard = aboard;
            this.at = at;
            this.round = round;
            this.deed = deed;
        }
    }

    public readonly List<On> all = new();
    readonly List<On> now = new();
    bool pointed;

    public float OffOf(Transform eye, float reach) => Best(eye, reach, out float off) >= 0 ? off : float.PositiveInfinity;

    void Within(IReadOnlyList<On> some, bool aboard)
    {
        for (int k = 0; k < some.Count; k++)
            if (!aboard || some[k].aboard) now.Add(some[k]);
    }

    int Best(Transform eye, float reach, out float off) => Best(now, eye, reach, out off);

    public static int Best(IReadOnlyList<On> all, Transform eye, float reach, out float off)
    {
        int best = -1;
        float least = 1f;
        off = float.PositiveInfinity;
        for (int k = 0; k < all.Count; k++)
        {
            if (!LooseThings.Toward(eye, all[k].at, all[k].at + Vector3.up * 0.01f, reach, out _, out float o) || o / all[k].round >= least) continue;
            least = o / all[k].round;
            off = o;
            best = k;
        }
        return best;
    }

    public bool Step(IReadOnlyList<On> moving, bool atHip, out TradeDeed deed)
    {
        deed = default;
        now.Clear();
        bool aboard = Crews.Here is { Aboard: true };
        Within(all, aboard);
        Within(moving, aboard);
        var s = Crews.Here;
        if (pointed && s != null) s.LooseAt = null;
        pointed = false;
        var cam = Camera.main;
        var things = LooseThings.Instance;
        if (s == null || cam == null || things == null || atHip || s.Hanging || s.Diving || s.Swimming || s.Carrying != 0) return false;
        bool Free(int h) => things.InHand(h) == null && !s.Holds(h) && s.PurseHand != h;
        if (!Free(0) && !Free(1)) return false;
        int on = Best(cam.transform, s.ArmsReach + Reach, out _);
        if (on < 0) return false;
        s.LooseAt = now[on].at;
        pointed = true;
        for (int h = 0; h < 2; h++)
        {
            if (!s.Closed(h) || !Free(h)) continue;
            var d = now[on].deed;
            deed = new TradeDeed(d.act, d.place, d.what, d.count, d.coins, d.trade, h);
            return true;
        }
        return false;
    }
}
