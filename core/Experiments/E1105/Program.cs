// Experiment #1105's console program: the full hull model's cost a hull a step for the raft, the dugout, the village canoe and the ship, a far float (FarFloatTrial) beside the full model in a 2 m sea, how far off its error falls under a pixel, the hand back to the full model, ten ships both ways, and the pictures.
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using UnityEngine;

public static class Program
{
    const int Seed = 1105;
    const float Dt = CoreBody.PhysicsStep, Settle = 10f, Watched = 60f, Fov = 60f, ScreenTall = 1080f;
    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;
    static float PixelsARadian => ScreenTall / (Fov * Mathf.Deg2Rad);

    static readonly SeaWeather TwoMetreSea = new SeaWeather { windStrength = 2.5f, swellHeight = 1.4f, swellLength = 70f, swellToward = new Vector2(Mathf.Cos(0.3f + Seeded.Unit(Seed, 1)), Mathf.Sin(0.3f + Seeded.Unit(Seed, 1))), windToward = new Vector2(1f, 0f) };

    sealed class Compared
    {
        public float heaveRms, tiltRms, rollRms, pointRms, point95, pointMost;
        public Springs springs;
        public readonly List<float> t = new List<float>(), fullPitch = new List<float>(), floatPitch = new List<float>(), fullRoll = new List<float>(), floatRoll = new List<float>(), fullHeave = new List<float>(), floatHeave = new List<float>();
        public readonly List<(Vector3 fp, Quaternion fr, Vector3 tp, Quaternion tr, float err, float t)> poses = new List<(Vector3, Quaternion, Vector3, Quaternion, float, float)>();
    }

    public static void Main(string[] args)
    {
        string outDir = args.Length > 0 ? args[0] : ".";
        Directory.CreateDirectory(outDir);
        var report = new StringBuilder();
        var sea0 = SeaOf();
        report.AppendLine(string.Format(Inv, "The sea: {0}; its height {1:0.00} m significant (four times its rms at a point over 60 s).", QuickRun.WeatherSaid(TwoMetreSea), Significant(sea0)));
        report.AppendLine();
        report.AppendLine("## The full hull model's cost (core, .NET 8, one thread)");
        var costs = new float[4];
        for (int boat = 0; boat < 4; boat++) report.AppendLine(Cost(boat, out costs[boat]));
        report.AppendLine();
        report.AppendLine("## The far float against the full model, its place and heading pinned to the full model's");
        Compared ship = null, shipPlain = null;
        var tuned = new Springs[4];
        for (int boat = 0; boat < 4; boat++)
        {
            var (plain, best, springs, scan) = Fitted(boat);
            tuned[boat] = springs;
            report.AppendLine(scan);
            report.AppendLine(Said(QuickRun.SeaBoats[boat] + ", one spring for all tilt (the plane fit as Atlas has it)", plain));
            report.AppendLine(Said(QuickRun.SeaBoats[boat] + ", tuned", best));
            report.AppendLine();
            if (boat == 3)
            {
                ship = best;
                shipPlain = plain;
            }
        }
        report.AppendLine();
        report.AppendLine("## Left to keep its own way (drag toward the water's mean flow)");
        for (int boat = 0; boat < 4; boat++) report.AppendLine(Free(boat, tuned[boat]));
        report.AppendLine();
        report.AppendLine("## Handed back to the full model at 40 s");
        for (int boat = 0; boat < 4; boat++) report.AppendLine(HandBack(boat, tuned[boat]));
        report.AppendLine();
        report.AppendLine("## Ten ships out");
        report.AppendLine(TenShips(tuned[3]));
        File.WriteAllText(Path.Combine(outDir, "ship-motion.svg"), Plot(ship));
        File.WriteAllText(Path.Combine(outDir, "ship-motion-plain.svg"), Plot(shipPlain));
        File.WriteAllText(Path.Combine(outDir, "ship-seen-plain.svg"), Seen(shipPlain));
        File.WriteAllText(Path.Combine(outDir, "ship-seen.svg"), Seen(ship));
        File.WriteAllText(Path.Combine(outDir, "numbers.md"), report.ToString());
        System.Console.Write(report.ToString());
    }

