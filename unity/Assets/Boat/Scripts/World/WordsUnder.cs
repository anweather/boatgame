using System;

// The words said to this player written under the picture as well, with the speaker's name (D50): off unless the player turns it on in the menu's settings (Settings.WordsUnder). Whoever shows words says each frame which (Says); whoever draws them (the menu's WordsUnderShown) is made at the first and asks what there is now.
public static class WordsUnder
{
    public static Action Wanted;

    static int frame = -9;

    public static string Name { get; private set; }
    public static string Words { get; private set; }
    public static float Much { get; private set; }

    public static bool Now => GameClock.Frame - frame <= 1;

    public static void Says(string name, string words, float much)
    {
        (Name, Words, Much, frame) = (name, words, much, GameClock.Frame);
        Wanted?.Invoke();
    }
}
