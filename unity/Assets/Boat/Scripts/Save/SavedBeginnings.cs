// The raft's building as Castaway keeps it and as a save keeps it (B173): the same fields, copied across, until Castaway keeps SaveGame.Beginning itself.
public static class SavedBeginnings
{
    public static SaveGame.Beginning Of(Castaway.Saved c) => c == null ? null : new SaveGame.Beginning
    {
        begun = c.begun, done = c.done, storm = c.storm, mast = c.mast, breeze = c.breeze, gusted = c.gusted, gustHad = c.gustHad,
        gustAt = c.gustAt, gustPlace = c.gustPlace, logs = c.logs, partAt = c.partAt, partTurn = c.partTurn, partLaid = c.partLaid,
    };

    public static Castaway.Saved ForCastaway(SaveGame.Beginning b) => b == null ? null : new Castaway.Saved
    {
        begun = b.begun, done = b.done, storm = b.storm, mast = b.mast, breeze = b.breeze, gusted = b.gusted, gustHad = b.gustHad,
        gustAt = b.gustAt, gustPlace = b.gustPlace, logs = b.logs, partAt = b.partAt, partTurn = b.partTurn, partLaid = b.partLaid,
    };
}