    static OpenSea SeaOf()
    {
        var waves = new SeaWaves();
        waves.Build(Seed, TwoMetreSea);
        waves.Advance(0.0);
        return new OpenSea(waves);
    }

    static float Significant(OpenSea sea)
    {
        double s = 0, ss = 0;
        int n = 0;
        for (double t = 0; t < 60.0; t += 0.05)
        {
            sea.waves.Advance(t);
            float h = sea.HeightAt(Vector3.zero);
            s += h;
            ss += h * h;
            n++;
        }
        double m = s / n;
        return 4f * (float)System.Math.Sqrt(ss / n - m * m);
    }

    static float Yaw(int boat) => 360f * Seeded.Unit(Seed, 10 + boat);

    static CoreBoat Boat(int boat, OpenSea sea) => QuickRun.SeaBoat(boat, sea, Yaw(boat));

    static void Tick(CoreBoat b)
    {
        b.sea.waves.Advance(b.time);
        b.sea.now = b.time;
        b.Tick(Dt);
    }

    static double CpuUs(System.Action run, int steps)
    {
        var self = System.Diagnostics.Process.GetCurrentProcess();
        self.Refresh();
        var before = self.TotalProcessorTime;
        run();
        self.Refresh();
        return (self.TotalProcessorTime - before).TotalMilliseconds * 1000.0 / steps;
    }

    static string Cost(int boat, out float tickUs)
    {
        const int steps = 2400;
        var sea = SeaOf();
        var b = Boat(boat, sea);
        for (int s = 0; s < 400; s++) Tick(b);
        var times = new double[steps];
        var poses = new (Vector3 p, Quaternion r, Vector3 v, Vector3 w)[steps];
        double ticks = CpuUs(() =>
        {
            for (int s = 0; s < steps; s++)
            {
                times[s] = b.time;
                poses[s] = (b.body.position, b.body.rotation, b.body.velocity, b.body.angularVelocity);
                Tick(b);
            }
        }, steps);
        var probeSea = SeaOf();
        var probe = Boat(boat, probeSea);
        var corners = new Vector3[probe.water.CornerCount];
        var heights = new float[corners.Length];
        var flows = new Vector3[corners.Length];
        double Replay(int what) => CpuUs(() =>
        {
            for (int s = 0; s < steps; s++)
            {
                probeSea.waves.Advance(times[s]);
                probeSea.now = times[s];
                probe.body.position = poses[s].p;
                probe.body.rotation = poses[s].r;
                probe.body.velocity = poses[s].v;
                probe.body.angularVelocity = poses[s].w;
                probe.water.Corners(probe.body.LocalToWorld, corners);
                if (what == 1)
                {
                    probe.water.Step(probe.body, probeSea, true, Dt);
                    foreach (var l in probe.lashed) l.water.Step(l.body, probeSea, false, Dt);
                }
                else if (what == 2) probeSea.SampleMany(corners, corners.Length, heights, flows);
                probe.body.Integrate(0f);
            }
        }, steps);
        double bare = Replay(0), water = Replay(1) - bare, sampling = Replay(2) - bare;
        tickUs = (float)(ticks - bare);
        int count = b.water.CornerCount;
        foreach (var l in b.lashed) count += l.water.CornerCount;
        return string.Format(Inv, "{0} ({1:0.0} m, {2:0} kg, {3} hull corners sampled): the hull model (HullWater.Step, its lashed hulls too) {4:0.0} us a step, of which sampling the sea at the main hull's {7} corners alone takes {8:0.0} us; the whole core step (CoreBoat.Tick: hull, sail, bilge, crew, body) {5:0.0} us, {6:0.00} ms a second of play at 80 steps", QuickRun.SeaBoats[boat], b.design.length, b.design.mass, count, water, tickUs, tickUs * 80f / 1000f, corners.Length, sampling);
    }

