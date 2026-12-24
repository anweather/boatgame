using System.Collections.Generic;
using UnityEngine;

// What each of the home village's twenty-four does in the light after the great storm (S10), a row a place: who, where in the village's own frame (across, to the sea from the fire), the way they face, how they rest, what they do there and for how long, and how they go on to their next place; whoever has more than one place goes round them, taking something up at one and laying it down at the other. Nobody weeps: they pick things up. The cook mends the fire before anything else; the boatwrights bring in wood; the boy with the small canoe floats it in the pot the rain filled; the girl at war with the sea sits and looks at it. The places are kept clear of what fell (HomeVillageAfter).
public readonly struct HomeMorningPlace
{
    public readonly int who;
    public readonly float u, v, turn, stays;
    public readonly string pose, going;
    public readonly string[] acts;

    public HomeMorningPlace(int who, float u, float v, float turn, string pose, float stays, string going, params string[] acts)
    {
        this.who = who;
        this.u = u;
        this.v = v;
        this.turn = turn;
        this.pose = pose;
        this.stays = stays;
        this.going = going;
        this.acts = acts;
    }

    public Vector2 At => new(u, v);
}

public static class HomeMorning
{
    public const string Stand = "stand", Seat = "seat", Floor = "floor", Knees = "knees", Squat = "squat";
    public const int TheFire = 2, TheBoyWithTheCanoe = 12;
    const string Walks = "walking", Log = "carrying a log", Basket = "carrying a basket";

    public static readonly HomeMorningPlace[] All =
    {
        new(0, 3.4f, -18.7f, 200f, Squat, 0f, Walks, "digging", "hands on the knees"),
        new(1, -9.4f, -6.6f, 200f, Squat, 7f, Log, "hands on the knees"),
        new(1, -4.6f, -3.6f, 60f, Stand, 5f, Walks, "hands on the hips", "listening"),
        new(2, 0.7f, -1.9f, 340f, Squat, 0f, Walks, "digging", "rubbing the hands", "hands on the knees"),
        new(3, 2.35f, 0.05f, 270f, Knees, 0f, Walks, "arms round the knees"),
        new(4, -13.6f, -12.6f, 60f, Stand, 0f, Walks, "listening", "hands on the hips"),
        new(5, -4.9f, -10.2f, 230f, Stand, 0f, Walks, "shading the eyes", "hands on the hips", "listening"),
        new(6, -2.16f, 2.16f, 195f, Seat, 0f, Walks, "hands in the lap", "nodding"),
        new(7, -11.6f, -0.1f, 60f, Seat, 0f, Walks, "mending a net", "hands on the knees"),
        new(8, -30.8f, 3.4f, 250f, Stand, 0f, Walks, "hauling", "hands on the hips"),
        new(9, -18.2f, -1.6f, 250f, Squat, 8f, Basket, "hands on the knees"),
        new(9, -12.6f, 4.4f, 90f, Stand, 6f, Walks, "hands on the hips", "listening"),
        new(10, -27.4f, 14.4f, 330f, Knees, 0f, Walks, "arms round the knees"),
        new(11, 0.7f, 34.2f, 5f, Stand, 0f, Walks, "shading the eyes", "listening"),
        new(12, -3.3f, -1.7f, 200f, Squat, 0f, Walks, "playing with a canoe", "hands on the knees"),
        new(13, -11.6f, 22.6f, 100f, Squat, 7f, Log, "hands on the knees"),
        new(13, -3.4f, 14.2f, 160f, Stand, 5f, Walks, "hands on the hips"),
        new(14, -1.59f, 1.59f, 195f, Seat, 0f, Walks, "hands in the lap", "a hand to the ear"),
        new(15, 14.6f, 22.2f, 50f, Stand, 0f, Walks, "hands on the hips", "listening"),
        new(16, 13.4f, 32.4f, 20f, Squat, 7f, Log, "hands on the knees"),
        new(16, 9.6f, 24.6f, 200f, Stand, 5f, Walks, "hands on the hips"),
        new(17, 16.4f, 20.6f, 30f, Squat, 0f, Walks, "hands on the knees", "rubbing the hands"),
        new(18, -1.4f, 24.7f, 10f, Stand, 0f, Walks, "listening", "hands on the hips"),
        new(19, -2.5f, 24.3f, 60f, Stand, 0f, Walks, "listening", "shading the eyes"),
        new(20, 4.6f, 32.6f, 40f, Squat, 8f, Basket, "hands on the knees"),
        new(20, 2.8f, 4.4f, 200f, Stand, 6f, Walks, "hands on the hips"),
        new(21, 4.2f, 20.6f, 60f, Stand, 0f, Walks, "hands on the hips", "shading the eyes"),
        new(22, 9.4f, 10.6f, 120f, Squat, 6f, Basket, "hands on the knees"),
        new(22, 3.6f, 1.6f, 260f, Stand, 7f, Walks, "listening", "hands on the hips"),
        new(23, 17.6f, 9.6f, 200f, Stand, 0f, Walks, "sweeping", "hands on the hips"),
    };

    public static List<HomeMorningPlace> Of(int who)
    {
        var of = new List<HomeMorningPlace>();
        foreach (var p in All)
            if (p.who == who) of.Add(p);
        return of;
    }
}
