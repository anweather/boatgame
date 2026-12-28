using System.Linq;
using UnityEngine;

// The city above the clouds as the game stands it, for the bench to picture (`scene peak-whole`): the hanging side and upon it the crown (TownSpots.Upon), one plan in the hanging side's own metres with both their people and lamps, on the peak's one rock, its two wings of sailcloth on their rack and whatever is flown (BENCH_WING=x,y,z,heading,bank,nose,runs,wet;...) (RockLaid).
public static class PeakWhole
{
    public const string Key = "peak-whole";

    static SettlementBuilding Lifted(SettlementBuilding b, Vector3 by) => new(b.at + new Vector2(by.x, by.z), b.front, b.wide, b.deep, b.floor + by.y, b.eaves, b.rise, b.wall, b.roof, b.lean, b.chimney, b.seed, b.household, b.walling, b.kit, b.mirrored, b.sideOn, b.doorOff, b.porch);

    static SettlementPlan Plan(MadePlace town, MadePlace crown, Vector3 by)
    {
        var plan = new SettlementPlan(Key);
        plan.buildings.AddRange(town.Plan.buildings);
        plan.pieces.AddRange(town.Plan.pieces);
        plan.buildings.AddRange(crown.Plan.buildings.Select(b => Lifted(b, by)));
        plan.pieces.AddRange(crown.Plan.pieces.Select(p => (p.recipe, p.corner + by, p.turn)));
        Wings(plan);
        return plan;
    }

    static void Wings(SettlementPlan plan)
    {
        var lent = PeakHangingGround.Wings;
        plan.pieces.Add((WingMade.Racked(lent.rackYaw), lent.rack, 0f));
        for (int i = 0; i < WingKeeping.Wings; i++) plan.pieces.Add((WingMade.Folded("wing " + i, lent.rackYaw), lent.Peg(i) - Vector3.up * 1.18f, 0f));
        foreach (string said in (System.Environment.GetEnvironmentVariable("BENCH_WING") ?? "").Split(';').Where(s => s.Length > 0))
        {
            var f = said.Split(',').Select(v => float.Parse(v, System.Globalization.CultureInfo.InvariantCulture)).ToArray();
            var (_, up, ahead) = WingFlight.FrameOf(f[3] * Mathf.Deg2Rad, f[4], f[5]);
            plan.pieces.Add((WingMade.Flown("flown " + said, Quaternion.LookRotation(ahead, up), f[6], f[7]), new Vector3(f[0], f[1], f[2]), 0f));
        }
    }

    public static MadePlace Place()
    {
        MadePlace town = PlaceList.Find(PeakHanging.Key).InPlay, crown = PlaceList.Find(PeakCrown.Key).InPlay;
        var by = TownSpots.OffOf(PeakCrown.Key);
        return new MadePlace(Key, () => Plan(town, crown, by), () => new PeakHangingGround())
        {
            isle = town.isle, dress = town.dress, glows = town.glows.Concat(crown.glows).ToArray(),
            folk = hour => town.folk(hour).Concat(crown.folk(hour).Select(p => new PlacePerson(p.at + by, p.turn, p.pose, p.number + 100, p.tall, p.cloth, p.old, p.dress))),
        };
    }
}
