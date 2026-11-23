namespace Sea
{
    /// <summary>
    /// A rigid body: position of its centre of mass, orientation, and the forces on it this
    /// step. Semi-implicit Euler at a fixed step. The host runs it (D4 in the 5e game: physics
    /// is decided on one machine, and the result is sent).
    /// </summary>
    public sealed class Body
    {
        public double Mass;
        public Mat3 Inertia;
        Mat3 inverseInertia;

        public Vec3 Position;
        public Quat Orientation = Quat.Identity;
        public Vec3 Velocity;
        public Vec3 AngularVelocity;

        Vec3 force, torque;

        public void SetMass(double mass, Mat3 inertia)
        {
            Mass = mass;
            Inertia = inertia;
            inverseInertia = inertia.Inverse();
        }

        /// <summary>A point in body coordinates (about the centre of mass) in the world.</summary>
        public Vec3 ToWorld(Vec3 local) => Position + Orientation.Rotate(local);

        public Vec3 PointVelocity(Vec3 world) => Velocity + Vec3.Cross(AngularVelocity, world - Position);

        public void AddForce(Vec3 f) => force += f;

        public void AddForceAt(Vec3 f, Vec3 world)
        {
            force += f;
            torque += Vec3.Cross(world - Position, f);
        }

        public void AddTorque(Vec3 t) => torque += t;

        /// <summary>Steps the body by dt with the forces added since the last step, <paramref name="extraMass"/> riding along (water in the hull).</summary>
        public void Integrate(double dt, double extraMass, Mat3 extraInertia)
        {
            double m = Mass + extraMass;
            Velocity += force * (dt / m);
            // The inverse world inertia: R I^-1 R^T, applied as rotate-in, multiply, rotate-out.
            var iLocal = extraMass > 0 ? (Inertia + extraInertia).Inverse() : inverseInertia;
            var tLocal = Orientation.InverseRotate(torque);
            AngularVelocity += Orientation.Rotate(iLocal * tLocal) * dt;
            Position += Velocity * dt;
            Orientation = Orientation.Integrate(AngularVelocity, dt);
            force = Vec3.Zero;
            torque = Vec3.Zero;
        }
    }
}
