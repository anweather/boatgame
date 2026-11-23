// Seeded against the private hashes it replaced (B169): the old copies are kept here word for word, and each one and its Seeded call agree bit for bit over 10^5 inputs.
using System;
using NUnit.Framework;
using UnityEngine;

public class SeededTests
{
    const int Count = 100000;

    static class Old
    {
        public static float IslandsUnit(int seed, int i)
        {
            unchecked
            {
                uint h = (uint)seed * 0x9E3779B1u ^ (uint)(i + 1) * 0x85EBCA77u;
                h ^= h >> 15;
                h *= 0x2C1B3C6Du;
                h ^= h >> 12;
                h *= 0x297A2D39u;
                h ^= h >> 15;
                return (h & 0xFFFFFF) / 16777216f;
            }
        }

        public static float SeaUnit(int seed, int i)
        {
            unchecked
            {
                uint h = (uint)seed * 0x9E3779B1u ^ (uint)(i + 7919) * 0x85EBCA77u;
                h ^= h >> 15;
                h *= 0x2C1B3C6Du;
                h ^= h >> 12;
                h *= 0x297A2D39u;
                h ^= h >> 15;
                return (h & 0xFFFFFF) / 16777216f;
            }
        }

        public static float ColonyUnit(int seed, int i, int k)
        {
            unchecked
            {
                uint h = (uint)seed * 0x9E3779B1u ^ (uint)(i + 1) * 0x85EBCA77u ^ (uint)(k + 1) * 0xC2B2AE3Du;
                h ^= h >> 15;
                h *= 0x2C1B3C6Du;
                h ^= h >> 12;
                h *= 0x297A2D39u;
                h ^= h >> 15;
                return (h & 0xFFFFFF) / 16777216f;
            }
        }

        public static float IslandPlanUnit(int seed, int i, int j, int k)
        {
            unchecked
            {
                uint h = (uint)seed * 0x9E3779B1u ^ (uint)i * 0x85EBCA77u ^ (uint)j * 0xC2B2AE3Du ^ (uint)(k + 1) * 0x27D4EB2Fu;
                h ^= h >> 15;
                h *= 0x2C1B3C6Du;
                h ^= h >> 12;
                h *= 0x297A2D39u;
                h ^= h >> 15;
                return (h & 0xFFFFFF) / 16777216f;
            }
        }

        public static float StrewnUnit(int seed, int i, int j, int k)
        {
            unchecked
            {
                uint h = (uint)seed * 0x9E3779B1u ^ (uint)i * 0x85EBCA77u ^ (uint)j * 0xC2B2AE3Du ^ (uint)(k + 7) * 0x27D4EB2Fu;
                h ^= h >> 15;
                h *= 0x2C1B3C6Du;
                h ^= h >> 12;
                h *= 0x297A2D39u;
                h ^= h >> 15;
                return (h & 0xFFFFFF) / 16777216f;
            }
        }

        public static float LightningUnit(int seed, int key, long spell, int i)
        {
            unchecked
            {
                uint h = (uint)seed * 0x9E3779B1u ^ (uint)(key + 1) * 0x85EBCA77u ^ (uint)spell * 0xC2B2AE3Du ^ (uint)(i + 1) * 0x27D4EB2Fu;
                h ^= h >> 15;
                h *= 0x2C1B3C6Du;
                h ^= h >> 12;
                h *= 0x297A2D39u;
                h ^= h >> 15;
                return (h & 0xFFFFFF) / 16777216f;
            }
        }

        public static float ForestShapesUnit(int seed, int i)
        {
            unchecked
            {
                uint h = (uint)seed * 0x9E3779B1u ^ (uint)(i + 1) * 0x85EBCA77u;
                h ^= h >> 15;
                h *= 0x2C1B3C6Du;
                h ^= h >> 12;
                return (h & 0xFFFFFF) / 16777216f;
            }
        }

        public static float StormSwellPhase(int key, int band)
        {
            unchecked
            {
                uint h = (uint)key * 0x9E3779B1u ^ (uint)(band + 1) * 0x85EBCA77u;
                h ^= h >> 15;
                h *= 0x2C1B3C6Du;
                h ^= h >> 12;
                return (h & 0xFFFFFF) / 16777216f * 6.2831853f;
            }
        }

