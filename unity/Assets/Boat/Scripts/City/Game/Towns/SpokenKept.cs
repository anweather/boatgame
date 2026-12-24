using UnityEngine;

// The one book of what has been said to the crew (SpokenBook), shared by every place whose people talk, the villages (VillageTalk) and the kept towns (TownTalkInPlay): given to whoever writes the save, and what a save brings read into it once.
public static class SpokenKept
{
    public static SpokenBook Book { get; private set; } = new();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Forgotten() => Book = new SpokenBook();

    public static void IsSaved() => WordsKept.Text = () => Book.Text();

    public static void TakeLoaded()
    {
        if (WordsKept.Loaded == null) return;
        var read = Book.Take(WordsKept.Loaded);
        WordsKept.Loaded = null;
        if (read is SpokenBook.ReadAs.Newer or SpokenBook.ReadAs.WillNotRead) Debug.Log($"SAVE what was said would not read ({read}): forgotten");
    }
}
