using System;
using System.Collections.Generic;
using UnityEngine;

// Where the starting village stands, as the island hands it in (C149): its middle, its way to the sea, its level round, its dock, the way the steady wind blows (its lee; away from the sea when none is given) and the island's ground, given by the caller so this module names nothing of the islands' plan; and the village's game pieces at the places the game lays them today (Land/Village, VillageLayout, HutPlan, CanoeBuild), worked out here in the same sums so the new village keeps each one where play expects it.
public enum HomePieceKind { Fire, Seat, GamePost, RaceStake, Bench, Shelter, Loom, TorchRack, Gong, Dock, DockHead, Bell, NewMast, FlaxRack, MouldShelf, CanoeYard, CanoeLaunch, Landing, WalkInHut, AskBoard, Stall, SaltPans, FlaxPlot, Smokehouse, LoomHouse, SignalFire, Longhouse, ShipwrightsShed, Quay }

public readonly struct HomePiece
{
    public readonly HomePieceKind kind;
    public readonly string name;
    public readonly Vector2 at, half;
    public readonly float turn, keep;

    public HomePiece(HomePieceKind kind, string name, Vector2 at, Vector2 half, float turn, float keep)
    {
        this.kind = kind;
        this.name = name;
        this.at = at;
        this.half = half;
        this.turn = turn;
        this.keep = keep;
    }

    public Vector2 Across => new(Mathf.Cos(turn * Mathf.Deg2Rad), -Mathf.Sin(turn * Mathf.Deg2Rad));

    public Vector2 Along => new(Mathf.Sin(turn * Mathf.Deg2Rad), Mathf.Cos(turn * Mathf.Deg2Rad));

    public float Outside(Vector2 p)
    {
        var d = p - at;
        float qx = Mathf.Abs(Vector2.Dot(d, Across)) - half.x, qz = Mathf.Abs(Vector2.Dot(d, Along)) - half.y;
        return new Vector2(Mathf.Max(qx, 0f), Mathf.Max(qz, 0f)).magnitude + Mathf.Min(Mathf.Max(qx, qz), 0f);
    }

    public override string ToString() => $"{name} at {at.x:0.00},{at.y:0.00}";
}

public sealed class HomeVillageSite
{
    public const float DockWide = 2.4f, DeckUp = 1f, HeadLong = 2.6f, HeadHalfWide = 3.5f, BellAcross = 1.7f, BellIn = 2.25f;
    public static float LogLies(float outward) => outward + 90f;

    public const float LogOut = 2.6f, LogHalf = 1.1f, LogsTurn = 45f, BenchOut = 5.2f, PostOut = 6f, PostTurn = -60f, StakeTurn = 60f;
    public const float ShelterBack = 6.5f, ShelterHalfAcross = 2.2f, ShelterHalfAlong = 1.3f, TorchRackBack = 4.2f, GongOut = 5.5f, GongToSea = 1.5f;
    public const float MastBack = 1.5f, MastAside = 1.3f, RackBack = 3.5f, RackAside = 2.6f, RackLong = 3.4f, ShelfBack = 2.4f, ShelfAside = 3.2f, ShelfLong = 1.6f;
    public const float YardAside = 14f, YardHigh = 0.8f, LaunchDeep = -1.2f, YardRadius = 6f;
    public const int OldHuts = 6, WalkInHut = 2;
    public const float HutDoorWide = 1f, HutFloorUp = 0.1f, HutOverhang = 0.6f, HutSweep = 260f, HutRingWas = 11.2f, ThatchSag = 0.12f;

    public int seed;
    public Vector2 middle, toSea, dockFrom, windBlows;
    public float level, round, dockLength;
    public Func<float, float, float> height;
    public readonly List<Vector2[]> keptWays = new();
    public readonly List<Vector2> washUp = new();

    public static HomeVillageSite Of(int seed, Vector2 middle, Vector2 toSea, float level, float round, Vector2 dockFrom, float dockLength, Func<float, float, float> height) =>
        new() { seed = seed, middle = middle, toSea = toSea.normalized, level = level, round = round, dockFrom = dockFrom, dockLength = dockLength, height = height };

    public Vector2 Side => new(toSea.y, -toSea.x);

    public Vector2 Lee => windBlows.sqrMagnitude > 0f ? windBlows.normalized : -toSea;

    public float Facing => Mathf.Atan2(toSea.x, toSea.y) * Mathf.Rad2Deg;

    public Vector2 At(float u, float v) => middle + Side * u + toSea * v;

    public Vector2 Local(Vector2 p) => new(Vector2.Dot(p - middle, Side), Vector2.Dot(p - middle, toSea));

    public float Ground(Vector2 p) => height(p.x, p.y);

    public static Vector2 Compass(float degrees) => new(Mathf.Sin(degrees * Mathf.Deg2Rad), Mathf.Cos(degrees * Mathf.Deg2Rad));

    public Vector2 DockHead => dockFrom + toSea * (dockLength + HeadLong * 0.5f);

    public Vector2 BellFoot => dockFrom + Side * BellAcross + toSea * (dockLength + BellIn);

    public float HutHash(int i) => Seeded.Sine(seed * 131 + i);

    public HomeOldHut OldHut(int i)
    {
        float a = Facing + 50f + i * (HutSweep / (OldHuts - 1));
        float was = Mathf.Lerp(2.1f, 2.7f, HutHash(i));
        float r = Mathf.Lerp(3.25f, 4f, HutHash(i));
        float ring = HutRingWas + HutHash(i + 20) * 1.2f + (r - was);
        float wall = Mathf.Lerp(2.45f, 2.6f, HutHash(i + 60));
        float roof = Mathf.Lerp(2.9f, 3.4f, HutHash(i + 80));
        float f = HutOverhang / (r + HutOverhang);
        float drop = roof * (f - ThatchSag * Mathf.Sin(f * Mathf.PI));
        return new HomeOldHut(middle + Compass(a) * ring, r, wall, roof, wall - drop, a + 180f);
    }

