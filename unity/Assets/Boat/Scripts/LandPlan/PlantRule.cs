using System;
using UnityEngine;

// How one kind of plant is laid on an ordinary island (#202): how often a place is tried (a cell of so many metres), the share of tries that take where the ground suits it wholly, how well a place suits it (0 to 1, from PlantPlace), its sizes, the room its stem keeps from others', how many more of it stand round each (a clump, smaller outward), whether the wind has combed it (turned away from the weather), whether it lies along the island's own grain, turns toward its top, looks down the slope or lies across it, how tall it stands at size 1 (tall, for the home island's lines of sight kept open), whether it is laid only where people walk there, how far it leans with the slope, and whether it holds on the banks too steep for the rest (onBanks).
public sealed class PlantRule
{
    public IslandPlant kind;
    public int shapes = 1, firstShape;
    public float every = 8f, share = 1f, room, crown, stem;
    public Vector2 size = new Vector2(0.85f, 1.2f);
    public int group;
    public float groupReach = 2f;
    public bool combed, downhill, grained, topward, across, onBanks;
    public float withSlope, steepest = 0.8f, fromAWay = 0.5f, sunk = 0.03f;
    public float lowest = IslandPlanting.Lowest;
    public bool inWater, nearPeople;
    public float tall = 1f;
    public float topAt;
    public Func<PlantPlace, float> where = _ => 1f;
}

public struct PlantPlace
{
    public int seed;
    public Vector2 p;
    public float height, slope, ashore, high, sheltered, exposed, hollow, wet, shade, wide, glade, bed, way, round, within, weather, heart, fromTop, tor;
    public HomeShares home;
    public LivingHere living;
    public MadeLook look;

    public float Drift(int salt, float metres) => PlantFields.At(seed, salt, p, metres);

    public bool Steep => look == MadeLook.Cliff;
    public bool Dry => Green || Beach;
    public bool Low => look == MadeLook.Low;
    public bool Mid => look == MadeLook.Mid;
    public bool High => look == MadeLook.High;
    public bool Beach => look == MadeLook.Beach;
    public bool Green => look == MadeLook.Low || look == MadeLook.Mid || look == MadeLook.High;
}
