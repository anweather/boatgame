using UnityEngine;

// The nod of somebody who greets or is greeted without leaving what they do (TalkShown): twice, a moment after the line begins, their look goes down from the other's eyes and up again.
public static class TalkNods
{
    public const float After = 0.5f, For = 1.1f, Deep = 0.45f;

    public static Vector3 Looks(TalkKind kind, float since, Vector3 eyes, Vector3 at)
    {
        float u = (since - After) / For;
        if (kind != TalkKind.Nod && kind != TalkKind.Greeting || u <= 0f || u >= 1f) return eyes;
        return eyes + Vector3.down * ((0.5f - 0.5f * Mathf.Cos(u * 4f * Mathf.PI)) * Deep * new Vector2(eyes.x - at.x, eyes.z - at.z).magnitude);
    }
}
