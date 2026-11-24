using System;
using System.Collections.Generic;

namespace Sea
{
    /// <summary>What the crew is doing this step.</summary>
    public sealed class Controls
    {
        /// <summary>-1 (hard to port) to 1 (hard to starboard).</summary>
        public double Rudder;
        /// <summary>-1 (back water) to 1 (paddle ahead).</summary>
        public double Paddle;
        /// <summary>-1 (turn to port) to 1 (to starboard), by paddling one side harder.</summary>
        public double PaddleTurn;
        /// <summary>How many crew bail.</summary>
        public int Bailers;
        /// <summary>-1 (crew lean out to port) to 1 (to starboard).</summary>
        public double Lean;
        /// <summary>How much sail is set, 0 (furled) to 1 (full).</summary>
        public double Sail = 1;
        /// <summary>The sea anchor is out.</summary>
        public bool Drogue;
    }

    /// <summary>A hole in the hull: where (boat coordinates, about the centre of mass) and how big (m²).</summary>
    public readonly struct Hole
    {
        public readonly Vec3 At;
        public readonly double Area;
        /// <summary>False for a hole in a solid part, which lets no water into the hold.</summary>
        public readonly bool Leaks;

        public Hole(Vec3 at, double area, bool leaks = true)
        {
            At = at;
            Area = area;
            Leaks = leaks;
        }
    }

    /// <summary>
    /// A boat: its hull (the per-triangle water model), foils, sail, paddles, the water inside
    /// it and the seabed under it. Everything it does comes from its rules (rules/boats.json)
    /// meeting the sea; nothing is rolled (D2). Its motion is decided by the host (D3).
    /// </summary>
    public sealed class Boat
    {
        public readonly BoatRules Rules;
        public readonly Body Body = new Body();
        public readonly Controls Controls = new Controls();
        public readonly Sail Sail;
        public readonly List<Hole> Holes = new List<Hole>();

        readonly SeaRules sea;
        readonly CrewRules crewRules;
        readonly Hydro hydro;
        readonly Mesh mesh;
        readonly Vec3[] world;
        readonly double[] above;
        readonly Vec3[] flow;
        readonly bool[] touching;
        readonly List<Vec3> gunwale = new List<Vec3>();
        readonly List<double> gunwaleSpan = new List<double>();
        readonly Vec3 holdCentre, holdHalf;
        readonly double length;
        Vec3 slosh, sloshVelocity;

        /// <summary>How much open hold the hull has (m³).</summary>
        public readonly double HoldVolume;
        /// <summary>Water in the hull (m³).</summary>
        public double Water;
        public int Crew { get; private set; }

        public Boat(BoatRules rules, SeaRules seaRules, CrewRules crew, int crewCount)
        {
            Rules = rules;
            sea = seaRules;
            crewRules = crew ?? new CrewRules();
            hydro = new Hydro(seaRules);
            Sail = new Sail(rules.sail);
            Crew = Math.Max(rules.crewMin, Math.Min(rules.crewMax, crewCount));

            // The hull mesh, the hold and the gunwale, in boat coordinates.
            mesh = new Mesh();
            var holdVertex = new List<bool>();
            var holdLow = new Vec3(double.MaxValue, double.MaxValue, double.MaxValue);
            var holdHigh = new Vec3(double.MinValue, double.MinValue, double.MinValue);
            foreach (var p in rules.pieces)
            {
                var m = HullBuilder.Build(p);
                double volume = m.Volume();
                if (p.hold > 0)
                {
                    HoldVolume += volume * p.hold;
                    var at = Vec3.From(p.at);
                    holdLow = Min(holdLow, at + new Vec3(-p.length / 2, -p.depth, -p.beam / 2));
                    holdHigh = Max(holdHigh, at + new Vec3(p.length / 2, 0, p.beam / 2));
                    AddGunwale(p, at);
                }
                foreach (var _ in m.Vertices) holdVertex.Add(p.hold > 0);
                mesh.Append(m);
            }
            holdCentre = (holdLow + holdHigh) / 2;
            holdHalf = HoldVolume > 0 ? (holdHigh - holdLow) / 2 : Vec3.Zero;
            length = 0;
            foreach (var v in mesh.Vertices) length = Math.Max(length, Math.Abs(v.X) * 2);

            // Mass: each piece's mass spread over its surface, the fixed masses, the crew in their seats.
            var points = new List<(double m, Vec3 at)>();
            foreach (var p in rules.pieces) AddShell(points, HullBuilder.Build(p), p.mass);
            if (rules.masses != null) foreach (var w in rules.masses) points.Add((w.mass, Vec3.From(w.at)));
            for (int i = 0; i < Crew && rules.seats != null && i < rules.seats.Length; i++)
                points.Add((crewRules.mass, Vec3.From(rules.seats[i])));
            double total = 0;
            var com = Vec3.Zero;
            foreach (var (m, at) in points)
            {
                total += m;
                com += at * m;
            }
            com /= total;
            var inertia = Mat3.ZeroMatrix;
            foreach (var (m, at) in points) inertia += Mat3.PointInertia(m, at - com);
            inertia += Mat3.Diagonal(1e-3 * total, 1e-3 * total, 1e-3 * total);
            Body.SetMass(total, inertia);
            CentreOfMass = com;

            // Everything from here on is about the centre of mass.
            for (int i = 0; i < mesh.Vertices.Count; i++) mesh.Vertices[i] -= com;
            for (int i = 0; i < gunwale.Count; i++) gunwale[i] -= com;
            holdCentre -= com;
            slosh = HoldBottom;
            world = new Vec3[mesh.Vertices.Count];
            above = new double[mesh.Vertices.Count];
            flow = new Vec3[mesh.Vertices.Count];
            touching = new bool[mesh.Vertices.Count];
            opensHold = holdVertex.ToArray();
        }