        public static float SwellBendBentPhase(int seed, float side)
        {
            unchecked
            {
                uint h = (uint)seed * 0x9E3779B1u ^ (side > 0f ? 0x85EBCA77u : 0xC2B2AE3Du);
                h ^= h >> 15;
                h *= 0x2C1B3C6Du;
                h ^= h >> 12;
                return (h & 0xFFFFFF) / 16777216f * 6.2831853f;
            }
        }

        public static float ShoalUnit(int seed, int i, int k = 0)
        {
            unchecked
            {
                uint h = (uint)seed * 374761393u + (uint)i * 668265263u + (uint)k * 2246822519u;
                h = (h ^ (h >> 13)) * 1274126177u;
                h ^= h >> 16;
                return (h & 0xFFFFFF) / 16777216f;
            }
        }

        public static float ForestFarHash(int seed, int i, int j)
        {
            unchecked
            {
                uint h = (uint)seed * 374761393u + (uint)i * 668265263u + (uint)j * 2246822519u;
                h = (h ^ (h >> 13)) * 1274126177u;
                return ((h ^ (h >> 16)) & 0xFFFFFF) / 16777215f;
            }
        }

        public static float HillPathUnit(int seed, int i)
        {
            unchecked
            {
                uint h = (uint)seed * 0x2C1B3C6Du ^ (uint)(i + 7) * 0x9E3779B1u;
                h ^= h >> 15;
                h *= 0x297A2D39u;
                h ^= h >> 13;
                return (h & 0xFFFFFF) / 16777216f;
            }
        }

        public static float ShrineUnit(int seed, int i)
        {
            unchecked
            {
                uint h = (uint)seed * 0x85EBCA77u ^ (uint)(i + 3) * 0xC2B2AE3Du;
                h ^= h >> 16;
                h *= 0x7FEB352Du;
                h ^= h >> 15;
                return (h & 0xFFFFFF) / 16777216f;
            }
        }

        public static float IslandPlanHash(int seed, int i)
        {
            unchecked
            {
                uint h = (uint)seed * 0x27D4EB2Fu ^ (uint)(i + 1) * 0x165667B1u;
                h ^= h >> 15;
                h *= 0x85EBCA77u;
                h ^= h >> 13;
                return (h & 0xFFFFFF) / 16777216f;
            }
        }

        public static float NightStarsHash(int seed, int i)
        {
            unchecked
            {
                uint h = (uint)seed * 0x2C1B3C6Du ^ (uint)(i + 1) * 0x297A2D39u;
                h ^= h >> 15;
                h *= 0x85EBCA77u;
                h ^= h >> 13;
                return (h & 0xFFFFFF) / 16777216f;
            }
        }

        public static float SkyH(int seed, int k, int salt)
        {
            unchecked
            {
                uint h = (uint)seed * 0x27D4EB2Fu ^ (uint)(k + 1) * 0x165667B1u ^ (uint)(salt + 1) * 0x9E3779B1u;
                h ^= h >> 15;
                h *= 0x85EBCA77u;
                h ^= h >> 13;
                h *= 0xC2B2AE3Du;
                h ^= h >> 16;
                return (h & 0xFFFFFF) / 16777216f;
            }
        }

        public static float WeatherCellsH(int seed, int slot, int generation, int salt)
        {
            unchecked
            {
                uint h = (uint)seed * 0x27D4EB2Fu ^ (uint)(slot + 1) * 0x165667B1u ^ (uint)(generation + 7) * 0x9E3779B1u ^ (uint)(salt + 1) * 0x85EBCA77u;
                h ^= h >> 15;
                h *= 0x85EBCA77u;
                h ^= h >> 13;
                h *= 0xC2B2AE3Du;
                h ^= h >> 16;
                return (h & 0xFFFFFF) / 16777216f;
            }
        }

        public static float CalmH(int seed, long i, long j, long g, int salt)
        {
            unchecked
            {
                ulong h = (ulong)seed * 0xA0761D6478BD642FUL ^ (ulong)i * 0xE7037ED1A0B428DBUL ^ (ulong)j * 0x8EBC6AF09C88C6E3UL ^ (ulong)g * 0x589965CC75374CC3UL ^ (ulong)(salt + 1) * 0x1D8E4E27C47D124FUL;
                h ^= h >> 33;
                h *= 0xFF51AFD7ED558CCDUL;
                h ^= h >> 33;
                h *= 0xC4CEB9FE1A85EC53UL;
                h ^= h >> 33;
                return (h & 0xFFFFFF) / 16777216f;
            }
        }

