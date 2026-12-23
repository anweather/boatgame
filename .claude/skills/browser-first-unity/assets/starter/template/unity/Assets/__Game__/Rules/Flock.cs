using UnityEngine;

// Something that flees: birds that peck about on the ground. Come fast and they lift off before they can be touched, one frightening the next; creep and one gets closer. They circle, and come down on the far side of you.
namespace __Game__.Rules
{
    public static class Flock
    {
        [Range(1, 120)] public const int Birds = 40;
        [Range(1f, 20f)] public const float StartlesAt = 7f;
        [Range(0f, 1f)] public const float WhenCreptUpOn = 0.3f;
        [Range(1f, 10f)] public const float ARushIs = 5f;
        [Range(0f, 8f)] public const float FrightJumps = 2.2f;
        [Range(0f, 0.4f)] public const float FrightTakes = 0.07f;
        [Range(2f, 20f)] public const float Flies = 9f;
        [Range(2f, 60f)] public const float TurnsHard = 17f;
        [Range(1f, 15f)] public const float CirclesUp = 4.5f;
        [Range(2f, 20f)] public const float CirclesWide = 7f;
        [Range(0.2f, 4f)] public const float KeepsApart = 1.3f;
        [Range(0.5f, 15f)] public const float StaysUp = 4f;
        [Range(1f, 10f)] public const float Spreads = 4f;
        [Range(0f, 12f)] public const float LandsBeyond = 5f;

        const float HopsFallAt = 9.81f;

        public enum Mood { Pecks, Flies, Lands }

        public struct Bird
        {
            public Vector3 at, way, spot;
            public float turned, left, fright, own;
            public Mood mood;
        }

        public sealed class State
        {
            public Vector3 home;
            public Bird[] birds;
            public Chance chance;
        }

        public static State Make(Vector3 home, int seed)
        {
            var s = new State { home = home, birds = new Bird[Birds], chance = new Chance(seed) };
            for (int i = 0; i < s.birds.Length; i++)
            {
                s.birds[i].at = Near(s, home);
                s.birds[i].turned = s.chance.Between(0f, 360f);
                s.birds[i].left = s.chance.Between(0f, 3f);
                s.birds[i].own = s.chance.Next();
                s.birds[i].fright = -1f;
            }
            return s;
        }

        public static float Startles(float pace) => StartlesAt * Mathf.Lerp(WhenCreptUpOn, 1f, pace / ARushIs);

        public static void Step(State s, Vector3 walker, float pace, float dt)
        {
            float startles = Startles(pace);
            for (int i = 0; i < s.birds.Length; i++)
            {
                ref var b = ref s.birds[i];
                b.left -= dt;
                if (b.mood == Mood.Pecks) Pecks(s, i, walker, startles, dt);
                else if (b.mood == Mood.Flies) Circles(s, i, walker, dt);
                else Lands(s, i, walker, startles, dt);
            }
        }

        static void Pecks(State s, int i, Vector3 walker, float startles, float dt)
        {
            ref var b = ref s.birds[i];
            if (b.fright >= 0f) b.fright -= dt;
            bool caught = b.fright < 0f && b.fright > -1f;
            if (caught || Vector3.Distance(b.at, walker) < startles)
            {
                Lifts(s, i, walker);
                return;
            }
            if (b.at.y > 0f || b.way.y > 0f)
            {
                b.way.y -= HopsFallAt * dt;
                b.at += b.way * dt;
                if (b.at.y <= 0f) b.at.y = b.way.x = b.way.y = b.way.z = 0f;
            }
            else if (b.left <= 0f)
            {
                b.left = s.chance.Between(0.3f, 2.5f);
                b.turned += s.chance.Between(-70f, 70f);
                b.way = Shape.Way(b.turned) * s.chance.Between(0.3f, 1.4f) + new Vector3(0f, s.chance.Between(0.7f, 1.6f), 0f);
            }
        }

        static void Lifts(State s, int i, Vector3 walker)
        {
            ref var b = ref s.birds[i];
            var away = Flat(b.at - walker).normalized;
            b.mood = Mood.Flies;
            b.fright = -1f;
            b.left = StaysUp * s.chance.Between(0.8f, 1.3f);
            b.way = away * Flies * 0.6f + new Vector3(0f, s.chance.Between(4f, 6f), 0f);
            for (int k = 0; k < s.birds.Length; k++)
            {
                float far = Vector3.Distance(s.birds[k].at, b.at);
                if (s.birds[k].mood == Mood.Pecks && s.birds[k].fright < 0f && far < FrightJumps) s.birds[k].fright = far * FrightTakes;
            }
        }

        static void Circles(State s, int i, Vector3 walker, float dt)
        {
            ref var b = ref s.birds[i];
            var outOf = Flat(b.at - s.home);
            float far = outOf.magnitude, wide = CirclesWide * (0.7f + 0.6f * b.own);
            var outward = far > 0.01f ? outOf / far : Vector3.forward;
            var want = new Vector3(outward.z, 0f, -outward.x) - outward * Mathf.Clamp((far - wide) * 0.4f, -1f, 1f);
            var flee = Flat(b.at - walker);
            if (flee.magnitude < StartlesAt) want += flee.normalized;
            want = want.normalized * Flies;
            want.y = (CirclesUp * (0.75f + 0.5f * b.own) - b.at.y) * 1.5f;
            want += Apart(s, i) * Flies;
            Moves(ref b, want, dt);
            if (b.left > 0f) return;
            var beyond = Flat(s.home - walker);
            b.spot = Near(s, s.home + (beyond.magnitude < CirclesWide * 2f ? beyond.normalized * LandsBeyond : Vector3.zero));
            b.mood = Mood.Lands;
        }

        static void Lands(State s, int i, Vector3 walker, float startles, float dt)
        {
            ref var b = ref s.birds[i];
            if (Vector3.Distance(b.spot, walker) < startles)
            {
                b.mood = Mood.Flies;
                b.left = StaysUp * 0.4f;
                return;
            }
            var to = b.spot - b.at;
            float far = to.magnitude;
            if (far < 0.25f)
            {
                b.at = b.spot;
                b.way = Vector3.zero;
                b.mood = Mood.Pecks;
                b.left = s.chance.Between(0.2f, 2f);
                return;
            }
            var over = to + new Vector3(0f, Mathf.Min(Flat(to).magnitude * 0.35f, 2f), 0f);
            Moves(ref b, over.normalized * Mathf.Min(Flies, 1f + far * 1.6f) + Apart(s, i) * 2f, dt);
        }

        static void Moves(ref Bird b, Vector3 want, float dt)
        {
            b.way = Vector3.MoveTowards(b.way, want, TurnsHard * dt);
            b.at += b.way * dt;
            if (b.at.y < 0f) b.at.y = 0f;
            b.turned = Mathf.MoveTowardsAngle(b.turned, Mathf.Atan2(b.way.x, b.way.z) * Mathf.Rad2Deg, 540f * dt);
        }

        static Vector3 Apart(State s, int i)
        {
            var push = Vector3.zero;
            for (int k = 0; k < s.birds.Length; k++)
            {
                if (k == i || s.birds[k].mood == Mood.Pecks) continue;
                var from = s.birds[i].at - s.birds[k].at;
                float far = from.magnitude;
                if (far < KeepsApart && far > 0.001f) push += from * ((KeepsApart - far) / (far * KeepsApart));
            }
            return push;
        }

        static Vector3 Near(State s, Vector3 middle) => middle + Shape.Way(s.chance.Between(0f, 360f)) * (Mathf.Sqrt(s.chance.Next()) * Spreads);

        static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0f, v.z);
    }
}
