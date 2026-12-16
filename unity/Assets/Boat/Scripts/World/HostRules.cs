// What the host decides for everyone in a shared world (D24, B299): whether players can hurt players, off by default; the host's own setting while it hosts or plays alone, the host's word on a joiner's machine (Net/NetWorld).
public static class HostRules
{
    static bool? fromHost;

    public static bool PlayersHurtPlayers => fromHost ?? Settings.PlayersHurtPlayers;

    public static bool HeardFromHost => fromHost.HasValue;

    public static void Heard(bool? hostSays) => fromHost = hostSays;
}
