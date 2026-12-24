// What lies at a point of the coastal test ground: its cover and the shares of it, the part of the coast it is in.
public enum CoastalSurface { Grass, DuneGrass, Earth, Rock, Scree, Sand, Shingle, Mud, Water }

public enum CoastalPart { Sea, Beach, Dune, Land, Stream, Platform, Face, Top, Stack }

public readonly struct CoastalPoint
{
    public readonly float height, shore, along, edge, exposure, water, fromStream, streamHalf;
    public readonly CoastalPart part;

    public CoastalPoint(float height, float shore, float along, float edge, float exposure, float water, float fromStream, float streamHalf, CoastalPart part)
    {
        this.height = height;
        this.shore = shore;
        this.along = along;
        this.edge = edge;
        this.exposure = exposure;
        this.water = water;
        this.fromStream = fromStream;
        this.streamHalf = streamHalf;
        this.part = part;
    }

    public bool Wet => height < water;
}

public readonly struct CoastalLook
{
    public readonly float grass, dune, earth, rock, scree, sand, shingle, mud, water, wet, weed, lush;

    public CoastalLook(float grass, float dune, float earth, float rock, float scree, float sand, float shingle, float mud, float water, float wet, float weed, float lush)
    {
        this.grass = grass;
        this.dune = dune;
        this.earth = earth;
        this.rock = rock;
        this.scree = scree;
        this.sand = sand;
        this.shingle = shingle;
        this.mud = mud;
        this.water = water;
        this.wet = wet;
        this.weed = weed;
        this.lush = lush;
    }

    public CoastalSurface Most
    {
        get
        {
            var most = CoastalSurface.Grass;
            float w = grass;
            if (dune > w) { most = CoastalSurface.DuneGrass; w = dune; }
            if (earth > w) { most = CoastalSurface.Earth; w = earth; }
            if (rock > w) { most = CoastalSurface.Rock; w = rock; }
            if (scree > w) { most = CoastalSurface.Scree; w = scree; }
            if (sand > w) { most = CoastalSurface.Sand; w = sand; }
            if (shingle > w) { most = CoastalSurface.Shingle; w = shingle; }
            if (mud > w) { most = CoastalSurface.Mud; w = mud; }
            if (water > w) most = CoastalSurface.Water;
            return most;
        }
    }
}
