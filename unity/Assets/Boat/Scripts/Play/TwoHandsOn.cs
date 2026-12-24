// What two hands closing on a raft ashore mean (#1705, D7, behind -pulled-up): the second hand closed within Together of the first takes hold of her to heave, one hand alone still climbs aboard, a moment later or as it opens, and so does the hand still on her when the other opens once she floats; once she lies up both hands must open before they can take her again.
public sealed class TwoHandsOn
{
    public enum Does { Nothing, Boards, Heaves }

    public const float Together = 0.35f;

    float one = -1f;
    bool spent;

    public bool Heaving { get; private set; }

    public void Spend()
    {
        Heaving = false;
        spent = true;
        one = -1f;
    }

    public Does Step(bool left, bool right, bool pressed, bool onHer, float dt, bool afloat = false)
    {
        if (spent)
        {
            if (!left && !right) spent = false;
            return Does.Nothing;
        }
        if (Heaving)
        {
            if (left && right) return Does.Heaves;
            Spend();
            return afloat && (left || right) ? Does.Boards : Does.Nothing;
        }
        if (one < 0f)
        {
            if (!pressed || !onHer) return Does.Nothing;
            one = 0f;
        }
        else one += dt;
        if (left && right)
        {
            one = -1f;
            Heaving = true;
            return Does.Heaves;
        }
        if ((left || right) && one < Together) return Does.Nothing;
        Spend();
        return Does.Boards;
    }
}
