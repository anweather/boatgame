using UnityEngine;

// The world's one seeded hash (D2, B169): a fixed number in [0, 1) from the seed and some indices, each named variant keeping the exact bits of the copy it replaced.
public static class Seeded
{
    public static float Unit(int seed, int i)
    {
        unchecked { return Finish((uint)seed * 0x9E3779B1u ^ (uint)(i + 1) * 0x85EBCA77u); }
    }

    public static float Unit(int seed, int i, int k)
    {
        unchecked { return Finish((uint)seed * 0x9E3779B1u ^ (uint)(i + 1) * 0x85EBCA77u ^ (uint)(k + 1) * 0xC2B2AE3Du); }
    }

    public static float Unit(int seed, int i, int j, int k)
    {
        unchecked { return Finish((uint)seed * 0x9E3779B1u ^ (uint)i * 0x85EBCA77u ^ (uint)j * 0xC2B2AE3Du ^ (uint)(k + 1) * 0x27D4EB2Fu); }
    }

    public static float Short(int seed, int i)
    {
        unchecked { return HalfFinish((uint)seed * 0x9E3779B1u ^ (uint)(i + 1) * 0x85EBCA77u); }
    }

    public static float Side(int seed, bool positive)
    {
        unchecked { return HalfFinish((uint)seed * 0x9E3779B1u ^ (positive ? 0x85EBCA77u : 0xC2B2AE3Du)); }
    }

    public static float Shoal(int seed, int i, int k = 0)
    {
        unchecked
        {
            uint h = (uint)seed * 374761393u + (uint)i * 668265263u + (uint)k * 2246822519u;
            h = (h ^ (h >> 13)) * 1274126177u;
            h ^= h >> 16;
            return Fraction(h);
        }
    }

    public static float Grain(int seed, int i, int j)
    {
        unchecked
        {
            uint h = (uint)seed * 374761393u + (uint)i * 668265263u + (uint)j * 2246822519u;
            h = (h ^ (h >> 13)) * 1274126177u;
            return ((h ^ (h >> 16)) & 0xFFFFFF) / 16777215f;
        }
    }

    public static float Path(int seed, int i)
    {
        unchecked
        {
            uint h = (uint)seed * 0x2C1B3C6Du ^ (uint)(i + 7) * 0x9E3779B1u;
            h ^= h >> 15;
            h *= 0x297A2D39u;
            h ^= h >> 13;
            return Fraction(h);
        }
    }

    public static float Shrine(int seed, int i)
    {
        unchecked
        {
            uint h = (uint)seed * 0x85EBCA77u ^ (uint)(i + 3) * 0xC2B2AE3Du;
            h ^= h >> 16;
            h *= 0x7FEB352Du;
            h ^= h >> 15;
            return Fraction(h);
        }
    }

    public static float Plan(int seed, int i)
    {
        unchecked { return Light((uint)seed * 0x27D4EB2Fu ^ (uint)(i + 1) * 0x165667B1u); }
    }

    public static float Stars(int seed, int i)
    {
        unchecked { return Light((uint)seed * 0x2C1B3C6Du ^ (uint)(i + 1) * 0x297A2D39u); }
    }

    public static float Sky(int seed, int k, int salt)
    {
        unchecked { return Weather((uint)seed * 0x27D4EB2Fu ^ (uint)(k + 1) * 0x165667B1u ^ (uint)(salt + 1) * 0x9E3779B1u); }
    }

    public static float Cell(int seed, int slot, int generation, int salt)
    {
        unchecked { return Weather((uint)seed * 0x27D4EB2Fu ^ (uint)(slot + 1) * 0x165667B1u ^ (uint)(generation + 7) * 0x9E3779B1u ^ (uint)(salt + 1) * 0x85EBCA77u); }
    }

