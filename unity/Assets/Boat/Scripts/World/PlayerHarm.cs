// Whether one player's harm reaches another (D24, B492; the user, 2026-12-16: "one setting, one meaning"): the host's setting, players hurting players, covers every harm one player can do another (a hook's or an oar's blow, a lightning charm's bolt); a player's own charm still reaches its caster, and what no player cast is never held back. A caster's id is its player's (IShared.Who); NotHeard is a caster this machine never heard, so another player.
public static class PlayerHarm
{
    public const int NoPlayer = -1, NotHeard = int.MinValue;

    public static bool Hurts(int by, int struck, bool playersHurtPlayers) => by == NoPlayer || by == struck || playersHurtPlayers;
}
