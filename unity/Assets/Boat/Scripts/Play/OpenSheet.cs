// Whether a chart lying open, or held up by a friend, can be seen at all from where an eye is and the way it looks: near enough that what is drawn on it is more than a few dots, and not behind; ChartSheet has it drawn again only then.
using UnityEngine;

public static class OpenSheet
{
    public const float SeenFrom = 40f, AtHand = 2f, OutOfTheCorner = 0.26f;

    public static bool InSight(Vector3 sheet, Vector3 eye, Vector3 forward)
    {
        var to = sheet - eye;
        float away = to.magnitude;
        return away < AtHand || away < SeenFrom && Vector3.Dot(to, forward) > away * OutOfTheCorner;
    }
}
