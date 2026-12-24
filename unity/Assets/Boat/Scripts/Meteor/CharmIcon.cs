using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

// A held charm's icon low on the screen (out of SpellCharm): its spell's symbol over a disc of its colour that fills as it gathers and beats once it is full, each kind's picture worked out off the main thread as the game starts.
public sealed class CharmIcon
{
    public static int Drawn { get; private set; }

    static readonly Dictionary<string, Task<Color[]>> ahead = new();

    readonly Texture2D picture;

    public CharmIcon(string kind)
    {
        picture = new Texture2D(CharmHeld.IconSize, CharmHeld.IconSize, TextureFormat.RGBA32, false) { hideFlags = HideFlags.DontSave, wrapMode = TextureWrapMode.Clamp };
        picture.SetPixels(Of(kind));
        picture.Apply(false, true);
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Ahead()
    {
        foreach (var kind in CharmShelfPlan.Kinds)
            if (!ahead.ContainsKey(kind)) ahead[kind] = Task.Run(() => CharmCasting.Icon(kind, CharmHeld.IconSize));
    }

    static Color[] Of(string kind) =>
        ahead.TryGetValue(kind, out var early) && early.IsCompleted && !early.IsFaulted ? early.Result : CharmCasting.Icon(kind, CharmHeld.IconSize);

    public void Release() => Object.Destroy(picture);

    public void Draw(int hand, Color c, bool gathering, float share, bool full)
    {
        float size = Mathf.Round(Screen.height * 0.06f), back = CharmHeld.IconBack(size, share, full, GameClock.Time);
        var at = new Vector2(Screen.width * (hand == 0 ? 0.4f : 0.6f), Screen.height * 0.88f);
        GUI.color = new Color(c.r, c.g, c.b, 0.25f + 0.55f * share);
        GUI.DrawTexture(new Rect(at.x - back * 0.5f, at.y - back * 0.5f, back, back), CharmHands.Disc);
        GUI.color = new Color(1f, 1f, 1f, gathering ? 1f : 0.8f);
        GUI.DrawTexture(new Rect(at.x - size * 0.5f, at.y - size * 0.5f, size, size), picture);
        GUI.color = Color.white;
        Drawn++;
    }
}