        public static float FogH(int seed, long i, long j, long g, long n, int salt)
        {
            unchecked
            {
                ulong h = (ulong)seed * 0x9E3779B97F4A7C15UL ^ (ulong)i * 0xC2B2AE3D27D4EB4FUL ^ (ulong)j * 0x165667B19E3779F9UL ^ (ulong)g * 0x27D4EB2F165667C5UL
                    ^ (ulong)n * 0xD6E8FEB86659FD93UL ^ (ulong)(salt + 1) * 0xFF51AFD7ED558CCDUL;
                h ^= h >> 33;
                h *= 0xFF51AFD7ED558CCDUL;
                h ^= h >> 33;
                h *= 0xC4CEB9FE1A85EC53UL;
                h ^= h >> 33;
                return (h & 0xFFFFFF) / 16777216f;
            }
        }

        public static float StormsH(int seed, long i, long j, long g, int salt)
        {
            unchecked
            {
                ulong h = (ulong)seed * 0x9E3779B97F4A7C15UL ^ (ulong)i * 0xC2B2AE3D27D4EB4FUL ^ (ulong)j * 0x165667B19E3779F9UL ^ (ulong)g * 0xD6E8FEB86659FD93UL ^ (ulong)(salt + 1) * 0x27D4EB2F165667C5UL;
                h ^= h >> 33;
                h *= 0xFF51AFD7ED558CCDUL;
                h ^= h >> 33;
                h *= 0xC4CEB9FE1A85EC53UL;
                h ^= h >> 33;
                return (h & 0xFFFFFF) / 16777216f;
            }
        }

        public static float CastawayHash(int seed, int i) => Mathf.Abs(Mathf.Sin((seed * 977 + i) * 12.9898f) * 43758.547f) % 1f;

        public static float VillageHash(int seed, int i) => Mathf.Abs(Mathf.Sin((seed * 131 + i) * 12.9898f) * 43758.547f) % 1f;
    }

    sealed class Inputs
    {
        uint state;

        public Inputs(uint start) => state = start;

        public int Wide()
        {
            unchecked
            {
                state ^= state << 13;
                state ^= state >> 17;
                state ^= state << 5;
                return (int)state;
            }
        }

        public int Small() => Wide() % 2000000;

        public int Tiny() => Wide() % 5000;

        public long Long() => (long)Wide() << 3 ^ (uint)Wide();
    }

    static void Same(string name, Func<Inputs, (float old, float now)> pair, uint start)
    {
        var inputs = new Inputs(start);
        int differ = 0;
        long sum = 0;
        for (int n = 0; n < Count; n++)
        {
            var (old, now) = pair(inputs);
            int a = BitConverter.SingleToInt32Bits(old), b = BitConverter.SingleToInt32Bits(now);
            if (a != b) differ++;
            sum = unchecked(sum * 31 + a);
        }
        TestContext.Out?.WriteLine($"{name}: {Count} inputs, {differ} differ, checksum {sum:X16}");
        Assert.AreEqual(0, differ, name);
    }

