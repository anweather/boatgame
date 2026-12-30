// The sea lions on an island's rocks (#1782) on a made-up round island: about half the islands with a shore have them and nothing else there changes by it; they bark at whoever comes near and go into the sea from whoever comes close; and the raft's oars, which one of them lies on, come back to their pins and are never lost.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class SeaLionRocksTests
{
    sealed class Shore : IMadeGround
    {
        public static float High(Vector2 p)
        {
            float r = p.magnitude / 90f;
            return r < 1f ? 0.8f + 16f * Mathf.Pow(1f - r, 1.4f) : 0.8f - (r - 1f) * 22f;
        }

        public float Shape(Vector2 local, out float coral, out float rock, out float ashore)
        {
            coral = rock = 0f;
            ashore = 90f - local.magnitude;
            return High(local);
        }

        public MadeLook UnderAt(Vector2 local, out float sand)
        {
            sand = 0f;
            return GroundAt(local);
        }

        public MadeLook GroundAt(Vector2 p) => High(p) < 0f ? MadeLook.Sea : MadeLook.Mid;
        public Vector3 WayAt(Vector2 local) => Vector3.zero;
        public Color Look(MadeLook look) => Color.white;
        public Color Look(MadeLook look, Vector2 local) => Color.white;
        public Color LookAt(Vector2 local) => Color.white;
        public Color Stone(IslandRocks.Kind kind) => Color.white;
        public float Peak => 17f;
        public IReadOnlyList<WornPath> WornPaths(int seed) => Array.Empty<WornPath>();
    }

    static AshoreGround Island(int seed, string biome = "organ")
    {
        const int n = 141;
        var heights = new float[n * n];
        for (int j = 0; j < n; j++)
            for (int i = 0; i < n; i++) heights[j * n + i] = Shore.High(new Vector2(-140f + i * 2f, -140f + j * 2f));
        var planted = new PlantedIsland { biome = biome, seed = seed, weatherFrom = new Vector2(0.8f, 0.6f), peak = 17f, view = Vector2.zero };
        planted.trodden.Add(new List<Vector2> { new(0f, -86f), new(0f, -40f), Vector2.zero });
        return new AshoreGround(planted, new Shore(), heights, n, 2f, 140f, 90f, new List<PlantedPiece>(), new List<Vector3>());
    }

    static AshoreNow At(double clock) => new() { clock = clock, hour = (float)(clock / 50.0 % 24.0), hourSeconds = 50f };

    static string Said(AshoreLife life) => string.Join(",", life.herds.Where(h => h.kind != AshoreKind.SeaLion).Select(h => (h.kind, h.count, h.home)));

    [Test]
    public void TheyLieOnAboutHalfTheIslandsAndChangeNothingElseThere()
    {
        int with = 0;
        for (int seed = 0; seed < 40; seed++)
        {
            var ground = Island(seed);
            AshoreLife before = new(ground, 50f, _ => 6f, null, null), life = new(ground, 50f, _ => 6f, null, null, true);
            Assert.IsFalse(before.herds.Any(h => h.kind == AshoreKind.SeaLion), "off, there are none");
            Assert.AreEqual(Said(before), Said(life));
            if (life.herds.OfType<SeaLionRocks>().SingleOrDefault() is not { } rocks) continue;
            with++;
            Assert.That(rocks.count, Is.InRange(4, 7));
            for (int k = 0; k < rocks.count; k++)
            {
                var at = rocks.Place(k, 600.0, At(600.0), 0f);
                Assert.Greater(ground.Height(new Vector2(at.x, at.z)), 0.2f, "at noon they lie ashore");
            }
        }
        Assert.That(with, Is.InRange(14, 34));
        Assert.IsFalse(SeaLionRocks.Lives(Island(3, "jungle")));
    }

    [TestCase(11f)]
    [TestCase(0f)]
    public void TheyBarkAtWhoeverComesNearAndGoIntoTheSeaFromWhoeverComesClose(float off)
    {
        var ground = Island(Enumerable.Range(0, 40).First(s => SeaLionRocks.Lives(Island(s))));
        var life = new AshoreLife(ground, 50f, _ => 6f, null, null, true);
        var rocks = life.herds.OfType<SeaLionRocks>().Single();
        var crew = new AshoreTrack();
        var heard = new List<HeardThing>();
        var bull = rocks.Place(0, 600.0, At(600.0), 0f);
        double clock = 600.0;
        for (; clock < 620.0; clock += 0.05)
        {
            long tick = AshoreTrack.TickOf(clock);
            if (tick != crew.Newest)
            {
                crew.Begin(tick);
                crew.Put(tick, 0, new Vector2(bull.x, bull.z) + new Vector2(0f, off));
            }
            life.Step(At(clock), crew);
            AshoreHeard.Hear(life, bull, clock - 0.05, At(clock), heard);
        }
        var at = rocks.Pose(0, At(clock)).at;
        if (off < 1f) Assert.Less(ground.Height(new Vector2(at.x, at.z)), -0.5f, "it is in the sea");
        else
        {
            Assert.Less(rocks.Gone(0, clock), 0.6f);
            Assert.Greater(heard.Count(h => h.name == HeardHere.SeaLionBark), 5);
        }
    }

    [Test]
    public void AnOarIsBackOnItsPinsWhenItIsBroughtAndIsNeverLost()
    {
        Assert.Less(Mathf.Max(SeaLionOars.PortId, SeaLionOars.StarboardId), -1, "new things are numbered up from a hundred, and -1 is the new mast: an oar's number is nobody else's");
        Assert.IsFalse(SeaLionOars.Home(false, false, 5f, 0.4f, 60f), "under the sea lion it stays");
        Assert.IsFalse(SeaLionOars.Home(true, false, 6f, 5f, 0f), "on its way");
        Assert.IsTrue(SeaLionOars.Home(true, false, 1f, 5f, 0f), "carried to her");
        Assert.IsTrue(SeaLionOars.Home(false, true, 0f, 5f, 0f), "let go of on her deck");
        Assert.IsTrue(SeaLionOars.Home(false, false, 60f, 300f, 60f), "she has sailed, or it has floated off");
        Assert.IsFalse(SeaLionOars.Home(false, false, 60f, 300f, 4f), "not while somebody stands by it");
    }
}
