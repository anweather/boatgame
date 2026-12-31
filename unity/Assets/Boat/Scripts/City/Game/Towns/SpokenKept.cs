using UnityEngine;

// The one book of what has been said to the crew (SpokenBook), shared by every place whose people talk, the villages (VillageTalk) and the kept towns (TownTalkInPlay): given to whoever writes the save, what a save brings read into it once, and a friend's machine told the host's, so that nobody is a stranger to them once the host is gone.
public static class SpokenKept
{
    public static SpokenBook Book { get; private set; } = new();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Forgotten() => Book = new SpokenBook();

    public static void IsSaved()
    {
        KeptText.Words.Text = () => Book.Text();
        KeptText.Words.Told = text => Book.Take(text);
    }

    public static void TakeLoaded()
    {
        if (!KeptText.Words.Take(out string loaded)) return;
        var read = Book.Take(loaded);
        if (read is SpokenBook.ReadAs.Newer or SpokenBook.ReadAs.WillNotRead) Debug.Log($"SAVE what was said would not read ({read}): forgotten");
    }
}