    [Test]
    public void EveryOldHashGivesTheSameBits()
    {
        Same("Islands.Unit and the five like it", s => { int a = s.Wide(), b = s.Small(); return (Old.IslandsUnit(a, b), Seeded.Unit(a, b)); }, 1);
        Same("Sea.Unit and WindGusts.Unit", s => { int a = s.Wide(), b = s.Small(); return (Old.SeaUnit(a, b), Seeded.Unit(a, unchecked(b + 7918))); }, 2);
        Same("Colony.Unit", s => { int a = s.Wide(), b = s.Small(), c = s.Tiny(); return (Old.ColonyUnit(a, b, c), Seeded.Unit(a, b, c)); }, 3);
        Same("IslandPlan.Unit", s => { int a = s.Wide(), b = s.Small(), c = s.Small(), d = s.Tiny(); return (Old.IslandPlanUnit(a, b, c, d), Seeded.Unit(a, b, c, d)); }, 4);
        Same("Strewn.Unit", s => { int a = s.Wide(), b = s.Small(), c = s.Small(), d = s.Tiny(); return (Old.StrewnUnit(a, b, c, d), Seeded.Unit(a, b, c, unchecked(d + 6))); }, 5);
        Same("Lightning.Unit", s => { int a = s.Wide(), b = s.Wide(), d = s.Tiny(); long c = s.Long(); return (Old.LightningUnit(a, b, c, d), Seeded.Unit(a, unchecked(b + 1), (int)c, d)); }, 6);
        Same("ForestShapes.Unit", s => { int a = s.Wide(), b = s.Small(); return (Old.ForestShapesUnit(a, b), Seeded.Short(a, b)); }, 7);
        Same("StormSwell.Phase", s => { int a = s.Wide(), b = s.Tiny(); return (Old.StormSwellPhase(a, b), Seeded.Short(a, b) * 6.2831853f); }, 8);
        Same("SwellBend.BentPhase", s => { int a = s.Wide(); float side = s.Wide() % 3 - 1; return (Old.SwellBendBentPhase(a, side), Seeded.Side(a, side > 0f) * 6.2831853f); }, 9);
        Same("Shoal.Unit", s => { int a = s.Wide(), b = s.Small(), c = s.Tiny(); return (Old.ShoalUnit(a, b, c), Seeded.Shoal(a, b, c)); }, 10);
        Same("Shoal.Unit, no third", s => { int a = s.Wide(), b = s.Small(); return (Old.ShoalUnit(a, b), Seeded.Shoal(a, b)); }, 11);
        Same("ForestFar.Hash", s => { int a = s.Wide(), b = s.Small(), c = s.Small(); return (Old.ForestFarHash(a, b, c), Seeded.Grain(a, b, c)); }, 12);
        Same("HillPath.Unit", s => { int a = s.Wide(), b = s.Small(); return (Old.HillPathUnit(a, b), Seeded.Path(a, b)); }, 13);
        Same("Shrine.Unit", s => { int a = s.Wide(), b = s.Small(); return (Old.ShrineUnit(a, b), Seeded.Shrine(a, b)); }, 14);
        Same("IslandPlan.Hash", s => { int a = s.Wide(), b = s.Small(); return (Old.IslandPlanHash(a, b), Seeded.Plan(a, b)); }, 15);
        Same("NightStars.Hash", s => { int a = s.Wide(), b = s.Small(); return (Old.NightStarsHash(a, b), Seeded.Stars(a, b)); }, 16);
        Same("Sky.H", s => { int a = s.Wide(), b = s.Small(), c = s.Tiny(); return (Old.SkyH(a, b, c), Seeded.Sky(a, b, c)); }, 17);
        Same("WeatherCells.H", s => { int a = s.Wide(), b = s.Wide(), c = s.Small(), d = s.Tiny(); return (Old.WeatherCellsH(a, b, c, d), Seeded.Cell(a, b, c, d)); }, 18);
        Same("Calm.H", s => { int a = s.Wide(), e = s.Tiny(); long b = s.Long(), c = s.Long(), d = s.Long(); return (Old.CalmH(a, b, c, d, e), Seeded.Calm(a, b, c, d, e)); }, 19);
        Same("Fog.H", s => { int a = s.Wide(), f = s.Tiny(); long b = s.Long(), c = s.Long(), d = s.Long(), e = s.Long(); return (Old.FogH(a, b, c, d, e, f), Seeded.Fog(a, b, c, d, e, f)); }, 20);
        Same("Storms.H", s => { int a = s.Wide(), e = s.Tiny(); long b = s.Long(), c = s.Long(), d = s.Long(); return (Old.StormsH(a, b, c, d, e), Seeded.Storm(a, b, c, d, e)); }, 21);
        Same("Castaway.Hash", s => { int a = s.Small(), b = s.Tiny(); return (Old.CastawayHash(a, b), Seeded.Sine(a * 977 + b)); }, 22);
        Same("Village.Hash", s => { int a = s.Small(), b = s.Tiny(); return (Old.VillageHash(a, b), Seeded.Sine(a * 131 + b)); }, 23);
    }
}