    static (float ride, float heave) StillRide(int boat)
    {
        var still = new OpenSea(new SeaWaves());
        var b = QuickRun.SeaBoat(boat, still, 0f);
        for (int s = 0; s < Mathf.RoundToInt(20f / Dt); s++) b.Tick(Dt);
        float ride = b.body.position.y;
        float m = b.body.mass;
        float o1 = b.water.Afloat(m), o2 = b.water.Afloat(m * 1.05f);
        float sink = Mathf.Max(1e-4f, Mathf.Abs(o1 - o2));
        return (ride, Mathf.Sqrt(HullWater.Gravity * 0.05f / sink));
    }

    static Vector3[] Points(BoatDesign d) => new[]
    {
        new Vector3(0f, 0f, d.length * 0.5f), new Vector3(0f, 0f, -d.length * 0.5f), new Vector3(d.beam * 0.5f, 0f, 0f), new Vector3(-d.beam * 0.5f, 0f, 0f), new Vector3(0f, 2f * d.sailHeight, 0f),
    };

    static float Pitch(Quaternion q)
    {
        var f = q * Vector3.forward;
        return Mathf.Asin(Mathf.Clamp(f.y, -1f, 1f)) * Mathf.Rad2Deg;
    }

    static float Roll(Quaternion q)
    {
        var r = q * Vector3.right;
        return Mathf.Asin(Mathf.Clamp(r.y, -1f, 1f)) * Mathf.Rad2Deg;
    }

    sealed class FullRun
    {
        public readonly List<double> time = new List<double>();
        public readonly List<Vector3> position = new List<Vector3>(), velocity = new List<Vector3>(), spin = new List<Vector3>();
        public readonly List<Quaternion> rotation = new List<Quaternion>();
        public BoatDesign design;
    }

    sealed class Springs
    {
        public float ride, heave, heaveDamping = 0.7f, roll, rollDamping = 0.7f, pitch, pitchDamping = 0.7f;

        public Springs With(System.Action<Springs> change)
        {
            var s = (Springs)MemberwiseClone();
            change(s);
            return s;
        }

        public FarFloatTrial Float(BoatDesign d) => new FarFloatTrial(d, ride, heave, roll, pitch) { heaveDamping = heaveDamping, rollDamping = rollDamping, pitchDamping = pitchDamping };

        public override string ToString() => string.Format(Inv, "heave {0:0.00}/s at {1:0.00}, roll {2:0.00}/s at {3:0.00}, pitch {4:0.00}/s at {5:0.00} of critical", heave, heaveDamping, roll, rollDamping, pitch, pitchDamping);
    }

    static FullRun Recorded(int boat)
    {
        var sea = SeaOf();
        var b = Boat(boat, sea);
        var r = new FullRun { design = b.design };
        for (int s = 0; s < Mathf.RoundToInt((Settle + Watched) / Dt); s++)
        {
            Tick(b);
            if (b.time < Settle) continue;
            r.time.Add(b.time);
            r.position.Add(b.body.position);
            r.rotation.Add(b.body.rotation);
            r.velocity.Add(b.body.velocity);
            r.spin.Add(b.body.angularVelocity);
        }
        return r;
    }

    static Springs Natural(int boat)
    {
        var (ride, heave) = StillRide(boat);
        var let = QuickRun.RollsInStillWater(boat);
        float roll = let.period > 0f ? 2f * Mathf.PI / let.period : heave;
        return new Springs { ride = ride, heave = heave, roll = roll, pitch = heave };
    }

