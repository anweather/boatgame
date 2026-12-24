// What the host tells of somebody talking (#1567), in one number: of which village (#1724), who, to which player, what kind of thing, what it is about (a place, a sign, a part of their day) and whether that player reads the words. A minute's talk is a dozen of these.
public static class TalkPacked
{
    public const int MostPeople = 4096, MostPlayers = 256, MostKinds = 256, MostAbout = 32768, MostVillages = 16;

    public static ulong Pack(int village, int person, int to, int kind, int about, bool read) =>
        (ulong)(person & MostPeople - 1)
        | (ulong)(to & MostPlayers - 1) << 12
        | (ulong)(kind & MostKinds - 1) << 20
        | (ulong)(about + 1 & MostAbout - 1) << 28
        | (read ? 1ul : 0ul) << 43
        | (ulong)(village & MostVillages - 1) << 44;

    public static (int village, int person, int to, int kind, int about, bool read) Open(ulong told) => (
        (int)(told >> 44 & MostVillages - 1),
        (int)(told & MostPeople - 1),
        (int)(told >> 12 & MostPlayers - 1),
        (int)(told >> 20 & MostKinds - 1),
        (int)(told >> 28 & MostAbout - 1) - 1,
        (told >> 43 & 1ul) != 0);
}
