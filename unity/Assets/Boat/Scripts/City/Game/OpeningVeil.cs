using UnityEngine;

// The dark over the screen while a game opens away from home (a town's quay, a place the ship is put to sea before): wholly dark and nearly still until one has arrived, then lifted, with the place's name on it where it has one.
public sealed class OpeningVeil
{
    public const float Lifts = 1.5f, Quiet = 0.3f;
    static GUIStyle named;

    public float Dark { get; private set; }

    public OpeningVeil(bool shut) => Dark = shut ? 1f : 0f;

    public void Step(bool shut)
    {
        if (Dark <= 0f && !shut) return;
        Dark = shut ? 1f : Mathf.MoveTowards(Dark, 0f, GameClock.FrameTookSeconds / Lifts);
        AudioListener.volume = Settings.Sound * Mathf.Lerp(1f, Quiet, Dark);
    }

    public void Draw(string name = null)
    {
        if (Dark <= 0f || Event.current.type != EventType.Repaint) return;
        Cover(new Color(0f, 0f, 0f, Dark));
        if (name != null)
        {
            named ??= new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter };
            named.fontSize = Mathf.Max(24, Screen.height / 14);
            named.normal.textColor = new Color(0.86f, 0.83f, 0.74f);
            GUI.color = new Color(1f, 1f, 1f, Dark);
            GUI.Label(new Rect(0, Screen.height * 0.4f, Screen.width, Screen.height * 0.2f), name, named);
        }
        GUI.color = Color.white;
    }

    public static void Cover(Color with)
    {
        GUI.color = with;
        GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
        GUI.color = Color.white;
    }
}