    static Compared Replay(FullRun run, Springs springs, bool keepPoses)
    {
        var sea = SeaOf();
        var far = springs.Float(run.design);
        far.keepWay = false;
        var points = Points(run.design);
        var c = new Compared { springs = springs };
        var errors = new List<float>();
        double h2 = 0, t2 = 0, p2 = 0, r2 = 0;
        int n = run.time.Count;
        far.position = run.position[0];
        far.rotation = run.rotation[0];
        far.velocity = run.velocity[0];
        far.spin = run.spin[0];
        for (int i = 0; i < n; i++)
        {
            var pos = run.position[i];
            var rot = run.rotation[i];
            sea.waves.Advance(run.time[i]);
            sea.now = run.time[i];
            far.position.x = pos.x;
            far.position.z = pos.z;
            far.velocity.x = run.velocity[i].x;
            far.velocity.z = run.velocity[i].z;
            var fullYaw = Quaternion.Euler(0f, Mathf.Atan2((rot * Vector3.forward).x, (rot * Vector3.forward).z) * Mathf.Rad2Deg, 0f);
            var farYaw = Quaternion.Euler(0f, Mathf.Atan2((far.rotation * Vector3.forward).x, (far.rotation * Vector3.forward).z) * Mathf.Rad2Deg, 0f);
            far.rotation = fullYaw * Quaternion.Inverse(farYaw) * far.rotation;
            if (i > 0) far.Step(sea, Dt);
            float dh = far.position.y - pos.y;
            float dt = Vector3.Angle(far.Up, rot * Vector3.up);
            float dr = Roll(far.rotation) - Roll(rot);
            float worst = 0f;
            foreach (var p in points) worst = Mathf.Max(worst, ((far.position + far.rotation * p) - (pos + rot * p)).magnitude);
            h2 += dh * dh;
            t2 += dt * dt;
            r2 += dr * dr;
            p2 += worst * worst;
            errors.Add(worst);
            if (i % 4 == 0)
            {
                c.t.Add((float)run.time[i]);
                c.fullPitch.Add(Pitch(rot));
                c.floatPitch.Add(Pitch(far.rotation));
                c.fullRoll.Add(Roll(rot));
                c.floatRoll.Add(Roll(far.rotation));
                c.fullHeave.Add(pos.y);
                c.floatHeave.Add(far.position.y);
            }
            if (keepPoses && i % 40 == 0) c.poses.Add((pos, rot, far.position, far.rotation, worst, (float)run.time[i]));
        }
        errors.Sort();
        c.heaveRms = (float)System.Math.Sqrt(h2 / n);
        c.tiltRms = (float)System.Math.Sqrt(t2 / n);
        c.rollRms = (float)System.Math.Sqrt(r2 / n);
        c.pointRms = (float)System.Math.Sqrt(p2 / n);
        c.point95 = errors[(int)(0.95f * (errors.Count - 1))];
        c.pointMost = errors[errors.Count - 1];
        return c;
    }

    static (Compared plain, Compared best, Springs springs, string scan) Fitted(int boat)
    {
        var run = Recorded(boat);
        var natural = Natural(boat);
        var plain = Replay(run, natural.With(s => s.roll = s.heave), boat == 3);
        var best = natural;
        float Score(Springs s) => Replay(run, s, false).pointRms;
        var line = new StringBuilder(QuickRun.SeaBoats[boat] + string.Format(Inv, ": her own rates heave {0:0.00}/s, roll {1:0.00}/s (still-water roll period {2:0.0} s); tuned in turn, the worst point's rms error:", natural.heave, natural.roll, 2f * Mathf.PI / natural.roll));
        void Tune(string name, float[] tries, System.Action<Springs, float> set)
        {
            float bestScore = float.MaxValue, bestTry = 0f;
            line.Append(" " + name);
            foreach (float x in tries)
            {
                var s = best.With(z => set(z, x));
                float score = Score(s);
                line.Append(string.Format(Inv, " {0:0.00}: {1:0.00} m;", x, score));
                if (score < bestScore)
                {
                    bestScore = score;
                    bestTry = x;
                }
            }
            best = best.With(z => set(z, bestTry));
        }
        Tune("heave damping", new[] { 0.15f, 0.3f, 0.5f, 0.7f }, (s, x) => s.heaveDamping = x);
        Tune("roll damping", new[] { 0.05f, 0.1f, 0.2f, 0.35f, 0.7f }, (s, x) => s.rollDamping = x);
        Tune("roll rate x", new[] { 0.8f, 0.9f, 1f, 1.1f, 1.25f }, (s, x) => s.roll = natural.roll * x);
        Tune("pitch rate x", new[] { 0.5f, 0.7f, 1f, 1.4f, 2f }, (s, x) => s.pitch = natural.heave * x);
        Tune("pitch damping", new[] { 0.15f, 0.3f, 0.5f, 0.7f }, (s, x) => s.pitchDamping = x);
        return (plain, Replay(run, best, boat == 3), best, line.ToString());
    }

