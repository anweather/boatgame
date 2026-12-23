// How the old dog comes to know somebody of the crew (#99): by their visits, one each time they come near him after having been right away; he knows them once they have been three times, so he gets up for them from the fourth.
public sealed class DogKnows
{
    public const int Visits = 3;
    public const float Near = 6f, Gone = 90f;

    public int visits;
    bool away = true;

    public bool Known => visits > Visits;

    public bool Step(float metres)
    {
        if (metres > Gone) away = true;
        if (metres > Near || !away) return false;
        away = false;
        visits++;
        return true;
    }
}
