// The numbers of a body in a cave (CaveBody, CaveHands, CaveFelt): how small it can make itself, how fast it goes at each height, what it gets up on and lets itself down from by itself, how long its arms are and whether its hands tire. One place, so that a page can turn them.
public sealed class CaveBodyNumbers
{
    public float walk = 1.4f, run = 3.6f, bent = 1f, knees = 0.62f, belly = 0.32f, swim = 0.8f, wade = 0.6f, squeezed = 0.45f, leap = 4.1f, falls = 11f;
    public float lowersBy = 2.6f, risesBy = 1.1f, kneelsAfter = 0.22f, liesAfter = 0.3f, hoistsAfter = 0.3f, hoistsIn = 0.75f;
    public float handOverHand = 0.5f, alone = 1.45f, ladderPace = 0.75f, lonePace = 0.42f, plainRope = 0.55f, slides = 1.3f, topsOutIn = 0.9f, goesOverIn = 1.1f;
    public bool tires;
    public float tiresBoth = 38f, tiresOne = 17f, feetHelp = 0.35f, restsIn = 4.5f, slipsAt = 1f;
}
