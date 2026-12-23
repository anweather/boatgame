// What the host tells of somebody talking (#1567), in one number: who, to which player, what kind of thing, what it is about (a place, a sign, a part of their day) and whether that player reads the words. A minute's talk is a dozen of these.
public static class TalkPacked
{
    public const int MostPeople = 4096, MostPlayers = 256, MostKinds = 256, MostAbout = 32768;

    public static ulong Pack(int person, int to, int kind, int about, bool read) =>
        (ulong)(person & MostPeople - 1)
        | (ulong)(to & MostPlayers - 1) << 12
        | (ulong)(kind & MostKinds - 1) << 20
        | (ulong)(about + 1 & MostAbout - 1) << 28
        | (read ? 1ul : 0ul) << 43;

    public static (int person, int to, int kind, int about, bool read) Open(ulong told) => (
        (int)(told & MostPeople - 1),
        (int)(told >> 12 & MostPlayers - 1),
        (int)(told >> 20 & MostKinds - 1),
        (int)(told >> 28 & MostAbout - 1) - 1,
        (told >> 43 & 1ul) != 0);
}
