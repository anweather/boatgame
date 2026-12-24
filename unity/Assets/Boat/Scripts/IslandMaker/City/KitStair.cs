using System.Collections.Generic;
using UnityEngine;

// A city kit's terrace stair (C137, the user, seeing C119's stills: "Draw real flights"): how each of the plan's stairs (TerraceFlights' flights and landings) is drawn, data in the kit (KitCity.stair), never a check of the city's kind. Laid, the bone kit's own vertebra stair laid on the drawn ground and carried down to it (C91). Stone, a stair of a kit's stones cut into the bank (the plan's ground cut under it, StairBed): each of the plan's steps (BoneKit.StairRiser up, StairTread along) drawn as DrawnEachStep steps of Rise over Going, each a solid block of the body stone from Footed under the ground below it to its tread, a slab of the tread stone on top with a Nosing over its riser, the top tread run on Overlap onto the landing; a cheek wall of the body stone Cheek thick down each side, CheekOver over its treads (RailedOver where the plan rails the flight) and never under the ground beside it, coped in the edge stone, its end blocks of the edge stone; each landing a block of the body stone under a slab of the tread stone at the landing's floor, a parapet along each edge the plan kerbs, Parapet high and never under the ground beside it. Where the ground as drawn lies lower than the head landing on the way from the street (MeetTheGround) or than the foot (FootRamp, no steeper than RampSlope), a ramp of the tread stone meets it, its collider with it (a ledge there stopped the walker). Missing, the stone stair in the missing look for a kit with none of its own (C109).
public sealed class KitStair
{
    public const int DrawnEachStep = 2;
    public const float Rise = BoneKit.StairRiser / DrawnEachStep, Going = BoneKit.StairTread / DrawnEachStep, Wide = BoneKit.StairWide;
    public const float Cheek = 0.35f, CheekOver = 0.45f, RailedOver = 0.95f, Coping = 0.08f, Slab = 0.06f, Nosing = 0.03f, Footed = 0.3f, Overlap = 0.15f, Parapet = 0.55f, Beside = 0.05f, OverTheGround = 0.05f;
    public const int RampLooks = 12;
    public const float RampSlope = 0.5f, RampLongest = 8f, RampSearch = 0.25f;
    public const string FlightType = "stone stair", LandingType = "stone landing";

    public readonly string body, tread, edge;
    public readonly bool cut;
    readonly System.Func<TerraceFlights.Flight, int, KitRecipe> laidFlight;
    readonly System.Func<TerraceFlights.Landing, int, KitRecipe> laidLanding;

    KitStair(string body, string tread, string edge, bool cut, System.Func<TerraceFlights.Flight, int, KitRecipe> flight, System.Func<TerraceFlights.Landing, int, KitRecipe> landing)
    {
        this.body = body;
        this.tread = tread;
        this.edge = edge;
        this.cut = cut;
        laidFlight = flight;
        laidLanding = landing;
    }

    public static KitStair Stone(string body, string tread, string edge) => new(body, tread, edge, true, null, null);

    public static KitStair Laid(System.Func<TerraceFlights.Flight, int, KitRecipe> flight, System.Func<TerraceFlights.Landing, int, KitRecipe> landing) => new(null, null, null, false, flight, landing);

    public static readonly KitStair Missing = Stone(CityLooks.Missing, CityLooks.Missing, CityLooks.Missing);

    public static KitStair Of(string kit) => kit != null ? KitBuildings.Own(kit, c => c.stair, c => For(c.footing, Undrawn.Marked)) : null;

    public static KitStair For(string footing, bool marked) => marked ? Missing : Stone(footing, footing, footing);

    public static bool Cuts(string kit) => Of(kit)?.cut == true;

