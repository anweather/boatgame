using UnityEngine;

// Something that is made: a stack of rock out of a seed, with a stair wound about it that one can walk up. The same sums that lay its faces say how high it is under one's feet.
namespace __Game__.Rules
{
    public static class Crag
    {
        [Range(1, 60)] public const int Seed = 7;
        [Range(1f, 14f)] public const float Tall = 5f;
        [Range(0.1f, 0.39f)] public const float Rise = 0.25f;
        [Range(1f, 6f)] public const float Core = 2.4f;
        [Range(0.6f, 3f)] public const float StairWide = 1.5f;
        [Range(90f, 345f)] public const float WindsAbout = 320f;
        [Range(0f, 360f)] public const float BeginsAt = 115f;
        [Range(0f, 0.8f)] public const float Rough = 0.3f;
        [Range(0f, 1.5f)] public const float Leans = 0.5f;

        public sealed class Rock
        {
            public Vector3 home;
            public float[] edges;
            public Shape shape;
        }

        static int Steps => Mathf.CeilToInt(Tall / Rise);

        public static Rock Make(Vector3 home)
        {
            var chance = new Chance(Seed);
            var rock = new Rock { home = home, edges = new float[Steps + 1], shape = new Shape() };
            for (int i = 0; i < rock.edges.Length; i++) rock.edges[i] = Core + StairWide + chance.Between(-Rough, Rough);
            Color stone = new Color(0.62f, 0.58f, 0.54f), moss = new Color(0.53f, 0.62f, 0.42f);
            for (int i = 0; i < Steps; i++)
            {
                float from = Turned(i), to = Turned(i + 1), high = High(i), below = i == 0 ? 0f : High(i - 1);
                Color side = stone * chance.Between(0.85f, 1.05f), top = Color.Lerp(stone, moss, chance.Between(0.2f, 0.9f));
                float one = rock.edges[i], next = rock.edges[i + 1];
                float leans = Leans * high / Tall;
                rock.shape.Quad(At(from, Core, high), At(from, one, high), At(to, next, high), At(to, Core, high), top);
                rock.shape.Quad(At(from, one, high), At(from, one + leans, 0f), At(to, next + leans, 0f), At(to, next, high), side);
                rock.shape.Quad(At(from, Core, high), At(from, Core, below), At(from, one, below), At(from, one, high), side * 0.92f);
                if (i > 0) rock.shape.Triangle(At(from, one, below), At(from, one + Leans * below / Tall, 0f), At(from, one + leans, 0f), side * 0.92f);
                if (i > 0) rock.shape.Triangle(At(from, one, below), At(from, one + leans, 0f), At(from, one, high), side * 0.92f);
                rock.shape.Quad(At(from, Core, Tall), At(from, Core, high), At(to, Core, high), At(to, Core, Tall), stone * chance.Between(0.8f, 1f));
                rock.shape.Triangle(new Vector3(0f, Tall, 0f), At(from, Core, Tall), At(to, Core, Tall), moss);
            }
            float last = Turned(Steps), edge = rock.edges[Steps];
            rock.shape.Quad(At(last, edge, Tall), At(last, edge + Leans, 0f), At(last, Core, 0f), At(last, Core, Tall), stone * 0.9f);
            float gap = (360f - WindsAbout) / 3f;
            for (int i = 0; i < 3; i++)
            {
                float from = last + gap * i, to = from + gap;
                rock.shape.Quad(At(from, Core, Tall), At(from, Core, 0f), At(to, Core, 0f), At(to, Core, Tall), stone * chance.Between(0.8f, 1f));
                rock.shape.Triangle(new Vector3(0f, Tall, 0f), At(from, Core, Tall), At(to, Core, Tall), moss);
            }
            return rock;
        }

        public static float Height(Rock rock, Vector3 at)
        {
            float x = at.x - rock.home.x, z = at.z - rock.home.z, far = Mathf.Sqrt(x * x + z * z);
            if (far <= Core) return Tall;
            float along = Mathf.Repeat(Mathf.Atan2(x, z) * Mathf.Rad2Deg - BeginsAt, 360f) / WindsAbout * Steps;
            int i = Mathf.FloorToInt(along);
            if (i >= Steps || i >= rock.edges.Length - 1) return 0f;
            return far <= Mathf.Lerp(rock.edges[i], rock.edges[i + 1], along - i) ? High(i) : 0f;
        }

        static float High(int step) => Tall * (step + 1) / Steps;

        static float Turned(int step) => BeginsAt + WindsAbout * step / Steps;

        static Vector3 At(float turned, float far, float high) => Shape.Way(turned) * far + new Vector3(0f, high, 0f);
    }
}
