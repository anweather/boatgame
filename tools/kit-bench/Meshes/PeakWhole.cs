using System.Linq;
using UnityEngine;

// The city above the clouds as the game stands it, for the bench to picture (`scene peak-whole`): the hanging side and upon it the crown (TownSpots.Upon), one plan in the hanging side's own metres with both their people and lamps, on the peak's one rock (RockLaid).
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
        return plan;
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