    public KitRecipe Flight(string city, TerraceFlights.Flight f, int seed, System.Func<Vector2, float> ground)
    {
        if (!cut) return laidFlight(f, seed);
        var at = new Frame(f.Corner, f.Turn, ground);
        float run = f.Run, over = f.rail != 0 ? RailedOver : CheekOver;
        var r = new KitRecipe(city, FlightType, BuildingRole.Street, false, Wide, run, seed);
        int n = f.steps * DrawnEachStep;
        for (int j = 0; j < n; j++)
        {
            float z0 = (j - 0.5f) * Going, z1 = j == n - 1 ? run + Overlap : (j + 0.5f) * Going, top = (j + 1) * Rise;
            float under = Mathf.Min(top - Slab - Rise, at.Lowest(Cheek, Wide - Cheek, z0, z1) - Footed);
            KitBuildings.Slab(r, KitPart.Stair, body, new Vector3(Cheek, under, z0), new Vector3(Wide - Cheek, top - Slab, z1));
            KitBuildings.Slab(r, KitPart.Stair, tread, new Vector3(Cheek, top - Slab, z0 - Nosing), new Vector3(Wide - Cheek, top, z1));
            foreach (var (x0, x1, outside) in new[] { (0f, Cheek, -Beside), (Wide - Cheek, Wide, Wide + Beside) })
            {
                float high = Mathf.Max(top + over, at.Highest(outside, outside, z0, z1) + OverTheGround);
                float low = Mathf.Min(under, at.Lowest(outside, outside, z0, z1) - Footed);
                string stone = j == 0 || j == n - 1 ? edge : body;
                KitBuildings.Slab(r, KitPart.Wall, stone, new Vector3(x0, low, z0), new Vector3(x1, high - Coping, z1));
                KitBuildings.Slab(r, KitPart.Wall, edge, new Vector3(x0 - Nosing, high - Coping, z0), new Vector3(x1 + Nosing, high, z1));
            }
        }
        if (FootRamp(f, ground) is var (from, to)) Sloped(r, tread, from, to);
        r.Shut("a street of steps");
        return r;
    }

    public static void MeetTheGround(TerraceFlights.Way w, System.Func<Vector2, float> ground)
    {
        var t = w.stair;
        var head = w.landings[0];
        var o = TerraceFlights.Out(t);
        var top = new Vector2(t.top.x, t.top.z);
        var street = top - o * TerraceFlights.StreetIn;
        var to = top - o * (TerraceFlights.EdgeIn + TerraceFlights.Overlap);
        float streetY = Mathf.Min(ground(street), head.y), lowest = streetY;
        for (int k = 1; k < RampLooks; k++) lowest = Mathf.Min(lowest, ground(Vector2.Lerp(street, to, k / (float)RampLooks)));
        head.ramp = null;
        if (lowest >= head.y - TerraceFlights.RampFrom) return;
        head.ramp = (new Vector3(street.x, streetY, street.y), new Vector3(to.x, head.y, to.y));
    }

    public static (Vector3 from, Vector3 to)? FootRamp(TerraceFlights.Flight f, System.Func<Vector2, float> ground)
    {
        if (!f.foot) return null;
        float from = BoneKit.StairTread * 0.5f, d = TerraceFlights.PastTheFoot, under = ground(f.footAt - f.Up * d) - f.y0;
        if (under > -TerraceFlights.RampFrom) return null;
        while (-under > RampSlope * (d - from) && d < RampLongest)
        {
            d += RampSearch;
            under = Mathf.Min(0f, ground(f.footAt - f.Up * d) - f.y0);
        }
        return (new Vector3(Wide * 0.5f, under, -d), new Vector3(Wide * 0.5f, 0f, -from));
    }

    public static (Vector3 centre, Vector3 size, Quaternion turn) RampBox(Vector3 from, Vector3 to, float wide)
    {
        var along = to - from;
        var turn = Quaternion.LookRotation(along);
        return ((from + to) * 0.5f - turn * (Vector3.up * (TerraceFlights.RampThick * 0.5f)), new Vector3(wide, TerraceFlights.RampThick, along.magnitude), turn);
    }

    static void Sloped(KitRecipe r, string look, Vector3 from, Vector3 to)
    {
        var (centre, size, turn) = RampBox(from, to, Wide - Cheek * 2f);
        r.Begin(KitPart.Stair, look);
        r.Add(SolidShape.Box, look, centre, size, turn);
    }

