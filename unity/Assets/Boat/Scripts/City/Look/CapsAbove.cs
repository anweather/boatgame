using System;
using System.Collections.Generic;
using UnityEngine;

// The second level of a city drawn and made solid (#1794, CityPlan.above): each great cap with its deck and stair, each bridge, each room under a cap and the queen, a building kit recipe each among the city's other buildings (CityBlocks), so that they thin out with distance as those do; and what a body meets there, the very boxes its ways were walked over (CityAboveSolids). The queen stands in her plot's place, which draws no other building.
public static class CapsAbove
{
    public sealed class Said
    {
        public int caps, bridges, rooms;

        public override string ToString() => $"above the streets: {caps} great caps, {bridges} bridges, {rooms} rooms";
    }

    public static Said Lay(CityPlan plan, CityBlocks blocks, Func<Vector2, float> ground)
    {
        var said = new Said();
        if (plan.above is not { } c || KitBuildings.Own(plan.theme.kit, k => k.above) is not { } kit) return said;
        void Stood(KitRecipe r, Vector3 at, List<AboveBox> solid)
        {
            blocks.kits.Add(new CityBlocks.Laid(r, at, Quaternion.identity, false));
            if (solid != null) blocks.held[blocks.kits.Count - 1] = solid.ConvertAll(b => (b.centre - at, b.size, b.turn));
        }
        for (int k = 0; k < c.caps.Count; k++)
        {
            var at = new Vector3(c.caps[k].at.x, c.feet[k], c.caps[k].at.y);
            Func<Vector2, float> under = p => ground(c.caps[k].at + p) - at.y;
            Stood(kit.stem(c, k, under), at, c.Decked(k) ? CityAboveSolids.OfDeck(c, k) : CityAboveSolids.OfAStem(c, k));
            said.caps++;
        }
        foreach (var s in c.spans) Stood(kit.bridge(s), s.a, CityAboveSolids.OfSpan(s));
        foreach (var r in c.rooms) Stood(kit.room(r), r.at, CityAboveSolids.OfRoom(r));
        var hers = CityAboveSolids.OfDeck(c, CityAbove.Queen);
        hers.AddRange(CityAboveSolids.OfTheQueensStair(c));
        Stood(kit.great(c, p => ground(c.queenAt + p) - c.queenFloor), new Vector3(c.queenAt.x, c.queenFloor, c.queenAt.y), hers);
        (said.bridges, said.rooms) = (c.spans.Count, c.rooms.Count);
        return said;
    }
}