        readonly bool[] opensHold;
        /// <summary>A new hole within this distance of an old one makes the old one bigger instead (m).</summary>
        const double HoleSpacing = 0.75;

        /// <summary>The centre of mass in the rules' boat coordinates.</summary>
        public readonly Vec3 CentreOfMass;
        public Mesh Mesh => mesh;

        // ---- What players and tests read ----

        /// <summary>Heel (roll) in degrees, + to starboard.</summary>
        public double Heel
        {
            get
            {
                var side = Body.Orientation.Rotate(Vec3.Starboard);
                return -Math.Asin(Math.Max(-1, Math.Min(1, side.Y))) * 180 / Math.PI;
            }
        }

        /// <summary>The way the bow points, in degrees (0 is +X, 90 is +Z).</summary>
        public double Heading
        {
            get
            {
                var f = Body.Orientation.Rotate(Vec3.Forward);
                return Math.Atan2(f.Z, f.X) * 180 / Math.PI;
            }
        }

        /// <summary>Speed through the water, level (m/s).</summary>
        public double Speed => Body.Velocity.Flat.Length;

        /// <summary>True when the hull is full of water.</summary>
        public bool Swamped => HoldVolume > 0 && Water >= HoldVolume * 0.98;

        /// <summary>True when the boat is past its beam ends (upside down or nearly).</summary>
        public bool Capsized => Body.Orientation.Rotate(Vec3.Up).Y < 0;

        /// <summary>True when the hull has taken more holes than it can.</summary>
        public bool BrokenUp => Holes.Count > Rules.hull;

        public double DisplacedVolume => hydro.DisplacedVolume;
        public double WettedArea => hydro.WettedArea;

        /// <summary>How much of the deck's gunwale is under the water now (0 to 1): the deck is awash.</summary>
        public double Awash { get; private set; }

        // ---- Setting up ----

        /// <summary>Puts the boat at (x, z), its bow toward <paramref name="headingDegrees"/>, at rest.</summary>
        public void Place(double x, double z, double headingDegrees, double y = 0)
        {
            Body.Position = new Vec3(x, y, z);
            Body.Orientation = Quat.FromAxisAngle(Vec3.Up, -headingDegrees * Math.PI / 180);
            Body.Velocity = Vec3.Zero;
            Body.AngularVelocity = Vec3.Zero;
        }

        // ---- One step ----

        public void Step(SeaState state, double t, double dt)
        {
            double g = sea.gravity;
            var b = Body;

            for (int i = 0; i < world.Length; i++)
            {
                world[i] = b.ToWorld(mesh.Vertices[i]);
                var water = state.Sample(world[i].X, world[i].Z, t, 0);
                above[i] = world[i].Y - water.Height;
                flow[i] = water.Velocity;
            }

            b.AddForce(new Vec3(0, -b.Mass * g, 0));
            hydro.Apply(b, mesh, world, above, flow, state, length);
            Foils(state, t);
            SailForce(state, t);
            Paddles(state, t);
            Drogue(state, t);
            LeanCrew(g);
            Ground(state, dt);
            Bilge(state, t, dt);

            // The water in the hull: its weight where it lies, its mass riding along.
            double wm = Water * sea.waterDensity;
            var extra = Mat3.ZeroMatrix;
            if (wm > 0)
            {
                b.AddForceAt(new Vec3(0, -wm * g, 0), b.ToWorld(slosh));
                extra = Mat3.PointInertia(wm, slosh);
            }
            b.Integrate(dt, wm, extra);
        }

