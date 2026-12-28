// Which of the voices kept for short sounds plays the next one (Voices' pool): the first that is free going round from where the last was given; with none free, the one whose sound matters least, the longest given first among equals, and none at all when everything playing matters more than the new sound. With every sound mattering the same it is the next going round, as it always was.
public static class VoiceRoom
{
    public const int None = -1;

    public static int For(bool[] busy, int[] matters, int next, int wants)
    {
        int n = busy.Length, best = None;
        for (int k = 0; k < n; k++)
        {
            int i = (next + k) % n;
            if (!busy[i]) return i;
            if (matters[i] <= wants && (best == None || matters[i] < matters[best])) best = i;
        }
        return best;
    }
}