    static string Said(string who, Compared c) => string.Format(Inv,
        "{0} ({1}): heave error rms {2:0.00} m; tilt error rms {3:0.0} deg (roll {10:0.0}); the worst of bow, stern, beam ends and a mast top {4:0.00} m rms, {5:0.00} m at the 95th percentile, {6:0.00} m at most. Under a pixel (60 deg view, 1080 rows): rms past {7:0} m, 95th percentile past {8:0} m, the worst moment past {9:0} m",
        who, c.springs, c.heaveRms, c.tiltRms, c.pointRms, c.point95, c.pointMost, c.pointRms * PixelsARadian, c.point95 * PixelsARadian, c.pointMost * PixelsARadian, c.rollRms);

    static string Free(int boat, Springs springs)
    {
        var sea = SeaOf();
        var b = Boat(boat, sea);
        var far = springs.Float(b.design);
        Vector3 fullFrom = Vector3.zero, farFrom = Vector3.zero;
        bool started = false;
        for (int s = 0; s < Mathf.RoundToInt((Settle + Watched) / Dt); s++)
        {
            Tick(b);
            if (b.time < Settle) continue;
            if (!started)
            {
                far.From(b.body);
                fullFrom = b.body.position;
                farFrom = far.position;
                started = true;
            }
            far.Step(sea, Dt);
        }
        var fullWent = b.body.position - fullFrom;
        var farWent = far.position - farFrom;
        fullWent.y = farWent.y = 0f;
        return string.Format(Inv, "{0}: in {1:0} s the full model drifted {2:0.0} m ({3:0.0}, {4:0.0}), the far float {5:0.0} m ({6:0.0}, {7:0.0}); apart {8:0.0} m", QuickRun.SeaBoats[boat], Watched, fullWent.magnitude, fullWent.x, fullWent.z, farWent.magnitude, farWent.x, farWent.z, (fullWent - farWent).magnitude);
    }

    static string HandBack(int boat, Springs springs)
    {
        var sea = SeaOf();
        var b = Boat(boat, sea);
        var far = springs.Float(b.design);
        float handAt = 40f, mostBefore = 0f, mostAfter = 0f, tiltBefore = 0f, tiltAfter = 0f;
        bool floating = false;
        float lastVy = 0f;
        for (int s = 0; s < Mathf.RoundToInt((Settle + Watched) / Dt); s++)
        {
            if (b.time >= Settle && b.time < handAt)
            {
                if (!floating)
                {
                    far.From(b.body);
                    floating = true;
                }
                sea.waves.Advance(b.time);
                sea.now = b.time;
                far.Step(sea, Dt);
                b.time += Dt;
                if (b.time >= handAt) far.Into(b.body);
                lastVy = far.velocity.y;
                continue;
            }
            Tick(b);
            float accel = Mathf.Abs(b.body.velocity.y - lastVy) / Dt;
            lastVy = b.body.velocity.y;
            float tilting = new Vector3(b.body.angularVelocity.x, 0f, b.body.angularVelocity.z).magnitude * Mathf.Rad2Deg;
            if (b.time > handAt && b.time < handAt + 3f)
            {
                mostAfter = Mathf.Max(mostAfter, accel);
                tiltAfter = Mathf.Max(tiltAfter, tilting);
            }
            else if (b.time > handAt + 3f)
            {
                mostBefore = Mathf.Max(mostBefore, accel);
                tiltBefore = Mathf.Max(tiltBefore, tilting);
            }
        }
        return string.Format(Inv, "{0}: in the 3 s after the hand back the most heave acceleration {1:0.0} m/s2 and tilt rate {2:0.0} deg/s; over the 27 s of full model after it, {3:0.0} m/s2 and {4:0.0} deg/s", QuickRun.SeaBoats[boat], mostAfter, tiltAfter, mostBefore, tiltBefore);
    }

