using UnityEngine;

// The limes of the lord's avenue and court (#1824), pollarded: a straight trunk cut at three metres so many times that it ends in a knuckled head, arms out from it, and on every arm a round tuft of leaves, thick enough to shade the drive. Leaf by leaf within reach, in larger leaves farther off, and as one round crown from the bay.
public sealed class CastleLimes
{
    public const float Trunk = 3f, Arms = 7f, Tuft = 1.35f;
    static readonly Color32 Bark = new(112, 98, 78, 255), Shade = new(38, 54, 22, 255);
    static readonly Color32[] Leaves = { new(104, 132, 54, 255), new(122, 148, 62, 255), new(88, 118, 48, 255), new(138, 156, 74, 255) };

    readonly CastlePlan plan;
    readonly CastleMason m;

    public CastleLimes(CastlePlan plan, CastleMason mason) => (this.plan, m) = (plan, mason);

    public void Lay()
    {
        for (int k = 0; k < 11; k++)
            for (int s = -1; s <= 1; s += 2) One(new Vector2(-172f - k * 13f, s * 10.5f), k * 2 + (s + 1) / 2);
        int n = 40;
        foreach (var (x, z) in new[] { (-250f, 50f), (-262f, 58f), (-244f, -42f), (-300f, -78f), (-306f, 74f), (-196f, -30f), (-206f, 34f), (-312f, -48f), (-318f, 50f), (-208f, 108f), (-178f, 74f), (-250f, -116f) }) One(new Vector2(x, z), n++);
    }

    float U(int n, int k, int of) => Seeded.Unit(n, k, 18320 + of);

    void One(Vector2 at, int n)
    {
        m.Stand(at, plan.ground.High(at), CastleMason.Round(1f, 360f * U(n, 0, 0)));
        float tall = Trunk * (0.92f + 0.16f * U(n, 1, 0));
        m.Use(CastleStuff.Timber, Bark, CastleSeen.Close);
        m.Drum(0f, 0f, 0.42f, 0.27f, -0.2f, 0.7f, 8, 0f, false);
        m.Drum(0f, 0f, 0.27f, 0.24f, 0.7f, tall, 8, 0f, false);
        bool was = m.solid;
        m.solid = false;
        m.Use(CastleStuff.Timber, Bark, CastleSeen.Far);
        m.Drum(0f, 0f, 0.36f, 0.24f, -0.2f, tall, 4, 0f, false);
        m.Use(CastleStuff.Timber, Bark, CastleSeen.Close);
        m.Drum(0f, 0f, 0.24f, 0.36f, tall, tall + 0.3f, 8, 0f, false);
        m.Drum(0f, 0f, 0.36f, 0.12f, tall + 0.3f, tall + 0.6f, 8, 0f, false);
        for (int k = 0; k < (int)Arms; k++)
        {
            float turn = 360f * (k + 0.5f * U(n, k, 1)) / Arms, out_ = k == 0 ? 0.2f : 1.5f + 0.35f * U(n, k, 2), up = k == 0 ? 2.5f : 1.25f + 0.7f * U(n, k, 3);
            Vector2 way = CastleMason.Round(1f, turn);
            Vector3 from = new(way.x * 0.15f, tall + 0.25f, way.y * 0.15f), to = new(way.x * out_, tall + up, way.y * out_);
            m.Use(CastleStuff.Timber, Bark, CastleSeen.Close);
            m.Loft(new[] { from, Vector3.Lerp(from, to, 0.55f) - 0.12f * Vector3.up, to }, new[] { new Vector2(0.13f, 0.13f), new Vector2(0.085f, 0.085f), new Vector2(0.12f, 0.12f) }, 5, false);
            Crown(to + new Vector3(way.x * 0.35f, 0.55f, way.y * 0.35f), n * 16 + k);
        }
        m.Use(CastleStuff.Leaf, Leaves[n % 2], CastleSeen.Far);
        m.Drum(0f, 0f, 1.5f, 3f, tall + 0.6f, tall + 1.7f, 8, 0f, false);
        m.Drum(0f, 0f, 3f, 2.5f, tall + 1.7f, tall + 3.2f, 8, 0f, false);
        m.Drum(0f, 0f, 2.5f, 0.5f, tall + 3.2f, tall + 4.5f, 8);
        m.solid = was;
    }

    void Crown(Vector3 at, int seed)
    {
        m.Use(CastleStuff.Leaf, Shade, CastleSeen.Close);
        m.Drum(at.x, at.z, 0.2f, 0.75f, at.y - 0.85f, at.y, 6, 0f, false);
        m.Drum(at.x, at.z, 0.75f, 0.2f, at.y, at.y + 0.85f, 6, 0f, false);
        Leafed(at, seed, 34, 0.30f, CastleSeen.Close);
        Leafed(at, seed + 5000, 64, 0.17f, CastleSeen.Hand);
    }

    void Leafed(Vector3 at, int seed, int many, float size, CastleSeen seen)
    {
        for (int k = 0; k < many; k++)
        {
            float y = 2f * U(seed, k, 5) - 1f, a = 6.2832f * U(seed, k, 6), r = Mathf.Sqrt(1f - y * y), reach = Tuft * (0.72f + 0.34f * U(seed, k, 7)), spin = 6.2832f * U(seed, k, 8), own = size * (0.75f + 0.6f * U(seed, k, 9));
            Vector3 out_ = new(r * Mathf.Cos(a), y, r * Mathf.Sin(a)), side = Vector3.Cross(out_, Mathf.Abs(y) > 0.9f ? Vector3.right : Vector3.up).normalized, up = Vector3.Cross(side, out_);
            Vector3 s = (side * Mathf.Cos(spin) + up * Mathf.Sin(spin)) * own, t = (up * Mathf.Cos(spin) - side * Mathf.Sin(spin)) * own * 0.8f + out_ * (own * 0.45f), p = at + new Vector3(out_.x, out_.y * 0.92f, out_.z) * reach;
            m.Use(CastleStuff.Leaf, Leaves[(int)(3.99f * U(seed, k, 10))], seen);
            m.Soft(p - s, p - t, p + s, p + t, out_, out_, out_, out_);
        }
    }
}
