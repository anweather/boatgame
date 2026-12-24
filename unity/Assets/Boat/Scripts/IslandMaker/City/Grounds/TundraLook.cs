using UnityEngine;

// What lies at a point of the tundra ground: its cover and the shares of it, the part of the plain it is in, a pond.
public enum TundraCover { Moss, Lichen, Sedge, Shingle, Sand, Earth, Mud, Snow, Water }

public enum TundraZone { Tundra, Floor, Bank, Terrace }

public readonly struct TundraPond
{
    public readonly Vector2 at;
    public readonly float along, across, depth;
    public readonly int salt;

    public TundraPond(Vector2 at, float along, float across, float depth, int salt)
    {
        this.at = at;
        this.along = along;
        this.across = across;
        this.depth = depth;
        this.salt = salt;
    }
}

public struct TundraPlace
{
    public float ground, water, snow, s, u, edge, terrace, lowness, trough, centre, inner, boil, pingo, basin, shore, slump, bead;
    public TundraZone zone;
    public bool pooled;
}

public readonly struct TundraLook
{
    public readonly float water, shingle, sand, earth, mud, snow, sedge, lichen;

    public TundraLook(float water, float shingle, float sand, float earth, float mud, float snow, float sedge, float lichen)
    {
        this.water = water;
        this.shingle = shingle;
        this.sand = sand;
        this.earth = earth;
        this.mud = mud;
        this.snow = snow;
        this.sedge = sedge;
        this.lichen = lichen;
    }

    public float Moss => Mathf.Max(0f, 1f - water - shingle - sand - earth - mud - snow - sedge - lichen);

    public TundraCover Most
    {
        get
        {
            var most = TundraCover.Moss;
            float w = Moss;
            if (lichen > w) { most = TundraCover.Lichen; w = lichen; }
            if (sedge > w) { most = TundraCover.Sedge; w = sedge; }
            if (shingle > w) { most = TundraCover.Shingle; w = shingle; }
            if (sand > w) { most = TundraCover.Sand; w = sand; }
            if (earth > w) { most = TundraCover.Earth; w = earth; }
            if (mud > w) { most = TundraCover.Mud; w = mud; }
            if (snow > w) { most = TundraCover.Snow; w = snow; }
            if (water > w) most = TundraCover.Water;
            return most;
        }
    }
}
