// The switch of what the water carries off (#1819): with -dirt-stays beside -land-first an island made land first keeps its boulders, gravel and mud, on land and in the sea; without it every island and city is as it was to the bit. What it Said goes into the print an island is kept under.
public static class DirtStays
{
    public const string Flag = "-dirt-stays";

    public static string Said(bool stays) => stays ? Flag : "";
}
