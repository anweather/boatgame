using UnityEngine;

// The strokes an animal's body is made of (#246, AshoreShapes) and the one mesh every animal in sight is written into: tubes lofted from ring to ring, flat faces for ears, wings and horns, and a frame each stroke is put in, so a head turns on its neck. A corner holds a place, a normal and a colour in linear light whose alpha is how much it shines by itself. Kept arrays, so a frame makes nothing new.
public sealed class AshoreBody
{
    public struct Ring
    {
        public Vector3 at, side;
        public float wide, high;
        public Color back, belly;

        public Ring(float x, float y, float z, float wide, float high, Color back, Color belly)
        {
            at = new Vector3(x, y, z);
            side = default;
            this.wide = wide;
            this.high = high;
            this.back = back;
            this.belly = belly;
        }

        public Ring(Vector3 at, float wide, float high, Color back, Color belly)
        {
            this.at = at;
            side = default;
            this.wide = wide;
            this.high = high;
            this.back = back;
            this.belly = belly;
        }
    }

    public struct Frame
    {
        public Vector3 at, x, y, z;

        public static readonly Frame Still = new() { x = Vector3.right, y = Vector3.up, z = Vector3.forward };

        public Vector3 Put(Vector3 p) => at + x * p.x + y * p.y + z * p.z;

        public Vector3 Way(Vector3 v) => x * v.x + y * v.y + z * v.z;

        public Frame Of(in Frame inner) => new() { at = Put(inner.at), x = Way(inner.x), y = Way(inner.y), z = Way(inner.z) };

        public Frame At(Vector3 p, float yaw = 0f, float pitch = 0f, float roll = 0f)
        {
            float cy = Mathf.Cos(yaw), sy = Mathf.Sin(yaw), cp = Mathf.Cos(pitch), sp = Mathf.Sin(pitch), cr = Mathf.Cos(roll), sr = Mathf.Sin(roll);
            var ahead = new Vector3(sy * cp, sp, cy * cp);
            var side = new Vector3(cy, 0f, -sy);
            var above = Vector3.Cross(ahead, side);
            return new Frame { at = Put(p), z = Way(ahead), x = Way(side * cr + above * sr), y = Way(above * cr - side * sr) };
        }
    }

    public const int MostRings = 12;

    public Vector3[] verts = new Vector3[4096], normals = new Vector3[4096];
    public Color[] colours = new Color[4096];
    public int[] tris = new int[16384];
    public int corners, indices;
    public Frame frame = Frame.Still;
    public readonly Ring[] rings = new Ring[MostRings];
    public readonly Vector3[] points = new Vector3[MostRings];

    static readonly Vector2[][] Rounds = Rounded(24);

    static Vector2[][] Rounded(int most)
    {
        var all = new Vector2[most + 1][];
        for (int sides = 1; sides <= most; sides++)
        {
            all[sides] = new Vector2[sides];
            for (int s = 0; s < sides; s++)
            {
                float a = (s + 0.5f) * Mathf.PI * 2f / sides;
                all[sides][s] = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
            }
        }
        return all;
    }

    public int Tris => indices / 3;

    public void Clear()
    {
        corners = indices = 0;
        frame = Frame.Still;
    }

    float unscaled = 1f;

    void Room(int more, int moreTris)
    {
        unscaled = 1f / frame.x.magnitude;
        if (corners + more > verts.Length)
        {
            int size = Mathf.Max(verts.Length * 2, corners + more);
            System.Array.Resize(ref verts, size);
            System.Array.Resize(ref normals, size);
            System.Array.Resize(ref colours, size);
        }
        if (indices + moreTris > tris.Length) System.Array.Resize(ref tris, Mathf.Max(tris.Length * 2, indices + moreTris));
    }

    int Corner(Vector3 p, Vector3 n, Color c)
    {
        verts[corners] = frame.Put(p);
        normals[corners] = frame.Way(n) * unscaled;
        colours[corners] = c;
        return corners++;
    }

    void Add(int a, int b, int c)
    {
        tris[indices++] = a;
        tris[indices++] = b;
        tris[indices++] = c;
    }

    public void Tube(int count, int sides, bool shut = true) => Tube(count, sides, shut, shut);

