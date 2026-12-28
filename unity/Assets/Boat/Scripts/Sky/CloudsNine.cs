// One dot in nine of the clouds' picture traced a frame, not one in four (#1779): each is traced anew every ninth frame and kept between. Off until its films are judged; -clouds-nine asks for it, and the light clouds go their own way (CloudsLight).
public static class CloudsNine
{
    public const string Flag = "-clouds-nine";
    public const int Sparse = 3;

    static readonly int[] Order = { 0, 4, 8, 2, 3, 7, 1, 5, 6 };

    public static readonly bool On = CommandLine.Has(Flag);

    public static (int x, int y) Turn(int frame)
    {
        int at = Order[(frame % Order.Length + Order.Length) % Order.Length];
        return (at % Sparse, at / Sparse);
    }
}
