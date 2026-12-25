// The ship's plan holds its rules (B260, D21): headroom for a player wherever they walk under a deck; every level reached from every other on foot by a walker 0.9 m wide, round the masts, the hatch, the stairs, the beds and the rowing places; stairs a walker takes; the sea ahead seen from the wheel over the rails and past the masts' feet; the oar ports over the water afloat and loaded, and heeled as she sails; the ship laid on the core's still sea floats level at the plan's waterline and comes back from 40 degrees; her design is the plan's; and she sails as B247's ship did (long).
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class ShipPlanTests
{
    const float Cell = 0.05f;

    sealed class Hand : ICrew
    {
        public Vector3 Place { get; set; }
        public bool HasTiller { get; set; }
        public float Steer { get; set; }
        public float Throttle => 0f;
        public float OarPort => 0f;
        public float OarStarboard => 0f;
        public bool Bailing => false;
        public float Anchoring => 0f;
        public float High => BoatWeight.CrewHigh;
    }

    sealed class Walk
    {
        public ShipPlan.Room room;
        public float x0, z0;
        public int nx, nz;
        public bool[,] free, walk;
        public int[,] part;

        public (int i, int k) CellOf(Vector3 p) => (Mathf.RoundToInt((p.x - x0) / Cell), Mathf.RoundToInt((p.z - z0) / Cell));
        public bool In(int i, int k) => i >= 0 && k >= 0 && i < nx && k < nz;
        public int PartAt(Vector3 p)
        {
            var (i, k) = CellOf(p);
            return In(i, k) && walk[i, k] ? part[i, k] : -1;
        }
    }

    static bool Open(ShipPlan.Room r, float x, float z)
    {
        if (z < r.aft || z > r.fore) return false;
        float head = r.Open ? r.floor + ShipPlan.Tall : Mathf.Min(r.floor + ShipPlan.Tall, r.ceiling - 0.01f);
        float half = Mathf.Min(ShipPlan.Inside(z, r.floor + 0.05f), ShipPlan.Inside(z, head));
        if (Mathf.Abs(x) > half) return false;
        foreach (var b in r.blocks) if (b.Holds(x, z)) return false;
        foreach (var c in r.rounds)
            if (x * x + (z - c.z) * (z - c.z) < c.y * c.y) return false;
        return true;
    }

    static Walk WalkOf(ShipPlan.Room r)
    {
        var w = new Walk { room = r, x0 = -ShipPlan.Breadth * 0.5f, z0 = r.aft };
        w.nx = Mathf.CeilToInt(ShipPlan.Breadth / Cell) + 1;
        w.nz = Mathf.CeilToInt((r.fore - r.aft) / Cell) + 1;
        w.free = new bool[w.nx, w.nz];
        w.walk = new bool[w.nx, w.nz];
        w.part = new int[w.nx, w.nz];
        for (int i = 0; i < w.nx; i++)
            for (int k = 0; k < w.nz; k++) w.free[i, k] = Open(r, w.x0 + i * Cell, w.z0 + k * Cell);
        int reach = Mathf.CeilToInt(ShipPlan.Walkway * 0.5f / Cell);
        var disc = new List<(int, int)>();
        for (int a = -reach; a <= reach; a++)
            for (int b = -reach; b <= reach; b++)
                if ((a * a + b * b) * Cell * Cell <= ShipPlan.Walkway * ShipPlan.Walkway * 0.25f + 1e-6f) disc.Add((a, b));
        for (int i = 0; i < w.nx; i++)
            for (int k = 0; k < w.nz; k++)
            {
                if (!w.free[i, k]) continue;
                bool ok = true;
                foreach (var (a, b) in disc)
                {
                    int ii = i + a, kk = k + b;
                    if (!w.In(ii, kk) || !w.free[ii, kk]) { ok = false; break; }
                }
                w.walk[i, k] = ok;
            }
        int parts = 0;
        for (int i = 0; i < w.nx; i++)
            for (int k = 0; k < w.nz; k++) w.part[i, k] = -1;
        for (int i = 0; i < w.nx; i++)
            for (int k = 0; k < w.nz; k++)
            {
                if (!w.walk[i, k] || w.part[i, k] >= 0) continue;
                var stack = new Stack<(int, int)>();
                stack.Push((i, k));
                w.part[i, k] = parts;
                while (stack.Count > 0)
                {
                    var (a, b) = stack.Pop();
                    foreach (var (da, db) in new[] { (1, 0), (-1, 0), (0, 1), (0, -1) })
                    {
                        int ii = a + da, kk = b + db;
                        if (w.In(ii, kk) && w.walk[ii, kk] && w.part[ii, kk] < 0)
                        {
                            w.part[ii, kk] = parts;
                            stack.Push((ii, kk));
                        }
                    }
                }
                parts++;
            }
        return w;
    }

    static readonly Dictionary<ShipPlan.Room, Walk> Walks = ShipPlan.Rooms.ToDictionary(r => r, WalkOf);

    [Test]
    public void APlayerStandsUpWhereverTheyWalkUnderADeck()
    {
        foreach (var r in ShipPlan.Rooms.Where(r => !r.Open))
        {
            TestContext.Out?.WriteLine($"{r.name}: {r.Clear:0.00} m from floor to the deck over it");
            Assert.That(r.Clear, Is.GreaterThanOrEqualTo(ShipPlan.Headroom), r.name);
        }
        foreach (var d in ShipPlan.Doors) Assert.That(d.high, Is.GreaterThanOrEqualTo(ShipPlan.Headroom), d.name);
        foreach (var s in ShipPlan.Stairs)
            for (int k = 0; k < s.risers - 1; k++)
            {
                var t = s.Tread(k);
                float over = OverTread(s, t);
                Assert.That(over, Is.GreaterThanOrEqualTo(ShipPlan.Headroom), $"{s.name}, tread {k + 1}");
            }
    }

    static float OverTread(ShipPlan.Stair s, Vector3 t)
    {
        if (s.below.Open) return float.PositiveInfinity;
        bool inHatch = Mathf.Abs(t.x) <= ShipPlan.HatchHalf && t.z >= ShipPlan.HatchAft && t.z <= ShipPlan.HatchFore;
        return inHatch ? float.PositiveInfinity : s.below.ceiling - t.y;
    }

    [Test]
    public void TheLowerDeckIsClearOfTheBottomAndInsideTheHull()
    {
        var r = ShipPlan.LowerDeckRoom;
        for (float z = r.aft; z <= r.fore; z += 0.25f)
        {
            Assert.That(HullPlan.BottomAt(ShipPlan.Lines, z), Is.LessThanOrEqualTo(r.floor - ShipPlan.BilgeBelow), $"the bottom under the lower deck at {z:0.00}");
            Assert.That(ShipPlan.Inside(z, r.floor), Is.GreaterThan(ShipPlan.Walkway), $"the lower deck's width at {z:0.00}");
        }
    }

    [Test]
    public void EveryPlaceOnALevelIsReachedByAWalkerOfTheWalkwaysWidth()
    {
        foreach (var r in ShipPlan.Rooms)
        {
            var w = Walks[r];
            Assert.That(r.places, Is.Not.Empty, r.name);
            int first = w.PartAt(r.places[0].at);
            foreach (var (name, at) in r.places)
            {
                int part = w.PartAt(at);
                Assert.That(part, Is.GreaterThanOrEqualTo(0), $"{r.name}: {name} at ({at.x:0.00}, {at.z:0.00}) has no room for a walker {ShipPlan.Walkway} m wide");
                Assert.That(part, Is.EqualTo(first), $"{r.name}: {name} is not reached from {r.places[0].name}");
            }
            TestContext.Out?.WriteLine($"{r.name}: {r.places.Count} places, all reached");
        }
    }

    [Test]
    public void EveryLevelIsReachedFromEveryOtherOnFoot()
    {
        var links = new List<(ShipPlan.Room, ShipPlan.Room)>();
        foreach (var s in ShipPlan.Stairs) links.Add((s.below, s.above));
        foreach (var d in ShipPlan.Doors) links.Add((d.one, d.other));
        var reached = new HashSet<ShipPlan.Room> { ShipPlan.LowerDeckRoom };
        for (bool grew = true; grew;)
        {
            grew = false;
            foreach (var (a, b) in links)
            {
                if (reached.Contains(a) && reached.Add(b)) grew = true;
                if (reached.Contains(b) && reached.Add(a)) grew = true;
            }
        }
        foreach (var r in ShipPlan.Rooms) Assert.That(reached, Does.Contain(r), $"the {r.name} is not reached on foot");
    }

    [Test]
    public void NoWayIsNarrowerThanAWalkway()
    {
        foreach (var s in ShipPlan.Stairs) Assert.That(s.width, Is.GreaterThanOrEqualTo(ShipPlan.Walkway), s.name);
        foreach (var d in ShipPlan.Doors) Assert.That(d.width, Is.GreaterThanOrEqualTo(ShipPlan.Walkway), d.name);
        Assert.That(ShipPlan.NestRadius - ShipPlan.NestMast * 0.5f, Is.GreaterThanOrEqualTo(ShipPlan.Walkway), "the crow's nest round its mast");
        var main = Walks[ShipPlan.MainDeckRoom];
        foreach (var m in ShipPlan.Masts)
            foreach (float side in new[] { -1f, 1f })
                Assert.That(main.PartAt(new Vector3(side * (m.diameter * 0.5f + ShipPlan.Walkway * 0.5f + 0.05f), ShipPlan.MainDeck, m.z)), Is.GreaterThanOrEqualTo(0), $"past the {m.name} on the main deck, to {(side < 0 ? "port" : "starboard")}");
        foreach (float side in new[] { -1f, 1f })
            Assert.That(main.PartAt(new Vector3(side * (ShipPlan.HatchHalf + ShipPlan.Walkway * 0.5f + 0.05f), ShipPlan.MainDeck, (ShipPlan.HatchAft + ShipPlan.HatchFore) * 0.5f)), Is.GreaterThanOrEqualTo(0), "past the hatch");
    }

    [Test]
    public void TheStairsAreOnesAWalkerTakes()
    {
        foreach (var s in ShipPlan.Stairs)
        {
            TestContext.Out?.WriteLine($"{s.name}: {s.risers} risers of {s.Rise:0.000} m, going {s.Going:0.000} m, {s.Pitch:0.0} degrees, {s.Run:0.00} m long");
            Assert.That(s.Rise, Is.LessThanOrEqualTo(ShipPlan.Rise + 1e-4f), s.name);
            Assert.That(s.Going, Is.GreaterThanOrEqualTo(ShipPlan.Going - 1e-4f), s.name);
            Assert.That(s.Pitch, Is.LessThanOrEqualTo(ShipPlan.Steepest), s.name);
            Assert.That(Mathf.Atan(Footing.Ledge) * Mathf.Rad2Deg, Is.GreaterThan(s.Pitch), $"{s.name}: walked as ground, not an edge");
            Assert.That(s.foot.y, Is.EqualTo(s.below.floor).Within(1e-4f), s.name);
            Assert.That(s.head.y, Is.EqualTo(s.above.floor).Within(1e-4f), s.name);
            var f = s.Footprint;
            foreach (var x in new[] { f.xMin, f.xMax })
                foreach (var z in new[] { f.zMin, f.zMax })
                    Assert.That(Mathf.Abs(x), Is.LessThanOrEqualTo(ShipPlan.Inside(Mathf.Clamp(z, s.below.aft, s.below.fore), s.below.floor + 0.05f)), $"{s.name} inside the hull");
        }
    }

    [Test]
    public void FromTheWheelTheSeaAheadIsSeenOverTheRailsAndPastTheMasts()
    {
        var eye = ShipPlan.HelmEye;
        var rails = ShipPlan.Rails().Where(r => r.a.y < eye.y).ToList();
        int seen = 0, hidden = 0;
        float worst = 0f;
        bool portNear = false, starboardNear = false;
        for (float b = -ShipPlan.SightFan; b <= ShipPlan.SightFan + 1e-4f; b += 0.25f)
        {
            var way = new Vector2(Mathf.Sin(b * Mathf.Deg2Rad), Mathf.Cos(b * Mathf.Deg2Rad));
            if (ShipPlan.Masts.Any(m => Passes(eye, way, m.z, m.diameter * 0.5f)))
            {
                hidden++;
                continue;
            }
            float slope = float.MaxValue;
            foreach (var (a, c) in rails)
            {
                float d = Crosses(eye, way, a, c);
                if (d > 0f) slope = Mathf.Min(slope, (eye.y - Mathf.Lerp(a.y, c.y, 0.5f)) / d);
            }
            float sea = (eye.y - ShipPlan.Waterline) / slope;
            float bow = (ShipPlan.Bow - eye.z) / way.y;
            float beyond = sea - bow;
            worst = Mathf.Max(worst, beyond);
            seen++;
            Assert.That(beyond, Is.LessThanOrEqualTo(ShipPlan.SeaAhead), $"at {b:0.00} degrees off the bow the nearest sea seen is {beyond:0} m beyond it");
            if (Mathf.Abs(b) <= 5f && b < 0f) portNear = true;
            if (Mathf.Abs(b) <= 5f && b > 0f) starboardNear = true;
        }
        TestContext.Out?.WriteLine($"from the wheel, eyes {eye.y - ShipPlan.Waterline:0.00} m over the water: the sea seen at {seen} of {seen + hidden} bearings within {ShipPlan.SightFan} degrees of the bow, at worst {worst:0} m beyond the bow; the masts hide {hidden * 0.25f:0.0} degrees");
        Assert.That(hidden, Is.LessThan((seen + hidden) / 4), "the masts hide a quarter of the way ahead");
        Assert.That(portNear && starboardNear, "the sea seen within 5 degrees of the bow either side of the masts");
        Assert.That(ShipPlan.Wheel.y + ShipPlan.WheelDiameter * 0.5f, Is.LessThan(ShipPlan.HelmEye.y - 0.05f), "the wheel's rim under the eyes");
    }

    static bool Passes(Vector3 eye, Vector2 way, float z, float r)
    {
        var to = new Vector2(-eye.x, z - eye.z);
        float along = Vector2.Dot(to, way);
        if (along <= 0f) return false;
        float off = Mathf.Abs(to.x * way.y - to.y * way.x);
        return off < r;
    }

    static float Crosses(Vector3 eye, Vector2 way, Vector3 a, Vector3 c)
    {
        var p = new Vector2(eye.x, eye.z);
        var q = new Vector2(a.x, a.z);
        var s = new Vector2(c.x - a.x, c.z - a.z);
        float den = way.x * s.y - way.y * s.x;
        if (Mathf.Abs(den) < 1e-6f) return -1f;
        var d = q - p;
        float t = (d.x * s.y - d.y * s.x) / den;
        float u = (d.x * way.y - d.y * way.x) / den;
        return t > 0.05f && u >= 0f && u <= 1f ? t : -1f;
    }

    static CoreBoat Laid(int crew = 1)
    {
        var d = BoatDesign.Ship;
        var ship = new CoreBoat(d, new OpenSea(new SeaWaves()), Vector3.zero, 0f);
        ship.crew.Add(new Hand { Place = ShipPlan.Helm, HasTiller = true });
        for (int k = 1; k < crew; k++) ship.crew.Add(new Hand { Place = ShipPlan.RowingPlaces[(k - 1) % ShipPlan.RowingPlaces.Length] });
        ship.LayOnSea();
        for (int i = 0; i < Mathf.RoundToInt(30f / CoreBody.PhysicsStep); i++) ship.Tick();
        return ship;
    }

    [Test]
    public void SheFloatsLevelAtThePlansWaterline()
    {
        var ship = Laid();
        float pitch = Mathf.Asin(Mathf.Clamp(-ship.body.Forward.y, -1f, 1f)) * Mathf.Rad2Deg;
        float roll = Mathf.Atan2(ship.body.Right.y, ship.body.Up.y) * Mathf.Rad2Deg;
        float waterline = -ship.body.position.y;
        TestContext.Out?.WriteLine($"afloat: the waterline at {waterline:0.000} m (the plan {ShipPlan.Waterline:0.000}), trimmed {pitch:0.00} degrees, heeled {roll:0.00}; {ShipPlan.Mass / 1000f:0} t, its middle {ShipPlan.CentreOfMass:0.00} m");
        Assert.That(waterline, Is.EqualTo(ShipPlan.Waterline).Within(0.05f));
        Assert.That(Mathf.Abs(pitch), Is.LessThan(1f), "trimmed level fore and aft");
        Assert.That(Mathf.Abs(roll), Is.LessThan(0.5f), "upright");
    }

    [Test]
    public void TheOarPortsStandOverTheWaterLoadedAndHeeled()
    {
        var ship = Laid(4);
        float least = float.MaxValue;
        foreach (var p in ShipPlan.OarPorts())
        {
            var sill = ship.body.TransformPoint(p - Vector3.up * ShipPlan.PortHigh * 0.5f);
            least = Mathf.Min(least, sill.y);
            Assert.That(p.y - ShipPlan.PortHigh * 0.5f, Is.GreaterThan(ShipPlan.LowerDeck + 0.4f), "a port over the lower deck's floor");
            Assert.That(p.y + ShipPlan.PortHigh * 0.5f, Is.LessThan(ShipPlan.LowerDeckRoom.ceiling), "a port under the main deck");
        }
        TestContext.Out?.WriteLine($"four aboard: the lowest oar port's sill {least:0.00} m over still water");
        Assert.That(least, Is.GreaterThanOrEqualTo(0.5f));
        float heeled = HeeledSill(8f);
        TestContext.Out?.WriteLine($"heeled 8 degrees (as she sails across a fresh wind): the lee ports' sills {heeled:0.00} m over the water");
        Assert.That(heeled, Is.GreaterThanOrEqualTo(0.15f));
    }

    static float HeeledSill(float heel)
    {
        var d = BoatDesign.Ship;
        var (v, t) = HullPlan.Shell(d);
        var water = new HullWater();
        water.Load(v.ToArray(), t.ToArray(), d.length);
        var sea = new OpenSea(new SeaWaves());
        var centre = new Vector3(0f, -d.depth + d.centreOfMassHeight, 0f);
        float low = -8f, high = 8f;
        PlainBody body = null;
        for (int i = 0; i < 50; i++)
        {
            float mid = (low + high) * 0.5f;
            body = new PlainBody { mass = d.mass, position = new Vector3(0f, mid, 0f), rotation = Quaternion.Euler(0f, 0f, heel), centre = centre };
            water.Step(body, sea, true, CoreBody.PhysicsStep);
            if (body.Force.y > d.mass * 9.81f) low = mid;
            else high = mid;
        }
        float least = float.MaxValue;
        foreach (var p in ShipPlan.OarPorts()) least = Mathf.Min(least, body.TransformPoint(p - Vector3.up * ShipPlan.PortHigh * 0.5f).y);
        return least;
    }

    [Test]
    public void SheComesBackFrom40Degrees()
    {
        var r = QuickRun.ShipRights();
        TestContext.Out?.WriteLine(r.line);
        Assert.That(r.backUnder5, Is.InRange(0f, 10f), "under 5 degrees within 10 s");
        Assert.That(Mathf.Abs(r.each5[r.each5.Count - 1]), Is.LessThan(3f), "upright after a minute");
        Assert.That(r.water, Is.LessThan(0.02f), "no water shipped");
    }

    [Test]
    public void TheMastsTheNestAndTheLadders()
    {
        var main = ShipPlan.MainMast;
        foreach (var m in ShipPlan.Masts)
        {
            if (m != main) Assert.That(m.truck, Is.LessThan(main.truck), $"the middle mast tallest: the {m.name}");
            Assert.That(m.Foot, Is.GreaterThan(HullPlan.BottomAt(ShipPlan.Lines, m.z)), $"the {m.name} stepped inside the hull");
            Assert.That(m.Foot, Is.LessThan(ShipPlan.LowerDeck), $"the {m.name} stepped under the lower deck");
            Assert.That(m.yards[0].high - ShipPlan.MainDeck, Is.GreaterThan(ShipPlan.SailFoot + 2f), $"the {m.name}'s course over the main deck");
            foreach (var (_, length) in m.yards) Assert.That(length, Is.GreaterThan(ShipPlan.Breadth), $"the {m.name}'s yards wider than her beam");
        }
        Assert.That(ShipPlan.NestFloor, Is.GreaterThan(main.yards[1].high + 0.5f).And.LessThan(main.truck - ShipPlan.Tall), "the crow's nest over the main topsail's yard, the mast's head over whoever stands in it");
        Assert.That(ShipPlan.Masts.Select(m => m.z).Distinct().Count(), Is.EqualTo(3));
        Assert.That(ShipPlan.Masts.All(m => m.z > ShipPlan.Break && m.z < ShipPlan.Forecastle), "the masts on the main deck");
        foreach (var l in ShipPlan.Ladders)
        {
            Assert.That(l.Lean, Is.LessThan(ShipPlan.LadderLean), $"the {l.mast.name}'s rope ladder climbed near upright");
            Assert.That(Mathf.Abs(l.foot.x), Is.EqualTo(HullPlan.HalfWidth(ShipPlan.Lines, l.foot.z)).Within(0.01f), "a ladder's foot at the rail");
            if (l.mast == main) Assert.That(new Vector2(l.head.x, l.head.z - main.z).magnitude, Is.LessThan(ShipPlan.NestRadius), "the main mast's ladders end on the crow's nest");
        }
        Assert.That(ShipPlan.BowspritTip.z, Is.GreaterThan(ShipPlan.Bow + 5f), "the pole out over the bow");
        Assert.That(ShipPlan.BowspritTip.y, Is.GreaterThan(ShipPlan.BowspritHeel.y));
    }

    [Test]
    public void TheWindowsPortholesBedsAndRowingPlaces()
    {
        float sternHalf = HullPlan.HalfWidth(ShipPlan.Lines, ShipPlan.Stern) - ShipPlan.Wall;
        foreach (var w in ShipPlan.SternWindows)
        {
            Assert.That(Mathf.Abs(w.middle.x) + w.wide * 0.5f, Is.LessThan(sternHalf), "a stern window in the flat stern");
            Assert.That(w.Sill, Is.GreaterThan(ShipPlan.SternRoom.floor + 0.6f).And.GreaterThan(ShipPlan.Waterline + 1f));
            Assert.That(w.middle.y + w.high * 0.5f, Is.LessThan(ShipPlan.SternRoom.ceiling));
        }
        foreach (var p in ShipPlan.Portholes)
        {
            Assert.That(p.middle.z, Is.InRange(ShipPlan.Cabin.aft, ShipPlan.Cabin.fore));
            Assert.That(p.Sill, Is.GreaterThan(ShipPlan.Cabin.floor + 1f), "a porthole at a standing player's eyes");
            Assert.That(p.middle.y + p.high * 0.5f, Is.LessThan(ShipPlan.Cabin.ceiling));
        }
        Assert.That(ShipPlan.Beds.Length, Is.GreaterThanOrEqualTo(2));
        foreach (var b in ShipPlan.Beds) Assert.That(b.zMax - b.zMin, Is.GreaterThanOrEqualTo(ShipPlan.Tall + 0.05f), "a bed a player lies in");
        Assert.That(ShipPlan.RowingPlaces.Length, Is.GreaterThan(1), "room for more than one rowing place");
        Assert.That(ShipPlan.OarPorts().Count(), Is.GreaterThanOrEqualTo(20), "many oars");
    }

    [Test]
    public void TheShipsDesignIsThePlans()
    {
        var d = BoatDesign.Ship;
        Assert.That(d.length, Is.EqualTo(ShipPlan.Length));
        Assert.That(d.beam, Is.EqualTo(ShipPlan.Breadth));
        Assert.That(d.depth, Is.EqualTo(ShipPlan.Depth));
        Assert.That(d.deckBelow, Is.EqualTo(-ShipPlan.MainDeck));
        Assert.That(d.mass, Is.EqualTo(ShipPlan.Weights.Sum(p => p.mass)).Within(1f));
        Assert.That(-d.depth + d.centreOfMassHeight, Is.EqualTo(ShipPlan.CentreOfMass - ShipPlan.BallastLower).Within(1e-4f), "her weight's middle is the plan's, lowered by BallastLower");
        Assert.That(d.masts, Is.EqualTo(ShipPlan.Masts.Length));
        Assert.That(d.sailArea, Is.EqualTo(ShipPlan.Masts.Sum(ShipPlan.SailArea) * ShipPlan.SailCut).Within(0.01f));
        Assert.That(ShipPlan.Weights.Last().mass, Is.GreaterThan(0f), "ballast left to fill her weight");
        for (int m = 0; m < d.masts; m++)
            Assert.That(d.mastForward + BoatStep.MastOffset(d, m), Is.EqualTo(ShipPlan.Masts[m].z).Within(1e-4f), $"the {ShipPlan.Masts[m].name} where the sail pushes");
        foreach (var p in ShipPlan.Weights) TestContext.Out?.WriteLine($"{p.name}: {p.mass:0} kg at {p.high:0.00} m");
    }


    [Test, Category("Long")]
    public void SheSailsAtThePlansSpeedsBesideB247sShip()
    {
        var jobs = new List<System.Threading.Tasks.Task<QuickRun.ShipWay>>();
        foreach (var d in new[] { BoatDesign.Ship, QuickRun.ShipOf247 })
            for (int c = 0; c < QuickRun.ShipCourses.Length; c++)
            {
                var dd = d;
                int cc = c;
                jobs.Add(System.Threading.Tasks.Task.Factory.StartNew(() => QuickRun.ShipSailed(dd, cc, held: dd.name == "Ship"), System.Threading.Tasks.TaskCreationOptions.LongRunning));
            }
        var plans = Enumerable.Range(0, QuickRun.ShipCourses.Length).Select(c => System.Threading.Tasks.Task.Factory.StartNew(() => QuickRun.ShipAtThePlansSpeed(BoatDesign.Ship, c), System.Threading.Tasks.TaskCreationOptions.LongRunning)).ToArray();
        var ways = jobs.Select(j => j.Result).ToList();
        int n = QuickRun.ShipCourses.Length;
        for (int c = 0; c < n; c++)
        {
            var p = plans[c].Result;
            TestContext.Out?.WriteLine(p.line);
            Assert.That(p.knots / ShipPlan.PlannedKnots[c], Is.InRange(1f - ShipPlan.PlannedWithin, 1f + ShipPlan.PlannedWithin), $"{QuickRun.ShipCourses[c].name}: within a twentieth of the plan's");
        }
        for (int c = 0; c < n; c++)
        {
            TestContext.Out?.WriteLine(ways[c].line);
            TestContext.Out?.WriteLine(ways[n + c].line);
            Assert.That(ways[c].heel, Is.LessThan(12f), $"{ways[c].course}: heeled");
            Assert.That(ways[c].water, Is.LessThan(0.02f), $"{ways[c].course}: no water shipped");
        }
    }
}
