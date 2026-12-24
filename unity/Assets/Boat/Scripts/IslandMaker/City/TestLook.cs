using UnityEngine;

// What lies at a point of a test ground: its cover and the shares of it, and where it is on the river.
public enum TestSurface { Grass, Earth, Bed, Mud, Shingle, Rock }

public readonly struct TestRiverPoint
{
    public readonly float from, side, along, bend, half;

    public TestRiverPoint(float from, float side, float along, float bend, float half)
    {
        this.from = from;
        this.side = side;
        this.along = along;
        this.bend = bend;
        this.half = half;
    }

    public float Outside => -side * bend;
    public float PastEdge => from - half;
}

public readonly struct TestLook
{
    public readonly float bed, mud, shingle, earth, lush, seeding, rock, snow, sand;

    public TestLook(float bed, float mud, float shingle, float earth, float lush, float seeding = 0f, float rock = 0f, float snow = 0f, float sand = 0f)
    {
        this.seeding = seeding;
        this.bed = bed;
        this.mud = mud;
        this.shingle = shingle;
        this.earth = earth;
        this.lush = lush;
        this.rock = rock;
        this.snow = snow;
        this.sand = sand;
    }

    public float Grass => Mathf.Max(0f, 1f - bed - mud - shingle - earth - rock - snow - sand);

    public TestSurface Most
    {
        get
        {
            var most = TestSurface.Grass;
            float w = Grass;
            if (bed > w) { most = TestSurface.Bed; w = bed; }
            if (mud > w) { most = TestSurface.Mud; w = mud; }
            if (shingle > w) { most = TestSurface.Shingle; w = shingle; }
            if (earth > w) { most = TestSurface.Earth; w = earth; }
            if (rock > w) most = TestSurface.Rock;
            return most;
        }
    }
}
