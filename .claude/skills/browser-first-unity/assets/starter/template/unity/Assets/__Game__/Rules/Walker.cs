using UnityEngine;

// How the one who plays walks and jumps. A jump is told by how high and how soon, never by a gravity; it forgives being asked a little early or a little late, and is cut short by letting go.
namespace __Game__.Rules
{
    public delegate float Ground(Vector3 at);

    public static class Walker
    {
        [Range(1f, 12f)] public const float Speed = 5.5f;
        [Range(5f, 120f)] public const float GainsSpeed = 45f;
        [Range(0f, 1f)] public const float SteersInTheAir = 0.35f;
        [Range(0.2f, 5f)] public const float JumpsUp = 1.5f;
        [Range(0.1f, 1f)] public const float SecondsToTheTop = 0.36f;
        [Range(1f, 4f)] public const float FallsFaster = 1.7f;
        [Range(1f, 6f)] public const float LettingGoCuts = 2.6f;
        [Range(0f, 0.4f)] public const float MayJumpLate = 0.12f;
        [Range(0f, 0.4f)] public const float MayAskEarly = 0.12f;
        [Range(0.05f, 0.8f)] public const float StepsUp = 0.4f;
        [Range(0f, 0.1f)] public const float DipsOnLanding = 0.035f;
        [Range(2f, 30f)] public const float EyeSettles = 11f;
        public const float EyeHeight = 1.6f;
        public const float Wide = 0.3f;

        public sealed class State
        {
            public Vector3 at, way;
            public float turned, sinceGround, sinceAsked = 9f, eye;
            public bool stands = true, held;

            public Vector3 Eye => new Vector3(at.x, at.y + EyeHeight + eye, at.z);
        }

        public static State Make(Vector3 at) => new State { at = at };

        public static void Step(State s, Vector2 wish, bool jump, Ground ground, float dt)
        {
            Walks(s, Vector2.ClampMagnitude(wish, 1f) * Speed, dt);
            s.sinceAsked = jump && !s.held ? 0f : s.sinceAsked + dt;
            s.held = jump;
            s.sinceGround = s.stands ? 0f : s.sinceGround + dt;
            if (s.sinceAsked <= MayAskEarly && s.sinceGround <= MayJumpLate) Jumps(s);
            Goes(s, ground, dt);
            Falls(s, ground, dt);
            s.eye *= Mathf.Exp(-EyeSettles * dt);
        }

        static void Walks(State s, Vector2 wanted, float dt)
        {
            float gains = GainsSpeed * (s.stands ? 1f : SteersInTheAir) * dt;
            Vector2 now = Vector2.MoveTowards(new Vector2(s.way.x, s.way.z), wanted, gains);
            s.way.x = now.x;
            s.way.z = now.y;
            if (wanted.sqrMagnitude > 0.01f) s.turned = Mathf.Atan2(wanted.x, wanted.y) * Mathf.Rad2Deg;
        }

        static void Jumps(State s)
        {
            s.way.y = 2f * JumpsUp / SecondsToTheTop;
            s.stands = false;
            s.sinceAsked = s.sinceGround = 9f;
        }

        static void Goes(State s, Ground ground, float dt)
        {
            if (!Free(s, s.way.x * dt, 0f, ground)) s.way.x = 0f;
            s.at.x += s.way.x * dt;
            if (!Free(s, 0f, s.way.z * dt, ground)) s.way.z = 0f;
            s.at.z += s.way.z * dt;
        }

        static bool Free(State s, float x, float z, Ground ground)
        {
            float far = Mathf.Abs(x) + Mathf.Abs(z);
            if (far < 0.00001f) return true;
            float reach = (far + Wide) / far;
            return ground(new Vector3(s.at.x + x * reach, s.at.y, s.at.z + z * reach)) <= s.at.y + StepsUp;
        }

        static void Falls(State s, Ground ground, float dt)
        {
            float under = ground(s.at);
            if (!s.stands)
            {
                float pull = 2f * JumpsUp / (SecondsToTheTop * SecondsToTheTop);
                if (s.way.y < 0f) pull *= FallsFaster;
                else if (!s.held) pull *= LettingGoCuts;
                s.at.y += s.way.y * dt - 0.5f * pull * dt * dt;
                s.way.y -= pull * dt;
                if (s.at.y > under || s.way.y > 0f) return;
                s.eye += Mathf.Max(s.way.y * DipsOnLanding, -0.8f);
            }
            else if (under < s.at.y - StepsUp)
            {
                s.stands = false;
                return;
            }
            else s.eye += s.at.y - under;
            s.at.y = under;
            s.way.y = 0f;
            s.stands = true;
        }
    }
}
