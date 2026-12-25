using System;
using UnityEngine;

// A meteor's harm laid on a boat's real patches (X26, D41 over D38; the user, 2026-12-01: "Yes, holes where it lands"): the keeper's sink for a strike (IStrikePatches) breaks each patch the strike tore (Patches.Break, the broken state X24 made, which BoatFire and PatchesShown leak under the sea, B373) and puts the burst's heat into each patch it reached (Patches.Heat, in the patches' own units), so the wood round the hole chars or catches by the patch rules as any fire's does; a boat with no patches only counts it (StrikeTally). PatchedBoat is such a boat as the strike sees her (IStruckBoat): her patches where they are in the world, the burst's deck under a point the highest open floor patch near it (the host says which skins are floors), a patch under another skin sheltered from the burst, and each patch's material for the tearing. Plain C#, built in the core.
public interface IStrikePatches
{
    void Heat(int boat, int patch, double amount);
    void Tear(int boat, int patch);
}

public sealed class StrikeTally : IStrikePatches
{
    public double Taken { get; private set; }
    public int Patches { get; private set; }
    public int Torn { get; private set; }

    public void Heat(int boat, int patch, double amount)
    {
        Taken += amount;
        Patches++;
    }

    public void Tear(int boat, int patch) => Torn++;
}

public sealed class StrikePatches : IStrikePatches
{
    readonly Func<int, Patches> setOf;
    public readonly StrikeTally Unpatched = new StrikeTally();
    public int Heated { get; private set; }
    public int Broken { get; private set; }

    public StrikePatches(Func<int, Patches> setOf) => this.setOf = setOf;

    public void Heat(int boat, int patch, double amount)
    {
        var set = setOf(boat);
        if (set == null)
        {
            Unpatched.Heat(boat, patch, amount);
            return;
        }
        set.Heat(patch, (float)amount);
        Heated++;
    }

    public void Tear(int boat, int patch)
    {
        var set = setOf(boat);
        if (set == null)
        {
            Unpatched.Tear(boat, patch);
            return;
        }
        if (set.Break(patch)) Broken++;
    }
}

public sealed class PatchedBoat : IStruckBoat
{
    public const float DeckReach = 0.35f;

    public readonly Patches Set;
    readonly bool[] sheltered;
    readonly bool[] floor;
    readonly Func<Vector3, Vector3> toWorld, toLocal;
    readonly Func<Vector3, bool> holds;
    readonly float deck;

    public PatchedBoat(int id, Patches set, PatchWeather weather, Func<Vector3, Vector3> toWorld, Func<Vector3, Vector3> toLocal, Func<Vector3, bool> holds, float deck, Func<Patches.Skin, bool> isFloor)
    {
        Id = id;
        Set = set;
        this.toWorld = toWorld;
        this.toLocal = toLocal;
        this.holds = holds;
        this.deck = deck;
        sheltered = new bool[set.Count];
        floor = new bool[set.Count];
        for (int i = 0; i < set.Count; i++)
        {
            sheltered[i] = !weather.OpenToRain(i);
            floor[i] = isFloor(set.SkinOf(i));
        }
    }

    public int Id { get; }

    public int PatchCount => Set.Count;

    public bool Holds(double x, double z, long tick) => holds(new Vector3((float)x, 0f, (float)z));

    public (double x, double y, double z) PatchAt(int patch, long tick)
    {
        var p = toWorld(Set.PlaceOf(patch));
        return (p.x, p.y, p.z);
    }

    public double DeckAt(double x, double z, long tick)
    {
        var local = toLocal(new Vector3((float)x, 0f, (float)z));
        local = toLocal(new Vector3((float)x, toWorld(new Vector3(local.x, deck, local.z)).y, (float)z));
        float best = float.NegativeInfinity;
        for (int i = 0; i < Set.Count; i++)
        {
            if (!floor[i] || sheltered[i]) continue;
            var p = Set.PlaceOf(i);
            float dx = p.x - local.x, dz = p.z - local.z;
            if (dx * dx + dz * dz <= DeckReach * DeckReach && p.y > best) best = p.y;
        }
        return toWorld(new Vector3(local.x, float.IsNegativeInfinity(best) ? deck : best, local.z)).y;
    }

    public bool Sheltered(int patch) => sheltered[patch];

    public string MaterialOf(int patch) => Set.SkinOf(patch).material.name;
}
