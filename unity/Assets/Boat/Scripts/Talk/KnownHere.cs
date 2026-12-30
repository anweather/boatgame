using System;
using UnityEngine;

// What is known where somebody lives, for whoever speaks there (#1567, Tales): the shore the people round a place tell the crew of (From, by a place in the world), the same by its number, for the machine that is only told the number, what the board's ask to go and see an island asks and what is said once the crew's chart is held up to it, by the island's place (Board's Question and Answer, the trade's; #1569), and what an island shows over the sea, by its key on the chart (Signs), whether a shore is told of before a nearer one when it is a kind of land the crew has not stood on, as the board then asks for it (tellsOfAnotherLand), and whether two at the fire may be overheard of it on an evening (Overheard, Overhears); and which of the village's gifts lies on the board at home, for whoever lives at a place and has heard (Cloth, its number, NoCloth for none), and the one nobody by the home fire has said why of (WhyUnsaid, SaysWhy; filled by the village's gift in play); and what is known of the things on the crew's own wall (Wall, -our-shelf, ShelfTalk). Handed in by whoever keeps the crew's book (Boat.Crossing, behind -somebody-knows); with nobody there nobody knows anything, and the people talk as they did.
public sealed class BoardsShores
{
    public Func<int, string> Question, Answer;
    public Func<long, System.Collections.Generic.IReadOnlyList<ShoreSign>> Signs;
    public Func<ShoreTold, string> Passes;
    public bool tellsOfAnotherLand;
}

public sealed class TwoShores
{
    public Func<Vector2, ShoreTold> Other;
    public Func<int, string> Question, Answer, Found;
    public Func<Vector2, int> ToAnswer;
    public Action<int> Answers;

    public void Forget()
    {
        Other = null;
        Question = Answer = Found = null;
        ToAnswer = null;
        Answers = null;
    }
}

public sealed class CrewsWall
{
    public Func<int, int> Asks;
    public Action<int, int, int> Asked;
    public Func<int, int, bool> CarriedBy;
    public Func<int, (int number, int who)> Wrong;
    public Action<int> ToldWrong, Wondered;
    public Func<int, float, int> Lacks;
    public Func<Vector2> At;
    public Func<int, string> Question, Mistaken, Lacking;

    public void Forget()
    {
        Asks = null;
        Asked = null;
        CarriedBy = null;
        Wrong = null;
        ToldWrong = Wondered = null;
        Lacks = null;
        At = null;
        Question = Mistaken = Lacking = null;
    }
}

public static class KnownHere
{
    public const int Neighbour = 128;

    public static readonly BoardsShores Board = new();
    public static readonly TwoShores Two = new();
    public static readonly CrewsWall Wall = new();

    public static Func<Vector2, ShoreTold> From;
    public static Func<int, ShoreTold> Numbered;
    public static Func<int> Overheard;
    public static Action<int> Overhears;
    public static Func<Vector2, string> Whose;
    public static Func<Vector2, string> Yard;
    public static Func<Vector2, int> Cloth;
    public static Func<int> WhyUnsaid;
    public static Action<int> SaysWhy;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    public static void Reset()
    {
        From = null;
        Numbered = null;
        Two.Forget();
        Wall.Forget();
        Board.Question = null;
        Board.Answer = null;
        Board.Signs = null;
        Board.tellsOfAnotherLand = false;
        Overheard = null;
        Overhears = null;
        Whose = null;
        Yard = null;
        Cloth = null;
        WhyUnsaid = null;
        SaysWhy = null;
        Board.Passes = null;
    }

    public const int NoCloth = 0;

    public static string Own(Vector2 place) => Whose?.Invoke(place) ?? Yard?.Invoke(place);

    public static int ClothFor(Vector2 place) => Cloth?.Invoke(place) ?? NoCloth;

    public static Vector2 Way(ShoreTold t) => World.Offset(t.at, t.toward);

    public static float Bearing(ShoreTold t) => Mathf.Atan2(Way(t).x, Way(t).y) * Mathf.Rad2Deg;

    public static ShoreSign SignOf(ShoreTold t) => ShoreSigns.Of(t.sign) ?? ShoreSigns.LandOf(t.biome);

    public static string Words(string voice, ShoreTold t) => TaleWords.Say(voice, Bearing(t), SignOf(t), t.waits) + (Board.Passes?.Invoke(t) is { } mark ? " " + mark : "");
}
