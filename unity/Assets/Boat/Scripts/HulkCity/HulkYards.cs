using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The berths a city of hulks keeps for everybody (#1794): where a ship went down her neighbours left her place, and in it lies a hulk grown over with grass, open at the stern so one steps onto the green from the row, or a deck for children with a tub for toy boats, or a finger between gardens planted in old boats. Which, and in which row, the recipe says.
public enum HulkYardKind { Green, Play, Gardens }

public sealed class HulkYard
{
    public const float GreenLong = 23f, GreenUp = HulkLanding.StreetUp + 0.22f;

    public string name;
    public HulkYardKind kind;
    public HulkWay way;
    public Vector2 at;
    public float angle;

    public (Vector2 at, float angle, float length) Lies => (at, angle, GreenLong);

    public static float Wide(HulkYardKind kind) => kind switch { HulkYardKind.Green => 7.9f, HulkYardKind.Play => 8f, _ => 9.4f };

    public static HulkYard Laid(HulkPack pack, HulkPack.Tier t, HulkYardRecipe of, float angle)
    {
        var y = new HulkYard { name = of.name, kind = of.kind, angle = angle, at = pack.fan.At(angle, t.z1 + 0.12f - GreenLong * 0.5f) };
        var (kind, half, clear, up, deep) = of.kind switch
        {
            HulkYardKind.Green => (HulkWayKind.Deck, 2.7f, 1.5f, GreenUp + 0.1f, GreenLong - 3f),
            HulkYardKind.Play => (HulkWayKind.Quay, 3.6f, 1f, HulkLanding.StreetUp, 12f),
            _ => (HulkWayKind.Quay, 1.3f, 0.9f, HulkLanding.StreetUp, 17f),
        };
        y.way = new HulkWay(of.name, kind, half, clear, up, pack.fan.Across(angle, t.z1 - deep, t.z1));
        pack.plan.ways.Add(y.way);
        pack.plan.places.Add(new HulkPlace(of.name, of.kind == HulkYardKind.Gardens ? HulkUse.Garden : HulkUse.Green, y.way.line[0], 3f));
        return y;
    }

    public static void Pieces(HulkPack pack, HulkSwell swell, Action<KitRecipe, Vector3, float> put)
    {
        int n = 0;
        foreach (var y in pack.yards.Where(y => y.kind != HulkYardKind.Green))
        {
            void On(KitRecipe r, float aside, float along, float turn, bool afloat = false)
            {
                Vector2 way = (y.way.line[^1] - y.way.line[0]).normalized, at = y.way.line[0] + way * along + new Vector2(way.y, -way.x) * aside;
                put(r, new Vector3(at.x, swell.At(at.y) + (afloat ? 0f : HulkLanding.StreetUp + 0.03f), at.y), turn + Mathf.Atan2(way.x, way.y) * Mathf.Rad2Deg);
                n++;
            }
            if (y.kind == HulkYardKind.Gardens)
            {
                for (int k = 0; k < 6; k++) On(HulkLandingTown.Garden(20 + n), (k % 2 * 2 - 1) * 2.85f, 2.6f + 5.3f * (k / 2), k % 2 == 0 ? 3f : 177f, true);
                continue;
            }
            On(HulkLandingTown.RegattaTub(), 0f, 1.6f, 0f);
            On(HulkLandingTown.SeeSaw(), -2.2f, 6.4f, 74f);
            On(HulkLandingTown.Wheel(), 2.5f, 5.2f, 200f);
            On(HulkLandingTown.TurnedBoat(), 2.4f, 8.2f, 264f);
            On(HulkLandingTown.Tubs(n), -2.5f, 9.8f, 90f);
        }
        foreach (var w in pack.plan.ways.Where(w => w.kind == HulkWayKind.Row && w.half >= 1.8f))
            foreach (float side in new[] { -1f, 1f })
                for (float s = 5f + 3f * side; s < HulkLanding.LengthOf(w.line) - 3f; s += 6.1f, n++)
                    if (RigShapes.U(n, w.name.Length, 641) < 0.4f) Tubs(pack.plan, w, s, side, n, swell, put);
    }

    static void Tubs(HulkLandingPlan p, HulkWay w, float s, float side, int n, HulkSwell swell, Action<KitRecipe, Vector3, float> put)
    {
        var on = HulkLanding.Along(w.line, s, out var way);
        var out_ = new Vector2(way.y, -way.x) * side;
        var at = on + out_ * (w.half - 0.42f);
        foreach (float off in new[] { -0.8f, 0f, 0.8f })
        {
            var q = at + way * off;
            if (p.OffClear(q) < 0.3f || p.OffHulls(q) < 0.3f || p.ways.Any(o => o.Afloat && o != w && SettlementSums.Nearest(o.line, q, out _) < o.half + 0.6f)) return;
            if (p.buildings.Any(b => b.kit != HulkLandingKit.Flagship && Vector2.Distance(HulkLanding.DoorOf(b), q) < 1.8f)) return;
        }
        put(HulkLandingTown.Tubs(n), new Vector3(at.x, HulkLandingWorks.Level(w, s) + swell.At(at.y), at.y), Mathf.Atan2(-out_.x, -out_.y) * Mathf.Rad2Deg);
    }
}