    public static float Calm(int seed, long i, long j, long g, int salt)
    {
        unchecked { return Wide((ulong)seed * 0xA0761D6478BD642FUL ^ (ulong)i * 0xE7037ED1A0B428DBUL ^ (ulong)j * 0x8EBC6AF09C88C6E3UL ^ (ulong)g * 0x589965CC75374CC3UL ^ (ulong)(salt + 1) * 0x1D8E4E27C47D124FUL); }
    }

    public static float Fog(int seed, long i, long j, long g, long n, int salt)
    {
        unchecked
        {
            return Wide((ulong)seed * 0x9E3779B97F4A7C15UL ^ (ulong)i * 0xC2B2AE3D27D4EB4FUL ^ (ulong)j * 0x165667B19E3779F9UL ^ (ulong)g * 0x27D4EB2F165667C5UL
                ^ (ulong)n * 0xD6E8FEB86659FD93UL ^ (ulong)(salt + 1) * 0xFF51AFD7ED558CCDUL);
        }
    }

    public static float Storm(int seed, long i, long j, long g, int salt)
    {
        unchecked { return Wide((ulong)seed * 0x9E3779B97F4A7C15UL ^ (ulong)i * 0xC2B2AE3D27D4EB4FUL ^ (ulong)j * 0x165667B19E3779F9UL ^ (ulong)g * 0xD6E8FEB86659FD93UL ^ (ulong)(salt + 1) * 0x27D4EB2F165667C5UL); }
    }

    public static float Chance(int seed, int kind, long place, long tick, int salt)
    {
        unchecked
        {
            return Wide((ulong)seed * 0xD1B54A32D192ED03UL ^ (ulong)(kind + 1) * 0xAEF17502108EF2D9UL ^ (ulong)place * 0x9E3779B97F4A7C15UL
                ^ (ulong)tick * 0xC2B2AE3D27D4EB4FUL ^ (ulong)(salt + 1) * 0x165667B19E3779F9UL);
        }
    }

    public static float Berg(long place, int salt)
    {
        unchecked { return Wide((ulong)place * 0xA0761D6478BD642FUL ^ (ulong)(salt + 1) * 0xE7037ED1A0B428DBUL ^ 0x8EBC6AF09C88C6E3UL); }
    }

    public static float Sine(int n) => Mathf.Abs(Mathf.Sin(n * 12.9898f) * 43758.547f) % 1f;

    static float Finish(uint h)
    {
        unchecked
        {
            h ^= h >> 15;
            h *= 0x2C1B3C6Du;
            h ^= h >> 12;
            h *= 0x297A2D39u;
            h ^= h >> 15;
            return Fraction(h);
        }
    }

    static float HalfFinish(uint h)
    {
        unchecked
        {
            h ^= h >> 15;
            h *= 0x2C1B3C6Du;
            h ^= h >> 12;
            return Fraction(h);
        }
    }

    static float Light(uint h)
    {
        unchecked
        {
            h ^= h >> 15;
            h *= 0x85EBCA77u;
            h ^= h >> 13;
            return Fraction(h);
        }
    }

    static float Weather(uint h)
    {
        unchecked
        {
            h ^= h >> 15;
            h *= 0x85EBCA77u;
            h ^= h >> 13;
            h *= 0xC2B2AE3Du;
            h ^= h >> 16;
            return Fraction(h);
        }
    }

    static float Wide(ulong h)
    {
        unchecked
        {
            h ^= h >> 33;
            h *= 0xFF51AFD7ED558CCDUL;
            h ^= h >> 33;
            h *= 0xC4CEB9FE1A85EC53UL;
            h ^= h >> 33;
            return (h & 0xFFFFFF) / 16777216f;
        }
    }

    public static double Loop(params int[] keys)
    {
        unchecked
        {
            uint h = 0x9E3779B9u;
            foreach (int k in keys)
            {
                h = (h ^ (uint)k) * 0x85EBCA6Bu;
                h ^= h >> 13;
                h *= 0xC2B2AE35u;
                h ^= h >> 16;
            }
            return h / 4294967296.0;
        }
    }

    static float Fraction(uint h) => (int)(h & 0xFFFFFF) / 16777216f;
}