    static string TenShips(Springs springs)
    {
        var sea = SeaOf();
        var ships = new List<CoreBoat>();
        var floats = new List<FarFloatTrial>();
        for (int i = 0; i < 10; i++)
        {
            var b = QuickRun.SeaBoat(3, sea, 360f * Seeded.Unit(Seed, 30 + i));
            var at = new Vector3(400f * Seeded.Short(Seed, 40 + i), 0f, 400f * Seeded.Short(Seed, 60 + i));
            b.body.position += at;
            ships.Add(b);
            var f = springs.Float(b.design);
            f.From(b.body);
            floats.Add(f);
        }
        int steps = 800;
        double Run(bool ticked, bool floated)
        {
            double time = 0.0;
            return CpuUs(() =>
            {
                for (int s = 0; s < steps; s++)
                {
                    sea.waves.Advance(time);
                    sea.now = time;
                    if (ticked)
                        foreach (var b in ships)
                        {
                            b.time = time;
                            b.Tick(Dt);
                        }
                    if (floated)
                        foreach (var f in floats) f.Step(sea, Dt);
                    time += Dt;
                }
            }, steps);
        }
        double bare = Run(false, false), a = Run(true, false) - bare, c = Run(false, true) - bare;
        return string.Format(Inv, "full model: {0:0} us a step for ten ships ({1:0.0} ms a second of play at 80 steps); far float: {2:0.0} us a step ({3:0.00} ms a second); the float costs {4:0.0}% of the full step", a, a * 80.0 / 1000.0, c, c * 80.0 / 1000.0, 100.0 * c / a);
    }

    static string Plot(Compared c)
    {
        const int w = 900, h = 150, left = 60, gap = 30;
        var svg = new StringBuilder();
        int height = 3 * (h + gap) + 40;
        svg.AppendLine($"<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"{w + left + 20}\" height=\"{height}\" font-family=\"sans-serif\" font-size=\"12\">");
        svg.AppendLine($"<rect width=\"{w + left + 20}\" height=\"{height}\" fill=\"#fff\"/>");
        void Panel(int k, string name, List<float> a, List<float> b, string unit)
        {
            int top = 20 + k * (h + gap);
            float mean = 0f;
            foreach (var x in a) mean += x;
            mean /= a.Count;
            float most = 0.1f;
            for (int i = 0; i < a.Count; i++) most = Mathf.Max(most, Mathf.Max(Mathf.Abs(a[i] - mean), Mathf.Abs(b[i] - mean)));
            most *= 1.1f;
            svg.AppendLine($"<text x=\"{left}\" y=\"{top - 4}\">{name}: dark the full model, orange the far float (40 s shown)</text>");
            svg.AppendLine(string.Format(Inv, "<text x=\"4\" y=\"{0}\">+{1:0.0} {2}</text><text x=\"4\" y=\"{3}\">-{1:0.0}</text>", top + 10, most, unit, top + h));
            svg.AppendLine($"<line x1=\"{left}\" y1=\"{top + h / 2}\" x2=\"{left + w}\" y2=\"{top + h / 2}\" stroke=\"#ccc\"/>");
            int n = Mathf.Min(a.Count, Mathf.RoundToInt(40f / (4f * Dt)));
            foreach (var (ys, colour) in new[] { (a, "#1d3557"), (b, "#e07a1f") })
            {
                var pts = new StringBuilder();
                for (int i = 0; i < n; i++) pts.Append(string.Format(Inv, "{0:0.0},{1:0.0} ", left + (float)i / n * w, top + h * 0.5f - (ys[i] - mean) / most * h * 0.5f));
                svg.AppendLine($"<polyline points=\"{pts}\" fill=\"none\" stroke=\"{colour}\" stroke-width=\"1.6\"/>");
            }
        }
        Panel(0, "pitch", c.fullPitch, c.floatPitch, "deg");
        Panel(1, "roll", c.fullRoll, c.floatRoll, "deg");
        Panel(2, "heave", c.fullHeave, c.floatHeave, "m");
        svg.AppendLine("</svg>");
        return svg.ToString();
    }

