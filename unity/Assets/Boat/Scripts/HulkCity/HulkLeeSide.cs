using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The lee side of a city of hulks (#1794): the quay with a ship's berth at the end of its finger, the basin of quiet water with its walks, its mouth and the bridge high enough for a boat, what burns on a float of its own downwind, the boats, and the places people go to.
public sealed class HulkLeeSide
{
    public const int LivedIn = 3;
    readonly HulkPack pack;

    public HulkLeeSide(HulkPack pack) => this.pack = pack;

    public void Landing()
    {
        var last = pack.tiers.Where(t => t.of.lee).OrderBy(t => t.z0).Last();
        float street = last.of.street, near = pack.recipe.basin.off, far = Mathf.Min(near + pack.recipe.basin.wide, last.End(-pack.smoke) - Mathf.Abs(street) - 6f), basinAt = street - pack.smoke * (near + far) * 0.5f;
        pack.basinWide = pack.recipe.basin.wide > 0f ? far - near : 0f;
        pack.basinDeep = last.z1 - last.z0;
        var quay = pack.recipe.pack.quay;
        float up = HulkLanding.QuayUp;
        if (pack.basinWide > 0f)
        {
            float a = pack.fan.Angle(basinAt, last.z0), wide = pack.basinWide * 0.5f / pack.Round(last), walk = 1.5f / pack.Round(last);
            pack.basin = pack.fan.At(a, (last.z0 + last.z1) * 0.5f);
            last.open.Add((a - wide - 2f * walk, a + wide + 2f * walk));
            foreach (float side in new[] { -1f, 1f })
                pack.Way(HulkPack.BasinWalk + (side > 0f ? ", east" : ""), HulkWayKind.Quay, 1.5f, 0.8f, up, pack.fan.Across(a + side * (wide + walk), last.z0, last.z1));
            float mouth = a + pack.smoke * -0.16f * wide, gap = pack.recipe.basin.mouth, reach = pack.fan.reach + pack.quayAt - HulkLanding.FlagAt.y;
            pack.basinMouth = pack.fan.At(mouth, pack.quayAt);
            pack.Way(HulkPack.Quay + ", past the basin", HulkWayKind.Quay, quay, 1.6f, up, pack.fan.Row(-pack.smoke * last.End(-pack.smoke), mouth * reach - pack.smoke * gap, pack.quayAt));
            pack.Way(HulkPack.Quay, HulkWayKind.Quay, quay, 1.6f, up, pack.fan.Row(mouth * reach + pack.smoke * gap, pack.smoke * last.End(pack.smoke), pack.quayAt));
            float over = pack.quayAt - quay + 1.5f, run = 5.4f, r = pack.fan.reach + over - HulkLanding.FlagAt.y;
            Vector2 B(float d) => pack.fan.At(mouth + d / r, over);
            pack.plan.ways.Add(new HulkWay(HulkPack.BoatBridge, HulkWayKind.Gangway, 1.05f, 0.9f, new[] { B(-gap - run), B(-gap + 0.3f), B(gap - 0.3f), B(gap + run) }, new[] { up, up + 1.95f, up + 1.95f, up }));
        }
        else pack.Way(HulkPack.Quay, HulkWayKind.Quay, quay, 1.6f, up, pack.fan.Row(-last.west, last.east, pack.quayAt));
        float pier = pack.fan.Angle(street, pack.quayAt), out_ = pack.quayAt + quay;
        pack.Way(HulkLanding.FingerName, HulkWayKind.Quay, 1.9f, 1.1f, up - 0.1f, pack.fan.Across(pier, out_, out_ + 30f));
        pack.Way("the ship's berth", HulkWayKind.Quay, 2.6f, 1.3f, up, pack.fan.Row(street - 17f, street + 17f, out_ + 32.6f));
        pack.landing = pack.fan.At(pier, out_ + 26f);
        pack.berth = pack.fan.At(pier, out_ + 40f);
        float boats = pack.fan.Angle(street + pack.smoke * 26f, pack.quayAt);
        pack.Way("the boatmen's finger", HulkWayKind.Quay, 1.2f, 0.7f, up - 0.12f, pack.fan.Across(boats, out_, out_ + 17f));
        if (pack.recipe.pack.yard > 0f) Yard(street + pack.smoke * pack.recipe.pack.yard, out_);
    }

    void Yard(float aside, float edge)
    {
        float a = pack.fan.Angle(aside, pack.quayAt);
        pack.Way(HulkPack.BreakersWay, HulkWayKind.Quay, 2.2f, 1.4f, HulkLanding.QuayUp + 0.1f, pack.fan.Across(a, edge, edge + HulkDock.Off));
        pack.dock = new HulkDock(pack.fan.At(a, edge + HulkDock.Off + 0.1f + CityThemes.YardDeep * 0.5f), -pack.fan.Aft(a));
    }

    public void Burning()
    {
        var last = pack.tiers.Where(t => t.of.lee).OrderBy(t => t.z0).First();
        float side = pack.smoke, z = last.rowAt, edge = last.End(side) + 2f * pack.recipe.pack.walk, up = HulkLanding.LowUp + 0.3f;
        const float away = 15f;
        pack.Way("the fire plank", HulkWayKind.Fire, 0.85f, 0.55f, up, pack.fan.Row(side * edge, side * (edge + away), z));
        float a = pack.fan.Angle(side * (edge + away + 1.8f), z);
        var ships = pack.recipe.works.Select(HulkLanding.Plan.Hull).ToList();
        float long_ = ships.Sum(b => b.wide + 1.6f) + 2f, at = z - long_ * 0.5f + 1.8f;
        pack.Way(HulkPack.FireFloat, HulkWayKind.Fire, 1.8f, 0.9f, up + 0.1f, pack.fan.Across(a, z - long_ * 0.5f, z + long_ * 0.5f));
        foreach (var like in ships)
        {
            var out_ = pack.fan.Side(a) * side;
            var centre = pack.fan.At(a, at + like.wide * 0.5f) + out_ * (1.8f + 0.9f + like.deep * 0.5f);
            at += like.wide + 1.6f;
            HulkLanding.Add(pack.plan, like.kit, centre, -out_, like.wide, like.deep, HulkLandingKit.Freeboard(like.kit), like.rise, like.wall, like.lean, like.chimney, false, new SettlementHousehold("works", like.household.name, false, CottageTrade.Labourer, Standing.Middle));
            pack.moored.Add(new HulkPack.Moored(like.household.name, HulkPack.FireFloat, HulkRank.Lived, 0));
        }
    }

    public void Boats()
    {
        int n = 0;
        void Boat(Vector2 at, Vector2 way, int kind)
        {
            if (pack.dock is { } dock && dock.OffPlot(at) < 1.6f || pack.plan.OffHulls(at) < 1.1f || pack.plan.OffDeck(at) < 0.75f || pack.plan.boats.Any(b => Vector2.Distance(b.at, at) < 2.1f)) return;
            pack.plan.boats.Add((at, Mathf.Atan2(way.x, way.y) * Mathf.Rad2Deg + 8f * (pack.U(n, 71) - 0.5f), kind));
            n++;
        }
        foreach (var w in pack.plan.ways.Where(w => w.kind == HulkWayKind.Quay && (w.name.StartsWith(HulkPack.BasinWalk) || w.name == HulkLanding.FingerName || w.name == "the boatmen's finger")))
        {
            float length = HulkLanding.LengthOf(w.line);
            for (float s = 3.4f; s < length - 2f; s += 4.9f)
                foreach (float side in new[] { -1f, 1f })
                {
                    var on = HulkLanding.Along(w.line, s, out var way);
                    var out_ = new Vector2(way.y, -way.x) * side;
                    int kind = w.name.StartsWith(HulkPack.BasinWalk) ? pack.U(n, 72) < 0.45f ? LivedIn : (int)(1.99f * pack.U(n, 75)) : (int)(2.99f * pack.U(n, 72));
                    Boat(on + out_ * (w.half + (kind >= 2 ? 1.3f : 1.05f)), way, kind);
                }
        }
        if (pack.basinWide > 0f)
            foreach (var (x, z, many) in new[] { (-0.24f, 0.2f, 5), (0.22f, 0.27f, 4), (-0.02f, -0.12f, 5), (0.26f, -0.27f, 3), (-0.27f, -0.33f, 3) })
                for (int k = 0; k < many; k++)
                {
                    var on = pack.basin + new Vector2(x * pack.basinWide + 2.3f * (k - (many - 1) * 0.5f), z * pack.basinDeep + 0.7f * (pack.U(n + k, 76) - 0.5f));
                    Boat(on, new Vector2(0.4f * x, k % 2 == 0 ? 1f : -1f), k % 2 == 0 ? LivedIn : 1);
                }
    }

    public void Places()
    {
        void P(string name, HulkUse use, Vector2 at, float reach = 3f) => pack.plan.places.Add(new HulkPlace(name, use, at, reach));
        P("the market", HulkUse.Square, HulkLanding.FlagAt, 10f);
        P("the landing", HulkUse.Square, pack.landing, 9f);
        P("the ship's berth", HulkUse.Square, pack.berth, 24f);
        if (pack.basinWide > 0f) P("the basin", HulkUse.Square, pack.basin, pack.basinWide * 0.5f);
        var finger = pack.plan.Way("the boatmen's finger").line;
        P("the boatmen's steps", HulkUse.Watch, finger[^1], 3f);
        var fire = pack.plan.Way(HulkPack.FireFloat).line;
        P("the works", HulkUse.Works, (fire[0] + fire[1]) * 0.5f, 20f);
        if (pack.dock is { } dock) P("the breaking yard", HulkUse.Works, dock.Head, 3f);
        int k = 0;
        foreach (var w in pack.plan.ways.Where(w => w.kind is HulkWayKind.Row && w.half >= 1.8f || w.name == HulkPack.Quay).ToList())
        {
            float length = HulkLanding.LengthOf(w.line);
            for (float s = 14f; s < length - 6f; s += 62f, k++)
            {
                var on = HulkLanding.Along(w.line, s, out _);
                P($"the butt in {w.name}{(s > 20f ? ", " + (int)(s / 62f + 1) : "")}", HulkUse.Water, on);
            }
        }
    }
}