        void Foils(SeaState state, double t)
        {
            if (Rules.foils == null) return;
            foreach (var f in Rules.foils)
            {
                var at = b(f.at);
                var p = Body.ToWorld(at);
                var water = state.Sample(p.X, p.Z, t, 0);
                double depth = water.Height - p.Y;
                if (depth <= 0) continue;
                var span = Body.Orientation.Rotate(Vec3.From(f.span).Normalized());
                var chordLocal = Vec3.From(f.chord).Normalized();
                if (f.steers)
                {
                    double a = -Controls.Rudder * f.maxAngle * Math.PI / 180;
                    chordLocal = Quat.FromAxisAngle(Vec3.From(f.span), a).Rotate(chordLocal);
                }
                var chord = Body.Orientation.Rotate(chordLocal);
                var flow = water.Velocity - Body.PointVelocity(p);
                // A foil only part under water works in part: its span is about its area's square root.
                double wet = Math.Min(1, depth / Math.Max(0.05, Math.Sqrt(f.area * f.aspect) / 2));
                var force = Sea.Foil.Force(flow, chord, span, f.area * wet, f.aspect, f.stall, sea.waterDensity);
                Body.AddForceAt(force, p);
            }
        }

        void SailForce(SeaState state, double t)
        {
            var r = Rules.sail;
            if (r == null || Capsized) return;
            var ce = b(r.mast) + new Vec3(0, r.height, 0);
            var p = Body.ToWorld(ce);
            if (p.Y < state.Height(p.X, p.Z, t)) return;
            var wind = state.Wind - Body.PointVelocity(p);
            var local = Sail.Force(Body.Orientation.InverseRotate(wind), sea.airDensity, Controls.Sail);
            Sail.Stress = local.Length / r.strength;
            if (Sail.Stress >= 1) Sail.Broken = true;
            Body.AddForceAt(Body.Orientation.Rotate(local), p);
        }

        void Paddles(SeaState state, double t)
        {
            var r = Rules.paddles;
            if (r == null || Rules.seats == null) return;
            int paddlers = Math.Max(0, Crew - r.reserved - Controls.Bailers);
            if (paddlers == 0 || (Math.Abs(Controls.Paddle) < 1e-6 && Math.Abs(Controls.PaddleTurn) < 1e-6)) return;
            double each = crewRules.paddleForce * r.force;
            // The first seats are the helm's (reserved); paddlers take the seats after them,
            // on their seat's side, or alternating when it sits on the centreline.
            for (int n = 0; n < paddlers; n++)
            {
                int i = r.reserved + n;
                if (i >= Rules.seats.Length) break;
                var seat = Vec3.From(Rules.seats[i]);
                // A lone paddler on the centreline sculls over the bow (a figure-eight stroke),
                // turning the boat by the stroke rather than by paddling one side.
                double side = Math.Abs(seat.Z) > 0.05 ? Math.Sign(seat.Z) : paddlers == 1 ? 0 : (n % 2 == 0 ? -1 : 1);
                if (side == 0)
                {
                    var bow = b(new[] { seat.X + 0.5, 0, 0 });
                    var at = Body.ToWorld(bow);
                    if (state.Height(at.X, at.Z, t) < at.Y - r.reach) continue;
                    var ahead = Body.Orientation.Rotate(Vec3.Forward).Flat.Normalized();
                    Body.AddForceAt(ahead * (each * Math.Max(-1, Math.Min(1, Controls.Paddle))), at);
                    Body.AddTorque(new Vec3(0, -Controls.PaddleTurn * each * 0.5, 0));
                    continue;
                }
                // The reach is from the gunwale (y 0 in the rules), just outboard of the seat.
                var blade = b(new[] { seat.X, 0, seat.Z + side * 0.6 });
                var p = Body.ToWorld(blade);
                double surface = state.Height(p.X, p.Z, t);
                if (surface < p.Y - r.reach) continue;
                double push = Math.Max(-1, Math.Min(1, Controls.Paddle - side * Controls.PaddleTurn));
                var forward = Body.Orientation.Rotate(Vec3.Forward).Flat.Normalized();
                Body.AddForceAt(forward * (each * push), new Vec3(p.X, Math.Min(p.Y, surface), p.Z));
            }
        }

