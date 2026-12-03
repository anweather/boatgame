// The ship's plan as JSON for its drawing (B260; `sailing.dll plan`, read by tools/measure/boats/ship-plan.py): the hull's outline at each height and station, every room with its blocks and places, the stairs, doors, masts and yards, the crow's nest, the rope ladders, the pole over the bow, the oar ports, the rowing places, the wheel, the windows, portholes and beds, the rails and the weights, all from ShipPlan's own numbers.
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using UnityEngine;

public static class ShipPlanJson
{
    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    static string N(float v) => float.IsInfinity(v) ? "null" : v.ToString("0.###", Inv);
    static string V(Vector3 v) => $"[{N(v.x)},{N(v.y)},{N(v.z)}]";
    static string S(string s) => "\"" + s.Replace("\"", "'") + "\"";
    static string B(ShipPlan.Box b) => $"[{N(b.xMin)},{N(b.zMin)},{N(b.xMax)},{N(b.zMax)}]";
    static string L(IEnumerable<string> items) => "[" + string.Join(",", items) + "]";

    public static string Of()
    {
        var d = ShipPlan.Lines;
        var j = new StringBuilder("{");
        var stations = new List<string>();
        for (float z = ShipPlan.Stern; z <= ShipPlan.Bow + 1e-3f; z += 0.25f)
        {
            var widths = new List<string>();
            for (float y = HullPlan.BottomAt(d, z); y <= HullPlan.TopAt(d, z) + 1e-3f; y += 0.1f) widths.Add($"[{N(y)},{N(HullPlan.HalfWidthAt(d, z, y))}]");
            stations.Add($"{{\"z\":{N(z)},\"top\":{N(HullPlan.TopAt(d, z))},\"bottom\":{N(HullPlan.BottomAt(d, z))},\"half\":{N(HullPlan.HalfWidth(d, z))},\"widths\":{L(widths)}}}");
        }
        j.Append($"\"stations\":{L(stations)},");
        j.Append($"\"length\":{N(ShipPlan.Length)},\"beam\":{N(ShipPlan.Breadth)},\"depth\":{N(ShipPlan.Depth)},\"keel\":{N(ShipPlan.KeelDepth)},\"keelLength\":{N(ShipPlan.KeelLength)},\"waterline\":{N(ShipPlan.Waterline)},\"draft\":{N(ShipPlan.Draft)},");
        j.Append($"\"mainDeck\":{N(ShipPlan.MainDeck)},\"lowerDeck\":{N(ShipPlan.LowerDeck)},\"wheelDeck\":{N(ShipPlan.WheelDeck)},\"foreDeck\":{N(ShipPlan.ForeDeck)},\"deckThick\":{N(ShipPlan.DeckThick)},\"rail\":{N(ShipPlan.Rail)},\"wall\":{N(ShipPlan.Wall)},\"tall\":{N(ShipPlan.Tall)},\"eye\":{N(ShipPlan.Eye)},");
        j.Append($"\"breakZ\":{N(ShipPlan.Break)},\"forecastle\":{N(ShipPlan.Forecastle)},\"cabinEnd\":{N(ShipPlan.CabinEnd)},\"foreDeckEnd\":{N(ShipPlan.ForeDeckEnd)},\"stern\":{N(ShipPlan.Stern)},\"bow\":{N(ShipPlan.Bow)},");
        j.Append($"\"mass\":{N(ShipPlan.Mass)},\"centre\":{N(ShipPlan.CentreOfMass)},\"sailArea\":{N(ShipPlan.SailAreaAll)},\"sailHeight\":{N(ShipPlan.SailHeight)},");
        j.Append("\"rooms\":" + L(ShipPlan.Rooms.Select(r => $"{{\"name\":{S(r.name)},\"deck\":{S(r.deck.ToString())},\"floor\":{N(r.floor)},\"ceiling\":{N(r.ceiling)},\"aft\":{N(r.aft)},\"fore\":{N(r.fore)},\"blocks\":{L(r.blocks.Select(B))},\"rounds\":{L(r.rounds.Select(V))},\"places\":{L(r.places.Select(p => $"{{\"name\":{S(p.name)},\"at\":{V(p.at)}}}"))}}}")) + ",");
        j.Append("\"stairs\":" + L(ShipPlan.Stairs.Select(s => $"{{\"name\":{S(s.name)},\"foot\":{V(s.foot)},\"head\":{V(s.head)},\"risers\":{s.risers},\"width\":{N(s.width)},\"rise\":{N(s.Rise)},\"going\":{N(s.Going)},\"pitch\":{N(s.Pitch)}}}")) + ",");
        j.Append("\"doors\":" + L(ShipPlan.Doors.Select(o => $"{{\"name\":{S(o.name)},\"x\":{N(o.x)},\"z\":{N(o.z)},\"width\":{N(o.width)},\"high\":{N(o.high)},\"floor\":{N(o.one.floor)}}}")) + ",");
        j.Append("\"masts\":" + L(ShipPlan.Masts.Select(m => $"{{\"name\":{S(m.name)},\"z\":{N(m.z)},\"diameter\":{N(m.diameter)},\"foot\":{N(m.Foot)},\"truck\":{N(m.truck)},\"sail\":{N(ShipPlan.SailArea(m))},\"yards\":{L(m.yards.Select(y => $"[{N(y.high)},{N(y.length)}]"))}}}")) + ",");
        j.Append($"\"nest\":{{\"floor\":{N(ShipPlan.NestFloor)},\"radius\":{N(ShipPlan.NestRadius)},\"z\":{N(ShipPlan.MainMast.z)}}},\"sailFoot\":{N(ShipPlan.MainDeck + ShipPlan.SailFoot)},");
        j.Append("\"ladders\":" + L(ShipPlan.Ladders.Select(l => $"{{\"foot\":{V(l.foot)},\"head\":{V(l.head)}}}")) + ",");
        j.Append($"\"bowsprit\":{{\"heel\":{V(ShipPlan.BowspritHeel)},\"tip\":{V(ShipPlan.BowspritTip)},\"diameter\":{N(ShipPlan.BowspritDiameter)}}},");
        j.Append("\"ports\":" + L(ShipPlan.OarPorts().Select(V)) + $",\"portHigh\":{N(ShipPlan.PortHigh)},\"portWide\":{N(ShipPlan.PortWide)},");
        j.Append("\"rowing\":" + L(ShipPlan.RowingPlaces.Select(V)) + $",\"seat\":[{N(ShipPlan.SeatWide)},{N(ShipPlan.SeatDeep)}],");
        j.Append($"\"wheel\":{{\"at\":{V(ShipPlan.Wheel)},\"diameter\":{N(ShipPlan.WheelDiameter)},\"helm\":{V(ShipPlan.Helm)},\"eye\":{V(ShipPlan.HelmEye)}}},");
        j.Append("\"windows\":" + L(ShipPlan.SternWindows.Select(o => $"{{\"at\":{V(o.middle)},\"wide\":{N(o.wide)},\"high\":{N(o.high)}}}")) + ",");
        j.Append("\"portholes\":" + L(ShipPlan.Portholes.Select(o => $"{{\"at\":{V(o.middle)},\"wide\":{N(o.wide)}}}")) + ",");
        j.Append("\"beds\":" + L(ShipPlan.Beds.Select(B)) + $",\"bedLow\":{N(ShipPlan.BedLow)},\"bedHigh\":{N(ShipPlan.BedHigh)},");
        j.Append("\"hatch\":" + $"[{N(-ShipPlan.HatchHalf)},{N(ShipPlan.HatchAft)},{N(ShipPlan.HatchHalf)},{N(ShipPlan.HatchFore)}],");
        j.Append("\"rails\":" + L(ShipPlan.Rails().Select(r => $"[{V(r.a)},{V(r.b)}]")) + ",");
        j.Append("\"weights\":" + L(ShipPlan.Weights.Select(p => $"[{S(p.name)},{N(p.mass)},{N(p.high)}]")));
        j.Append("}");
        return j.ToString();
    }
}
