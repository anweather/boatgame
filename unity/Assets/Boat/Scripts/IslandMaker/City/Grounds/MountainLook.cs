using UnityEngine;

// What lies at a point of the mountain test ground: its cover and the shares of it, its place along the valley, the stream there.
public enum MountainCover { Grass, Moss, Earth, Rock, Scree, Shingle, Snow, Mud, Water }

public readonly struct MountainPlace
{
    public readonly float s, d, side, q;

    public MountainPlace(float s, float d, float side, float q)
    {
        this.s = s;
        this.d = d;
        this.side = side;
        this.q = q;
    }

    public float Across => side * d;
}

public readonly struct MountainLook
{
    public readonly float rock, scree, shingle, earth, moss, mud, snow, water, lush;

    public MountainLook(float rock, float scree, float shingle, float earth, float moss, float mud, float snow, float water, float lush)
    {
        this.rock = rock;
        this.scree = scree;
        this.shingle = shingle;
        this.earth = earth;
        this.moss = moss;
        this.mud = mud;
        this.snow = snow;
        this.water = water;
        this.lush = lush;
    }

    public float Grass => Mathf.Max(0f, 1f - rock - scree - shingle - earth - moss - mud - snow - water);

    public MountainCover Most
    {
        get
        {
            var most = MountainCover.Grass;
            float w = Grass;
            if (moss > w) { most = MountainCover.Moss; w = moss; }
            if (earth > w) { most = MountainCover.Earth; w = earth; }
            if (rock > w) { most = MountainCover.Rock; w = rock; }
            if (scree > w) { most = MountainCover.Scree; w = scree; }
            if (shingle > w) { most = MountainCover.Shingle; w = shingle; }
            if (snow > w) { most = MountainCover.Snow; w = snow; }
            if (mud > w) { most = MountainCover.Mud; w = mud; }
            if (water > w) most = MountainCover.Water;
            return most;
        }
    }
}

public readonly struct MountainStream
{
    public readonly float from, along, half, plain, surface, bed, inside, outside;

    public MountainStream(float from, float along, float half, float plain, float surface, float bed, float inside, float outside)
    {
        this.outside = outside;
        this.from = from;
        this.along = along;
        this.half = half;
        this.plain = plain;
        this.surface = surface;
        this.bed = bed;
        this.inside = inside;
    }
}
