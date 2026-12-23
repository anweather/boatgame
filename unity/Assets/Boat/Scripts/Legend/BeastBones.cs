using UnityEngine;

// The bones a dinosaur is moved by (K44): where each stands and which way it points when the animal is at rest, and from the same bones posed, the matrix each hands the shader that carries its share of the skin (BeastMesh). A posed bone may be a little longer or wider than at rest, for a foot that spreads or a flank that breathes.
public sealed class BeastBones
{
    public struct Bone
    {
        public Vector3 at, x, y, z;

        public static Bone Of(Vector3 at, Vector3 way, Vector3 up)
        {
            var z = way.sqrMagnitude > 1e-12f ? way.normalized : Vector3.forward;
            var x = Vector3.Cross(up, z);
            x = x.sqrMagnitude > 1e-8f ? x.normalized : Vector3.right;
            return new Bone { at = at, z = z, x = x, y = Vector3.Cross(z, x) };
        }

        public Vector3 Put(Vector3 p) => at + x * p.x + y * p.y + z * p.z;

        public Vector3 Way(Vector3 v) => x * v.x + y * v.y + z * v.z;

        public Vector3 Own(Vector3 p) => new(Vector3.Dot(p - at, x), Vector3.Dot(p - at, y), Vector3.Dot(p - at, z));

        public Bone Scaled(float wide, float high, float along)
        {
            var b = this;
            b.x *= wide;
            b.y *= high;
            b.z *= along;
            return b;
        }
    }

    public readonly Bone[] rest, posed;
    public readonly float[] lowerLong = new float[64];

    public BeastBones(int count)
    {
        rest = new Bone[count];
        posed = new Bone[count];
    }

    public BeastBones(BeastBones like)
    {
        rest = like.rest;
        lowerLong = like.lowerLong;
        posed = new Bone[like.rest.Length];
    }

    public int Count => rest.Length;

    public void Carry(int bone, int by, Bone extra)
    {
        var own = rest[bone];
        var r = rest[by];
        var p = posed[by];
        var at = p.Put(r.Own(own.at));
        Vector3 Turned(Vector3 v) => p.Way(new Vector3(Vector3.Dot(v, r.x), Vector3.Dot(v, r.y), Vector3.Dot(v, r.z)));
        var frame = new Bone { at = at, x = Turned(own.x), y = Turned(own.y), z = Turned(own.z) };
        posed[bone] = new Bone { at = at, x = frame.Way(extra.x), y = frame.Way(extra.y), z = frame.Way(extra.z) };
    }

    public static Bone Turn(float pitch, float yaw)
    {
        float cp = Mathf.Cos(pitch), sp = Mathf.Sin(pitch), cy = Mathf.Cos(yaw), sy = Mathf.Sin(yaw);
        var z = new Vector3(sy * cp, sp, cy * cp);
        var x = new Vector3(cy, 0f, -sy);
        return new Bone { x = x, y = Vector3.Cross(z, x), z = z };
    }

    public Vector3 Moved(int bone, Vector3 restPlace) => posed[bone].Put(rest[bone].Own(restPlace));

    public Matrix4x4 Matrix(int bone, Bone stands)
    {
        var r = rest[bone];
        var p = posed[bone];
        Vector3 Column(float x, float y, float z) => stands.Way(p.x * x + p.y * y + p.z * z);
        Vector3 a = Column(r.x.x, r.y.x, r.z.x), b = Column(r.x.y, r.y.y, r.z.y), c = Column(r.x.z, r.y.z, r.z.z);
        var at = stands.Put(p.at) - a * r.at.x - b * r.at.y - c * r.at.z;
        var m = new Matrix4x4 { m00 = a.x, m10 = a.y, m20 = a.z, m01 = b.x, m11 = b.y, m21 = b.z, m02 = c.x, m12 = c.y, m22 = c.z, m03 = at.x, m13 = at.y, m23 = at.z, m33 = 1f };
        return m;
    }

    public void Limb(int upper, int lower, Vector3 hip, Vector3 joint, Vector3 foot, Vector3 bend)
    {
        float upperLong = (rest[lower].at - rest[upper].at).magnitude, whole = (foot - joint).magnitude;
        posed[upper] = Bone.Of(hip, joint - hip, bend).Scaled(1f, 1f, (joint - hip).magnitude / upperLong);
        posed[lower] = Bone.Of(joint, foot - joint, bend).Scaled(1f, 1f, whole / Mathf.Max(lowerLong[lower], 1e-3f));
    }

    public static Vector3 Knee(Vector3 hip, Vector3 foot, float upper, float lower, Vector3 bend)
    {
        var to = foot - hip;
        float d = to.magnitude;
        var way = to / Mathf.Max(d, 1e-5f);
        if (d >= upper + lower) return hip + to * (upper / (upper + lower));
        d = Mathf.Max(d, Mathf.Abs(upper - lower) + 1e-3f);
        float along = (upper * upper - lower * lower + d * d) / (2f * d), off = Mathf.Sqrt(Mathf.Max(0f, upper * upper - along * along));
        var side = bend - way * Vector3.Dot(bend, way);
        return hip + way * along + (side.sqrMagnitude > 1e-10f ? side.normalized : Vector3.forward) * off;
    }
}