    public bool CanoeYard(out Vector2 yard, out Vector2 water)
    {
        var from = dockFrom + Side * YardAside;
        yard = water = Vector2.zero;
        bool dry = false;
        for (float d = -40f; d <= 120f; d += 0.5f)
        {
            var at = from + toSea * d;
            float h = Ground(at);
            if (h >= YardHigh) { yard = at; dry = true; }
            else if (dry && h < LaunchDeep)
            {
                water = at + toSea * 4f;
                return true;
            }
        }
        return false;
    }

    public List<HomePiece> Pieces()
    {
        float f = Facing;
        var side = Side;
        var list = new List<HomePiece>
        {
            new(HomePieceKind.Fire, "the fire", middle, new Vector2(0.9f, 0.9f), f, 1.2f),
        };
        for (int i = 0; i < 4; i++)
        {
            float a = f + LogsTurn + i * 90f;
            list.Add(new HomePiece(HomePieceKind.Seat, "a log seat", middle + Compass(a) * LogOut, new Vector2(0.2f, LogHalf), LogLies(a), 0.6f));
        }
        list.Add(new HomePiece(HomePieceKind.GamePost, "the game post", middle + Compass(f + PostTurn) * PostOut, new Vector2(0.5f, 0.1f), f, 1f));
        list.Add(new HomePiece(HomePieceKind.RaceStake, "the race stake", middle + Compass(f + StakeTurn) * PostOut, new Vector2(0.5f, 0.1f), f, 1f));
        list.Add(new HomePiece(HomePieceKind.Bench, "the bench", middle + side * BenchOut, new Vector2(1.1f, 1.1f), f, 0.8f));
        var back = middle - toSea * ShelterBack;
        list.Add(new HomePiece(HomePieceKind.Shelter, "the shelter", back, new Vector2(ShelterHalfAcross + 0.4f, ShelterHalfAlong + 0.4f), f, 0.8f));
        list.Add(new HomePiece(HomePieceKind.Loom, "the loom", back, new Vector2(0.9f, 0.5f), f, 0.4f));
        list.Add(new HomePiece(HomePieceKind.TorchRack, "the torch rack", middle - toSea * TorchRackBack, new Vector2(1.15f, 0.15f), f, 0.6f));
        list.Add(new HomePiece(HomePieceKind.Gong, "the gong", middle - side * GongOut + toSea * GongToSea, new Vector2(0.15f, 0.85f), f, 0.6f));
        list.Add(new HomePiece(HomePieceKind.Dock, "the dock", dockFrom + toSea * (dockLength * 0.5f), new Vector2(DockWide * 0.5f, dockLength * 0.5f), f, 0.8f));
        list.Add(new HomePiece(HomePieceKind.DockHead, "the dock's head", DockHead, new Vector2(HeadHalfWide, HeadLong * 0.5f), f, 0.5f));
        list.Add(new HomePiece(HomePieceKind.Bell, "the dock's bell", BellFoot, new Vector2(0.3f, 0.3f), f, 0.3f));
        list.Add(new HomePiece(HomePieceKind.NewMast, "the new mast", dockFrom - toSea * MastBack + side * (DockWide * 0.5f + MastAside), new Vector2(0.3f, 0.3f), f, 0.8f));
        list.Add(new HomePiece(HomePieceKind.FlaxRack, "the flax rack", dockFrom - toSea * RackBack - side * (DockWide * 0.5f + RackAside), new Vector2(0.4f, RackLong * 0.5f + 0.2f), f, 1f));
        list.Add(new HomePiece(HomePieceKind.MouldShelf, "the mould shelf", dockFrom - toSea * ShelfBack + side * (DockWide * 0.5f + ShelfAside), new Vector2(0.3f, ShelfLong * 0.5f + 0.1f), f, 0.8f));
        if (CanoeYard(out var yard, out var water))
        {
            list.Add(new HomePiece(HomePieceKind.CanoeYard, "the canoe yard", yard, new Vector2(YardRadius, YardRadius), f, 0.5f));
            list.Add(new HomePiece(HomePieceKind.CanoeLaunch, "where the village canoe is launched", water, new Vector2(1.5f, 4f), f, 0f));
        }
        list.Add(new HomePiece(HomePieceKind.Landing, "the landing at the dock's foot", dockFrom - toSea * 1f, new Vector2(1.5f, 1.5f), f, 0f));
        var hut = OldHut(WalkInHut);
        list.Add(new HomePiece(HomePieceKind.WalkInHut, "the hut you walk into", hut.middle, new Vector2(hut.r, hut.r), hut.doorTo, 0.3f));
        return list;
    }
}

public readonly struct HomeOldHut
{
    public readonly Vector2 middle;
    public readonly float r, wall, roofHigh, eaves, doorTo;

    public HomeOldHut(Vector2 middle, float r, float wall, float roofHigh, float eaves, float doorTo)
    {
        this.middle = middle;
        this.r = r;
        this.wall = wall;
        this.roofHigh = roofHigh;
        this.eaves = eaves;
        this.doorTo = doorTo;
    }

    public Vector2 Door => middle + HomeVillageSite.Compass(doorTo) * r;

    public float Peak => eaves + roofHigh;
}
