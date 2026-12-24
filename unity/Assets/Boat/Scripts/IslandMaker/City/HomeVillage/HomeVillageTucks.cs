using System.Collections.Generic;
using UnityEngine;

// The plants tucked at the feet of the starting village's huts (HomeVillageGround).
public static partial class HomeVillageGround
{
    public enum TuckKind { Fern, Bush, Flowering, Screwpine }

    public struct Tuck
    {
        public Vector2 at;
        public float size, turn;
        public TuckKind kind;
        public int hut;
    }

    public static List<Tuck> Tucked(HomeVillagePlan plan)
    {
        var list = new List<Tuck>();
        foreach (var h in plan.huts)
        {
            if (h.form == HomeForm.Shed) continue;
            float reach = h.Round ? h.Radius : Mathf.Max(h.wide, h.deep) * 0.5f;
            int n = Mathf.Max(8, Mathf.CeilToInt(2f * Mathf.PI * (reach + TuckTo) / TuckEvery));
            for (int k = 0; k < n; k++)
            {
                float turn = h.doorTo + 360f * k / n + 12f * U(plan, h.index, k, 1);
                if (Mathf.Abs(Mathf.DeltaAngle(turn, h.doorTo)) < TuckDoorTurn) continue;
                if (U01(plan, h.index, k, 2) > TuckShare) continue;
                var way = HomeVillageSite.Compass(turn);
                var at = Edge(h, way, Mathf.Lerp(TuckFrom, TuckTo, U01(plan, h.index, k, 3)));
                for (int tried = 1; tried < TuckTries && !Free(plan, h, at); tried++)
                    at = Edge(h, HomeVillageSite.Compass(turn + 10f * U(plan, h.index, k, 10 + tried)), Mathf.Lerp(TuckHug, TuckTo, U01(plan, h.index, k, 20 + tried) * (1f - tried / (float)TuckTries)));
                if (!Free(plan, h, at)) continue;
                var hugAt = Edge(h, HomeVillageSite.Compass(turn + 180f / n), Mathf.Lerp(TuckHug, TuckFrom, U01(plan, h.index, k, 30)));
                if (U01(plan, h.index, k, 31) < TuckHugShare && Free(plan, h, hugAt))
                    list.Add(new Tuck { at = hugAt, hut = h.index, kind = U01(plan, h.index, k, 32) < 0.7f ? TuckKind.Fern : TuckKind.Bush, size = Mathf.Lerp(0.35f, 0.7f, U01(plan, h.index, k, 33)), turn = 360f * U01(plan, h.index, k, 34) });
                bool back = Mathf.Abs(Mathf.DeltaAngle(turn, h.doorTo)) > 120f;
                float pick = U01(plan, h.index, k, 4);
                var kind = back ? (pick < 0.12f ? TuckKind.Screwpine : pick < 0.75f ? TuckKind.Fern : TuckKind.Bush) : pick < 0.4f ? TuckKind.Fern : pick < 0.75f ? TuckKind.Bush : TuckKind.Flowering;
                float size = Mathf.Lerp(0.45f, 1.1f, U01(plan, h.index, k, 5));
                if (kind == TuckKind.Screwpine) size = Mathf.Lerp(0.8f, 1.2f, U01(plan, h.index, k, 5));
                list.Add(new Tuck { at = at, hut = h.index, kind = kind, size = size, turn = 360f * U01(plan, h.index, k, 6) });
            }
        }
        return list;
    }

    static Vector2 Edge(HomeHut h, Vector2 way, float out_)
    {
        float lo = 0f, hi = Mathf.Max(h.wide, h.deep) + 2f;
        for (int k = 0; k < 24; k++)
        {
            float mid = (lo + hi) * 0.5f;
            if (h.Outside(h.at + way * mid) < out_) lo = mid;
            else hi = mid;
        }
        return h.at + way * lo;
    }

    public static bool Free(HomeVillagePlan plan, HomeHut mine, Vector2 at)
    {
        foreach (var h in plan.huts)
        {
            if (h.Outside(at) < 0.2f) return false;
            if ((at - h.Door).magnitude < TuckDoorClear || (at - h.DoorOut).magnitude < TuckDoorClear) return false;
            if (h.raise == HomeRaise.Stilts && HomeWay.Segment(at, h.Door, h.stepFoot) < 1f) return false;
        }
        foreach (var w in plan.ways)
            if (w.Distance(at) < w.wide * 0.5f + TuckWayClear) return false;
        foreach (var t in plan.things)
            if (!t.inside && t.Past(at) < TuckThingClear) return false;
        foreach (var p in plan.pieces)
            if (p.kind != HomePieceKind.WalkInHut && p.Outside(at) < TuckPieceClear) return false;
        foreach (var s in plan.shore)
            if (s.Outside(at) < TuckPieceClear) return false;
        foreach (var c in plan.clearings)
            if (c.hut < 0 && (at - c.at).magnitude < c.round) return false;
        foreach (var w in plan.site.washUp)
            if ((at - w).magnitude < HomeVillage.WashUpClear + 0.5f) return false;
        return plan.Ground(at) > SeaLine + 0.6f;
    }

    static float U01(HomeVillagePlan plan, int hut, int k, int salt) => Seeded.Unit(plan.site.seed * 977 + hut * 131 + salt, Salt + k);

    static float U(HomeVillagePlan plan, int hut, int k, int salt) => U01(plan, hut, k, salt) * 2f - 1f;
}