    static string Seen(Compared c)
    {
        var d = BoatDesign.Ship;
        var (verts, tris) = HullPlan.Shell(d);
        var moments = new List<(Vector3 fp, Quaternion fr, Vector3 tp, Quaternion tr, float err, float t)>(c.poses);
        moments.Sort((a, b) => b.err.CompareTo(a.err));
        var shown = new List<(Vector3 fp, Quaternion fr, Vector3 tp, Quaternion tr, float err, float t)>();
        foreach (var m in moments)
        {
            bool near = false;
            foreach (var s in shown) near |= Mathf.Abs(s.t - m.t) < 3f;
            if (!near) shown.Add(m);
            if (shown.Count == 3) break;
        }
        shown.Add(moments[moments.Count / 2]);
        float[] distances = { 50f, 150f, 400f };
        float tall = 2f * d.sailHeight + d.depth * 2f;
        float Wide(float dist, bool endOn) => Mathf.Max(70f, (endOn ? Mathf.Max(d.beam * 2.5f, tall * 0.8f) : d.length * 1.2f) * PixelsARadian / dist) + 14f;
        var svg = new StringBuilder();
        float colW = 0f;
        foreach (var dist in distances) colW += Wide(dist, false) + Wide(dist, true) + 16f;
        float rowH = tall * 1.15f * PixelsARadian / distances[0] + 34f;
        int width = (int)colW + 30, height = (int)(shown.Count * rowH) + 70;
        svg.AppendLine($"<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"{width}\" height=\"{height}\" font-family=\"sans-serif\" font-size=\"13\">");
        svg.AppendLine($"<rect width=\"{width}\" height=\"{height}\" fill=\"#cfe0ea\"/>");
        svg.AppendLine("<text x=\"10\" y=\"18\">the ship at 50, 150 and 400 m, from abeam and from ahead, at her true size in pixels on a 1080-row, 60 degree view: the full model filled dark, the far float outlined orange</text>");
        svg.AppendLine("<text x=\"10\" y=\"36\">rows: the three moments the float was furthest off, then a middling one; the mast is a stick 2 x the sail's height</text>");
        for (int r = 0; r < shown.Count; r++)
        {
            var m = shown[r];
            float x0 = 15f;
            float top = 55f + r * rowH;
            foreach (var dist in distances)
                foreach (bool endOn in new[] { false, true })
                {
                    float px = PixelsARadian / dist;
                    float cw = Wide(dist, endOn);
                    float cx = x0 + cw * 0.5f, cy = top + 18f + (2f * d.sailHeight + 0.3f * tall) * px;
                    svg.AppendLine(string.Format(Inv, "<text x=\"{0:0}\" y=\"{1:0}\">{2:0} m {3}</text>", x0, top + 12, dist, endOn ? "ahead" : "abeam, " + m.t.ToString("0.0", Inv) + " s, off " + m.err.ToString("0.00", Inv) + " m"));
                    svg.AppendLine($"<g transform=\"translate({F(cx)},{F(cy)})\">");
                    svg.Append(Silhouette(verts, tris, m.fp, m.fr, m.fp, px, endOn, "fill=\"#1d3557\" stroke=\"#1d3557\" stroke-width=\"0.6\""));
                    svg.Append(Mast(d, m.fp, m.fr, m.fp, px, endOn, "#1d3557"));
                    svg.Append(Silhouette(verts, tris, m.tp, m.tr, m.fp, px, endOn, "fill=\"none\" stroke=\"#e07a1f\" stroke-width=\"1\" opacity=\"0.9\"", true));
                    svg.Append(Mast(d, m.tp, m.tr, m.fp, px, endOn, "#e07a1f"));
                    svg.AppendLine("</g>");
                    x0 += cw + (endOn ? 16f : 0f);
                }
        }
        svg.AppendLine("</svg>");
        return svg.ToString();
    }

