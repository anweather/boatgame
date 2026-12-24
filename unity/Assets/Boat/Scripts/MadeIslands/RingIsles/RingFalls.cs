using UnityEngine;

// The falls from the inner rim of the ring with one gap (brief 440) and what the wind does to them: thin water from the high side's headwall that in still air comes down to the rubble, in a fresh wind is drawn out sideways and ends as drops, and in a gale is lifted away before it is half way down, so that a crew below reads the wind over the rim by them. The place of a thread of it is a plain sum of how far down it is, the wind and the thread's own numbers. Metres from the island's middle; the wind in the game's levels.
public sealed class RingFalls
{
    public const int Many = 3;
    public const float LiftedFrom = 1.2f, LiftedWhole = 4.5f, LeastLeft = 0.34f, WholeTime = 5.2f;

    public readonly struct Fall
    {
        public readonly Vector3 lip, across, out_;
        public readonly float tall, wide;
        public readonly int salt;

        public Fall(Vector3 lip, Vector3 out_, float tall, float wide, int salt)
        {
            (this.lip, this.out_, this.tall, this.wide, this.salt) = (lip, out_, tall, wide, salt);
            across = new Vector3(out_.z, 0f, -out_.x);
        }

        public float Reaches(float wind) => Mathf.Lerp(1f, LeastLeft, Mathf.Clamp01((wind - LiftedFrom) / (LiftedWhole - LiftedFrom)));

        public Vector3 At(float t, float wind, Vector2 toward, float a, float b)
        {
            float blown = 7.5f * wind * wind / 4f * t * t * WholeTime * 0.5f, lifts = Mathf.Max(0f, wind - 3f) * 14f * t * t * t;
            var at = lip + across * ((a - 0.5f) * wide * (1f + 1.6f * t)) + out_ * (3f + (RingIsle.Leans + 0.06f) * tall * t + 5f * t * b);
            return at + new Vector3(toward.x, 0f, toward.y) * (blown * (0.5f + b)) + Vector3.down * (tall * t) + Vector3.up * (lifts * b);
        }
    }

    public readonly Fall[] all = new Fall[Many];

    public RingFalls(RingIsle isle)
    {
        for (int k = 0; k < Many; k++)
        {
            float b = isle.stormFrom + (k - 1) * 38f + 16f * (Seeded.Plan(isle.seed, 4460 + k) - 0.5f), high = isle.RimAt(b), y = 0.86f * high;
            var way = IslandShape.Compass(b);
            float r = isle.CrestAt(b) - 40f;
            while (r < isle.CrestAt(b) + 10f && isle.Rock(new Vector3(way.x * r, y, way.y * r)) < 0f) r += 1f;
            var lip = way * (r - 0.5f);
            float foot = r - 3f, y0 = isle.Ground(way * foot);
            all[k] = new Fall(new Vector3(lip.x, y, lip.y), new Vector3(-way.x, 0f, -way.y), y - y0, 2.5f + 2.5f * Seeded.Plan(isle.seed, 4470 + k), k);
        }
    }
}
