using System;

namespace Sea
{
    /// <summary>The water at a point: its surface height and the water's own velocity there.</summary>
    public readonly struct WaterPoint
    {
        public readonly double Height;
        public readonly Vec3 Velocity;
        /// <summary>
        /// How much the waves bunch the surface here: 1 on still water, toward 0 where crests
        /// pile up and break. The shader draws foam from the same number, so the foam a player
        /// sees is the sign of a crest that can come aboard (D2).
        /// </summary>
        public readonly double Jacobian;

        public WaterPoint(double height, Vec3 velocity, double jacobian = 1)
        {
            Height = height;
            Velocity = velocity;
            Jacobian = jacobian;
        }
    }

    /// <summary>
    /// The open sea: a sum of Gerstner waves, a pure function of position and time (D3).
    /// The shader draws the same sum; this side answers "how high is the water here, and
    /// how is it moving", for buoyancy and drag. A Gerstner wave moves water in circles,
    /// bunching it under the crests, so a point's height is found by working back to the
    /// water that ended up there (a few fixed-point steps).
    /// </summary>
    public sealed class Waves
    {
        const int Iterations = 4;
        static readonly double Golden = (Math.Sqrt(5) - 1) / 2;

        readonly double[] dirX, dirZ, k, omega, amp, horiz, phase;
        readonly int count;

        /// <summary>The waves of one wind strength, running with a wind blowing toward <paramref name="windTo"/> (radians, from +X toward +Z).</summary>
        public Waves(StrengthRules strength, double windTo, double gravity)
        {
            var w = strength?.waves ?? Array.Empty<WaveRules>();
            count = w.Length;
            dirX = new double[count];
            dirZ = new double[count];
            k = new double[count];
            omega = new double[count];
            amp = new double[count];
            horiz = new double[count];
            phase = new double[count];
            for (int i = 0; i < count; i++)
            {
                double a = windTo + w[i].angle * Math.PI / 180;
                dirX[i] = Math.Cos(a);
                dirZ[i] = Math.Sin(a);
                k[i] = 2 * Math.PI / w[i].length;
                omega[i] = Math.Sqrt(gravity * k[i]);
                amp[i] = w[i].height / 2;
                // Each wave's sideways reach is its share of the steepness. At choppiness 1 the sum
                // of k * reach stays under 1 and the surface never folds; past that the crests
                // crowd where waves meet, and there the sea breaks.
                horiz[i] = strength.choppiness * Math.Min(w[i].steepness, 1) / (k[i] * count);
                double p = w[i].phase ?? 360 * ((i + 1) * Golden % 1);
                phase[i] = p * Math.PI / 180;
            }
        }

        public int Count => count;

        /// <summary>The speed and direction the biggest wave's crests run at (m/s).</summary>
        public Vec3 CrestVelocity
        {
            get
            {
                int big = 0;
                for (int i = 1; i < count; i++) if (amp[i] > amp[big]) big = i;
                return count == 0 ? Vec3.Zero : new Vec3(dirX[big], 0, dirZ[big]) * (omega[big] / k[big]);
            }
        }

        /// <summary>The tallest the sea can stand above its mean level (m).</summary>
        public double MaxHeight
        {
            get
            {
                double s = 0;
                for (int i = 0; i < count; i++) s += amp[i];
                return s;
            }
        }

        /// <summary>The surface height at (x, z) at time t.</summary>
        public double Height(double x, double z, double t) => Sample(x, z, t, 0).Height;

