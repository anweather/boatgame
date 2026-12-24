using UnityEngine;

// What two hands on a pair of oars do for one stick or thumb that says where to (behind -oars-where-to in the game, for a gamepad; the page of the first ten minutes asks the same file; six strangers on a phone tried it beside an oar to each thumb, which spun them, and beside pressing on the place): the hands turn her on the spot while she points far off, row with the harder pull on one side as she comes round, ease before she swings past, and back water for a place right behind. Off is how many degrees the wanted way lies to starboard of her bow, spin how fast she turns that way already. What one looks at stays where it is while she turns under one (LookKept), or she would never come round to it. It gives the port oar and the starboard one, -1 to 1. Plain sums.
public static class OarsInHand
{
    public const string Flag = "-oars-where-to";
    public const float Dead = 0.12f, Backs = 150f, Pivots = 70f, Leans = 0.022f, Steadies = 0.03f, LeansMost = 0.9f;

    public static float Way(Vector2 stick) => Mathf.Atan2(stick.x, stick.y) * Mathf.Rad2Deg;

    public static float LookKept(float yaw, float headingWas, float heading) => Mathf.DeltaAngle(0f, yaw - Mathf.DeltaAngle(headingWas, heading));

    public static Vector2 Toward(float off, float spin, float hard)
    {
        hard = Mathf.Clamp01(hard);
        if (hard < Dead) return Vector2.zero;
        off = Mathf.DeltaAngle(0f, off);
        bool back = Mathf.Abs(off) > Backs;
        if (back) off = Mathf.DeltaAngle(180f, off);
        float turn = Mathf.Clamp(off * Leans - spin * Steadies, -LeansMost, LeansMost);
        float ahead = back ? -1f : Mathf.Clamp01(1f - Mathf.Abs(off) / Pivots);
        float most = Mathf.Max(1f, Mathf.Abs(ahead) + Mathf.Abs(turn));
        return new Vector2(ahead + turn, ahead - turn) * (hard / most);
    }
}
