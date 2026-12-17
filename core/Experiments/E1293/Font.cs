// A 3 by 5 pixel font for the labels on the experiment's sheets.
public static class Font
{
    static readonly string Glyphs = " 0123456789.-:%ABCDEFGHIJKLMNOPQRSTUVWXYZ/()=+<>";
    static readonly string[] Rows =
    {
        "000 111 010 111 111 101 111 111 111 111 111 000 000 000 101 010 110 011 110 111 111 011 101 111 001 101 100 101 110 010 110 010 110 011 111 101 101 101 101 101 111 001 010 010 000 000 001 100",
        "000 101 110 001 001 101 100 100 001 101 101 000 000 010 001 101 101 100 101 100 100 100 101 010 001 101 100 111 101 101 101 101 101 100 010 101 101 101 101 101 001 001 100 001 111 010 010 010",
        "000 101 010 111 111 111 111 111 001 111 111 000 111 000 010 111 110 100 101 110 110 101 111 010 001 110 100 101 101 101 110 101 110 010 010 101 101 111 010 010 010 010 100 001 000 111 100 001",
        "000 101 010 100 001 001 001 101 001 101 001 000 000 010 100 101 101 100 101 100 100 101 101 010 101 101 100 101 101 101 100 110 101 001 010 101 010 111 101 010 100 100 100 001 111 010 010 010",
        "000 111 111 111 111 001 111 111 001 111 111 010 000 000 101 101 110 011 110 111 100 011 101 111 010 101 111 101 101 010 100 011 101 110 010 111 010 101 101 010 111 100 010 010 000 000 001 100",
    };

    public static void Write(Png png, int x, int y, string text, int scale, byte r, byte g, byte b)
    {
        foreach (char ch in text.ToUpperInvariant())
        {
            int k = Glyphs.IndexOf(ch);
            if (k < 0) k = 0;
            for (int row = 0; row < 5; row++)
                for (int col = 0; col < 3; col++)
                    if (Rows[row][k * 4 + col] == '1')
                        for (int dy = 0; dy < scale; dy++)
                            for (int dx = 0; dx < scale; dx++) png.Set(x + col * scale + dx, y + row * scale + dy, r, g, b);
            x += 4 * scale;
        }
    }
}
