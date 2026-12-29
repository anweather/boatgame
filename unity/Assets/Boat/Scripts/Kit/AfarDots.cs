// Which of a look's dots are covered (#477), thirty-two to a word: laying one shape over others, and counting what a shape would mend of an outline, go a word at a time.
public static class AfarDots
{
    public const int Word = 32;

    public static int Words(int dots) => (dots + Word - 1) / Word;

    public static void Lay(uint[] on, int from, int to)
    {
        if (from > to) return;
        int first = from >> 5, last = to >> 5;
        uint head = 0xFFFFFFFFu << (from & 31), tail = 0xFFFFFFFFu >> (31 - (to & 31));
        if (first == last)
        {
            on[first] |= head & tail;
            return;
        }
        on[first] |= head;
        for (int w = first + 1; w < last; w++) on[w] = 0xFFFFFFFFu;
        on[last] |= tail;
    }

    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public static int Many(uint dots)
    {
        dots -= (dots >> 1) & 0x55555555u;
        dots = (dots & 0x33333333u) + ((dots >> 2) & 0x33333333u);
        dots = (dots + (dots >> 4)) & 0x0F0F0F0Fu;
        dots += dots >> 8;
        dots += dots >> 16;
        return (int)(dots & 63u);
    }
}
