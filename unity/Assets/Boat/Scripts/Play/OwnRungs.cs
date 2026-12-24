// One's own body on the ship's rope ladders, hand over hand (ShipClimb): both hands closed and the move key climbs or goes down, one hand holds where one is, none lets go; at the head of the main mast's one steps into the nest, at the foot on to the deck.
public static class OwnRungs
{
    public enum Come { Hangs, LetGo, IntoTheNest, OntoTheDeck }

    public const float Pushes = 0.3f, There = 0.02f;

    public static Come Step(BodyNumbers n, BodyState s, float top, bool nestAbove, bool left, bool right, float forward, float dt)
    {
        if (!left && !right) return Come.LetGo;
        if (!left || !right) return Come.Hangs;
        float was = s.climbedTo;
        s.climbedTo = SailorDeeds.LadderClimbed(s.climbedTo, forward, n.ropeLadderPace, dt, top);
        s.moving = SailorDeeds.Moving(s.moving, SailorDeeds.Moved(was, s.climbedTo) ? 1f : 0f, dt);
        if (forward > Pushes && s.climbedTo >= top - There && nestAbove) return Come.IntoTheNest;
        return forward < -Pushes && s.climbedTo <= There ? Come.OntoTheDeck : Come.Hangs;
    }
}
