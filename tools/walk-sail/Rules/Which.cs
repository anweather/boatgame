// Which raft is one's own, where many people sail from one beach. Whoever is aboard her, or holds on beside her, stays with her. Whoever is ashore is with the raft that lies near them, so that a friend can step on after one; when she has gone without them, there is another at the cay, as there was for the first.
public static class Which
{
    public const float Near = 60f, Same = 40f;
    public const int Stays = 0, Joins = 1, Fresh = 2;

    public static int Of(bool with, bool touched, float mine, float nearest)
    {
        if (with) return Stays;
        if (nearest < Near && (!touched || mine > Near)) return Joins;
        return touched && mine > Near ? Fresh : Stays;
    }

    public static bool Another(float apart) => apart > Same;
}
