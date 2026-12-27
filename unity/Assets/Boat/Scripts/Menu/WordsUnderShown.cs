using UnityEngine;

// The words said to this player under the picture, with the speaker's name (WordsUnder, D50): made when they are first wanted, and drawing nothing while nobody speaks or the setting is off.
public sealed class WordsUnderShown : MonoBehaviour
{
    const float High = 0.034f, FromBelow = 0.045f, Wide = 0.62f;

    static WordsUnderShown instance;
    readonly GUIContent said = new();
    GUIStyle words, name_;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Listen() => WordsUnder.Wanted = Wanted;

    static void Wanted()
    {
        if (instance == null)
        {
            var go = new GameObject("Words under the picture");
            DontDestroyOnLoad(go);
            instance = go.AddComponent<WordsUnderShown>();
        }
        instance.enabled = true;
    }

    void Awake() => useGUILayout = false;

    void Update()
    {
        using var cost = Cost.Of("WordsUnderShown.Update");
        if (!WordsUnder.Now) enabled = false;
    }

    void OnGUI()
    {
        using var cost = Cost.Of("WordsUnderShown.OnGUI");
        if (!Settings.WordsUnder || !WordsUnder.Now || Event.current.type != EventType.Repaint) return;
        words ??= new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, wordWrap = true, fontStyle = FontStyle.Bold };
        name_ ??= new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold };
        float high = Screen.height * High * MenuWords.WordsSizes[Settings.WordsSize], wide = Screen.width * Wide;
        words.fontSize = Mathf.RoundToInt(high);
        name_.fontSize = Mathf.RoundToInt(high * 0.72f);
        said.text = WordsUnder.Words;
        bool named = !string.IsNullOrEmpty(WordsUnder.Name);
        float tall = words.CalcHeight(said, wide), above = named ? high * 1.05f : 0f, pad = high * 0.4f;
        var all = new Rect((Screen.width - wide) * 0.5f - pad, Screen.height * (1f - FromBelow) - tall - above - pad, wide + pad * 2f, tall + above + pad * 1.5f);
        GUI.color = new Color(0.05f, 0.045f, 0.07f, 0.86f * WordsUnder.Much);
        GUI.DrawTexture(all, Texture2D.whiteTexture);
        GUI.color = new Color(0.95f, 0.76f, 0.46f, WordsUnder.Much);
        if (named) GUI.Label(new Rect(all.x, all.y + pad * 0.5f, all.width, high), WordsUnder.Name, name_);
        GUI.color = new Color(1f, 1f, 1f, WordsUnder.Much);
        GUI.Label(new Rect(all.x + pad, all.y + pad * 0.5f + above, wide, tall), said, words);
        GUI.color = Color.white;
    }
}