    static string F(float x) => x.ToString("0.##", Inv);

    static Vector2 Side(Vector3 world, Vector3 origin, float px, bool endOn)
    {
        var p = world - origin;
        return new Vector2((endOn ? p.x : p.z) * px, -p.y * px);
    }

    static string Silhouette(List<Vector3> verts, List<int> tris, Vector3 at, Quaternion turn, Vector3 origin, float px, bool endOn, string style, bool outline = false)
    {
        var lines = new StringBuilder();
        var yawOnly = Quaternion.Euler(0f, -Mathf.Atan2((turn * Vector3.forward).x, (turn * Vector3.forward).z) * Mathf.Rad2Deg, 0f);
        if (!outline)
        {
            lines.Append($"<g {style}>");
            for (int i = 0; i < tris.Count; i += 3)
            {
                var a = Side(yawOnly * (turn * verts[tris[i]]) + at, origin, px, endOn);
                var b = Side(yawOnly * (turn * verts[tris[i + 1]]) + at, origin, px, endOn);
                var c = Side(yawOnly * (turn * verts[tris[i + 2]]) + at, origin, px, endOn);
                lines.Append(string.Format(Inv, "<polygon points=\"{0:0.#},{1:0.#} {2:0.#},{3:0.#} {4:0.#},{5:0.#}\"/>", a.x, a.y, b.x, b.y, c.x, c.y));
            }
            lines.AppendLine("</g>");
            return lines.ToString();
        }
        var outer = new List<Vector2>();
        foreach (var v in verts) outer.Add(Side(yawOnly * (turn * v) + at, origin, px, endOn));
        var hull = Convex(outer);
        var pts = new StringBuilder();
        foreach (var p in hull) pts.Append(string.Format(Inv, "{0:0.#},{1:0.#} ", p.x, p.y));
        lines.AppendLine($"<polygon points=\"{pts}\" {style}/>");
        return lines.ToString();
    }

    static string Mast(BoatDesign d, Vector3 at, Quaternion turn, Vector3 origin, float px, bool endOn, string colour)
    {
        var yawOnly = Quaternion.Euler(0f, -Mathf.Atan2((turn * Vector3.forward).x, (turn * Vector3.forward).z) * Mathf.Rad2Deg, 0f);
        var foot = Side(yawOnly * (turn * Vector3.zero) + at, origin, px, endOn);
        var top = Side(yawOnly * (turn * new Vector3(0f, 2f * d.sailHeight, 0f)) + at, origin, px, endOn);
        return string.Format(Inv, "<line x1=\"{0:0.#}\" y1=\"{1:0.#}\" x2=\"{2:0.#}\" y2=\"{3:0.#}\" stroke=\"{4}\" stroke-width=\"1.2\"/>\n", foot.x, foot.y, top.x, top.y, colour);
    }

    static List<Vector2> Convex(List<Vector2> p)
    {
        p.Sort((a, b) => a.x != b.x ? a.x.CompareTo(b.x) : a.y.CompareTo(b.y));
        var h = new List<Vector2>();
        for (int pass = 0; pass < 2; pass++)
        {
            int start = h.Count;
            for (int i = 0; i < p.Count; i++)
            {
                var q = pass == 0 ? p[i] : p[p.Count - 1 - i];
                while (h.Count >= start + 2 && Cross(h[h.Count - 2], h[h.Count - 1], q) <= 0f) h.RemoveAt(h.Count - 1);
                h.Add(q);
            }
            h.RemoveAt(h.Count - 1);
        }
        return h;
    }

    static float Cross(Vector2 o, Vector2 a, Vector2 b) => (a.x - o.x) * (b.y - o.y) - (a.y - o.y) * (b.x - o.x);
}