        void Drogue(SeaState state, double t)
        {
            var r = Rules.drogue;
            if (r == null || !Controls.Drogue) return;
            var p = Body.ToWorld(b(r.at));
            // The cone hangs a couple of metres down, where the waves' orbits are small.
            var water = state.Sample(p.X, p.Z, t, 2).Velocity;
            var v = (Body.PointVelocity(p) - water).Flat;
            double speed = v.Length;
            if (speed < 1e-6) return;
            Body.AddForceAt(v * (-0.5 * sea.waterDensity * r.drag * r.area * speed), p);
        }

        void LeanCrew(double g)
        {
            if (Math.Abs(Controls.Lean) < 1e-6) return;
            // Crew moving across shift their weight's moment about the centre of mass.
            var shift = Body.Orientation.Rotate(Vec3.Starboard * (Controls.Lean * crewRules.lean));
            Body.AddTorque(Vec3.Cross(shift, new Vec3(0, -Crew * crewRules.mass * g, 0)));
        }

        void Ground(SeaState state, double dt)
        {
            var c = sea.contact;
            double k = c.stiffness * Body.Mass * sea.gravity / Math.Max(1, world.Length / 8.0);
            double damp = c.damping * Math.Sqrt(k * Body.Mass / Math.Max(1, world.Length / 8.0));
            for (int i = 0; i < world.Length; i++)
            {
                var p = world[i];
                double floor = state.Seabed.Height(p.X, p.Z);
                double pen = floor - p.Y;
                if (pen <= 0)
                {
                    touching[i] = false;
                    continue;
                }
                var v = Body.PointVelocity(p);
                if (!touching[i])
                {
                    touching[i] = true;
                    double hit = v.Length;
                    if (hit > Rules.impactSpeed) Hit(i, Rules.holeArea * Math.Min(3, hit / Rules.impactSpeed));
                }
                double up = Math.Max(0, k * pen - damp * v.Y);
                var slide = v.Flat;
                var friction = slide.Length > 1e-6 ? slide.Normalized() * (-c.friction * up) : Vec3.Zero;
                Body.AddForceAt(new Vec3(0, up, 0) + friction, p);
            }
            _ = dt;
        }

        // A hit at vertex i: a new hole, or a bigger one where there's a hole nearby. Holes in a
        // solid part (logs, an outrigger float) let no water into the hold.
        void Hit(int i, double area)
        {
            var at = mesh.Vertices[i];
            for (int h = 0; h < Holes.Count; h++)
            {
                if ((Holes[h].At - at).Length > HoleSpacing) continue;
                Holes[h] = new Hole(Holes[h].At, Math.Max(Holes[h].Area, area), Holes[h].Leaks);
                return;
            }
            Holes.Add(new Hole(at, area, opensHold[i]));
        }