    public KitRecipe Landing(string city, TerraceFlights.Landing l, int seed, System.Func<Vector2, float> ground)
    {
        if (!cut) return laidLanding(l, seed);
        var at = new Frame(l.Corner, l.Turn, ground);
        float floor = BoneKit.LandingHigh;
        var r = new KitRecipe(city, LandingType, BuildingRole.Street, false, l.wide, l.deep, seed);
        float under = Mathf.Min(floor - Slab - Rise, at.Lowest(0f, l.wide, 0f, l.deep) - Footed);
        KitBuildings.Slab(r, KitPart.Floor, body, new Vector3(0f, under, 0f), new Vector3(l.wide, floor - Slab, l.deep));
        KitBuildings.Slab(r, KitPart.Floor, tread, new Vector3(0f, floor - Slab, 0f), new Vector3(l.wide, floor, l.deep));
        if (l.ramp is var (rampFrom, rampTo)) Sloped(r, tread, TerraceFlights.Local(l, rampFrom), TerraceFlights.Local(l, rampTo));
        foreach (var (x0, x1, z0, z1) in Parapets(l))
        {
            float ox0 = x0 <= 0f ? -Beside : x0, ox1 = x1 >= l.wide ? l.wide + Beside : x1, oz0 = z0 <= 0f ? -Beside : z0, oz1 = z1 >= l.deep ? l.deep + Beside : z1;
            float high = Mathf.Max(floor + Parapet, at.Highest(ox0, ox1, oz0, oz1) + OverTheGround);
            float low = Mathf.Min(under, at.Lowest(ox0, ox1, oz0, oz1) - Footed);
            KitBuildings.Slab(r, KitPart.Wall, body, new Vector3(x0, low, z0), new Vector3(x1, high - Coping, z1));
            KitBuildings.Slab(r, KitPart.Wall, edge, new Vector3(x0, high - Coping, z0), new Vector3(x1, high, z1));
        }
        r.Shut("a landing of a stair");
        return r;
    }

    public static List<(float x0, float x1, float z0, float z1)> Parapets(TerraceFlights.Landing l)
    {
        var walls = new List<(float, float, float, float)>();
        var boxes = TerraceFlights.FloorOf(l);
        for (int k = 1; k < boxes.Count; k++)
        {
            var (centre, size, turn) = boxes[k];
            if (!turn.Equals(Quaternion.identity)) continue;
            bool alongZ = size.x < size.z;
            float lo = alongZ ? centre.z - size.z * 0.5f : centre.x - size.x * 0.5f, hi = alongZ ? centre.z + size.z * 0.5f : centre.x + size.x * 0.5f;
            lo = Mathf.Max(lo, 0f);
            hi = Mathf.Min(hi, alongZ ? l.deep : l.wide);
            if (hi - lo <= Cheek) continue;
            float edgeAt = alongZ ? centre.x : centre.z, length = alongZ ? l.wide : l.deep;
            float a = edgeAt < length * 0.5f ? 0f : length - Cheek, b = a + Cheek;
            walls.Add(alongZ ? (a, b, lo, hi) : (lo, hi, a, b));
        }
        return walls;
    }

    readonly struct Frame
    {
        readonly Vector3 corner;
        readonly Quaternion turn;
        readonly System.Func<Vector2, float> ground;

        public Frame(Vector3 corner, Quaternion turn, System.Func<Vector2, float> ground)
        {
            this.corner = corner;
            this.turn = turn;
            this.ground = ground;
        }

        float At(float x, float z)
        {
            var p = corner + turn * new Vector3(x, 0f, z);
            return ground(new Vector2(p.x, p.z)) - corner.y;
        }

        public float Lowest(float x0, float x1, float z0, float z1) => Mathf.Min(Mathf.Min(At(x0, z0), At(x1, z0)), Mathf.Min(Mathf.Min(At(x0, z1), At(x1, z1)), At((x0 + x1) * 0.5f, (z0 + z1) * 0.5f)));

        public float Highest(float x0, float x1, float z0, float z1) => Mathf.Max(Mathf.Max(At(x0, z0), At(x1, z0)), Mathf.Max(Mathf.Max(At(x0, z1), At(x1, z1)), At((x0 + x1) * 0.5f, (z0 + z1) * 0.5f)));
    }
}
