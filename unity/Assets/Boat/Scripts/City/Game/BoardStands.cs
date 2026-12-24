// Whether the village's board and stall stand, and where (docs/design/studies/the-whole-voyage.md): at the old village until its people go up from the great storm; nowhere while there is only a ruin, a beach, a ship and a camp, so that nobody who is not there asks for anything; and at the new home from the day its board and stall are up (VillageRising's first thing). With no new home in the game the old board stands again once everybody has come down.
public enum BoardAt { OldVillage, Nowhere, NewHome }

public static class BoardStands
{
    public static BoardAt Now(StormOverHome storm, float since, bool newHome, VillageRising rising)
    {
        if (rising?.Thing(RisingKind.Commons) is { Whole: true }) return BoardAt.NewHome;
        if (rising != null) return BoardAt.Nowhere;
        if (storm == null || since < storm.LeavesFrom) return BoardAt.OldVillage;
        return newHome || since < storm.Down ? BoardAt.Nowhere : BoardAt.OldVillage;
    }
}
