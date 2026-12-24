// A save made before the forest island moved (0.0.13 and before, save version 23 and under): what the save has on or beside the old forest island goes with it to where it stands now, people and things onto its ground or its landing, boats afloat; a boat in the open sea it now stands on changes places with it; whoever or whatever stood on an island that is gone comes to on the home shore by the dock, never in the sea; what lay on the beach of the waking island where there is sea now, a log of the raft among it, lies by its camp; and nothing is left under the ground. The home island is HomeLift's.
using System.Collections.Generic;
using UnityEngine;

public sealed class OldWorld
{
    public const int ForestMovedAt = 24;
    public const float OldForestBearing = 25f;
    public const float Clear = 0.5f, Steepest = 0.7f, Ashore = 1f, Beached = 0.3f, Aground = 2f, Apart = 1.2f, BackFromTheDock = 5f;
    const int Abreast = 5;

    readonly int seed;
    readonly IslandWorld world;
    readonly IslandPlan home, forest, wreck;
    readonly List<IslandPlan> near = new();
    int landed;

    OldWorld(int seed, IslandWorld world)
    {
        this.seed = seed;
        this.world = world;
        home = world.Home(seed);
        forest = world.Forest(seed);
        wreck = world.Wreck(seed);
        OldForest = home.DockHead + IslandPlan.Compass(OldForestBearing) * IslandPlan.ForestAway;
    }

    public static OldWorld For(int saveVersion, int worldSeed, IslandWorld world) =>
        saveVersion < ForestMovedAt ? new OldWorld(worldSeed, world) : null;

    public Vector2 OldForest { get; }

    Vector2 Moved => forest.centre - OldForest;

    static Vector2 Flat(Vector3 at) => new(at.x, at.z);

    static Vector3 By(Vector3 at, Vector2 by) => new(at.x + by.x, at.y, at.z + by.y);

    static bool OnForestAt(Vector2 centre, Vector2 at) => (at - centre).magnitude < IslandPlan.ForestHalf;

    public float Ground(Vector2 at, out IslandPlan on)
    {
        on = null;
        float ground = float.NegativeInfinity;
        near.Clear();
        world.Near(seed, at, 0f, near);
        foreach (var p in near)
        {
            if (!p.Covers(at)) continue;
            float h = p.Height(at);
            if (h > ground) { ground = h; on = p; }
        }
        return ground;
    }

    public Vector3 Person(Vector3 at)
    {
        if (OnForestAt(OldForest, Flat(at))) return OntoTheForest(By(at, Moved));
        if (OnForestAt(forest.centre, Flat(at))) return By(at, -Moved);
        float ground = Ground(Flat(at), out _);
        if (at.y > Beached && ground < 0f && wreck.Covers(Flat(at))) return Beside(wreck, wreck.village, -wreck.villageWay);
        if (home.Covers(Flat(at))) return at;
        if (at.y < ground) return new Vector3(at.x, ground + Clear, at.z);
        return at.y > Ashore && ground < -Ashore ? HomeShore() : at;
    }

    public Vector3 Afloat(Vector3 at)
    {
        bool wasThere = OnForestAt(OldForest, Flat(at));
        if (wasThere) at = By(at, Moved);
        else if (OnForestAt(forest.centre, Flat(at))) return By(at, -Moved);
        else if (home.Covers(Flat(at))) return at;
        float ground = Ground(Flat(at), out var on);
        if (at.y >= ground) return at;
        if (ground < at.y + Aground) return new Vector3(at.x, ground + Clear, at.z);
        var clear = wasThere ? forest.tall.landingWater : on.centre + (Flat(at) - on.centre).normalized * on.half * 1.42f;
        return new Vector3(clear.x, at.y, clear.y);
    }

    Vector3 OntoTheForest(Vector3 at)
    {
        var xz = Flat(at);
        float ground = forest.Height(xz);
        if (at.y < Ashore && ground < at.y) return at;
        if (at.y >= ground && at.y < ground + Clear) return at;
        if (ground > Clear && Slope(xz) < Steepest) return new Vector3(at.x, ground + Clear, at.z);
        var inland = (forest.tall.landing - forest.tall.landingWater).normalized;
        return Beside(forest, forest.tall.landing, inland);
    }

    Vector3 HomeShore() => Beside(home, home.dockFrom - home.villageWay * BackFromTheDock, -home.villageWay);

    Vector3 Beside(IslandPlan p, Vector2 place, Vector2 inland)
    {
        var aside = new Vector2(inland.y, -inland.x);
        int row = landed / Abreast, along = landed % Abreast - Abreast / 2;
        landed++;
        var at = place + inland * (row * Apart) + aside * (along * Apart);
        return new Vector3(at.x, p.Height(at) + Clear, at.y);
    }

    float Slope(Vector2 xz)
    {
        const float Step = 1f;
        float x = forest.Height(xz + Vector2.right * Step) - forest.Height(xz - Vector2.right * Step);
        float z = forest.Height(xz + Vector2.up * Step) - forest.Height(xz - Vector2.up * Step);
        return new Vector2(x, z).magnitude / (2f * Step);
    }
}
