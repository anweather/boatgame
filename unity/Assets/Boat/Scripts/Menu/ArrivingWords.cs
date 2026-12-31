using UnityEngine;

// Where the words of an arrival stand on the screen and how large they are: the name over the dark, and the band that says a city is being made.
public static class ArrivingWords
{
    public const float SailInAt = 0.12f, SailInHigh = 0.14f, SailInShade = 0.45f;

    public static int LettersHigh(int screenHigh) => Mathf.Max(24, screenHigh / 14);
}