        void Bilge(SeaState state, double t, double dt)
        {
            if (HoldVolume <= 0)
            {
                Awash = AwashFraction(state, t);
                return;
            }
            var r = sea.bilge;
            double g = sea.gravity;
            double inflow = 0;
            int under = 0;
            // Over the gunwale, wherever the sea stands above it: a weir. And where a crest is
            // breaking near it on the side the sea comes from, the breaker's water tumbles in.
            var br = sea.breaking;
            var seaFrom = -state.Wind.Normalized();
            for (int i = 0; i < gunwale.Count; i++)
            {
                var p = Body.ToWorld(gunwale[i]);
                var water = state.Sample(p.X, p.Z, t, 0);
                double h = water.Height - p.Y;
                if (h > 0)
                {
                    under++;
                    inflow += r.weir * gunwaleSpan[i] * Math.Pow(h, 1.5);
                }
                double breaking = SeaState.Breaking(water, br);
                if (breaking > 0 && h > -br.reach)
                {
                    var outward = Body.Orientation.Rotate(new Vec3(0, 0, Math.Sign(gunwale[i].Z - holdCentre.Z))).Flat;
                    double facing = Math.Max(0, Vec3.Dot(outward, seaFrom));
                    inflow += br.inflow * gunwaleSpan[i] * breaking * facing;
                }
            }
            Awash = gunwale.Count > 0 ? (double)under / gunwale.Count : 0;
            // Through each hole below the waterline.
            foreach (var hole in Holes)
            {
                if (!hole.Leaks) continue;
                var p = Body.ToWorld(hole.At);
                double h = state.Height(p.X, p.Z, t) - p.Y;
                if (h > 0) inflow += r.orifice * hole.Area * Math.Sqrt(2 * g * h);
            }
            double bail = Math.Min(Controls.Bailers, Crew) * crewRules.bailRate;
            Water = Math.Max(0, Math.Min(HoldVolume, Water + (inflow - bail) * dt));

            // The water's centre slides toward the low side of the hold, as a damped pendulum.
            var gl = Body.Orientation.InverseRotate(new Vec3(0, -g, 0));
            double fill = Water / HoldVolume;
            var target = HoldBottom + new Vec3(0, holdHalf.Y * 2 * fill * 0.5, 0);
            if (gl.Y < -1e-6)
            {
                double ox = Math.Max(-holdHalf.X, Math.Min(holdHalf.X, gl.X / -gl.Y * holdHalf.X * (1 - fill)));
                double oz = Math.Max(-holdHalf.Z, Math.Min(holdHalf.Z, gl.Z / -gl.Y * holdHalf.Z * (1 - fill) * 2));
                target += new Vec3(ox, 0, oz);
            }
            double w = Math.Sqrt(g * Math.PI / Math.Max(0.3, 2 * holdHalf.Z));
            var a = (target - slosh) * (w * w) - sloshVelocity * (2 * r.sloshDamping * w);
            sloshVelocity += a * dt;
            slosh += sloshVelocity * dt;
        }

        double AwashFraction(SeaState state, double t)
        {
            int under = 0, top = 0;
            for (int i = 0; i < world.Length; i++)
            {
                if (mesh.Vertices[i].Y < MaxY - 0.02) continue;
                top++;
                if (above[i] < 0) under++;
            }
            _ = state;
            _ = t;
            return top > 0 ? (double)under / top : 0;
        }

        double MaxY
        {
            get
            {
                double y = double.MinValue;
                foreach (var v in mesh.Vertices) y = Math.Max(y, v.Y);
                return y;
            }
        }

        Vec3 HoldBottom => holdCentre - new Vec3(0, holdHalf.Y * 0.8, 0);

        void AddGunwale(PieceRules p, Vec3 at)
        {
            const int n = 12;
            for (int i = 0; i <= n; i++)
            {
                double u = -1 + 2.0 * i / n;
                double halfBeam = p.beam / 2 * Math.Max(0.04, Math.Sqrt(Math.Max(0, 1 - Math.Pow(Math.Abs(u), p.taper))));
                double y = p.kind == "box" ? p.depth / 2 : p.sheer * u * u;
                double span = p.length / n;
                foreach (double side in new[] { -1.0, 1.0 })
                {
                    gunwale.Add(at + new Vec3(u * p.length / 2, y, side * halfBeam));
                    gunwaleSpan.Add(span);
                }
            }
        }

        static void AddShell(List<(double, Vec3)> points, Mesh m, double mass)
        {
            double area = 0;
            var parts = new List<(double, Vec3)>();
            for (int i = 0; i < m.Triangles.Count; i += 3)
            {
                var a = m.Vertices[m.Triangles[i]];
                var b = m.Vertices[m.Triangles[i + 1]];
                var c = m.Vertices[m.Triangles[i + 2]];
                double ar = Vec3.Cross(b - a, c - a).Length / 2;
                area += ar;
                parts.Add((ar, (a + b + c) / 3));
            }
            foreach (var (ar, at) in parts) points.Add((mass * ar / area, at));
        }

        // A point from the rules, in coordinates about the centre of mass.
        Vec3 b(double[] at) => Vec3.From(at) - CentreOfMass;

        static Vec3 Min(Vec3 a, Vec3 b) => new Vec3(Math.Min(a.X, b.X), Math.Min(a.Y, b.Y), Math.Min(a.Z, b.Z));
        static Vec3 Max(Vec3 a, Vec3 b) => new Vec3(Math.Max(a.X, b.X), Math.Max(a.Y, b.Y), Math.Max(a.Z, b.Z));
    }
}
