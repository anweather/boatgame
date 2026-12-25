using UnityEngine;

// The neck in one's own shadow. One does not see one's own head and neck, or one would look into them: both bones are shrunk to nothing, and a head that only throws a shadow stands in their place (the figure's Shade). It has no neck, so this is laid between it and the shoulders: a plain round from under the collar into the skull, by where the two joints are.
public static class ShadowNeck
{
    public const float Under = 0.05f, Into = 0.045f, Round = 0.056f;

    public static (Vector3 top, Vector3 way, float high) Between(Vector3 neck, Vector3 head)
    {
        var way = (head - neck).normalized;
        return (head + way * Into, way, (head - neck).magnitude + Under + Into);
    }
}
