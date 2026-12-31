using UnityEngine;

// What an island is made of and what lives on it (the islandmaker module, D26): its climate, how strange it is, the names and colours of its eight grounds, the landforms it likes, and what grows, roams and can be taken there, and what its hills are built of (BiomeRock: soft ground, rock out of fire, rock laid in beds, old hard rock). Every biome names a beach ground: every island has at least one beach.
public enum IslandGround
{
    Deep,
    Shallows,
    Reef,
    Beach,
    Low,
    Mid,
    High,
    Cliff,
    Lake,
    Road,
    Field,
    River,
}

public enum Landform
{
    Dome,
    Ridge,
    Caldera,
    Mesa,
    Spires,
    Twins,
    Crescent,
    Shelf,
    Rolling,
    Valleys,
}

public enum BiomeRock
{
    Soft,
    Fire,
    Beds,
    Old,
}

public sealed class GroundLook
{
    public readonly string name;
    public readonly Color colour;

    public GroundLook(string name, Color colour)
    {
        this.name = name;
        this.colour = colour;
    }
}

public sealed class Biome
{
    public string id, name, oddity;
    public float warmth, wetness, strangeness;
    public float reefShare, cliffShare, share = 1f, canopy, palmsBelow;
    public Vector2 peak = new Vector2(20f, 80f), radius = new Vector2(80f, 260f);
    public Landform[] forms = { Landform.Dome };
    public BiomeRock rock { get; set; }
    public GroundLook beach, low, mid, high, cliff, lake, road, hedge;
    public GroundLook dark { get; set; }
    public float darkTo { get; set; }
    public float darkShare { get; set; }
    public bool smokes { get; set; }
    public bool stonyBeach { get; set; }
    public bool birdsWheel { get; set; }
    public GroundLook[] fields = System.Array.Empty<GroundLook>();
    public string[] growth = System.Array.Empty<string>();
    public string[] roams = System.Array.Empty<string>();
    public string[] hunts = System.Array.Empty<string>();
    public string[] fish = System.Array.Empty<string>();
    public string[] goods = System.Array.Empty<string>();
    public string[] wrecks = System.Array.Empty<string>();
    public string[] signs = System.Array.Empty<string>();

    public GroundLook[] Crops => fields.Length > 0 ? fields : Biomes.Crops;

    public GroundLook Look(IslandGround g)
    {
        switch (g)
        {
            case IslandGround.Beach: return beach;
            case IslandGround.Low: return low;
            case IslandGround.Mid: return mid ?? low;
            case IslandGround.High: return high ?? mid ?? low;
            case IslandGround.Cliff: return cliff ?? high ?? low;
            case IslandGround.Lake: return lake ?? Biomes.FreshWater;
            case IslandGround.Road: return road ?? Biomes.PackedEarth;
            case IslandGround.Field: return Crops[0];
            case IslandGround.River: return Biomes.RiverWater;
            case IslandGround.Reef: return Biomes.CoralReef;
            case IslandGround.Shallows: return Biomes.ShallowWater;
            default: return Biomes.DeepWater;
        }
    }

    public float Fit(float warm, float wet, float strange)
    {
        float dw = warm - warmth, dv = wet - wetness, ds = strange - strangeness;
        return 1f / (1f + dw * dw * 6f + dv * dv * 4f + ds * ds * 5f);
    }
}
