// Who knows how a big island's ground squares are drawn with fewer triangles from farther off (GroundPoints asks, ThinnedKept keeps them in a file): none yet is null, and what is then found is told.
public interface IThinnedSquares
{
    int[][] Of(int square);
    void Told(int square, int[][] thinned);
}
