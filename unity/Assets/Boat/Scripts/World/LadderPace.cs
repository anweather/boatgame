// How fast one goes on a ladder, in numbers (LadderWalk): up with both hands (metres of ladder a second), with something in one of them, how many times as fast down as up, and how much each rung is a pull and a rest (0 an even glide, 1 a stop at every rung).
public sealed class LadderPace
{
    public float up = 0.9f;
    public float upLaden = 0.55f;
    public float downTimesAsFast = 1f;
    public float pullsAtEachRung = 0f;
}
