// The wait of the testing jump into a great city's waters (-sail-in, #1820): the crew lie off the city's island, near enough that it is drawn as itself, until the whole city is drawn there, with words on the screen that say so, and are put off its quay only then; past Longest it gives up and says that too.
public static class SailInWait
{
    public enum Now { Waits, Sails, GivesUp }

    public const float Longest = 300f, SaidFor = 6f, InsideTheShownLine = 100f;

    public static Now After(bool drawnWhole, bool noCityThere, float waited) => drawnWhole ? Now.Sails : noCityThere || waited >= Longest ? Now.GivesUp : Now.Waits;

    public static float Off(float shownWithin) => shownWithin - InsideTheShownLine;

    public static string Words(string city) => Named(city) + " is being made";

    public static string GivenUp(string city) => Named(city) + " is not ready. Sail in again";

    static string Named(string city) => string.IsNullOrEmpty(city) ? "The city" : city;
}
