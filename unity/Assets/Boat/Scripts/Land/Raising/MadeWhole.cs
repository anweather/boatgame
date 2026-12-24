// An island as a tool, a test or a picture wants it: all of it at once. The game holds of a big island (#1727) only what is round the eye and hands its ground, its rocks and its paths' stones over a square at a time; Fill makes every square of them and puts them where a small island's making leaves them (its corners, colours and looks, its ground's squares, its rocks' levels, its stones), so whoever reads an island need not ask how big it is. Its plants whole are IslandPlantsStep.Whole and WholeLaid.
public static class MadeWhole
{
    public static void Fill(RaisedIsland island)
    {
        GroundStep.Whole(island);
        RocksStep.Whole(island);
        PathStonesStep.Whole(island);
    }
}
