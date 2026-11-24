using System;

namespace Sea
{
    // Right-handed, Y up. On a boat: +X is forward (the bow), +Y up, +Z starboard.

    /// <summary>A 3D vector in doubles.</summary>
    public readonly struct Vec3
    {
        public readonly double X, Y, Z;

        public Vec3(double x, double y, double z)
        {
            X = x;
            Y = y;
            Z = z;
        }

        public static readonly Vec3 Zero = new Vec3(0, 0, 0);
        public static readonly Vec3 Up = new Vec3(0, 1, 0);
        public static readonly Vec3 Forward = new Vec3(1, 0, 0);
        public static readonly Vec3 Starboard = new Vec3(0, 0, 1);

        public static Vec3 operator +(Vec3 a, Vec3 b) => new Vec3(a.X + b.X, a.Y + b.Y, a.Z + b.Z);
        public static Vec3 operator -(Vec3 a, Vec3 b) => new Vec3(a.X - b.X, a.Y - b.Y, a.Z - b.Z);
        public static Vec3 operator -(Vec3 a) => new Vec3(-a.X, -a.Y, -a.Z);
        public static Vec3 operator *(Vec3 a, double s) => new Vec3(a.X * s, a.Y * s, a.Z * s);
        public static Vec3 operator *(double s, Vec3 a) => new Vec3(a.X * s, a.Y * s, a.Z * s);
        public static Vec3 operator /(Vec3 a, double s) => new Vec3(a.X / s, a.Y / s, a.Z / s);

        public static double Dot(Vec3 a, Vec3 b) => a.X * b.X + a.Y * b.Y + a.Z * b.Z;

        public static Vec3 Cross(Vec3 a, Vec3 b) =>
            new Vec3(a.Y * b.Z - a.Z * b.Y, a.Z * b.X - a.X * b.Z, a.X * b.Y - a.Y * b.X);

        public double LengthSq => X * X + Y * Y + Z * Z;
        public double Length => Math.Sqrt(LengthSq);

        public Vec3 Normalized()
        {
            double l = Length;
            return l > 1e-12 ? this / l : Zero;
        }

        /// <summary>This vector with its Y dropped.</summary>
        public Vec3 Flat => new Vec3(X, 0, Z);

        public static Vec3 From(double[] a) => a == null || a.Length < 3 ? Zero : new Vec3(a[0], a[1], a[2]);

        public override string ToString() => $"({X:0.###}, {Y:0.###}, {Z:0.###})";
    }

    /// <summary>A unit quaternion: an orientation.</summary>
    public readonly struct Quat
    {
        public readonly double W, X, Y, Z;

        public Quat(double w, double x, double y, double z)
        {
            W = w;
            X = x;
            Y = y;
            Z = z;
        }

        public static readonly Quat Identity = new Quat(1, 0, 0, 0);

        public static Quat FromAxisAngle(Vec3 axis, double radians)
        {
            var a = axis.Normalized();
            double s = Math.Sin(radians / 2);
            return new Quat(Math.Cos(radians / 2), a.X * s, a.Y * s, a.Z * s);
        }

        public static Quat operator *(Quat a, Quat b) => new Quat(
            a.W * b.W - a.X * b.X - a.Y * b.Y - a.Z * b.Z,
            a.W * b.X + a.X * b.W + a.Y * b.Z - a.Z * b.Y,
            a.W * b.Y - a.X * b.Z + a.Y * b.W + a.Z * b.X,
            a.W * b.Z + a.X * b.Y - a.Y * b.X + a.Z * b.W);

        public Quat Conjugate => new Quat(W, -X, -Y, -Z);

        public Quat Normalized()
        {
            double l = Math.Sqrt(W * W + X * X + Y * Y + Z * Z);
            return new Quat(W / l, X / l, Y / l, Z / l);
        }

        /// <summary>Rotates a vector by this orientation.</summary>
        public Vec3 Rotate(Vec3 v)
        {
            var q = new Vec3(X, Y, Z);
            var t = 2.0 * Vec3.Cross(q, v);
            return v + W * t + Vec3.Cross(q, t);
        }

        /// <summary>Rotates a world vector into this frame (the inverse rotation).</summary>
        public Vec3 InverseRotate(Vec3 v) => Conjugate.Rotate(v);

        /// <summary>This orientation turned by a world angular velocity for dt seconds.</summary>
        public Quat Integrate(Vec3 omega, double dt)
        {
            var w = new Quat(0, omega.X, omega.Y, omega.Z) * this;
            double h = 0.5 * dt;
            return new Quat(W + h * w.W, X + h * w.X, Y + h * w.Y, Z + h * w.Z).Normalized();
        }
    }

    /// <summary>A 3x3 matrix, for inertia tensors.</summary>
    public readonly struct Mat3
    {
        public readonly double M00, M01, M02, M10, M11, M12, M20, M21, M22;

        public Mat3(double m00, double m01, double m02, double m10, double m11, double m12, double m20, double m21, double m22)
        {
            M00 = m00; M01 = m01; M02 = m02;
            M10 = m10; M11 = m11; M12 = m12;
            M20 = m20; M21 = m21; M22 = m22;
        }

        public static readonly Mat3 ZeroMatrix = new Mat3(0, 0, 0, 0, 0, 0, 0, 0, 0);

        public static Mat3 Diagonal(double a, double b, double c) => new Mat3(a, 0, 0, 0, b, 0, 0, 0, c);

        public static Mat3 operator +(Mat3 a, Mat3 b) => new Mat3(
            a.M00 + b.M00, a.M01 + b.M01, a.M02 + b.M02,
            a.M10 + b.M10, a.M11 + b.M11, a.M12 + b.M12,
            a.M20 + b.M20, a.M21 + b.M21, a.M22 + b.M22);

        public static Vec3 operator *(Mat3 m, Vec3 v) => new Vec3(
            m.M00 * v.X + m.M01 * v.Y + m.M02 * v.Z,
            m.M10 * v.X + m.M11 * v.Y + m.M12 * v.Z,
            m.M20 * v.X + m.M21 * v.Y + m.M22 * v.Z);

        /// <summary>The inertia of a point mass m at r about the origin.</summary>
        public static Mat3 PointInertia(double m, Vec3 r)
        {
            double xx = r.X * r.X, yy = r.Y * r.Y, zz = r.Z * r.Z;
            return new Mat3(
                m * (yy + zz), -m * r.X * r.Y, -m * r.X * r.Z,
                -m * r.X * r.Y, m * (xx + zz), -m * r.Y * r.Z,
                -m * r.X * r.Z, -m * r.Y * r.Z, m * (xx + yy));
        }

        public Mat3 Inverse()
        {
            double c00 = M11 * M22 - M12 * M21, c01 = M02 * M21 - M01 * M22, c02 = M01 * M12 - M02 * M11;
            double c10 = M12 * M20 - M10 * M22, c11 = M00 * M22 - M02 * M20, c12 = M02 * M10 - M00 * M12;
            double c20 = M10 * M21 - M11 * M20, c21 = M01 * M20 - M00 * M21, c22 = M00 * M11 - M01 * M10;
            double det = M00 * c00 + M01 * c10 + M02 * c20;
            double k = 1.0 / det;
            return new Mat3(c00 * k, c01 * k, c02 * k, c10 * k, c11 * k, c12 * k, c20 * k, c21 * k, c22 * k);
        }
    }
}
