// Whether the world in play may be saved, and whether it is as it is left: a friend's world never, nor one that waits to be gone on from or is being loaded (the fresh beach that lies there meanwhile would be the newest save, and the evening gone on from would be passed over). It is saved as it is left, whichever way, once the player saved or loaded, and in a first game once the game has kept itself, for a player who never pressed Save; the menu's Quit saves a game with no save of the player's own too.
public struct WorldToSave
{
    public const string FriendsWorld = "Not saved: this world is your friend's. Your own save is kept as it was.";
    public const string StillLoading = "Not saved: your game is still loading.", NotSavedHere = "Not saved: this test scene keeps no save.";

    public bool friends, waitsToGoOn, loading, savesHere, asked, keptItself, ownThere, leftAlready;

    public string Refused => friends ? FriendsWorld : loading || waitsToGoOn ? StillLoading : !savesHere ? NotSavedHere : null;

    public bool AsItIsLeft => Refused == null && !leftAlready && (asked || keptItself && !ownThere);

    public bool ByQuit => Refused == null && !leftAlready && (asked || !ownThere);
}
