// The ground's tiles sorted again once the island's stones stand (676): bare sand has no near look of its own but beside a stone.
public sealed partial class GroundStep
{
    static partial void TilesAgain(RaisedIsland island, Made g)
    {
        if (g.drawn == null) return;
        var gravel = island.Of<UnderfootStep.Made>().gravel;
        GridRows.Each(g.drawn.Length, k =>
        {
            foreach (var tile in g.drawn[k])
                if (tile.cells != null) Celled(tile, g.bare, gravel);
        });
    }
}