    public void Tube(int count, int sides, bool shutFirst, bool shutLast)
    {
        Room(count * sides + 2, count * sides * 6);
        int first = corners;
        for (int k = 0; k < count; k++)
        {
            ref var r = ref rings[k];
            var along = rings[Mathf.Min(k + 1, count - 1)].at - rings[Mathf.Max(k - 1, 0)].at;
            along = along.sqrMagnitude > 1e-12f ? along.normalized : Vector3.forward;
            var right = (r.side != default ? r.side - along * Vector3.Dot(along, r.side) : Mathf.Abs(along.x) > 0.97f ? Vector3.forward - along * along.z : Vector3.right - along * along.x).normalized;
            var up = Vector3.Cross(along, right);
            var round = Rounds[sides];
            float flat = 1f / Mathf.Max(r.wide, 1e-3f), steep = 1f / Mathf.Max(r.high, 1e-3f);
            for (int s = 0; s < sides; s++)
            {
                float x = round[s].x, y = round[s].y, nx = x * flat, ny = y * steep, whole = 1f / Mathf.Sqrt(nx * nx + ny * ny);
                var n = right * (nx * whole) + up * (ny * whole);
                Corner(r.at + right * (x * r.wide) + up * (y * r.high), n, Color.Lerp(r.belly, r.back, Mathf.Clamp01((r.side != default ? Vector3.Dot(n, up) : n.y) * 1.5f + 0.42f)));
            }
        }
        for (int k = 0; k + 1 < count; k++)
            for (int s = 0; s < sides; s++)
            {
                int a = first + k * sides + s, b = first + k * sides + (s + 1) % sides, c = a + sides, d = b + sides;
                Add(a, c, b);
                Add(b, c, d);
            }
        for (int end = 0; end < 2; end++)
        {
            if (!(end == 0 ? shutFirst : shutLast)) continue;
            int at = end == 0 ? 0 : count - 1, ring = first + at * sides;
            var way = (rings[at].at - rings[end == 0 ? 1 : count - 2].at).normalized;
            int tip = Corner(rings[at].at + way * (0.35f * Mathf.Min(rings[at].wide, rings[at].high)), way, Color.Lerp(rings[at].belly, rings[at].back, 0.55f));
            for (int s = 0; s < sides; s++) Add(tip, ring + (end == 0 ? s : (s + 1) % sides), ring + (end == 0 ? (s + 1) % sides : s));
        }
    }

    public void Face(Vector3 a, Vector3 b, Vector3 c, Color ca, Color cb, Color cc)
    {
        Room(3, 3);
        var n = Vector3.Cross(b - a, c - a).normalized;
        int k = Corner(a, n, ca);
        Corner(b, n, cb);
        Corner(c, n, cc);
        Add(k, k + 1, k + 2);
    }

    public void Kite(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Color root, Color tip)
    {
        Room(4, 6);
        var n = Vector3.Cross(b - a, c - a) + Vector3.Cross(c - a, d - a);
        n = n.sqrMagnitude > 1e-14f ? n.normalized : Vector3.up;
        int k = Corner(a, n, root);
        Corner(b, n, Color.Lerp(root, tip, 0.5f));
        Corner(c, n, tip);
        Corner(d, n, Color.Lerp(root, tip, 0.5f));
        Add(k, k + 1, k + 2);
        Add(k, k + 2, k + 3);
    }

    public void Limb(Vector3 from, Vector3 joint, Vector3 to, float thick, float mid, float thin, int sides, Color high, Color low)
    {
        rings[0] = new Ring(from, thick * 0.75f, thick, high, high);
        rings[1] = new Ring(joint, mid, mid, Color.Lerp(high, low, 0.45f), Color.Lerp(high, low, 0.45f));
        rings[2] = new Ring(to, thin, thin, low, low);
        Tube(3, sides);
    }

    public void Bead(Vector3 at, float size, Color c)
    {
        Room(6, 24);
        int k = Corner(at + Vector3.up * size, Vector3.up, c);
        Corner(at + Vector3.right * size, Vector3.right, c);
        Corner(at + Vector3.forward * size, Vector3.forward, c);
        Corner(at + Vector3.left * size, Vector3.left, c);
        Corner(at + Vector3.back * size, Vector3.back, c);
        Corner(at + Vector3.down * size, Vector3.down, c);
        for (int s = 0; s < 4; s++)
        {
            Add(k, k + 1 + s, k + 1 + (s + 1) % 4);
            Add(k + 5, k + 1 + (s + 1) % 4, k + 1 + s);
        }
    }

    public static Vector3 Knee(Vector3 hip, Vector3 foot, float upper, float lower, Vector3 bend)
    {
        var to = foot - hip;
        float d = Mathf.Clamp(to.magnitude, Mathf.Abs(upper - lower) + 0.001f, upper + lower - 0.001f);
        var way = to.sqrMagnitude > 1e-10f ? to.normalized : Vector3.down;
        float along = (upper * upper - lower * lower + d * d) / (2f * d), off = Mathf.Sqrt(Mathf.Max(0f, upper * upper - along * along));
        var side = bend - way * Vector3.Dot(bend, way);
        return hip + way * along + (side.sqrMagnitude > 1e-10f ? side.normalized : Vector3.forward) * off;
    }
}