        /// <summary>The surface height at (x, z) at time t, and the water's velocity <paramref name="depth"/> below the surface (orbits shrink with depth).</summary>
        public WaterPoint Sample(double x, double z, double t, double depth)
        {
            // Find the water x0 that the waves carried to x: x = x0 + D(x0).
            double x0 = x, z0 = z;
            for (int it = 0; it < Iterations; it++)
            {
                double ox = 0, oz = 0;
                for (int i = 0; i < count; i++)
                {
                    double c = horiz[i] * Math.Cos(Theta(i, x0, z0, t));
                    ox += c * dirX[i];
                    oz += c * dirZ[i];
                }
                x0 = x - ox;
                z0 = z - oz;
            }

            double y = 0, vx = 0, vy = 0, vz = 0, jxx = 1, jxz = 0, jzz = 1;
            double d = Math.Max(0, depth);
            for (int i = 0; i < count; i++)
            {
                double th = Theta(i, x0, z0, t);
                double s = Math.Sin(th), c = Math.Cos(th);
                y += amp[i] * s;
                double bunch = horiz[i] * k[i] * s;
                jxx -= bunch * dirX[i] * dirX[i];
                jxz -= bunch * dirX[i] * dirZ[i];
                jzz -= bunch * dirZ[i] * dirZ[i];
                double fade = d > 0 ? Math.Exp(-k[i] * d) : 1;
                // The water itself moves in circles as big as the wave (amp), whatever the
                // choppiness does to the surface's shape: choppy crests mustn't fling boats.
                double h = Math.Min(horiz[i], amp[i]) * omega[i] * s * fade;
                vx += h * dirX[i];
                vz += h * dirZ[i];
                vy -= amp[i] * omega[i] * c * fade;
            }
            return new WaterPoint(y, new Vec3(vx, vy, vz), jxx * jzz - jxz * jxz);
        }

        double Theta(int i, double x0, double z0, double t) =>
            k[i] * (dirX[i] * x0 + dirZ[i] * z0) - omega[i] * t + phase[i];
    }

    /// <summary>What lies under the water.</summary>
    public interface ISeabed
    {
        /// <summary>The seabed's height at (x, z); very low in deep water.</summary>
        double Height(double x, double z);
    }

    /// <summary>Deep water everywhere.</summary>
    public sealed class DeepWater : ISeabed
    {
        public double Height(double x, double z) => -1000;
    }

    /// <summary>
    /// The sea a boat sails on: the waves of the wind's strength, the wind itself, a current
    /// and the seabed. Everything here is a function of the rules, the weather and the time,
    /// so every machine computes the same sea from the shared clock (D3).
    /// </summary>
    public sealed class SeaState
    {
        public readonly SeaRules Rules;
        public readonly Waves Waves;
        /// <summary>The true wind's velocity (m/s), level.</summary>
        public readonly Vec3 Wind;
        /// <summary>A current running everywhere (m/s); a field later.</summary>
        public Vec3 Current = Vec3.Zero;
        public ISeabed Seabed = new DeepWater();
        public readonly int Strength;

        /// <summary>The sea at wind strength <paramref name="strength"/> (0 to 4), the wind blowing from <paramref name="windFromDegrees"/> (0 is from +X, 90 from +Z).</summary>
        public SeaState(SeaRules rules, int strength, double windFromDegrees)
        {
            Rules = rules;
            Strength = Math.Max(0, Math.Min(rules.strengths.Length - 1, strength));
            var s = rules.strengths[Strength];
            double to = (windFromDegrees + 180) * Math.PI / 180;
            Wind = new Vec3(Math.Cos(to), 0, Math.Sin(to)) * s.wind;
            Waves = new Waves(s, to, rules.gravity);
        }

        public double Height(double x, double z, double t) => Waves.Height(x, z, t);

        Vec3 crest = new Vec3(double.NaN, 0, 0);

        /// <summary>How hard the sea is breaking at a point: 0 where it isn't, toward 1 in the worst of a breaking crest.</summary>
        public static double Breaking(WaterPoint p, BreakingRules r) =>
            r == null || r.jacobian <= 0 ? 0 : Math.Max(0, Math.Min(1, (r.jacobian - p.Jacobian) / r.jacobian));

        /// <summary>
        /// The surface height, and the water's velocity (waves plus current) at a depth. In a
        /// breaking crest the water near the top tumbles forward at up to the crest's own speed:
        /// that surge is what knocks a small boat down and fills it.
        /// </summary>
        public WaterPoint Sample(double x, double z, double t, double depth)
        {
            var p = Waves.Sample(x, z, t, depth);
            var v = p.Velocity + Current;
            var br = Rules.breaking;
            double breaking = Breaking(p, br);
            if (breaking > 0)
            {
                if (double.IsNaN(crest.X)) crest = Waves.CrestVelocity;
                v += crest * (br.surge * breaking * Math.Exp(-Math.Max(0, depth) / Math.Max(0.1, br.reach)));
            }
            return new WaterPoint(p.Height, v, p.Jacobian);
        }
    }
}
