using UnityEngine;

// Who swims together on a whales' road (#1502), by the seed: a cow with her calf, three grown ones, or an old one alone, who sings. The first leads; the others keep their places off her. Each has a number of her own, which her tail, her scars and her size come from, so a crew that met her can know her again.
public enum WhaleCompany { CowAndCalf, Three, OldOne }

public sealed class WhaleGroup
{
    public readonly WhaleRoads roads;
    public readonly int road, place;
    public readonly WhaleCompany company;
    public readonly int seed;
    public readonly double roundFrom;

    public WhaleGroup(WhaleRoads roads, int road, int place)
    {
        this.roads = roads;
        this.road = road;
        this.place = place;
        seed = (int)(Seeded.Unit(roads.Seed, road, place, 9) * 1e9f);
        float who = Seeded.Unit(seed, 1);
        company = who < 0.4f ? WhaleCompany.CowAndCalf : who < 0.7f ? WhaleCompany.Three : WhaleCompany.OldOne;
        roundFrom = Seeded.Unit(seed, 2) * WhaleRound.Seconds;
    }

    public long Key => road * 1000L + place;

    public int Count => company == WhaleCompany.CowAndCalf ? 2 : company == WhaleCompany.Three ? 3 : 1;

    public bool Sings => company == WhaleCompany.OldOne;

    public int SeedOf(int member) => seed + member * 7919;

    public float LengthOf(int member) => member == 1 && company == WhaleCompany.CowAndCalf ? 6f : company == WhaleCompany.OldOne ? 15.6f : Mathf.Lerp(13.6f, 15.4f, Seeded.Unit(SeedOf(member), 3));

    public Vector2 OffLeader(int member)
    {
        if (member == 0) return Vector2.zero;
        if (company == WhaleCompany.CowAndCalf) return new Vector2(-5.5f, 1f);
        return member == 1 ? new Vector2(-24f, -19f) : new Vector2(-46f, 8f);
    }

    public float LateBy(int member) => member == 0 ? 0f : company == WhaleCompany.CowAndCalf ? 1.7f : 4f + 5f * member;

    public Vector2 LeaderAt(double world) => roads.PlaceAt(road, place, world);

    public double RoundOf(double world, out float into)
    {
        double k = System.Math.Floor((world + roundFrom) / WhaleRound.Seconds);
        into = (float)(world + roundFrom - k * WhaleRound.Seconds);
        return k;
    }

    public double Begins(double round) => round * WhaleRound.Seconds - roundFrom;
}
